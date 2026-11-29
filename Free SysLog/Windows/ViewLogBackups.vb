Imports System.ComponentModel
Imports System.IO
Imports System.Text.RegularExpressions
Imports System.Threading
Imports System.Threading.Tasks
Imports Free_SysLog.SupportCode
Imports Free_SysLog.ThreadSafetyLists
Imports Microsoft.VisualBasic.Logging

Public Class ViewLogBackups
    Public MyParentForm As Form1
    Public currentLogs As List(Of SavedData)
    Private boolDoneLoading As Boolean = False
    Public intSortColumnIndex As Integer = 0 ' Define intColumnNumber at class level
    Public sortOrder As SortOrder = SortOrder.Ascending ' Define soSortOrder at class level
    Private startDate As Date = Date.MinValue
    Private endDate As Date = Date.MaxValue
    Private dateMinimumFromLoadingFiles As Date = Date.MinValue

    Private Sub Logs_ColumnHeaderMouseClick(sender As Object, e As DataGridViewCellMouseEventArgs) Handles FileList.ColumnHeaderMouseClick
        If e.Button = MouseButtons.Left Then
            ' Disable user sorting
            FileList.AllowUserToOrderColumns = False

            Dim column As DataGridViewColumn = FileList.Columns(e.ColumnIndex)
            intSortColumnIndex = e.ColumnIndex

            If sortOrder = SortOrder.Descending Then
                sortOrder = SortOrder.Ascending
            ElseIf sortOrder = SortOrder.Ascending Then
                sortOrder = SortOrder.Descending
            Else
                sortOrder = SortOrder.Ascending
            End If

            colHidden.HeaderCell.SortGlyphDirection = SortOrder.None
            ColFileName.HeaderCell.SortGlyphDirection = SortOrder.None
            ColFileSize.HeaderCell.SortGlyphDirection = SortOrder.None

            FileList.Columns(e.ColumnIndex).HeaderCell.SortGlyphDirection = sortOrder

            InitializeMyDataGridViewFileRowComparer.InitializeMyDataGridViewFileRowComparer(FileList, column.Index, sortOrder)
        End If
    End Sub

    Private Function GetEntryCount(strFileName As String) As (intCount As Integer, longUncompressedFileSize As Long)
        Try
            Dim strFileContents As String = String.Empty ' Initialize the variable to hold the file contents

            ' Check if the file is a GZip file and read it accordingly
            If Path.GetExtension(strFileName).Equals(".gz", StringComparison.OrdinalIgnoreCase) Then
                Dim TryReadGZipFileResult As GZipCheckResult = TryReadGZipFile(strFileName, strFileContents)

                If TryReadGZipFileResult = GZipCheckResult.Success Then
                    ' If the file is a GZip file, deserialize the contents and return the count and uncompressed size
                    Return (Newtonsoft.Json.JsonConvert.DeserializeObject(Of List(Of SavedData))(strFileContents, JSONDecoderSettingsForLogFiles).Count, System.Text.Encoding.UTF8.GetByteCount(strFileContents))
                Else
                    LogErrorFromTryReadGzipFile(TryReadGZipFileResult, strFileName)

                    ' Return -1 for the count and -1 for the uncompressed file size to indicate an error occurred.
                    Return (-1, -1)
                End If
            Else
                ' If the file is not a GZip file, read it normally and deserialize the contents
                Using fileStream As New StreamReader(strFileName)
                    ' Read the entire file contents and deserialize it to get the count and return an uncompressed file size of -1 since it's not a GZip file.
                    Return (Newtonsoft.Json.JsonConvert.DeserializeObject(Of List(Of SavedData))(fileStream.ReadToEnd.Trim, JSONDecoderSettingsForLogFiles).Count, -1)
                End Using
            End If
        Catch ex As Exception
            ' If an error occurs while reading the file or deserializing it, log the error.
            SyslogParser.AddToLogList(Nothing, $"GetEntryCount failed for '{strFileName}': {ex.Message}")

            ' Return -1 for the count and -1 for the uncompressed file size to indicate an error occurred.
            Return (-1, -1)
        End Try
    End Function

    Private Sub LoadFileList(intReselectItem As Integer)
        Dim filesInDirectory As FileInfo() = New DirectoryInfo(strPathToDataBackupFolder).GetFiles()
        Dim threadSafeListOfDataGridViewRows As New ThreadSafeList(Of DataGridViewRow)
        Dim intFileCount, intHiddenFileCount As Integer
        Dim longTotalLogCount, longUsedDiskSpace, longUsedDiskSpaceIncludingHidden As Long
        Dim intNumberOfCompressedFiles As Integer = 0
        Dim dateMinimumLockObject As New Object
        Dim stopwatch As Stopwatch = Stopwatch.StartNew

        dateMinimumFromLoadingFiles = Date.MinValue
        startDate = Date.MinValue
        endDate = Date.MaxValue

        btnClearDateLimit.Invoke(Sub()
                                     btnClearDateLimit.Enabled = False
                                     ToolTip.SetToolTip(btnLimitByDate, "")
                                 End Sub)

        Parallel.ForEach(filesInDirectory, parallelForEachLoopOptions, Sub(file As FileInfo)
                                                                           Interlocked.Add(longUsedDiskSpaceIncludingHidden, file.Length)

                                                                           Dim boolIsHidden As Boolean = (file.Attributes And FileAttributes.Hidden) = FileAttributes.Hidden

                                                                           If boolIsHidden Then Interlocked.Increment(intHiddenFileCount)

                                                                           If Not ChkShowHidden.Checked And boolIsHidden Then
                                                                               Exit Sub
                                                                           End If

                                                                           SyncLock dateMinimumLockObject
                                                                               If dateMinimumFromLoadingFiles = Date.MinValue OrElse file.LastWriteTime < dateMinimumFromLoadingFiles Then
                                                                                   dateMinimumFromLoadingFiles = file.LastWriteTime
                                                                               End If
                                                                           End SyncLock

                                                                           Interlocked.Add(longUsedDiskSpace, file.Length)

                                                                           Dim GetEntryCountResults As (intCount As Integer, longUncompressedFileSize As Long) = GetEntryCount(file.FullName)

                                                                           If GetEntryCountResults.intCount <> -1 Then
                                                                               Interlocked.Add(longTotalLogCount, GetEntryCountResults.intCount)
                                                                               Interlocked.Increment(intFileCount)

                                                                               Dim row As New MyDataGridViewFileRow()

                                                                               With row
                                                                                   .CreateCells(FileList)
                                                                                   .fileDate = file.CreationTime
                                                                                   .fileSize = file.Length
                                                                                   .entryCount = GetEntryCountResults.intCount
                                                                                   .Cells(0).Value = file.Name
                                                                                   .Cells(0).Style.Alignment = DataGridViewContentAlignment.MiddleLeft

                                                                                   .Cells(1).Value = $"{file.LastWriteTime:D} {file.LastWriteTime:T}"

                                                                                   .Cells(3).Value = $"{GetEntryCountResults.intCount:N0}"
                                                                                   .Cells(3).Style.Alignment = DataGridViewContentAlignment.MiddleCenter

                                                                                   .Cells(4).Value = If(boolIsHidden, "Yes", "No")
                                                                                   .Cells(4).Style.Alignment = DataGridViewContentAlignment.MiddleCenter

                                                                                   .DefaultCellStyle.Padding = New Padding(0, 2, 0, 2)
                                                                               End With

                                                                               For Each cell As DataGridViewCell In row.Cells
                                                                                   cell.Style.Font = My.Settings.font
                                                                               Next

                                                                               row.Cells(2).Style.Alignment = DataGridViewContentAlignment.MiddleCenter

                                                                               If file.Extension.Equals(".gz", StringComparison.OrdinalIgnoreCase) Then
                                                                                   row.Cells(2).Value = FileSizeToHumanSize(file.Length)

                                                                                   Try
                                                                                       If ChkShowCompressionSizeDifference.Checked AndAlso GetEntryCountResults.longUncompressedFileSize <> -1 Then
                                                                                           If ChkShowCompressionSizeDifferencePercentage.Checked Then
                                                                                               row.Cells(2).Value &= $" ({FileSizeToHumanSize(GetEntryCountResults.longUncompressedFileSize)}"
                                                                                               If GetEntryCountResults.longUncompressedFileSize > 0 Then row.Cells(2).Value &= $", {100 - (file.Length / GetEntryCountResults.longUncompressedFileSize * 100):F2}% compression"
                                                                                               row.Cells(2).Value &= ")"
                                                                                           Else
                                                                                               row.Cells(2).Value &= $" ({FileSizeToHumanSize(GetEntryCountResults.longUncompressedFileSize)})"
                                                                                           End If
                                                                                       End If
                                                                                   Catch ex As Exception
                                                                                       SyslogParser.AddToLogList(Nothing, $"Compression size display failed for '{file.FullName}': {ex.Message}")
                                                                                   End Try

                                                                                   Interlocked.Increment(intNumberOfCompressedFiles)
                                                                               Else
                                                                                   row.Cells(2).Value = FileSizeToHumanSize(file.Length)
                                                                               End If

                                                                               threadSafeListOfDataGridViewRows.Add(row)
                                                                           End If
                                                                       End Sub)

        Invoke(Sub()
                   Dim listOfDataGridViewRows As List(Of DataGridViewRow) = threadSafeListOfDataGridViewRows.GetSnapshot.OrderBy(Function(row As MyDataGridViewFileRow) row.fileDate).ToList()
                   threadSafeListOfDataGridViewRows = Nothing

                   If ChkShowCompressionSizeDifference.Checked And intNumberOfCompressedFiles <> 0 Then
                       ColFileSize.HeaderText = "File Size (Un-Compressed Size)"
                   Else
                       ColFileSize.HeaderText = "File Size"
                   End If

                   If My.Settings.font IsNot Nothing Then
                       FileList.DefaultCellStyle.Font = My.Settings.font
                       FileList.ColumnHeadersDefaultCellStyle.Font = My.Settings.font
                   End If

                   FileList.SuspendLayout()
                   FileList.Rows.Clear()
                   FileList.Rows.AddRange(listOfDataGridViewRows.ToArray())
                   FileList.ResumeLayout()

                   lblNumberOfFiles.Text = $"Number of Files: {intFileCount:N0}"

                   If longUsedDiskSpace = longUsedDiskSpaceIncludingHidden Then
                       LblTotalDiskSpace.Text = $"Total Disk Space Used: {FileSizeToHumanSize(longUsedDiskSpace)}"
                   Else
                       LblTotalDiskSpace.Text = $"Total Disk Space Used: {FileSizeToHumanSize(longUsedDiskSpace)} (Including Hidden Files: {FileSizeToHumanSize(longUsedDiskSpaceIncludingHidden)})"
                   End If

                   lblTotalNumberOfLogs.Text = $"Total Number of Logs: {longTotalLogCount:N0}"

                   If ChkShowHidden.Checked Then
                       lblNumberOfHiddenFiles.Visible = False
                   Else
                       lblNumberOfHiddenFiles.Visible = intHiddenFileCount > 0
                       lblNumberOfHiddenFiles.Text = $"Number of Hidden Files: {intHiddenFileCount:N0}"
                   End If

                   FileList.ClearSelection()

                   If intReselectItem <> -1 AndAlso intReselectItem < FileList.Rows.Count Then
                       FileList.Rows(intReselectItem).Selected = True
                       FileList.FirstDisplayedScrollingRowIndex = intReselectItem
                   End If

                   lblTimeTakenToLoadData.Text = $"Time Taken to Load Data: {stopwatch.ElapsedMilliseconds}ms"
               End Sub)
    End Sub

    Private Sub DataGridView1_CellPainting(sender As Object, e As DataGridViewCellPaintingEventArgs) Handles FileList.CellPainting
        If e.RowIndex = -1 AndAlso (e.ColumnIndex = colHidden.Index Or e.ColumnIndex = colEntryCount.Index Or e.ColumnIndex = ColFileSize.Index) Then
            e.Paint(e.CellBounds, DataGridViewPaintParts.All And Not DataGridViewPaintParts.ContentForeground)
            TextRenderer.DrawText(e.Graphics, e.FormattedValue.ToString(), e.CellStyle.Font, e.CellBounds, e.CellStyle.ForeColor, TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter)
            e.Handled = True
        End If
    End Sub

    Private Sub ViewLogBackups_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        colHidden.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
        colEntryCount.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter

        ChkIgnoreSearchResultsLimits.Checked = My.Settings.IgnoreSearchResultLimits
        Dim flags As Reflection.BindingFlags = Reflection.BindingFlags.NonPublic Or Reflection.BindingFlags.Instance Or Reflection.BindingFlags.SetProperty
        Dim propInfo As Reflection.PropertyInfo = GetType(DataGridView).GetProperty("DoubleBuffered", flags)
        propInfo?.SetValue(FileList, True, Nothing)

        FileList.AlternatingRowsDefaultCellStyle = New DataGridViewCellStyle() With {.BackColor = My.Settings.searchColor, .ForeColor = GetGoodTextColorBasedUponBackgroundColor(My.Settings.searchColor)}
        FileList.DefaultCellStyle = New DataGridViewCellStyle() With {.WrapMode = DataGridViewTriState.True}
        FileList.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders

        ColFileDate.Width = My.Settings.ColViewLogBackupsFileDate
        ColFileName.Width = My.Settings.ColViewLogBackupsFileName
        ColFileSize.Width = My.Settings.ColViewLogBackupsFileSize
        colEntryCount.Width = My.Settings.viewLogBackupsEntryCountColumnSize
        colHidden.Width = My.Settings.viewLogBackupsHiddenColumnSize

        ChkShowCompressionSizeDifference.Checked = My.Settings.ShowCompressionSizeDifference
        ChkShowCompressionSizeDifferencePercentage.Enabled = ChkShowCompressionSizeDifference.Checked
        ChkShowCompressionSizeDifferencePercentage.Checked = My.Settings.ShowCompressionSizeDifferencePercentage

        LoadColumnOrders(FileList.Columns, My.Settings.fileListColumnOrder)

        ColFileDate.HeaderCell.SortGlyphDirection = SortOrder.Ascending

        colHidden.Visible = My.Settings.boolShowHiddenFilesOnViewLogBackyupsWindow
        ChkShowHidden.Checked = My.Settings.boolShowHiddenFilesOnViewLogBackyupsWindow
        ChkLogFileDeletions.Checked = My.Settings.LogFileDeletions
        Size = My.Settings.ViewLogBackupsSize
        CenterFormOverParent(MyParentForm, Me)
        ThreadPool.QueueUserWorkItem(Sub() LoadFileList(-1))
        FileList.EnableHeadersVisualStyles = False
        boolDoneLoading = True
    End Sub

    Private Sub FileList_DoubleClick(sender As Object, e As EventArgs) Handles FileList.DoubleClick
        Dim hitTest As DataGridView.HitTestInfo = FileList.HitTest(FileList.PointToClient(MousePosition).X, FileList.PointToClient(MousePosition).Y)
        If hitTest.Type = DataGridViewHitTestType.Cell And hitTest.RowIndex <> -1 Then BtnView.PerformClick()
    End Sub

    Private Sub BtnView_Click(sender As Object, e As EventArgs) Handles BtnView.Click
        If FileList.SelectedRows.Count > 0 Then
            Dim fileName As String = Path.Combine(strPathToDataBackupFolder, FileList.SelectedRows(0).Cells(0).Value)

            If File.Exists(fileName) Then
                Dim searchResultsWindow As New IgnoredLogsAndSearchResults(Me, IgnoreOrSearchWindowDisplayMode.viewer) With {.MainProgramForm = MyParentForm, .Icon = Icon, .Text = "Log Viewer", .strFileToLoad = fileName, .boolLoadExternalData = True}
                searchResultsWindow.ChkColLogsAutoFill.Checked = My.Settings.colLogAutoFill
                searchResultsWindow.ShowDialog(Me)
            End If
        End If
    End Sub

    Private Sub FileList_Click(sender As Object, e As EventArgs) Handles FileList.Click
        If FileList.SelectedRows.Count > 0 Then
            BtnDelete.Enabled = True
            BtnView.Enabled = FileList.SelectedRows.Count <= 1
        Else
            BtnDelete.Enabled = False
            BtnView.Enabled = False
        End If
    End Sub

    Private Sub BtnDelete_Click(sender As Object, e As EventArgs) Handles BtnDelete.Click
        If FileList.SelectedRows.Count > 0 Then
            If FileList.SelectedRows.Count = 1 Then
                Dim fileName As String = Path.Combine(strPathToDataBackupFolder, FileList.SelectedRows(0).Cells(0).Value)

                If ManagedMessageBox.Show($"Are you sure you want to delete the file named ""{FileList.SelectedRows(0).Cells(0).Value}""?", MsgBoxStyle.Question + MsgBoxStyle.YesNo + MsgBoxStyle.DefaultButton2, Text) = MsgBoxResult.Yes Then
                    File.Delete(fileName)

                    If ChkLogFileDeletions.Checked Then SyslogParser.AddToLogList(Nothing, $"The user deleted ""{FileList.SelectedRows(0).Cells(0).Value}"" from the log backups folder.")

                    ThreadPool.QueueUserWorkItem(Sub() LoadFileList(-1))
                End If
            Else
                Dim msgBoxText As String = "Are you sure you want to delete the following files?" & vbCrLf & vbCrLf
                Dim listOfFilesThatAreToBeDeleted As New List(Of String)

                For Each item As MyDataGridViewFileRow In FileList.SelectedRows
                    listOfFilesThatAreToBeDeleted.Add(item.Cells(0).Value)
                Next

                Dim listOfFilesThatAreToBeDeletedInHumanReadableFormat As String = ConvertListOfStringsToString(listOfFilesThatAreToBeDeleted, True)

                msgBoxText &= listOfFilesThatAreToBeDeletedInHumanReadableFormat

                If ManagedMessageBox.Show(msgBoxText.Trim, MsgBoxStyle.Question + MsgBoxStyle.YesNo + MsgBoxStyle.DefaultButton2, Text) = MsgBoxResult.Yes Then
                    Dim strDeletedFilesLog As String = $"The user deleted the following {FileList.SelectedRows.Count} files from the log backups folder..."

                    For Each item As MyDataGridViewFileRow In FileList.SelectedRows
                        File.Delete(Path.Combine(strPathToDataBackupFolder, item.Cells(0).Value))
                    Next

                    strDeletedFilesLog &= vbCrLf & listOfFilesThatAreToBeDeletedInHumanReadableFormat

                    If ChkLogFileDeletions.Checked Then SyslogParser.AddToLogList(Nothing, strDeletedFilesLog.ToString)

                    ThreadPool.QueueUserWorkItem(Sub() LoadFileList(-1))
                End If
            End If
        End If
    End Sub

    Private Sub ViewLogBackups_KeyUp(sender As Object, e As KeyEventArgs) Handles Me.KeyUp
        If e.KeyCode = Keys.F5 Then
            ThreadPool.QueueUserWorkItem(Sub() LoadFileList(-1))
        ElseIf e.KeyCode = Keys.Delete Then
            BtnDelete.PerformClick()
        End If
    End Sub

    Private Sub BtnRefresh_Click(sender As Object, e As EventArgs) Handles BtnRefresh.Click
        Dim intOldIndex As Integer = -1
        If FileList.SelectedRows.Count > 0 Then intOldIndex = FileList.SelectedRows(0).Index
        ThreadPool.QueueUserWorkItem(Sub() LoadFileList(intOldIndex))
    End Sub

    Private Sub ViewLogBackups_ResizeEnd(sender As Object, e As EventArgs) Handles Me.ResizeEnd
        If boolDoneLoading Then My.Settings.ViewLogBackupsSize = Size
    End Sub

    Private Function ShowMessageOnUIThread(message As String, style As MsgBoxStyle, title As String) As MsgBoxResult
        If InvokeRequired Then
            Dim showMessage As Func(Of MsgBoxResult) = Function() ShowMessageOnUIThread(message, style, title)
            Return Invoke(showMessage)
        End If

        Return ManagedMessageBox.Show(message, style, title)
    End Function

    Private Sub BtnSearch_Click(sender As Object, e As EventArgs) Handles BtnSearch.Click
        If String.IsNullOrWhiteSpace(TxtSearchTerms.Text) Then
            ManagedMessageBox.Show("You must provide something to search for.", MsgBoxStyle.Critical, Text)
            Exit Sub
        End If

        Dim boolIsRegexSearch As Boolean = ChkRegExSearch.Checked
        Dim boolIsCaseInsensitiveSearch As Boolean = ChkCaseInsensitiveSearch.Checked
        Dim strLimitBy As String = boxLimitBy.Text
        Dim strLimiter As String = boxLimiter.Text
        Dim strSearchTerms As String = TxtSearchTerms.Text
        Dim boolShowSearchResults As Boolean = True
        Dim boolDoesLogMatchLimitedSearch As Boolean = True
        Dim listOfSearchResults As New HashSet(Of MyDataGridViewRow)()
        Dim listOfSearchResults2 As New List(Of MyDataGridViewRow)
        Dim searchResultsWindow As New IgnoredLogsAndSearchResults(Me, IgnoreOrSearchWindowDisplayMode.search) With {.MainProgramForm = MyParentForm, .Icon = Icon, .Text = "Search Results"}
        searchResultsWindow.ChkColLogsAutoFill.Checked = My.Settings.colLogAutoFill
        Dim boolSearchLogText As Boolean = radSearchLogText.Checked
        Dim strDataToSearch2 As String = String.Empty

        If My.Settings.font IsNot Nothing Then searchResultsWindow.Logs.DefaultCellStyle.Font = My.Settings.font

        BtnSearch.Enabled = False

        If Not boolIsRegexSearch Then strSearchTerms = Regex.Escape(strSearchTerms)

        Dim worker As New BackgroundWorker()
        Dim stopwatch As Stopwatch = Stopwatch.StartNew

        AddHandler worker.DoWork, Sub()
                                      Try
                                          Dim regExOptions As RegexOptions = If(boolIsCaseInsensitiveSearch, RegexOptions.Compiled + RegexOptions.IgnoreCase, RegexOptions.Compiled)
                                          Dim regexCompiledObject As Regex = New Regex(strSearchTerms, regExOptions)

                                          Dim filesInDirectory As FileInfo()

                                          If ChkShowHidden.Checked Then
                                              filesInDirectory = New DirectoryInfo(strPathToDataBackupFolder).GetFiles()
                                          Else
                                              filesInDirectory = New DirectoryInfo(strPathToDataBackupFolder).GetFiles().Where(Function(fileinfo As FileInfo) (fileinfo.Attributes And FileAttributes.Hidden) <> FileAttributes.Hidden).ToArray
                                          End If

                                          Dim myDataGridRow As MyDataGridViewRow
                                          Dim boolSearchByDate As Boolean = Not startDate.Equals(Date.MinValue) And Not endDate.Equals(Date.MaxValue)

                                          Parallel.ForEach(filesInDirectory, parallelForEachLoopOptions, Sub(file As FileInfo)
                                                                                                             Dim dataFromFile As New List(Of SavedData)
                                                                                                             Dim strDataToSearch As String = String.Empty

                                                                                                             If boolSearchByDate AndAlso (file.LastWriteTime < startDate OrElse file.LastWriteTime > endDate) Then
                                                                                                                 Exit Sub
                                                                                                             End If

                                                                                                             Dim strFileContents As String = String.Empty

                                                                                                             If file.Extension.Equals(".gz", StringComparison.OrdinalIgnoreCase) Then
                                                                                                                 Dim TryReadGZipFileResult As GZipCheckResult = TryReadGZipFile(file.FullName, strFileContents)

                                                                                                                 If TryReadGZipFileResult = GZipCheckResult.Success Then
                                                                                                                     dataFromFile = Newtonsoft.Json.JsonConvert.DeserializeObject(Of List(Of SavedData))(strFileContents, JSONDecoderSettingsForLogFiles)
                                                                                                                 Else
                                                                                                                     LogErrorFromTryReadGzipFile(TryReadGZipFileResult, file.FullName)
                                                                                                                 End If
                                                                                                             Else
                                                                                                                 Using fileStream As New StreamReader(file.FullName)
                                                                                                                     dataFromFile = Newtonsoft.Json.JsonConvert.DeserializeObject(Of List(Of SavedData))(fileStream.ReadToEnd.Trim, JSONDecoderSettingsForLogFiles)
                                                                                                                 End Using
                                                                                                             End If

                                                                                                             If dataFromFile.Any() Then
                                                                                                                 For Each item As SavedData In dataFromFile
                                                                                                                     If strLimitBy.Equals("Log Type", StringComparison.OrdinalIgnoreCase) Then
                                                                                                                         boolDoesLogMatchLimitedSearch = String.Equals(item.logType, strLimiter, StringComparison.OrdinalIgnoreCase)
                                                                                                                     ElseIf strLimitBy.Equals("Remote Process", StringComparison.OrdinalIgnoreCase) Then
                                                                                                                         boolDoesLogMatchLimitedSearch = String.Equals(item.appName, strLimiter, StringComparison.OrdinalIgnoreCase)
                                                                                                                     ElseIf strLimitBy.Equals("Source Hostname", StringComparison.OrdinalIgnoreCase) Then
                                                                                                                         boolDoesLogMatchLimitedSearch = String.Equals(item.hostname, strLimiter, StringComparison.OrdinalIgnoreCase)
                                                                                                                     ElseIf strLimitBy.Equals("Source IP Address", StringComparison.OrdinalIgnoreCase) Then
                                                                                                                         boolDoesLogMatchLimitedSearch = String.Equals(item.ip, strLimiter, StringComparison.OrdinalIgnoreCase)
                                                                                                                     Else
                                                                                                                         boolDoesLogMatchLimitedSearch = True
                                                                                                                     End If

                                                                                                                     If boolSearchLogText Then
                                                                                                                         strDataToSearch = item.log
                                                                                                                     Else
                                                                                                                         strDataToSearch = item.alertText
                                                                                                                     End If

                                                                                                                     If Not String.IsNullOrEmpty(strDataToSearch) AndAlso regexCompiledObject.IsMatch(strDataToSearch) And boolDoesLogMatchLimitedSearch Then
                                                                                                                         myDataGridRow = item.MakeDataGridRow(searchResultsWindow.Logs)
                                                                                                                         myDataGridRow.Cells(ColumnIndex_FileName).Value = file.Name
                                                                                                                         myDataGridRow.DefaultCellStyle.Padding = New Padding(0, 2, 0, 2)

                                                                                                                         SyncLock listOfSearchResults ' Ensure thread safety
                                                                                                                             If My.Settings.font IsNot Nothing Then
                                                                                                                                 myDataGridRow.Cells(ColumnIndex_FileName).Style.Font = My.Settings.font
                                                                                                                             End If

                                                                                                                             listOfSearchResults.Add(myDataGridRow)
                                                                                                                         End SyncLock
                                                                                                                     End If
                                                                                                                 Next
                                                                                                             End If
                                                                                                         End Sub)

                                          For Each item As SavedData In currentLogs
                                              If strLimitBy.Equals("Log Type", StringComparison.OrdinalIgnoreCase) Then
                                                  boolDoesLogMatchLimitedSearch = String.Equals(item.logType, strLimiter, StringComparison.OrdinalIgnoreCase)
                                              ElseIf strLimitBy.Equals("Remote Process", StringComparison.OrdinalIgnoreCase) Then
                                                  boolDoesLogMatchLimitedSearch = String.Equals(item.appName, strLimiter, StringComparison.OrdinalIgnoreCase)
                                              ElseIf strLimitBy.Equals("Source Hostname", StringComparison.OrdinalIgnoreCase) Then
                                                  boolDoesLogMatchLimitedSearch = String.Equals(item.hostname, strLimiter, StringComparison.OrdinalIgnoreCase)
                                              ElseIf strLimitBy.Equals("Source IP Address", StringComparison.OrdinalIgnoreCase) Then
                                                  boolDoesLogMatchLimitedSearch = String.Equals(item.ip, strLimiter, StringComparison.OrdinalIgnoreCase)
                                              Else
                                                  boolDoesLogMatchLimitedSearch = True
                                              End If

                                              If boolSearchLogText Then
                                                  strDataToSearch2 = item.log
                                              Else
                                                  strDataToSearch2 = item.alertText
                                              End If

                                              If boolDoesLogMatchLimitedSearch AndAlso Not String.IsNullOrWhiteSpace(strDataToSearch2) AndAlso regexCompiledObject.IsMatch(strDataToSearch2) Then
                                                  myDataGridRow = item.MakeDataGridRow(searchResultsWindow.Logs)
                                                  myDataGridRow.Cells(ColumnIndex_FileName).Value = "Current Log Data"
                                                  listOfSearchResults.Add(myDataGridRow)
                                                  myDataGridRow = Nothing
                                              End If
                                          Next

                                          If listOfSearchResults.Count > 4000 Then
                                              If Not My.Settings.IgnoreSearchResultLimits Then
                                                  ShowMessageOnUIThread($"Your search results contains more than {4000:N0} results. It's highly recommended that you narrow your search terms.{vbCrLf}{vbCrLf}Search aborted.", MsgBoxStyle.Information + MsgBoxStyle.ApplicationModal, Text)
                                                  boolShowSearchResults = False
                                                  Exit Sub
                                              Else
                                                  If ShowMessageOnUIThread($"There are more than {4000:N0} search results, are you sure you want to display them?", MsgBoxStyle.Question + MsgBoxStyle.YesNo, Text) = MsgBoxResult.No Then
                                                      boolShowSearchResults = False
                                                      Exit Sub
                                                  End If
                                              End If
                                          End If

                                          listOfSearchResults2 = listOfSearchResults.Distinct().ToList().OrderBy(Function(row As MyDataGridViewRow) row.DateObject).ToList()
                                      Catch ex As ArgumentException
                                          ManagedMessageBox.Show("Malformed RegEx pattern detected, search aborted.", MsgBoxStyle.Critical, Text)
                                      End Try
                                  End Sub

        AddHandler worker.RunWorkerCompleted, Sub()
                                                  If boolShowSearchResults Then
                                                      If listOfSearchResults2.Count > 0 Then
                                                          searchResultsWindow.LogsToBeDisplayed = listOfSearchResults2
                                                          searchResultsWindow.ColFileName.Visible = True
                                                          searchResultsWindow.OpenLogFileForViewingToolStripMenuItem.Visible = True
                                                          searchResultsWindow.LogsLoadedInLabel.Visible = True
                                                          searchResultsWindow.LogsLoadedInLabel.Text = $"Search Took: {MyRoundingFunction(stopwatch.Elapsed.TotalMilliseconds / 1000, 2)} seconds"
                                                          searchResultsWindow.ShowDialog(Me)
                                                      Else
                                                          ManagedMessageBox.Show($"Search terms not found.{vbCrLf}{vbCrLf}The search took {MyRoundingFunction(stopwatch.Elapsed.TotalMilliseconds / 1000, 2)} seconds.", MsgBoxStyle.Information, Text)
                                                      End If
                                                  End If

                                                  Invoke(Sub() BtnSearch.Enabled = True)
                                              End Sub

        worker.RunWorkerAsync()
    End Sub

    Private Sub TxtSearchTerms_KeyDown(sender As Object, e As KeyEventArgs) Handles TxtSearchTerms.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            BtnSearch.PerformClick()
        End If
    End Sub

    Private Sub ContextMenuStrip1_Opening(sender As Object, e As CancelEventArgs) Handles ContextMenuStrip1.Opening
        If FileList.SelectedRows.Count > 0 Then
            DeleteToolStripMenuItem.Visible = True
            ShowInWindowsExplorerToolStripMenuItem.Visible = True
            RenameToolStripMenuItem.Visible = True
            ViewToolStripMenuItem.Visible = FileList.SelectedRows.Count <= 1
            UnhideToolStripMenuItem.Visible = True
            HideToolStripMenuItem.Visible = True
            GZIPCompressFileToolStripMenuItem.Visible = True
            UncompressFileToolStripMenuItem.Visible = True

            Dim fileName As String = Path.Combine(strPathToDataBackupFolder, FileList.SelectedRows(0).Cells(0).Value)
            Dim fileInfo As New FileInfo(fileName)

            If (fileInfo.Attributes And FileAttributes.Hidden) = FileAttributes.Hidden Then
                UnhideToolStripMenuItem.Visible = True
                HideToolStripMenuItem.Visible = False
            Else
                UnhideToolStripMenuItem.Visible = False
                HideToolStripMenuItem.Visible = True
            End If

            If fileInfo.Extension.Equals(".gz", StringComparison.OrdinalIgnoreCase) Then
                GZIPCompressFileToolStripMenuItem.Visible = False
                UncompressFileToolStripMenuItem.Visible = True
            Else
                GZIPCompressFileToolStripMenuItem.Visible = True
                UncompressFileToolStripMenuItem.Visible = False
            End If
        Else
            DeleteToolStripMenuItem.Visible = False
            ViewToolStripMenuItem.Visible = False
            ShowInWindowsExplorerToolStripMenuItem.Visible = False
            RenameToolStripMenuItem.Visible = False
            UnhideToolStripMenuItem.Visible = False
            HideToolStripMenuItem.Visible = False
            GZIPCompressFileToolStripMenuItem.Visible = False
            UncompressFileToolStripMenuItem.Visible = False
        End If
    End Sub

    Private Sub DeleteToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles DeleteToolStripMenuItem.Click
        BtnDelete.PerformClick()
    End Sub

    Private Sub ViewToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ViewToolStripMenuItem.Click
        BtnView.PerformClick()
    End Sub

    Private Sub ChkShowHidden_Click(sender As Object, e As EventArgs) Handles ChkShowHidden.Click
        My.Settings.boolShowHiddenFilesOnViewLogBackyupsWindow = ChkShowHidden.Checked
        colHidden.Visible = ChkShowHidden.Checked
        ThreadPool.QueueUserWorkItem(Sub() LoadFileList(-1))
    End Sub

    Private Sub UncompressGZIPFile(strFilePath As String)
        If String.IsNullOrWhiteSpace(strFilePath) Then Exit Sub
        If Not File.Exists(strFilePath) Then Exit Sub

        Try
            Dim strUncompressedData As String = String.Empty

            If Path.GetExtension(strFilePath).Equals(".gz", StringComparison.OrdinalIgnoreCase) Then
                Dim TryReadGZipFileResult As GZipCheckResult = TryReadGZipFile(strFilePath, strUncompressedData)

                If TryReadGZipFileResult = GZipCheckResult.Success Then
                    Dim strUncompressedFilePath As String = Path.ChangeExtension(strFilePath, Nothing)

                    WriteFileAtomically(strUncompressedFilePath, strUncompressedData)

                    ' Preserve timestamps (best-effort)
                    Try
                        File.SetCreationTimeUtc(strUncompressedFilePath, File.GetCreationTimeUtc(strFilePath))
                        File.SetLastWriteTimeUtc(strUncompressedFilePath, File.GetLastWriteTimeUtc(strFilePath))
                    Catch
                        ' Ignore timestamp preservation failures
                    End Try

                    ' Remove the original file after successful compression
                    File.Delete(strFilePath)
                Else
                    LogErrorFromTryReadGzipFile(TryReadGZipFileResult, strFilePath)
                End If
            End If
        Catch ex As Exception
            Try
                If InvokeRequired Then
                    Invoke(Sub() ManagedMessageBox.Show($"Error compressing file ""{Path.GetFileName(strFilePath)}"": {ex.Message}", MsgBoxStyle.Critical, Text))
                Else
                    ManagedMessageBox.Show($"Error compressing file ""{Path.GetFileName(strFilePath)}"": {ex.Message}", MsgBoxStyle.Critical, Text)
                End If
            Catch
                ' Swallow any exceptions raised while reporting the error
            End Try
        End Try
    End Sub

    Private Sub UncompressFileToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles UncompressFileToolStripMenuItem.Click
        Dim intOldIndex As Integer = FileList.SelectedRows(0).Index
        Dim fileName As String

        If FileList.SelectedRows.Count > 1 Then
            For Each item As DataGridViewRow In FileList.SelectedRows
                fileName = Path.Combine(strPathToDataBackupFolder, item.Cells(0).Value)
                UncompressGZIPFile(fileName)
            Next
        Else
            fileName = Path.Combine(strPathToDataBackupFolder, FileList.SelectedRows(0).Cells(0).Value)
            UncompressGZIPFile(fileName)
        End If

        ThreadPool.QueueUserWorkItem(Sub() LoadFileList(intOldIndex))
    End Sub

    Private Sub GZIPCompressFileToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles GZIPCompressFileToolStripMenuItem.Click
        Dim intOldIndex As Integer = FileList.SelectedRows(0).Index
        Dim fileName As String

        If FileList.SelectedRows.Count > 1 Then
            For Each item As DataGridViewRow In FileList.SelectedRows
                fileName = Path.Combine(strPathToDataBackupFolder, item.Cells(0).Value)
                GZIPCompressFile(fileName)
            Next
        Else
            fileName = Path.Combine(strPathToDataBackupFolder, FileList.SelectedRows(0).Cells(0).Value)
            GZIPCompressFile(fileName)
        End If

        ThreadPool.QueueUserWorkItem(Sub() LoadFileList(intOldIndex))
    End Sub

    Private Sub UnhideToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles UnhideToolStripMenuItem.Click
        Dim intOldIndex As Integer = FileList.SelectedRows(0).Index
        Dim fileName As String

        If FileList.SelectedRows.Count > 1 Then
            For Each item As DataGridViewRow In FileList.SelectedRows
                fileName = Path.Combine(strPathToDataBackupFolder, item.Cells(0).Value)
                UnhideFile(fileName)
            Next
        Else
            fileName = Path.Combine(strPathToDataBackupFolder, FileList.SelectedRows(0).Cells(0).Value)
            UnhideFile(fileName)
        End If

        If ChkShowHidden.Checked Then
            ThreadPool.QueueUserWorkItem(Sub() LoadFileList(intOldIndex))
        Else
            ThreadPool.QueueUserWorkItem(Sub() LoadFileList(-1))
        End If
    End Sub

    Private Sub HideToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles HideToolStripMenuItem.Click
        Dim intOldIndex As Integer = FileList.SelectedRows(0).Index
        Dim fileName As String

        If FileList.SelectedRows.Count > 1 Then
            For Each item As DataGridViewRow In FileList.SelectedRows
                fileName = Path.Combine(strPathToDataBackupFolder, item.Cells(0).Value)
                HideFile(fileName)
            Next
        Else
            fileName = Path.Combine(strPathToDataBackupFolder, FileList.SelectedRows(0).Cells(0).Value)
            HideFile(fileName)
        End If

        If ChkShowHidden.Checked Then
            ThreadPool.QueueUserWorkItem(Sub() LoadFileList(intOldIndex))
        Else
            ThreadPool.QueueUserWorkItem(Sub() LoadFileList(-1))
        End If
    End Sub

    Private Sub HideFile(fileName As String)
        If File.Exists(fileName) Then
            Dim attributes As FileAttributes = File.GetAttributes(fileName)
            attributes = attributes Or FileAttributes.Hidden
            File.SetAttributes(fileName, attributes)
        End If
    End Sub

    Private Sub UnhideFile(fileName As String)
        If File.Exists(fileName) Then
            Dim attributes As FileAttributes = File.GetAttributes(fileName)
            attributes = attributes And Not FileAttributes.Hidden
            File.SetAttributes(fileName, attributes)
        End If
    End Sub

    Private Sub FileList_ColumnWidthChanged(sender As Object, e As DataGridViewColumnEventArgs) Handles FileList.ColumnWidthChanged
        If boolDoneLoading Then
            My.Settings.ColViewLogBackupsFileDate = ColFileDate.Width
            My.Settings.ColViewLogBackupsFileName = ColFileName.Width
            My.Settings.ColViewLogBackupsFileSize = ColFileSize.Width
            My.Settings.viewLogBackupsEntryCountColumnSize = colEntryCount.Width
            My.Settings.viewLogBackupsHiddenColumnSize = colHidden.Width
        End If
    End Sub

    Private Sub ViewLogBackups_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        My.Settings.fileListColumnOrder = SaveColumnOrders(FileList.Columns)
    End Sub

    Private Sub FileList_MouseDown(sender As Object, e As MouseEventArgs) Handles FileList.MouseDown
        Dim hitTest As DataGridView.HitTestInfo = FileList.HitTest(e.X, e.Y)

        If hitTest.Type = DataGridViewHitTestType.ColumnHeader Then
            FileList.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None
        End If
    End Sub

    Private Sub FileList_MouseUp(sender As Object, e As MouseEventArgs) Handles FileList.MouseUp
        Dim hitTest As DataGridView.HitTestInfo = FileList.HitTest(e.X, e.Y)

        If hitTest.Type = DataGridViewHitTestType.ColumnHeader Then
            FileList.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
        End If
    End Sub

    Private Sub ChkIgnoreSearchResultsLimits_Click(sender As Object, e As EventArgs) Handles ChkIgnoreSearchResultsLimits.Click
        My.Settings.IgnoreSearchResultLimits = ChkIgnoreSearchResultsLimits.Checked
    End Sub

    Private Sub ChkLogFileDeletions_Click(sender As Object, e As EventArgs) Handles ChkLogFileDeletions.Click
        My.Settings.LogFileDeletions = ChkLogFileDeletions.Checked
    End Sub

    Private Sub BoxLimitBy_SelectedValueChanged(sender As Object, e As EventArgs) Handles boxLimitBy.SelectedValueChanged
        boxLimiter.Text = Nothing
        boxLimiter.Items.Clear()
        boxLimiter.Text = "(Not Specified)"
        boxLimiter.Enabled = True

        Dim sortedList As List(Of String)
        Dim combinedUniqueObjects As New uniqueObjectsClass

        combinedUniqueObjects.Merge(allUniqueObjects)
        combinedUniqueObjects.Merge(recentUniqueObjects)

        If boxLimitBy.Text.Equals("Log Type", StringComparison.OrdinalIgnoreCase) Then
            sortedList = combinedUniqueObjects.logTypes.ToList()
            sortedList.Sort()

            boxLimiter.Items.Add(strBlank)
            boxLimiter.Items.AddRange(sortedList.ToArray)
            boxLimiter.Text = strBlank
        ElseIf boxLimitBy.Text.Equals("Remote Process", StringComparison.OrdinalIgnoreCase) Then
            sortedList = combinedUniqueObjects.processes.ToList()
            sortedList.Sort()

            boxLimiter.Items.Add(strBlank)
            boxLimiter.Items.AddRange(sortedList.ToArray)
            boxLimiter.Text = strBlank
        ElseIf boxLimitBy.Text.Equals("Source Hostname", StringComparison.OrdinalIgnoreCase) Then
            sortedList = combinedUniqueObjects.hostNames.ToList()
            sortedList.Sort()

            boxLimiter.Items.AddRange(sortedList.ToArray)
        ElseIf boxLimitBy.Text.Equals("Source IP Address", StringComparison.OrdinalIgnoreCase) Then
            sortedList = combinedUniqueObjects.ipAddresses.ToList()
            sortedList.Sort()

            boxLimiter.Items.AddRange(sortedList.ToArray)
        Else
            boxLimiter.Text = "(Not Specified)"
            boxLimiter.Enabled = False
        End If
    End Sub

    Private Sub btnViewLogsWithLimits_Click(sender As Object, e As EventArgs) Handles btnViewLogsWithLimits.Click
        Dim strLimitBy As String = boxLimitBy.Text
        Dim strLimiter As String = boxLimiter.Text
        Dim boolShowSearchResults As Boolean = True
        Dim listOfSearchResults As New List(Of MyDataGridViewRow)()
        Dim listOfSearchResults2 As New List(Of MyDataGridViewRow)
        Dim searchResultsWindow As New IgnoredLogsAndSearchResults(Me, IgnoreOrSearchWindowDisplayMode.search) With {.MainProgramForm = MyParentForm, .Icon = Icon, .Text = "Search Results"}
        searchResultsWindow.ChkColLogsAutoFill.Checked = My.Settings.colLogAutoFill

        If My.Settings.font IsNot Nothing Then searchResultsWindow.Logs.DefaultCellStyle.Font = My.Settings.font

        If strLimiter.Equals(strBlank, StringComparison.OrdinalIgnoreCase) Then strLimiter = ""

        BtnSearch.Enabled = False

        Dim worker As New BackgroundWorker()

        AddHandler worker.DoWork, Sub()
                                      Dim filesInDirectory As FileInfo()

                                      If ChkShowHidden.Checked Then
                                          filesInDirectory = New DirectoryInfo(strPathToDataBackupFolder).GetFiles()
                                      Else
                                          filesInDirectory = New DirectoryInfo(strPathToDataBackupFolder).GetFiles().Where(Function(fileinfo As FileInfo) (fileinfo.Attributes And FileAttributes.Hidden) <> FileAttributes.Hidden).ToArray
                                      End If

                                      Dim myDataGridRow As MyDataGridViewRow
                                      Dim boolDidWeHaveAMatch As Boolean = False
                                      Dim boolSearchByDate As Boolean = Not startDate.Equals(Date.MinValue) And Not endDate.Equals(Date.MaxValue)

                                      Parallel.ForEach(filesInDirectory, parallelForEachLoopOptions, Sub(file As FileInfo)
                                                                                                         Dim dataFromFile As New List(Of SavedData)

                                                                                                         If boolSearchByDate AndAlso (file.LastWriteTime < startDate OrElse file.LastWriteTime > endDate) Then
                                                                                                             Exit Sub
                                                                                                         End If

                                                                                                         Dim strFileContents As String = String.Empty

                                                                                                         If file.Extension.Equals(".gz", StringComparison.OrdinalIgnoreCase) Then
                                                                                                             Dim TryReadGZipFileResult As GZipCheckResult = TryReadGZipFile(file.FullName, strFileContents)

                                                                                                             If TryReadGZipFileResult = GZipCheckResult.Success Then
                                                                                                                 dataFromFile = Newtonsoft.Json.JsonConvert.DeserializeObject(Of List(Of SavedData))(strFileContents, JSONDecoderSettingsForLogFiles)
                                                                                                             Else
                                                                                                                 LogErrorFromTryReadGzipFile(TryReadGZipFileResult, file.FullName)
                                                                                                             End If
                                                                                                         Else
                                                                                                             Using fileStream As New StreamReader(file.FullName)
                                                                                                                 dataFromFile = Newtonsoft.Json.JsonConvert.DeserializeObject(Of List(Of SavedData))(fileStream.ReadToEnd.Trim, JSONDecoderSettingsForLogFiles)
                                                                                                             End Using
                                                                                                         End If

                                                                                                         If dataFromFile.Any() Then
                                                                                                             For Each item As SavedData In dataFromFile
                                                                                                                 If strLimitBy.Equals("Log Type", StringComparison.OrdinalIgnoreCase) Then
                                                                                                                     boolDidWeHaveAMatch = String.Equals(item.logType, strLimiter, StringComparison.OrdinalIgnoreCase)
                                                                                                                 ElseIf strLimitBy.Equals("Remote Process", StringComparison.OrdinalIgnoreCase) Then
                                                                                                                     boolDidWeHaveAMatch = String.Equals(item.appName, strLimiter, StringComparison.OrdinalIgnoreCase)
                                                                                                                 ElseIf strLimitBy.Equals("Source Hostname", StringComparison.OrdinalIgnoreCase) Then
                                                                                                                     boolDidWeHaveAMatch = String.Equals(item.hostname, strLimiter, StringComparison.OrdinalIgnoreCase)
                                                                                                                 ElseIf strLimitBy.Equals("Source IP Address", StringComparison.OrdinalIgnoreCase) Then
                                                                                                                     boolDidWeHaveAMatch = String.Equals(item.ip, strLimiter, StringComparison.OrdinalIgnoreCase)
                                                                                                                 End If

                                                                                                                 If boolDidWeHaveAMatch Then
                                                                                                                     myDataGridRow = item.MakeDataGridRow(searchResultsWindow.Logs)
                                                                                                                     myDataGridRow.Cells(ColumnIndex_FileName).Value = file.Name
                                                                                                                     myDataGridRow.DefaultCellStyle.Padding = New Padding(0, 2, 0, 2)

                                                                                                                     SyncLock listOfSearchResults ' Ensure thread safety
                                                                                                                         listOfSearchResults.Add(myDataGridRow)
                                                                                                                     End SyncLock
                                                                                                                 End If

                                                                                                                 boolDidWeHaveAMatch = False
                                                                                                             Next
                                                                                                         End If
                                                                                                     End Sub)

                                      For Each item As MyDataGridViewRow In listOfSearchResults
                                          If My.Settings.font IsNot Nothing Then item.Cells(ColumnIndex_FileName).Style.Font = My.Settings.font
                                      Next

                                      For Each item As SavedData In currentLogs
                                          If strLimitBy.Equals("Log Type", StringComparison.OrdinalIgnoreCase) Then
                                              boolDidWeHaveAMatch = String.Equals(item.logType, strLimiter, StringComparison.OrdinalIgnoreCase)
                                          ElseIf strLimitBy.Equals("Remote Process", StringComparison.OrdinalIgnoreCase) Then
                                              boolDidWeHaveAMatch = String.Equals(item.appName, strLimiter, StringComparison.OrdinalIgnoreCase)
                                          ElseIf strLimitBy.Equals("Source Hostname", StringComparison.OrdinalIgnoreCase) Then
                                              boolDidWeHaveAMatch = String.Equals(item.hostname, strLimiter, StringComparison.OrdinalIgnoreCase)
                                          ElseIf strLimitBy.Equals("Source IP Address", StringComparison.OrdinalIgnoreCase) Then
                                              boolDidWeHaveAMatch = String.Equals(item.ip, strLimiter, StringComparison.OrdinalIgnoreCase)
                                          End If

                                          If boolDidWeHaveAMatch AndAlso Not String.IsNullOrWhiteSpace(item.log) Then
                                              myDataGridRow = item.MakeDataGridRow(searchResultsWindow.Logs)
                                              myDataGridRow.Cells(ColumnIndex_FileName).Value = "Current Log Data"
                                              listOfSearchResults.Add(myDataGridRow)
                                              myDataGridRow = Nothing
                                          End If

                                          boolDidWeHaveAMatch = False
                                      Next

                                      If listOfSearchResults.Count > 4000 Then
                                          If Not My.Settings.IgnoreSearchResultLimits Then
                                              ManagedMessageBox.Show($"Your search results contains more than four thousand results. It's highly recommended that you narrow your search terms.{vbCrLf}{vbCrLf}Search aborted.", MsgBoxStyle.Information, Text)
                                              boolShowSearchResults = False
                                              Exit Sub
                                          Else
                                              If ManagedMessageBox.Show("There are more than 4000 search results, are you sure you want to display them?", MsgBoxStyle.Question + MsgBoxStyle.YesNo, Text) = MsgBoxResult.No Then
                                                  boolShowSearchResults = False
                                                  Exit Sub
                                              End If
                                          End If
                                      End If

                                      listOfSearchResults2 = listOfSearchResults.Distinct().ToList().OrderBy(Function(row As MyDataGridViewRow) row.DateObject).ToList()
                                  End Sub

        AddHandler worker.RunWorkerCompleted, Sub()
                                                  If boolShowSearchResults Then
                                                      If listOfSearchResults2.Count > 0 Then
                                                          searchResultsWindow.LogsToBeDisplayed = listOfSearchResults2
                                                          searchResultsWindow.ColFileName.Visible = True
                                                          searchResultsWindow.OpenLogFileForViewingToolStripMenuItem.Visible = True
                                                          searchResultsWindow.ShowDialog(Me)
                                                      Else
                                                          ManagedMessageBox.Show("Search terms not found.", MsgBoxStyle.Information, Text)
                                                      End If
                                                  End If

                                                  Invoke(Sub() BtnSearch.Enabled = True)
                                              End Sub

        worker.RunWorkerAsync()
    End Sub

    Private Sub ShowInWindowsExplorerToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ShowInWindowsExplorerToolStripMenuItem.Click
        SelectFileInWindowsExplorer(Path.Combine(strPathToDataBackupFolder, FileList.SelectedRows(0).Cells(0).Value))
    End Sub

    Private Sub RenameToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles RenameToolStripMenuItem.Click
        Dim intOldIndex As Integer = FileList.SelectedRows(0).Index
        Dim strOldFileName As String = FileList.SelectedRows(0).Cells(0).Value.ToString()
        Dim boolIsGZIPFile As Boolean = False

        If Path.GetExtension(strOldFileName).Equals(".gz", StringComparison.OrdinalIgnoreCase) Then
            boolIsGZIPFile = True
            strOldFileName = strOldFileName.Substring(0, strOldFileName.Length - 3)
        End If

        Dim strOldFileNameFullPath As String = Path.Combine(strPathToDataBackupFolder, strOldFileName)
        Dim strNewFileName As String = InputBox("Enter the new name for the selected file:", "Rename File", strOldFileName)

        If String.IsNullOrWhiteSpace(strNewFileName) Then
            ManagedMessageBox.Show("No name entered.", MsgBoxStyle.Exclamation, Text)
            Exit Sub
        End If

        ' Ensure extension is preserved if user removes it
        Dim strOldFileExtension As String = Path.GetExtension(strOldFileName)

        If String.IsNullOrEmpty(Path.GetExtension(strNewFileName)) Then
            strNewFileName &= strOldFileExtension
        End If

        ' Invalid character check
        Dim invalidChars() As Char = Path.GetInvalidFileNameChars()

        If strNewFileName.IndexOfAny(invalidChars) >= 0 Then
            ManagedMessageBox.Show("Invalid characters in file name.", MsgBoxStyle.Critical, Text)
            Exit Sub
        End If

        If boolIsGZIPFile AndAlso Not Path.GetExtension(strNewFileName).Equals(".gz", StringComparison.OrdinalIgnoreCase) Then
            strNewFileName &= ".gz"
        End If

        Dim strNewFileNameFullPath As String = Path.Combine(strPathToDataBackupFolder, strNewFileName)

        ' Ensure user didn't re-enter the same name
        If strOldFileNameFullPath.Equals(strNewFileNameFullPath, StringComparison.OrdinalIgnoreCase) Then
            ManagedMessageBox.Show("The new name is the same as the old name.", MsgBoxStyle.Information, Text)
            Exit Sub
        End If

        ' Check for collisions
        If File.Exists(strNewFileNameFullPath) Then
            ManagedMessageBox.Show("A file with that name already exists.", MsgBoxStyle.Critical, Text)
            Exit Sub
        End If

        ' Finally rename
        If boolIsGZIPFile Then
            File.Move(strOldFileNameFullPath & ".gz", strNewFileNameFullPath)
        Else
            File.Move(strOldFileNameFullPath, strNewFileNameFullPath)
        End If

        ManagedMessageBox.Show("File renamed successfully.", MsgBoxStyle.Information, Text)

        ThreadPool.QueueUserWorkItem(Sub() LoadFileList(intOldIndex))
    End Sub

    Private Sub ChkShowCompressionSizeDifference_Click(sender As Object, e As EventArgs) Handles ChkShowCompressionSizeDifference.Click
        My.Settings.ShowCompressionSizeDifference = ChkShowCompressionSizeDifference.Checked
        ChkShowCompressionSizeDifferencePercentage.Enabled = ChkShowCompressionSizeDifference.Checked
        ThreadPool.QueueUserWorkItem(Sub() LoadFileList(-1))
    End Sub

    Private Sub ChkShowCompressionSizeDifferencePercentage_Click(sender As Object, e As EventArgs) Handles ChkShowCompressionSizeDifferencePercentage.Click
        My.Settings.ShowCompressionSizeDifferencePercentage = ChkShowCompressionSizeDifferencePercentage.Checked
        ThreadPool.QueueUserWorkItem(Sub() LoadFileList(-1))
    End Sub

    Private Sub btnLimitByDate_Click(sender As Object, e As EventArgs) Handles btnLimitByDate.Click
        Dim frmCalendar As New frmCalendar With {
            .StartPosition = FormStartPosition.CenterParent,
            .Icon = Icon,
            .Text = "Select Date Range",
            .startDate = dateMinimumFromLoadingFiles
        }

        If startDate <> Date.MinValue AndAlso endDate <> Date.MaxValue Then frmCalendar.setRange(startDate, endDate)

        frmCalendar.setMinAndMaxDateRange(dateMinimumFromLoadingFiles, Date.Now)

        frmCalendar.ShowDialog(Me)

        If frmCalendar.results = MsgBoxResult.Ok Then
            startDate = frmCalendar.startDate
            endDate = frmCalendar.endDate

            ToolTip.SetToolTip(btnLimitByDate, $"{startDate:d} through {endDate:d}")

            btnClearDateLimit.Enabled = True
        End If

        frmCalendar.Dispose()
    End Sub

    Private Sub btnClearDateLimit_Click(sender As Object, e As EventArgs) Handles btnClearDateLimit.Click
        startDate = Date.MinValue
        endDate = Date.MaxValue
        btnClearDateLimit.Enabled = False
        ToolTip.SetToolTip(btnLimitByDate, "")
    End Sub

    Private Sub boxLimiter_SelectedValueChanged(sender As Object, e As EventArgs) Handles boxLimiter.SelectedValueChanged
        btnViewLogsWithLimits.Enabled = Not String.IsNullOrWhiteSpace(boxLimiter.Text)
    End Sub

    Private Sub FileList_MouseClick(sender As Object, e As MouseEventArgs) Handles FileList.MouseClick
        If FileList.HitTest(e.X, e.Y).Type = DataGridViewHitTestType.None Then FileList.ClearSelection()
    End Sub

    Private Sub RefreshToolStripMenuItem_CheckedChanged(sender As Object, e As EventArgs) Handles RefreshToolStripMenuItem.CheckedChanged
        BtnRefresh.PerformClick()
    End Sub
End Class