<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ClearLogsOlderThan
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
        LblLogCount = New Label()
        DateTimePicker = New DateTimePicker()
        LblOlderThan = New Label()
        BtnClearLogs = New Button()
        SuspendLayout()
        ' 
        ' LblLogCount
        ' 
        LblLogCount.AutoSize = True
        LblLogCount.Location = New Point(14, 10)
        LblLogCount.Margin = New Padding(4, 0, 4, 0)
        LblLogCount.Name = "LblLogCount"
        LblLogCount.Size = New Size(138, 15)
        LblLogCount.TabIndex = 0
        LblLogCount.Text = "Number of Log Entries: 0"
        ' 
        ' DateTimePicker
        ' 
        DateTimePicker.Location = New Point(156, 32)
        DateTimePicker.Margin = New Padding(4, 3, 4, 3)
        DateTimePicker.Name = "DateTimePicker"
        DateTimePicker.Size = New Size(233, 23)
        DateTimePicker.TabIndex = 1
        ' 
        ' LblOlderThan
        ' 
        LblOlderThan.AutoSize = True
        LblOlderThan.Location = New Point(14, 39)
        LblOlderThan.Margin = New Padding(4, 0, 4, 0)
        LblOlderThan.Name = "LblOlderThan"
        LblOlderThan.Size = New Size(128, 15)
        LblOlderThan.TabIndex = 2
        LblOlderThan.Text = "Clear Logs older than..."
        ' 
        ' BtnClearLogs
        ' 
        BtnClearLogs.Enabled = False
        BtnClearLogs.Location = New Point(14, 62)
        BtnClearLogs.Margin = New Padding(4, 3, 4, 3)
        BtnClearLogs.Name = "BtnClearLogs"
        BtnClearLogs.Size = New Size(376, 27)
        BtnClearLogs.TabIndex = 3
        BtnClearLogs.Text = "Clear Logs"
        BtnClearLogs.UseVisualStyleBackColor = True
        ' 
        ' ClearLogsOlderThan
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(401, 102)
        Controls.Add(BtnClearLogs)
        Controls.Add(LblOlderThan)
        Controls.Add(DateTimePicker)
        Controls.Add(LblLogCount)
        FormBorderStyle = FormBorderStyle.FixedSingle
        KeyPreview = True
        Margin = New Padding(4, 3, 4, 3)
        MaximizeBox = False
        MinimizeBox = False
        Name = "ClearLogsOlderThan"
        Text = "Clear logs older than..."
        ResumeLayout(False)
        PerformLayout()

    End Sub

    Friend WithEvents LblLogCount As Label
    Friend WithEvents DateTimePicker As DateTimePicker
    Friend WithEvents LblOlderThan As Label
    Friend WithEvents BtnClearLogs As Button
End Class
