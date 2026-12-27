Imports System.Collections.Concurrent
Imports System.Net
Imports System.Net.NetworkInformation
Imports System.Net.Sockets
Imports System.Text
Imports System.Text.RegularExpressions
Imports CommunityToolkit.WinUI.Notifications
Imports System.Runtime.InteropServices
Imports System.IO
Imports System.Media

Namespace SupportCode
    Public Enum IgnoreOrSearchWindowDisplayMode As Byte
        ignored
        search
        viewer
    End Enum

    Public Class uniqueObjectsClass
        Public logTypes As ThreadSafetyLists.ConcurrentHashSet(Of String)
        Public processes As ThreadSafetyLists.ConcurrentHashSet(Of String)
        Public hostNames As ThreadSafetyLists.ConcurrentHashSet(Of String)
        Public ipAddresses As ThreadSafetyLists.ConcurrentHashSet(Of String)

        Public Sub New()
            logTypes = New ThreadSafetyLists.ConcurrentHashSet(Of String)(StringComparer.OrdinalIgnoreCase)
            processes = New ThreadSafetyLists.ConcurrentHashSet(Of String)(StringComparer.OrdinalIgnoreCase)
            hostNames = New ThreadSafetyLists.ConcurrentHashSet(Of String)(StringComparer.OrdinalIgnoreCase)
            ipAddresses = New ThreadSafetyLists.ConcurrentHashSet(Of String)(StringComparer.OrdinalIgnoreCase)
        End Sub

        Public Sub Clear()
            logTypes.Clear()
            processes.Clear()
            hostNames.Clear()
            ipAddresses.Clear()
        End Sub

        Public Sub Merge(other As uniqueObjectsClass)
            If other Is Nothing Then Exit Sub

            logTypes.UnionWith(other.logTypes)
            processes.UnionWith(other.processes)
            hostNames.UnionWith(other.hostNames)
            ipAddresses.UnionWith(other.ipAddresses)
        End Sub
    End Class

    Public Class IgnoredStatsEntry
        Public Property Hits As Long
        Public Property LastEvent As Date
    End Class

    Module SupportCode
        Public ParentForm As Form1

        Public AlertsRegexCache As New ConcurrentDictionary(Of String, Regex)
        Public ReplacementsRegexCache As New ConcurrentDictionary(Of String, Regex)
        Public IgnoredRegexCache As New ConcurrentDictionary(Of String, Regex)
        Public IgnoredStats As New ConcurrentDictionary(Of String, IgnoredStatsEntry)

        Public regexRemovePathFromExceptionString As New Regex("([a-zA-Z]:\\|\\\\)(?:[^\\\/:*?""<>|\r\n]+[\\\/])*[^\\\/:*?""<>|\r\n]*", RegexOptions.Compiled)

        Public longNumberOfIgnoredLogs As Long = 0
        Public boolIsProgrammaticScroll As Boolean = False
        Public IgnoredLogsAndSearchResultsInstance As IgnoredLogsAndSearchResults = Nothing
        Public replacementsList As New ThreadSafetyLists.ThreadSafeReplacementsList
        Public ignoredList As New ThreadSafetyLists.ThreadSafeIgnoredList
        Public alertsList As New ThreadSafetyLists.ThreadSafeAlertsList
        Public serversList As New ThreadSafetyLists.ThreadSafeProxyServerList
        Public hostnames As New ConcurrentDictionary(Of String, String)(StringComparer.OrdinalIgnoreCase)
        Public Const strMutexName As String = "Free SysLog Server"
        Public mutex As Threading.Mutex
        Public strEXEPath As String = Environment.ProcessPath
        Public boolDoWeOwnTheMutex As Boolean = False
        Public JSONDecoderSettingsForLogFiles As New Newtonsoft.Json.JsonSerializerSettings With {.MissingMemberHandling = Newtonsoft.Json.MissingMemberHandling.Ignore}
        Public JSONDecoderSettingsForSettingsFiles As New Newtonsoft.Json.JsonSerializerSettings With {.MissingMemberHandling = Newtonsoft.Json.MissingMemberHandling.Error}
        Public strPathToDataFolder As String = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "Free SysLog")
        Public strPathToDataBackupFolder As String = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "Free SysLog", "Backup")
        Public strPathToDataFile As String = Path.Combine(strPathToDataFolder, "log.json")
        Public strPathToConfigBackupFile As String = Path.Combine(strPathToDataFolder, "config_backup.json")
        Public strPathToIgnoredStatsFile As String = Path.Combine(strPathToDataFolder, "IgnoredStats.json")
        Public strPathToNumberOfIgnoredLogsFile As String = Path.Combine(strPathToDataFolder, "NumberOfIgnoredLogs.json")
        Public Const strProxiedString As String = "proxied|"
        Public Const strQuote As String = Chr(34)
        Public Const strViewLog As String = "viewlog"
        Public Const strOpenSysLog As String = "opensyslog"
        Public Const strRestore As String = "restore"
        Public Const strTerminate As String = "terminate"
        Public ReadOnly parallelForEachLoopOptions As New Threading.Tasks.ParallelOptions With {.MaxDegreeOfParallelism = Environment.ProcessorCount}

        Public Const ColumnIndex_ComputedTime As Integer = 0
        Public Const ColumnIndex_ServerTime As Integer = 1
        Public Const ColumnIndex_LogType As Integer = 2
        Public Const ColumnIndex_IPAddress As Integer = 3
        Public Const ColumnIndex_Hostname As Integer = 4
        Public Const ColumnIndex_RemoteProcess As Integer = 5
        Public Const ColumnIndex_LogText As Integer = 6
        Public Const ColumnIndex_Alerted As Integer = 7
        Public Const ColumnIndex_FileName As Integer = 8

        Public Const strUpdaterEXE As String = "updater.exe"
        Public Const strUpdaterPDB As String = "updater.pdb"

        Public Const strBlank As String = "(Blank)"

        Public allUniqueObjects As uniqueObjectsClass
        Public recentUniqueObjects As uniqueObjectsClass
        Public ReadOnly IgnoredLogsAndSearchResultsInstanceLockObject As New Object()

        Public DataGridViewCellStyle As DataGridViewCellStyle
        Public DataGridViewCellStyle_ComputedCell As DataGridViewCellStyle
        Public DataGridViewCellStyle_AlertedCell As DataGridViewCellStyle

        Private longBytesWrittenToDisk As Long = 0

        Public boolIsRunningUnderWine As Boolean = WineSupport.IsRunningUnderWine()

        Public Sub AddItemsToDataGridViewInSteps(itemsToAdd As List(Of MyDataGridViewRow), dgv As DataGridView, batchSize As Integer)
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(batchSize)

            Dim count As Integer
            Dim batch As MyDataGridViewRow()

            For index As Integer = 0 To itemsToAdd.Count - 1 Step batchSize
                count = Math.Min(batchSize, itemsToAdd.Count - index)
                batch = itemsToAdd.GetRange(index, count).ToArray()

                dgv.Invoke(Sub() dgv.Rows.AddRange(batch))
            Next
        End Sub

        Public Sub AddToBytesWrittenToDiskLock(intBytesWrittenToDisk As Integer)
            Threading.Interlocked.Add(longBytesWrittenToDisk, intBytesWrittenToDisk)

            If ParentForm IsNot Nothing AndAlso My.Settings.boolDebug Then
                ParentForm.Invoke(Sub() ParentForm.lblDataWrittenToDisk.Text = $"Data Written to Disk: {FileSizeToHumanSize(longBytesWrittenToDisk)}")
            End If
        End Sub

        Public Property AskOpenExplorer As Boolean
            Set(value As Boolean)
                My.Settings.AskOpenExplorer = value
                If ParentForm IsNot Nothing Then ParentForm.AskToOpenExplorerWhenSavingData.Checked = value
            End Set
            Get
                Return My.Settings.AskOpenExplorer
            End Get
        End Property

