<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class LogViewer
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
        components = New ComponentModel.Container()
        LogText = New TextBox()
        BtnClose = New Button()
        StatusStrip1 = New StatusStrip()
        LblLogDate = New ToolStripStatusLabel()
        LblSource = New ToolStripStatusLabel()
        lblAlertType = New ToolStripStatusLabel()
        lblAlertText = New Label()
        ChkShowRawLog = New CheckBox()
        TableLayoutPanel1 = New TableLayoutPanel()
        IconImageBox = New PictureBox()
        txtAlertText = New TextBox()
        ToolTip1 = New ToolTip(components)
        StatusStrip1.SuspendLayout()
        TableLayoutPanel1.SuspendLayout()
        CType(IconImageBox, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' LogText
        ' 
        LogText.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        LogText.BackColor = SystemColors.Window
        TableLayoutPanel1.SetColumnSpan(LogText, 2)
        LogText.Location = New Point(4, 3)
        LogText.Margin = New Padding(4, 3, 4, 3)
        LogText.Multiline = True
        LogText.Name = "LogText"
        LogText.ReadOnly = True
        LogText.Size = New Size(909, 84)
        LogText.TabIndex = 2
        ' 
        ' BtnClose
        ' 
        BtnClose.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        BtnClose.Location = New Point(844, 242)
        BtnClose.Margin = New Padding(4, 3, 4, 3)
        BtnClose.Name = "BtnClose"
        BtnClose.Size = New Size(88, 30)
        BtnClose.TabIndex = 0
        BtnClose.Text = "&Close"
        BtnClose.UseVisualStyleBackColor = True
        ' 
        ' StatusStrip1
        ' 
        StatusStrip1.Items.AddRange(New ToolStripItem() {LblLogDate, LblSource, lblAlertType})
        StatusStrip1.Location = New Point(0, 279)
        StatusStrip1.Name = "StatusStrip1"
        StatusStrip1.Padding = New Padding(1, 0, 16, 0)
        StatusStrip1.Size = New Size(945, 22)
        StatusStrip1.TabIndex = 4
        StatusStrip1.Text = "StatusStrip1"
        ' 
        ' LblLogDate
        ' 
        LblLogDate.Name = "LblLogDate"
        LblLogDate.Size = New Size(57, 17)
        LblLogDate.Text = "Log Date:"
        ' 
        ' LblSource
        ' 
        LblSource.Margin = New Padding(50, 3, 0, 2)
        LblSource.Name = "LblSource"
        LblSource.Size = New Size(104, 17)
        LblSource.Text = "Source IP Address:"
        ' 
        ' lblAlertType
        ' 
        lblAlertType.Margin = New Padding(50, 3, 0, 2)
        lblAlertType.Name = "lblAlertType"
        lblAlertType.Size = New Size(63, 17)
        lblAlertType.Text = "Alert Type:"
        ' 
        ' lblAlertText
        ' 
        lblAlertText.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left
        lblAlertText.AutoSize = True
        lblAlertText.Location = New Point(95, 90)
        lblAlertText.Margin = New Padding(4, 0, 4, 0)
        lblAlertText.Name = "lblAlertText"
        lblAlertText.Size = New Size(56, 21)
        lblAlertText.TabIndex = 6
        lblAlertText.Text = "Alert Text"
        lblAlertText.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' ChkShowRawLog
        ' 
        ChkShowRawLog.AutoSize = True
        ChkShowRawLog.Location = New Point(14, 8)
        ChkShowRawLog.Margin = New Padding(4, 3, 4, 3)
        ChkShowRawLog.Name = "ChkShowRawLog"
        ChkShowRawLog.Size = New Size(127, 19)
        ChkShowRawLog.TabIndex = 7
        ChkShowRawLog.Text = "Show Raw Log Text"
        ChkShowRawLog.UseVisualStyleBackColor = True
        ' 
        ' TableLayoutPanel1
        ' 
        TableLayoutPanel1.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        TableLayoutPanel1.ColumnCount = 2
        TableLayoutPanel1.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 91F))
        TableLayoutPanel1.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        TableLayoutPanel1.Controls.Add(LogText, 0, 0)
        TableLayoutPanel1.Controls.Add(lblAlertText, 1, 1)
        TableLayoutPanel1.Controls.Add(IconImageBox, 0, 2)
        TableLayoutPanel1.Controls.Add(txtAlertText, 1, 2)
        TableLayoutPanel1.Location = New Point(14, 35)
        TableLayoutPanel1.Margin = New Padding(4, 3, 4, 3)
        TableLayoutPanel1.Name = "TableLayoutPanel1"
        TableLayoutPanel1.RowCount = 3
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 50F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Absolute, 21F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 50F))
        TableLayoutPanel1.Size = New Size(917, 201)
        TableLayoutPanel1.TabIndex = 8
        ' 
        ' IconImageBox
        ' 
        IconImageBox.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        IconImageBox.Location = New Point(4, 114)
        IconImageBox.Margin = New Padding(4, 3, 4, 3)
        IconImageBox.Name = "IconImageBox"
        IconImageBox.Size = New Size(83, 84)
        IconImageBox.TabIndex = 8
        IconImageBox.TabStop = False
        ' 
        ' txtAlertText
        ' 
        txtAlertText.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        txtAlertText.BackColor = SystemColors.Window
        txtAlertText.Location = New Point(95, 114)
        txtAlertText.Margin = New Padding(4, 3, 4, 3)
        txtAlertText.Multiline = True
        txtAlertText.Name = "txtAlertText"
        txtAlertText.ReadOnly = True
        txtAlertText.Size = New Size(818, 84)
        txtAlertText.TabIndex = 7
        ' 
        ' LogViewer
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(945, 301)
        Controls.Add(TableLayoutPanel1)
        Controls.Add(ChkShowRawLog)
        Controls.Add(StatusStrip1)
        Controls.Add(BtnClose)
        KeyPreview = True
        Margin = New Padding(4, 3, 4, 3)
        MaximizeBox = False
        MinimizeBox = False
        MinimumSize = New Size(961, 340)
        Name = "LogViewer"
        Text = "Log Viewer"
        StatusStrip1.ResumeLayout(False)
        StatusStrip1.PerformLayout()
        TableLayoutPanel1.ResumeLayout(False)
        TableLayoutPanel1.PerformLayout()
        CType(IconImageBox, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()

    End Sub
    Friend WithEvents BtnClose As Button
    Friend WithEvents StatusStrip1 As StatusStrip
    Friend WithEvents LblLogDate As ToolStripStatusLabel
    Friend WithEvents LblSource As ToolStripStatusLabel
    Friend WithEvents lblAlertText As Label
    Friend WithEvents ChkShowRawLog As CheckBox
    Friend WithEvents TableLayoutPanel1 As TableLayoutPanel
    Friend WithEvents LogText As TextBox
    Friend WithEvents txtAlertText As TextBox
    Friend WithEvents IconImageBox As PictureBox
    Friend WithEvents lblAlertType As ToolStripStatusLabel
    Friend WithEvents ToolTip1 As ToolTip
End Class
