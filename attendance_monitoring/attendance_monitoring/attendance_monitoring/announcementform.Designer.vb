<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class announcementform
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
        dtgannouncement = New DataGridView()
        Column1 = New DataGridViewTextBoxColumn()
        Column2 = New DataGridViewTextBoxColumn()
        Column3 = New DataGridViewTextBoxColumn()
        Column4 = New DataGridViewTextBoxColumn()
        Column5 = New DataGridViewTextBoxColumn()
        dpannouncement = New DateTimePicker()
        lbltime = New Label()
        lbldateannouncement = New Label()
        lbldate = New Label()
        lblannouncement = New Label()
        Label1 = New Label()
        studentlistpanel = New Panel()
        btnclear = New Button()
        btnupdate = New Button()
        btnadd = New Button()
        btnToggleStatus = New Button()
        txtdescription = New TextBox()
        lbldescription = New Label()
        txttitle = New TextBox()
        lbltitle = New Label()
        CType(dtgannouncement, ComponentModel.ISupportInitialize).BeginInit()
        studentlistpanel.SuspendLayout()
        SuspendLayout()
        '
        ' dtgannouncement
        '
        dtgannouncement.BorderStyle = BorderStyle.None
        dtgannouncement.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dtgannouncement.Columns.AddRange(New DataGridViewColumn() {Column1, Column2, Column3, Column4, Column5})
        dtgannouncement.Location = New Point(40, 360)
        dtgannouncement.Name = "dtgannouncement"
        dtgannouncement.Size = New Size(1190, 330)
        dtgannouncement.TabIndex = 22
        '
        ' Column1
        '
        Column1.HeaderText = "ID"
        Column1.Name = "Column1"
        '
        ' Column2
        '
        Column2.HeaderText = "Title"
        Column2.Name = "Column2"
        '
        ' Column3
        '
        Column3.HeaderText = "Date"
        Column3.Name = "Column3"
        '
        ' Column4
        '
        Column4.HeaderText = "Description"
        Column4.Name = "Column4"
        '
        ' Column5
        '
        Column5.HeaderText = "Status"
        Column5.Name = "Column5"
        '
        ' dpannouncement
        '
        dpannouncement.Location = New Point(212, 195)
        dpannouncement.Name = "dpannouncement"
        dpannouncement.Size = New Size(182, 23)
        dpannouncement.TabIndex = 26
        '
        ' lbltime
        '
        lbltime.AutoSize = True
        lbltime.BackColor = Color.FromArgb(CByte(244), CByte(244), CByte(244))
        lbltime.Font = New Font("Segoe UI Semibold", 14.25F, FontStyle.Bold)
        lbltime.ForeColor = Color.FromArgb(CByte(23), CByte(99), CByte(207))
        lbltime.Location = New Point(1146, 92)
        lbltime.Name = "lbltime"
        lbltime.Size = New Size(54, 25)
        lbltime.TabIndex = 29
        lbltime.Text = "Time"
        '
        ' lbldateannouncement
        '
        lbldateannouncement.AutoSize = True
        lbldateannouncement.BackColor = Color.FromArgb(CByte(244), CByte(244), CByte(244))
        lbldateannouncement.Font = New Font("Segoe UI Semibold", 14.25F, FontStyle.Bold)
        lbldateannouncement.ForeColor = Color.FromArgb(CByte(23), CByte(99), CByte(207))
        lbldateannouncement.Location = New Point(40, 195)
        lbldateannouncement.Name = "lbldateannouncement"
        lbldateannouncement.Size = New Size(53, 25)
        lbldateannouncement.TabIndex = 28
        lbldateannouncement.Text = "Date"
        '
        ' lbldate
        '
        lbldate.AutoSize = True
        lbldate.BackColor = Color.FromArgb(CByte(244), CByte(244), CByte(244))
        lbldate.Font = New Font("Segoe UI Semibold", 14.25F, FontStyle.Bold)
        lbldate.ForeColor = Color.FromArgb(CByte(23), CByte(99), CByte(207))
        lbldate.Location = New Point(40, 92)
        lbldate.Name = "lbldate"
        lbldate.Size = New Size(53, 25)
        lbldate.TabIndex = 27
        lbldate.Text = "Date"
        '
        ' lblannouncement
        '
        lblannouncement.AutoSize = True
        lblannouncement.BackColor = Color.FromArgb(CByte(244), CByte(244), CByte(244))
        lblannouncement.Font = New Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblannouncement.ForeColor = Color.FromArgb(CByte(23), CByte(99), CByte(207))
        lblannouncement.Location = New Point(40, 43)
        lblannouncement.Name = "lblannouncement"
        lblannouncement.Size = New Size(224, 37)
        lblannouncement.TabIndex = 26
        lblannouncement.Text = "Announcements"
        '
        ' Label1
        '
        Label1.AutoSize = True
        Label1.Location = New Point(350, 135)
        Label1.Name = "Label1"
        Label1.Size = New Size(0, 15)
        Label1.TabIndex = 25
        '
        ' studentlistpanel
        '
        studentlistpanel.BackColor = Color.FromArgb(CByte(244), CByte(244), CByte(244))
        studentlistpanel.Controls.Add(btnclear)
        studentlistpanel.Controls.Add(btnupdate)
        studentlistpanel.Controls.Add(btnadd)
        studentlistpanel.Controls.Add(btnToggleStatus)
        studentlistpanel.Controls.Add(txtdescription)
        studentlistpanel.Controls.Add(lbldescription)
        studentlistpanel.Controls.Add(txttitle)
        studentlistpanel.Controls.Add(lbltitle)
        studentlistpanel.Controls.Add(dtgannouncement)
        studentlistpanel.Controls.Add(dpannouncement)
        studentlistpanel.Controls.Add(lbldateannouncement)
        studentlistpanel.Location = New Point(0, 0)
        studentlistpanel.Name = "studentlistpanel"
        studentlistpanel.Size = New Size(1280, 720)
        studentlistpanel.TabIndex = 33
        '
        ' btnclear
        '
        btnclear.Location = New Point(1114, 218)
        btnclear.Name = "btnclear"
        btnclear.Size = New Size(98, 34)
        btnclear.TabIndex = 36
        btnclear.Text = "Clear"
        btnclear.UseVisualStyleBackColor = True
        '
        ' btnupdate
        '
        btnupdate.Location = New Point(1114, 175)
        btnupdate.Name = "btnupdate"
        btnupdate.Size = New Size(98, 34)
        btnupdate.TabIndex = 34
        btnupdate.Text = "Update"
        btnupdate.UseVisualStyleBackColor = True
        '
        ' btnadd
        '
        btnadd.Location = New Point(999, 175)
        btnadd.Name = "btnadd"
        btnadd.Size = New Size(98, 34)
        btnadd.TabIndex = 33
        btnadd.Text = "Add"
        btnadd.UseVisualStyleBackColor = True
        '
        ' btnToggleStatus — same size as old Delete button
        '
        btnToggleStatus.Location = New Point(999, 218)
        btnToggleStatus.Name = "btnToggleStatus"
        btnToggleStatus.Size = New Size(98, 34)
        btnToggleStatus.TabIndex = 37
        btnToggleStatus.Text = "Set Inactive"
        btnToggleStatus.BackColor = Color.FromArgb(200, 50, 50)
        btnToggleStatus.ForeColor = Color.White
        btnToggleStatus.FlatStyle = FlatStyle.Flat
        btnToggleStatus.UseVisualStyleBackColor = False
        '
        ' txtdescription
        '
        txtdescription.Location = New Point(212, 270)
        txtdescription.Multiline = True
        txtdescription.Name = "txtdescription"
        txtdescription.Size = New Size(481, 73)
        txtdescription.TabIndex = 32
        '
        ' lbldescription
        '
        lbldescription.AutoSize = True
        lbldescription.BackColor = Color.FromArgb(CByte(244), CByte(244), CByte(244))
        lbldescription.Font = New Font("Segoe UI Semibold", 14.25F, FontStyle.Bold)
        lbldescription.ForeColor = Color.FromArgb(CByte(23), CByte(99), CByte(207))
        lbldescription.Location = New Point(40, 270)
        lbldescription.Name = "lbldescription"
        lbldescription.Size = New Size(110, 25)
        lbldescription.TabIndex = 31
        lbldescription.Text = "Description"
        '
        ' txttitle
        '
        txttitle.Location = New Point(212, 139)
        txttitle.Multiline = True
        txttitle.Name = "txttitle"
        txttitle.Size = New Size(481, 38)
        txttitle.TabIndex = 30
        '
        ' lbltitle
        '
        lbltitle.AutoSize = True
        lbltitle.BackColor = Color.FromArgb(CByte(244), CByte(244), CByte(244))
        lbltitle.Font = New Font("Segoe UI Semibold", 14.25F, FontStyle.Bold)
        lbltitle.ForeColor = Color.FromArgb(CByte(23), CByte(99), CByte(207))
        lbltitle.Location = New Point(40, 143)
        lbltitle.Name = "lbltitle"
        lbltitle.Size = New Size(49, 25)
        lbltitle.TabIndex = 29
        lbltitle.Text = "Title"
        '
        ' announcementform
        '
        AutoScaleDimensions = New SizeF(7.0F, 15.0F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1280, 720)
        Controls.Add(lbltime)
        Controls.Add(lbldate)
        Controls.Add(lblannouncement)
        Controls.Add(Label1)
        Controls.Add(studentlistpanel)
        FormBorderStyle = FormBorderStyle.None
        Name = "announcementform"
        Text = "announcementform"
        CType(dtgannouncement, ComponentModel.ISupportInitialize).EndInit()
        studentlistpanel.ResumeLayout(False)
        studentlistpanel.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents dtgannouncement As DataGridView
    Friend WithEvents dpannouncement As DateTimePicker
    Friend WithEvents lbltime As Label
    Friend WithEvents lbldateannouncement As Label
    Friend WithEvents lbldate As Label
    Friend WithEvents lblannouncement As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents studentlistpanel As Panel
    Friend WithEvents txtdescription As TextBox
    Friend WithEvents lbldescription As Label
    Friend WithEvents txttitle As TextBox
    Friend WithEvents lbltitle As Label
    Friend WithEvents btnclear As Button
    Friend WithEvents btnupdate As Button
    Friend WithEvents btnadd As Button
    Friend WithEvents btnToggleStatus As Button
    Friend WithEvents Column1 As DataGridViewTextBoxColumn
    Friend WithEvents Column2 As DataGridViewTextBoxColumn
    Friend WithEvents Column3 As DataGridViewTextBoxColumn
    Friend WithEvents Column4 As DataGridViewTextBoxColumn
    Friend WithEvents Column5 As DataGridViewTextBoxColumn
End Class