#If DEBUG Then
        Public Const boolDebugBuild As Boolean = True
#Else
        Public Const boolDebugBuild As Boolean = False
#End If

        Public Function TimespanToHMS(timeSpan As TimeSpan) As String
            If timeSpan.TotalMilliseconds < 1 Then Return "0s"
            If timeSpan < TimeSpan.Zero Then timeSpan = timeSpan.Duration()

            Dim parts As New List(Of String)

            If timeSpan.Days > 0 Then parts.Add($"{timeSpan.Days}d")
            If timeSpan.Hours > 0 Then parts.Add($"{timeSpan.Hours}h")
            If timeSpan.Minutes > 0 Then parts.Add($"{timeSpan.Minutes}m")
            If timeSpan.Seconds > 0 Then parts.Add($"{timeSpan.Seconds}s")

            If parts.Count() = 0 Then parts.Add($"{timeSpan.Milliseconds}ms")

            Dim strPartsSplitter As String = If(My.Settings.IncludeCommasInDHMS, ", ", " ")

            Return String.Join(strPartsSplitter, parts)
        End Function

        Public Function RemovePathFromExceptionString(strException As String) As String
            If String.IsNullOrWhiteSpace(strException) Then Return strException
            Return regexRemovePathFromExceptionString.Replace(strException, Function(m As Match) Path.GetFileName(m.Value))
        End Function

        Public Function ShowOpenWindowsExplorerDialog(strFileName As String) As TaskDialogButton
            Dim page As New TaskDialogPage With {
                .Caption = "Open Windows Explorer?",
                .Heading = "Data exported successfully.",
                .Text = $"""{strFileName}""{vbCrLf}{vbCrLf}Do you want to open Windows Explorer to the location of the file?",
                .SizeToContent = True,
                .Icon = New TaskDialogIcon(SystemIcons.Question),
                .Buttons = New TaskDialogButtonCollection From {
                    TaskDialogButton.Yes,
                    TaskDialogButton.No
                },
                .DefaultButton = TaskDialogButton.No,
                .Verification = New TaskDialogVerificationCheckBox With {
                    .Text = "Ask Every Time?",
                    .Checked = AskOpenExplorer
                }
            }

            SystemSounds.Exclamation.Play()
            Dim result As TaskDialogButton = TaskDialog.ShowDialog(page)

            AskOpenExplorer = page.Verification.Checked

            Return result
        End Function

        Public Sub LogErrorFromTryReadGzipFile(TryReadGZipFileResult As GZipCheckResult, strFileName As String)
            Select Case TryReadGZipFileResult
                Case GZipCheckResult.DecompressionFailed
                    SyslogParser.AddToLogList(Nothing, $"Unable to decompress GZIP file: {strFileName}")
                Case GZipCheckResult.FileNotFound
                    SyslogParser.AddToLogList(Nothing, $"File not found: {strFileName}")
                Case GZipCheckResult.NotGZip
                    SyslogParser.AddToLogList(Nothing, $"File is not a GZIP file: {strFileName}")
            End Select
        End Sub

        Public Enum GZipCheckResult
            NotGZip
            Success
            DecompressionFailed
            FileNotFound
        End Enum

        Public Function TryReadGZipFile(strPath As String, ByRef strFileContents As String) As GZipCheckResult
            strFileContents = String.Empty ' Initialize the output string to be empty before attempting to read the GZip file.

            If Not File.Exists(strPath) Then Return GZipCheckResult.FileNotFound ' Check if the file exists before attempting to read it, if it doesn't exist, return FileNotFound.

            Using fileStream As New FileStream(strPath, FileMode.Open, FileAccess.Read, FileShare.Read) ' Open the file stream with read access and allow other processes to read the file simultaneously.
                If fileStream.Length < 2 Then Return GZipCheckResult.NotGZip ' Check if the file is at least 2 bytes long, if not, return NotGZip.

                Dim headers(1) As Byte ' Create a byte array to hold the first two bytes of the file which are used to check for the GZip signature.
                If fileStream.Read(headers, 0, 2) < 2 Then Return GZipCheckResult.NotGZip ' Read the first two bytes of the file into the headers array, if less than 2 bytes are read, return NotGZip.

                Dim boolIsGZipFile As Boolean = headers(0) = &H1F AndAlso headers(1) = &H8B ' Check if the first two bytes match the GZip signature (1F 8B), if not, the variable boolIsGZipFile will be set to False.

                If Not boolIsGZipFile Then Return GZipCheckResult.NotGZip ' If the file is not a GZip file, return NotGZip.

                fileStream.Position = 0 ' Reset back to the beginning of the stream for decompression.

                ' Attempt to decompress the GZip file and read its contents into strFileContents, if any exception occurs during decompression, return DecompressionFailed.
                Try
                    ' Open a GZipStream for decompression and read the contents into strFileContents.
                    Using gzipStream As New Compression.GZipStream(fileStream, Compression.CompressionMode.Decompress)
                        ' Read the decompressed data into a string using a StreamReader.
                        Using streamReader As New StreamReader(gzipStream)
                            ' Read the entire decompressed content into strFileContents.
                            strFileContents = streamReader.ReadToEnd()
                        End Using
                    End Using

                    Return GZipCheckResult.Success ' If decompression is successful, return Success.
                Catch
                    Return GZipCheckResult.DecompressionFailed ' If any exception occurs during decompression, return DecompressionFailed.
                End Try
            End Using
        End Function

        Public Function SearchListView(strRuleBase As String, listViewCollection As ListView.ListViewItemCollection) As Boolean
            Return listViewCollection.Cast(Of ListViewItem).Any(Function(item As ListViewItem) item.SubItems(0).Text.Equals(strRuleBase, StringComparison.OrdinalIgnoreCase))
        End Function

        Public Sub GZIPCompressFile(strFilePath As String)
            If String.IsNullOrWhiteSpace(strFilePath) Then Exit Sub
            If Not File.Exists(strFilePath) Then Exit Sub

            ' Check if the file is already compressed with a .gz extension
            If Path.GetExtension(strFilePath).Equals(".gz", StringComparison.OrdinalIgnoreCase) Then
                ' Already compressed with .gz extension
                Exit Sub
            End If

            Dim strCompressedFilePath As String = strFilePath & ".gz" ' Create the compressed file path by appending ".gz" to the original file path.

            ' Now compress source file into .gz

            ' Open the source file for reading and create a new file for the compressed output. Use GZipStream to compress the data from the source file and write it to the destination file.
            Using sourceStream As FileStream = File.Open(strFilePath, FileMode.Open, FileAccess.Read, FileShare.Read)
                ' Create the destination file for the compressed output and use GZipStream to compress the data from the source file and write it to the destination file.
                Using destinationStream As FileStream = File.Create(strCompressedFilePath)
                    ' Create a GZipStream for compression and copy the data from the source stream to the GZipStream, which will compress the data and write it to the destination stream.
                    Using gzipStream As New Compression.GZipStream(destinationStream, Compression.CompressionLevel.Optimal)
                        ' Copy the data from the source stream to the GZipStream, which will compress the data and write it to the destination stream.
                        sourceStream.CopyTo(gzipStream)
                    End Using
                End Using
            End Using

            AddToBytesWrittenToDiskLock(New FileInfo(strCompressedFilePath).Length)

            ' Preserve timestamps (best-effort)
            Try
                File.SetCreationTimeUtc(strCompressedFilePath, File.GetCreationTimeUtc(strFilePath))
                File.SetLastWriteTimeUtc(strCompressedFilePath, File.GetLastWriteTimeUtc(strFilePath))
            Catch
                ' Ignore timestamp preservation failures
            End Try

            ' Remove the original file after successful compression
            File.Delete(strFilePath)
        End Sub

        Public Sub WriteFileAtomically(path As String, source As Stream)
            Dim tmpPath As String = path & ".tmp"

            Try
                If source.CanSeek Then source.Position = 0

                Using fileStream As New FileStream(tmpPath, FileMode.Create, FileAccess.Write, FileShare.None)
                    source.CopyTo(fileStream)
                End Using

                If File.Exists(path) Then
                    File.Replace(tmpPath, path, Nothing)
                Else
                    File.Move(tmpPath, path)
                End If

                AddToBytesWrittenToDiskLock(New FileInfo(path).Length)
            Catch
                ' Fail silently
            Finally
                Try
                    If File.Exists(tmpPath) Then File.Delete(tmpPath)
                Catch
                    ' Fail silently
                End Try
            End Try
        End Sub

        Public Sub WriteFileAtomically(path As String, contents As String)
            Dim tmpPath As String = path & ".tmp"

            Try
                File.WriteAllText(tmpPath, contents, Encoding.UTF8)

                If File.Exists(path) Then
                    File.Replace(tmpPath, path, Nothing)
                Else
                    File.Move(tmpPath, path)
                End If

                AddToBytesWrittenToDiskLock(New FileInfo(path).Length)
            Catch
                ' Fail silently
            Finally
                Try
                    If File.Exists(tmpPath) Then File.Delete(tmpPath)
                Catch
                    ' Fail silently
                End Try
            End Try
        End Sub

        Public Property NumberOfIgnoredLogs As Long
            Get
                If Not File.Exists(strPathToNumberOfIgnoredLogsFile) Then Return 0

                Dim strFileData As String = File.ReadAllText(strPathToNumberOfIgnoredLogsFile)
                Dim longResult As Long = 0

                If Long.TryParse(strFileData, longResult) Then
                    Return longResult
                Else
                    Return 0
                End If
            End Get
            Set(value As Long)
                WriteFileAtomically(strPathToNumberOfIgnoredLogsFile, value.ToString)
            End Set
        End Property

        Public Sub SetDoubleBufferingFlag(control As Control)
            If control Is Nothing Then Exit Sub
            Dim flags As Reflection.BindingFlags = Reflection.BindingFlags.NonPublic Or Reflection.BindingFlags.Instance
            Dim propInfo As Reflection.PropertyInfo = control.GetType().GetProperty("DoubleBuffered", flags)
            propInfo?.SetValue(control, True, Nothing)
        End Sub

        Public Function SaveColumnOrders(columns As DataGridViewColumnCollection) As Specialized.StringCollection
            Try
                Dim SpecializedStringCollection As New Specialized.StringCollection

                For Each column As DataGridViewColumn In columns
                    If TypeOf column Is DataGridViewTextBoxColumn Then
                        SpecializedStringCollection.Add(Newtonsoft.Json.JsonConvert.SerializeObject(New ColumnOrder With {.ColumnName = column.Name, .ColumnIndex = column.DisplayIndex}))
                    End If
                Next

                Return SpecializedStringCollection
            Catch ex As Exception
                Return New Specialized.StringCollection
            End Try
        End Function

        Public Sub LoadColumnOrders(ByRef columns As ListView.ColumnHeaderCollection, strToLoadFrom As String)
            Try
                If String.IsNullOrWhiteSpace(strToLoadFrom) Then Exit Sub

                Dim columnOrder As Integer() = Array.ConvertAll(strToLoadFrom.Split(","), Function(s As String) Integer.Parse(s))

                For i As Integer = 0 To Math.Min(columnOrder.Length - 1, columns.Count - 1)
                    columns(i).DisplayIndex = columnOrder(i)
                Next
            Catch
            End Try
        End Sub

        Public Function SaveColumnOrders(ByRef columns As ListView.ColumnHeaderCollection) As String
            Dim columnOrder As New List(Of Integer)

            For i As Integer = 0 To columns.Count - 1
                columnOrder.Add(columns(i).DisplayIndex)
            Next

            Return String.Join(",", columnOrder)
        End Function

        Public Sub SortByClickedColumn(ByRef ListView As ListView, intColumn As Integer, ByRef m_SortingColumn As ColumnHeader)
            ' Get the new sorting column.
            Dim new_sorting_column As ColumnHeader = ListView.Columns(intColumn)

            ' Figure out the new sorting order.
            Dim sort_order As SortOrder
            If m_SortingColumn Is Nothing Then
                ' New column. Sort ascending.
                sort_order = SortOrder.Ascending
            Else
                ' See if this is the same column.
                If new_sorting_column.Equals(m_SortingColumn) Then
                    ' Same column. Switch the sort order.
                    If m_SortingColumn.Text.StartsWith("> ") Then
                        sort_order = SortOrder.Descending
                    Else
                        sort_order = SortOrder.Ascending
                    End If
                Else
                    ' New column. Sort ascending.
                    sort_order = SortOrder.Ascending
                End If

                ' Remove the old sort indicator.
                m_SortingColumn.Text = m_SortingColumn.Text.Substring(2)
            End If

            ' Display the new sort order.
            m_SortingColumn = new_sorting_column
            m_SortingColumn.Text = If(sort_order = SortOrder.Ascending, "> " & m_SortingColumn.Text, "< " & m_SortingColumn.Text)

            ' Create a comparer.
            ListView.ListViewItemSorter = New listViewSorter.ListViewComparer(intColumn, sort_order)

            ' Sort.
            ListView.Sort()
        End Sub

        ''' <summary>
        ''' Swap the bytes of a 16-bit unsigned value (endian swap).
        ''' </summary>
        Private Function Swap16(value As UShort) As UShort
            ' Do the shifts in an unsigned 32-bit space then mask down to 16 bits.
            Dim widened As UInteger = value
            Dim swapped As UInteger = ((widened << 8) Or (widened >> 8)) And &HFFFFUI
            Return swapped
        End Function

        ''' <summary>
        ''' Returns True for a plausibly valid TCP/UDP port number (1..65535).
        ''' </summary>
        Private Function IsPlausiblePort(p As Integer) As Boolean
            Return p >= 1 AndAlso p <= 65535
        End Function

        ''' <summary>
        ''' Try to extract a port from a 32-bit DWORD that may contain the port in
        ''' either the low 16 bits or high 16 bits, and each 16-bit word may itself
        ''' be in host or swapped byte order. Uses a small heuristic to choose the best candidate.
        ''' </summary>
        Private Function GetPortFromDWORD(port As UInteger) As Integer
            ' helpful debug hex
            Dim rawHex As String = "0x" & port.ToString("X8")

            ' extract 16-bit halves
            Dim low16 As UShort = port And &HFFFFUI
            Dim high16 As UShort = (port >> 16) And &HFFFFUI

            ' possible decodings (as integers for IsPlausiblePort)
            Dim lowAsIs As Integer = low16
            Dim lowSwapped As Integer = Swap16(low16)
            Dim highAsIs As Integer = high16
            Dim highSwapped As Integer = Swap16(high16)

            ' Heuristic priority (keeps your original ordering intent):
            ' 1) If high16 != 0 => prefer highSwapped, then highAsIs
            ' 2) Else prefer lowAsIs (if nonzero & plausible)
            ' 3) Else try lowSwapped
            ' 4) Fallback: any plausible candidate in a consistent order
            If high16 <> 0 Then
                If IsPlausiblePort(highSwapped) Then
                    Return highSwapped
                ElseIf IsPlausiblePort(highAsIs) Then
                    Return highAsIs
                End If
            End If

            If lowAsIs <> 0 AndAlso IsPlausiblePort(lowAsIs) Then
                Return lowAsIs
            End If

            If lowSwapped <> 0 AndAlso IsPlausiblePort(lowSwapped) Then
                Return lowSwapped
            End If

            ' final fallback - try any plausible candidate in a deterministic order
            For Each cand In New Integer() {highSwapped, highAsIs, lowAsIs, lowSwapped}
                If IsPlausiblePort(cand) Then
                    Debug.WriteLine($"-> fallback chosen: {cand}")
                    Return cand
                End If
            Next

            Return 0
        End Function

        Private Function GetProcessByUdpPort(port As Integer, protocolType As AddressFamily) As Process
            Dim AF_INET As Integer = protocolType
            Dim bufferSize As Integer = 0

            ' Initial call to get required buffer size
            NativeMethod.NativeMethods.GetExtendedUdpTable(IntPtr.Zero, bufferSize, True, AF_INET, NativeMethod.UDP_TABLE_CLASS.UDP_TABLE_OWNER_PID, 0)
            Dim udpTablePtr As IntPtr = Marshal.AllocHGlobal(bufferSize)

            Try
                Dim result As UInteger = NativeMethod.NativeMethods.GetExtendedUdpTable(udpTablePtr, bufferSize, True, AF_INET, NativeMethod.UDP_TABLE_CLASS.UDP_TABLE_OWNER_PID, 0)

                If result <> 0 Then Return Nothing

                Dim numEntries As Integer = Marshal.ReadInt32(udpTablePtr)
                Dim rowPtr As IntPtr = IntPtr.Add(udpTablePtr, 4)
                Dim row As NativeMethod.MIB_UDPROW_OWNER_PID

                For i As Integer = 0 To numEntries - 1
                    row = Marshal.PtrToStructure(Of NativeMethod.MIB_UDPROW_OWNER_PID)(rowPtr)

                    If GetPortFromDWORD(row.localPort) = port Then Return Process.GetProcessById(row.owningPid)

                    rowPtr = IntPtr.Add(rowPtr, Marshal.SizeOf(Of NativeMethod.MIB_UDPROW_OWNER_PID)())
                Next
            Finally
                Marshal.FreeHGlobal(udpTablePtr)
            End Try

            Return Nothing
        End Function

        Private Function GetProcessByTcpPort(port As Integer, protocolType As AddressFamily) As Process
            Dim AF_INET As Integer = protocolType
            Dim bufferSize As Integer = 0

            ' First call to determine required buffer size
            NativeMethod.NativeMethods.GetExtendedTcpTable(IntPtr.Zero, bufferSize, True, AF_INET, NativeMethod.TCP_TABLE_CLASS.TCP_TABLE_OWNER_PID_ALL, 0)
            Dim tcpTablePtr As IntPtr = Marshal.AllocHGlobal(bufferSize)

            Try
                Dim result As UInteger = NativeMethod.NativeMethods.GetExtendedTcpTable(tcpTablePtr, bufferSize, True, AF_INET, NativeMethod.TCP_TABLE_CLASS.TCP_TABLE_OWNER_PID_ALL, 0)

                If result <> 0 Then Return Nothing

                Dim numEntries As Integer = Marshal.ReadInt32(tcpTablePtr)
                Dim rowPtr As IntPtr = IntPtr.Add(tcpTablePtr, 4)
                Dim row As NativeMethod.MIB_TCPROW_OWNER_PID

                For i As Integer = 0 To numEntries - 1
                    row = Marshal.PtrToStructure(Of NativeMethod.MIB_TCPROW_OWNER_PID)(rowPtr)

                    If GetPortFromDWORD(row.localPort) = port Then Return Process.GetProcessById(row.owningPid)

                    rowPtr = IntPtr.Add(rowPtr, Marshal.SizeOf(Of NativeMethod.MIB_TCPROW_OWNER_PID)())
                Next
            Finally
                Marshal.FreeHGlobal(tcpTablePtr)
            End Try

            Return Nothing
        End Function

        Public Function GetProcessByPort(protocolType As ProtocolType, intPort As Integer) As Process
            Dim processIPv4 As Process = Nothing
            Dim processIPv6 As Process = Nothing

            If protocolType = ProtocolType.Tcp Then
                processIPv4 = GetProcessByTcpPort(intPort, AddressFamily.InterNetwork)
                processIPv6 = GetProcessByTcpPort(intPort, AddressFamily.InterNetworkV6)
            ElseIf protocolType = ProtocolType.Udp Then
                processIPv4 = GetProcessByUdpPort(intPort, AddressFamily.InterNetwork)
                processIPv6 = GetProcessByUdpPort(intPort, AddressFamily.InterNetworkV6)
            End If

            If processIPv4 IsNot Nothing Then
                Return processIPv4
            ElseIf processIPv6 IsNot Nothing Then
                Return processIPv6
            Else
                Return Nothing
            End If
        End Function

        Public Sub ShowToastNotification(tipText As String, tipIcon As ToolTipIcon, strLogText As String, strLogDate As String, strSourceIP As String, strRawLogText As String, alertType As AlertType, rowGUID As Guid)
            Dim strIconPath As String = Nothing
            Dim notification As New ToastContentBuilder()

            notification.AddText(tipText)
            notification.SetToastDuration(If(My.Settings.NotificationLength = 0, ToastDuration.Short, ToastDuration.Long))

            If tipIcon = ToolTipIcon.Error Then
                strIconPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "error.png")
            ElseIf tipIcon = ToolTipIcon.Warning Then
                strIconPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "warning.png")
            ElseIf tipIcon = ToolTipIcon.Info Then
                strIconPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "info.png")
            End If

            If My.Settings.IncludeButtonsOnNotifications Then
                notification.AddButton(New ToastButton().SetContent("View Log").AddArgument("action", strViewLog).AddArgument("guid", rowGUID.ToString))
                notification.AddButton(New ToastButton().SetContent("Open SysLog").AddArgument("action", strOpenSysLog))
                If My.Settings.ShowCloseButtonOnNotifications Then notification.AddButton(New ToastButton().SetContent("Close").SetDismissActivation())
            Else
                notification.AddArgument("action", strOpenSysLog)
            End If

            If Not String.IsNullOrWhiteSpace(strIconPath) AndAlso File.Exists(strIconPath) Then notification.AddAppLogoOverride(New Uri(strIconPath), ToastGenericAppLogoCrop.Circle)

            notification.Show()
        End Sub

        Public Sub LoadColumnOrders(ByRef columns As DataGridViewColumnCollection, ByRef specializedStringCollection As Specialized.StringCollection)
            Try
                Dim columnOrder As ColumnOrder
                Dim jsonSerializerSettings As New Newtonsoft.Json.JsonSerializerSettings With {.MissingMemberHandling = Newtonsoft.Json.MissingMemberHandling.Error}

                If specializedStringCollection IsNot Nothing AndAlso specializedStringCollection.Count <> 0 Then
                    Try
                        For Each item As String In specializedStringCollection
                            columnOrder = Newtonsoft.Json.JsonConvert.DeserializeObject(Of ColumnOrder)(item, jsonSerializerSettings)
                            columns(columnOrder.ColumnName).DisplayIndex = columnOrder.ColumnIndex
                        Next
                    Catch ex As Newtonsoft.Json.JsonSerializationException
                        specializedStringCollection = Nothing
                    End Try
                End If
            Catch ex As Exception
            End Try
        End Sub

        Public Function ConvertListOfStringsToString(input As List(Of String), Optional boolUseOnlyOneLine As Boolean = False) As String
            If input.Count = 1 Then Return input(0)

            If boolUseOnlyOneLine OrElse input.Count >= 6 Then
                If input.Count = 2 Then
                    Return $"{input(0)} and {input(1)}"
                Else
                    Return $"{String.Join(", ", input.Take(input.Count - 1))}, and {input.Last()}"
                End If
            Else
                ' For lists with more than 6 items, and if not using only one line
                Dim stringBuilder As New StringBuilder()

                For Each item As String In input
                    stringBuilder.AppendLine(item)
                Next

                Return stringBuilder.ToString().Trim()
            End If
        End Function

        Public Function CopyTextToWindowsClipboard(strTextToBeCopiedToClipboard As String, strErrorMessageTitle As String) As Boolean
            Try
                Clipboard.SetDataObject(strTextToBeCopiedToClipboard, True, 5, 200)
                Return True
            Catch ex As Exception
                MsgBox("Unable to open Windows Clipboard to copy text to it.", MsgBoxStyle.Critical, strErrorMessageTitle)
                Return False
            End Try
        End Function

        Public Function ToIso8601Format(dateTime As Date) As String
            ' Ensure the DateTime is in UTC
            Dim utcDateTime As Date = dateTime.ToUniversalTime()

            ' Convert to ISO 8601 format with UTC time zone designator (Z)
            Return utcDateTime.ToString("yyyy-MM-ddTHH:mm:ss:fffZ", Globalization.CultureInfo.InvariantCulture)
        End Function

        Public Function GetIPv4Address(ipv6Address As IPAddress) As IPAddress
            If ipv6Address.AddressFamily = AddressFamily.InterNetworkV6 AndAlso ipv6Address.IsIPv4MappedToIPv6 Then Return ipv6Address.MapToIPv4()
            Return ipv6Address
        End Function

        Public Function GetGoodTextColorBasedUponBackgroundColor(background As Color) As Color
            Dim luminance As Double = (0.299 * background.R) + (0.587 * background.G) + (0.114 * background.B)
            Return If(luminance < 128, Color.White, Color.Black)
        End Function

        Public Function FileSizeToHumanSize(size As Long, Optional roundToNearestWholeNumber As Boolean = False) As String
            Dim result As String
            Dim shortRoundNumber As Short = If(roundToNearestWholeNumber, 0, 2)

            If size <= (2 ^ 10) Then
                result = $"{size} Bytes"
            ElseIf size > (2 ^ 10) And size <= (2 ^ 20) Then
                result = $"{MyRoundingFunction(size / (2 ^ 10), shortRoundNumber)} KBs"
            ElseIf size > (2 ^ 20) And size <= (2 ^ 30) Then
                result = $"{MyRoundingFunction(size / (2 ^ 20), shortRoundNumber)} MBs"
            ElseIf size > (2 ^ 30) And size <= (2 ^ 40) Then
                result = $"{MyRoundingFunction(size / (2 ^ 30), shortRoundNumber)} GBs"
            ElseIf size > (2 ^ 40) And size <= (2 ^ 50) Then
                result = $"{MyRoundingFunction(size / (2 ^ 40), shortRoundNumber)} TBs"
            ElseIf size > (2 ^ 50) And size <= (2 ^ 60) Then
                result = $"{MyRoundingFunction(size / (2 ^ 50), shortRoundNumber)} PBs"
            ElseIf size > (2 ^ 60) And size <= (2 ^ 70) Then
                result = $"{MyRoundingFunction(size / (2 ^ 60), shortRoundNumber)} EBs"
            Else
                result = "(None)"
            End If

            Return result
        End Function

        Public Function MyRoundingFunction(value As Double, digits As Integer) As String
            If digits < 0 Then Throw New ArgumentException("The number of digits must be non-negative.", NameOf(digits))

            If digits = 0 Then
                Return Math.Round(value, digits).ToString
            Else
                Return Math.Round(value, digits).ToString("0." & New String("0", digits))
            End If
        End Function

        Public Sub CenterFormOverParent(parent As Form, child As Form)
            Dim parentCenterX As Integer = parent.Left + (parent.Width \ 2)
            Dim parentCenterY As Integer = parent.Top + (parent.Height \ 2)

            Dim childLeft As Integer = parentCenterX - (child.Width \ 2)
            Dim childTop As Integer = parentCenterY - (child.Height \ 2)

            child.Location = New Point(childLeft, childTop)
        End Sub

        Public Function IsRegexPatternValid(pattern As String) As Boolean
            Try
                Dim regex As New Regex(pattern)
                Return True
            Catch ex As ArgumentException
                Return False
            End Try
        End Function

        Private Function GetLocalIPAddress() As IPAddress
            Dim networkInterfaces As NetworkInterface() = NetworkInterface.GetAllNetworkInterfaces()

            If networkInterfaces IsNot Nothing AndAlso networkInterfaces.Length() <> 0 Then
                For Each ni As NetworkInterface In networkInterfaces
                    If ni IsNot Nothing AndAlso ni.OperationalStatus = OperationalStatus.Up AndAlso ni.NetworkInterfaceType <> NetworkInterfaceType.Loopback AndAlso ni.NetworkInterfaceType <> NetworkInterfaceType.Tunnel Then
                        If ni.GetIPProperties().UnicastAddresses.Count() <> 0 Then
                            For Each ip As UnicastIPAddressInformation In ni.GetIPProperties().UnicastAddresses
                                If ip.Address.AddressFamily = AddressFamily.InterNetwork Then Return ip.Address
                            Next
                        End If
                    End If
                Next
            End If

            Throw New Exception("No active network adapter with a matching IP address found.")
        End Function

        Public Sub SendMessageToSysLogServer(strMessage As String, intPort As Integer)
            Try
                Using udpClient As New UdpClient()
                    udpClient.Connect(GetLocalIPAddress(), intPort)
                    Dim data As Byte() = Encoding.UTF8.GetBytes(strMessage)
                    udpClient.Send(data, data.Length)
                End Using
            Catch ex As Exception
            End Try
        End Sub

        Public Sub SendMessageToTCPSysLogServer(strMessage As String, intPort As Integer)
            Try
                Using tcpClient As New TcpClient()
                    tcpClient.Connect(GetLocalIPAddress(), intPort)

                    Using networkStream As NetworkStream = tcpClient.GetStream()
                        Dim data As Byte() = Encoding.UTF8.GetBytes(strMessage)
                        networkStream.Write(data, 0, data.Length)
                    End Using
                End Using
            Catch ex As Exception
            End Try
        End Sub

        Public Sub SendMessageToSysLogServer(strMessage As String, strDestinationIP As String, intPort As Integer)
            Try
                Using udpClient As New UdpClient()
                    udpClient.Connect(strDestinationIP, intPort)
                    Dim data As Byte() = Encoding.UTF8.GetBytes(strMessage)
                    udpClient.Send(data, data.Length)
                End Using
            Catch ex As SocketException
            End Try
        End Sub

        Public Function SanitizeForCSV(input As String) As String
            If String.IsNullOrWhiteSpace(input) Then
                Return ""
            Else
                If input.Contains(strQuote) Then input = input.Replace(strQuote, strQuote & strQuote)
                If input.Contains(","c) OrElse input.Contains(" "c) OrElse input.Contains(strQuote) Then input = $"{strQuote}{input}{strQuote}"
                input = input.Replace(vbCrLf, "\n").Replace(vbCr, "\n").Replace(vbLf, "\n")
                Return input
            End If
        End Function

        Public Function VerifyWindowLocation(point As Point, ByRef window As Form) As Point
            Dim screen As Screen = Screen.FromPoint(point) ' Get the screen based on the new window location

            Dim windowBounds As New Rectangle(point.X, point.Y, window.Width, window.Height)
            Dim screenBounds As Rectangle = screen.WorkingArea

            ' Ensure the window is at least partially on the screen
            If windowBounds.IntersectsWith(screenBounds) Then
                Return point
            Else
                ' Adjust the window to a default location if it is completely off-screen
                Return New Point(screenBounds.Left, screenBounds.Top)
            End If
        End Function

        Public Sub SelectFileInWindowsExplorer(strFullPath As String)
            If Not String.IsNullOrEmpty(strFullPath) AndAlso File.Exists(strFullPath) Then
                Dim pidlList As IntPtr = NativeMethod.NativeMethods.ILCreateFromPathW(strFullPath)

                If Not pidlList.Equals(IntPtr.Zero) Then
                    Try
                        NativeMethod.NativeMethods.SHOpenFolderAndSelectItems(pidlList, 0, IntPtr.Zero, 0)
                    Finally
                        NativeMethod.NativeMethods.ILFree(pidlList)
                    End Try
                End If
            End If
        End Sub
    End Module
End Namespace