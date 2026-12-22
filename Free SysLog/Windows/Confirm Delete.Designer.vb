<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Confirm_Delete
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
        lblMainLabel = New Label()
        IconPictureBox = New PictureBox()
        TableLayoutPanel1 = New TableLayoutPanel()
        BtnYesDeleteYesBackup = New Button()
        BtnDontDelete = New Button()
        BtnYesDeleteNoBackup = New Button()
        CType(IconPictureBox, ComponentModel.ISupportInitialize).BeginInit()
        TableLayoutPanel1.SuspendLayout()
        SuspendLayout()
        ' 
        ' lblMainLabel
        ' 
        lblMainLabel.AutoSize = True
        lblMainLabel.Location = New Point(58, 14)
        lblMainLabel.Margin = New Padding(4, 0, 4, 0)
        lblMainLabel.Name = "lblMainLabel"
        lblMainLabel.Size = New Size(87, 15)
        lblMainLabel.TabIndex = 0
        lblMainLabel.Text = "Fill In Text Here"
        ' 
        ' IconPictureBox
        ' 
        IconPictureBox.Location = New Point(14, 14)
        IconPictureBox.Margin = New Padding(4, 3, 4, 3)
        IconPictureBox.Name = "IconPictureBox"
        IconPictureBox.Size = New Size(37, 37)
        IconPictureBox.TabIndex = 25
        IconPictureBox.TabStop = False
        ' 
        ' TableLayoutPanel1
        ' 
        TableLayoutPanel1.ColumnCount = 3
        TableLayoutPanel1.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 33.33333F))
        TableLayoutPanel1.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 33.33333F))
        TableLayoutPanel1.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 33.33333F))
        TableLayoutPanel1.Controls.Add(BtnYesDeleteYesBackup, 1, 0)
        TableLayoutPanel1.Controls.Add(BtnDontDelete, 0, 0)
        TableLayoutPanel1.Controls.Add(BtnYesDeleteNoBackup, 2, 0)
        TableLayoutPanel1.Location = New Point(14, 58)
        TableLayoutPanel1.Margin = New Padding(4, 3, 4, 3)
        TableLayoutPanel1.Name = "TableLayoutPanel1"
        TableLayoutPanel1.RowCount = 1
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        TableLayoutPanel1.Size = New Size(505, 33)
        TableLayoutPanel1.TabIndex = 29
        ' 
        ' BtnYesDeleteYesBackup
        ' 
        BtnYesDeleteYesBackup.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        BtnYesDeleteYesBackup.Location = New Point(172, 3)
        BtnYesDeleteYesBackup.Margin = New Padding(4, 3, 4, 3)
        BtnYesDeleteYesBackup.Name = "BtnYesDeleteYesBackup"
        BtnYesDeleteYesBackup.Size = New Size(160, 27)
        BtnYesDeleteYesBackup.TabIndex = 29
        BtnYesDeleteYesBackup.Text = "&Yes, With Backup"
        BtnYesDeleteYesBackup.UseVisualStyleBackColor = True
        ' 
        ' BtnDontDelete
        ' 
        BtnDontDelete.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        BtnDontDelete.Location = New Point(4, 3)
        BtnDontDelete.Margin = New Padding(4, 3, 4, 3)
        BtnDontDelete.Name = "BtnDontDelete"
        BtnDontDelete.Size = New Size(160, 27)
        BtnDontDelete.TabIndex = 30
        BtnDontDelete.Text = "&Don't Delete"
        BtnDontDelete.UseVisualStyleBackColor = True
        ' 
        ' BtnYesDeleteNoBackup
        ' 
        BtnYesDeleteNoBackup.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        BtnYesDeleteNoBackup.Location = New Point(340, 3)
        BtnYesDeleteNoBackup.Margin = New Padding(4, 3, 4, 3)
        BtnYesDeleteNoBackup.Name = "BtnYesDeleteNoBackup"
        BtnYesDeleteNoBackup.Size = New Size(161, 27)
        BtnYesDeleteNoBackup.TabIndex = 27
        BtnYesDeleteNoBackup.Text = "Yes, With &No Backup"
        BtnYesDeleteNoBackup.UseVisualStyleBackColor = True
        ' 
        ' Confirm_Delete
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(532, 104)
        Controls.Add(TableLayoutPanel1)
        Controls.Add(IconPictureBox)
        Controls.Add(lblMainLabel)
        FormBorderStyle = FormBorderStyle.FixedSingle
        Margin = New Padding(4, 3, 4, 3)
        MaximizeBox = False
        MinimizeBox = False
        Name = "Confirm_Delete"
        Text = "Confirm Deletion of Logs?"
        CType(IconPictureBox, ComponentModel.ISupportInitialize).EndInit()
        TableLayoutPanel1.ResumeLayout(False)
        ResumeLayout(False)
        PerformLayout()

    End Sub

    Friend WithEvents lblMainLabel As Label
    Friend WithEvents IconPictureBox As PictureBox
    Friend WithEvents TableLayoutPanel1 As TableLayoutPanel
    Friend WithEvents BtnDontDelete As Button
    Friend WithEvents BtnYesDeleteYesBackup As Button
    Friend WithEvents BtnYesDeleteNoBackup As Button
End Class
