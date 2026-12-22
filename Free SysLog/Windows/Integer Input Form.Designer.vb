<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class IntegerInputForm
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
        lblSetting = New Label()
        TxtSetting = New TextBox()
        BtnUp = New Button()
        BtnDown = New Button()
        BtnSave = New Button()
        BtnCancel = New Button()
        SuspendLayout()
        ' 
        ' lblSetting
        ' 
        lblSetting.AutoSize = True
        lblSetting.Location = New Point(14, 10)
        lblSetting.Margin = New Padding(4, 0, 4, 0)
        lblSetting.Name = "lblSetting"
        lblSetting.Size = New Size(44, 15)
        lblSetting.TabIndex = 0
        lblSetting.Text = "Setting"
        ' 
        ' TxtSetting
        ' 
        TxtSetting.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        TxtSetting.Location = New Point(18, 30)
        TxtSetting.Margin = New Padding(4, 3, 4, 3)
        TxtSetting.Name = "TxtSetting"
        TxtSetting.Size = New Size(216, 23)
        TxtSetting.TabIndex = 1
        ' 
        ' BtnUp
        ' 
        BtnUp.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        BtnUp.Location = New Point(241, 10)
        BtnUp.Margin = New Padding(4, 3, 4, 3)
        BtnUp.Name = "BtnUp"
        BtnUp.Size = New Size(28, 27)
        BtnUp.TabIndex = 2
        BtnUp.Text = "▲"
        BtnUp.UseVisualStyleBackColor = True
        ' 
        ' BtnDown
        ' 
        BtnDown.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        BtnDown.Location = New Point(241, 37)
        BtnDown.Margin = New Padding(4, 3, 4, 3)
        BtnDown.Name = "BtnDown"
        BtnDown.Size = New Size(28, 27)
        BtnDown.TabIndex = 3
        BtnDown.Text = "▼"
        BtnDown.UseVisualStyleBackColor = True
        ' 
        ' BtnSave
        ' 
        BtnSave.Location = New Point(18, 60)
        BtnSave.Margin = New Padding(4, 3, 4, 3)
        BtnSave.Name = "BtnSave"
        BtnSave.Size = New Size(105, 27)
        BtnSave.TabIndex = 4
        BtnSave.Text = "Save"
        BtnSave.UseVisualStyleBackColor = True
        ' 
        ' BtnCancel
        ' 
        BtnCancel.Location = New Point(130, 60)
        BtnCancel.Margin = New Padding(4, 3, 4, 3)
        BtnCancel.Name = "BtnCancel"
        BtnCancel.Size = New Size(105, 27)
        BtnCancel.TabIndex = 5
        BtnCancel.Text = "Cancel"
        BtnCancel.UseVisualStyleBackColor = True
        ' 
        ' IntegerInputForm
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(284, 97)
        Controls.Add(BtnCancel)
        Controls.Add(BtnSave)
        Controls.Add(BtnDown)
        Controls.Add(BtnUp)
        Controls.Add(TxtSetting)
        Controls.Add(lblSetting)
        FormBorderStyle = FormBorderStyle.FixedSingle
        KeyPreview = True
        Margin = New Padding(4, 3, 4, 3)
        MaximizeBox = False
        MinimizeBox = False
        Name = "IntegerInputForm"
        Text = "Integer Input Form"
        ResumeLayout(False)
        PerformLayout()

    End Sub

    Friend WithEvents lblSetting As Label
    Friend WithEvents TxtSetting As TextBox
    Friend WithEvents BtnUp As Button
    Friend WithEvents BtnDown As Button
    Friend WithEvents BtnSave As Button
    Friend WithEvents BtnCancel As Button
End Class
