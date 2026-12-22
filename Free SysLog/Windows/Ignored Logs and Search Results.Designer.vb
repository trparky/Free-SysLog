<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class IgnoredLogsAndSearchResults
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    Private Shadows parentForm As Object

    Public Sub New(parentForm As Object, WindowDisplayMode As SupportCode.IgnoreOrSearchWindowDisplayMode)
        InitializeComponent()
        Me.parentForm = parentForm

        _WindowDisplayMode = WindowDisplayMode
        If WindowDisplayMode = SupportCode.IgnoreOrSearchWindowDisplayMode.search Then ChkColLogsAutoFill.Location = New Point(12, 382)
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        components = New ComponentModel.Container()
        Logs = New DataGridView()
        ColTime = New DataGridViewTextBoxColumn()
        colServerTime = New DataGridViewTextBoxColumn()
        colLogType = New DataGridViewTextBoxColumn()
        ColIPAddress = New DataGridViewTextBoxColumn()
        ColHostname = New DataGridViewTextBoxColumn()
        ColRemoteProcess = New DataGridViewTextBoxColumn()
        ColLog = New DataGridViewTextBoxColumn()
        ColAlerts = New DataGridViewTextBoxColumn()
        ColFileName = New DataGridViewTextBoxColumn()
        LogsContextMenu = New ContextMenuStrip(components)
        CopyLogTextToolStripMenuItem = New ToolStripMenuItem()
        CopyRawLogTextToolStripMenuItem = New ToolStripMenuItem()
        CreateAlertToolStripMenuItem = New ToolStripMenuItem()
        OpenLogFileForViewingToolStripMenuItem = New ToolStripMenuItem()
        OpenLogForViewingToolStripMenuItem = New ToolStripMenuItem()
        ExportSelectedLogsToolStripMenuItem = New ToolStripMenuItem()
        ViewIgnoredLogPatternToolStripMenuItem = New ToolStripMenuItem()
        StatusStrip1 = New StatusStrip()
        LblCount = New ToolStripStatusLabel()
        LogsLoadedInLabel = New ToolStripStatusLabel()
        ToolStripSelectedItems = New ToolStripStatusLabel()
        BtnExport = New Button()
        SaveFileDialog = New SaveFileDialog()
        BtnClearIgnoredLogs = New Button()
        BtnViewMainWindow = New Button()
        ChkCaseInsensitiveSearch = New CheckBox()
        ChkColLogsAutoFill = New CheckBox()
        ChkRegExSearch = New CheckBox()
        BtnSearch = New Button()
        TxtSearchTerms = New TextBox()
        LblSearchLabel = New Label()
        LoadingProgressBar = New ProgressBar()
        ChkAutoScroll = New CheckBox()
        ChkKeepIgnoredLogsPastUserLimit = New CheckBox()
        CType(Logs, ComponentModel.ISupportInitialize).BeginInit()
        LogsContextMenu.SuspendLayout()
        StatusStrip1.SuspendLayout()
        SuspendLayout()
        ' 
        ' Logs
        ' 
        Logs.AllowUserToAddRows = False
        Logs.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        Logs.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Logs.Columns.AddRange(New DataGridViewColumn() {ColTime, colServerTime, colLogType, ColIPAddress, ColHostname, ColRemoteProcess, ColLog, ColAlerts, ColFileName})
        Logs.ContextMenuStrip = LogsContextMenu
        Logs.Location = New Point(14, 14)
        Logs.Margin = New Padding(4, 3, 4, 3)
        Logs.Name = "Logs"
        Logs.ReadOnly = True
        Logs.RowHeadersVisible = False
        Logs.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        Logs.Size = New Size(1795, 414)
        Logs.TabIndex = 19
        ' 
        ' ColTime
        ' 
        ColTime.HeaderText = "Time"
        ColTime.Name = "ColTime"
        ColTime.ReadOnly = True
        ColTime.SortMode = DataGridViewColumnSortMode.Programmatic
        ColTime.ToolTipText = "The time at which the log entry came in."
        ' 
        ' colServerTime
        ' 
        colServerTime.HeaderText = "Server Time"
        colServerTime.Name = "colServerTime"
        colServerTime.ReadOnly = True
        colServerTime.SortMode = DataGridViewColumnSortMode.Programmatic
        colServerTime.ToolTipText = "The time on the server at which the log entry came in."
        ' 
        ' colLogType
        ' 
        colLogType.HeaderText = "Log Type"
        colLogType.Name = "colLogType"
        colLogType.ReadOnly = True
        colLogType.Width = 200
        ' 
        ' ColIPAddress
        ' 
        ColIPAddress.HeaderText = "IP Address"
        ColIPAddress.Name = "ColIPAddress"
        ColIPAddress.ReadOnly = True
        ColIPAddress.SortMode = DataGridViewColumnSortMode.Programmatic
        ColIPAddress.ToolTipText = "The IP address of the system from which the log came from."
        ' 
        ' ColHostname
        ' 
        ColHostname.HeaderText = "Hostname/Device Name"
        ColHostname.Name = "ColHostname"
        ColHostname.ReadOnly = True
        ColHostname.SortMode = DataGridViewColumnSortMode.Programmatic
        ColHostname.Width = 150
        ' 
        ' ColRemoteProcess
        ' 
        ColRemoteProcess.HeaderText = "Remote Process"
        ColRemoteProcess.Name = "ColRemoteProcess"
        ColRemoteProcess.ReadOnly = True
        ColRemoteProcess.SortMode = DataGridViewColumnSortMode.Programmatic
        ColRemoteProcess.Width = 150
        ' 
        ' ColLog
        ' 
        ColLog.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        ColLog.HeaderText = "Log"
        ColLog.Name = "ColLog"
        ColLog.ReadOnly = True
        ColLog.SortMode = DataGridViewColumnSortMode.Programmatic
        ColLog.ToolTipText = "The text contents of the log."
        ' 
        ' ColAlerts
        ' 
        ColAlerts.HeaderText = "Alerted"
        ColAlerts.Name = "ColAlerts"
        ColAlerts.ReadOnly = True
        ColAlerts.SortMode = DataGridViewColumnSortMode.Programmatic
        ColAlerts.ToolTipText = "True or False. Indicates if the log entry triggered an alert from this program."
        ColAlerts.Width = 50
        ' 
        ' ColFileName
        ' 
        ColFileName.HeaderText = "File Name"
        ColFileName.Name = "ColFileName"
        ColFileName.ReadOnly = True
        ColFileName.SortMode = DataGridViewColumnSortMode.Programmatic
        ColFileName.Visible = False
        ColFileName.Width = 150
        ' 
        ' LogsContextMenu
        ' 
        LogsContextMenu.Items.AddRange(New ToolStripItem() {CopyLogTextToolStripMenuItem, CopyRawLogTextToolStripMenuItem, CreateAlertToolStripMenuItem, OpenLogFileForViewingToolStripMenuItem, OpenLogForViewingToolStripMenuItem, ExportSelectedLogsToolStripMenuItem, ViewIgnoredLogPatternToolStripMenuItem})
        LogsContextMenu.Name = "LogsContextMenu"
        LogsContextMenu.Size = New Size(211, 158)
        ' 
        ' CopyLogTextToolStripMenuItem
        ' 
        CopyLogTextToolStripMenuItem.Name = "CopyLogTextToolStripMenuItem"
        CopyLogTextToolStripMenuItem.Size = New Size(210, 22)
        CopyLogTextToolStripMenuItem.Text = "Copy Log Text"
        ' 
        ' CopyRawLogTextToolStripMenuItem
        ' 
        CopyRawLogTextToolStripMenuItem.Name = "CopyRawLogTextToolStripMenuItem"
        CopyRawLogTextToolStripMenuItem.Size = New Size(210, 22)
        CopyRawLogTextToolStripMenuItem.Text = "Copy Raw Log Text"
        ' 
        ' CreateAlertToolStripMenuItem
        ' 
        CreateAlertToolStripMenuItem.Name = "CreateAlertToolStripMenuItem"
        CreateAlertToolStripMenuItem.Size = New Size(210, 22)
        CreateAlertToolStripMenuItem.Text = "Create Alert"
        ' 
        ' OpenLogFileForViewingToolStripMenuItem
        ' 
        OpenLogFileForViewingToolStripMenuItem.Name = "OpenLogFileForViewingToolStripMenuItem"
        OpenLogFileForViewingToolStripMenuItem.Size = New Size(210, 22)
        OpenLogFileForViewingToolStripMenuItem.Text = "Open Log File for Viewing"
        OpenLogFileForViewingToolStripMenuItem.Visible = False
        ' 
        ' OpenLogForViewingToolStripMenuItem
        ' 
        OpenLogForViewingToolStripMenuItem.Name = "OpenLogForViewingToolStripMenuItem"
        OpenLogForViewingToolStripMenuItem.Size = New Size(210, 22)
        OpenLogForViewingToolStripMenuItem.Text = "Open Log for Viewing"
        ' 
        ' ExportSelectedLogsToolStripMenuItem
        ' 
        ExportSelectedLogsToolStripMenuItem.Name = "ExportSelectedLogsToolStripMenuItem"
        ExportSelectedLogsToolStripMenuItem.Size = New Size(210, 22)
        ExportSelectedLogsToolStripMenuItem.Text = "Export Selected Logs"
        ' 
        ' ViewIgnoredLogPatternToolStripMenuItem
        ' 
        ViewIgnoredLogPatternToolStripMenuItem.Name = "ViewIgnoredLogPatternToolStripMenuItem"
        ViewIgnoredLogPatternToolStripMenuItem.Size = New Size(210, 22)
        ViewIgnoredLogPatternToolStripMenuItem.Text = "View Ignored Log Pattern"
        ' 
        ' StatusStrip1
        ' 
        StatusStrip1.Items.AddRange(New ToolStripItem() {LblCount, LogsLoadedInLabel, ToolStripSelectedItems})
        StatusStrip1.Location = New Point(0, 468)
        StatusStrip1.Name = "StatusStrip1"
        StatusStrip1.Padding = New Padding(1, 0, 16, 0)
        StatusStrip1.Size = New Size(1823, 22)
        StatusStrip1.TabIndex = 5
        StatusStrip1.Text = "StatusStrip1"
        ' 
        ' LblCount
        ' 
        LblCount.Name = "LblCount"
        LblCount.Size = New Size(53, 17)
        LblCount.Text = "lblCount"
        ' 
        ' LogsLoadedInLabel
        ' 
        LogsLoadedInLabel.Margin = New Padding(50, 3, 0, 2)
        LogsLoadedInLabel.Name = "LogsLoadedInLabel"
        LogsLoadedInLabel.Size = New Size(90, 17)
        LogsLoadedInLabel.Text = "Logs Loaded In:"
        LogsLoadedInLabel.Visible = False
        ' 
        ' ToolStripSelectedItems
        ' 
        ToolStripSelectedItems.Margin = New Padding(50, 3, 0, 2)
        ToolStripSelectedItems.Name = "ToolStripSelectedItems"
        ToolStripSelectedItems.Size = New Size(91, 17)
        ToolStripSelectedItems.Text = "Selected Logs: 0"
        ToolStripSelectedItems.Visible = False
        ' 
        ' BtnExport
        ' 
        BtnExport.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        BtnExport.Location = New Point(1722, 435)
        BtnExport.Margin = New Padding(4, 3, 4, 3)
        BtnExport.Name = "BtnExport"
        BtnExport.Size = New Size(88, 27)
        BtnExport.TabIndex = 20
        BtnExport.Text = "Export"
        BtnExport.UseVisualStyleBackColor = True
        ' 
        ' BtnClearIgnoredLogs
        ' 
        BtnClearIgnoredLogs.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        BtnClearIgnoredLogs.Location = New Point(1556, 435)
        BtnClearIgnoredLogs.Margin = New Padding(4, 3, 4, 3)
        BtnClearIgnoredLogs.Name = "BtnClearIgnoredLogs"
        BtnClearIgnoredLogs.Size = New Size(159, 27)
        BtnClearIgnoredLogs.TabIndex = 21
        BtnClearIgnoredLogs.Text = "Clear Ignored Logs"
        BtnClearIgnoredLogs.UseVisualStyleBackColor = True
        BtnClearIgnoredLogs.Visible = False
        ' 
        ' BtnViewMainWindow
        ' 
        BtnViewMainWindow.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        BtnViewMainWindow.Enabled = False
        BtnViewMainWindow.Location = New Point(14, 435)
        BtnViewMainWindow.Margin = New Padding(4, 3, 4, 3)
        BtnViewMainWindow.Name = "BtnViewMainWindow"
        BtnViewMainWindow.Size = New Size(136, 27)
        BtnViewMainWindow.TabIndex = 22
        BtnViewMainWindow.Text = "View Main Window"
        BtnViewMainWindow.UseVisualStyleBackColor = True
        BtnViewMainWindow.Visible = False
        ' 
        ' ChkCaseInsensitiveSearch
        ' 
        ChkCaseInsensitiveSearch.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        ChkCaseInsensitiveSearch.AutoSize = True
        ChkCaseInsensitiveSearch.Checked = True
        ChkCaseInsensitiveSearch.CheckState = CheckState.Checked
        ChkCaseInsensitiveSearch.Location = New Point(503, 442)
        ChkCaseInsensitiveSearch.Margin = New Padding(4, 3, 4, 3)
        ChkCaseInsensitiveSearch.Name = "ChkCaseInsensitiveSearch"
        ChkCaseInsensitiveSearch.Size = New Size(114, 19)
        ChkCaseInsensitiveSearch.TabIndex = 28
        ChkCaseInsensitiveSearch.Text = "Case Insensitive?"
        ChkCaseInsensitiveSearch.UseVisualStyleBackColor = True
        ChkCaseInsensitiveSearch.Visible = False
        ' 
        ' ChkColLogsAutoFill
        ' 
        ChkColLogsAutoFill.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        ChkColLogsAutoFill.AutoSize = True
        ChkColLogsAutoFill.Location = New Point(696, 442)
        ChkColLogsAutoFill.Margin = New Padding(4, 3, 4, 3)
        ChkColLogsAutoFill.Name = "ChkColLogsAutoFill"
        ChkColLogsAutoFill.Size = New Size(141, 19)
        ChkColLogsAutoFill.TabIndex = 29
        ChkColLogsAutoFill.Text = "Logs Column AutoFill"
        ChkColLogsAutoFill.UseVisualStyleBackColor = True
        ' 
        ' ChkRegExSearch
        ' 
        ChkRegExSearch.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        ChkRegExSearch.AutoSize = True
        ChkRegExSearch.Location = New Point(422, 442)
        ChkRegExSearch.Margin = New Padding(4, 3, 4, 3)
        ChkRegExSearch.Name = "ChkRegExSearch"
        ChkRegExSearch.Size = New Size(62, 19)
        ChkRegExSearch.TabIndex = 27
        ChkRegExSearch.Text = "Regex?"
        ChkRegExSearch.UseVisualStyleBackColor = True
        ChkRegExSearch.Visible = False
        ' 
        ' BtnSearch
        ' 
        BtnSearch.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        BtnSearch.Location = New Point(629, 436)
        BtnSearch.Margin = New Padding(4, 3, 4, 3)
        BtnSearch.Name = "BtnSearch"
        BtnSearch.Size = New Size(61, 27)
        BtnSearch.TabIndex = 26
        BtnSearch.Text = "Search"
        BtnSearch.UseVisualStyleBackColor = True
        BtnSearch.Visible = False
        ' 
        ' TxtSearchTerms
        ' 
        TxtSearchTerms.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        TxtSearchTerms.Location = New Point(243, 437)
        TxtSearchTerms.Margin = New Padding(4, 3, 4, 3)
        TxtSearchTerms.Name = "TxtSearchTerms"
        TxtSearchTerms.Size = New Size(172, 23)
        TxtSearchTerms.TabIndex = 25
        TxtSearchTerms.Visible = False
        ' 
        ' LblSearchLabel
        ' 
        LblSearchLabel.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        LblSearchLabel.AutoSize = True
        LblSearchLabel.Location = New Point(158, 441)
        LblSearchLabel.Margin = New Padding(4, 0, 4, 0)
        LblSearchLabel.Name = "LblSearchLabel"
        LblSearchLabel.Size = New Size(70, 15)
        LblSearchLabel.TabIndex = 24
        LblSearchLabel.Text = "Search Logs"
        LblSearchLabel.Visible = False
        ' 
        ' LoadingProgressBar
        ' 
        LoadingProgressBar.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        LoadingProgressBar.Location = New Point(848, 434)
        LoadingProgressBar.Margin = New Padding(4, 3, 4, 3)
        LoadingProgressBar.Name = "LoadingProgressBar"
        LoadingProgressBar.Size = New Size(701, 27)
        LoadingProgressBar.TabIndex = 30
        LoadingProgressBar.Visible = False
        ' 
        ' ChkAutoScroll
        ' 
        ChkAutoScroll.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        ChkAutoScroll.AutoSize = True
        ChkAutoScroll.Location = New Point(1466, 441)
        ChkAutoScroll.Margin = New Padding(4, 3, 4, 3)
        ChkAutoScroll.Name = "ChkAutoScroll"
        ChkAutoScroll.Size = New Size(84, 19)
        ChkAutoScroll.TabIndex = 31
        ChkAutoScroll.Text = "Auto Scroll"
        ChkAutoScroll.UseVisualStyleBackColor = True
        ' 
        ' ChkKeepIgnoredLogsPastUserLimit
        ' 
        ChkKeepIgnoredLogsPastUserLimit.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        ChkKeepIgnoredLogsPastUserLimit.AutoSize = True
        ChkKeepIgnoredLogsPastUserLimit.Location = New Point(1227, 441)
        ChkKeepIgnoredLogsPastUserLimit.Margin = New Padding(4, 3, 4, 3)
        ChkKeepIgnoredLogsPastUserLimit.Name = "ChkKeepIgnoredLogsPastUserLimit"
        ChkKeepIgnoredLogsPastUserLimit.Size = New Size(226, 19)
        ChkKeepIgnoredLogsPastUserLimit.TabIndex = 32
        ChkKeepIgnoredLogsPastUserLimit.Text = "Keep Ignored Logs Past User-Set Limit"
        ChkKeepIgnoredLogsPastUserLimit.UseVisualStyleBackColor = True
        ' 
        ' IgnoredLogsAndSearchResults
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1823, 490)
        Controls.Add(ChkKeepIgnoredLogsPastUserLimit)
        Controls.Add(ChkAutoScroll)
        Controls.Add(LoadingProgressBar)
        Controls.Add(ChkColLogsAutoFill)
        Controls.Add(BtnViewMainWindow)
        Controls.Add(BtnExport)
        Controls.Add(Logs)
        Controls.Add(StatusStrip1)
        Controls.Add(BtnClearIgnoredLogs)
        Controls.Add(ChkCaseInsensitiveSearch)
        Controls.Add(ChkRegExSearch)
        Controls.Add(BtnSearch)
        Controls.Add(TxtSearchTerms)
        Controls.Add(LblSearchLabel)
        Margin = New Padding(4, 3, 4, 3)
        MaximizeBox = False
        MinimumSize = New Size(1839, 529)
        Name = "IgnoredLogsAndSearchResults"
        Text = "Ignored Logs"
        CType(Logs, ComponentModel.ISupportInitialize).EndInit()
        LogsContextMenu.ResumeLayout(False)
        StatusStrip1.ResumeLayout(False)
        StatusStrip1.PerformLayout()
        ResumeLayout(False)
        PerformLayout()

    End Sub
    Friend WithEvents StatusStrip1 As StatusStrip
    Friend WithEvents LblCount As ToolStripStatusLabel
    Friend WithEvents Logs As DataGridView
    Friend WithEvents ColTime As DataGridViewTextBoxColumn
    Friend WithEvents colServerTime As DataGridViewTextBoxColumn
    Friend WithEvents ColIPAddress As DataGridViewTextBoxColumn
    Friend WithEvents ColLog As DataGridViewTextBoxColumn
    Friend WithEvents BtnExport As Button
    Friend WithEvents SaveFileDialog As SaveFileDialog
    Friend WithEvents BtnClearIgnoredLogs As Button
    Friend WithEvents BtnViewMainWindow As Button
    Friend WithEvents LogsContextMenu As ContextMenuStrip
    Friend WithEvents CopyLogTextToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents CopyRawLogTextToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents CreateAlertToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ColAlerts As DataGridViewTextBoxColumn
    Friend WithEvents ColRemoteProcess As DataGridViewTextBoxColumn
    Friend WithEvents ColFileName As DataGridViewTextBoxColumn
    Friend WithEvents ChkCaseInsensitiveSearch As CheckBox
    Friend WithEvents ChkRegExSearch As CheckBox
    Friend WithEvents BtnSearch As Button
    Friend WithEvents TxtSearchTerms As TextBox
    Friend WithEvents LblSearchLabel As Label
    Friend WithEvents OpenLogFileForViewingToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents colLogType As DataGridViewTextBoxColumn
    Friend WithEvents ColHostname As DataGridViewTextBoxColumn
    Friend WithEvents ExportSelectedLogsToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents LogsLoadedInLabel As ToolStripStatusLabel
    Friend WithEvents ChkColLogsAutoFill As CheckBox
    Friend WithEvents LoadingProgressBar As ProgressBar
    Friend WithEvents ViewIgnoredLogPatternToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents OpenLogForViewingToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ChkAutoScroll As CheckBox
    Friend WithEvents ChkKeepIgnoredLogsPastUserLimit As CheckBox
    Friend WithEvents ToolStripSelectedItems As ToolStripStatusLabel
End Class
