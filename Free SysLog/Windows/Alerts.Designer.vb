<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Alerts
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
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
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        components = New ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Alerts))
        BtnEdit = New Button()
        AlertsListView = New ListView()
        AlertLogText = New ColumnHeader()
        AlertText = New ColumnHeader()
        Regex = New ColumnHeader()
        CaseSensitive = New ColumnHeader()
        AlertTypeColumn = New ColumnHeader()
        colLimit = New ColumnHeader()
        ColEnabled = New ColumnHeader()
        ListViewMenu = New ContextMenuStrip(components)
        EnableDisableToolStripMenuItem = New ToolStripMenuItem()
        BtnDelete = New Button()
        BtnAdd = New Button()
        BtnEnableDisable = New Button()
        BtnExport = New Button()
        BtnImport = New Button()
        BtnDeleteAll = New Button()
        BtnDown = New Button()
        BtnUp = New Button()
        SeparatingLine = New Label()
        lblRegExBackReferences = New Label()
        ChkEnabled = New CheckBox()
        IconPictureBox = New PictureBox()
        AlertTypeComboBox = New ComboBox()
        Label3 = New Label()
        Label2 = New Label()
        TxtAlertText = New TextBox()
        ChkCaseSensitive = New CheckBox()
        ChkRegex = New CheckBox()
        TxtLogText = New TextBox()
        Label1 = New Label()
        Label4 = New Label()
        BtnCancel = New Button()
        ChkLimited = New CheckBox()
        ToolTip = New ToolTip(components)
        chkShowTipPopups = New CheckBox()
        ListViewMenu.SuspendLayout()
        CType(IconPictureBox, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' BtnEdit
        ' 
        BtnEdit.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        BtnEdit.Enabled = False
        BtnEdit.Location = New Point(97, 230)
        BtnEdit.Margin = New Padding(4, 3, 4, 3)
        BtnEdit.Name = "BtnEdit"
        BtnEdit.Size = New Size(88, 27)
        BtnEdit.TabIndex = 12
        BtnEdit.Text = "Edit"
        BtnEdit.UseVisualStyleBackColor = True
        ' 
        ' AlertsListView
        ' 
        AlertsListView.AllowColumnReorder = True
        AlertsListView.AllowDrop = True
        AlertsListView.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        AlertsListView.Columns.AddRange(New ColumnHeader() {AlertLogText, AlertText, Regex, CaseSensitive, AlertTypeColumn, colLimit, ColEnabled})
        AlertsListView.ContextMenuStrip = ListViewMenu
        AlertsListView.FullRowSelect = True
        AlertsListView.Location = New Point(14, 14)
        AlertsListView.Margin = New Padding(4, 3, 4, 3)
        AlertsListView.Name = "AlertsListView"
        AlertsListView.Size = New Size(1088, 208)
        AlertsListView.TabIndex = 11
        AlertsListView.UseCompatibleStateImageBehavior = False
        AlertsListView.View = View.Details
        ' 
        ' AlertLogText
        ' 
        AlertLogText.Text = "Alert Log Text"
        AlertLogText.Width = 308
        ' 
        ' AlertText
        ' 
        AlertText.Text = "Alert Text"
        AlertText.Width = 257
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
        ' AlertTypeColumn
        ' 
        AlertTypeColumn.Text = "Alert Type"
        AlertTypeColumn.Width = 90
        ' 
        ' colLimit
        ' 
        colLimit.DisplayIndex = 6
        colLimit.Text = "Limited"
        ' 
        ' ColEnabled
        ' 
        ColEnabled.DisplayIndex = 5
        ColEnabled.Text = "Enabled"
        ' 
        ' ListViewMenu
        ' 
        ListViewMenu.Items.AddRange(New ToolStripItem() {EnableDisableToolStripMenuItem})
        ListViewMenu.Name = "ContextMenuStrip1"
        ListViewMenu.Size = New Size(153, 26)
        ' 
        ' EnableDisableToolStripMenuItem
        ' 
        EnableDisableToolStripMenuItem.Name = "EnableDisableToolStripMenuItem"
        EnableDisableToolStripMenuItem.Size = New Size(152, 22)
        EnableDisableToolStripMenuItem.Text = "Enable/Disable"
        ' 
        ' BtnDelete
        ' 
        BtnDelete.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        BtnDelete.Enabled = False
        BtnDelete.Location = New Point(14, 230)
        BtnDelete.Margin = New Padding(4, 3, 4, 3)
        BtnDelete.Name = "BtnDelete"
        BtnDelete.Size = New Size(76, 27)
        BtnDelete.TabIndex = 10
        BtnDelete.Text = "Delete"
        BtnDelete.UseVisualStyleBackColor = True
        ' 
        ' BtnAdd
        ' 
        BtnAdd.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        BtnAdd.Location = New Point(14, 488)
        BtnAdd.Margin = New Padding(4, 3, 4, 3)
        BtnAdd.Name = "BtnAdd"
        BtnAdd.Size = New Size(76, 27)
        BtnAdd.TabIndex = 9
        BtnAdd.Text = "Add"
        BtnAdd.UseVisualStyleBackColor = True
        ' 
        ' BtnEnableDisable
        ' 
        BtnEnableDisable.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        BtnEnableDisable.Enabled = False
        BtnEnableDisable.Location = New Point(191, 230)
        BtnEnableDisable.Margin = New Padding(4, 3, 4, 3)
        BtnEnableDisable.Name = "BtnEnableDisable"
        BtnEnableDisable.Size = New Size(88, 27)
        BtnEnableDisable.TabIndex = 13
        BtnEnableDisable.Text = "Disable"
        BtnEnableDisable.UseVisualStyleBackColor = True
        ' 
        ' BtnExport
        ' 
        BtnExport.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        BtnExport.Location = New Point(955, 230)
        BtnExport.Margin = New Padding(4, 3, 4, 3)
        BtnExport.Name = "BtnExport"
        BtnExport.Size = New Size(88, 27)
        BtnExport.TabIndex = 15
        BtnExport.Text = "Export"
        BtnExport.UseVisualStyleBackColor = True
        ' 
        ' BtnImport
        ' 
        BtnImport.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        BtnImport.Location = New Point(1050, 230)
        BtnImport.Margin = New Padding(4, 3, 4, 3)
        BtnImport.Name = "BtnImport"
        BtnImport.Size = New Size(88, 27)
        BtnImport.TabIndex = 14
        BtnImport.Text = "Import"
        BtnImport.UseVisualStyleBackColor = True
        ' 
        ' BtnDeleteAll
        ' 
        BtnDeleteAll.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        BtnDeleteAll.Location = New Point(286, 230)
        BtnDeleteAll.Margin = New Padding(4, 3, 4, 3)
        BtnDeleteAll.Name = "BtnDeleteAll"
        BtnDeleteAll.Size = New Size(88, 27)
        BtnDeleteAll.TabIndex = 16
        BtnDeleteAll.Text = "Delete All"
        BtnDeleteAll.UseVisualStyleBackColor = True
        ' 
        ' BtnDown
        ' 
        BtnDown.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        BtnDown.Location = New Point(1110, 196)
        BtnDown.Margin = New Padding(4, 3, 4, 3)
        BtnDown.Name = "BtnDown"
        BtnDown.Size = New Size(28, 27)
        BtnDown.TabIndex = 21
        BtnDown.Text = "▼"
        BtnDown.UseVisualStyleBackColor = True
        ' 
        ' BtnUp
        ' 
        BtnUp.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        BtnUp.Location = New Point(1110, 14)
        BtnUp.Margin = New Padding(4, 3, 4, 3)
        BtnUp.Name = "BtnUp"
        BtnUp.Size = New Size(28, 27)
        BtnUp.TabIndex = 20
        BtnUp.Text = "▲"
        BtnUp.UseVisualStyleBackColor = True
        ' 
        ' SeparatingLine
        ' 
        SeparatingLine.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        SeparatingLine.BackColor = Color.Black
        SeparatingLine.Location = New Point(-1, 267)
        SeparatingLine.Margin = New Padding(4, 0, 4, 0)
        SeparatingLine.Name = "SeparatingLine"
        SeparatingLine.Size = New Size(1167, 1)
        SeparatingLine.TabIndex = 25
        ' 
        ' lblRegExBackReferences
        ' 
        lblRegExBackReferences.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        lblRegExBackReferences.AutoSize = True
        lblRegExBackReferences.Location = New Point(229, 359)
        lblRegExBackReferences.Margin = New Padding(4, 0, 4, 0)
        lblRegExBackReferences.Name = "lblRegExBackReferences"
        lblRegExBackReferences.Size = New Size(800, 75)
        lblRegExBackReferences.TabIndex = 37
        lblRegExBackReferences.Text = resources.GetString("lblRegExBackReferences.Text")
        ' 
        ' ChkEnabled
        ' 
        ChkEnabled.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        ChkEnabled.AutoSize = True
        ChkEnabled.Checked = True
        ChkEnabled.CheckState = CheckState.Checked
        ChkEnabled.Location = New Point(791, 463)
        ChkEnabled.Margin = New Padding(4, 3, 4, 3)
        ChkEnabled.Name = "ChkEnabled"
        ChkEnabled.Size = New Size(73, 19)
        ChkEnabled.TabIndex = 36
        ChkEnabled.Text = "Enabled?"
        ChkEnabled.UseVisualStyleBackColor = True
        ' 
        ' IconPictureBox
        ' 
        IconPictureBox.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        IconPictureBox.Location = New Point(184, 362)
        IconPictureBox.Margin = New Padding(4, 3, 4, 3)
        IconPictureBox.Name = "IconPictureBox"
        IconPictureBox.Size = New Size(37, 37)
        IconPictureBox.TabIndex = 35
        IconPictureBox.TabStop = False
        ' 
        ' AlertTypeComboBox
        ' 
        AlertTypeComboBox.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        AlertTypeComboBox.FormattingEnabled = True
        AlertTypeComboBox.Items.AddRange(New Object() {"Warning", "Error", "Information", "None"})
        AlertTypeComboBox.Location = New Point(85, 362)
        AlertTypeComboBox.Margin = New Padding(4, 3, 4, 3)
        AlertTypeComboBox.Name = "AlertTypeComboBox"
        AlertTypeComboBox.Size = New Size(92, 23)
        AlertTypeComboBox.TabIndex = 34
        ' 
        ' Label3
        ' 
        Label3.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        Label3.AutoSize = True
        Label3.Location = New Point(14, 366)
        Label3.Margin = New Padding(4, 0, 4, 0)
        Label3.Name = "Label3"
        Label3.Size = New Size(60, 15)
        Label3.TabIndex = 33
        Label3.Text = "Alert Type"
        ' 
        ' Label2
        ' 
        Label2.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        Label2.AutoSize = True
        Label2.Location = New Point(14, 336)
        Label2.Margin = New Padding(4, 0, 4, 0)
        Label2.Name = "Label2"
        Label2.Size = New Size(56, 15)
        Label2.TabIndex = 32
        Label2.Text = "Alert Text"
        ' 
        ' TxtAlertText
        ' 
        TxtAlertText.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        TxtAlertText.Location = New Point(78, 332)
        TxtAlertText.Margin = New Padding(4, 3, 4, 3)
        TxtAlertText.Name = "TxtAlertText"
        TxtAlertText.Size = New Size(1059, 23)
        TxtAlertText.TabIndex = 31
        ' 
        ' ChkCaseSensitive
        ' 
        ChkCaseSensitive.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        ChkCaseSensitive.AutoSize = True
        ChkCaseSensitive.Location = New Point(582, 463)
        ChkCaseSensitive.Margin = New Padding(4, 3, 4, 3)
        ChkCaseSensitive.Name = "ChkCaseSensitive"
        ChkCaseSensitive.Size = New Size(105, 19)
        ChkCaseSensitive.TabIndex = 30
        ChkCaseSensitive.Text = "Case Sensitive?"
        ChkCaseSensitive.UseVisualStyleBackColor = True
        ' 
        ' ChkRegex
        ' 
        ChkRegex.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        ChkRegex.AutoSize = True
        ChkRegex.Location = New Point(18, 463)
        ChkRegex.Margin = New Padding(4, 3, 4, 3)
        ChkRegex.Name = "ChkRegex"
        ChkRegex.Size = New Size(526, 19)
        ChkRegex.TabIndex = 29
        ChkRegex.Text = "Regex? (Be careful with Regex, a broken regex pattern could cause the program to malfunction)"
        ChkRegex.UseVisualStyleBackColor = True
        ' 
        ' TxtLogText
        ' 
        TxtLogText.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        TxtLogText.Location = New Point(78, 302)
        TxtLogText.Margin = New Padding(4, 3, 4, 3)
        TxtLogText.Name = "TxtLogText"
        TxtLogText.Size = New Size(1059, 23)
        TxtLogText.TabIndex = 28
        ' 
        ' Label1
        ' 
        Label1.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        Label1.AutoSize = True
        Label1.Location = New Point(14, 306)
        Label1.Margin = New Padding(4, 0, 4, 0)
        Label1.Name = "Label1"
        Label1.Size = New Size(51, 15)
        Label1.TabIndex = 27
        Label1.Text = "Log Text"
        Label1.TextAlign = ContentAlignment.MiddleRight
        ' 
        ' Label4
        ' 
        Label4.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        Label4.AutoSize = True
        Label4.Location = New Point(14, 279)
        Label4.Margin = New Padding(4, 0, 4, 0)
        Label4.Name = "Label4"
        Label4.Size = New Size(478, 15)
        Label4.TabIndex = 38
        Label4.Text = "Add Alert        Note: All alerts are based upon the text of the log AFTER data replacements."
        ' 
        ' BtnCancel
        ' 
        BtnCancel.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        BtnCancel.Location = New Point(97, 488)
        BtnCancel.Margin = New Padding(4, 3, 4, 3)
        BtnCancel.Name = "BtnCancel"
        BtnCancel.Size = New Size(88, 27)
        BtnCancel.TabIndex = 39
        BtnCancel.Text = "Cancel"
        BtnCancel.UseVisualStyleBackColor = True
        ' 
        ' ChkLimited
        ' 
        ChkLimited.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        ChkLimited.AutoSize = True
        ChkLimited.Location = New Point(708, 463)
        ChkLimited.Margin = New Padding(4, 3, 4, 3)
        ChkLimited.Name = "ChkLimited"
        ChkLimited.Size = New Size(71, 19)
        ChkLimited.TabIndex = 40
        ChkLimited.Text = "Limited?"
        ChkLimited.UseVisualStyleBackColor = True
        ' 
        ' chkShowTipPopups
        ' 
        chkShowTipPopups.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        chkShowTipPopups.AutoSize = True
        chkShowTipPopups.Location = New Point(380, 235)
        chkShowTipPopups.Margin = New Padding(4, 3, 4, 3)
        chkShowTipPopups.Name = "chkShowTipPopups"
        chkShowTipPopups.Size = New Size(118, 19)
        chkShowTipPopups.TabIndex = 59
        chkShowTipPopups.Text = "Show Tip Popups"
        chkShowTipPopups.UseVisualStyleBackColor = True
        ' 
        ' Alerts
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1152, 528)
        Controls.Add(chkShowTipPopups)
        Controls.Add(ChkLimited)
        Controls.Add(BtnCancel)
        Controls.Add(Label4)
        Controls.Add(lblRegExBackReferences)
        Controls.Add(ChkEnabled)
        Controls.Add(IconPictureBox)
        Controls.Add(AlertTypeComboBox)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(TxtAlertText)
        Controls.Add(ChkCaseSensitive)
        Controls.Add(ChkRegex)
        Controls.Add(TxtLogText)
        Controls.Add(Label1)
        Controls.Add(SeparatingLine)
        Controls.Add(BtnDown)
        Controls.Add(BtnUp)
        Controls.Add(BtnDeleteAll)
        Controls.Add(BtnExport)
        Controls.Add(BtnImport)
        Controls.Add(BtnEnableDisable)
        Controls.Add(BtnEdit)
        Controls.Add(AlertsListView)
        Controls.Add(BtnDelete)
        Controls.Add(BtnAdd)
        KeyPreview = True
        Margin = New Padding(4, 3, 4, 3)
        MinimumSize = New Size(1168, 567)
        Name = "Alerts"
        Text = "Alerts"
        ListViewMenu.ResumeLayout(False)
        CType(IconPictureBox, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()

    End Sub

    Friend WithEvents BtnEdit As Button
    Friend WithEvents AlertsListView As ListView
    Friend WithEvents AlertLogText As ColumnHeader
    Friend WithEvents Regex As ColumnHeader
    Friend WithEvents CaseSensitive As ColumnHeader
    Friend WithEvents BtnDelete As Button
    Friend WithEvents BtnAdd As Button
    Friend WithEvents AlertText As ColumnHeader
    Friend WithEvents AlertTypeColumn As ColumnHeader
    Friend WithEvents ColEnabled As ColumnHeader
    Friend WithEvents ListViewMenu As ContextMenuStrip
    Friend WithEvents EnableDisableToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents BtnEnableDisable As Button
    Friend WithEvents BtnExport As Button
    Friend WithEvents BtnImport As Button
    Friend WithEvents BtnDeleteAll As Button
    Friend WithEvents BtnDown As Button
    Friend WithEvents BtnUp As Button
    Friend WithEvents SeparatingLine As Label
    Friend WithEvents lblRegExBackReferences As Label
    Friend WithEvents ChkEnabled As CheckBox
    Friend WithEvents IconPictureBox As PictureBox
    Friend WithEvents AlertTypeComboBox As ComboBox
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents TxtAlertText As TextBox
    Friend WithEvents ChkCaseSensitive As CheckBox
    Friend WithEvents ChkRegex As CheckBox
    Friend WithEvents TxtLogText As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents BtnCancel As Button
    Friend WithEvents colLimit As ColumnHeader
    Friend WithEvents ChkLimited As CheckBox
    Friend WithEvents ToolTip As ToolTip
    Friend WithEvents chkShowTipPopups As CheckBox
End Class
