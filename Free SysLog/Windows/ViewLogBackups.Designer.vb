<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class ViewLogBackups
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
        FileList = New DataGridView()
        ColFileName = New DataGridViewTextBoxColumn()
        ColFileDate = New DataGridViewTextBoxColumn()
        ColFileSize = New DataGridViewTextBoxColumn()
        colEntryCount = New DataGridViewTextBoxColumn()
        colHidden = New DataGridViewTextBoxColumn()
        ContextMenuStrip1 = New ContextMenuStrip(components)
        DeleteToolStripMenuItem = New ToolStripMenuItem()
        ViewToolStripMenuItem = New ToolStripMenuItem()
        HideToolStripMenuItem = New ToolStripMenuItem()
        RenameToolStripMenuItem = New ToolStripMenuItem()
        RefreshToolStripMenuItem = New ToolStripMenuItem()
        ShowInWindowsExplorerToolStripMenuItem = New ToolStripMenuItem()
        UnhideToolStripMenuItem = New ToolStripMenuItem()
        GZIPCompressFileToolStripMenuItem = New ToolStripMenuItem()
        UncompressFileToolStripMenuItem = New ToolStripMenuItem()
        BtnView = New Button()
        BtnDelete = New Button()
        ChkShowCompressionSizeDifference = New CheckBox()
        ChkShowCompressionSizeDifferencePercentage = New CheckBox()
        BtnRefresh = New Button()
        lblTimeTakenToLoadData = New ToolStripStatusLabel()
        StatusStrip1 = New StatusStrip()
        lblNumberOfFiles = New ToolStripStatusLabel()
        lblNumberOfHiddenFiles = New ToolStripStatusLabel()
        lblTotalNumberOfLogs = New ToolStripStatusLabel()
        LblTotalDiskSpace = New ToolStripStatusLabel()
        ChkCaseInsensitiveSearch = New CheckBox()
        ChkRegExSearch = New CheckBox()
        BtnSearch = New Button()
        TxtSearchTerms = New TextBox()
        LblSearchLabel = New Label()
        ChkShowHidden = New CheckBox()
        ToolTip = New ToolTip(components)
        ChkIgnoreSearchResultsLimits = New CheckBox()
        btnClearDateLimit = New Button()
        ChkLogFileDeletions = New CheckBox()
        lblLimitBy = New Label()
        boxLimitBy = New ComboBox()
        boxLimiter = New ComboBox()
        btnViewLogsWithLimits = New Button()
        btnLimitByDate = New Button()
        radSearchLogText = New RadioButton()
        radSearchAlertText = New RadioButton()
        CType(FileList, ComponentModel.ISupportInitialize).BeginInit()
        ContextMenuStrip1.SuspendLayout()
        StatusStrip1.SuspendLayout()
        SuspendLayout()
        ' 
        ' FileList
        ' 
        FileList.AllowUserToAddRows = False
        FileList.AllowUserToDeleteRows = False
        FileList.AllowUserToOrderColumns = True
        FileList.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        FileList.BackgroundColor = SystemColors.ControlLightLight
        FileList.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        FileList.Columns.AddRange(New DataGridViewColumn() {ColFileName, ColFileDate, ColFileSize, colEntryCount, colHidden})
        FileList.ContextMenuStrip = ContextMenuStrip1
        FileList.Location = New Point(15, 14)
        FileList.Margin = New Padding(4, 3, 4, 3)
        FileList.MinimumSize = New Size(1070, 411)
        FileList.Name = "FileList"
        FileList.ReadOnly = True
        FileList.RowHeadersVisible = False
        FileList.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        FileList.Size = New Size(1070, 411)
        FileList.TabIndex = 36
        ' 
        ' ColFileName
        ' 
        ColFileName.HeaderText = "File Name"
        ColFileName.Name = "ColFileName"
        ColFileName.ReadOnly = True
        ColFileName.Width = 240
        ' 
        ' ColFileDate
        ' 
        ColFileDate.HeaderText = "Modified Date"
        ColFileDate.Name = "ColFileDate"
        ColFileDate.ReadOnly = True
        ColFileDate.Width = 240
        ' 
        ' ColFileSize
        ' 
        ColFileSize.HeaderText = "File Size (Compressed File Size)"
        ColFileSize.Name = "ColFileSize"
        ColFileSize.ReadOnly = True
        ColFileSize.Width = 240
        ' 
        ' colEntryCount
        ' 
        colEntryCount.HeaderText = "Entry Count"
        colEntryCount.Name = "colEntryCount"
        colEntryCount.ReadOnly = True
        colEntryCount.Width = 125
        ' 
        ' colHidden
        ' 
        colHidden.HeaderText = "Hidden?"
        colHidden.Name = "colHidden"
        colHidden.ReadOnly = True
        colHidden.Width = 60
        ' 
        ' ContextMenuStrip1
        ' 
        ContextMenuStrip1.Items.AddRange(New ToolStripItem() {DeleteToolStripMenuItem, ViewToolStripMenuItem, HideToolStripMenuItem, RenameToolStripMenuItem, RefreshToolStripMenuItem, ShowInWindowsExplorerToolStripMenuItem, UnhideToolStripMenuItem, GZIPCompressFileToolStripMenuItem, UncompressFileToolStripMenuItem})
        ContextMenuStrip1.Name = "ContextMenuStrip1"
        ContextMenuStrip1.Size = New Size(214, 202)
        ' 
        ' DeleteToolStripMenuItem
        ' 
        DeleteToolStripMenuItem.Name = "DeleteToolStripMenuItem"
        DeleteToolStripMenuItem.Size = New Size(213, 22)
        DeleteToolStripMenuItem.Text = "&Delete"
        ' 
        ' ViewToolStripMenuItem
        ' 
        ViewToolStripMenuItem.Name = "ViewToolStripMenuItem"
        ViewToolStripMenuItem.Size = New Size(213, 22)
        ViewToolStripMenuItem.Text = "&View"
        ' 
        ' HideToolStripMenuItem
        ' 
        HideToolStripMenuItem.Name = "HideToolStripMenuItem"
        HideToolStripMenuItem.Size = New Size(213, 22)
        HideToolStripMenuItem.Text = "Hide"
        ' 
        ' RenameToolStripMenuItem
        ' 
        RenameToolStripMenuItem.Name = "RenameToolStripMenuItem"
        RenameToolStripMenuItem.Size = New Size(213, 22)
        RenameToolStripMenuItem.Text = "Rename"
        ' 
        ' RefreshToolStripMenuItem
        ' 
        RefreshToolStripMenuItem.Name = "RefreshToolStripMenuItem"
        RefreshToolStripMenuItem.Size = New Size(213, 22)
        RefreshToolStripMenuItem.Text = "Refresh File List"
        ' 
        ' ShowInWindowsExplorerToolStripMenuItem
        ' 
        ShowInWindowsExplorerToolStripMenuItem.Name = "ShowInWindowsExplorerToolStripMenuItem"
        ShowInWindowsExplorerToolStripMenuItem.Size = New Size(213, 22)
        ShowInWindowsExplorerToolStripMenuItem.Text = "Show in Windows Explorer"
        ' 
        ' UnhideToolStripMenuItem
        ' 
        UnhideToolStripMenuItem.Name = "UnhideToolStripMenuItem"
        UnhideToolStripMenuItem.Size = New Size(213, 22)
        UnhideToolStripMenuItem.Text = "Unhide/Show"
        ' 
        ' GZIPCompressFileToolStripMenuItem
        ' 
        GZIPCompressFileToolStripMenuItem.Name = "GZIPCompressFileToolStripMenuItem"
        GZIPCompressFileToolStripMenuItem.Size = New Size(213, 22)
        GZIPCompressFileToolStripMenuItem.Text = "Compress File"
        ' 
        ' UncompressFileToolStripMenuItem
        ' 
        UncompressFileToolStripMenuItem.Name = "UncompressFileToolStripMenuItem"
        UncompressFileToolStripMenuItem.Size = New Size(213, 22)
        UncompressFileToolStripMenuItem.Text = "Uncompress File"
        ' 
        ' BtnView
        ' 
        BtnView.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        BtnView.Enabled = False
        BtnView.Location = New Point(14, 432)
        BtnView.Margin = New Padding(4, 3, 4, 3)
        BtnView.Name = "BtnView"
        BtnView.Size = New Size(88, 27)
        BtnView.TabIndex = 2
        BtnView.Text = "&View"
        BtnView.UseVisualStyleBackColor = True
        ' 
        ' BtnDelete
        ' 
        BtnDelete.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        BtnDelete.Enabled = False
        BtnDelete.Location = New Point(108, 432)
        BtnDelete.Margin = New Padding(4, 3, 4, 3)
        BtnDelete.Name = "BtnDelete"
        BtnDelete.Size = New Size(88, 27)
        BtnDelete.TabIndex = 3
        BtnDelete.Text = "&Delete"
        BtnDelete.UseVisualStyleBackColor = True
        ' 
        ' ChkShowCompressionSizeDifference
        ' 
        ChkShowCompressionSizeDifference.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        ChkShowCompressionSizeDifference.AutoSize = True
        ChkShowCompressionSizeDifference.Location = New Point(646, 468)
        ChkShowCompressionSizeDifference.Margin = New Padding(4, 3, 4, 3)
        ChkShowCompressionSizeDifference.Name = "ChkShowCompressionSizeDifference"
        ChkShowCompressionSizeDifference.Size = New Size(213, 19)
        ChkShowCompressionSizeDifference.TabIndex = 43
        ChkShowCompressionSizeDifference.Text = "Show Compression Size Differences"
        ChkShowCompressionSizeDifference.UseVisualStyleBackColor = True
        ' 
        ' ChkShowCompressionSizeDifferencePercentage
        ' 
        ChkShowCompressionSizeDifferencePercentage.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        ChkShowCompressionSizeDifferencePercentage.AutoSize = True
        ChkShowCompressionSizeDifferencePercentage.Location = New Point(646, 499)
        ChkShowCompressionSizeDifferencePercentage.Margin = New Padding(4, 3, 4, 3)
        ChkShowCompressionSizeDifferencePercentage.Name = "ChkShowCompressionSizeDifferencePercentage"
        ChkShowCompressionSizeDifferencePercentage.Size = New Size(275, 19)
        ChkShowCompressionSizeDifferencePercentage.TabIndex = 44
        ChkShowCompressionSizeDifferencePercentage.Text = "Show Compression Size Difference Percentages"
        ChkShowCompressionSizeDifferencePercentage.UseVisualStyleBackColor = True
        ' 
        ' BtnRefresh
        ' 
        BtnRefresh.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        BtnRefresh.Location = New Point(203, 432)
        BtnRefresh.Margin = New Padding(4, 3, 4, 3)
        BtnRefresh.Name = "BtnRefresh"
        BtnRefresh.Size = New Size(111, 27)
        BtnRefresh.TabIndex = 4
        BtnRefresh.Text = "Re&fresh (F5)"
        BtnRefresh.UseVisualStyleBackColor = True
        ' 
        ' lblTimeTakenToLoadData
        ' 
        lblTimeTakenToLoadData.Margin = New Padding(25, 3, 0, 2)
        lblTimeTakenToLoadData.Name = "lblTimeTakenToLoadData"
        lblTimeTakenToLoadData.Size = New Size(141, 17)
        lblTimeTakenToLoadData.Text = "Time Taken to Load Data:"
        ' 
        ' StatusStrip1
        ' 
        StatusStrip1.Items.AddRange(New ToolStripItem() {lblNumberOfFiles, lblNumberOfHiddenFiles, lblTotalNumberOfLogs, LblTotalDiskSpace, lblTimeTakenToLoadData})
        StatusStrip1.Location = New Point(0, 553)
        StatusStrip1.Name = "StatusStrip1"
        StatusStrip1.Padding = New Padding(1, 0, 16, 0)
        StatusStrip1.Size = New Size(1098, 22)
        StatusStrip1.TabIndex = 5
        StatusStrip1.Text = "StatusStrip1"
        ' 
        ' lblNumberOfFiles
        ' 
        lblNumberOfFiles.Name = "lblNumberOfFiles"
        lblNumberOfFiles.Size = New Size(94, 17)
        lblNumberOfFiles.Text = "Number of Files:"
        ' 
        ' lblNumberOfHiddenFiles
        ' 
        lblNumberOfHiddenFiles.Margin = New Padding(25, 3, 0, 2)
        lblNumberOfHiddenFiles.Name = "lblNumberOfHiddenFiles"
        lblNumberOfHiddenFiles.Size = New Size(136, 17)
        lblNumberOfHiddenFiles.Text = "Number of Hidden Files:"
        lblNumberOfHiddenFiles.Visible = False
        ' 
        ' lblTotalNumberOfLogs
        ' 
        lblTotalNumberOfLogs.Margin = New Padding(25, 3, 0, 2)
        lblTotalNumberOfLogs.Name = "lblTotalNumberOfLogs"
        lblTotalNumberOfLogs.Size = New Size(125, 17)
        lblTotalNumberOfLogs.Text = "Total Number of Logs:"
        ' 
        ' LblTotalDiskSpace
        ' 
        LblTotalDiskSpace.Margin = New Padding(25, 3, 0, 2)
        LblTotalDiskSpace.Name = "LblTotalDiskSpace"
        LblTotalDiskSpace.Size = New Size(124, 17)
        LblTotalDiskSpace.Text = "Total Disk Space Used:"
        ' 
        ' ChkCaseInsensitiveSearch
        ' 
        ChkCaseInsensitiveSearch.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        ChkCaseInsensitiveSearch.AutoSize = True
        ChkCaseInsensitiveSearch.Checked = True
        ChkCaseInsensitiveSearch.CheckState = CheckState.Checked
        ChkCaseInsensitiveSearch.Location = New Point(453, 499)
        ChkCaseInsensitiveSearch.Margin = New Padding(4, 3, 4, 3)
        ChkCaseInsensitiveSearch.Name = "ChkCaseInsensitiveSearch"
        ChkCaseInsensitiveSearch.Size = New Size(114, 19)
        ChkCaseInsensitiveSearch.TabIndex = 33
        ChkCaseInsensitiveSearch.Text = "Case Insensitive?"
        ChkCaseInsensitiveSearch.UseVisualStyleBackColor = True
        ' 
        ' ChkRegExSearch
        ' 
        ChkRegExSearch.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        ChkRegExSearch.AutoSize = True
        ChkRegExSearch.Location = New Point(372, 499)
        ChkRegExSearch.Margin = New Padding(4, 3, 4, 3)
        ChkRegExSearch.Name = "ChkRegExSearch"
        ChkRegExSearch.Size = New Size(62, 19)
        ChkRegExSearch.TabIndex = 32
        ChkRegExSearch.Text = "Regex?"
        ChkRegExSearch.UseVisualStyleBackColor = True
        ' 
        ' BtnSearch
        ' 
        BtnSearch.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        BtnSearch.Location = New Point(579, 494)
        BtnSearch.Margin = New Padding(4, 3, 4, 3)
        BtnSearch.Name = "BtnSearch"
        BtnSearch.Size = New Size(61, 27)
        BtnSearch.TabIndex = 31
        BtnSearch.Text = "&Search"
        BtnSearch.UseVisualStyleBackColor = True
        ' 
        ' TxtSearchTerms
        ' 
        TxtSearchTerms.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        TxtSearchTerms.Location = New Point(108, 496)
        TxtSearchTerms.Margin = New Padding(4, 3, 4, 3)
        TxtSearchTerms.Name = "TxtSearchTerms"
        TxtSearchTerms.Size = New Size(256, 23)
        TxtSearchTerms.TabIndex = 30
        ' 
        ' LblSearchLabel
        ' 
        LblSearchLabel.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        LblSearchLabel.AutoSize = True
        LblSearchLabel.Location = New Point(12, 500)
        LblSearchLabel.Margin = New Padding(4, 0, 4, 0)
        LblSearchLabel.Name = "LblSearchLabel"
        LblSearchLabel.Size = New Size(87, 15)
        LblSearchLabel.TabIndex = 29
        LblSearchLabel.Text = "Search All Logs"
        ' 
        ' ChkShowHidden
        ' 
        ChkShowHidden.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        ChkShowHidden.AutoSize = True
        ChkShowHidden.Location = New Point(922, 469)
        ChkShowHidden.Margin = New Padding(4, 3, 4, 3)
        ChkShowHidden.Name = "ChkShowHidden"
        ChkShowHidden.Size = New Size(123, 19)
        ChkShowHidden.TabIndex = 34
        ChkShowHidden.Text = "Show Hidden Files"
        ChkShowHidden.UseVisualStyleBackColor = True
        ' 
        ' ChkIgnoreSearchResultsLimits
        ' 
        ChkIgnoreSearchResultsLimits.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        ChkIgnoreSearchResultsLimits.AutoSize = True
        ChkIgnoreSearchResultsLimits.Location = New Point(922, 437)
        ChkIgnoreSearchResultsLimits.Margin = New Padding(4, 3, 4, 3)
        ChkIgnoreSearchResultsLimits.Name = "ChkIgnoreSearchResultsLimits"
        ChkIgnoreSearchResultsLimits.Size = New Size(173, 19)
        ChkIgnoreSearchResultsLimits.TabIndex = 37
        ChkIgnoreSearchResultsLimits.Text = "Ignore Search Results Limits"
        ToolTip.SetToolTip(ChkIgnoreSearchResultsLimits, "Warning: Enabling this could cause performance issues.")
        ChkIgnoreSearchResultsLimits.UseVisualStyleBackColor = True
        ' 
        ' btnClearDateLimit
        ' 
        btnClearDateLimit.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        btnClearDateLimit.Enabled = False
        btnClearDateLimit.Location = New Point(511, 432)
        btnClearDateLimit.Margin = New Padding(4, 3, 4, 3)
        btnClearDateLimit.Name = "btnClearDateLimit"
        btnClearDateLimit.Size = New Size(128, 27)
        btnClearDateLimit.TabIndex = 46
        btnClearDateLimit.Text = "Clear Date Limit"
        btnClearDateLimit.UseVisualStyleBackColor = True
        ' 
        ' ChkLogFileDeletions
        ' 
        ChkLogFileDeletions.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        ChkLogFileDeletions.AutoSize = True
        ChkLogFileDeletions.Location = New Point(646, 437)
        ChkLogFileDeletions.Margin = New Padding(4, 3, 4, 3)
        ChkLogFileDeletions.Name = "ChkLogFileDeletions"
        ChkLogFileDeletions.Size = New Size(138, 19)
        ChkLogFileDeletions.TabIndex = 38
        ChkLogFileDeletions.Text = "Log Deletions of Files"
        ChkLogFileDeletions.UseVisualStyleBackColor = True
        ' 
        ' lblLimitBy
        ' 
        lblLimitBy.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        lblLimitBy.AutoSize = True
        lblLimitBy.Location = New Point(12, 468)
        lblLimitBy.Margin = New Padding(4, 0, 4, 0)
        lblLimitBy.Name = "lblLimitBy"
        lblLimitBy.Size = New Size(53, 15)
        lblLimitBy.TabIndex = 39
        lblLimitBy.Text = "Limit By:"
        ' 
        ' boxLimitBy
        ' 
        boxLimitBy.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        boxLimitBy.DropDownStyle = ComboBoxStyle.DropDownList
        boxLimitBy.FormattingEnabled = True
        boxLimitBy.Items.AddRange(New Object() {"(Not Specified)", "Log Type", "Remote Process", "Source Hostname", "Source IP Address"})
        boxLimitBy.Location = New Point(64, 465)
        boxLimitBy.Margin = New Padding(4, 3, 4, 3)
        boxLimitBy.Name = "boxLimitBy"
        boxLimitBy.Size = New Size(140, 23)
        boxLimitBy.TabIndex = 40
        ' 
        ' boxLimiter
        ' 
        boxLimiter.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        boxLimiter.DropDownStyle = ComboBoxStyle.DropDownList
        boxLimiter.Enabled = False
        boxLimiter.FormattingEnabled = True
        boxLimiter.Location = New Point(212, 465)
        boxLimiter.Margin = New Padding(4, 3, 4, 3)
        boxLimiter.Name = "boxLimiter"
        boxLimiter.Size = New Size(291, 23)
        boxLimiter.TabIndex = 41
        ' 
        ' btnViewLogsWithLimits
        ' 
        btnViewLogsWithLimits.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        btnViewLogsWithLimits.Enabled = False
        btnViewLogsWithLimits.Location = New Point(511, 463)
        btnViewLogsWithLimits.Margin = New Padding(4, 3, 4, 3)
        btnViewLogsWithLimits.Name = "btnViewLogsWithLimits"
        btnViewLogsWithLimits.Size = New Size(128, 27)
        btnViewLogsWithLimits.TabIndex = 42
        btnViewLogsWithLimits.Text = "View All with Limits"
        btnViewLogsWithLimits.UseVisualStyleBackColor = True
        ' 
        ' btnLimitByDate
        ' 
        btnLimitByDate.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        btnLimitByDate.Location = New Point(376, 432)
        btnLimitByDate.Margin = New Padding(4, 3, 4, 3)
        btnLimitByDate.Name = "btnLimitByDate"
        btnLimitByDate.Size = New Size(128, 27)
        btnLimitByDate.TabIndex = 45
        btnLimitByDate.Text = "Limit by Date"
        btnLimitByDate.UseVisualStyleBackColor = True
        ' 
        ' radSearchLogText
        ' 
        radSearchLogText.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        radSearchLogText.AutoSize = True
        radSearchLogText.Checked = True
        radSearchLogText.Location = New Point(15, 527)
        radSearchLogText.Margin = New Padding(4, 3, 4, 3)
        radSearchLogText.Name = "radSearchLogText"
        radSearchLogText.Size = New Size(107, 19)
        radSearchLogText.TabIndex = 48
        radSearchLogText.TabStop = True
        radSearchLogText.Text = "Search Log Text"
        radSearchLogText.UseVisualStyleBackColor = True
        ' 
        ' radSearchAlertText
        ' 
        radSearchAlertText.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        radSearchAlertText.AutoSize = True
        radSearchAlertText.Location = New Point(144, 527)
        radSearchAlertText.Margin = New Padding(4, 3, 4, 3)
        radSearchAlertText.Name = "radSearchAlertText"
        radSearchAlertText.Size = New Size(112, 19)
        radSearchAlertText.TabIndex = 49
        radSearchAlertText.TabStop = True
        radSearchAlertText.Text = "Search Alert Text"
        radSearchAlertText.UseVisualStyleBackColor = True
        ' 
        ' ViewLogBackups
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1098, 575)
        Controls.Add(radSearchAlertText)
        Controls.Add(radSearchLogText)
        Controls.Add(btnViewLogsWithLimits)
        Controls.Add(boxLimiter)
        Controls.Add(boxLimitBy)
        Controls.Add(lblLimitBy)
        Controls.Add(ChkIgnoreSearchResultsLimits)
        Controls.Add(ChkShowHidden)
        Controls.Add(ChkCaseInsensitiveSearch)
        Controls.Add(ChkRegExSearch)
        Controls.Add(BtnSearch)
        Controls.Add(TxtSearchTerms)
        Controls.Add(LblSearchLabel)
        Controls.Add(StatusStrip1)
        Controls.Add(BtnRefresh)
        Controls.Add(BtnDelete)
        Controls.Add(BtnView)
        Controls.Add(FileList)
        Controls.Add(ChkLogFileDeletions)
        Controls.Add(ChkShowCompressionSizeDifference)
        Controls.Add(ChkShowCompressionSizeDifferencePercentage)
        Controls.Add(btnLimitByDate)
        Controls.Add(btnClearDateLimit)
        KeyPreview = True
        Margin = New Padding(4, 3, 4, 3)
        MaximizeBox = False
        MinimizeBox = False
        MinimumSize = New Size(1114, 614)
        Name = "ViewLogBackups"
        Text = "View Log Backups"
        CType(FileList, ComponentModel.ISupportInitialize).EndInit()
        ContextMenuStrip1.ResumeLayout(False)
        StatusStrip1.ResumeLayout(False)
        StatusStrip1.PerformLayout()
        ResumeLayout(False)
        PerformLayout()

    End Sub

    Friend WithEvents FileList As DataGridView
    Friend WithEvents ColFileName As DataGridViewTextBoxColumn
    Friend WithEvents ColFileDate As DataGridViewTextBoxColumn
    Friend WithEvents ColFileSize As DataGridViewTextBoxColumn
    Friend WithEvents BtnView As Button
    Friend WithEvents BtnDelete As Button
    Friend WithEvents BtnRefresh As Button
    Friend WithEvents StatusStrip1 As StatusStrip
    Friend WithEvents lblNumberOfFiles As ToolStripStatusLabel
    Friend WithEvents ChkCaseInsensitiveSearch As CheckBox
    Friend WithEvents ChkRegExSearch As CheckBox
    Friend WithEvents BtnSearch As Button
    Friend WithEvents TxtSearchTerms As TextBox
    Friend WithEvents LblSearchLabel As Label
    Friend WithEvents ContextMenuStrip1 As ContextMenuStrip
    Friend WithEvents DeleteToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ViewToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents lblTotalNumberOfLogs As ToolStripStatusLabel
    Friend WithEvents ChkShowHidden As CheckBox
    Friend WithEvents HideToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents UnhideToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents colHidden As DataGridViewTextBoxColumn
    Friend WithEvents lblNumberOfHiddenFiles As ToolStripStatusLabel
    Friend WithEvents LblTotalDiskSpace As ToolStripStatusLabel
    Friend WithEvents colEntryCount As DataGridViewTextBoxColumn
    Friend WithEvents ToolTip As ToolTip
    Friend WithEvents ChkIgnoreSearchResultsLimits As CheckBox
    Friend WithEvents ChkLogFileDeletions As CheckBox
    Friend WithEvents lblLimitBy As Label
    Friend WithEvents boxLimitBy As ComboBox
    Friend WithEvents boxLimiter As ComboBox
    Friend WithEvents btnViewLogsWithLimits As Button
    Friend WithEvents ShowInWindowsExplorerToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents RenameToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents GZIPCompressFileToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents UncompressFileToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents RefreshToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ChkShowCompressionSizeDifference As CheckBox
    Friend WithEvents ChkShowCompressionSizeDifferencePercentage As CheckBox
    Friend WithEvents btnLimitByDate As Button
    Friend WithEvents btnClearDateLimit As Button
    Friend WithEvents lblTimeTakenToLoadData As ToolStripStatusLabel
    Friend WithEvents radSearchLogText As RadioButton
    Friend WithEvents radSearchAlertText As RadioButton
End Class
