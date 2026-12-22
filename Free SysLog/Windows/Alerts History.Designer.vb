<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Alerts_History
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
        AlertHistoryList = New DataGridView()
        colTime = New DataGridViewTextBoxColumn()
        colAlertType = New DataGridViewTextBoxColumn()
        colAlert = New DataGridViewTextBoxColumn()
        colFileName = New DataGridViewTextBoxColumn()
        BtnRefresh = New Button()
        StatusStrip1 = New StatusStrip()
        lblNumberOfAlerts = New ToolStripStatusLabel()
        lblTimeTakenToLoadData = New ToolStripStatusLabel()
        chkShowAlertsFromAllFiles = New CheckBox()
        chkAlertTextColumnAutoFill = New CheckBox()
        chkIncludeHiddenFiles = New CheckBox()
        txtSearchTerms = New TextBox()
        btnSearch = New Button()
        CType(AlertHistoryList, ComponentModel.ISupportInitialize).BeginInit()
        StatusStrip1.SuspendLayout()
        SuspendLayout()
        ' 
        ' AlertHistoryList
        ' 
        AlertHistoryList.AllowUserToAddRows = False
        AlertHistoryList.AllowUserToOrderColumns = True
        AlertHistoryList.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        AlertHistoryList.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        AlertHistoryList.Columns.AddRange(New DataGridViewColumn() {colTime, colAlertType, colAlert, colFileName})
        AlertHistoryList.Location = New Point(14, 14)
        AlertHistoryList.Margin = New Padding(4, 3, 4, 3)
        AlertHistoryList.Name = "AlertHistoryList"
        AlertHistoryList.ReadOnly = True
        AlertHistoryList.RowHeadersVisible = False
        AlertHistoryList.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        AlertHistoryList.Size = New Size(1432, 440)
        AlertHistoryList.TabIndex = 0
        ' 
        ' colTime
        ' 
        colTime.HeaderText = "Time"
        colTime.Name = "colTime"
        colTime.ReadOnly = True
        ' 
        ' colAlertType
        ' 
        colAlertType.HeaderText = "Type"
        colAlertType.Name = "colAlertType"
        colAlertType.ReadOnly = True
        ' 
        ' colAlert
        ' 
        colAlert.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        colAlert.HeaderText = "Alert Text"
        colAlert.Name = "colAlert"
        colAlert.ReadOnly = True
        ' 
        ' colFileName
        ' 
        colFileName.HeaderText = "File Name"
        colFileName.Name = "colFileName"
        colFileName.ReadOnly = True
        colFileName.Visible = False
        ' 
        ' BtnRefresh
        ' 
        BtnRefresh.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        BtnRefresh.Location = New Point(1329, 464)
        BtnRefresh.Margin = New Padding(4, 3, 4, 3)
        BtnRefresh.Name = "BtnRefresh"
        BtnRefresh.Size = New Size(117, 27)
        BtnRefresh.TabIndex = 1
        BtnRefresh.Text = "&Refresh (F5)"
        BtnRefresh.UseVisualStyleBackColor = True
        ' 
        ' StatusStrip1
        ' 
        StatusStrip1.Items.AddRange(New ToolStripItem() {lblNumberOfAlerts, lblTimeTakenToLoadData})
        StatusStrip1.Location = New Point(0, 497)
        StatusStrip1.Name = "StatusStrip1"
        StatusStrip1.Padding = New Padding(1, 0, 16, 0)
        StatusStrip1.Size = New Size(1460, 22)
        StatusStrip1.TabIndex = 2
        StatusStrip1.Text = "StatusStrip1"
        ' 
        ' lblNumberOfAlerts
        ' 
        lblNumberOfAlerts.Name = "lblNumberOfAlerts"
        lblNumberOfAlerts.Size = New Size(101, 17)
        lblNumberOfAlerts.Text = "Number of Alerts:"
        ' 
        ' lblTimeTakenToLoadData
        ' 
        lblTimeTakenToLoadData.Margin = New Padding(25, 3, 0, 2)
        lblTimeTakenToLoadData.Name = "lblTimeTakenToLoadData"
        lblTimeTakenToLoadData.Size = New Size(141, 17)
        lblTimeTakenToLoadData.Text = "Time Taken to Load Data:"
        ' 
        ' chkShowAlertsFromAllFiles
        ' 
        chkShowAlertsFromAllFiles.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        chkShowAlertsFromAllFiles.AutoSize = True
        chkShowAlertsFromAllFiles.Location = New Point(980, 469)
        chkShowAlertsFromAllFiles.Margin = New Padding(4, 3, 4, 3)
        chkShowAlertsFromAllFiles.Name = "chkShowAlertsFromAllFiles"
        chkShowAlertsFromAllFiles.Size = New Size(192, 19)
        chkShowAlertsFromAllFiles.TabIndex = 3
        chkShowAlertsFromAllFiles.Text = "Show Alert History from all files"
        chkShowAlertsFromAllFiles.UseVisualStyleBackColor = True
        ' 
        ' chkAlertTextColumnAutoFill
        ' 
        chkAlertTextColumnAutoFill.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        chkAlertTextColumnAutoFill.AutoSize = True
        chkAlertTextColumnAutoFill.Location = New Point(803, 469)
        chkAlertTextColumnAutoFill.Margin = New Padding(4, 3, 4, 3)
        chkAlertTextColumnAutoFill.Name = "chkAlertTextColumnAutoFill"
        chkAlertTextColumnAutoFill.Size = New Size(165, 19)
        chkAlertTextColumnAutoFill.TabIndex = 4
        chkAlertTextColumnAutoFill.Text = "Alert Text Column AutoFill"
        chkAlertTextColumnAutoFill.UseVisualStyleBackColor = True
        ' 
        ' chkIncludeHiddenFiles
        ' 
        chkIncludeHiddenFiles.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        chkIncludeHiddenFiles.AutoSize = True
        chkIncludeHiddenFiles.Enabled = False
        chkIncludeHiddenFiles.Location = New Point(1189, 469)
        chkIncludeHiddenFiles.Margin = New Padding(4, 3, 4, 3)
        chkIncludeHiddenFiles.Name = "chkIncludeHiddenFiles"
        chkIncludeHiddenFiles.Size = New Size(133, 19)
        chkIncludeHiddenFiles.TabIndex = 5
        chkIncludeHiddenFiles.Text = "Include Hidden Files"
        chkIncludeHiddenFiles.UseVisualStyleBackColor = True
        ' 
        ' txtSearchTerms
        ' 
        txtSearchTerms.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        txtSearchTerms.Location = New Point(14, 460)
        txtSearchTerms.Margin = New Padding(4, 3, 4, 3)
        txtSearchTerms.Name = "txtSearchTerms"
        txtSearchTerms.Size = New Size(224, 23)
        txtSearchTerms.TabIndex = 6
        ' 
        ' btnSearch
        ' 
        btnSearch.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        btnSearch.Location = New Point(246, 458)
        btnSearch.Margin = New Padding(4, 3, 4, 3)
        btnSearch.Name = "btnSearch"
        btnSearch.Size = New Size(138, 27)
        btnSearch.TabIndex = 7
        btnSearch.Text = "Search"
        btnSearch.UseVisualStyleBackColor = True
        ' 
        ' Alerts_History
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1460, 519)
        Controls.Add(chkAlertTextColumnAutoFill)
        Controls.Add(chkShowAlertsFromAllFiles)
        Controls.Add(StatusStrip1)
        Controls.Add(BtnRefresh)
        Controls.Add(AlertHistoryList)
        Controls.Add(chkIncludeHiddenFiles)
        Controls.Add(btnSearch)
        Controls.Add(txtSearchTerms)
        KeyPreview = True
        Margin = New Padding(4, 3, 4, 3)
        MinimumSize = New Size(1476, 558)
        Name = "Alerts_History"
        Text = "Alerts History"
        CType(AlertHistoryList, ComponentModel.ISupportInitialize).EndInit()
        StatusStrip1.ResumeLayout(False)
        StatusStrip1.PerformLayout()
        ResumeLayout(False)
        PerformLayout()

    End Sub

    Friend WithEvents AlertHistoryList As DataGridView
    Friend WithEvents colTime As DataGridViewTextBoxColumn
    Friend WithEvents colAlertType As DataGridViewTextBoxColumn
    Friend WithEvents colAlert As DataGridViewTextBoxColumn
    Friend WithEvents BtnRefresh As Button
    Friend WithEvents StatusStrip1 As StatusStrip
    Friend WithEvents lblNumberOfAlerts As ToolStripStatusLabel
    Friend WithEvents colFileName As DataGridViewTextBoxColumn
    Friend WithEvents chkAlertTextColumnAutoFill As CheckBox
    Friend WithEvents chkShowAlertsFromAllFiles As CheckBox
    Friend WithEvents lblTimeTakenToLoadData As ToolStripStatusLabel
    Friend WithEvents chkIncludeHiddenFiles As CheckBox
    Friend WithEvents txtSearchTerms As TextBox
    Friend WithEvents btnSearch As Button
End Class
