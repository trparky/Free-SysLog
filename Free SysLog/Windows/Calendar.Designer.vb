<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmCalendar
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
        btnOK = New Button()
        TableLayoutPanel1 = New TableLayoutPanel()
        btnCancel = New Button()
        DateRangeCalendar = New DateRangeCalendar()
        TableLayoutPanel1.SuspendLayout()
        SuspendLayout()
        ' 
        ' btnOK
        ' 
        btnOK.Location = New Point(4, 3)
        btnOK.Margin = New Padding(4, 3, 4, 3)
        btnOK.Name = "btnOK"
        btnOK.Size = New Size(109, 27)
        btnOK.TabIndex = 5
        btnOK.Text = "OK"
        btnOK.UseVisualStyleBackColor = True
        ' 
        ' TableLayoutPanel1
        ' 
        TableLayoutPanel1.ColumnCount = 2
        TableLayoutPanel1.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50F))
        TableLayoutPanel1.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50F))
        TableLayoutPanel1.Controls.Add(btnCancel, 1, 0)
        TableLayoutPanel1.Controls.Add(btnOK, 0, 0)
        TableLayoutPanel1.Location = New Point(14, 222)
        TableLayoutPanel1.Margin = New Padding(4, 3, 4, 3)
        TableLayoutPanel1.Name = "TableLayoutPanel1"
        TableLayoutPanel1.RowCount = 1
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 50F))
        TableLayoutPanel1.Size = New Size(235, 36)
        TableLayoutPanel1.TabIndex = 6
        ' 
        ' btnCancel
        ' 
        btnCancel.Location = New Point(121, 3)
        btnCancel.Margin = New Padding(4, 3, 4, 3)
        btnCancel.Name = "btnCancel"
        btnCancel.Size = New Size(110, 27)
        btnCancel.TabIndex = 6
        btnCancel.Text = "Cancel"
        btnCancel.UseVisualStyleBackColor = True
        ' 
        ' DateRangeCalendar
        ' 
        DateRangeCalendar.EndDate = New Date(2026, 10, 22, 0, 0, 0, 0)
        DateRangeCalendar.Location = New Point(14, 12)
        DateRangeCalendar.Margin = New Padding(4, 3, 4, 3)
        DateRangeCalendar.MaxDate = New Date(9998, 12, 31, 0, 0, 0, 0)
        DateRangeCalendar.MinDate = New Date(1753, 1, 1, 0, 0, 0, 0)
        DateRangeCalendar.Name = "DateRangeCalendar"
        DateRangeCalendar.Size = New Size(235, 204)
        DateRangeCalendar.StartDate = New Date(2026, 10, 22, 0, 0, 0, 0)
        DateRangeCalendar.TabIndex = 7
        ' 
        ' frmCalendar
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(255, 267)
        Controls.Add(TableLayoutPanel1)
        Controls.Add(DateRangeCalendar)
        FormBorderStyle = FormBorderStyle.FixedSingle
        Margin = New Padding(4, 3, 4, 3)
        MaximizeBox = False
        MinimizeBox = False
        Name = "frmCalendar"
        Text = "Calendar"
        TableLayoutPanel1.ResumeLayout(False)
        ResumeLayout(False)

    End Sub
    Friend WithEvents btnOK As Button
    Friend WithEvents TableLayoutPanel1 As TableLayoutPanel
    Friend WithEvents btnCancel As Button
    Friend WithEvents DateRangeCalendar As DateRangeCalendar
End Class
