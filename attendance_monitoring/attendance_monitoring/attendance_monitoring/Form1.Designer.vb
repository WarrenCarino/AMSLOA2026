<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        components = New ComponentModel.Container()
        studentlistpanel = New Panel()
        dgv_attendance = New BufferedDataGridView()
        lbLogs = New ListBox()
        lblModemStatus = New Label()
        lblPollStatus = New Label()
        BtnAuto = New Button()
        BtnManual = New Button()
        btnsendSMS = New Button()
        btnViewSubscriptions = New Button()
        btnRefresh = New Button()
        btnClear = New Button()
        cmbPorts = New ComboBox()
        lblTitle = New Label()
        lblDate = New Label()
        lblTime = New Label()
        lblRecordCount = New Label()
        lblLogTitle = New Label()
        lblPortLabel = New Label()
        grpGradeFilter = New GroupBox()
        chkGrade1 = New Button()
        chkGrade2 = New Button()
        chkGrade3 = New Button()
        chkGrade4 = New Button()
        chkGrade5 = New Button()
        chkGrade6 = New Button()
        chkGrade7 = New Button()
        chkGrade8 = New Button()
        chkGrade9 = New Button()
        chkGrade10 = New Button()
        chkGrade11 = New Button()
        chkGrade12 = New Button()
        lnkSelectAll = New LinkLabel()
        lnkDeselectAll = New LinkLabel()
        pnlInsertSubscription = New Panel()
        lblInsertTitle = New Label()
        lblInsertSubtitle = New Label()
        pnlInsertScroll = New Panel()
        lblInsertLRN = New Label()
        txtInsertLRN = New TextBox()
        lblInsertStudentName = New Label()
        txtInsertStudentName = New TextBox()
        lblInsertGuardianName = New Label()
        txtInsertGuardianName = New TextBox()
        lblInsertGuardianNumber = New Label()
        txtInsertGuardianNumber = New TextBox()
        lblInsertPlan = New Label()
        cmbInsertPlan = New ComboBox()
        btnInsertSave = New Button()
        btnInsertCancel = New Button()
        tmrAutoSend = New Timer(components)
        tmrGridRefresh = New Timer(components)
        studentlistpanel.SuspendLayout()
        CType(dgv_attendance, ComponentModel.ISupportInitialize).BeginInit()
        grpGradeFilter.SuspendLayout()
        pnlInsertSubscription.SuspendLayout()
        pnlInsertScroll.SuspendLayout()
        SuspendLayout()
        ' 
        ' studentlistpanel
        ' 
        studentlistpanel.BackColor = Color.FromArgb(244, 246, 252)
        studentlistpanel.Controls.Add(dgv_attendance)
        studentlistpanel.Controls.Add(lbLogs)
        studentlistpanel.Controls.Add(lblModemStatus)
        studentlistpanel.Controls.Add(lblPollStatus)
        studentlistpanel.Controls.Add(BtnAuto)
        studentlistpanel.Controls.Add(BtnManual)
        studentlistpanel.Controls.Add(btnsendSMS)
        studentlistpanel.Controls.Add(btnViewSubscriptions)
        studentlistpanel.Controls.Add(btnRefresh)
        studentlistpanel.Controls.Add(btnClear)
        studentlistpanel.Controls.Add(cmbPorts)
        studentlistpanel.Controls.Add(lblTitle)
        studentlistpanel.Controls.Add(lblDate)
        studentlistpanel.Controls.Add(lblTime)
        studentlistpanel.Controls.Add(lblRecordCount)
        studentlistpanel.Controls.Add(lblLogTitle)
        studentlistpanel.Controls.Add(lblPortLabel)
        studentlistpanel.Controls.Add(grpGradeFilter)
        studentlistpanel.Controls.Add(lnkSelectAll)
        studentlistpanel.Controls.Add(lnkDeselectAll)
        studentlistpanel.Controls.Add(pnlInsertSubscription)
        studentlistpanel.Dock = DockStyle.Fill
        studentlistpanel.Location = New Point(0, 0)
        studentlistpanel.Name = "studentlistpanel"
        studentlistpanel.Size = New Size(900, 527)
        studentlistpanel.TabIndex = 0
        ' 
        ' dgv_attendance
        ' 
        dgv_attendance.ColumnHeadersHeight = 36
        dgv_attendance.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        dgv_attendance.Location = New Point(0, 0)
        dgv_attendance.Name = "dgv_attendance"
        dgv_attendance.RowTemplate.Height = 40
        dgv_attendance.Size = New Size(600, 200)
        dgv_attendance.TabIndex = 1
        ' 
        ' lbLogs
        ' 
        lbLogs.ItemHeight = 15
        lbLogs.Location = New Point(0, 0)
        lbLogs.Name = "lbLogs"
        lbLogs.Size = New Size(600, 94)
        lbLogs.TabIndex = 2
        ' 
        ' lblModemStatus
        ' 
        lblModemStatus.BackColor = Color.Transparent
        lblModemStatus.Font = New Font("Segoe UI", 7.5F)
        lblModemStatus.Location = New Point(0, 0)
        lblModemStatus.Name = "lblModemStatus"
        lblModemStatus.Size = New Size(220, 14)
        lblModemStatus.TabIndex = 3
        ' 
        ' lblPollStatus
        ' 
        lblPollStatus.BackColor = Color.Transparent
        lblPollStatus.Font = New Font("Segoe UI", 7.5F)
        lblPollStatus.ForeColor = Color.FromArgb(107, 117, 144)
        lblPollStatus.Location = New Point(0, 0)
        lblPollStatus.Name = "lblPollStatus"
        lblPollStatus.Size = New Size(160, 14)
        lblPollStatus.TabIndex = 4
        ' 
        ' BtnAuto
        ' 
        BtnAuto.BackColor = Color.FromArgb(24, 95, 165)
        BtnAuto.Cursor = Cursors.Hand
        BtnAuto.FlatAppearance.BorderSize = 0
        BtnAuto.FlatStyle = FlatStyle.Flat
        BtnAuto.Font = New Font("Segoe UI Semibold", 8.0F, FontStyle.Bold)
        BtnAuto.ForeColor = Color.White
        BtnAuto.Location = New Point(0, 0)
        BtnAuto.Name = "BtnAuto"
        BtnAuto.Size = New Size(80, 24)
        BtnAuto.TabIndex = 5
        BtnAuto.Text = "⚡  AUTO"
        BtnAuto.UseVisualStyleBackColor = False
        ' 
        ' BtnManual
        ' 
        BtnManual.BackColor = Color.FromArgb(226, 232, 240)
        BtnManual.Cursor = Cursors.Hand
        BtnManual.FlatAppearance.BorderSize = 0
        BtnManual.FlatStyle = FlatStyle.Flat
        BtnManual.Font = New Font("Segoe UI Semibold", 8.0F, FontStyle.Bold)
        BtnManual.ForeColor = Color.FromArgb(107, 117, 144)
        BtnManual.Location = New Point(0, 0)
        BtnManual.Name = "BtnManual"
        BtnManual.Size = New Size(80, 24)
        BtnManual.TabIndex = 6
        BtnManual.Text = "✋  MANUAL"
        BtnManual.UseVisualStyleBackColor = False
        ' 
        ' btnsendSMS
        ' 
        btnsendSMS.BackColor = Color.FromArgb(34, 197, 94)
        btnsendSMS.Cursor = Cursors.Hand
        btnsendSMS.FlatAppearance.BorderSize = 0
        btnsendSMS.FlatStyle = FlatStyle.Flat
        btnsendSMS.Font = New Font("Segoe UI Semibold", 8.0F, FontStyle.Bold)
        btnsendSMS.ForeColor = Color.White
        btnsendSMS.Location = New Point(0, 0)
        btnsendSMS.Name = "btnsendSMS"
        btnsendSMS.Size = New Size(95, 24)
        btnsendSMS.TabIndex = 7
        btnsendSMS.Text = "📤  SEND SMS"
        btnsendSMS.UseVisualStyleBackColor = False
        btnsendSMS.Visible = False
        ' 
        ' btnViewSubscriptions
        ' 
        btnViewSubscriptions.BackColor = Color.FromArgb(24, 95, 165)
        btnViewSubscriptions.Cursor = Cursors.Hand
        btnViewSubscriptions.FlatAppearance.BorderSize = 0
        btnViewSubscriptions.FlatStyle = FlatStyle.Flat
        btnViewSubscriptions.Font = New Font("Segoe UI Semibold", 7.0F, FontStyle.Bold)
        btnViewSubscriptions.ForeColor = Color.White
        btnViewSubscriptions.Location = New Point(0, 0)
        btnViewSubscriptions.Name = "btnViewSubscriptions"
        btnViewSubscriptions.Size = New Size(120, 24)
        btnViewSubscriptions.TabIndex = 20
        btnViewSubscriptions.Text = "📋  SUBSCRIPTIONS"
        btnViewSubscriptions.UseVisualStyleBackColor = False
        ' 
        ' btnRefresh
        ' 
        btnRefresh.BackColor = Color.FromArgb(24, 95, 165)
        btnRefresh.Cursor = Cursors.Hand
        btnRefresh.FlatAppearance.BorderSize = 0
        btnRefresh.FlatStyle = FlatStyle.Flat
        btnRefresh.Font = New Font("Segoe UI Semibold", 7.0F, FontStyle.Bold)
        btnRefresh.ForeColor = Color.White
        btnRefresh.Location = New Point(0, 0)
        btnRefresh.Name = "btnRefresh"
        btnRefresh.Size = New Size(75, 20)
        btnRefresh.TabIndex = 21
        btnRefresh.Text = "🔄  REFRESH"
        btnRefresh.UseVisualStyleBackColor = False
        ' 
        ' btnClear
        ' 
        btnClear.BackColor = Color.FromArgb(100, 116, 139)
        btnClear.Cursor = Cursors.Hand
        btnClear.FlatAppearance.BorderSize = 0
        btnClear.FlatStyle = FlatStyle.Flat
        btnClear.Font = New Font("Segoe UI Semibold", 7.0F, FontStyle.Bold)
        btnClear.ForeColor = Color.White
        btnClear.Location = New Point(0, 0)
        btnClear.Name = "btnClear"
        btnClear.Size = New Size(75, 20)
        btnClear.TabIndex = 22
        btnClear.Text = "🗑  CLEAR"
        btnClear.UseVisualStyleBackColor = False
        ' 
        ' cmbPorts
        ' 
        cmbPorts.BackColor = Color.White
        cmbPorts.FlatStyle = FlatStyle.Flat
        cmbPorts.Font = New Font("Segoe UI", 7.5F)
        cmbPorts.Location = New Point(0, 0)
        cmbPorts.Name = "cmbPorts"
        cmbPorts.Size = New Size(110, 20)
        cmbPorts.TabIndex = 8
        ' 
        ' lblTitle
        ' 
        lblTitle.BackColor = Color.Transparent
        lblTitle.Font = New Font("Segoe UI", 14.0F, FontStyle.Bold)
        lblTitle.ForeColor = Color.FromArgb(24, 95, 165)
        lblTitle.Location = New Point(0, 0)
        lblTitle.Name = "lblTitle"
        lblTitle.Size = New Size(260, 22)
        lblTitle.TabIndex = 9
        lblTitle.Text = "SMS SUBSCRIPTION"
        ' 
        ' lblDate
        ' 
        lblDate.BackColor = Color.Transparent
        lblDate.Font = New Font("Segoe UI Semibold", 7.5F, FontStyle.Bold)
        lblDate.ForeColor = Color.FromArgb(24, 95, 165)
        lblDate.Location = New Point(0, 0)
        lblDate.Name = "lblDate"
        lblDate.Size = New Size(200, 14)
        lblDate.TabIndex = 10
        lblDate.Text = "January 01, 2025"
        ' 
        ' lblTime
        ' 
        lblTime.BackColor = Color.FromArgb(230, 241, 251)
        lblTime.Font = New Font("Segoe UI Semibold", 8.0F, FontStyle.Bold)
        lblTime.ForeColor = Color.FromArgb(24, 95, 165)
        lblTime.Location = New Point(0, 0)
        lblTime.Name = "lblTime"
        lblTime.Size = New Size(130, 20)
        lblTime.TabIndex = 11
        lblTime.Text = "12:00:00 AM"
        lblTime.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblRecordCount
        ' 
        lblRecordCount.BackColor = Color.FromArgb(226, 232, 240)
        lblRecordCount.Font = New Font("Segoe UI", 7.5F)
        lblRecordCount.ForeColor = Color.FromArgb(107, 117, 144)
        lblRecordCount.Location = New Point(0, 0)
        lblRecordCount.Name = "lblRecordCount"
        lblRecordCount.Size = New Size(70, 20)
        lblRecordCount.TabIndex = 12
        lblRecordCount.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblLogTitle
        ' 
        lblLogTitle.BackColor = Color.Transparent
        lblLogTitle.Font = New Font("Segoe UI Semibold", 7.5F, FontStyle.Bold)
        lblLogTitle.ForeColor = Color.FromArgb(107, 117, 144)
        lblLogTitle.Location = New Point(0, 0)
        lblLogTitle.Name = "lblLogTitle"
        lblLogTitle.Size = New Size(120, 14)
        lblLogTitle.TabIndex = 13
        lblLogTitle.Text = "System Logs"
        ' 
        ' lblPortLabel
        ' 
        lblPortLabel.BackColor = Color.Transparent
        lblPortLabel.Font = New Font("Segoe UI", 7.5F)
        lblPortLabel.ForeColor = Color.FromArgb(107, 117, 144)
        lblPortLabel.Location = New Point(0, 0)
        lblPortLabel.Name = "lblPortLabel"
        lblPortLabel.Size = New Size(60, 14)
        lblPortLabel.TabIndex = 14
        lblPortLabel.Text = "COM Port:"
        ' 
        ' grpGradeFilter
        ' 
        grpGradeFilter.BackColor = Color.Transparent
        grpGradeFilter.Controls.Add(chkGrade1)
        grpGradeFilter.Controls.Add(chkGrade2)
        grpGradeFilter.Controls.Add(chkGrade3)
        grpGradeFilter.Controls.Add(chkGrade4)
        grpGradeFilter.Controls.Add(chkGrade5)
        grpGradeFilter.Controls.Add(chkGrade6)
        grpGradeFilter.Controls.Add(chkGrade7)
        grpGradeFilter.Controls.Add(chkGrade8)
        grpGradeFilter.Controls.Add(chkGrade9)
        grpGradeFilter.Controls.Add(chkGrade10)
        grpGradeFilter.Controls.Add(chkGrade11)
        grpGradeFilter.Controls.Add(chkGrade12)
        grpGradeFilter.Location = New Point(0, 0)
        grpGradeFilter.Name = "grpGradeFilter"
        grpGradeFilter.Size = New Size(500, 78)
        grpGradeFilter.TabIndex = 30
        grpGradeFilter.TabStop = False
        grpGradeFilter.Text = "Grade Filter"
        grpGradeFilter.Visible = False
        ' 
        ' chkGrade1
        ' 
        chkGrade1.BackColor = Color.FromArgb(24, 95, 165)
        chkGrade1.Cursor = Cursors.Hand
        chkGrade1.FlatAppearance.BorderSize = 0
        chkGrade1.FlatStyle = FlatStyle.Flat
        chkGrade1.Font = New Font("Segoe UI", 8.0F, FontStyle.Bold)
        chkGrade1.ForeColor = Color.White
        chkGrade1.Location = New Point(0, 0)
        chkGrade1.Name = "chkGrade1"
        chkGrade1.Size = New Size(74, 22)
        chkGrade1.TabIndex = 0
        chkGrade1.Tag = "1"
        chkGrade1.Text = "Grade 1"
        chkGrade1.UseVisualStyleBackColor = False
        ' 
        ' chkGrade2
        ' 
        chkGrade2.BackColor = Color.FromArgb(24, 95, 165)
        chkGrade2.Cursor = Cursors.Hand
        chkGrade2.FlatAppearance.BorderSize = 0
        chkGrade2.FlatStyle = FlatStyle.Flat
        chkGrade2.Font = New Font("Segoe UI", 8.0F, FontStyle.Bold)
        chkGrade2.ForeColor = Color.White
        chkGrade2.Location = New Point(0, 0)
        chkGrade2.Name = "chkGrade2"
        chkGrade2.Size = New Size(74, 22)
        chkGrade2.TabIndex = 1
        chkGrade2.Tag = "2"
        chkGrade2.Text = "Grade 2"
        chkGrade2.UseVisualStyleBackColor = False
        ' 
        ' chkGrade3
        ' 
        chkGrade3.BackColor = Color.FromArgb(24, 95, 165)
        chkGrade3.Cursor = Cursors.Hand
        chkGrade3.FlatAppearance.BorderSize = 0
        chkGrade3.FlatStyle = FlatStyle.Flat
        chkGrade3.Font = New Font("Segoe UI", 8.0F, FontStyle.Bold)
        chkGrade3.ForeColor = Color.White
        chkGrade3.Location = New Point(0, 0)
        chkGrade3.Name = "chkGrade3"
        chkGrade3.Size = New Size(74, 22)
        chkGrade3.TabIndex = 2
        chkGrade3.Tag = "3"
        chkGrade3.Text = "Grade 3"
        chkGrade3.UseVisualStyleBackColor = False
        ' 
        ' chkGrade4
        ' 
        chkGrade4.BackColor = Color.FromArgb(24, 95, 165)
        chkGrade4.Cursor = Cursors.Hand
        chkGrade4.FlatAppearance.BorderSize = 0
        chkGrade4.FlatStyle = FlatStyle.Flat
        chkGrade4.Font = New Font("Segoe UI", 8.0F, FontStyle.Bold)
        chkGrade4.ForeColor = Color.White
        chkGrade4.Location = New Point(0, 0)
        chkGrade4.Name = "chkGrade4"
        chkGrade4.Size = New Size(74, 22)
        chkGrade4.TabIndex = 3
        chkGrade4.Tag = "4"
        chkGrade4.Text = "Grade 4"
        chkGrade4.UseVisualStyleBackColor = False
        ' 
        ' chkGrade5
        ' 
        chkGrade5.BackColor = Color.FromArgb(24, 95, 165)
        chkGrade5.Cursor = Cursors.Hand
        chkGrade5.FlatAppearance.BorderSize = 0
        chkGrade5.FlatStyle = FlatStyle.Flat
        chkGrade5.Font = New Font("Segoe UI", 8.0F, FontStyle.Bold)
        chkGrade5.ForeColor = Color.White
        chkGrade5.Location = New Point(0, 0)
        chkGrade5.Name = "chkGrade5"
        chkGrade5.Size = New Size(74, 22)
        chkGrade5.TabIndex = 4
        chkGrade5.Tag = "5"
        chkGrade5.Text = "Grade 5"
        chkGrade5.UseVisualStyleBackColor = False
        ' 
        ' chkGrade6
        ' 
        chkGrade6.BackColor = Color.FromArgb(24, 95, 165)
        chkGrade6.Cursor = Cursors.Hand
        chkGrade6.FlatAppearance.BorderSize = 0
        chkGrade6.FlatStyle = FlatStyle.Flat
        chkGrade6.Font = New Font("Segoe UI", 8.0F, FontStyle.Bold)
        chkGrade6.ForeColor = Color.White
        chkGrade6.Location = New Point(0, 0)
        chkGrade6.Name = "chkGrade6"
        chkGrade6.Size = New Size(74, 22)
        chkGrade6.TabIndex = 5
        chkGrade6.Tag = "6"
        chkGrade6.Text = "Grade 6"
        chkGrade6.UseVisualStyleBackColor = False
        ' 
        ' chkGrade7
        ' 
        chkGrade7.BackColor = Color.FromArgb(24, 95, 165)
        chkGrade7.Cursor = Cursors.Hand
        chkGrade7.FlatAppearance.BorderSize = 0
        chkGrade7.FlatStyle = FlatStyle.Flat
        chkGrade7.Font = New Font("Segoe UI", 8.0F, FontStyle.Bold)
        chkGrade7.ForeColor = Color.White
        chkGrade7.Location = New Point(0, 0)
        chkGrade7.Name = "chkGrade7"
        chkGrade7.Size = New Size(74, 22)
        chkGrade7.TabIndex = 6
        chkGrade7.Tag = "7"
        chkGrade7.Text = "Grade 7"
        chkGrade7.UseVisualStyleBackColor = False
        ' 
        ' chkGrade8
        ' 
        chkGrade8.BackColor = Color.FromArgb(24, 95, 165)
        chkGrade8.Cursor = Cursors.Hand
        chkGrade8.FlatAppearance.BorderSize = 0
        chkGrade8.FlatStyle = FlatStyle.Flat
        chkGrade8.Font = New Font("Segoe UI", 8.0F, FontStyle.Bold)
        chkGrade8.ForeColor = Color.White
        chkGrade8.Location = New Point(0, 0)
        chkGrade8.Name = "chkGrade8"
        chkGrade8.Size = New Size(74, 22)
        chkGrade8.TabIndex = 7
        chkGrade8.Tag = "8"
        chkGrade8.Text = "Grade 8"
        chkGrade8.UseVisualStyleBackColor = False
        ' 
        ' chkGrade9
        ' 
        chkGrade9.BackColor = Color.FromArgb(24, 95, 165)
        chkGrade9.Cursor = Cursors.Hand
        chkGrade9.FlatAppearance.BorderSize = 0
        chkGrade9.FlatStyle = FlatStyle.Flat
        chkGrade9.Font = New Font("Segoe UI", 8.0F, FontStyle.Bold)
        chkGrade9.ForeColor = Color.White
        chkGrade9.Location = New Point(0, 0)
        chkGrade9.Name = "chkGrade9"
        chkGrade9.Size = New Size(74, 22)
        chkGrade9.TabIndex = 8
        chkGrade9.Tag = "9"
        chkGrade9.Text = "Grade 9"
        chkGrade9.UseVisualStyleBackColor = False
        ' 
        ' chkGrade10
        ' 
        chkGrade10.BackColor = Color.FromArgb(24, 95, 165)
        chkGrade10.Cursor = Cursors.Hand
        chkGrade10.FlatAppearance.BorderSize = 0
        chkGrade10.FlatStyle = FlatStyle.Flat
        chkGrade10.Font = New Font("Segoe UI", 8.0F, FontStyle.Bold)
        chkGrade10.ForeColor = Color.White
        chkGrade10.Location = New Point(0, 0)
        chkGrade10.Name = "chkGrade10"
        chkGrade10.Size = New Size(74, 22)
        chkGrade10.TabIndex = 9
        chkGrade10.Tag = "10"
        chkGrade10.Text = "Grade 10"
        chkGrade10.UseVisualStyleBackColor = False
        ' 
        ' chkGrade11
        ' 
        chkGrade11.BackColor = Color.FromArgb(24, 95, 165)
        chkGrade11.Cursor = Cursors.Hand
        chkGrade11.FlatAppearance.BorderSize = 0
        chkGrade11.FlatStyle = FlatStyle.Flat
        chkGrade11.Font = New Font("Segoe UI", 8.0F, FontStyle.Bold)
        chkGrade11.ForeColor = Color.White
        chkGrade11.Location = New Point(0, 0)
        chkGrade11.Name = "chkGrade11"
        chkGrade11.Size = New Size(74, 22)
        chkGrade11.TabIndex = 10
        chkGrade11.Tag = "11"
        chkGrade11.Text = "Grade 11"
        chkGrade11.UseVisualStyleBackColor = False
        ' 
        ' chkGrade12
        ' 
        chkGrade12.BackColor = Color.FromArgb(24, 95, 165)
        chkGrade12.Cursor = Cursors.Hand
        chkGrade12.FlatAppearance.BorderSize = 0
        chkGrade12.FlatStyle = FlatStyle.Flat
        chkGrade12.Font = New Font("Segoe UI", 8.0F, FontStyle.Bold)
        chkGrade12.ForeColor = Color.White
        chkGrade12.Location = New Point(0, 0)
        chkGrade12.Name = "chkGrade12"
        chkGrade12.Size = New Size(74, 22)
        chkGrade12.TabIndex = 11
        chkGrade12.Tag = "12"
        chkGrade12.Text = "Grade 12"
        chkGrade12.UseVisualStyleBackColor = False
        ' 
        ' lnkSelectAll
        ' 
        lnkSelectAll.AutoSize = True
        lnkSelectAll.Font = New Font("Segoe UI", 7.5F)
        lnkSelectAll.Location = New Point(0, 0)
        lnkSelectAll.Name = "lnkSelectAll"
        lnkSelectAll.Size = New Size(43, 12)
        lnkSelectAll.TabIndex = 31
        lnkSelectAll.TabStop = True
        lnkSelectAll.Text = "Select All"
        ' 
        ' lnkDeselectAll
        ' 
        lnkDeselectAll.AutoSize = True
        lnkDeselectAll.Font = New Font("Segoe UI", 7.5F)
        lnkDeselectAll.Location = New Point(0, 0)
        lnkDeselectAll.Name = "lnkDeselectAll"
        lnkDeselectAll.Size = New Size(54, 12)
        lnkDeselectAll.TabIndex = 32
        lnkDeselectAll.TabStop = True
        lnkDeselectAll.Text = "Deselect All"
        ' 
        ' pnlInsertSubscription
        ' 
        pnlInsertSubscription.BackColor = Color.White
        pnlInsertSubscription.Controls.Add(lblInsertTitle)
        pnlInsertSubscription.Controls.Add(lblInsertSubtitle)
        pnlInsertSubscription.Controls.Add(pnlInsertScroll)
        pnlInsertSubscription.Location = New Point(0, 0)
        pnlInsertSubscription.Name = "pnlInsertSubscription"
        pnlInsertSubscription.Size = New Size(260, 490)
        pnlInsertSubscription.TabIndex = 50
        ' 
        ' lblInsertTitle
        ' 
        lblInsertTitle.BackColor = Color.Transparent
        lblInsertTitle.Font = New Font("Segoe UI Semibold", 11.0F, FontStyle.Bold)
        lblInsertTitle.ForeColor = Color.White
        lblInsertTitle.Location = New Point(16, 8)
        lblInsertTitle.Name = "lblInsertTitle"
        lblInsertTitle.Size = New Size(220, 24)
        lblInsertTitle.TabIndex = 0
        lblInsertTitle.Text = "Insert Subscription"
        lblInsertTitle.Visible = False
        ' 
        ' lblInsertSubtitle
        ' 
        lblInsertSubtitle.BackColor = Color.Transparent
        lblInsertSubtitle.Font = New Font("Segoe UI", 8.0F)
        lblInsertSubtitle.ForeColor = Color.FromArgb(214, 230, 255)
        lblInsertSubtitle.Location = New Point(16, 36)
        lblInsertSubtitle.Name = "lblInsertSubtitle"
        lblInsertSubtitle.Size = New Size(220, 16)
        lblInsertSubtitle.TabIndex = 1
        lblInsertSubtitle.Text = "Fill in the fields to add a new record."
        lblInsertSubtitle.Visible = False
        ' 
        ' pnlInsertScroll
        ' 
        pnlInsertScroll.AutoScroll = True
        pnlInsertScroll.BackColor = Color.White
        pnlInsertScroll.Controls.Add(lblInsertLRN)
        pnlInsertScroll.Controls.Add(txtInsertLRN)
        pnlInsertScroll.Controls.Add(lblInsertStudentName)
        pnlInsertScroll.Controls.Add(txtInsertStudentName)
        pnlInsertScroll.Controls.Add(lblInsertGuardianName)
        pnlInsertScroll.Controls.Add(txtInsertGuardianName)
        pnlInsertScroll.Controls.Add(lblInsertGuardianNumber)
        pnlInsertScroll.Controls.Add(txtInsertGuardianNumber)
        pnlInsertScroll.Controls.Add(lblInsertPlan)
        pnlInsertScroll.Controls.Add(cmbInsertPlan)
        pnlInsertScroll.Controls.Add(btnInsertSave)
        pnlInsertScroll.Controls.Add(btnInsertCancel)
        pnlInsertScroll.Location = New Point(0, 62)
        pnlInsertScroll.Name = "pnlInsertScroll"
        pnlInsertScroll.Size = New Size(260, 428)
        pnlInsertScroll.TabIndex = 51
        ' 
        ' lblInsertLRN
        ' 
        lblInsertLRN.BackColor = Color.Transparent
        lblInsertLRN.Font = New Font("Segoe UI Semibold", 7.5F, FontStyle.Bold)
        lblInsertLRN.ForeColor = Color.FromArgb(26, 31, 54)
        lblInsertLRN.Location = New Point(14, 8)
        lblInsertLRN.Name = "lblInsertLRN"
        lblInsertLRN.Size = New Size(220, 12)
        lblInsertLRN.TabIndex = 0
        lblInsertLRN.Text = "LRN"
        ' 
        ' txtInsertLRN
        ' 
        txtInsertLRN.BackColor = Color.FromArgb(230, 241, 251)
        txtInsertLRN.BorderStyle = BorderStyle.FixedSingle
        txtInsertLRN.Font = New Font("Segoe UI", 9.0F)
        txtInsertLRN.Location = New Point(14, 22)
        txtInsertLRN.Name = "txtInsertLRN"
        txtInsertLRN.PlaceholderText = "e.g. 123456789012"
        txtInsertLRN.Size = New Size(220, 23)
        txtInsertLRN.TabIndex = 1
        ' 
        ' lblInsertStudentName
        ' 
        lblInsertStudentName.BackColor = Color.Transparent
        lblInsertStudentName.Font = New Font("Segoe UI Semibold", 7.5F, FontStyle.Bold)
        lblInsertStudentName.ForeColor = Color.FromArgb(26, 31, 54)
        lblInsertStudentName.Location = New Point(14, 52)
        lblInsertStudentName.Name = "lblInsertStudentName"
        lblInsertStudentName.Size = New Size(220, 12)
        lblInsertStudentName.TabIndex = 2
        lblInsertStudentName.Text = "STUDENT NAME"
        ' 
        ' txtInsertStudentName
        ' 
        txtInsertStudentName.BackColor = Color.FromArgb(230, 241, 251)
        txtInsertStudentName.BorderStyle = BorderStyle.FixedSingle
        txtInsertStudentName.Font = New Font("Segoe UI", 9.0F)
        txtInsertStudentName.Location = New Point(14, 66)
        txtInsertStudentName.Name = "txtInsertStudentName"
        txtInsertStudentName.PlaceholderText = "Full name"
        txtInsertStudentName.Size = New Size(220, 23)
        txtInsertStudentName.TabIndex = 3
        ' 
        ' lblInsertGuardianName
        ' 
        lblInsertGuardianName.BackColor = Color.Transparent
        lblInsertGuardianName.Font = New Font("Segoe UI Semibold", 7.5F, FontStyle.Bold)
        lblInsertGuardianName.ForeColor = Color.FromArgb(26, 31, 54)
        lblInsertGuardianName.Location = New Point(14, 96)
        lblInsertGuardianName.Name = "lblInsertGuardianName"
        lblInsertGuardianName.Size = New Size(220, 12)
        lblInsertGuardianName.TabIndex = 4
        lblInsertGuardianName.Text = "GUARDIAN NAME"
        ' 
        ' txtInsertGuardianName
        ' 
        txtInsertGuardianName.BackColor = Color.FromArgb(230, 241, 251)
        txtInsertGuardianName.BorderStyle = BorderStyle.FixedSingle
        txtInsertGuardianName.Font = New Font("Segoe UI", 9.0F)
        txtInsertGuardianName.Location = New Point(14, 110)
        txtInsertGuardianName.Name = "txtInsertGuardianName"
        txtInsertGuardianName.PlaceholderText = "Guardian full name"
        txtInsertGuardianName.Size = New Size(220, 23)
        txtInsertGuardianName.TabIndex = 5
        ' 
        ' lblInsertGuardianNumber
        ' 
        lblInsertGuardianNumber.BackColor = Color.Transparent
        lblInsertGuardianNumber.Font = New Font("Segoe UI Semibold", 7.5F, FontStyle.Bold)
        lblInsertGuardianNumber.ForeColor = Color.FromArgb(26, 31, 54)
        lblInsertGuardianNumber.Location = New Point(14, 140)
        lblInsertGuardianNumber.Name = "lblInsertGuardianNumber"
        lblInsertGuardianNumber.Size = New Size(220, 12)
        lblInsertGuardianNumber.TabIndex = 6
        lblInsertGuardianNumber.Text = "GUARDIAN NUMBER"
        ' 
        ' txtInsertGuardianNumber
        ' 
        txtInsertGuardianNumber.BackColor = Color.FromArgb(230, 241, 251)
        txtInsertGuardianNumber.BorderStyle = BorderStyle.FixedSingle
        txtInsertGuardianNumber.Font = New Font("Segoe UI", 9.0F)
        txtInsertGuardianNumber.Location = New Point(14, 154)
        txtInsertGuardianNumber.Name = "txtInsertGuardianNumber"
        txtInsertGuardianNumber.PlaceholderText = "e.g. 9XXXXXXXXX"
        txtInsertGuardianNumber.Size = New Size(220, 23)
        txtInsertGuardianNumber.TabIndex = 7
        ' 
        ' lblInsertPlan
        ' 
        lblInsertPlan.BackColor = Color.Transparent
        lblInsertPlan.Font = New Font("Segoe UI Semibold", 7.5F, FontStyle.Bold)
        lblInsertPlan.ForeColor = Color.FromArgb(26, 31, 54)
        lblInsertPlan.Location = New Point(14, 184)
        lblInsertPlan.Name = "lblInsertPlan"
        lblInsertPlan.Size = New Size(220, 12)
        lblInsertPlan.TabIndex = 8
        lblInsertPlan.Text = "SUBSCRIPTION PLAN"
        ' 
        ' cmbInsertPlan
        ' 
        cmbInsertPlan.BackColor = Color.White
        cmbInsertPlan.FlatStyle = FlatStyle.Flat
        cmbInsertPlan.Font = New Font("Segoe UI", 9.0F)
        cmbInsertPlan.ForeColor = Color.FromArgb(26, 31, 54)
        cmbInsertPlan.DropDownStyle = ComboBoxStyle.DropDownList
        cmbInsertPlan.Location = New Point(14, 200)
        cmbInsertPlan.Name = "cmbInsertPlan"
        cmbInsertPlan.Size = New Size(220, 23)
        cmbInsertPlan.TabIndex = 9
        ' 
        ' btnInsertSave
        ' 
        btnInsertSave.BackColor = Color.FromArgb(24, 95, 165)
        btnInsertSave.Cursor = Cursors.Hand
        btnInsertSave.FlatAppearance.BorderSize = 0
        btnInsertSave.FlatStyle = FlatStyle.Flat
        btnInsertSave.Font = New Font("Segoe UI Semibold", 8.5F, FontStyle.Bold)
        btnInsertSave.ForeColor = Color.White
        btnInsertSave.Location = New Point(14, 232)
        btnInsertSave.Name = "btnInsertSave"
        btnInsertSave.Size = New Size(220, 30)
        btnInsertSave.TabIndex = 10
        btnInsertSave.Text = "💾  SAVE RECORD"
        btnInsertSave.UseVisualStyleBackColor = False
        ' 
        ' btnInsertCancel
        ' 
        btnInsertCancel.BackColor = Color.White
        btnInsertCancel.Cursor = Cursors.Hand
        btnInsertCancel.FlatAppearance.BorderColor = Color.FromArgb(217, 229, 245)
        btnInsertCancel.FlatStyle = FlatStyle.Flat
        btnInsertCancel.Font = New Font("Segoe UI Semibold", 8.5F, FontStyle.Bold)
        btnInsertCancel.ForeColor = Color.FromArgb(107, 117, 144)
        btnInsertCancel.Location = New Point(14, 268)
        btnInsertCancel.Name = "btnInsertCancel"
        btnInsertCancel.Size = New Size(220, 30)
        btnInsertCancel.TabIndex = 11
        btnInsertCancel.Text = "✖  CANCEL"
        btnInsertCancel.UseVisualStyleBackColor = False
        ' 
        ' tmrAutoSend
        ' 
        tmrAutoSend.Interval = 10000
        ' 
        ' tmrGridRefresh
        ' 
        tmrGridRefresh.Interval = 3000
        ' 
        ' Form1
        ' 
        AutoScaleMode = AutoScaleMode.None
        BackColor = Color.FromArgb(244, 246, 252)
        ClientSize = New Size(900, 527)
        Controls.Add(studentlistpanel)
        DoubleBuffered = True
        FormBorderStyle = FormBorderStyle.None
        Name = "Form1"
        StartPosition = FormStartPosition.CenterScreen
        Text = "SMS Subscription"
        studentlistpanel.ResumeLayout(False)
        studentlistpanel.PerformLayout()
        CType(dgv_attendance, ComponentModel.ISupportInitialize).EndInit()
        grpGradeFilter.ResumeLayout(False)
        pnlInsertSubscription.ResumeLayout(False)
        pnlInsertScroll.ResumeLayout(False)
        pnlInsertScroll.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents studentlistpanel As System.Windows.Forms.Panel
    Friend WithEvents dgv_attendance As BufferedDataGridView
    Friend WithEvents lbLogs As System.Windows.Forms.ListBox
    Friend WithEvents lblModemStatus As System.Windows.Forms.Label
    Friend WithEvents lblPollStatus As System.Windows.Forms.Label
    Friend WithEvents BtnAuto As System.Windows.Forms.Button
    Friend WithEvents BtnManual As System.Windows.Forms.Button
    Friend WithEvents btnsendSMS As System.Windows.Forms.Button
    Friend WithEvents btnViewSubscriptions As System.Windows.Forms.Button
    Friend WithEvents btnRefresh As System.Windows.Forms.Button
    Friend WithEvents btnClear As System.Windows.Forms.Button
    Friend WithEvents cmbPorts As System.Windows.Forms.ComboBox
    Friend WithEvents lblTitle As System.Windows.Forms.Label
    Friend WithEvents lblDate As System.Windows.Forms.Label
    Friend WithEvents lblTime As System.Windows.Forms.Label
    Friend WithEvents lblRecordCount As System.Windows.Forms.Label
    Friend WithEvents lblLogTitle As System.Windows.Forms.Label
    Friend WithEvents lblPortLabel As System.Windows.Forms.Label
    Friend WithEvents grpGradeFilter As System.Windows.Forms.GroupBox
    Friend WithEvents chkGrade1 As System.Windows.Forms.Button
    Friend WithEvents chkGrade2 As System.Windows.Forms.Button
    Friend WithEvents chkGrade3 As System.Windows.Forms.Button
    Friend WithEvents chkGrade4 As System.Windows.Forms.Button
    Friend WithEvents chkGrade5 As System.Windows.Forms.Button
    Friend WithEvents chkGrade6 As System.Windows.Forms.Button
    Friend WithEvents chkGrade7 As System.Windows.Forms.Button
    Friend WithEvents chkGrade8 As System.Windows.Forms.Button
    Friend WithEvents chkGrade9 As System.Windows.Forms.Button
    Friend WithEvents chkGrade10 As System.Windows.Forms.Button
    Friend WithEvents chkGrade11 As System.Windows.Forms.Button
    Friend WithEvents chkGrade12 As System.Windows.Forms.Button
    Friend WithEvents lnkSelectAll As System.Windows.Forms.LinkLabel
    Friend WithEvents lnkDeselectAll As System.Windows.Forms.LinkLabel
    Friend WithEvents tmrAutoSend As System.Windows.Forms.Timer
    Friend WithEvents tmrGridRefresh As System.Windows.Forms.Timer
    Friend WithEvents pnlInsertSubscription As System.Windows.Forms.Panel
    Friend WithEvents pnlInsertScroll As System.Windows.Forms.Panel
    Friend WithEvents lblInsertTitle As System.Windows.Forms.Label
    Friend WithEvents lblInsertSubtitle As System.Windows.Forms.Label
    Friend WithEvents lblInsertLRN As System.Windows.Forms.Label
    Friend WithEvents txtInsertLRN As System.Windows.Forms.TextBox
    Friend WithEvents lblInsertStudentName As System.Windows.Forms.Label
    Friend WithEvents txtInsertStudentName As System.Windows.Forms.TextBox
    Friend WithEvents lblInsertGuardianName As System.Windows.Forms.Label
    Friend WithEvents txtInsertGuardianName As System.Windows.Forms.TextBox
    Friend WithEvents lblInsertGuardianNumber As System.Windows.Forms.Label
    Friend WithEvents txtInsertGuardianNumber As System.Windows.Forms.TextBox
    Friend WithEvents lblInsertPlan As System.Windows.Forms.Label
    Friend WithEvents cmbInsertPlan As System.Windows.Forms.ComboBox
    Friend WithEvents btnInsertSave As System.Windows.Forms.Button
    Friend WithEvents btnInsertCancel As System.Windows.Forms.Button

End Class