<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class IgnoredWordsAndPhrases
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
        BtnAdd = New Button()
        BtnDelete = New Button()
        IgnoredListView = New ListView()
        Ignored = New ColumnHeader()
        Regex = New ColumnHeader()
        CaseSensitive = New ColumnHeader()
        ColEnabled = New ColumnHeader()
        colHits = New ColumnHeader()
        colTarget = New ColumnHeader()
        colDateCreated = New ColumnHeader()
        colDateOfLastEvent = New ColumnHeader()
        colSinceLastEvent = New ColumnHeader()
        colRecord = New ColumnHeader()
        ListViewMenu = New ContextMenuStrip(components)
        EnableDisableToolStripMenuItem = New ToolStripMenuItem()
        ResetHitsToolStripMenuItem = New ToolStripMenuItem()
        EnableDisableRecordingToolStripMenuItem = New ToolStripMenuItem()
        BtnEdit = New Button()
        BtnEnableDisable = New Button()
        BtnImport = New Button()
        BtnExport = New Button()
        btnDeleteAll = New Button()
        BtnDown = New Button()
        BtnUp = New Button()
        SeparatingLine = New Label()
        Label4 = New Label()
        ChkEnabled = New CheckBox()
        ChkCaseSensitive = New CheckBox()
        ChkRegex = New CheckBox()
        TxtIgnored = New TextBox()
        Label1 = New Label()
        BtnCancel = New Button()
        btnDeleteDuringEditing = New Button()
        ChkRemoteProcess = New CheckBox()
        btnResetHits = New Button()
        txtComment = New TextBox()
        lblCommentLabel = New Label()
        lblTotalHits = New ToolStripStatusLabel()
        btnUpdateHits = New Button()
        ChkAutoRefresh = New CheckBox()
        ToolTip = New ToolTip(components)
        ChkRecord = New CheckBox()
        ChkRefreshOnlyIfActive = New CheckBox()
        StatusStrip = New StatusStrip()
        lblTotalRules = New ToolStripStatusLabel()
        lblActiveRules = New ToolStripStatusLabel()
        lblInactiveRules = New ToolStripStatusLabel()
        chkShowTipPopups = New CheckBox()
        ListViewMenu.SuspendLayout()
        StatusStrip.SuspendLayout()
        SuspendLayout()
        ' 
        ' BtnAdd
        ' 
        BtnAdd.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        BtnAdd.Location = New Point(14, 449)
        BtnAdd.Margin = New Padding(4, 3, 4, 3)
        BtnAdd.Name = "BtnAdd"
        BtnAdd.Size = New Size(76, 27)
        BtnAdd.TabIndex = 1
        BtnAdd.Text = "Add"
        BtnAdd.UseVisualStyleBackColor = True
        ' 
        ' BtnDelete
        ' 
        BtnDelete.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        BtnDelete.Enabled = False
        BtnDelete.Location = New Point(14, 277)
        BtnDelete.Margin = New Padding(4, 3, 4, 3)
        BtnDelete.Name = "BtnDelete"
        BtnDelete.Size = New Size(76, 27)
        BtnDelete.TabIndex = 2
        BtnDelete.Text = "Delete"
        BtnDelete.UseVisualStyleBackColor = True
        ' 
        ' IgnoredListView
        ' 
        IgnoredListView.AllowColumnReorder = True
        IgnoredListView.AllowDrop = True
        IgnoredListView.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        IgnoredListView.Columns.AddRange(New ColumnHeader() {Ignored, Regex, CaseSensitive, ColEnabled, colHits, colTarget, colDateCreated, colDateOfLastEvent, colSinceLastEvent, colRecord})
        IgnoredListView.ContextMenuStrip = ListViewMenu
        IgnoredListView.FullRowSelect = True
        IgnoredListView.Location = New Point(14, 14)
        IgnoredListView.Margin = New Padding(4, 3, 4, 3)
        IgnoredListView.Name = "IgnoredListView"
        IgnoredListView.Size = New Size(1241, 256)
        IgnoredListView.TabIndex = 5
        IgnoredListView.UseCompatibleStateImageBehavior = False
        IgnoredListView.View = View.Details
        ' 
        ' Ignored
        ' 
        Ignored.Text = "Ignored Word and/or Phrase"
        Ignored.Width = 345
        ' 
        ' Regex
        ' 
        Regex.Text = "Regex"
        ' 
        ' CaseSensitive
        ' 
        CaseSensitive.Text = "Case Sensitive"
        CaseSensitive.Width = 91
        ' 
        ' ColEnabled
        ' 
        ColEnabled.Text = "Enabled"
        ' 
        ' colHits
        ' 
        colHits.Text = "Hits"
        colHits.TextAlign = HorizontalAlignment.Center
        ' 
        ' colTarget
        ' 
        colTarget.Text = "Target"
        colTarget.TextAlign = HorizontalAlignment.Center
        colTarget.Width = 125
        ' 
        ' colDateCreated
        ' 
        colDateCreated.Text = "Date Created"
        colDateCreated.Width = 180
        ' 
        ' colDateOfLastEvent
        ' 
        colDateOfLastEvent.Text = "Date of Last Event"
        colDateOfLastEvent.Width = 240
        ' 
        ' colSinceLastEvent
        ' 
        colSinceLastEvent.Text = "Since Last Event"
        colSinceLastEvent.Width = 100
        ' 
        ' colRecord
        ' 
        colRecord.Text = "Record?"
        ' 
        ' ListViewMenu
        ' 
        ListViewMenu.Items.AddRange(New ToolStripItem() {EnableDisableToolStripMenuItem, ResetHitsToolStripMenuItem, EnableDisableRecordingToolStripMenuItem})
        ListViewMenu.Name = "ContextMenuStrip1"
        ListViewMenu.Size = New Size(210, 70)
        ' 
        ' EnableDisableToolStripMenuItem
        ' 
        EnableDisableToolStripMenuItem.Name = "EnableDisableToolStripMenuItem"
        EnableDisableToolStripMenuItem.Size = New Size(209, 22)
        EnableDisableToolStripMenuItem.Text = "Enable/Disable"
        ' 
        ' ResetHitsToolStripMenuItem
        ' 
        ResetHitsToolStripMenuItem.Name = "ResetHitsToolStripMenuItem"
        ResetHitsToolStripMenuItem.Size = New Size(209, 22)
        ResetHitsToolStripMenuItem.Text = "Reset Hit"
        ' 
        ' EnableDisableRecordingToolStripMenuItem
        ' 
        EnableDisableRecordingToolStripMenuItem.Name = "EnableDisableRecordingToolStripMenuItem"
        EnableDisableRecordingToolStripMenuItem.Size = New Size(209, 22)
        EnableDisableRecordingToolStripMenuItem.Text = "Enable/Disable Recording"
        EnableDisableRecordingToolStripMenuItem.ToolTipText = "Makes it so that even if the log is ignored, the log text is still recorded in program memory and not written to disk."
        ' 
        ' BtnEdit
        ' 
        BtnEdit.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        BtnEdit.Enabled = False
        BtnEdit.Location = New Point(97, 277)
        BtnEdit.Margin = New Padding(4, 3, 4, 3)
        BtnEdit.Name = "BtnEdit"
        BtnEdit.Size = New Size(88, 27)
        BtnEdit.TabIndex = 8
        BtnEdit.Text = "Edit"
        BtnEdit.UseVisualStyleBackColor = True
        ' 
        ' BtnEnableDisable
        ' 
        BtnEnableDisable.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        BtnEnableDisable.Enabled = False
        BtnEnableDisable.Location = New Point(191, 277)
        BtnEnableDisable.Margin = New Padding(4, 3, 4, 3)
        BtnEnableDisable.Name = "BtnEnableDisable"
        BtnEnableDisable.Size = New Size(88, 27)
        BtnEnableDisable.TabIndex = 10
        BtnEnableDisable.Text = "Disable"
        BtnEnableDisable.UseVisualStyleBackColor = True
        ' 
        ' BtnImport
        ' 
        BtnImport.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        BtnImport.Location = New Point(1203, 277)
        BtnImport.Margin = New Padding(4, 3, 4, 3)
        BtnImport.Name = "BtnImport"
        BtnImport.Size = New Size(88, 27)
        BtnImport.TabIndex = 11
        BtnImport.Text = "Import"
        BtnImport.UseVisualStyleBackColor = True
        ' 
        ' BtnExport
        ' 
        BtnExport.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        BtnExport.Location = New Point(1108, 277)
        BtnExport.Margin = New Padding(4, 3, 4, 3)
        BtnExport.Name = "BtnExport"
        BtnExport.Size = New Size(88, 27)
        BtnExport.TabIndex = 12
        BtnExport.Text = "Export"
        BtnExport.UseVisualStyleBackColor = True
        ' 
        ' btnDeleteAll
        ' 
        btnDeleteAll.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        btnDeleteAll.Location = New Point(286, 277)
        btnDeleteAll.Margin = New Padding(4, 3, 4, 3)
        btnDeleteAll.Name = "btnDeleteAll"
        btnDeleteAll.Size = New Size(88, 27)
        btnDeleteAll.TabIndex = 17
        btnDeleteAll.Text = "Delete All"
        btnDeleteAll.UseVisualStyleBackColor = True
        ' 
        ' BtnDown
        ' 
        BtnDown.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        BtnDown.Location = New Point(1262, 243)
        BtnDown.Margin = New Padding(4, 3, 4, 3)
        BtnDown.Name = "BtnDown"
        BtnDown.Size = New Size(28, 27)
        BtnDown.TabIndex = 19
        BtnDown.Text = "▼"
        BtnDown.UseVisualStyleBackColor = True
        ' 
        ' BtnUp
        ' 
        BtnUp.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        BtnUp.Location = New Point(1262, 14)
        BtnUp.Margin = New Padding(4, 3, 4, 3)
        BtnUp.Name = "BtnUp"
        BtnUp.Size = New Size(28, 27)
        BtnUp.TabIndex = 18
        BtnUp.Text = "▲"
        BtnUp.UseVisualStyleBackColor = True
        ' 
        ' SeparatingLine
        ' 
        SeparatingLine.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        SeparatingLine.BackColor = Color.Black
        SeparatingLine.Location = New Point(-1, 317)
        SeparatingLine.Margin = New Padding(4, 0, 4, 0)
        SeparatingLine.Name = "SeparatingLine"
        SeparatingLine.Size = New Size(1311, 1)
        SeparatingLine.TabIndex = 26
        ' 
        ' Label4
        ' 
        Label4.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        Label4.AutoSize = True
        Label4.Location = New Point(14, 332)
        Label4.Margin = New Padding(4, 0, 4, 0)
        Label4.Name = "Label4"
        Label4.Size = New Size(176, 15)
        Label4.TabIndex = 39
        Label4.Text = "Add Ignored Words and Phrases"
        ' 
        ' ChkEnabled
        ' 
        ChkEnabled.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        ChkEnabled.AutoSize = True
        ChkEnabled.Checked = True
        ChkEnabled.CheckState = CheckState.Checked
        ChkEnabled.Location = New Point(708, 393)
        ChkEnabled.Margin = New Padding(4, 3, 4, 3)
        ChkEnabled.Name = "ChkEnabled"
        ChkEnabled.Size = New Size(73, 19)
        ChkEnabled.TabIndex = 44
        ChkEnabled.Text = "Enabled?"
        ChkEnabled.UseVisualStyleBackColor = True
        ' 
        ' ChkCaseSensitive
        ' 
        ChkCaseSensitive.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        ChkCaseSensitive.AutoSize = True
        ChkCaseSensitive.Location = New Point(582, 393)
        ChkCaseSensitive.Margin = New Padding(4, 3, 4, 3)
        ChkCaseSensitive.Name = "ChkCaseSensitive"
        ChkCaseSensitive.Size = New Size(105, 19)
        ChkCaseSensitive.TabIndex = 43
        ChkCaseSensitive.Text = "Case Sensitive?"
        ChkCaseSensitive.UseVisualStyleBackColor = True
        ' 
        ' ChkRegex
        ' 
        ChkRegex.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        ChkRegex.AutoSize = True
        ChkRegex.Location = New Point(18, 393)
        ChkRegex.Margin = New Padding(4, 3, 4, 3)
        ChkRegex.Name = "ChkRegex"
        ChkRegex.Size = New Size(526, 19)
        ChkRegex.TabIndex = 42
        ChkRegex.Text = "Regex? (Be careful with Regex, a broken regex pattern could cause the program to malfunction)"
        ChkRegex.UseVisualStyleBackColor = True
        ' 
        ' TxtIgnored
        ' 
        TxtIgnored.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        TxtIgnored.Location = New Point(71, 362)
        TxtIgnored.Margin = New Padding(4, 3, 4, 3)
        TxtIgnored.Name = "TxtIgnored"
        TxtIgnored.Size = New Size(1220, 23)
        TxtIgnored.TabIndex = 41
        ' 
        ' Label1
        ' 
        Label1.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        Label1.AutoSize = True
        Label1.Location = New Point(14, 366)
        Label1.Margin = New Padding(4, 0, 4, 0)
        Label1.Name = "Label1"
        Label1.Size = New Size(48, 15)
        Label1.TabIndex = 40
        Label1.Text = "Ignored"
        Label1.TextAlign = ContentAlignment.MiddleRight
        ' 
        ' BtnCancel
        ' 
        BtnCancel.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        BtnCancel.Location = New Point(97, 449)
        BtnCancel.Margin = New Padding(4, 3, 4, 3)
        BtnCancel.Name = "BtnCancel"
        BtnCancel.Size = New Size(88, 27)
        BtnCancel.TabIndex = 45
        BtnCancel.Text = "Cancel"
        BtnCancel.UseVisualStyleBackColor = True
        ' 
        ' btnDeleteDuringEditing
        ' 
        btnDeleteDuringEditing.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        btnDeleteDuringEditing.Location = New Point(191, 449)
        btnDeleteDuringEditing.Margin = New Padding(4, 3, 4, 3)
        btnDeleteDuringEditing.Name = "btnDeleteDuringEditing"
        btnDeleteDuringEditing.Size = New Size(88, 27)
        btnDeleteDuringEditing.TabIndex = 46
        btnDeleteDuringEditing.Text = "Delete"
        btnDeleteDuringEditing.UseVisualStyleBackColor = True
        ' 
        ' ChkRemoteProcess
        ' 
        ChkRemoteProcess.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        ChkRemoteProcess.AutoSize = True
        ChkRemoteProcess.Location = New Point(798, 393)
        ChkRemoteProcess.Margin = New Padding(4, 3, 4, 3)
        ChkRemoteProcess.Name = "ChkRemoteProcess"
        ChkRemoteProcess.Size = New Size(115, 19)
        ChkRemoteProcess.TabIndex = 47
        ChkRemoteProcess.Text = "Remote Process?"
        ChkRemoteProcess.UseVisualStyleBackColor = True
        ' 
        ' btnResetHits
        ' 
        btnResetHits.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        btnResetHits.Location = New Point(380, 277)
        btnResetHits.Margin = New Padding(4, 3, 4, 3)
        btnResetHits.Name = "btnResetHits"
        btnResetHits.Size = New Size(88, 27)
        btnResetHits.TabIndex = 48
        btnResetHits.Text = "Reset Hits"
        btnResetHits.UseVisualStyleBackColor = True
        ' 
        ' txtComment
        ' 
        txtComment.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        txtComment.Location = New Point(85, 419)
        txtComment.Margin = New Padding(4, 3, 4, 3)
        txtComment.Name = "txtComment"
        txtComment.Size = New Size(1204, 23)
        txtComment.TabIndex = 49
        ' 
        ' lblCommentLabel
        ' 
        lblCommentLabel.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        lblCommentLabel.AutoSize = True
        lblCommentLabel.Location = New Point(19, 422)
        lblCommentLabel.Margin = New Padding(4, 0, 4, 0)
        lblCommentLabel.Name = "lblCommentLabel"
        lblCommentLabel.Size = New Size(61, 15)
        lblCommentLabel.TabIndex = 50
        lblCommentLabel.Text = "Comment"
        ' 
        ' lblTotalHits
        ' 
        lblTotalHits.Margin = New Padding(25, 3, 0, 2)
        lblTotalHits.Name = "lblTotalHits"
        lblTotalHits.Size = New Size(113, 17)
        lblTotalHits.Text = "Total Ignored Hits: 0"
        ' 
        ' btnUpdateHits
        ' 
        btnUpdateHits.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        btnUpdateHits.Location = New Point(475, 277)
        btnUpdateHits.Margin = New Padding(4, 3, 4, 3)
        btnUpdateHits.Name = "btnUpdateHits"
        btnUpdateHits.Size = New Size(209, 27)
        btnUpdateHits.TabIndex = 52
        btnUpdateHits.Text = "Update Hits and Last Events (F5)"
        btnUpdateHits.UseVisualStyleBackColor = True
        ' 
        ' ChkAutoRefresh
        ' 
        ChkAutoRefresh.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        ChkAutoRefresh.AutoSize = True
        ChkAutoRefresh.Location = New Point(691, 283)
        ChkAutoRefresh.Margin = New Padding(4, 3, 4, 3)
        ChkAutoRefresh.Name = "ChkAutoRefresh"
        ChkAutoRefresh.Size = New Size(94, 19)
        ChkAutoRefresh.TabIndex = 53
        ChkAutoRefresh.Text = "Auto Refresh"
        ChkAutoRefresh.UseVisualStyleBackColor = True
        ' 
        ' ChkRecord
        ' 
        ChkRecord.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        ChkRecord.AutoSize = True
        ChkRecord.Location = New Point(933, 393)
        ChkRecord.Margin = New Padding(4, 3, 4, 3)
        ChkRecord.Name = "ChkRecord"
        ChkRecord.Size = New Size(68, 19)
        ChkRecord.TabIndex = 55
        ChkRecord.Text = "Record?"
        ChkRecord.UseVisualStyleBackColor = True
        ' 
        ' ChkRefreshOnlyIfActive
        ' 
        ChkRefreshOnlyIfActive.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        ChkRefreshOnlyIfActive.AutoSize = True
        ChkRefreshOnlyIfActive.Location = New Point(800, 283)
        ChkRefreshOnlyIfActive.Margin = New Padding(4, 3, 4, 3)
        ChkRefreshOnlyIfActive.Name = "ChkRefreshOnlyIfActive"
        ChkRefreshOnlyIfActive.Size = New Size(144, 19)
        ChkRefreshOnlyIfActive.TabIndex = 54
        ChkRefreshOnlyIfActive.Text = "Only If Active Window"
        ChkRefreshOnlyIfActive.UseVisualStyleBackColor = True
        ' 
        ' StatusStrip
        ' 
        StatusStrip.Items.AddRange(New ToolStripItem() {lblTotalRules, lblActiveRules, lblInactiveRules, lblTotalHits})
        StatusStrip.Location = New Point(0, 482)
        StatusStrip.Name = "StatusStrip"
        StatusStrip.Padding = New Padding(1, 0, 16, 0)
        StatusStrip.Size = New Size(1304, 22)
        StatusStrip.TabIndex = 56
        StatusStrip.Text = "StatusStrip"
        ' 
        ' lblTotalRules
        ' 
        lblTotalRules.Name = "lblTotalRules"
        lblTotalRules.Size = New Size(76, 17)
        lblTotalRules.Text = "Total Rules: 0"
        ' 
        ' lblActiveRules
        ' 
        lblActiveRules.Margin = New Padding(25, 3, 0, 2)
        lblActiveRules.Name = "lblActiveRules"
        lblActiveRules.Size = New Size(83, 17)
        lblActiveRules.Text = "Active Rules: 0"
        ' 
        ' lblInactiveRules
        ' 
        lblInactiveRules.Margin = New Padding(25, 3, 0, 2)
        lblInactiveRules.Name = "lblInactiveRules"
        lblInactiveRules.Size = New Size(91, 17)
        lblInactiveRules.Text = "Inactive Rules: 0"
        ' 
        ' chkShowTipPopups
        ' 
        chkShowTipPopups.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        chkShowTipPopups.AutoSize = True
        chkShowTipPopups.Location = New Point(960, 283)
        chkShowTipPopups.Margin = New Padding(4, 3, 4, 3)
        chkShowTipPopups.Name = "chkShowTipPopups"
        chkShowTipPopups.Size = New Size(118, 19)
        chkShowTipPopups.TabIndex = 58
        chkShowTipPopups.Text = "Show Tip Popups"
        chkShowTipPopups.UseVisualStyleBackColor = True
        ' 
        ' IgnoredWordsAndPhrases
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1304, 504)
        Controls.Add(chkShowTipPopups)
        Controls.Add(StatusStrip)
        Controls.Add(ChkRecord)
        Controls.Add(ChkRefreshOnlyIfActive)
        Controls.Add(ChkAutoRefresh)
        Controls.Add(btnUpdateHits)
        Controls.Add(ChkRemoteProcess)
        Controls.Add(btnDeleteDuringEditing)
        Controls.Add(BtnCancel)
        Controls.Add(ChkEnabled)
        Controls.Add(ChkCaseSensitive)
        Controls.Add(ChkRegex)
        Controls.Add(TxtIgnored)
        Controls.Add(Label1)
        Controls.Add(Label4)
        Controls.Add(SeparatingLine)
        Controls.Add(BtnDown)
        Controls.Add(BtnUp)
        Controls.Add(btnDeleteAll)
        Controls.Add(BtnExport)
        Controls.Add(BtnImport)
        Controls.Add(BtnEnableDisable)
        Controls.Add(BtnEdit)
        Controls.Add(IgnoredListView)
        Controls.Add(BtnDelete)
        Controls.Add(BtnAdd)
        Controls.Add(btnResetHits)
        Controls.Add(lblCommentLabel)
        Controls.Add(txtComment)
        KeyPreview = True
        Margin = New Padding(4, 3, 4, 3)
        MinimumSize = New Size(1320, 543)
        Name = "IgnoredWordsAndPhrases"
        Text = "Ignored Words and Phrases"
        ListViewMenu.ResumeLayout(False)
        StatusStrip.ResumeLayout(False)
        StatusStrip.PerformLayout()
        ResumeLayout(False)
        PerformLayout()

    End Sub
    Friend WithEvents BtnAdd As Button
    Friend WithEvents BtnDelete As Button
    Friend WithEvents IgnoredListView As ListView
    Friend WithEvents Ignored As ColumnHeader
    Friend WithEvents Regex As ColumnHeader
    Friend WithEvents CaseSensitive As ColumnHeader
    Friend WithEvents BtnEdit As Button
    Friend WithEvents ColEnabled As ColumnHeader
    Friend WithEvents ListViewMenu As ContextMenuStrip
    Friend WithEvents EnableDisableToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents BtnEnableDisable As Button
    Friend WithEvents BtnImport As Button
    Friend WithEvents BtnExport As Button
    Friend WithEvents btnDeleteAll As Button
    Friend WithEvents BtnDown As Button
    Friend WithEvents BtnUp As Button
    Friend WithEvents SeparatingLine As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents ChkEnabled As CheckBox
    Friend WithEvents ChkCaseSensitive As CheckBox
    Friend WithEvents ChkRegex As CheckBox
    Friend WithEvents TxtIgnored As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents BtnCancel As Button
    Friend WithEvents btnDeleteDuringEditing As Button
    Friend WithEvents ChkRemoteProcess As CheckBox
    Friend WithEvents colHits As ColumnHeader
    Friend WithEvents colTarget As ColumnHeader
    Friend WithEvents btnResetHits As Button
    Friend WithEvents colDateCreated As ColumnHeader
    Friend WithEvents txtComment As TextBox
    Friend WithEvents lblCommentLabel As Label
    Friend WithEvents ResetHitsToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents lblTotalHits As ToolStripStatusLabel
    Friend WithEvents colDateOfLastEvent As ColumnHeader
    Friend WithEvents btnUpdateHits As Button
    Friend WithEvents colSinceLastEvent As ColumnHeader
    Friend WithEvents ChkAutoRefresh As CheckBox
    Friend WithEvents ToolTip As ToolTip
    Friend WithEvents ChkRefreshOnlyIfActive As CheckBox
    Friend WithEvents colRecord As ColumnHeader
    Friend WithEvents ChkRecord As CheckBox
    Friend WithEvents EnableDisableRecordingToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents StatusStrip As StatusStrip
    Friend WithEvents lblTotalRules As ToolStripStatusLabel
    Friend WithEvents lblActiveRules As ToolStripStatusLabel
    Friend WithEvents lblInactiveRules As ToolStripStatusLabel
    Friend WithEvents chkShowTipPopups As CheckBox
End Class
