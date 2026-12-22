<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Replacements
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Replacements))
        ReplacementsListView = New ListView()
        Replace = New ColumnHeader()
        ReplaceWith = New ColumnHeader()
        Regex = New ColumnHeader()
        CaseSensitive = New ColumnHeader()
        ColEnabled = New ColumnHeader()
        ListViewMenu = New ContextMenuStrip(components)
        EnableDisableToolStripMenuItem = New ToolStripMenuItem()
        BtnAdd = New Button()
        BtnDelete = New Button()
        BtnEdit = New Button()
        BtnEnableDisable = New Button()
        BtnExport = New Button()
        BtnImport = New Button()
        btnDeleteAll = New Button()
        BtnDown = New Button()
        BtnUp = New Button()
        SeparatingLine = New Label()
        ChkEnabled = New CheckBox()
        ChkCaseSensitive = New CheckBox()
        ChkRegex = New CheckBox()
        TxtReplaceWith = New TextBox()
        Label2 = New Label()
        TxtReplace = New TextBox()
        Label1 = New Label()
        Label3 = New Label()
        BtnCancel = New Button()
        lblReplacementNotes = New Label()
        chkShowTipPopups = New CheckBox()
        ListViewMenu.SuspendLayout()
        SuspendLayout()
        ' 
        ' ReplacementsListView
        ' 
        ReplacementsListView.AllowColumnReorder = True
        ReplacementsListView.AllowDrop = True
        ReplacementsListView.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        ReplacementsListView.Columns.AddRange(New ColumnHeader() {Replace, ReplaceWith, Regex, CaseSensitive, ColEnabled})
        ReplacementsListView.ContextMenuStrip = ListViewMenu
        ReplacementsListView.FullRowSelect = True
        ReplacementsListView.Location = New Point(14, 14)
        ReplacementsListView.Margin = New Padding(4, 3, 4, 3)
        ReplacementsListView.Name = "ReplacementsListView"
        ReplacementsListView.Size = New Size(1096, 385)
        ReplacementsListView.TabIndex = 4
        ReplacementsListView.UseCompatibleStateImageBehavior = False
        ReplacementsListView.View = View.Details
        ' 
        ' Replace
        ' 
        Replace.Text = "Replace"
        Replace.Width = 345
        ' 
        ' ReplaceWith
        ' 
        ReplaceWith.Text = "With"
        ReplaceWith.Width = 345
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
        ' BtnAdd
        ' 
        BtnAdd.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        BtnAdd.Location = New Point(14, 598)
        BtnAdd.Margin = New Padding(4, 3, 4, 3)
        BtnAdd.Name = "BtnAdd"
        BtnAdd.Size = New Size(88, 27)
        BtnAdd.TabIndex = 5
        BtnAdd.Text = "Add"
        BtnAdd.UseVisualStyleBackColor = True
        ' 
        ' BtnDelete
        ' 
        BtnDelete.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        BtnDelete.Enabled = False
        BtnDelete.Location = New Point(14, 406)
        BtnDelete.Margin = New Padding(4, 3, 4, 3)
        BtnDelete.Name = "BtnDelete"
        BtnDelete.Size = New Size(88, 27)
        BtnDelete.TabIndex = 6
        BtnDelete.Text = "Delete"
        BtnDelete.UseVisualStyleBackColor = True
        ' 
        ' BtnEdit
        ' 
        BtnEdit.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        BtnEdit.Enabled = False
        BtnEdit.Location = New Point(108, 406)
        BtnEdit.Margin = New Padding(4, 3, 4, 3)
        BtnEdit.Name = "BtnEdit"
        BtnEdit.Size = New Size(88, 27)
        BtnEdit.TabIndex = 7
        BtnEdit.Text = "Edit"
        BtnEdit.UseVisualStyleBackColor = True
        ' 
        ' BtnEnableDisable
        ' 
        BtnEnableDisable.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        BtnEnableDisable.Enabled = False
        BtnEnableDisable.Location = New Point(203, 406)
        BtnEnableDisable.Margin = New Padding(4, 3, 4, 3)
        BtnEnableDisable.Name = "BtnEnableDisable"
        BtnEnableDisable.Size = New Size(88, 27)
        BtnEnableDisable.TabIndex = 9
        BtnEnableDisable.Text = "Disable"
        BtnEnableDisable.UseVisualStyleBackColor = True
        ' 
        ' BtnExport
        ' 
        BtnExport.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        BtnExport.Location = New Point(964, 406)
        BtnExport.Margin = New Padding(4, 3, 4, 3)
        BtnExport.Name = "BtnExport"
        BtnExport.Size = New Size(88, 27)
        BtnExport.TabIndex = 14
        BtnExport.Text = "Export"
        BtnExport.UseVisualStyleBackColor = True
        ' 
        ' BtnImport
        ' 
        BtnImport.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        BtnImport.Location = New Point(1058, 406)
        BtnImport.Margin = New Padding(4, 3, 4, 3)
        BtnImport.Name = "BtnImport"
        BtnImport.Size = New Size(88, 27)
        BtnImport.TabIndex = 13
        BtnImport.Text = "Import"
        BtnImport.UseVisualStyleBackColor = True
        ' 
        ' btnDeleteAll
        ' 
        btnDeleteAll.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        btnDeleteAll.Location = New Point(298, 406)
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
        BtnDown.Location = New Point(1118, 373)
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
        BtnUp.Location = New Point(1118, 14)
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
        SeparatingLine.Location = New Point(-1, 443)
        SeparatingLine.Margin = New Padding(4, 0, 4, 0)
        SeparatingLine.Name = "SeparatingLine"
        SeparatingLine.Size = New Size(1162, 1)
        SeparatingLine.TabIndex = 26
        ' 
        ' ChkEnabled
        ' 
        ChkEnabled.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        ChkEnabled.AutoSize = True
        ChkEnabled.Checked = True
        ChkEnabled.CheckState = CheckState.Checked
        ChkEnabled.Location = New Point(833, 572)
        ChkEnabled.Margin = New Padding(4, 3, 4, 3)
        ChkEnabled.Name = "ChkEnabled"
        ChkEnabled.Size = New Size(73, 19)
        ChkEnabled.TabIndex = 33
        ChkEnabled.Text = "Enabled?"
        ChkEnabled.UseVisualStyleBackColor = True
        ' 
        ' ChkCaseSensitive
        ' 
        ChkCaseSensitive.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        ChkCaseSensitive.AutoSize = True
        ChkCaseSensitive.Location = New Point(629, 572)
        ChkCaseSensitive.Margin = New Padding(4, 3, 4, 3)
        ChkCaseSensitive.Name = "ChkCaseSensitive"
        ChkCaseSensitive.Size = New Size(105, 19)
        ChkCaseSensitive.TabIndex = 32
        ChkCaseSensitive.Text = "Case Sensitive?"
        ChkCaseSensitive.UseVisualStyleBackColor = True
        ' 
        ' ChkRegex
        ' 
        ChkRegex.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        ChkRegex.AutoSize = True
        ChkRegex.Location = New Point(14, 572)
        ChkRegex.Margin = New Padding(4, 3, 4, 3)
        ChkRegex.Name = "ChkRegex"
        ChkRegex.Size = New Size(526, 19)
        ChkRegex.TabIndex = 31
        ChkRegex.Text = "Regex? (Be careful with Regex, a broken regex pattern could cause the program to malfunction)"
        ChkRegex.UseVisualStyleBackColor = True
        ' 
        ' TxtReplaceWith
        ' 
        TxtReplaceWith.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        TxtReplaceWith.Location = New Point(72, 541)
        TxtReplaceWith.Margin = New Padding(4, 3, 4, 3)
        TxtReplaceWith.Name = "TxtReplaceWith"
        TxtReplaceWith.Size = New Size(1073, 23)
        TxtReplaceWith.TabIndex = 30
        ' 
        ' Label2
        ' 
        Label2.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        Label2.AutoSize = True
        Label2.Location = New Point(31, 545)
        Label2.Margin = New Padding(4, 0, 4, 0)
        Label2.Name = "Label2"
        Label2.Size = New Size(32, 15)
        Label2.TabIndex = 29
        Label2.Text = "With"
        ' 
        ' TxtReplace
        ' 
        TxtReplace.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        TxtReplace.Location = New Point(72, 481)
        TxtReplace.Margin = New Padding(4, 3, 4, 3)
        TxtReplace.Name = "TxtReplace"
        TxtReplace.Size = New Size(1073, 23)
        TxtReplace.TabIndex = 28
        ' 
        ' Label1
        ' 
        Label1.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        Label1.AutoSize = True
        Label1.Location = New Point(10, 485)
        Label1.Margin = New Padding(4, 0, 4, 0)
        Label1.Name = "Label1"
        Label1.Size = New Size(48, 15)
        Label1.TabIndex = 27
        Label1.Text = "Replace"
        ' 
        ' Label3
        ' 
        Label3.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        Label3.AutoSize = True
        Label3.Location = New Point(20, 456)
        Label3.Margin = New Padding(4, 0, 4, 0)
        Label3.Name = "Label3"
        Label3.Size = New Size(101, 15)
        Label3.TabIndex = 34
        Label3.Text = "Add Replacement"
        ' 
        ' BtnCancel
        ' 
        BtnCancel.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        BtnCancel.Location = New Point(108, 598)
        BtnCancel.Margin = New Padding(4, 3, 4, 3)
        BtnCancel.Name = "BtnCancel"
        BtnCancel.Size = New Size(88, 27)
        BtnCancel.TabIndex = 46
        BtnCancel.Text = "Cancel"
        BtnCancel.UseVisualStyleBackColor = True
        ' 
        ' lblReplacementNotes
        ' 
        lblReplacementNotes.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        lblReplacementNotes.AutoSize = True
        lblReplacementNotes.Location = New Point(69, 508)
        lblReplacementNotes.Margin = New Padding(4, 0, 4, 0)
        lblReplacementNotes.Name = "lblReplacementNotes"
        lblReplacementNotes.Size = New Size(1003, 30)
        lblReplacementNotes.TabIndex = 47
        lblReplacementNotes.Text = resources.GetString("lblReplacementNotes.Text")
        ' 
        ' chkShowTipPopups
        ' 
        chkShowTipPopups.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        chkShowTipPopups.AutoSize = True
        chkShowTipPopups.Location = New Point(392, 412)
        chkShowTipPopups.Margin = New Padding(4, 3, 4, 3)
        chkShowTipPopups.Name = "chkShowTipPopups"
        chkShowTipPopups.Size = New Size(118, 19)
        chkShowTipPopups.TabIndex = 59
        chkShowTipPopups.Text = "Show Tip Popups"
        chkShowTipPopups.UseVisualStyleBackColor = True
        ' 
        ' Replacements
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1160, 638)
        Controls.Add(chkShowTipPopups)
        Controls.Add(lblReplacementNotes)
        Controls.Add(BtnCancel)
        Controls.Add(Label3)
        Controls.Add(ChkEnabled)
        Controls.Add(ChkCaseSensitive)
        Controls.Add(ChkRegex)
        Controls.Add(TxtReplaceWith)
        Controls.Add(Label2)
        Controls.Add(TxtReplace)
        Controls.Add(Label1)
        Controls.Add(SeparatingLine)
        Controls.Add(BtnDown)
        Controls.Add(BtnUp)
        Controls.Add(btnDeleteAll)
        Controls.Add(BtnExport)
        Controls.Add(BtnImport)
        Controls.Add(BtnEnableDisable)
        Controls.Add(BtnEdit)
        Controls.Add(BtnDelete)
        Controls.Add(BtnAdd)
        Controls.Add(ReplacementsListView)
        KeyPreview = True
        Margin = New Padding(4, 3, 4, 3)
        MinimumSize = New Size(1176, 677)
        Name = "Replacements"
        Text = "Replacements"
        ListViewMenu.ResumeLayout(False)
        ResumeLayout(False)
        PerformLayout()

    End Sub

    Friend WithEvents ReplacementsListView As ListView
    Friend WithEvents Replace As ColumnHeader
    Friend WithEvents ReplaceWith As ColumnHeader
    Friend WithEvents Regex As ColumnHeader
    Friend WithEvents BtnAdd As Button
    Friend WithEvents BtnDelete As Button
    Friend WithEvents CaseSensitive As ColumnHeader
    Friend WithEvents BtnEdit As Button
    Friend WithEvents ColEnabled As ColumnHeader
    Friend WithEvents ListViewMenu As ContextMenuStrip
    Friend WithEvents EnableDisableToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents BtnEnableDisable As Button
    Friend WithEvents BtnExport As Button
    Friend WithEvents BtnImport As Button
    Friend WithEvents btnDeleteAll As Button
    Friend WithEvents BtnDown As Button
    Friend WithEvents BtnUp As Button
    Friend WithEvents SeparatingLine As Label
    Friend WithEvents ChkEnabled As CheckBox
    Friend WithEvents ChkCaseSensitive As CheckBox
    Friend WithEvents ChkRegex As CheckBox
    Friend WithEvents TxtReplaceWith As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents TxtReplace As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents BtnCancel As Button
    Friend WithEvents lblReplacementNotes As Label
    Friend WithEvents chkShowTipPopups As CheckBox
End Class
