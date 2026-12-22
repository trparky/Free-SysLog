<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ConfigureSysLogMirrorClients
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
        servers = New ListView()
        colServer = New ColumnHeader()
        colPort = New ColumnHeader()
        colEnabled = New ColumnHeader()
        colName = New ColumnHeader()
        ContextMenuStrip1 = New ContextMenuStrip(components)
        EnableDisableToolStripMenuItem = New ToolStripMenuItem()
        BtnAddServer = New Button()
        BtnEditServer = New Button()
        BtnDeleteServer = New Button()
        btnEnableDisable = New Button()
        BtnExport = New Button()
        BtnImport = New Button()
        btnDeleteAll = New Button()
        BtnDown = New Button()
        BtnUp = New Button()
        txtName = New TextBox()
        Label3 = New Label()
        chkEnabled = New CheckBox()
        txtPort = New TextBox()
        Label2 = New Label()
        txtIP = New TextBox()
        Label1 = New Label()
        SeparatingLine = New Label()
        Label4 = New Label()
        BtnCancel = New Button()
        ContextMenuStrip1.SuspendLayout()
        SuspendLayout()
        ' 
        ' servers
        ' 
        servers.AllowDrop = True
        servers.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        servers.Columns.AddRange(New ColumnHeader() {colServer, colPort, colEnabled, colName})
        servers.ContextMenuStrip = ContextMenuStrip1
        servers.FullRowSelect = True
        servers.Location = New Point(14, 14)
        servers.Margin = New Padding(4, 3, 4, 3)
        servers.Name = "servers"
        servers.Size = New Size(684, 230)
        servers.TabIndex = 0
        servers.UseCompatibleStateImageBehavior = False
        servers.View = View.Details
        ' 
        ' colServer
        ' 
        colServer.Text = "Server IP"
        colServer.Width = 250
        ' 
        ' colPort
        ' 
        colPort.Text = "Server Port"
        colPort.Width = 80
        ' 
        ' colEnabled
        ' 
        colEnabled.Text = "Enabled"
        ' 
        ' colName
        ' 
        colName.Text = "Server Name"
        colName.Width = 180
        ' 
        ' ContextMenuStrip1
        ' 
        ContextMenuStrip1.Items.AddRange(New ToolStripItem() {EnableDisableToolStripMenuItem})
        ContextMenuStrip1.Name = "ContextMenuStrip1"
        ContextMenuStrip1.Size = New Size(153, 26)
        ' 
        ' EnableDisableToolStripMenuItem
        ' 
        EnableDisableToolStripMenuItem.Name = "EnableDisableToolStripMenuItem"
        EnableDisableToolStripMenuItem.Size = New Size(152, 22)
        EnableDisableToolStripMenuItem.Text = "Enable/Disable"
        ' 
        ' BtnAddServer
        ' 
        BtnAddServer.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        BtnAddServer.Location = New Point(14, 421)
        BtnAddServer.Margin = New Padding(4, 3, 4, 3)
        BtnAddServer.Name = "BtnAddServer"
        BtnAddServer.Size = New Size(88, 27)
        BtnAddServer.TabIndex = 1
        BtnAddServer.Text = "Add Server"
        BtnAddServer.UseVisualStyleBackColor = True
        ' 
        ' BtnEditServer
        ' 
        BtnEditServer.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        BtnEditServer.Enabled = False
        BtnEditServer.Location = New Point(14, 252)
        BtnEditServer.Margin = New Padding(4, 3, 4, 3)
        BtnEditServer.Name = "BtnEditServer"
        BtnEditServer.Size = New Size(88, 27)
        BtnEditServer.TabIndex = 2
        BtnEditServer.Text = "Edit Server"
        BtnEditServer.UseVisualStyleBackColor = True
        ' 
        ' BtnDeleteServer
        ' 
        BtnDeleteServer.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        BtnDeleteServer.Enabled = False
        BtnDeleteServer.Location = New Point(108, 252)
        BtnDeleteServer.Margin = New Padding(4, 3, 4, 3)
        BtnDeleteServer.Name = "BtnDeleteServer"
        BtnDeleteServer.Size = New Size(96, 27)
        BtnDeleteServer.TabIndex = 3
        BtnDeleteServer.Text = "Delete Server"
        BtnDeleteServer.UseVisualStyleBackColor = True
        ' 
        ' btnEnableDisable
        ' 
        btnEnableDisable.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        btnEnableDisable.Enabled = False
        btnEnableDisable.Location = New Point(211, 252)
        btnEnableDisable.Margin = New Padding(4, 3, 4, 3)
        btnEnableDisable.Name = "btnEnableDisable"
        btnEnableDisable.Size = New Size(88, 27)
        btnEnableDisable.TabIndex = 4
        btnEnableDisable.Text = "Enable"
        btnEnableDisable.UseVisualStyleBackColor = True
        ' 
        ' BtnExport
        ' 
        BtnExport.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        BtnExport.Location = New Point(547, 252)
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
        BtnImport.Location = New Point(642, 252)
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
        btnDeleteAll.Location = New Point(306, 252)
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
        BtnDown.Location = New Point(706, 218)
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
        BtnUp.Location = New Point(706, 14)
        BtnUp.Margin = New Padding(4, 3, 4, 3)
        BtnUp.Name = "BtnUp"
        BtnUp.Size = New Size(28, 27)
        BtnUp.TabIndex = 18
        BtnUp.Text = "▲"
        BtnUp.UseVisualStyleBackColor = True
        ' 
        ' txtName
        ' 
        txtName.Location = New Point(89, 391)
        txtName.Margin = New Padding(4, 3, 4, 3)
        txtName.Name = "txtName"
        txtName.Size = New Size(644, 23)
        txtName.TabIndex = 26
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(41, 395)
        Label3.Margin = New Padding(4, 0, 4, 0)
        Label3.Name = "Label3"
        Label3.Size = New Size(39, 15)
        Label3.TabIndex = 25
        Label3.Text = "Name"
        ' 
        ' chkEnabled
        ' 
        chkEnabled.AutoSize = True
        chkEnabled.Checked = True
        chkEnabled.CheckState = CheckState.Checked
        chkEnabled.Location = New Point(174, 365)
        chkEnabled.Margin = New Padding(4, 3, 4, 3)
        chkEnabled.Name = "chkEnabled"
        chkEnabled.Size = New Size(73, 19)
        chkEnabled.TabIndex = 24
        chkEnabled.Text = "Enabled?"
        chkEnabled.UseVisualStyleBackColor = True
        ' 
        ' txtPort
        ' 
        txtPort.Location = New Point(89, 361)
        txtPort.Margin = New Padding(4, 3, 4, 3)
        txtPort.Name = "txtPort"
        txtPort.Size = New Size(66, 23)
        txtPort.TabIndex = 23
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(51, 365)
        Label2.Margin = New Padding(4, 0, 4, 0)
        Label2.Name = "Label2"
        Label2.Size = New Size(29, 15)
        Label2.TabIndex = 22
        Label2.Text = "Port"
        ' 
        ' txtIP
        ' 
        txtIP.Location = New Point(89, 331)
        txtIP.Margin = New Padding(4, 3, 4, 3)
        txtIP.Name = "txtIP"
        txtIP.Size = New Size(644, 23)
        txtIP.TabIndex = 21
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(14, 335)
        Label1.Margin = New Padding(4, 0, 4, 0)
        Label1.Name = "Label1"
        Label1.Size = New Size(62, 15)
        Label1.TabIndex = 20
        Label1.Text = "IP Address"
        ' 
        ' SeparatingLine
        ' 
        SeparatingLine.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        SeparatingLine.BackColor = Color.Black
        SeparatingLine.Location = New Point(-1, 288)
        SeparatingLine.Margin = New Padding(4, 0, 4, 0)
        SeparatingLine.Name = "SeparatingLine"
        SeparatingLine.Size = New Size(758, 1)
        SeparatingLine.TabIndex = 27
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(14, 306)
        Label4.Margin = New Padding(4, 0, 4, 0)
        Label4.Name = "Label4"
        Label4.Size = New Size(64, 15)
        Label4.TabIndex = 28
        Label4.Text = "Add Server"
        ' 
        ' BtnCancel
        ' 
        BtnCancel.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        BtnCancel.Location = New Point(108, 421)
        BtnCancel.Margin = New Padding(4, 3, 4, 3)
        BtnCancel.Name = "BtnCancel"
        BtnCancel.Size = New Size(88, 27)
        BtnCancel.TabIndex = 40
        BtnCancel.Text = "Cancel"
        BtnCancel.UseVisualStyleBackColor = True
        ' 
        ' ConfigureSysLogMirrorClients
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(743, 462)
        Controls.Add(BtnCancel)
        Controls.Add(Label4)
        Controls.Add(SeparatingLine)
        Controls.Add(txtName)
        Controls.Add(Label3)
        Controls.Add(chkEnabled)
        Controls.Add(txtPort)
        Controls.Add(Label2)
        Controls.Add(txtIP)
        Controls.Add(Label1)
        Controls.Add(BtnDown)
        Controls.Add(BtnUp)
        Controls.Add(btnDeleteAll)
        Controls.Add(BtnExport)
        Controls.Add(BtnImport)
        Controls.Add(btnEnableDisable)
        Controls.Add(BtnDeleteServer)
        Controls.Add(BtnEditServer)
        Controls.Add(BtnAddServer)
        Controls.Add(servers)
        KeyPreview = True
        Margin = New Padding(4, 3, 4, 3)
        MaximizeBox = False
        MinimizeBox = False
        MinimumSize = New Size(759, 501)
        Name = "ConfigureSysLogMirrorClients"
        Text = "Configure SysLog Mirror Clients"
        ContextMenuStrip1.ResumeLayout(False)
        ResumeLayout(False)
        PerformLayout()

    End Sub

    Friend WithEvents servers As ListView
    Friend WithEvents colServer As ColumnHeader
    Friend WithEvents colPort As ColumnHeader
    Friend WithEvents BtnAddServer As Button
    Friend WithEvents BtnEditServer As Button
    Friend WithEvents BtnDeleteServer As Button
    Friend WithEvents colEnabled As ColumnHeader
    Friend WithEvents ContextMenuStrip1 As ContextMenuStrip
    Friend WithEvents EnableDisableToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents btnEnableDisable As Button
    Friend WithEvents colName As ColumnHeader
    Friend WithEvents BtnExport As Button
    Friend WithEvents BtnImport As Button
    Friend WithEvents btnDeleteAll As Button
    Friend WithEvents BtnDown As Button
    Friend WithEvents BtnUp As Button
    Friend WithEvents txtName As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents chkEnabled As CheckBox
    Friend WithEvents txtPort As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents txtIP As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents SeparatingLine As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents BtnCancel As Button
End Class
