<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Hostnames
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
        ListHostnames = New ListView()
        colIP = New ColumnHeader()
        colHostname = New ColumnHeader()
        ipAddressLabel = New Label()
        BtnDelete = New Button()
        txtIP = New TextBox()
        txtHostname = New TextBox()
        hostnameLabel = New Label()
        BtnAddSave = New Button()
        BtnEdit = New Button()
        lblAddEditHostNameLabel = New Label()
        BtnDown = New Button()
        BtnUp = New Button()
        BtnImport = New Button()
        BtnExport = New Button()
        SeparatingLine = New Label()
        BtnCancel = New Button()
        SuspendLayout()
        ' 
        ' ListHostnames
        ' 
        ListHostnames.AllowDrop = True
        ListHostnames.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        ListHostnames.Columns.AddRange(New ColumnHeader() {colIP, colHostname})
        ListHostnames.FullRowSelect = True
        ListHostnames.Location = New Point(14, 14)
        ListHostnames.Margin = New Padding(4, 3, 4, 3)
        ListHostnames.Name = "ListHostnames"
        ListHostnames.Size = New Size(660, 220)
        ListHostnames.TabIndex = 0
        ListHostnames.UseCompatibleStateImageBehavior = False
        ListHostnames.View = View.Details
        ' 
        ' colIP
        ' 
        colIP.Text = "IP Address"
        colIP.Width = 180
        ' 
        ' colHostname
        ' 
        colHostname.Text = "Hostname"
        colHostname.Width = 360
        ' 
        ' ipAddressLabel
        ' 
        ipAddressLabel.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        ipAddressLabel.AutoSize = True
        ipAddressLabel.Location = New Point(14, 317)
        ipAddressLabel.Margin = New Padding(4, 0, 4, 0)
        ipAddressLabel.Name = "ipAddressLabel"
        ipAddressLabel.Size = New Size(62, 15)
        ipAddressLabel.TabIndex = 1
        ipAddressLabel.Text = "IP Address"
        ' 
        ' BtnDelete
        ' 
        BtnDelete.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        BtnDelete.Enabled = False
        BtnDelete.Location = New Point(14, 241)
        BtnDelete.Margin = New Padding(4, 3, 4, 3)
        BtnDelete.Name = "BtnDelete"
        BtnDelete.Size = New Size(88, 27)
        BtnDelete.TabIndex = 2
        BtnDelete.Text = "Delete"
        BtnDelete.UseVisualStyleBackColor = True
        ' 
        ' txtIP
        ' 
        txtIP.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        txtIP.Location = New Point(89, 314)
        txtIP.Margin = New Padding(4, 3, 4, 3)
        txtIP.Name = "txtIP"
        txtIP.Size = New Size(613, 23)
        txtIP.TabIndex = 3
        ' 
        ' txtHostname
        ' 
        txtHostname.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        txtHostname.Location = New Point(89, 344)
        txtHostname.Margin = New Padding(4, 3, 4, 3)
        txtHostname.Name = "txtHostname"
        txtHostname.Size = New Size(613, 23)
        txtHostname.TabIndex = 4
        ' 
        ' hostnameLabel
        ' 
        hostnameLabel.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        hostnameLabel.AutoSize = True
        hostnameLabel.Location = New Point(14, 347)
        hostnameLabel.Margin = New Padding(4, 0, 4, 0)
        hostnameLabel.Name = "hostnameLabel"
        hostnameLabel.Size = New Size(62, 15)
        hostnameLabel.TabIndex = 5
        hostnameLabel.Text = "Hostname"
        ' 
        ' BtnAddSave
        ' 
        BtnAddSave.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        BtnAddSave.Location = New Point(18, 376)
        BtnAddSave.Margin = New Padding(4, 3, 4, 3)
        BtnAddSave.Name = "BtnAddSave"
        BtnAddSave.Size = New Size(88, 27)
        BtnAddSave.TabIndex = 6
        BtnAddSave.Text = "Add"
        BtnAddSave.UseVisualStyleBackColor = True
        ' 
        ' BtnEdit
        ' 
        BtnEdit.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        BtnEdit.Enabled = False
        BtnEdit.Location = New Point(108, 241)
        BtnEdit.Margin = New Padding(4, 3, 4, 3)
        BtnEdit.Name = "BtnEdit"
        BtnEdit.Size = New Size(88, 27)
        BtnEdit.TabIndex = 7
        BtnEdit.Text = "Edit"
        BtnEdit.UseVisualStyleBackColor = True
        ' 
        ' lblAddEditHostNameLabel
        ' 
        lblAddEditHostNameLabel.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        lblAddEditHostNameLabel.AutoSize = True
        lblAddEditHostNameLabel.Location = New Point(14, 290)
        lblAddEditHostNameLabel.Margin = New Padding(4, 0, 4, 0)
        lblAddEditHostNameLabel.Name = "lblAddEditHostNameLabel"
        lblAddEditHostNameLabel.Size = New Size(159, 15)
        lblAddEditHostNameLabel.TabIndex = 8
        lblAddEditHostNameLabel.Text = "Add New Custom Hostname"
        ' 
        ' BtnDown
        ' 
        BtnDown.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        BtnDown.Location = New Point(681, 208)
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
        BtnUp.Location = New Point(681, 14)
        BtnUp.Margin = New Padding(4, 3, 4, 3)
        BtnUp.Name = "BtnUp"
        BtnUp.Size = New Size(28, 27)
        BtnUp.TabIndex = 20
        BtnUp.Text = "▲"
        BtnUp.UseVisualStyleBackColor = True
        ' 
        ' BtnImport
        ' 
        BtnImport.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        BtnImport.Location = New Point(622, 241)
        BtnImport.Margin = New Padding(4, 3, 4, 3)
        BtnImport.Name = "BtnImport"
        BtnImport.Size = New Size(88, 27)
        BtnImport.TabIndex = 22
        BtnImport.Text = "Import"
        BtnImport.UseVisualStyleBackColor = True
        ' 
        ' BtnExport
        ' 
        BtnExport.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        BtnExport.Location = New Point(527, 241)
        BtnExport.Margin = New Padding(4, 3, 4, 3)
        BtnExport.Name = "BtnExport"
        BtnExport.Size = New Size(88, 27)
        BtnExport.TabIndex = 23
        BtnExport.Text = "Export"
        BtnExport.UseVisualStyleBackColor = True
        ' 
        ' SeparatingLine
        ' 
        SeparatingLine.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        SeparatingLine.BackColor = Color.Black
        SeparatingLine.Location = New Point(-1, 277)
        SeparatingLine.Margin = New Padding(4, 0, 4, 0)
        SeparatingLine.Name = "SeparatingLine"
        SeparatingLine.Size = New Size(721, 1)
        SeparatingLine.TabIndex = 24
        ' 
        ' BtnCancel
        ' 
        BtnCancel.Location = New Point(112, 376)
        BtnCancel.Margin = New Padding(4, 3, 4, 3)
        BtnCancel.Name = "BtnCancel"
        BtnCancel.Size = New Size(88, 27)
        BtnCancel.TabIndex = 25
        BtnCancel.Text = "Cancel"
        BtnCancel.UseVisualStyleBackColor = True
        BtnCancel.Visible = False
        ' 
        ' Hostnames
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(716, 411)
        Controls.Add(BtnCancel)
        Controls.Add(SeparatingLine)
        Controls.Add(BtnExport)
        Controls.Add(BtnImport)
        Controls.Add(BtnDown)
        Controls.Add(BtnUp)
        Controls.Add(lblAddEditHostNameLabel)
        Controls.Add(BtnEdit)
        Controls.Add(BtnAddSave)
        Controls.Add(hostnameLabel)
        Controls.Add(txtHostname)
        Controls.Add(txtIP)
        Controls.Add(BtnDelete)
        Controls.Add(ipAddressLabel)
        Controls.Add(ListHostnames)
        KeyPreview = True
        Margin = New Padding(4, 3, 4, 3)
        MaximizeBox = False
        MinimizeBox = False
        MinimumSize = New Size(732, 450)
        Name = "Hostnames"
        Text = "Configure Custom Hostnames"
        ResumeLayout(False)
        PerformLayout()

    End Sub

    Friend WithEvents ListHostnames As ListView
    Friend WithEvents colIP As ColumnHeader
    Friend WithEvents colHostname As ColumnHeader
    Friend WithEvents ipAddressLabel As Label
    Friend WithEvents BtnDelete As Button
    Friend WithEvents txtIP As TextBox
    Friend WithEvents txtHostname As TextBox
    Friend WithEvents hostnameLabel As Label
    Friend WithEvents BtnAddSave As Button
    Friend WithEvents BtnEdit As Button
    Friend WithEvents lblAddEditHostNameLabel As Label
    Friend WithEvents BtnDown As Button
    Friend WithEvents BtnUp As Button
    Friend WithEvents BtnImport As Button
    Friend WithEvents BtnExport As Button
    Friend WithEvents SeparatingLine As Label
    Friend WithEvents BtnCancel As Button
End Class
