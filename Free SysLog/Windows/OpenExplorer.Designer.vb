<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class OpenExplorer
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
        ChkAskEveryTime = New CheckBox()
        BtnYes = New Button()
        BtnNo = New Button()
        Panel1 = New Panel()
        Label1 = New Label()
        PictureBox1 = New PictureBox()
        Panel1.SuspendLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' ChkAskEveryTime
        ' 
        ChkAskEveryTime.AutoSize = True
        ChkAskEveryTime.Location = New Point(14, 93)
        ChkAskEveryTime.Margin = New Padding(4, 3, 4, 3)
        ChkAskEveryTime.Name = "ChkAskEveryTime"
        ChkAskEveryTime.Size = New Size(111, 19)
        ChkAskEveryTime.TabIndex = 2
        ChkAskEveryTime.Text = "Ask Every Time?"
        ChkAskEveryTime.UseVisualStyleBackColor = True
        ' 
        ' BtnYes
        ' 
        BtnYes.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        BtnYes.Location = New Point(270, 87)
        BtnYes.Margin = New Padding(4, 3, 4, 3)
        BtnYes.Name = "BtnYes"
        BtnYes.Size = New Size(88, 27)
        BtnYes.TabIndex = 0
        BtnYes.Text = "&Yes"
        BtnYes.UseVisualStyleBackColor = True
        ' 
        ' BtnNo
        ' 
        BtnNo.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        BtnNo.Location = New Point(364, 87)
        BtnNo.Margin = New Padding(4, 3, 4, 3)
        BtnNo.Name = "BtnNo"
        BtnNo.Size = New Size(88, 27)
        BtnNo.TabIndex = 1
        BtnNo.Text = "&No"
        BtnNo.UseVisualStyleBackColor = True
        ' 
        ' Panel1
        ' 
        Panel1.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        Panel1.BackColor = Color.White
        Panel1.Controls.Add(Label1)
        Panel1.Controls.Add(PictureBox1)
        Panel1.Location = New Point(0, 0)
        Panel1.Margin = New Padding(4, 3, 4, 3)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(467, 80)
        Panel1.TabIndex = 7
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(58, 16)
        Label1.Margin = New Padding(4, 0, 4, 0)
        Label1.Name = "Label1"
        Label1.Size = New Size(353, 45)
        Label1.TabIndex = 3
        Label1.Text = "Data exported successfully to ""{0}""." & vbCrLf & vbCrLf & "Do you want to open Windows Explorer to the location of the file?"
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
        ' OpenExplorer
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(465, 121)
        Controls.Add(ChkAskEveryTime)
        Controls.Add(BtnYes)
        Controls.Add(BtnNo)
        Controls.Add(Panel1)
        FormBorderStyle = FormBorderStyle.FixedDialog
        Margin = New Padding(4, 3, 4, 3)
        MaximizeBox = False
        MinimizeBox = False
        Name = "OpenExplorer"
        Text = "Open Windows Explorer?"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()

    End Sub

    Friend WithEvents ChkAskEveryTime As CheckBox
    Friend WithEvents BtnYes As Button
    Friend WithEvents BtnNo As Button
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Label1 As Label
    Friend WithEvents PictureBox1 As PictureBox
End Class
