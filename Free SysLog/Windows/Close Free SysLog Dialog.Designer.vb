<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class CloseFreeSysLogDialog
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
        Panel1 = New Panel()
        Label1 = New Label()
        PictureBox1 = New PictureBox()
        BtnNo = New Button()
        BtnYes = New Button()
        BtnMinimize = New Button()
        ToolTip = New ToolTip(components)
        ChkConfirmClose = New CheckBox()
        Panel1.SuspendLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.White
        Panel1.Controls.Add(Label1)
        Panel1.Controls.Add(PictureBox1)
        Panel1.Location = New Point(0, 0)
        Panel1.Margin = New Padding(4, 3, 4, 3)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(418, 67)
        Panel1.TabIndex = 2
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(58, 16)
        Label1.Margin = New Padding(4, 0, 4, 0)
        Label1.Name = "Label1"
        Label1.Size = New Size(239, 15)
        Label1.TabIndex = 3
        Label1.Text = "Are you sure you want to close Free SysLog?"
        ' 
        ' PictureBox1
        ' 
        PictureBox1.Location = New Point(14, 16)
        PictureBox1.Margin = New Padding(4, 3, 4, 3)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(37, 37)
        PictureBox1.TabIndex = 2
        PictureBox1.TabStop = False
        ' 
        ' BtnNo
        ' 
        BtnNo.Location = New Point(220, 74)
        BtnNo.Margin = New Padding(4, 3, 4, 3)
        BtnNo.Name = "BtnNo"
        BtnNo.Size = New Size(88, 27)
        BtnNo.TabIndex = 1
        BtnNo.Text = "&No"
        ToolTip.SetToolTip(BtnNo, "Can be activated by pressing the N key.")
        BtnNo.UseVisualStyleBackColor = True
        ' 
        ' BtnYes
        ' 
        BtnYes.Location = New Point(126, 74)
        BtnYes.Margin = New Padding(4, 3, 4, 3)
        BtnYes.Name = "BtnYes"
        BtnYes.Size = New Size(88, 27)
        BtnYes.TabIndex = 0
        BtnYes.Text = "&Yes"
        ToolTip.SetToolTip(BtnYes, "Can be activated by pressing the Y key.")
        BtnYes.UseVisualStyleBackColor = True
        ' 
        ' BtnMinimize
        ' 
        BtnMinimize.Location = New Point(316, 74)
        BtnMinimize.Margin = New Padding(4, 3, 4, 3)
        BtnMinimize.Name = "BtnMinimize"
        BtnMinimize.Size = New Size(88, 27)
        BtnMinimize.TabIndex = 2
        BtnMinimize.Text = "&Minimize"
        ToolTip.SetToolTip(BtnMinimize, "Can be activated by pressing the M key.")
        BtnMinimize.UseVisualStyleBackColor = True
        ' 
        ' ChkConfirmClose
        ' 
        ChkConfirmClose.AutoSize = True
        ChkConfirmClose.Location = New Point(14, 78)
        ChkConfirmClose.Margin = New Padding(4, 3, 4, 3)
        ChkConfirmClose.Name = "ChkConfirmClose"
        ChkConfirmClose.Size = New Size(107, 19)
        ChkConfirmClose.TabIndex = 3
        ChkConfirmClose.Text = "Confirm Close?"
        ChkConfirmClose.UseVisualStyleBackColor = True
        ' 
        ' CloseFreeSysLogDialog
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(413, 107)
        Controls.Add(ChkConfirmClose)
        Controls.Add(BtnMinimize)
        Controls.Add(BtnYes)
        Controls.Add(BtnNo)
        Controls.Add(Panel1)
        FormBorderStyle = FormBorderStyle.FixedDialog
        KeyPreview = True
        Margin = New Padding(4, 3, 4, 3)
        MaximizeBox = False
        MinimizeBox = False
        Name = "CloseFreeSysLogDialog"
        Text = "Close Free SysLog?"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()

    End Sub
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Label1 As Label
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents BtnNo As Button
    Friend WithEvents BtnYes As Button
    Friend WithEvents BtnMinimize As Button
    Friend WithEvents ToolTip As ToolTip
    Friend WithEvents ChkConfirmClose As CheckBox
End Class
