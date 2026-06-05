<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class attendanceform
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
        Label1 = New Label()
        btnexport = New Button()
        cboyearlevel = New ReaLTaiizor.Controls.ComboBoxEdit()
        lblfilter = New Label()
        lbltime = New Label()
        lblattendancedate = New Label()
        lbldate = New Label()
        lblattendancelist = New Label()
        dtgattendancelist = New NoScrollBarGrid()
        Column1 = New DataGridViewTextBoxColumn()
        Column2 = New DataGridViewTextBoxColumn()
        Column3 = New DataGridViewTextBoxColumn()
        Column4 = New DataGridViewTextBoxColumn()
        Column5 = New DataGridViewTextBoxColumn()
        Column6 = New DataGridViewTextBoxColumn()
        Column7 = New DataGridViewTextBoxColumn()
        studentlistpanel = New Panel()
        btnrefresh = New Button()
        btnsearch = New Button()
        txtsearch = New TextBox()
        dpattendance2 = New DateTimePicker()
        dpattendance = New DateTimePicker()
        CType(dtgattendancelist, ComponentModel.ISupportInitialize).BeginInit()
        studentlistpanel.SuspendLayout()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(355, 134)
        Label1.Name = "Label1"
        Label1.Size = New Size(0, 15)
        Label1.TabIndex = 0
        ' 
        ' btnexport
        ' 
        btnexport.Location = New Point(890, 137)
        btnexport.Name = "btnexport"
        btnexport.Size = New Size(110, 30)
        btnexport.TabIndex = 23
        btnexport.Text = "⬇ Export"
        btnexport.UseVisualStyleBackColor = True
        ' 
        ' cboyearlevel
        ' 
        cboyearlevel.BackColor = Color.WhiteSmoke
        cboyearlevel.DrawMode = DrawMode.OwnerDrawFixed
        cboyearlevel.DropDownHeight = 100
        cboyearlevel.DropDownStyle = ComboBoxStyle.DropDownList
        cboyearlevel.Font = New Font("Segoe UI Semibold", 14.25F, FontStyle.Bold)
        cboyearlevel.ForeColor = Color.FromArgb(23, 99, 207)
        cboyearlevel.FormattingEnabled = True
        cboyearlevel.HoverSelectionColor = Color.White
        cboyearlevel.IntegralHeight = False
        cboyearlevel.ItemHeight = 20
        cboyearlevel.Items.AddRange(New Object() {"11", "12"})
        cboyearlevel.Location = New Point(1087, 138)
        cboyearlevel.Name = "cboyearlevel"
        cboyearlevel.Size = New Size(118, 26)
        cboyearlevel.StartIndex = 0
        cboyearlevel.TabIndex = 21
        ' 
        ' lblfilter
        ' 
        lblfilter.AutoSize = True
        lblfilter.BackColor = Color.FromArgb(244, 244, 244)
        lblfilter.Font = New Font("Segoe UI Semibold", 14.25F, FontStyle.Bold)
        lblfilter.ForeColor = Color.FromArgb(23, 99, 207)
        lblfilter.Location = New Point(994, 139)
        lblfilter.Name = "lblfilter"
        lblfilter.Size = New Size(82, 25)
        lblfilter.TabIndex = 20
        lblfilter.Text = "Filter by"
        ' 
        ' lbltime
        ' 
        lbltime.AutoSize = True
        lbltime.BackColor = Color.FromArgb(244, 244, 244)
        lbltime.Font = New Font("Segoe UI Semibold", 14.25F, FontStyle.Bold)
        lbltime.ForeColor = Color.FromArgb(23, 99, 207)
        lbltime.Location = New Point(1151, 91)
        lbltime.Name = "lbltime"
        lbltime.Size = New Size(54, 25)
        lbltime.TabIndex = 19
        lbltime.Text = "Time"
        ' 
        ' lblattendancedate
        ' 
        lblattendancedate.AutoSize = True
        lblattendancedate.BackColor = Color.FromArgb(244, 244, 244)
        lblattendancedate.Font = New Font("Segoe UI Semibold", 14.25F, FontStyle.Bold)
        lblattendancedate.ForeColor = Color.FromArgb(23, 99, 207)
        lblattendancedate.Location = New Point(80, 135)
        lblattendancedate.Name = "lblattendancedate"
        lblattendancedate.Size = New Size(53, 25)
        lblattendancedate.TabIndex = 15
        lblattendancedate.Text = "Date"
        ' 
        ' lbldate
        ' 
        lbldate.AutoSize = True
        lbldate.BackColor = Color.FromArgb(244, 244, 244)
        lbldate.Font = New Font("Segoe UI Semibold", 14.25F, FontStyle.Bold)
        lbldate.ForeColor = Color.FromArgb(23, 99, 207)
        lbldate.Location = New Point(70, 91)
        lbldate.Name = "lbldate"
        lbldate.Size = New Size(53, 25)
        lbldate.TabIndex = 14
        lbldate.Text = "Date"
        ' 
        ' lblattendancelist
        ' 
        lblattendancelist.AutoSize = True
        lblattendancelist.BackColor = Color.FromArgb(244, 244, 244)
        lblattendancelist.Font = New Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0)
        lblattendancelist.ForeColor = Color.FromArgb(23, 99, 207)
        lblattendancelist.Location = New Point(59, 42)
        lblattendancelist.Name = "lblattendancelist"
        lblattendancelist.Size = New Size(251, 37)
        lblattendancelist.TabIndex = 13
        lblattendancelist.Text = "Daily Time Record"
        ' 
        ' dtgattendancelist
        ' 
        dtgattendancelist.BorderStyle = BorderStyle.None
        dtgattendancelist.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dtgattendancelist.Columns.AddRange(New DataGridViewColumn() {Column1, Column2, Column3, Column4, Column5, Column6, Column7})
        dtgattendancelist.Location = New Point(75, 193)
        dtgattendancelist.Name = "dtgattendancelist"
        dtgattendancelist.ScrollBars = ScrollBars.Vertical
        dtgattendancelist.Size = New Size(1125, 417)
        dtgattendancelist.TabIndex = 22
        ' 
        ' Column1
        ' 
        Column1.HeaderText = "ID"
        Column1.Name = "Column1"
        ' 
        ' Column2
        ' 
        Column2.HeaderText = " Student Name"
        Column2.Name = "Column2"
        ' 
        ' Column3
        ' 
        Column3.HeaderText = "Year Level"
        Column3.Name = "Column3"
        ' 
        ' Column4
        ' 
        Column4.HeaderText = "Strand"
        Column4.Name = "Column4"
        ' 
        ' Column5
        ' 
        Column5.HeaderText = "Time in"
        Column5.Name = "Column5"
        ' 
        ' Column6
        ' 
        Column6.HeaderText = "Time out"
        Column6.Name = "Column6"
        ' 
        ' Column7
        ' 
        Column7.HeaderText = "Date"
        Column7.Name = "Column7"
        ' 
        ' studentlistpanel
        ' 
        studentlistpanel.BackColor = Color.FromArgb(244, 244, 244)
        studentlistpanel.Controls.Add(btnexport)
        studentlistpanel.Controls.Add(lblfilter)
        studentlistpanel.Controls.Add(btnrefresh)
        studentlistpanel.Controls.Add(btnsearch)
        studentlistpanel.Controls.Add(txtsearch)
        studentlistpanel.Controls.Add(dtgattendancelist)
        studentlistpanel.Controls.Add(dpattendance2)
        studentlistpanel.Controls.Add(dpattendance)
        studentlistpanel.Location = New Point(5, -1)
        studentlistpanel.Name = "studentlistpanel"
        studentlistpanel.Size = New Size(1280, 720)
        studentlistpanel.TabIndex = 24
        ' 
        ' btnrefresh
        ' 
        btnrefresh.Location = New Point(888, 106)
        btnrefresh.Name = "btnrefresh"
        btnrefresh.Size = New Size(110, 30)
        btnrefresh.TabIndex = 30
        btnrefresh.Text = "↻ Refresh"
        btnrefresh.UseVisualStyleBackColor = True
        ' 
        ' btnsearch
        ' 
        btnsearch.Location = New Point(784, 137)
        btnsearch.Name = "btnsearch"
        btnsearch.Size = New Size(98, 30)
        btnsearch.TabIndex = 29
        btnsearch.Text = "Search"
        btnsearch.UseVisualStyleBackColor = True
        ' 
        ' txtsearch
        ' 
        txtsearch.Location = New Point(544, 139)
        txtsearch.Multiline = True
        txtsearch.Name = "txtsearch"
        txtsearch.Size = New Size(228, 28)
        txtsearch.TabIndex = 28
        ' 
        ' dpattendance2
        ' 
        dpattendance2.Location = New Point(356, 141)
        dpattendance2.Name = "dpattendance2"
        dpattendance2.Size = New Size(182, 23)
        dpattendance2.TabIndex = 27
        ' 
        ' dpattendance
        ' 
        dpattendance.Location = New Point(152, 139)
        dpattendance.Name = "dpattendance"
        dpattendance.Size = New Size(182, 23)
        dpattendance.TabIndex = 26
        ' 
        ' attendanceform
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackgroundImageLayout = ImageLayout.Stretch
        ClientSize = New Size(1280, 720)
        Controls.Add(cboyearlevel)
        Controls.Add(lbltime)
        Controls.Add(lblattendancedate)
        Controls.Add(lbldate)
        Controls.Add(lblattendancelist)
        Controls.Add(Label1)
        Controls.Add(studentlistpanel)
        FormBorderStyle = FormBorderStyle.None
        Name = "attendanceform"
        Text = "attendance"
        CType(dtgattendancelist, ComponentModel.ISupportInitialize).EndInit()
        studentlistpanel.ResumeLayout(False)
        studentlistpanel.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents btnexport As Button
    Friend WithEvents cboyearlevel As ReaLTaiizor.Controls.ComboBoxEdit
    Friend WithEvents lblfilter As Label
    Friend WithEvents lbltime As Label
    Friend WithEvents lblattendancedate As Label
    Friend WithEvents lbldate As Label
    Friend WithEvents lblattendancelist As Label
    Friend WithEvents dtgattendancelist As NoScrollBarGrid   ' ← changed from DataGridView
    Friend WithEvents Column1 As DataGridViewTextBoxColumn
    Friend WithEvents Column2 As DataGridViewTextBoxColumn
    Friend WithEvents Column3 As DataGridViewTextBoxColumn
    Friend WithEvents Column4 As DataGridViewTextBoxColumn
    Friend WithEvents Column5 As DataGridViewTextBoxColumn
    Friend WithEvents Column6 As DataGridViewTextBoxColumn
    Friend WithEvents Column7 As DataGridViewTextBoxColumn
    Friend WithEvents studentlistpanel As Panel
    Friend WithEvents dpattendance As DateTimePicker
    Friend WithEvents dpattendance2 As DateTimePicker
    Friend WithEvents btnsearch As Button
    Friend WithEvents txtsearch As TextBox
    Friend WithEvents btnrefresh As Button
End Class