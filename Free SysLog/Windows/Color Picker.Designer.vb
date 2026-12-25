<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Color_Picker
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
        ColorWheel1 = New Cyotek.Windows.Forms.ColorWheel()
        ColorGrid1 = New Cyotek.Windows.Forms.ColorGrid()
        ColorEditor1 = New Cyotek.Windows.Forms.ColorEditor()
        lblColorShower = New Label()
        btnChooseColor = New Button()
        btnSaveColorToCustomColors = New Button()
        btnClearCustomColors = New Button()
        SuspendLayout()
        ' 
        ' ColorWheel1
        ' 
        ColorWheel1.Alpha = 1R
        ColorWheel1.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        ColorWheel1.Color = Color.FromArgb(CByte(0), CByte(0), CByte(0))
        ColorWheel1.Location = New Point(550, 14)
        ColorWheel1.Margin = New Padding(4, 3, 4, 3)
        ColorWheel1.Name = "ColorWheel1"
        ColorWheel1.Size = New Size(279, 300)
        ColorWheel1.TabIndex = 0
        ' 
        ' ColorGrid1
        ' 
        ColorGrid1.Location = New Point(14, 14)
        ColorGrid1.Margin = New Padding(4, 3, 4, 3)
        ColorGrid1.Name = "ColorGrid1"
        ColorGrid1.Padding = New Padding(6, 6, 6, 6)
        ColorGrid1.Size = New Size(249, 167)
        ColorGrid1.TabIndex = 1
        ' 
        ' ColorEditor1
        ' 
        ColorEditor1.Location = New Point(309, 14)
        ColorEditor1.Margin = New Padding(5, 3, 5, 3)
        ColorEditor1.Name = "ColorEditor1"
        ColorEditor1.Size = New Size(233, 300)
        ColorEditor1.TabIndex = 2
        ' 
        ' lblColorShower
        ' 
        lblColorShower.Location = New Point(14, 220)
        lblColorShower.Margin = New Padding(4, 0, 4, 0)
        lblColorShower.Name = "lblColorShower"
        lblColorShower.Size = New Size(288, 69)
        lblColorShower.TabIndex = 3
        ' 
        ' btnChooseColor
        ' 
        btnChooseColor.Location = New Point(14, 293)
        btnChooseColor.Margin = New Padding(4, 3, 4, 3)
        btnChooseColor.Name = "btnChooseColor"
        btnChooseColor.Size = New Size(136, 27)
        btnChooseColor.TabIndex = 4
        btnChooseColor.Text = "Choose Color"
        btnChooseColor.UseVisualStyleBackColor = True
        ' 
        ' btnSaveColorToCustomColors
        ' 
        btnSaveColorToCustomColors.Location = New Point(158, 293)
        btnSaveColorToCustomColors.Margin = New Padding(4, 3, 4, 3)
        btnSaveColorToCustomColors.Name = "btnSaveColorToCustomColors"
        btnSaveColorToCustomColors.Size = New Size(167, 27)
        btnSaveColorToCustomColors.TabIndex = 5
        btnSaveColorToCustomColors.Text = "Add to Custom Colors"
        btnSaveColorToCustomColors.UseVisualStyleBackColor = True
        ' 
        ' btnClearCustomColors
        ' 
        btnClearCustomColors.Location = New Point(331, 293)
        btnClearCustomColors.Margin = New Padding(4, 3, 4, 3)
        btnClearCustomColors.Name = "btnClearCustomColors"
        btnClearCustomColors.Size = New Size(173, 27)
        btnClearCustomColors.TabIndex = 6
        btnClearCustomColors.Text = "Clear Custom Colors"
        btnClearCustomColors.UseVisualStyleBackColor = True
        ' 
        ' Color_Picker
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(836, 331)
        Controls.Add(btnClearCustomColors)
        Controls.Add(btnSaveColorToCustomColors)
        Controls.Add(btnChooseColor)
        Controls.Add(lblColorShower)
        Controls.Add(ColorEditor1)
        Controls.Add(ColorGrid1)
        Controls.Add(ColorWheel1)
        KeyPreview = True
        Margin = New Padding(4, 3, 4, 3)
        MaximizeBox = False
        MinimizeBox = False
        MinimumSize = New Size(852, 370)
        Name = "Color_Picker"
        Text = "Color Picker"
        ResumeLayout(False)
        PerformLayout()

    End Sub

    Friend WithEvents ColorWheel1 As Cyotek.Windows.Forms.ColorWheel
    Friend WithEvents ColorGrid1 As Cyotek.Windows.Forms.ColorGrid
    Friend WithEvents ColorEditor1 As Cyotek.Windows.Forms.ColorEditor
    Friend WithEvents lblColorShower As Label
    Friend WithEvents btnChooseColor As Button
    Friend WithEvents btnSaveColorToCustomColors As Button
    Friend WithEvents btnClearCustomColors As Button
End Class
