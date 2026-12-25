<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class DateFormatChooser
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(DateFormatChooser))
        DateFormat1 = New RadioButton()
        DateFormat2 = New RadioButton()
        DateFormat3 = New RadioButton()
        TxtCustom = New TextBox()
        lblCustom = New Label()
        lblExplain = New Label()
        lblCustomDateOutput = New Label()
        BtnSave = New Button()
        Label1 = New Label()
        SuspendLayout()
        ' 
        ' DateFormat1
        ' 
        DateFormat1.AutoSize = True
        DateFormat1.Location = New Point(14, 58)
        DateFormat1.Margin = New Padding(4, 3, 4, 3)
        DateFormat1.Name = "DateFormat1"
        DateFormat1.Size = New Size(97, 19)
        DateFormat1.TabIndex = 0
        DateFormat1.TabStop = True
        DateFormat1.Text = "RadioButton1"
        DateFormat1.UseVisualStyleBackColor = True
        ' 
        ' DateFormat2
        ' 
        DateFormat2.AutoSize = True
        DateFormat2.Location = New Point(14, 84)
        DateFormat2.Margin = New Padding(4, 3, 4, 3)
        DateFormat2.Name = "DateFormat2"
        DateFormat2.Size = New Size(97, 19)
        DateFormat2.TabIndex = 1
        DateFormat2.TabStop = True
        DateFormat2.Text = "RadioButton1"
        DateFormat2.UseVisualStyleBackColor = True
        ' 
        ' DateFormat3
        ' 
        DateFormat3.AutoSize = True
        DateFormat3.Location = New Point(14, 111)
        DateFormat3.Margin = New Padding(4, 3, 4, 3)
        DateFormat3.Name = "DateFormat3"
        DateFormat3.Size = New Size(108, 19)
        DateFormat3.TabIndex = 2
        DateFormat3.TabStop = True
        DateFormat3.Text = "Custom Format"
        DateFormat3.UseVisualStyleBackColor = True
        ' 
        ' TxtCustom
        ' 
        TxtCustom.Enabled = False
        TxtCustom.Location = New Point(107, 137)
        TxtCustom.Margin = New Padding(4, 3, 4, 3)
        TxtCustom.Name = "TxtCustom"
        TxtCustom.Size = New Size(195, 23)
        TxtCustom.TabIndex = 3
        TxtCustom.Text = "MM-dd-yyyy"
        ' 
        ' lblCustom
        ' 
        lblCustom.AutoSize = True
        lblCustom.Location = New Point(10, 141)
        lblCustom.Margin = New Padding(4, 0, 4, 0)
        lblCustom.Name = "lblCustom"
        lblCustom.Size = New Size(90, 15)
        lblCustom.TabIndex = 4
        lblCustom.Text = "Custom Format"
        ' 
        ' lblExplain
        ' 
        lblExplain.AutoSize = True
        lblExplain.Location = New Point(10, 171)
        lblExplain.Margin = New Padding(4, 0, 4, 0)
        lblExplain.Name = "lblExplain"
        lblExplain.Size = New Size(345, 240)
        lblExplain.TabIndex = 5
        lblExplain.Text = resources.GetString("lblExplain.Text")
        ' 
        ' lblCustomDateOutput
        ' 
        lblCustomDateOutput.AutoSize = True
        lblCustomDateOutput.Location = New Point(310, 141)
        lblCustomDateOutput.Margin = New Padding(4, 0, 4, 0)
        lblCustomDateOutput.Name = "lblCustomDateOutput"
        lblCustomDateOutput.Size = New Size(41, 15)
        lblCustomDateOutput.TabIndex = 6
        lblCustomDateOutput.Text = "Label1"
        ' 
        ' BtnSave
        ' 
        BtnSave.Location = New Point(216, 171)
        BtnSave.Margin = New Padding(4, 3, 4, 3)
        BtnSave.Name = "BtnSave"
        BtnSave.Size = New Size(88, 27)
        BtnSave.TabIndex = 7
        BtnSave.Text = "Save"
        BtnSave.UseVisualStyleBackColor = True
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(14, 10)
        Label1.Margin = New Padding(4, 0, 4, 0)
        Label1.Name = "Label1"
        Label1.Size = New Size(491, 30)
        Label1.TabIndex = 8
        Label1.Text = "Be very careful using this tool." & vbCrLf & "This is an advanced tool and preference for those who known how to construct date strings."
        ' 
        ' DateFormatChooser
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(552, 422)
        Controls.Add(Label1)
        Controls.Add(BtnSave)
        Controls.Add(lblCustomDateOutput)
        Controls.Add(lblExplain)
        Controls.Add(lblCustom)
        Controls.Add(TxtCustom)
        Controls.Add(DateFormat3)
        Controls.Add(DateFormat2)
        Controls.Add(DateFormat1)
        FormBorderStyle = FormBorderStyle.FixedSingle
        Margin = New Padding(4, 3, 4, 3)
        MaximizeBox = False
        MinimizeBox = False
        Name = "DateFormatChooser"
        Text = "Backup File Name Date Format Chooser"
        ResumeLayout(False)
        PerformLayout()

    End Sub

    Friend WithEvents DateFormat1 As RadioButton
    Friend WithEvents DateFormat2 As RadioButton
    Friend WithEvents DateFormat3 As RadioButton
    Friend WithEvents TxtCustom As TextBox
    Friend WithEvents lblCustom As Label
    Friend WithEvents lblExplain As Label
    Friend WithEvents lblCustomDateOutput As Label
    Friend WithEvents BtnSave As Button
    Friend WithEvents Label1 As Label
End Class
