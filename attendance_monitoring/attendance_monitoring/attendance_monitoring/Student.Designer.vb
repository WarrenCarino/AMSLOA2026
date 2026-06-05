<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Student
    Inherits System.Windows.Forms.Form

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

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Student))
        sidebar = New Panel()
        pbsettings = New PictureBox()
        lblsettings = New Label()
        pblogout = New PictureBox()
        pbannouncement = New PictureBox()
        pblogs = New PictureBox()
        pbattendance = New PictureBox()
        pbstudents = New PictureBox()
        pbsubscription = New PictureBox()
        pbdashboard = New PictureBox()
        lblannouncement = New Label()
        lbllogout = New Label()
        lbllogs = New Label()
        lblattendance = New Label()
        lblstudents = New Label()
        lblsubscription = New Label()
        lbldashboard = New Label()
        panel2 = New Panel()
        sidebar.SuspendLayout()
        CType(pbsettings, ComponentModel.ISupportInitialize).BeginInit()
        CType(pblogout, ComponentModel.ISupportInitialize).BeginInit()
        CType(pbannouncement, ComponentModel.ISupportInitialize).BeginInit()
        CType(pblogs, ComponentModel.ISupportInitialize).BeginInit()
        CType(pbattendance, ComponentModel.ISupportInitialize).BeginInit()
        CType(pbstudents, ComponentModel.ISupportInitialize).BeginInit()
        CType(pbsubscription, ComponentModel.ISupportInitialize).BeginInit()
        CType(pbdashboard, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' sidebar
        ' 
        sidebar.BackColor = Color.White
        sidebar.Controls.Add(pbsettings)
        sidebar.Controls.Add(lblsettings)
        sidebar.Controls.Add(pblogout)
        sidebar.Controls.Add(pbannouncement)
        sidebar.Controls.Add(pblogs)
        sidebar.Controls.Add(pbattendance)
        sidebar.Controls.Add(pbstudents)
        sidebar.Controls.Add(pbsubscription)
        sidebar.Controls.Add(pbdashboard)
        sidebar.Controls.Add(lblannouncement)
        sidebar.Controls.Add(lbllogout)
        sidebar.Controls.Add(lbllogs)
        sidebar.Controls.Add(lblattendance)
        sidebar.Controls.Add(lblstudents)
        sidebar.Controls.Add(lblsubscription)
        sidebar.Controls.Add(lbldashboard)
        sidebar.Location = New Point(0, 53)
        sidebar.Name = "sidebar"
        sidebar.Size = New Size(153, 474)
        sidebar.TabIndex = 0
        ' 
        ' pbsettings
        ' 
        pbsettings.BackgroundImage = CType(resources.GetObject("pbsettings.BackgroundImage"), Image)
        pbsettings.BackgroundImageLayout = ImageLayout.Stretch
        pbsettings.Location = New Point(12, 330)
        pbsettings.Name = "pbsettings"
        pbsettings.Size = New Size(28, 22)
        pbsettings.TabIndex = 11
        pbsettings.TabStop = False
        ' 
        ' lblsettings
        ' 
        lblsettings.AutoSize = True
        lblsettings.BackColor = Color.Transparent
        lblsettings.Font = New Font("Segoe UI", 8.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblsettings.ForeColor = Color.FromArgb(CByte(23), CByte(99), CByte(207))
        lblsettings.Location = New Point(46, 332)
        lblsettings.Name = "lblsettings"
        lblsettings.Size = New Size(53, 15)
        lblsettings.TabIndex = 10
        lblsettings.Text = "Settings"
        ' 
        ' pblogout
        ' 
        pblogout.BackgroundImage = CType(resources.GetObject("pblogout.BackgroundImage"), Image)
        pblogout.BackgroundImageLayout = ImageLayout.Stretch
        pblogout.Location = New Point(12, 382)
        pblogout.Name = "pblogout"
        pblogout.Size = New Size(28, 22)
        pblogout.TabIndex = 9
        pblogout.TabStop = False
        ' 
        ' pbannouncement
        ' 
        pbannouncement.BackgroundImage = CType(resources.GetObject("pbannouncement.BackgroundImage"), Image)
        pbannouncement.BackgroundImageLayout = ImageLayout.Stretch
        pbannouncement.Location = New Point(12, 278)
        pbannouncement.Name = "pbannouncement"
        pbannouncement.Size = New Size(28, 22)
        pbannouncement.TabIndex = 8
        pbannouncement.TabStop = False
        ' 
        ' pblogs
        ' 
        pblogs.BackgroundImage = CType(resources.GetObject("pblogs.BackgroundImage"), Image)
        pblogs.BackgroundImageLayout = ImageLayout.Stretch
        pblogs.Location = New Point(12, 226)
        pblogs.Name = "pblogs"
        pblogs.Size = New Size(28, 22)
        pblogs.TabIndex = 8
        pblogs.TabStop = False
        ' 
        ' pbattendance
        ' 
        pbattendance.BackgroundImage = CType(resources.GetObject("pbattendance.BackgroundImage"), Image)
        pbattendance.BackgroundImageLayout = ImageLayout.Stretch
        pbattendance.Location = New Point(12, 174)
        pbattendance.Name = "pbattendance"
        pbattendance.Size = New Size(28, 22)
        pbattendance.TabIndex = 8
        pbattendance.TabStop = False
        ' 
        ' pbstudents
        ' 
        pbstudents.BackgroundImage = CType(resources.GetObject("pbstudents.BackgroundImage"), Image)
        pbstudents.BackgroundImageLayout = ImageLayout.Stretch
        pbstudents.Location = New Point(12, 70)
        pbstudents.Name = "pbstudents"
        pbstudents.Size = New Size(28, 22)
        pbstudents.TabIndex = 7
        pbstudents.TabStop = False
        ' 
        ' pbsubscription
        ' 
        pbsubscription.BackgroundImageLayout = ImageLayout.Stretch
        pbsubscription.Location = New Point(12, 122)
        pbsubscription.Name = "pbsubscription"
        pbsubscription.Size = New Size(28, 22)
        pbsubscription.TabIndex = 13
        pbsubscription.TabStop = False
        ' 
        ' pbdashboard
        ' 
        pbdashboard.BackgroundImage = CType(resources.GetObject("pbdashboard.BackgroundImage"), Image)
        pbdashboard.BackgroundImageLayout = ImageLayout.Stretch
        pbdashboard.Location = New Point(12, 18)
        pbdashboard.Name = "pbdashboard"
        pbdashboard.Size = New Size(28, 22)
        pbdashboard.TabIndex = 1
        pbdashboard.TabStop = False
        ' 
        ' lblannouncement
        ' 
        lblannouncement.AutoSize = True
        lblannouncement.BackColor = Color.Transparent
        lblannouncement.Font = New Font("Segoe UI", 8.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblannouncement.ForeColor = Color.FromArgb(CByte(23), CByte(99), CByte(207))
        lblannouncement.Location = New Point(46, 280)
        lblannouncement.Name = "lblannouncement"
        lblannouncement.Size = New Size(93, 15)
        lblannouncement.TabIndex = 6
        lblannouncement.Text = "Announcement"
        ' 
        ' lbllogout
        ' 
        lbllogout.AutoSize = True
        lbllogout.BackColor = Color.Transparent
        lbllogout.Font = New Font("Segoe UI", 8.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lbllogout.ForeColor = Color.FromArgb(CByte(23), CByte(99), CByte(207))
        lbllogout.Location = New Point(46, 384)
        lbllogout.Name = "lbllogout"
        lbllogout.Size = New Size(46, 15)
        lbllogout.TabIndex = 5
        lbllogout.Text = "Logout"
        ' 
        ' lbllogs
        ' 
        lbllogs.AutoSize = True
        lbllogs.BackColor = Color.Transparent
        lbllogs.Font = New Font("Segoe UI", 8.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lbllogs.ForeColor = Color.FromArgb(CByte(23), CByte(99), CByte(207))
        lbllogs.Location = New Point(46, 228)
        lbllogs.Name = "lbllogs"
        lbllogs.Size = New Size(112, 15)
        lbllogs.TabIndex = 4
        lbllogs.Text = "Report Generation"
        ' 
        ' lblattendance
        ' 
        lblattendance.AutoSize = True
        lblattendance.BackColor = Color.Transparent
        lblattendance.Font = New Font("Segoe UI", 8.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblattendance.ForeColor = Color.FromArgb(CByte(23), CByte(99), CByte(207))
        lblattendance.Location = New Point(46, 176)
        lblattendance.Name = "lblattendance"
        lblattendance.Size = New Size(32, 15)
        lblattendance.TabIndex = 3
        lblattendance.Text = "Logs"
        ' 
        ' lblstudents
        ' 
        lblstudents.AutoSize = True
        lblstudents.BackColor = Color.Transparent
        lblstudents.Font = New Font("Segoe UI", 8.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblstudents.ForeColor = Color.FromArgb(CByte(23), CByte(99), CByte(207))
        lblstudents.Location = New Point(46, 72)
        lblstudents.Name = "lblstudents"
        lblstudents.Size = New Size(57, 15)
        lblstudents.TabIndex = 2
        lblstudents.Text = "Students"
        ' 
        ' lblsubscription
        ' 
        lblsubscription.AutoSize = True
        lblsubscription.BackColor = Color.Transparent
        lblsubscription.Font = New Font("Segoe UI", 8.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblsubscription.ForeColor = Color.FromArgb(CByte(23), CByte(99), CByte(207))
        lblsubscription.Location = New Point(46, 124)
        lblsubscription.Name = "lblsubscription"
        lblsubscription.Size = New Size(76, 15)
        lblsubscription.TabIndex = 12
        lblsubscription.Text = "Subscription"
        ' 
        ' lbldashboard
        ' 
        lbldashboard.AutoSize = True
        lbldashboard.BackColor = Color.Transparent
        lbldashboard.Font = New Font("Segoe UI", 8.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lbldashboard.ForeColor = Color.FromArgb(CByte(23), CByte(99), CByte(207))
        lbldashboard.Location = New Point(46, 20)
        lbldashboard.Name = "lbldashboard"
        lbldashboard.Size = New Size(66, 15)
        lbldashboard.TabIndex = 1
        lbldashboard.Text = "Dashboard"
        ' 
        ' panel2
        ' 
        panel2.Location = New Point(153, 53)
        panel2.Name = "panel2"
        panel2.Size = New Size(747, 474)
        panel2.TabIndex = 1
        ' 
        ' Student
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = SystemColors.ActiveCaptionText
        BackgroundImage = CType(resources.GetObject("$this.BackgroundImage"), Image)
        BackgroundImageLayout = ImageLayout.Stretch
        ClientSize = New Size(900, 527)
        Controls.Add(panel2)
        Controls.Add(sidebar)
        MinimumSize = New Size(898, 527)
        Name = "Student"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Student"
        sidebar.ResumeLayout(False)
        sidebar.PerformLayout()
        CType(pbsettings, ComponentModel.ISupportInitialize).EndInit()
        CType(pblogout, ComponentModel.ISupportInitialize).EndInit()
        CType(pbannouncement, ComponentModel.ISupportInitialize).EndInit()
        CType(pblogs, ComponentModel.ISupportInitialize).EndInit()
        CType(pbattendance, ComponentModel.ISupportInitialize).EndInit()
        CType(pbstudents, ComponentModel.ISupportInitialize).EndInit()
        CType(pbsubscription, ComponentModel.ISupportInitialize).EndInit()
        CType(pbdashboard, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents sidebar As Panel
    Friend WithEvents lbldashboard As Label
    Friend WithEvents lblattendance As Label
    Friend WithEvents lblstudents As Label
    Friend WithEvents lblsubscription As Label
    Friend WithEvents lblannouncement As Label
    Friend WithEvents lbllogout As Label
    Friend WithEvents lbllogs As Label
    Friend WithEvents panel2 As Panel
    Friend WithEvents pbstudents As PictureBox
    Friend WithEvents pbsubscription As PictureBox
    Friend WithEvents pbdashboard As PictureBox
    Friend WithEvents pblogout As PictureBox
    Friend WithEvents pbannouncement As PictureBox
    Friend WithEvents pblogs As PictureBox
    Friend WithEvents pbattendance As PictureBox
    Friend WithEvents pbsettings As PictureBox
    Friend WithEvents lblsettings As Label

End Class