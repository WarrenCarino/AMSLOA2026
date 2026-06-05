<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Homepage
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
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

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Homepage))
        lblAction = New Label()
        prev_student3 = New PictureBox()
        panelAnnouncement = New Panel()
        id_picture = New PictureBox()
        lblStudent = New Label()
        lblLevel = New Label()
        student_lbl = New Label()
        level_lbl = New Label()
        lblTime = New Label()
        lblprev_logs = New Label()
        prev_student4 = New PictureBox()
        prev_student2 = New PictureBox()
        prev_student1 = New PictureBox()
        prev_student5 = New PictureBox()
        txtLRN = New TextBox()
        right_arrow = New PictureBox()
        lblDay = New Label()
        panelTime = New Panel()
        lblAMPM = New Label()
        Label1 = New Label()
        PictureBox1 = New PictureBox()
        panelDate = New Panel()
        lblDateToday = New Label()
        Label2 = New Label()
        PictureBox2 = New PictureBox()
        panelLog = New Panel()
        lblStatus = New Label()
        LogBox = New PictureBox()
        lblTimeLogs = New Label()
        lblTimeIn = New Label()
        PictureBox4 = New PictureBox()
        PictureBox5 = New PictureBox()
        Label6 = New Label()
        panelStatus = New Panel()
        Label3 = New Label()
        pbIndicator = New PictureBox()
        PictureBox3 = New PictureBox()
        CType(prev_student3, ComponentModel.ISupportInitialize).BeginInit()
        CType(id_picture, ComponentModel.ISupportInitialize).BeginInit()
        CType(prev_student4, ComponentModel.ISupportInitialize).BeginInit()
        CType(prev_student2, ComponentModel.ISupportInitialize).BeginInit()
        CType(prev_student1, ComponentModel.ISupportInitialize).BeginInit()
        CType(prev_student5, ComponentModel.ISupportInitialize).BeginInit()
        CType(right_arrow, ComponentModel.ISupportInitialize).BeginInit()
        panelTime.SuspendLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        panelDate.SuspendLayout()
        CType(PictureBox2, ComponentModel.ISupportInitialize).BeginInit()
        panelLog.SuspendLayout()
        CType(LogBox, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox4, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox5, ComponentModel.ISupportInitialize).BeginInit()
        panelStatus.SuspendLayout()
        CType(pbIndicator, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox3, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' lblAction
        ' 
        lblAction.BackColor = Color.Transparent
        lblAction.Font = New Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblAction.Location = New Point(179, 66)
        lblAction.Name = "lblAction"
        lblAction.Size = New Size(250, 30)
        lblAction.TabIndex = 57
        lblAction.Text = "ACTION"
        lblAction.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' prev_student3
        ' 
        prev_student3.BackColor = Color.White
        prev_student3.Location = New Point(283, 971)
        prev_student3.Name = "prev_student3"
        prev_student3.Size = New Size(80, 80)
        prev_student3.TabIndex = 34
        prev_student3.TabStop = False
        ' 
        ' panelAnnouncement
        ' 
        panelAnnouncement.BackColor = Color.Transparent
        panelAnnouncement.ForeColor = Color.FromArgb(CByte(85), CByte(85), CByte(85))
        panelAnnouncement.Location = New Point(32, 815)
        panelAnnouncement.Name = "panelAnnouncement"
        panelAnnouncement.Size = New Size(544, 106)
        panelAnnouncement.TabIndex = 33
        ' 
        ' id_picture
        ' 
        id_picture.BackColor = Color.White
        id_picture.BackgroundImage = CType(resources.GetObject("id_picture.BackgroundImage"), Image)
        id_picture.BackgroundImageLayout = ImageLayout.Stretch
        id_picture.ImageLocation = ""
        id_picture.Location = New Point(147, 99)
        id_picture.Name = "id_picture"
        id_picture.Size = New Size(315, 315)
        id_picture.SizeMode = PictureBoxSizeMode.StretchImage
        id_picture.TabIndex = 32
        id_picture.TabStop = False
        ' 
        ' lblStudent
        ' 
        lblStudent.BackColor = Color.Transparent
        lblStudent.Font = New Font("Segoe UI Semibold", 24F, FontStyle.Bold)
        lblStudent.ForeColor = Color.FromArgb(CByte(26), CByte(38), CByte(64))
        lblStudent.Location = New Point(32, 443)
        lblStudent.Name = "lblStudent"
        lblStudent.Size = New Size(544, 45)
        lblStudent.TabIndex = 38
        lblStudent.Text = "STUDENT NAME"
        lblStudent.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblLevel
        ' 
        lblLevel.BackColor = Color.Transparent
        lblLevel.Font = New Font("Segoe UI Semibold", 24F, FontStyle.Bold)
        lblLevel.ForeColor = Color.FromArgb(CByte(26), CByte(38), CByte(64))
        lblLevel.Location = New Point(45, 530)
        lblLevel.Name = "lblLevel"
        lblLevel.Size = New Size(518, 45)
        lblLevel.TabIndex = 39
        lblLevel.Text = "YEAR LEVEL - STRAND"
        lblLevel.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' student_lbl
        ' 
        student_lbl.BackColor = Color.Transparent
        student_lbl.Font = New Font("Segoe UI Semibold", 12F, FontStyle.Bold)
        student_lbl.ForeColor = Color.FromArgb(CByte(206), CByte(215), CByte(228))
        student_lbl.Location = New Point(45, 488)
        student_lbl.Name = "student_lbl"
        student_lbl.Size = New Size(518, 25)
        student_lbl.TabIndex = 40
        student_lbl.Text = "STUDENT NAME"
        student_lbl.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' level_lbl
        ' 
        level_lbl.BackColor = Color.Transparent
        level_lbl.Font = New Font("Segoe UI Semibold", 12F, FontStyle.Bold)
        level_lbl.ForeColor = Color.FromArgb(CByte(206), CByte(215), CByte(228))
        level_lbl.Location = New Point(45, 575)
        level_lbl.Name = "level_lbl"
        level_lbl.Size = New Size(518, 25)
        level_lbl.TabIndex = 41
        level_lbl.Text = "LEVEL/STRAND"
        level_lbl.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblTime
        ' 
        lblTime.BackColor = Color.Transparent
        lblTime.Font = New Font("Consolas", 16F, FontStyle.Bold)
        lblTime.ForeColor = Color.FromArgb(CByte(26), CByte(38), CByte(64))
        lblTime.Location = New Point(9, 15)
        lblTime.Name = "lblTime"
        lblTime.Size = New Size(138, 45)
        lblTime.TabIndex = 42
        lblTime.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblprev_logs
        ' 
        lblprev_logs.BackColor = Color.Transparent
        lblprev_logs.Font = New Font("Segoe UI", 12F, FontStyle.Bold)
        lblprev_logs.ForeColor = Color.FromArgb(CByte(85), CByte(85), CByte(85))
        lblprev_logs.Location = New Point(40, 940)
        lblprev_logs.Name = "lblprev_logs"
        lblprev_logs.Size = New Size(531, 20)
        lblprev_logs.TabIndex = 45
        lblprev_logs.Text = "RECENT LOGS"
        lblprev_logs.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' prev_student4
        ' 
        prev_student4.BackColor = Color.White
        prev_student4.Location = New Point(387, 971)
        prev_student4.Name = "prev_student4"
        prev_student4.Size = New Size(80, 80)
        prev_student4.TabIndex = 49
        prev_student4.TabStop = False
        ' 
        ' prev_student2
        ' 
        prev_student2.BackColor = Color.White
        prev_student2.Location = New Point(179, 971)
        prev_student2.Name = "prev_student2"
        prev_student2.Size = New Size(80, 80)
        prev_student2.SizeMode = PictureBoxSizeMode.StretchImage
        prev_student2.TabIndex = 50
        prev_student2.TabStop = False
        ' 
        ' prev_student1
        ' 
        prev_student1.BackColor = Color.White
        prev_student1.Location = New Point(75, 971)
        prev_student1.Name = "prev_student1"
        prev_student1.Size = New Size(80, 80)
        prev_student1.SizeMode = PictureBoxSizeMode.StretchImage
        prev_student1.TabIndex = 51
        prev_student1.TabStop = False
        ' 
        ' prev_student5
        ' 
        prev_student5.BackColor = Color.White
        prev_student5.Location = New Point(491, 971)
        prev_student5.Name = "prev_student5"
        prev_student5.Size = New Size(80, 80)
        prev_student5.TabIndex = 52
        prev_student5.TabStop = False
        ' 
        ' txtLRN
        ' 
        txtLRN.Font = New Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        txtLRN.Location = New Point(154, 420)
        txtLRN.Name = "txtLRN"
        txtLRN.Size = New Size(300, 29)
        txtLRN.TabIndex = 56
        txtLRN.TextAlign = HorizontalAlignment.Center
        ' 
        ' right_arrow
        ' 
        right_arrow.BackColor = Color.Transparent
        right_arrow.Image = CType(resources.GetObject("right_arrow.Image"), Image)
        right_arrow.Location = New Point(34, 996)
        right_arrow.Name = "right_arrow"
        right_arrow.Size = New Size(30, 30)
        right_arrow.SizeMode = PictureBoxSizeMode.StretchImage
        right_arrow.TabIndex = 58
        right_arrow.TabStop = False
        ' 
        ' lblDay
        ' 
        lblDay.BackColor = Color.Transparent
        lblDay.Font = New Font("Segoe UI Semibold", 16F, FontStyle.Bold)
        lblDay.ForeColor = Color.FromArgb(CByte(26), CByte(38), CByte(64))
        lblDay.Location = New Point(9, 15)
        lblDay.Name = "lblDay"
        lblDay.Size = New Size(138, 45)
        lblDay.TabIndex = 61
        lblDay.Text = "Tuesday"
        lblDay.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' panelTime
        ' 
        panelTime.BackColor = Color.White
        panelTime.Controls.Add(lblAMPM)
        panelTime.Controls.Add(Label1)
        panelTime.Controls.Add(PictureBox1)
        panelTime.Controls.Add(lblTime)
        panelTime.Location = New Point(45, 677)
        panelTime.Name = "panelTime"
        panelTime.Size = New Size(160, 75)
        panelTime.TabIndex = 62
        ' 
        ' lblAMPM
        ' 
        lblAMPM.BackColor = Color.Transparent
        lblAMPM.Font = New Font("Segoe UI Semibold", 7F, FontStyle.Bold)
        lblAMPM.ForeColor = Color.FromArgb(CByte(85), CByte(85), CByte(85))
        lblAMPM.Location = New Point(13, 51)
        lblAMPM.Name = "lblAMPM"
        lblAMPM.Size = New Size(109, 19)
        lblAMPM.TabIndex = 66
        lblAMPM.Text = "AM"
        lblAMPM.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' Label1
        ' 
        Label1.BackColor = Color.Transparent
        Label1.Font = New Font("Segoe UI Semibold", 7F, FontStyle.Bold)
        Label1.ForeColor = Color.FromArgb(CByte(85), CByte(85), CByte(85))
        Label1.Location = New Point(14, 6)
        Label1.Name = "Label1"
        Label1.Size = New Size(109, 19)
        Label1.TabIndex = 65
        Label1.Text = "CURRENT TIME"
        Label1.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' PictureBox1
        ' 
        PictureBox1.BackColor = Color.FromArgb(CByte(26), CByte(77), CByte(179))
        PictureBox1.Location = New Point(0, 0)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(6, 75)
        PictureBox1.TabIndex = 65
        PictureBox1.TabStop = False
        ' 
        ' panelDate
        ' 
        panelDate.BackColor = Color.White
        panelDate.Controls.Add(lblDateToday)
        panelDate.Controls.Add(Label2)
        panelDate.Controls.Add(PictureBox2)
        panelDate.Controls.Add(lblDay)
        panelDate.Location = New Point(223, 677)
        panelDate.Name = "panelDate"
        panelDate.Size = New Size(160, 75)
        panelDate.TabIndex = 63
        ' 
        ' lblDateToday
        ' 
        lblDateToday.BackColor = Color.Transparent
        lblDateToday.Font = New Font("Segoe UI Semibold", 7F, FontStyle.Bold)
        lblDateToday.ForeColor = Color.FromArgb(CByte(85), CByte(85), CByte(85))
        lblDateToday.Location = New Point(12, 51)
        lblDateToday.Name = "lblDateToday"
        lblDateToday.Size = New Size(135, 19)
        lblDateToday.TabIndex = 68
        lblDateToday.Text = "March 03, 2026"
        lblDateToday.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' Label2
        ' 
        Label2.BackColor = Color.Transparent
        Label2.Font = New Font("Segoe UI Semibold", 7F, FontStyle.Bold)
        Label2.ForeColor = Color.FromArgb(CByte(85), CByte(85), CByte(85))
        Label2.Location = New Point(12, 6)
        Label2.Name = "Label2"
        Label2.Size = New Size(135, 19)
        Label2.TabIndex = 67
        Label2.Text = "TODAY'S DATE"
        Label2.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' PictureBox2
        ' 
        PictureBox2.BackColor = Color.FromArgb(CByte(245), CByte(196), CByte(0))
        PictureBox2.Location = New Point(0, 0)
        PictureBox2.Name = "PictureBox2"
        PictureBox2.Size = New Size(6, 75)
        PictureBox2.TabIndex = 66
        PictureBox2.TabStop = False
        ' 
        ' panelLog
        ' 
        panelLog.BackColor = Color.White
        panelLog.Controls.Add(lblStatus)
        panelLog.Controls.Add(LogBox)
        panelLog.Controls.Add(lblTimeLogs)
        panelLog.Controls.Add(lblTimeIn)
        panelLog.Location = New Point(403, 677)
        panelLog.Name = "panelLog"
        panelLog.Size = New Size(160, 75)
        panelLog.TabIndex = 64
        ' 
        ' lblStatus
        ' 
        lblStatus.BackColor = Color.Transparent
        lblStatus.Font = New Font("Segoe UI Semibold", 7F, FontStyle.Bold)
        lblStatus.ForeColor = Color.FromArgb(CByte(85), CByte(85), CByte(85))
        lblStatus.Location = New Point(9, 51)
        lblStatus.Name = "lblStatus"
        lblStatus.Size = New Size(135, 19)
        lblStatus.TabIndex = 70
        lblStatus.Text = "AWAITING SCAN"
        lblStatus.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' LogBox
        ' 
        LogBox.BackColor = Color.FromArgb(CByte(154), CByte(179), CByte(230))
        LogBox.Location = New Point(0, 0)
        LogBox.Name = "LogBox"
        LogBox.Size = New Size(6, 75)
        LogBox.TabIndex = 67
        LogBox.TabStop = False
        ' 
        ' lblTimeLogs
        ' 
        lblTimeLogs.BackColor = Color.Transparent
        lblTimeLogs.Font = New Font("Segoe UI Semibold", 7F, FontStyle.Bold)
        lblTimeLogs.ForeColor = Color.FromArgb(CByte(85), CByte(85), CByte(85))
        lblTimeLogs.Location = New Point(9, 6)
        lblTimeLogs.Name = "lblTimeLogs"
        lblTimeLogs.Size = New Size(135, 19)
        lblTimeLogs.TabIndex = 69
        lblTimeLogs.Text = "TIME IN LOGGED"
        lblTimeLogs.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblTimeIn
        ' 
        lblTimeIn.BackColor = Color.Transparent
        lblTimeIn.Font = New Font("Consolas", 16F, FontStyle.Bold)
        lblTimeIn.ForeColor = Color.FromArgb(CByte(154), CByte(179), CByte(230))
        lblTimeIn.Location = New Point(9, 15)
        lblTimeIn.Name = "lblTimeIn"
        lblTimeIn.Size = New Size(138, 45)
        lblTimeIn.TabIndex = 62
        lblTimeIn.Text = "-- : -- --"
        lblTimeIn.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' PictureBox4
        ' 
        PictureBox4.BackColor = Color.FromArgb(CByte(245), CByte(196), CByte(0))
        PictureBox4.Location = New Point(32, 940)
        PictureBox4.Name = "PictureBox4"
        PictureBox4.Size = New Size(6, 20)
        PictureBox4.TabIndex = 69
        PictureBox4.TabStop = False
        ' 
        ' PictureBox5
        ' 
        PictureBox5.BackColor = Color.FromArgb(CByte(26), CByte(77), CByte(179))
        PictureBox5.Location = New Point(32, 789)
        PictureBox5.Name = "PictureBox5"
        PictureBox5.Size = New Size(6, 20)
        PictureBox5.TabIndex = 71
        PictureBox5.TabStop = False
        ' 
        ' Label6
        ' 
        Label6.BackColor = Color.Transparent
        Label6.Font = New Font("Segoe UI", 12F, FontStyle.Bold)
        Label6.ForeColor = Color.FromArgb(CByte(85), CByte(85), CByte(85))
        Label6.Location = New Point(40, 789)
        Label6.Name = "Label6"
        Label6.Size = New Size(531, 20)
        Label6.TabIndex = 70
        Label6.Text = "ANNOUNCEMENTS"
        Label6.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' panelStatus
        ' 
        panelStatus.BackColor = Color.FromArgb(CByte(245), CByte(196), CByte(0))
        panelStatus.Controls.Add(Label3)
        panelStatus.Location = New Point(187, 620)
        panelStatus.Name = "panelStatus"
        panelStatus.Size = New Size(235, 33)
        panelStatus.TabIndex = 72
        ' 
        ' Label3
        ' 
        Label3.BackColor = Color.Transparent
        Label3.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label3.ForeColor = Color.FromArgb(CByte(26), CByte(38), CByte(64))
        Label3.Location = New Point(11, 4)
        Label3.Name = "Label3"
        Label3.Size = New Size(214, 25)
        Label3.TabIndex = 73
        Label3.Text = "READY TO SCAN"
        Label3.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' pbIndicator
        ' 
        pbIndicator.BackColor = Color.LimeGreen
        pbIndicator.Location = New Point(546, 94)
        pbIndicator.Name = "pbIndicator"
        pbIndicator.Size = New Size(20, 20)
        pbIndicator.TabIndex = 73
        pbIndicator.TabStop = False
        ' 
        ' PictureBox3
        ' 
        PictureBox3.BackColor = Color.Transparent
        PictureBox3.BackgroundImage = CType(resources.GetObject("PictureBox3.BackgroundImage"), Image)
        PictureBox3.BackgroundImageLayout = ImageLayout.Stretch
        PictureBox3.Image = CType(resources.GetObject("PictureBox3.Image"), Image)
        PictureBox3.Location = New Point(0, 0)
        PictureBox3.Name = "PictureBox3"
        PictureBox3.Size = New Size(608, 64)
        PictureBox3.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox3.TabIndex = 74
        PictureBox3.TabStop = False
        ' 
        ' Homepage
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackgroundImage = CType(resources.GetObject("$this.BackgroundImage"), Image)
        BackgroundImageLayout = ImageLayout.Stretch
        ClientSize = New Size(608, 1080)
        Controls.Add(PictureBox3)
        Controls.Add(pbIndicator)
        Controls.Add(panelStatus)
        Controls.Add(PictureBox5)
        Controls.Add(Label6)
        Controls.Add(PictureBox4)
        Controls.Add(panelLog)
        Controls.Add(panelDate)
        Controls.Add(panelTime)
        Controls.Add(right_arrow)
        Controls.Add(lblAction)
        Controls.Add(txtLRN)
        Controls.Add(prev_student5)
        Controls.Add(prev_student1)
        Controls.Add(prev_student2)
        Controls.Add(prev_student4)
        Controls.Add(lblprev_logs)
        Controls.Add(level_lbl)
        Controls.Add(student_lbl)
        Controls.Add(lblLevel)
        Controls.Add(lblStudent)
        Controls.Add(prev_student3)
        Controls.Add(panelAnnouncement)
        Controls.Add(id_picture)
        FormBorderStyle = FormBorderStyle.None
        Icon = CType(resources.GetObject("$this.Icon"), Icon)
        Name = "Homepage"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Attendance Monitoring System"
        TopMost = True
        WindowState = FormWindowState.Maximized
        CType(prev_student3, ComponentModel.ISupportInitialize).EndInit()
        CType(id_picture, ComponentModel.ISupportInitialize).EndInit()
        CType(prev_student4, ComponentModel.ISupportInitialize).EndInit()
        CType(prev_student2, ComponentModel.ISupportInitialize).EndInit()
        CType(prev_student1, ComponentModel.ISupportInitialize).EndInit()
        CType(prev_student5, ComponentModel.ISupportInitialize).EndInit()
        CType(right_arrow, ComponentModel.ISupportInitialize).EndInit()
        panelTime.ResumeLayout(False)
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        panelDate.ResumeLayout(False)
        CType(PictureBox2, ComponentModel.ISupportInitialize).EndInit()
        panelLog.ResumeLayout(False)
        CType(LogBox, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox4, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox5, ComponentModel.ISupportInitialize).EndInit()
        panelStatus.ResumeLayout(False)
        CType(pbIndicator, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox3, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub
    Friend WithEvents prev_student3 As PictureBox
    Friend WithEvents panelAnnouncement As Panel
    Friend WithEvents id_picture As PictureBox
    Friend WithEvents lblStudent As Label
    Friend WithEvents lblLevel As Label
    Friend WithEvents student_lbl As Label
    Friend WithEvents level_lbl As Label
    Friend WithEvents lblTime As Label
    Friend WithEvents lblprev_logs As Label
    Friend WithEvents prev_student4 As PictureBox
    Friend WithEvents prev_student2 As PictureBox
    Friend WithEvents prev_student1 As PictureBox
    Friend WithEvents prev_student5 As PictureBox
    Friend WithEvents txtLRN As TextBox
    Friend WithEvents lblAction As Label
    Friend WithEvents right_arrow As PictureBox
    Friend WithEvents lblDay As Label
    Friend WithEvents panelTime As Panel
    Friend WithEvents panelDate As Panel
    Friend WithEvents panelLog As Panel
    Friend WithEvents lblTimeIn As Label
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents Label1 As Label
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents LogBox As PictureBox
    Friend WithEvents lblAMPM As Label
    Friend WithEvents lblDateToday As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents lblStatus As Label
    Friend WithEvents lblTimeLogs As Label
    Friend WithEvents PictureBox4 As PictureBox
    Friend WithEvents PictureBox5 As PictureBox
    Friend WithEvents Label6 As Label
    Friend WithEvents panelStatus As Panel
    Friend WithEvents Label3 As Label
    Friend WithEvents pbIndicator As PictureBox
    Friend WithEvents PictureBox3 As PictureBox

End Class
