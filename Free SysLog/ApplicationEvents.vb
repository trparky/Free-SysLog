Imports Microsoft.VisualBasic.ApplicationServices
Imports Free_SysLog.SupportCode
Imports System.Media

Namespace My
    ' The following events are available for MyApplication:
    ' Startup: Raised when the application starts, before the startup form is created.
    ' Shutdown: Raised after all application forms are closed.  This event is not raised if the application terminates abnormally.
    ' UnhandledException: Raised if the application encounters an unhandled exception.
    ' StartupNextInstance: Raised when launching a single-instance application and the application is already active.
    ' NetworkAvailabilityChanged: Raised when the network connection is connected or disconnected.
    Partial Friend Class MyApplication
        ' This function parses the command line arguments passed to the program and returns a dictionary of key-value pairs.
        ' The keys are the argument names and the values are the argument values. If an argument is a boolean flag
        ' (i.e., it doesn't have a value), then the value is set to True.
        Private Function ParseArguments(args As ObjectModel.ReadOnlyCollection(Of String)) As Dictionary(Of String, Object)
            ' This dictionary will hold the parsed arguments. We use StringComparer.OrdinalIgnoreCase to make the keys case-insensitive.
            Dim parsedArguments As New Dictionary(Of String, Object)(StringComparer.OrdinalIgnoreCase)
            Dim strValue As String

            ' This loops through each argument passed to the program and parses it into a key-value pair.
            ' If the argument is a boolean flag, then the value is set to True.
            For Each strArgument As String In args
                ' This checks to see if the argument starts with "--". If it does then we parse it into a key-value pair.
                If strArgument.StartsWith("--") Or strArgument.StartsWith("/"c) Then
                    ' This splits the argument into a key and a value. If the argument doesn't have a value, then the value is set to True.
                    Dim splitArg As String() = strArgument.Substring(2).Split(New Char() {"="c}, 2)
                    Dim key As String = splitArg(0)

                    If splitArg.Length = 2 Then
                        ' Argument with a value
                        strValue = splitArg(1)
                        parsedArguments(key) = strValue
                    Else
                        ' Boolean flag
                        parsedArguments(key) = True
                    End If
                Else
                    ' This tells the user that the argument format is unrecognized and we skip it.
                    Console.WriteLine($"Unrecognized argument format: {strArgument}")
                End If
            Next

            Return parsedArguments
        End Function

        Private Sub MyApplication_Startup(sender As Object, e As StartupEventArgs) Handles Me.Startup
            Dim commandLineArgs As Dictionary(Of String, Object) = ParseArguments(e.CommandLine)

            If commandLineArgs.ContainsKey("wait") Then
                Threading.Thread.Sleep(1000)
            End If

            ' Since under Wine, binding to ports below 1024 may require elevated privileges, we set the default sysLogPort to 5514 if it's less than 1024.
            If boolIsRunningUnderWine AndAlso My.Settings.sysLogPort < 1024 Then My.Settings.sysLogPort = 5514

            If My.Settings.FirstRun Then
                Try
                    ' Check if backup file exists
                    If IO.File.Exists(strPathToConfigBackupFile) Then
                        ' Attempt to load the settings from the backup file
                        If SaveAppSettings.LoadApplicationSettingsFromFile(strPathToConfigBackupFile, "Free Syslog") Then
                            MsgBox("Program configuration has been restored from a backup successfully.", MsgBoxStyle.Information, "Configuration Loaded")
                        Else
                            MsgBox("There was an error loading the previous configuration, the program will launch with a clean config.", MsgBoxStyle.Critical, "Error Loading Configuration")
                        End If
                    End If
                Catch ex As Exception
                    ' Log or show a message for any unexpected errors during file processing
                    MsgBox($"An unexpected error occurred: {ex.Message}", MsgBoxStyle.Critical, "Error")
                End Try

                ' Mark as not the first run
                My.Settings.FirstRun = False
                My.Settings.Save()
            End If

            If Not IO.Directory.Exists(strPathToDataFolder) Then IO.Directory.CreateDirectory(strPathToDataFolder)
            If Not IO.Directory.Exists(strPathToDataBackupFolder) Then IO.Directory.CreateDirectory(strPathToDataBackupFolder)

            If Not String.IsNullOrWhiteSpace(Settings.logFileLocation) Then
                If Not IO.File.Exists(strPathToDataFile) Then IO.File.Move(Settings.logFileLocation, strPathToDataFile)
                Settings.logFileLocation = Nothing
            End If

            mutex = New Threading.Mutex(True, strMutexName, boolDoWeOwnTheMutex)

            If Not boolDoWeOwnTheMutex And Not Debugger.IsAttached Then
                SendMessageToSysLogServer(strRestore, Settings.sysLogPort)
                e.Cancel = True
                Exit Sub
            End If

            allUniqueObjects = LoadUniqueLogTypesAndProcesses(True)
            recentUniqueObjects = LoadUniqueLogTypesAndProcesses(False)

            If My.Settings.saveIgnoredLogCount AndAlso IO.File.Exists(strPathToIgnoredStatsFile) Then
                IgnoredStats = Newtonsoft.Json.JsonConvert.DeserializeObject(Of Concurrent.ConcurrentDictionary(Of String, IgnoredStatsEntry))(IO.File.ReadAllText(strPathToIgnoredStatsFile), JSONDecoderSettingsForSettingsFiles)
            End If
        End Sub

        Private Function LoadUniqueLogTypesAndProcesses(boolProcessAllFiles As Boolean) As uniqueObjectsClass
            Dim uniqueObjects As New uniqueObjectsClass

            If boolProcessAllFiles Then
                Dim filesInDirectory As IO.FileInfo() = New IO.DirectoryInfo(strPathToDataBackupFolder).GetFiles()

                Threading.Tasks.Parallel.ForEach(filesInDirectory, parallelForEachLoopOptions, Sub(file As IO.FileInfo)
                                                                                                   Dim collectionOfSavedData As New List(Of SavedData)
                                                                                                   Dim strFileContents As String = String.Empty

                                                                                                   If file.Extension.Equals(".gz", StringComparison.OrdinalIgnoreCase) Then
                                                                                                       If TryReadGZipFile(file.FullName, strFileContents) = GZipCheckResult.Success Then
                                                                                                           collectionOfSavedData = Newtonsoft.Json.JsonConvert.DeserializeObject(Of List(Of SavedData))(strFileContents, JSONDecoderSettingsForLogFiles)
                                                                                                       End If
                                                                                                   Else
                                                                                                       Using fileStream As New IO.StreamReader(file.FullName)
                                                                                                           collectionOfSavedData = Newtonsoft.Json.JsonConvert.DeserializeObject(Of List(Of SavedData))(fileStream.ReadToEnd.Trim, JSONDecoderSettingsForLogFiles)
                                                                                                       End Using
                                                                                                   End If

                                                                                                   If collectionOfSavedData.Count() <> 0 Then
                                                                                                       Threading.Tasks.Parallel.ForEach(collectionOfSavedData, parallelForEachLoopOptions, Sub(savedData As SavedData)
                                                                                                                                                                                               With uniqueObjects
                                                                                                                                                                                                   If Not String.IsNullOrWhiteSpace(savedData.logType) Then .logTypes.Add(savedData.logType)
                                                                                                                                                                                                   If Not String.IsNullOrWhiteSpace(savedData.appName) Then .processes.Add(savedData.appName)
                                                                                                                                                                                                   If Not String.IsNullOrWhiteSpace(savedData.hostname) Then .hostNames.Add(savedData.hostname)
                                                                                                                                                                                                   If Not String.IsNullOrWhiteSpace(savedData.ip) Then .ipAddresses.Add(savedData.ip)
                                                                                                                                                                                               End With
                                                                                                                                                                                           End Sub)
                                                                                                   End If
                                                                                               End Sub)
            End If

            If IO.File.Exists(strPathToDataFile) Then
                Dim collectionOfSavedData As List(Of SavedData)

                Using fileStream As New IO.StreamReader(strPathToDataFile)
                    collectionOfSavedData = Newtonsoft.Json.JsonConvert.DeserializeObject(Of List(Of SavedData))(fileStream.ReadToEnd.Trim, JSONDecoderSettingsForLogFiles)

                    Threading.Tasks.Parallel.ForEach(collectionOfSavedData, parallelForEachLoopOptions, Sub(savedData As SavedData)
                                                                                                            With uniqueObjects
                                                                                                                If Not String.IsNullOrWhiteSpace(savedData.logType) Then .logTypes.Add(savedData.logType)
                                                                                                                If Not String.IsNullOrWhiteSpace(savedData.appName) Then .processes.Add(savedData.appName)
                                                                                                                If Not String.IsNullOrWhiteSpace(savedData.hostname) Then .hostNames.Add(savedData.hostname)
                                                                                                                If Not String.IsNullOrWhiteSpace(savedData.ip) Then .ipAddresses.Add(savedData.ip)
                                                                                                            End With
                                                                                                        End Sub)
                End Using
            End If

            Return uniqueObjects
        End Function

        Private Sub MyApplication_UnhandledException(sender As Object, e As UnhandledExceptionEventArgs) Handles Me.UnhandledException
            Dim exceptionData As String = RemovePathFromExceptionString(e.Exception.ToString())

            Dim copyToClipboard As New TaskDialogButton("Copy Exception Data to Windows Clipboard") With {.AllowCloseDialog = False}
            Dim close As New TaskDialogButton("Close")

            Dim page As New TaskDialogPage With {
                .Caption = "Unhandled Exception",
                .Heading = "An unhandled exception has occurred.",
                .Text = "Additional technical information is available below.",
                .Icon = TaskDialogIcon.Error,
                .AllowCancel = True,
                .DefaultButton = close,
                .SizeToContent = True,
                .Buttons = New TaskDialogButtonCollection From {
                    copyToClipboard,
                    close
                },
                .Verification = New TaskDialogVerificationCheckBox With {
                    .Text = "Exit Free SysLog after closing this dialog",
                    .Checked = True
                },
                .Expander = New TaskDialogExpander With {
                    .Text = exceptionData,
                    .CollapsedButtonText = "Show Exception Details",
                    .ExpandedButtonText = "Hide Exception Details",
                    .Expanded = False
                }
            }

            AddHandler copyToClipboard.Click, Sub()
                                                  Try
                                                      Clipboard.SetText(exceptionData)
                                                  Catch ex As Exception
                                                      SystemSounds.Beep.Play()
                                                  End Try
                                              End Sub

            SystemSounds.Exclamation.Play()
            TaskDialog.ShowDialog(page)

            e.ExitApplication = page.Verification.Checked
        End Sub
    End Class
End Namespace
