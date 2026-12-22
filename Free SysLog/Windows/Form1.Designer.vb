Imports Windows.Networking.Sockets

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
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

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        components = New ComponentModel.Container()
        BtnOpenLogLocation = New ToolStripMenuItem()
        LimitNumberOfIgnoredLogs = New ToolStripMenuItem()
        BtnOpenLogForViewing = New ToolStripMenuItem()
        BtnClearLog = New ToolStripMenuItem()
        BtnClearAllLogs = New ToolStripMenuItem()
        LogsOlderThanToolStripMenuItem = New ToolStripMenuItem()
        OlderThan1DayToolStripMenuItem = New ToolStripMenuItem()
        OlderThan2DaysToolStripMenuItem = New ToolStripMenuItem()
        OlderThan3DaysToolStripMenuItem = New ToolStripMenuItem()
        OlderThanAWeekToolStripMenuItem = New ToolStripMenuItem()
        AlertsHistory = New ToolStripMenuItem()
        BtnSaveLogsToDisk = New ToolStripMenuItem()
        ExportAllLogsToolStripMenuItem = New ToolStripMenuItem()
        StatusStrip = New StatusStrip()
        NumberOfLogs = New ToolStripStatusLabel()
        LblItemsSelected = New ToolStripStatusLabel()
        LblAutoSaved = New ToolStripStatusLabel()
        LblLogFileSize = New ToolStripStatusLabel()
        LblNumberOfIgnoredIncomingLogs = New ToolStripStatusLabel()
        LblAutoScrollStatus = New ToolStripStatusLabel()
        lblProcessUptime = New ToolStripStatusLabel()
        lblDataWrittenToDisk = New ToolStripStatusLabel()
        ChkEnableAutoScroll = New ToolStripMenuItem()
        ChkDisableAutoScrollUponScrolling = New ToolStripMenuItem()
        AutomaticallyCheckForUpdates = New ToolStripMenuItem()
        AskToOpenExplorerWhenSavingData = New ToolStripMenuItem()
        BtnCheckForUpdates = New ToolStripMenuItem()
        ChkEnableAutoSave = New ToolStripMenuItem()
        DeleteOldLogsAtMidnight = New ToolStripMenuItem()
        BackupOldLogsAfterClearingAtMidnight = New ToolStripMenuItem()
        ChkEnableStartAtUserStartup = New ToolStripMenuItem()
        ChkEnableTCPSyslogServer = New ToolStripMenuItem()
        StartUpDelay = New ToolStripMenuItem()
        ToolTip = New ToolTip(components)
        ChkRegExSearch = New CheckBox()
        MenuStrip = New MenuStrip()
        MainMenuToolStripMenuItem = New ToolStripMenuItem()
        AboutToolStripMenuItem = New ToolStripMenuItem()
        ImportExportSettingsToolStripMenuItem = New ToolStripMenuItem()
        ExportToolStripMenuItem = New ToolStripMenuItem()
        ImportToolStripMenuItem = New ToolStripMenuItem()
        OpenWindowsExplorerToAppConfigFile = New ToolStripMenuItem()
        StopServerStripMenuItem = New ToolStripMenuItem()
        ToolStripMenuSeparator = New ToolStripSeparator()
        CloseMe = New ToolStripMenuItem()
        LogFunctionsToolStripMenuItem = New ToolStripMenuItem()
        ClearNotificationLimits = New ToolStripMenuItem()
        IgnoredLogsToolStripMenuItem = New ToolStripMenuItem()
        ClearIgnoredLogsToolStripMenuItem = New ToolStripMenuItem()
        ViewIgnoredLogsToolStripMenuItem = New ToolStripMenuItem()
        ViewLogBackups = New ToolStripMenuItem()
        ZerooutIgnoredLogsCounterToolStripMenuItem = New ToolStripMenuItem()
        SettingsToolStripMenuItem = New ToolStripMenuItem()
        BackupFileNameDateFormatChooser = New ToolStripMenuItem()
        ChangeAlternatingColorToolStripMenuItem = New ToolStripMenuItem()
        ChangeFont = New ToolStripMenuItem()
        ChangeSyslogServerPortToolStripMenuItem = New ToolStripMenuItem()
        ClearIgnoredStatsAtMidnight = New ToolStripMenuItem()
        CompressBackupLogFilesToolStripMenuItem = New ToolStripMenuItem()
        ConfigureAlertsToolStripMenuItem = New ToolStripMenuItem()
        ConfigureHostnames = New ToolStripMenuItem()
        ConfigureIgnoredWordsAndPhrasesToolStripMenuItem = New ToolStripMenuItem()
        ConfigureReplacementsToolStripMenuItem = New ToolStripMenuItem()
        ConfigureSysLogMirrorServers = New ToolStripMenuItem()
        ConfigureTimeBetweenSameNotifications = New ToolStripMenuItem()
        ConfirmDelete = New ToolStripMenuItem()
        ChkDebug = New ToolStripMenuItem()
        ChkDeselectItemAfterMinimizingWindow = New ToolStripMenuItem()
        ChangeLogAutosaveIntervalToolStripMenuItem = New ToolStripMenuItem()
        ChkEnableConfirmCloseToolStripItem = New ToolStripMenuItem()
        IPv6Support = New ToolStripMenuItem()
        ChkEnableRecordingOfIgnoredLogs = New ToolStripMenuItem()
        IncludeButtonsOnNotifications = New ToolStripMenuItem()
        IncludeCommasInDHMS = New ToolStripMenuItem()
        ColLogsAutoFill = New ToolStripMenuItem()
        MinimizeToClockTray = New ToolStripMenuItem()
        NotificationLength = New ToolStripMenuItem()
        NotificationLengthLong = New ToolStripMenuItem()
        NotificationLengthShort = New ToolStripMenuItem()
        OnlySaveAlertedLogs = New ToolStripMenuItem()
        ProcessReplacementsInSyslogDataFirst = New ToolStripMenuItem()
        RemoveNumbersFromRemoteApp = New ToolStripMenuItem()
        SaveIgnoredLogCount = New ToolStripMenuItem()
        ShowCloseButtonOnNotifications = New ToolStripMenuItem()
        ShowLogAsAlertedEvenIfLimitedByTime = New ToolStripMenuItem()
        ShowRawLogOnLogViewer = New ToolStripMenuItem()
        DonationStripMenuItem = New ToolStripMenuItem()
        LblSearchLabel = New Label()
        TxtSearchTerms = New TextBox()
        BtnSearch = New Button()
        ChkCaseInsensitiveSearch = New CheckBox()
        Logs = New DataGridView()
        ColTime = New DataGridViewTextBoxColumn()
        colServerTime = New DataGridViewTextBoxColumn()
        colLogType = New DataGridViewTextBoxColumn()
        ColIPAddress = New DataGridViewTextBoxColumn()
        ColHostname = New DataGridViewTextBoxColumn()
        ColRemoteProcess = New DataGridViewTextBoxColumn()
        ColLog = New DataGridViewTextBoxColumn()
        ColAlerts = New DataGridViewTextBoxColumn()
        colDelete = New DataGridViewCheckBoxColumn()
        LogsMenu = New ContextMenuStrip(components)
        CopyLogTextToolStripMenuItem = New ToolStripMenuItem()
        CopyRawLogTextToolStripMenuItem = New ToolStripMenuItem()
        CreateAlertToolStripMenuItem = New ToolStripMenuItem()
        CreateIgnoredLogToolStripMenuItem = New ToolStripMenuItem()
        CreateReplacementToolStripMenuItem = New ToolStripMenuItem()
        DeleteLogsToolStripMenuItem = New ToolStripMenuItem()
        DeleteSimilarLogsToolStripMenuItem = New ToolStripMenuItem()
        ExportsLogsToolStripMenuItem = New ToolStripMenuItem()
        OpenLogViewerToolStripMenuItem = New ToolStripMenuItem()
        NotifyIcon = New NotifyIcon(components)
        IconMenu = New ContextMenuStrip(components)
        ReOpenToolStripMenuItem = New ToolStripMenuItem()
        LogsHeaderMenu = New ContextMenuStrip(components)
        LogsMenuHideAlertsColumn = New ToolStripMenuItem()
        LogsMenuHideHostnameColumn = New ToolStripMenuItem()
        LogsMenuHideLogTypeColumn = New ToolStripMenuItem()
        LogsMenuHideServerTimeColumn = New ToolStripMenuItem()
        btnShowLimit = New Button()
        LoadingProgressBar = New ProgressBar()
        boxLimiter = New ComboBox()
        boxLimitBy = New ComboBox()
        lblLimitBy = New Label()
        BottomMenu = New ContextMenuStrip(components)
        EnableAutoScrollToolStripMenuItem = New ToolStripMenuItem()
        StatusStrip.SuspendLayout()
        MenuStrip.SuspendLayout()
        CType(Logs, ComponentModel.ISupportInitialize).BeginInit()
        LogsMenu.SuspendLayout()
        IconMenu.SuspendLayout()
        LogsHeaderMenu.SuspendLayout()
        BottomMenu.SuspendLayout()
        SuspendLayout()
        ' 
        ' BtnOpenLogLocation
        ' 
        BtnOpenLogLocation.Name = "BtnOpenLogLocation"
        BtnOpenLogLocation.Size = New Size(239, 22)
        BtnOpenLogLocation.Text = "Open Log File Location"
        ' 
        ' LimitNumberOfIgnoredLogs
        ' 
        LimitNumberOfIgnoredLogs.Name = "LimitNumberOfIgnoredLogs"
        LimitNumberOfIgnoredLogs.Size = New Size(239, 22)
        LimitNumberOfIgnoredLogs.Text = "Limit Number of Ignored Logs"
        LimitNumberOfIgnoredLogs.ToolTipText = "Limits the number of ignored logs that stored in system RAM by the program."
        ' 
        ' BtnOpenLogForViewing
        ' 
        BtnOpenLogForViewing.Name = "BtnOpenLogForViewing"
        BtnOpenLogForViewing.Size = New Size(239, 22)
        BtnOpenLogForViewing.Text = "Open Log File for Viewing"
        ' 
        ' BtnClearLog
        ' 
        BtnClearLog.DropDownItems.AddRange(New ToolStripItem() {BtnClearAllLogs, LogsOlderThanToolStripMenuItem})
        BtnClearLog.Enabled = False
        BtnClearLog.Name = "BtnClearLog"
        BtnClearLog.Size = New Size(239, 22)
        BtnClearLog.Text = "Clear Logs"
        ' 
        ' BtnClearAllLogs
        ' 
        BtnClearAllLogs.Name = "BtnClearAllLogs"
        BtnClearAllLogs.Size = New Size(165, 22)
        BtnClearAllLogs.Text = "All Logs"
        ' 
        ' LogsOlderThanToolStripMenuItem
        ' 
        LogsOlderThanToolStripMenuItem.DropDownItems.AddRange(New ToolStripItem() {OlderThan1DayToolStripMenuItem, OlderThan2DaysToolStripMenuItem, OlderThan3DaysToolStripMenuItem, OlderThanAWeekToolStripMenuItem})
        LogsOlderThanToolStripMenuItem.Name = "LogsOlderThanToolStripMenuItem"
        LogsOlderThanToolStripMenuItem.Size = New Size(165, 22)
        LogsOlderThanToolStripMenuItem.Text = "Logs older than..."
        ' 
        ' OlderThan1DayToolStripMenuItem
        ' 
        OlderThan1DayToolStripMenuItem.Name = "OlderThan1DayToolStripMenuItem"
        OlderThan1DayToolStripMenuItem.Size = New Size(169, 22)
        OlderThan1DayToolStripMenuItem.Text = "Older than 1 day"
        ' 
        ' OlderThan2DaysToolStripMenuItem
        ' 
        OlderThan2DaysToolStripMenuItem.Name = "OlderThan2DaysToolStripMenuItem"
        OlderThan2DaysToolStripMenuItem.Size = New Size(169, 22)
        OlderThan2DaysToolStripMenuItem.Text = "Older than 2 days"
        ' 
        ' OlderThan3DaysToolStripMenuItem
        ' 
        OlderThan3DaysToolStripMenuItem.Name = "OlderThan3DaysToolStripMenuItem"
        OlderThan3DaysToolStripMenuItem.Size = New Size(169, 22)
        OlderThan3DaysToolStripMenuItem.Text = "Older than 3 days"
        ' 
        ' OlderThanAWeekToolStripMenuItem
        ' 
        OlderThanAWeekToolStripMenuItem.Name = "OlderThanAWeekToolStripMenuItem"
        OlderThanAWeekToolStripMenuItem.Size = New Size(169, 22)
        OlderThanAWeekToolStripMenuItem.Text = "Older than a week"
        ' 
        ' AlertsHistory
        ' 
        AlertsHistory.Name = "AlertsHistory"
        AlertsHistory.Size = New Size(239, 22)
        AlertsHistory.Text = "Alerts History"
        ' 
        ' BtnSaveLogsToDisk
        ' 
        BtnSaveLogsToDisk.Enabled = False
        BtnSaveLogsToDisk.Name = "BtnSaveLogsToDisk"
        BtnSaveLogsToDisk.Size = New Size(239, 22)
        BtnSaveLogsToDisk.Text = "Save Logs to Disk"
        ' 
        ' ExportAllLogsToolStripMenuItem
        ' 
        ExportAllLogsToolStripMenuItem.Name = "ExportAllLogsToolStripMenuItem"
        ExportAllLogsToolStripMenuItem.Size = New Size(239, 22)
        ExportAllLogsToolStripMenuItem.Text = "Export All Logs"
        ' 
        ' StatusStrip
        ' 
        StatusStrip.Items.AddRange(New ToolStripItem() {NumberOfLogs, LblItemsSelected, LblAutoSaved, LblLogFileSize, LblNumberOfIgnoredIncomingLogs, LblAutoScrollStatus, lblProcessUptime, lblDataWrittenToDisk})
        StatusStrip.Location = New Point(0, 493)
        StatusStrip.Name = "StatusStrip"
        StatusStrip.Padding = New Padding(1, 0, 16, 0)
        StatusStrip.Size = New Size(1371, 22)
        StatusStrip.TabIndex = 4
        StatusStrip.Text = "StatusStrip"
        ' 
        ' NumberOfLogs
        ' 
        NumberOfLogs.Margin = New Padding(0, 3, 25, 2)
        NumberOfLogs.Name = "NumberOfLogs"
        NumberOfLogs.Size = New Size(138, 17)
        NumberOfLogs.Text = "Number of Log Entries: 0"
        ' 
        ' LblItemsSelected
        ' 
        LblItemsSelected.Margin = New Padding(0, 3, 25, 2)
        LblItemsSelected.Name = "LblItemsSelected"
        LblItemsSelected.Size = New Size(91, 17)
        LblItemsSelected.Text = "Selected Logs: 0"
        LblItemsSelected.Visible = False
        ' 
        ' LblAutoSaved
        ' 
        LblAutoSaved.Margin = New Padding(0, 3, 25, 2)
        LblAutoSaved.Name = "LblAutoSaved"
        LblAutoSaved.Size = New Size(193, 17)
        LblAutoSaved.Text = "Last Auto-Saved At: (Not Specified)"
        ' 
        ' LblLogFileSize
        ' 
        LblLogFileSize.Margin = New Padding(0, 3, 25, 2)
        LblLogFileSize.Name = "LblLogFileSize"
        LblLogFileSize.Size = New Size(156, 17)
        LblLogFileSize.Text = "Log File Size: (Not Specified)"
        ' 
        ' LblNumberOfIgnoredIncomingLogs
        ' 
        LblNumberOfIgnoredIncomingLogs.Margin = New Padding(0, 3, 25, 2)
        LblNumberOfIgnoredIncomingLogs.Name = "LblNumberOfIgnoredIncomingLogs"
        LblNumberOfIgnoredIncomingLogs.Size = New Size(203, 17)
        LblNumberOfIgnoredIncomingLogs.Text = "Number of Ignored Incoming Logs: 0"
        ' 
        ' LblAutoScrollStatus
        ' 
        LblAutoScrollStatus.Margin = New Padding(0, 3, 25, 2)
        LblAutoScrollStatus.Name = "LblAutoScrollStatus"
        LblAutoScrollStatus.Size = New Size(151, 17)
        LblAutoScrollStatus.Text = "Auto Scroll Status: Disabled"
        ' 
        ' lblProcessUptime
        ' 
        lblProcessUptime.Margin = New Padding(0, 3, 25, 2)
        lblProcessUptime.Name = "lblProcessUptime"
        lblProcessUptime.Size = New Size(98, 17)
        lblProcessUptime.Text = "Program Uptime:"
        ' 
        ' lblDataWrittenToDisk
        ' 
        lblDataWrittenToDisk.Name = "lblDataWrittenToDisk"
        lblDataWrittenToDisk.Size = New Size(155, 17)
        lblDataWrittenToDisk.Text = "Data Written to Disk: 0 Bytes"
        ' 
        ' ChkEnableAutoScroll
        ' 
        ChkEnableAutoScroll.CheckOnClick = True
        ChkEnableAutoScroll.Name = "ChkEnableAutoScroll"
        ChkEnableAutoScroll.Size = New Size(319, 22)
        ChkEnableAutoScroll.Text = "Enable Auto Scroll"
        ' 
        ' ChkDisableAutoScrollUponScrolling
        ' 
        ChkDisableAutoScrollUponScrolling.CheckOnClick = True
        ChkDisableAutoScrollUponScrolling.Name = "ChkDisableAutoScrollUponScrolling"
        ChkDisableAutoScrollUponScrolling.Size = New Size(319, 22)
        ChkDisableAutoScrollUponScrolling.Text = "        Disable Auto Scroll upon scrolling"
        ' 
        ' AutomaticallyCheckForUpdates
        ' 
        AutomaticallyCheckForUpdates.CheckOnClick = True
        AutomaticallyCheckForUpdates.Name = "AutomaticallyCheckForUpdates"
        AutomaticallyCheckForUpdates.Size = New Size(319, 22)
        AutomaticallyCheckForUpdates.Text = "Automatically Check for Updates"
        ' 
        ' AskToOpenExplorerWhenSavingData
        ' 
        AskToOpenExplorerWhenSavingData.CheckOnClick = True
        AskToOpenExplorerWhenSavingData.Name = "AskToOpenExplorerWhenSavingData"
        AskToOpenExplorerWhenSavingData.Size = New Size(319, 22)
        AskToOpenExplorerWhenSavingData.Text = "Ask to open Explorer after saving a file to disk"
        ' 
        ' BtnCheckForUpdates
        ' 
        BtnCheckForUpdates.Name = "BtnCheckForUpdates"
        BtnCheckForUpdates.Size = New Size(338, 22)
        BtnCheckForUpdates.Text = "Check for Updates"
        ' 
        ' ChkEnableAutoSave
        ' 
        ChkEnableAutoSave.CheckOnClick = True
        ChkEnableAutoSave.Name = "ChkEnableAutoSave"
        ChkEnableAutoSave.Size = New Size(319, 22)
        ChkEnableAutoSave.Text = "Enable Auto Save"
        ' 
        ' DeleteOldLogsAtMidnight
        ' 
        DeleteOldLogsAtMidnight.CheckOnClick = True
        DeleteOldLogsAtMidnight.Name = "DeleteOldLogsAtMidnight"
        DeleteOldLogsAtMidnight.Size = New Size(319, 22)
        DeleteOldLogsAtMidnight.Text = "Delete Old Logs at Midnight"
        ' 
        ' BackupOldLogsAfterClearingAtMidnight
        ' 
        BackupOldLogsAfterClearingAtMidnight.CheckOnClick = True
        BackupOldLogsAfterClearingAtMidnight.Enabled = False
        BackupOldLogsAfterClearingAtMidnight.Name = "BackupOldLogsAfterClearingAtMidnight"
        BackupOldLogsAfterClearingAtMidnight.Size = New Size(319, 22)
        BackupOldLogsAfterClearingAtMidnight.Text = "        Backup old logs after clearing at midnight"
        ' 
        ' ChkEnableStartAtUserStartup
        ' 
        ChkEnableStartAtUserStartup.CheckOnClick = True
        ChkEnableStartAtUserStartup.Name = "ChkEnableStartAtUserStartup"
        ChkEnableStartAtUserStartup.Size = New Size(319, 22)
        ChkEnableStartAtUserStartup.Text = "Enable Start at Startup"
        ' 
        ' ChkEnableTCPSyslogServer
        ' 
        ChkEnableTCPSyslogServer.CheckOnClick = True
        ChkEnableTCPSyslogServer.Name = "ChkEnableTCPSyslogServer"
        ChkEnableTCPSyslogServer.Size = New Size(319, 22)
        ChkEnableTCPSyslogServer.Text = "Enable TCP Syslog Server"
        ' 
        ' StartUpDelay
        ' 
        StartUpDelay.Enabled = False
        StartUpDelay.Name = "StartUpDelay"
        StartUpDelay.Size = New Size(319, 22)
        StartUpDelay.Text = "        Startup Delay"
        ' 
        ' ChkRegExSearch
        ' 
        ChkRegExSearch.AutoSize = True
        ChkRegExSearch.Location = New Point(279, 36)
        ChkRegExSearch.Margin = New Padding(4, 3, 4, 3)
        ChkRegExSearch.Name = "ChkRegExSearch"
        ChkRegExSearch.Size = New Size(62, 19)
        ChkRegExSearch.TabIndex = 16
        ChkRegExSearch.Text = "Regex?"
        ToolTip.SetToolTip(ChkRegExSearch, "Be careful with regex searches, a malformed regex pattern may cause the program to malfunction.")
        ChkRegExSearch.UseVisualStyleBackColor = True
        ' 
        ' MenuStrip
        ' 
        MenuStrip.Items.AddRange(New ToolStripItem() {MainMenuToolStripMenuItem, LogFunctionsToolStripMenuItem, SettingsToolStripMenuItem, DonationStripMenuItem})
        MenuStrip.Location = New Point(0, 0)
        MenuStrip.Name = "MenuStrip"
        MenuStrip.Padding = New Padding(7, 2, 0, 2)
        MenuStrip.Size = New Size(1371, 24)
        MenuStrip.TabIndex = 12
        MenuStrip.Text = "MenuStrip1"
        ' 
        ' MainMenuToolStripMenuItem
        ' 
        MainMenuToolStripMenuItem.DropDownItems.AddRange(New ToolStripItem() {AboutToolStripMenuItem, BtnCheckForUpdates, ImportExportSettingsToolStripMenuItem, OpenWindowsExplorerToAppConfigFile, StopServerStripMenuItem, ToolStripMenuSeparator, CloseMe})
        MainMenuToolStripMenuItem.Name = "MainMenuToolStripMenuItem"
        MainMenuToolStripMenuItem.Size = New Size(80, 20)
        MainMenuToolStripMenuItem.Text = "Main Menu"
        ' 
        ' AboutToolStripMenuItem
        ' 
        AboutToolStripMenuItem.Name = "AboutToolStripMenuItem"
        AboutToolStripMenuItem.Size = New Size(338, 22)
        AboutToolStripMenuItem.Text = "About"
        ' 
        ' ImportExportSettingsToolStripMenuItem
        ' 
        ImportExportSettingsToolStripMenuItem.DropDownItems.AddRange(New ToolStripItem() {ExportToolStripMenuItem, ImportToolStripMenuItem})
        ImportExportSettingsToolStripMenuItem.Name = "ImportExportSettingsToolStripMenuItem"
        ImportExportSettingsToolStripMenuItem.Size = New Size(338, 22)
        ImportExportSettingsToolStripMenuItem.Text = "Import/Export Program Settings"
        ' 
        ' ExportToolStripMenuItem
        ' 
        ExportToolStripMenuItem.Name = "ExportToolStripMenuItem"
        ExportToolStripMenuItem.Size = New Size(110, 22)
        ExportToolStripMenuItem.Text = "Export"
        ' 
        ' ImportToolStripMenuItem
        ' 
        ImportToolStripMenuItem.Name = "ImportToolStripMenuItem"
        ImportToolStripMenuItem.Size = New Size(110, 22)
        ImportToolStripMenuItem.Text = "Import"
        ' 
        ' OpenWindowsExplorerToAppConfigFile
        ' 
        OpenWindowsExplorerToAppConfigFile.Name = "OpenWindowsExplorerToAppConfigFile"
        OpenWindowsExplorerToAppConfigFile.Size = New Size(338, 22)
        OpenWindowsExplorerToAppConfigFile.Text = "Open Windows Explorer to Application Config File"
        ' 
        ' StopServerStripMenuItem
        ' 
        StopServerStripMenuItem.Name = "StopServerStripMenuItem"
        StopServerStripMenuItem.Size = New Size(338, 22)
        StopServerStripMenuItem.Text = "Stop Server"
        ' 
        ' ToolStripMenuSeparator
        ' 
        ToolStripMenuSeparator.Name = "ToolStripMenuSeparator"
        ToolStripMenuSeparator.Size = New Size(335, 6)
        ' 
        ' CloseMe
        ' 
        CloseMe.Name = "CloseMe"
        CloseMe.Size = New Size(338, 22)
        CloseMe.Text = "Close"
        ' 
        ' LogFunctionsToolStripMenuItem
        ' 
        LogFunctionsToolStripMenuItem.DropDownItems.AddRange(New ToolStripItem() {AlertsHistory, BtnClearLog, ClearNotificationLimits, ExportAllLogsToolStripMenuItem, IgnoredLogsToolStripMenuItem, LimitNumberOfIgnoredLogs, BtnOpenLogLocation, BtnOpenLogForViewing, BtnSaveLogsToDisk, ViewLogBackups, ZerooutIgnoredLogsCounterToolStripMenuItem})
        LogFunctionsToolStripMenuItem.Name = "LogFunctionsToolStripMenuItem"
        LogFunctionsToolStripMenuItem.Size = New Size(94, 20)
        LogFunctionsToolStripMenuItem.Text = "Log Functions"
        ' 
        ' ClearNotificationLimits
        ' 
        ClearNotificationLimits.Name = "ClearNotificationLimits"
        ClearNotificationLimits.Size = New Size(239, 22)
        ClearNotificationLimits.Text = "Clear Notification Limits"
        ' 
        ' IgnoredLogsToolStripMenuItem
        ' 
        IgnoredLogsToolStripMenuItem.DropDownItems.AddRange(New ToolStripItem() {ClearIgnoredLogsToolStripMenuItem, ViewIgnoredLogsToolStripMenuItem})
        IgnoredLogsToolStripMenuItem.Name = "IgnoredLogsToolStripMenuItem"
        IgnoredLogsToolStripMenuItem.Size = New Size(239, 22)
        IgnoredLogsToolStripMenuItem.Text = "Ignored Logs"
        ' 
        ' ClearIgnoredLogsToolStripMenuItem
        ' 
        ClearIgnoredLogsToolStripMenuItem.Enabled = False
        ClearIgnoredLogsToolStripMenuItem.Name = "ClearIgnoredLogsToolStripMenuItem"
        ClearIgnoredLogsToolStripMenuItem.Size = New Size(101, 22)
        ClearIgnoredLogsToolStripMenuItem.Text = "Clear"
        ' 
        ' ViewIgnoredLogsToolStripMenuItem
        ' 
        ViewIgnoredLogsToolStripMenuItem.Name = "ViewIgnoredLogsToolStripMenuItem"
        ViewIgnoredLogsToolStripMenuItem.Size = New Size(101, 22)
        ViewIgnoredLogsToolStripMenuItem.Text = "View"
        ' 
        ' ViewLogBackups
        ' 
        ViewLogBackups.Name = "ViewLogBackups"
        ViewLogBackups.Size = New Size(239, 22)
        ViewLogBackups.Text = "View Log Backups"
        ViewLogBackups.Visible = False
        ' 
        ' ZerooutIgnoredLogsCounterToolStripMenuItem
        ' 
        ZerooutIgnoredLogsCounterToolStripMenuItem.Name = "ZerooutIgnoredLogsCounterToolStripMenuItem"
        ZerooutIgnoredLogsCounterToolStripMenuItem.Size = New Size(239, 22)
        ZerooutIgnoredLogsCounterToolStripMenuItem.Text = "Zero-out Ignored Logs Counter"
        ' 
        ' SettingsToolStripMenuItem
        ' 
        SettingsToolStripMenuItem.DropDownItems.AddRange(New ToolStripItem() {AskToOpenExplorerWhenSavingData, AutomaticallyCheckForUpdates, BackupFileNameDateFormatChooser, ChangeAlternatingColorToolStripMenuItem, ChangeFont, ChangeSyslogServerPortToolStripMenuItem, ClearIgnoredStatsAtMidnight, CompressBackupLogFilesToolStripMenuItem, ConfigureAlertsToolStripMenuItem, ConfigureHostnames, ConfigureIgnoredWordsAndPhrasesToolStripMenuItem, ConfigureReplacementsToolStripMenuItem, ConfigureSysLogMirrorServers, ConfigureTimeBetweenSameNotifications, ConfirmDelete, ChkDebug, ChkDeselectItemAfterMinimizingWindow, DeleteOldLogsAtMidnight, BackupOldLogsAfterClearingAtMidnight, ChkEnableAutoSave, ChangeLogAutosaveIntervalToolStripMenuItem, ChkEnableAutoScroll, ChkDisableAutoScrollUponScrolling, ChkEnableConfirmCloseToolStripItem, IPv6Support, ChkEnableRecordingOfIgnoredLogs, ChkEnableTCPSyslogServer, ChkEnableStartAtUserStartup, StartUpDelay, IncludeButtonsOnNotifications, IncludeCommasInDHMS, ColLogsAutoFill, MinimizeToClockTray, NotificationLength, OnlySaveAlertedLogs, ProcessReplacementsInSyslogDataFirst, RemoveNumbersFromRemoteApp, SaveIgnoredLogCount, ShowCloseButtonOnNotifications, ShowLogAsAlertedEvenIfLimitedByTime, ShowRawLogOnLogViewer})
        SettingsToolStripMenuItem.Name = "SettingsToolStripMenuItem"
        SettingsToolStripMenuItem.Size = New Size(61, 20)
        SettingsToolStripMenuItem.Text = "Settings"
        ' 
        ' BackupFileNameDateFormatChooser
        ' 
        BackupFileNameDateFormatChooser.Name = "BackupFileNameDateFormatChooser"
        BackupFileNameDateFormatChooser.Size = New Size(319, 22)
        BackupFileNameDateFormatChooser.Text = "Backup File Name Date Format Chooser"
        ' 
        ' ChangeAlternatingColorToolStripMenuItem
        ' 
        ChangeAlternatingColorToolStripMenuItem.Name = "ChangeAlternatingColorToolStripMenuItem"
        ChangeAlternatingColorToolStripMenuItem.Size = New Size(319, 22)
        ChangeAlternatingColorToolStripMenuItem.Text = "Change Alternating Row Color"
        ' 
        ' ChangeFont
        ' 
        ChangeFont.Name = "ChangeFont"
        ChangeFont.Size = New Size(319, 22)
        ChangeFont.Text = "Change Font"
        ' 
        ' ChangeSyslogServerPortToolStripMenuItem
        ' 
        ChangeSyslogServerPortToolStripMenuItem.Name = "ChangeSyslogServerPortToolStripMenuItem"
        ChangeSyslogServerPortToolStripMenuItem.Size = New Size(319, 22)
        ChangeSyslogServerPortToolStripMenuItem.Text = "Change Syslog Server Port"
        ' 
        ' ClearIgnoredStatsAtMidnight
        ' 
        ClearIgnoredStatsAtMidnight.CheckOnClick = True
        ClearIgnoredStatsAtMidnight.Name = "ClearIgnoredStatsAtMidnight"
        ClearIgnoredStatsAtMidnight.Size = New Size(319, 22)
        ClearIgnoredStatsAtMidnight.Text = "Clear Ignored Log Stats at Midnight"
        ' 
        ' CompressBackupLogFilesToolStripMenuItem
        ' 
        CompressBackupLogFilesToolStripMenuItem.CheckOnClick = True
        CompressBackupLogFilesToolStripMenuItem.Name = "CompressBackupLogFilesToolStripMenuItem"
        CompressBackupLogFilesToolStripMenuItem.Size = New Size(319, 22)
        CompressBackupLogFilesToolStripMenuItem.Text = "Compress Backup Log Files"
        ' 
        ' ConfigureAlertsToolStripMenuItem
        ' 
        ConfigureAlertsToolStripMenuItem.Name = "ConfigureAlertsToolStripMenuItem"
        ConfigureAlertsToolStripMenuItem.Size = New Size(319, 22)
        ConfigureAlertsToolStripMenuItem.Text = "Configure Alerts"
        ' 
        ' ConfigureHostnames
        ' 
        ConfigureHostnames.Name = "ConfigureHostnames"
        ConfigureHostnames.Size = New Size(319, 22)
        ConfigureHostnames.Text = "Configure Custom Hostnames/Device Names"
        ' 
        ' ConfigureIgnoredWordsAndPhrasesToolStripMenuItem
        ' 
        ConfigureIgnoredWordsAndPhrasesToolStripMenuItem.Name = "ConfigureIgnoredWordsAndPhrasesToolStripMenuItem"
        ConfigureIgnoredWordsAndPhrasesToolStripMenuItem.Size = New Size(319, 22)
        ConfigureIgnoredWordsAndPhrasesToolStripMenuItem.Text = "Configure Ignored Words and Phrases"
        ' 
        ' ConfigureReplacementsToolStripMenuItem
        ' 
        ConfigureReplacementsToolStripMenuItem.Name = "ConfigureReplacementsToolStripMenuItem"
        ConfigureReplacementsToolStripMenuItem.Size = New Size(319, 22)
        ConfigureReplacementsToolStripMenuItem.Text = "Configure Replacements"
        ' 
        ' ConfigureSysLogMirrorServers
        ' 
        ConfigureSysLogMirrorServers.Name = "ConfigureSysLogMirrorServers"
        ConfigureSysLogMirrorServers.Size = New Size(319, 22)
        ConfigureSysLogMirrorServers.Text = "Configure SysLog Mirror Clients"
        ' 
        ' ConfigureTimeBetweenSameNotifications
        ' 
        ConfigureTimeBetweenSameNotifications.Name = "ConfigureTimeBetweenSameNotifications"
        ConfigureTimeBetweenSameNotifications.Size = New Size(319, 22)
        ConfigureTimeBetweenSameNotifications.Text = "Configure Time Between Same Notifications"
        ' 
        ' ConfirmDelete
        ' 
        ConfirmDelete.CheckOnClick = True
        ConfirmDelete.Name = "ConfirmDelete"
        ConfirmDelete.Size = New Size(319, 22)
        ConfirmDelete.Text = "Confirm Deletion of Logs"
        ' 
        ' ChkDebug
        ' 
        ChkDebug.CheckOnClick = True
        ChkDebug.Name = "ChkDebug"
        ChkDebug.Size = New Size(319, 22)
        ChkDebug.Text = "Debug Mode"
        ChkDebug.ToolTipText = "Enables debug data from the program to be written to the Syslog Data."
        ' 
        ' ChkDeselectItemAfterMinimizingWindow
        ' 
        ChkDeselectItemAfterMinimizingWindow.CheckOnClick = True
        ChkDeselectItemAfterMinimizingWindow.Name = "ChkDeselectItemAfterMinimizingWindow"
        ChkDeselectItemAfterMinimizingWindow.Size = New Size(319, 22)
        ChkDeselectItemAfterMinimizingWindow.Text = "De-Select Items When Minimizing Window"
        ' 
        ' ChangeLogAutosaveIntervalToolStripMenuItem
        ' 
        ChangeLogAutosaveIntervalToolStripMenuItem.Name = "ChangeLogAutosaveIntervalToolStripMenuItem"
        ChangeLogAutosaveIntervalToolStripMenuItem.Size = New Size(319, 22)
        ChangeLogAutosaveIntervalToolStripMenuItem.Text = "        Change Log Autosave Interval"
        ' 
        ' ChkEnableConfirmCloseToolStripItem
        ' 
        ChkEnableConfirmCloseToolStripItem.CheckOnClick = True
        ChkEnableConfirmCloseToolStripItem.Name = "ChkEnableConfirmCloseToolStripItem"
        ChkEnableConfirmCloseToolStripItem.Size = New Size(319, 22)
        ChkEnableConfirmCloseToolStripItem.Text = "Enable Confirm Close"
        ' 
        ' IPv6Support
        ' 
        IPv6Support.CheckOnClick = True
        IPv6Support.Name = "IPv6Support"
        IPv6Support.Size = New Size(319, 22)
        IPv6Support.Text = "Enable IPv6 Support"
        ' 
        ' ChkEnableRecordingOfIgnoredLogs
        ' 
        ChkEnableRecordingOfIgnoredLogs.CheckOnClick = True
        ChkEnableRecordingOfIgnoredLogs.Name = "ChkEnableRecordingOfIgnoredLogs"
        ChkEnableRecordingOfIgnoredLogs.Size = New Size(319, 22)
        ChkEnableRecordingOfIgnoredLogs.Text = "Enable Recording of Ignored Logs"
        ChkEnableRecordingOfIgnoredLogs.ToolTipText = "When enabled, ignored logs are only stored in the program's memory and are not written to disk."
        ' 
        ' IncludeButtonsOnNotifications
        ' 
        IncludeButtonsOnNotifications.CheckOnClick = True
        IncludeButtonsOnNotifications.Name = "IncludeButtonsOnNotifications"
        IncludeButtonsOnNotifications.Size = New Size(319, 22)
        IncludeButtonsOnNotifications.Text = "Include Buttons on Notifications"
        ' 
        ' IncludeCommasInDHMS
        ' 
        IncludeCommasInDHMS.CheckOnClick = True
        IncludeCommasInDHMS.Name = "IncludeCommasInDHMS"
        IncludeCommasInDHMS.Size = New Size(319, 22)
        IncludeCommasInDHMS.Text = "Include Commas in DHMS Strings"
        IncludeCommasInDHMS.ToolTipText = "Changes how DHMS strings are shown." & vbCrLf & """d, h, m, s"" or ""d h m s"""
        ' 
        ' ColLogsAutoFill
        ' 
        ColLogsAutoFill.CheckOnClick = True
        ColLogsAutoFill.Name = "ColLogsAutoFill"
        ColLogsAutoFill.Size = New Size(319, 22)
        ColLogsAutoFill.Text = "Log Column AutoFill"
        ' 
        ' MinimizeToClockTray
        ' 
        MinimizeToClockTray.CheckOnClick = True
        MinimizeToClockTray.Name = "MinimizeToClockTray"
        MinimizeToClockTray.Size = New Size(319, 22)
        MinimizeToClockTray.Text = "Minimize to Clock Tray"
        ' 
        ' NotificationLength
        ' 
        NotificationLength.DropDownItems.AddRange(New ToolStripItem() {NotificationLengthLong, NotificationLengthShort})
        NotificationLength.Name = "NotificationLength"
        NotificationLength.Size = New Size(319, 22)
        NotificationLength.Text = "Notification Length"
        ' 
        ' NotificationLengthLong
        ' 
        NotificationLengthLong.CheckOnClick = True
        NotificationLengthLong.Name = "NotificationLengthLong"
        NotificationLengthLong.Size = New Size(102, 22)
        NotificationLengthLong.Text = "Long"
        ' 
        ' NotificationLengthShort
        ' 
        NotificationLengthShort.CheckOnClick = True
        NotificationLengthShort.Name = "NotificationLengthShort"
        NotificationLengthShort.Size = New Size(102, 22)
        NotificationLengthShort.Text = "Short"
        ' 
        ' OnlySaveAlertedLogs
        ' 
        OnlySaveAlertedLogs.CheckOnClick = True
        OnlySaveAlertedLogs.Name = "OnlySaveAlertedLogs"
        OnlySaveAlertedLogs.Size = New Size(319, 22)
        OnlySaveAlertedLogs.Text = "Only Save Alerted Logs"
        ' 
        ' ProcessReplacementsInSyslogDataFirst
        ' 
        ProcessReplacementsInSyslogDataFirst.CheckOnClick = True
        ProcessReplacementsInSyslogDataFirst.Name = "ProcessReplacementsInSyslogDataFirst"
        ProcessReplacementsInSyslogDataFirst.Size = New Size(319, 22)
        ProcessReplacementsInSyslogDataFirst.Text = "Process Replacements in Syslog Data First"
        ' 
        ' RemoveNumbersFromRemoteApp
        ' 
        RemoveNumbersFromRemoteApp.CheckOnClick = True
        RemoveNumbersFromRemoteApp.Name = "RemoveNumbersFromRemoteApp"
        RemoveNumbersFromRemoteApp.Size = New Size(319, 22)
        RemoveNumbersFromRemoteApp.Text = "Remove Numbers From Remote App"
        ' 
        ' SaveIgnoredLogCount
        ' 
        SaveIgnoredLogCount.CheckOnClick = True
        SaveIgnoredLogCount.Name = "SaveIgnoredLogCount"
        SaveIgnoredLogCount.Size = New Size(319, 22)
        SaveIgnoredLogCount.Text = "Save Ignored Log Count"
        SaveIgnoredLogCount.ToolTipText = "Saves the ignored log count and ignored rule stat data to disk for historical analysis." & vbCrLf & "Before it was for the funzies, now this can be an incredible tool to help you fine tune rules."
        ' 
        ' ShowCloseButtonOnNotifications
        ' 
        ShowCloseButtonOnNotifications.CheckOnClick = True
        ShowCloseButtonOnNotifications.Name = "ShowCloseButtonOnNotifications"
        ShowCloseButtonOnNotifications.Size = New Size(319, 22)
        ShowCloseButtonOnNotifications.Text = "Show Close Button on Notifications"
        ' 
        ' ShowLogAsAlertedEvenIfLimitedByTime
        ' 
        ShowLogAsAlertedEvenIfLimitedByTime.CheckOnClick = True
        ShowLogAsAlertedEvenIfLimitedByTime.Name = "ShowLogAsAlertedEvenIfLimitedByTime"
        ShowLogAsAlertedEvenIfLimitedByTime.Size = New Size(319, 22)
        ShowLogAsAlertedEvenIfLimitedByTime.Text = "Show Log as Alerted Even if Limited by Time"
        ' 
        ' ShowRawLogOnLogViewer
        ' 
        ShowRawLogOnLogViewer.CheckOnClick = True
        ShowRawLogOnLogViewer.Name = "ShowRawLogOnLogViewer"
        ShowRawLogOnLogViewer.Size = New Size(319, 22)
        ShowRawLogOnLogViewer.Text = "Show Raw Log on Log Viewer Window"
        ' 
        ' DonationStripMenuItem
        ' 
        DonationStripMenuItem.Name = "DonationStripMenuItem"
        DonationStripMenuItem.Size = New Size(211, 20)
        DonationStripMenuItem.Text = "Donate to me via ""Buy Me A Coffee"""
        ' 
        ' LblSearchLabel
        ' 
        LblSearchLabel.AutoSize = True
        LblSearchLabel.Location = New Point(14, 36)
        LblSearchLabel.Margin = New Padding(4, 0, 4, 0)
        LblSearchLabel.Name = "LblSearchLabel"
        LblSearchLabel.Size = New Size(70, 15)
        LblSearchLabel.TabIndex = 13
        LblSearchLabel.Text = "Search Logs"
        ' 
        ' TxtSearchTerms
        ' 
        TxtSearchTerms.Location = New Point(99, 32)
        TxtSearchTerms.Margin = New Padding(4, 3, 4, 3)
        TxtSearchTerms.Name = "TxtSearchTerms"
        TxtSearchTerms.Size = New Size(172, 23)
        TxtSearchTerms.TabIndex = 14
        ' 
        ' BtnSearch
        ' 
        BtnSearch.Location = New Point(993, 31)
        BtnSearch.Margin = New Padding(4, 3, 4, 3)
        BtnSearch.Name = "BtnSearch"
        BtnSearch.Size = New Size(61, 27)
        BtnSearch.TabIndex = 15
        BtnSearch.Text = "Search"
        BtnSearch.UseVisualStyleBackColor = True
        ' 
        ' ChkCaseInsensitiveSearch
        ' 
        ChkCaseInsensitiveSearch.AutoSize = True
        ChkCaseInsensitiveSearch.Checked = True
        ChkCaseInsensitiveSearch.CheckState = CheckState.Checked
        ChkCaseInsensitiveSearch.Location = New Point(359, 36)
        ChkCaseInsensitiveSearch.Margin = New Padding(4, 3, 4, 3)
        ChkCaseInsensitiveSearch.Name = "ChkCaseInsensitiveSearch"
        ChkCaseInsensitiveSearch.Size = New Size(114, 19)
        ChkCaseInsensitiveSearch.TabIndex = 17
        ChkCaseInsensitiveSearch.Text = "Case Insensitive?"
        ChkCaseInsensitiveSearch.UseVisualStyleBackColor = True
        ' 
        ' Logs
        ' 
        Logs.AllowUserToAddRows = False
        Logs.AllowUserToOrderColumns = True
        Logs.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        Logs.BackgroundColor = SystemColors.ButtonHighlight
        Logs.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Logs.Columns.AddRange(New DataGridViewColumn() {ColTime, colServerTime, colLogType, ColIPAddress, ColHostname, ColRemoteProcess, ColLog, ColAlerts, colDelete})
        Logs.ContextMenuStrip = LogsMenu
        Logs.Location = New Point(14, 60)
        Logs.Margin = New Padding(4, 3, 4, 3)
        Logs.Name = "Logs"
        Logs.ReadOnly = True
        Logs.RowHeadersVisible = False
        Logs.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        Logs.Size = New Size(1343, 426)
        Logs.TabIndex = 18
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
        ColAlerts.ToolTipText = "Yes or No. Indicates if the log entry triggered an alert from this program."
        ColAlerts.Width = 50
        ' 
        ' colDelete
        ' 
        colDelete.HeaderText = "Delete?"
        colDelete.Name = "colDelete"
        colDelete.ReadOnly = True
        colDelete.Width = 60
        ' 
        ' LogsMenu
        ' 
        LogsMenu.Items.AddRange(New ToolStripItem() {CopyLogTextToolStripMenuItem, CopyRawLogTextToolStripMenuItem, CreateAlertToolStripMenuItem, CreateIgnoredLogToolStripMenuItem, CreateReplacementToolStripMenuItem, DeleteLogsToolStripMenuItem, DeleteSimilarLogsToolStripMenuItem, ExportsLogsToolStripMenuItem, OpenLogViewerToolStripMenuItem})
        LogsMenu.Name = "LogsMenu"
        LogsMenu.Size = New Size(183, 202)
        ' 
        ' CopyLogTextToolStripMenuItem
        ' 
        CopyLogTextToolStripMenuItem.Name = "CopyLogTextToolStripMenuItem"
        CopyLogTextToolStripMenuItem.Size = New Size(182, 22)
        CopyLogTextToolStripMenuItem.Text = "Copy Log Text"
        ' 
        ' CopyRawLogTextToolStripMenuItem
        ' 
        CopyRawLogTextToolStripMenuItem.Name = "CopyRawLogTextToolStripMenuItem"
        CopyRawLogTextToolStripMenuItem.Size = New Size(182, 22)
        CopyRawLogTextToolStripMenuItem.Text = "Copy Raw Log Text"
        ' 
        ' CreateAlertToolStripMenuItem
        ' 
        CreateAlertToolStripMenuItem.Name = "CreateAlertToolStripMenuItem"
        CreateAlertToolStripMenuItem.Size = New Size(182, 22)
        CreateAlertToolStripMenuItem.Text = "Create Alert"
        ' 
        ' CreateIgnoredLogToolStripMenuItem
        ' 
        CreateIgnoredLogToolStripMenuItem.Name = "CreateIgnoredLogToolStripMenuItem"
        CreateIgnoredLogToolStripMenuItem.Size = New Size(182, 22)
        CreateIgnoredLogToolStripMenuItem.Text = "Create Ignored Log"
        ' 
        ' CreateReplacementToolStripMenuItem
        ' 
        CreateReplacementToolStripMenuItem.Name = "CreateReplacementToolStripMenuItem"
        CreateReplacementToolStripMenuItem.Size = New Size(182, 22)
        CreateReplacementToolStripMenuItem.Text = "Create Replacement"
        ' 
        ' DeleteLogsToolStripMenuItem
        ' 
        DeleteLogsToolStripMenuItem.Name = "DeleteLogsToolStripMenuItem"
        DeleteLogsToolStripMenuItem.Size = New Size(182, 22)
        DeleteLogsToolStripMenuItem.Text = "Delete Selected Logs"
        ' 
        ' DeleteSimilarLogsToolStripMenuItem
        ' 
        DeleteSimilarLogsToolStripMenuItem.Name = "DeleteSimilarLogsToolStripMenuItem"
        DeleteSimilarLogsToolStripMenuItem.Size = New Size(182, 22)
        DeleteSimilarLogsToolStripMenuItem.Text = "Delete Similar Logs"
        ' 
        ' ExportsLogsToolStripMenuItem
        ' 
        ExportsLogsToolStripMenuItem.Name = "ExportsLogsToolStripMenuItem"
        ExportsLogsToolStripMenuItem.Size = New Size(182, 22)
        ExportsLogsToolStripMenuItem.Text = "Export Selected Logs"
        ' 
        ' OpenLogViewerToolStripMenuItem
        ' 
        OpenLogViewerToolStripMenuItem.Name = "OpenLogViewerToolStripMenuItem"
        OpenLogViewerToolStripMenuItem.Size = New Size(182, 22)
        OpenLogViewerToolStripMenuItem.Text = "Open Log Viewer"
        ' 
        ' NotifyIcon
        ' 
        NotifyIcon.ContextMenuStrip = IconMenu
        NotifyIcon.Text = "NotifyIcon"
        NotifyIcon.Visible = True
        ' 
        ' IconMenu
        ' 
        IconMenu.Items.AddRange(New ToolStripItem() {ReOpenToolStripMenuItem})
        IconMenu.Name = "IconMenu"
        IconMenu.Size = New Size(122, 26)
        ' 
        ' ReOpenToolStripMenuItem
        ' 
        ReOpenToolStripMenuItem.Name = "ReOpenToolStripMenuItem"
        ReOpenToolStripMenuItem.Size = New Size(121, 22)
        ReOpenToolStripMenuItem.Text = "Re-Open"
        ' 
        ' LogsHeaderMenu
        ' 
        LogsHeaderMenu.Items.AddRange(New ToolStripItem() {LogsMenuHideAlertsColumn, LogsMenuHideHostnameColumn, LogsMenuHideLogTypeColumn, LogsMenuHideServerTimeColumn})
        LogsHeaderMenu.Name = "LogsHeaderMenu"
        LogsHeaderMenu.Size = New Size(217, 92)
        ' 
        ' LogsMenuHideAlertsColumn
        ' 
        LogsMenuHideAlertsColumn.Name = "LogsMenuHideAlertsColumn"
        LogsMenuHideAlertsColumn.Size = New Size(216, 22)
        LogsMenuHideAlertsColumn.Text = "Hide 'Alerts' Column"
        ' 
        ' LogsMenuHideHostnameColumn
        ' 
        LogsMenuHideHostnameColumn.Name = "LogsMenuHideHostnameColumn"
        LogsMenuHideHostnameColumn.Size = New Size(216, 22)
        LogsMenuHideHostnameColumn.Text = "Hide 'Hostname' Column"
        ' 
        ' LogsMenuHideLogTypeColumn
        ' 
        LogsMenuHideLogTypeColumn.Name = "LogsMenuHideLogTypeColumn"
        LogsMenuHideLogTypeColumn.Size = New Size(216, 22)
        LogsMenuHideLogTypeColumn.Text = "Hide 'Log Type' Column"
        ' 
        ' LogsMenuHideServerTimeColumn
        ' 
        LogsMenuHideServerTimeColumn.Name = "LogsMenuHideServerTimeColumn"
        LogsMenuHideServerTimeColumn.Size = New Size(216, 22)
        LogsMenuHideServerTimeColumn.Text = "Hide 'Server Time' Column"
        ' 
        ' btnShowLimit
        ' 
        btnShowLimit.Enabled = False
        btnShowLimit.Location = New Point(1060, 31)
        btnShowLimit.Margin = New Padding(4, 3, 4, 3)
        btnShowLimit.Name = "btnShowLimit"
        btnShowLimit.Size = New Size(46, 27)
        btnShowLimit.TabIndex = 45
        btnShowLimit.Text = "Limit"
        btnShowLimit.UseVisualStyleBackColor = True
        ' 
        ' LoadingProgressBar
        ' 
        LoadingProgressBar.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        LoadingProgressBar.Location = New Point(1113, 32)
        LoadingProgressBar.Margin = New Padding(4, 3, 4, 3)
        LoadingProgressBar.Name = "LoadingProgressBar"
        LoadingProgressBar.Size = New Size(244, 27)
        LoadingProgressBar.TabIndex = 19
        LoadingProgressBar.Visible = False
        ' 
        ' boxLimiter
        ' 
        boxLimiter.DropDownStyle = ComboBoxStyle.DropDownList
        boxLimiter.Enabled = False
        boxLimiter.FormattingEnabled = True
        boxLimiter.Location = New Point(694, 33)
        boxLimiter.Margin = New Padding(4, 3, 4, 3)
        boxLimiter.Name = "boxLimiter"
        boxLimiter.Size = New Size(291, 23)
        boxLimiter.Sorted = True
        boxLimiter.TabIndex = 44
        ' 
        ' boxLimitBy
        ' 
        boxLimitBy.DropDownStyle = ComboBoxStyle.DropDownList
        boxLimitBy.FormattingEnabled = True
        boxLimitBy.Items.AddRange(New Object() {"(Not Specified)", "Log Type", "Remote Process", "Source Hostname", "Source IP Address"})
        boxLimitBy.Location = New Point(546, 33)
        boxLimitBy.Margin = New Padding(4, 3, 4, 3)
        boxLimitBy.Name = "boxLimitBy"
        boxLimitBy.Size = New Size(140, 23)
        boxLimitBy.TabIndex = 43
        ' 
        ' lblLimitBy
        ' 
        lblLimitBy.AutoSize = True
        lblLimitBy.Location = New Point(493, 37)
        lblLimitBy.Margin = New Padding(4, 0, 4, 0)
        lblLimitBy.Name = "lblLimitBy"
        lblLimitBy.Size = New Size(53, 15)
        lblLimitBy.TabIndex = 42
        lblLimitBy.Text = "Limit By:"
        ' 
        ' BottomMenu
        ' 
        BottomMenu.Items.AddRange(New ToolStripItem() {EnableAutoScrollToolStripMenuItem})
        BottomMenu.Name = "BottomMenu"
        BottomMenu.Size = New Size(171, 26)
        ' 
        ' EnableAutoScrollToolStripMenuItem
        ' 
        EnableAutoScrollToolStripMenuItem.CheckOnClick = True
        EnableAutoScrollToolStripMenuItem.Name = "EnableAutoScrollToolStripMenuItem"
        EnableAutoScrollToolStripMenuItem.Size = New Size(170, 22)
        EnableAutoScrollToolStripMenuItem.Text = "Enable Auto Scroll"
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1371, 515)
        Controls.Add(btnShowLimit)
        Controls.Add(LoadingProgressBar)
        Controls.Add(Logs)
        Controls.Add(ChkCaseInsensitiveSearch)
        Controls.Add(ChkRegExSearch)
        Controls.Add(BtnSearch)
        Controls.Add(TxtSearchTerms)
        Controls.Add(LblSearchLabel)
        Controls.Add(StatusStrip)
        Controls.Add(MenuStrip)
        Controls.Add(boxLimiter)
        Controls.Add(boxLimitBy)
        Controls.Add(lblLimitBy)
        MainMenuStrip = MenuStrip
        Margin = New Padding(4, 3, 4, 3)
        MinimumSize = New Size(1387, 554)
        Name = "Form1"
        Text = "Free SysLog Server"
        StatusStrip.ResumeLayout(False)
        StatusStrip.PerformLayout()
        MenuStrip.ResumeLayout(False)
        MenuStrip.PerformLayout()
        CType(Logs, ComponentModel.ISupportInitialize).EndInit()
        LogsMenu.ResumeLayout(False)
        IconMenu.ResumeLayout(False)
        LogsHeaderMenu.ResumeLayout(False)
        BottomMenu.ResumeLayout(False)
        ResumeLayout(False)
        PerformLayout()

    End Sub
    Friend WithEvents BtnOpenLogLocation As ToolStripMenuItem
    Friend WithEvents LimitNumberOfIgnoredLogs As ToolStripMenuItem
    Friend WithEvents BtnOpenLogForViewing As ToolStripMenuItem
    Friend WithEvents SaveFileDialog As SaveFileDialog
    Friend WithEvents StatusStrip As StatusStrip
    Friend WithEvents NumberOfLogs As ToolStripStatusLabel
    Friend WithEvents ChkEnableAutoScroll As ToolStripMenuItem
    Friend WithEvents ChkDisableAutoScrollUponScrolling As ToolStripMenuItem
    Friend WithEvents AutomaticallyCheckForUpdates As ToolStripMenuItem
    Friend WithEvents AskToOpenExplorerWhenSavingData As ToolStripMenuItem
    Friend WithEvents BtnClearLog As ToolStripMenuItem
    Friend WithEvents AlertsHistory As ToolStripMenuItem
    Friend WithEvents BtnSaveLogsToDisk As ToolStripMenuItem
    Friend WithEvents BtnCheckForUpdates As ToolStripMenuItem
    Friend WithEvents ChkEnableAutoSave As ToolStripMenuItem
    Friend WithEvents DeleteOldLogsAtMidnight As ToolStripMenuItem
    Friend WithEvents BackupOldLogsAfterClearingAtMidnight As ToolStripMenuItem
    Friend WithEvents LblAutoSaved As ToolStripStatusLabel
    Friend WithEvents ChkEnableStartAtUserStartup As ToolStripMenuItem
    Friend WithEvents ChkEnableTCPSyslogServer As ToolStripMenuItem
    Friend WithEvents StartUpDelay As ToolStripMenuItem
    Friend WithEvents LblLogFileSize As ToolStripStatusLabel
    Friend WithEvents ToolTip As ToolTip
    Friend WithEvents MenuStrip As MenuStrip
    Friend WithEvents MainMenuToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents LogFunctionsToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents SettingsToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents LblSearchLabel As Label
    Friend WithEvents TxtSearchTerms As TextBox
    Friend WithEvents BtnSearch As Button
    Friend WithEvents ConfigureIgnoredWordsAndPhrasesToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents LblNumberOfIgnoredIncomingLogs As ToolStripStatusLabel
    Friend WithEvents LblAutoScrollStatus As ToolStripStatusLabel
    Friend WithEvents ViewIgnoredLogsToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ClearIgnoredLogsToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents IgnoredLogsToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ChkEnableRecordingOfIgnoredLogs As ToolStripMenuItem
    Friend WithEvents BtnClearAllLogs As ToolStripMenuItem
    Friend WithEvents LogsOlderThanToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ZerooutIgnoredLogsCounterToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ViewLogBackups As ToolStripMenuItem
    Friend WithEvents ConfigureReplacementsToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ChkRegExSearch As CheckBox
    Friend WithEvents ChkCaseInsensitiveSearch As CheckBox
    Friend WithEvents Logs As DataGridView
    Friend WithEvents ColTime As DataGridViewTextBoxColumn
    Friend WithEvents colServerTime As DataGridViewTextBoxColumn
    Friend WithEvents ColIPAddress As DataGridViewTextBoxColumn
    Friend WithEvents colLogType As DataGridViewTextBoxColumn
    Friend WithEvents ColLog As DataGridViewTextBoxColumn
    Friend WithEvents ColAlerts As DataGridViewTextBoxColumn
    Friend WithEvents ColRemoteProcess As DataGridViewTextBoxColumn
    Friend WithEvents ColHostname As DataGridViewTextBoxColumn
    Friend WithEvents ColorDialog As ColorDialog
    Friend WithEvents ChangeAlternatingColorToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ChangeFont As ToolStripMenuItem
    Friend WithEvents ConfigureAlertsToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ConfigureHostnames As ToolStripMenuItem
    Friend WithEvents CompressBackupLogFilesToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ClearNotificationLimits As ToolStripMenuItem
    Friend WithEvents ColLogsAutoFill As ToolStripMenuItem
    Friend WithEvents AboutToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents CloseMe As ToolStripMenuItem
    Friend WithEvents ToolStripMenuSeparator As ToolStripSeparator
    Friend WithEvents ImportExportSettingsToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents IncludeButtonsOnNotifications As ToolStripMenuItem
    Friend WithEvents IncludeCommasInDHMS As ToolStripMenuItem
    Friend WithEvents IPv6Support As ToolStripMenuItem
    Friend WithEvents ExportToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ImportToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents OpenFileDialog As OpenFileDialog
    Friend WithEvents OlderThan1DayToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents OlderThan2DaysToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents OlderThan3DaysToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents OlderThanAWeekToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents NotifyIcon As NotifyIcon
    Friend WithEvents ChkEnableConfirmCloseToolStripItem As ToolStripMenuItem
    Friend WithEvents LogsMenu As ContextMenuStrip
    Friend WithEvents LogsHeaderMenu As ContextMenuStrip
    Friend WithEvents CopyLogTextToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents CopyRawLogTextToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents OpenLogViewerToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents LogsMenuHideAlertsColumn As ToolStripMenuItem
    Friend WithEvents LogsMenuHideHostnameColumn As ToolStripMenuItem
    Friend WithEvents LogsMenuHideLogTypeColumn As ToolStripMenuItem
    Friend WithEvents LogsMenuHideServerTimeColumn As ToolStripMenuItem
    Friend WithEvents DeleteLogsToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents DeleteSimilarLogsToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ExportsLogsToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ExportAllLogsToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents DonationStripMenuItem As ToolStripMenuItem
    Friend WithEvents StopServerStripMenuItem As ToolStripMenuItem
    Friend WithEvents OpenWindowsExplorerToAppConfigFile As ToolStripMenuItem
    Friend WithEvents CreateAlertToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ChangeSyslogServerPortToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ClearIgnoredStatsAtMidnight As ToolStripMenuItem
    Friend WithEvents ChangeLogAutosaveIntervalToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents CreateIgnoredLogToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents CreateReplacementToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents LblItemsSelected As ToolStripStatusLabel
    Friend WithEvents ChkDeselectItemAfterMinimizingWindow As ToolStripMenuItem
    Friend WithEvents ChkDebug As ToolStripMenuItem
    Friend WithEvents ProcessReplacementsInSyslogDataFirst As ToolStripMenuItem
    Friend WithEvents RemoveNumbersFromRemoteApp As ToolStripMenuItem
    Friend WithEvents ShowRawLogOnLogViewer As ToolStripMenuItem
    Friend WithEvents ShowCloseButtonOnNotifications As ToolStripMenuItem
    Friend WithEvents ShowLogAsAlertedEvenIfLimitedByTime As ToolStripMenuItem
    Friend WithEvents SaveIgnoredLogCount As ToolStripMenuItem
    Friend WithEvents ConfigureSysLogMirrorServers As ToolStripMenuItem
    Friend WithEvents ConfigureTimeBetweenSameNotifications As ToolStripMenuItem
    Friend WithEvents ConfirmDelete As ToolStripMenuItem
    Friend WithEvents LoadingProgressBar As ProgressBar
    Friend WithEvents MinimizeToClockTray As ToolStripMenuItem
    Friend WithEvents BackupFileNameDateFormatChooser As ToolStripMenuItem
    Friend WithEvents OnlySaveAlertedLogs As ToolStripMenuItem
    Friend WithEvents NotificationLength As ToolStripMenuItem
    Friend WithEvents NotificationLengthLong As ToolStripMenuItem
    Friend WithEvents NotificationLengthShort As ToolStripMenuItem
    Friend WithEvents IconMenu As ContextMenuStrip
    Friend WithEvents ReOpenToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents boxLimiter As ComboBox
    Friend WithEvents boxLimitBy As ComboBox
    Friend WithEvents lblLimitBy As Label
    Friend WithEvents btnShowLimit As Button
    Friend WithEvents colDelete As DataGridViewCheckBoxColumn
    Friend WithEvents lblProcessUptime As ToolStripStatusLabel
    Friend WithEvents lblDataWrittenToDisk As ToolStripStatusLabel
    Friend WithEvents BottomMenu As ContextMenuStrip
    Friend WithEvents EnableAutoScrollToolStripMenuItem As ToolStripMenuItem
End Class
