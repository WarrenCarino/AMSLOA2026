<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class logs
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
        dtglogs = New DataGridView()
        Column1 = New DataGridViewTextBoxColumn()
        Column2 = New DataGridViewTextBoxColumn()
        Column4 = New DataGridViewTextBoxColumn()
        dplogs = New DateTimePicker()
        cboyearlevel = New ReaLTaiizor.Controls.ComboBoxEdit()
        lblfilters = New Label()
        lbltime = New Label()
        lbllogs2 = New Label()
        lbldate = New Label()
        lbllogs = New Label()
        Label1 = New Label()
        btnrefresh = New Button()
        logspanel = New Panel()
        CType(dtglogs, ComponentModel.ISupportInitialize).BeginInit()
        logspanel.SuspendLayout()
        SuspendLayout()

        ' dtglogs
        dtglogs.BorderStyle = BorderStyle.None
        dtglogs.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dtglogs.Columns.AddRange(New DataGridViewColumn() {Column1, Column2, Column4})
        dtglogs.Location = New Point(0, 0)
        dtglogs.Name = "dtglogs"
        dtglogs.Size = New Size(700, 300)
        dtglogs.TabIndex = 22

        ' Column1
        Column1.HeaderText = "NO"
        Column1.Name = "Column1"

        ' Column2
        Column2.HeaderText = "Level/Strand"
        Column2.Name = "Column2"

        ' Column4
        Column4.HeaderText = "Student Count"
        Column4.Name = "Column4"

        ' dplogs
        dplogs.Location = New Point(80, 110)
        dplogs.Name = "dplogs"
        dplogs.Size = New Size(100, 23)
        dplogs.TabIndex = 26

        ' cboyearlevel
        cboyearlevel.BackColor = Color.WhiteSmoke
        cboyearlevel.DrawMode = DrawMode.OwnerDrawFixed
        cboyearlevel.DropDownHeight = 80
        cboyearlevel.DropDownStyle = ComboBoxStyle.DropDownList
        cboyearlevel.Font = New Font("Segoe UI Semibold", 8.0F, FontStyle.Bold)
        cboyearlevel.ForeColor = Color.FromArgb(CByte(23), CByte(99), CByte(207))
        cboyearlevel.FormattingEnabled = True
        cboyearlevel.HoverSelectionColor = Color.White
        cboyearlevel.IntegralHeight = False
        cboyearlevel.ItemHeight = 18
        cboyearlevel.Location = New Point(300, 110)
        cboyearlevel.Name = "cboyearlevel"
        cboyearlevel.Size = New Size(95, 24)
        cboyearlevel.StartIndex = 0
        cboyearlevel.TabIndex = 31

        ' lblfilters
        lblfilters.AutoSize = False
        lblfilters.BackColor = Color.FromArgb(CByte(244), CByte(244), CByte(244))
        lblfilters.Font = New Font("Segoe UI Semibold", 7.5F, FontStyle.Bold)
        lblfilters.ForeColor = Color.FromArgb(CByte(23), CByte(99), CByte(207))
        lblfilters.Location = New Point(206, 110)
        lblfilters.Name = "lblfilters"
        lblfilters.Size = New Size(90, 24)
        lblfilters.TabIndex = 30
        lblfilters.Text = "Level:"
        lblfilters.TextAlign = ContentAlignment.MiddleLeft

        ' lbltime
        lbltime.AutoSize = False
        lbltime.BackColor = Color.FromArgb(CByte(244), CByte(244), CByte(244))
        lbltime.Font = New Font("Segoe UI Semibold", 8.0F, FontStyle.Bold)
        lbltime.ForeColor = Color.FromArgb(CByte(23), CByte(99), CByte(207))
        lbltime.Location = New Point(580, 56)
        lbltime.Name = "lbltime"
        lbltime.Size = New Size(120, 18)
        lbltime.TabIndex = 29
        lbltime.Text = "00:00:00 AM"
        lbltime.TextAlign = ContentAlignment.MiddleRight

        ' lbllogs2
        lbllogs2.AutoSize = False
        lbllogs2.BackColor = Color.FromArgb(CByte(244), CByte(244), CByte(244))
        lbllogs2.Font = New Font("Segoe UI Semibold", 7.5F, FontStyle.Bold)
        lbllogs2.ForeColor = Color.FromArgb(CByte(23), CByte(99), CByte(207))
        lbllogs2.Location = New Point(16, 110)
        lbllogs2.Name = "lbllogs2"
        lbllogs2.Size = New Size(34, 24)
        lbllogs2.TabIndex = 28
        lbllogs2.Text = "Date:"
        lbllogs2.TextAlign = ContentAlignment.MiddleLeft

        ' lbldate
        lbldate.AutoSize = False
        lbldate.BackColor = Color.FromArgb(CByte(244), CByte(244), CByte(244))
        lbldate.Font = New Font("Segoe UI Semibold", 8.0F, FontStyle.Bold)
        lbldate.ForeColor = Color.FromArgb(CByte(23), CByte(99), CByte(207))
        lbldate.Location = New Point(16, 56)
        lbldate.Name = "lbldate"
        lbldate.Size = New Size(200, 18)
        lbldate.TabIndex = 27
        lbldate.Text = "Date"

        ' lbllogs
        lbllogs.AutoSize = False
        lbllogs.BackColor = Color.FromArgb(CByte(244), CByte(244), CByte(244))
        lbllogs.Font = New Font("Segoe UI", 13.0F, FontStyle.Bold)
        lbllogs.ForeColor = Color.FromArgb(CByte(23), CByte(99), CByte(207))
        lbllogs.Location = New Point(16, 8)
        lbllogs.Name = "lbllogs"
        lbllogs.Size = New Size(200, 26)
        lbllogs.TabIndex = 26
        lbllogs.Text = "Report Generation"

        ' Label1
        Label1.AutoSize = True
        Label1.Location = New Point(0, 0)
        Label1.Name = "Label1"
        Label1.Size = New Size(0, 15)
        Label1.TabIndex = 25

        ' btnrefresh
        btnrefresh.BackColor = Color.FromArgb(CByte(23), CByte(99), CByte(207))
        btnrefresh.Cursor = Cursors.Hand
        btnrefresh.FlatAppearance.BorderSize = 0
        btnrefresh.FlatStyle = FlatStyle.Flat
        btnrefresh.Font = New Font("Segoe UI Symbol", 9.0F)
        btnrefresh.ForeColor = Color.White
        btnrefresh.Location = New Point(680, 110)
        btnrefresh.Name = "btnrefresh"
        btnrefresh.Size = New Size(26, 24)
        btnrefresh.TabIndex = 34
        btnrefresh.Text = "↻"
        btnrefresh.UseVisualStyleBackColor = False

        ' logspanel
        logspanel.BackColor = Color.FromArgb(CByte(244), CByte(244), CByte(244))
        logspanel.Controls.Add(dtglogs)
        logspanel.Controls.Add(dplogs)
        logspanel.Controls.Add(cboyearlevel)
        logspanel.Controls.Add(lblfilters)
        logspanel.Controls.Add(lbltime)
        logspanel.Controls.Add(lbllogs2)
        logspanel.Controls.Add(lbldate)
        logspanel.Controls.Add(lbllogs)
        logspanel.Controls.Add(Label1)
        logspanel.Controls.Add(btnrefresh)
        logspanel.Location = New Point(0, 0)
        logspanel.Dock = DockStyle.Fill
        logspanel.Name = "logspanel"
        logspanel.Size = New Size(747, 474)
        logspanel.TabIndex = 33

        ' logs form
        AutoScaleDimensions = New SizeF(7.0F, 15.0F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(747, 474)
        Controls.Add(logspanel)
        FormBorderStyle = FormBorderStyle.None
        Name = "logs"
        Text = "logs"
        CType(dtglogs, ComponentModel.ISupportInitialize).EndInit()
        logspanel.ResumeLayout(False)
        logspanel.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents dtglogs As DataGridView
    Friend WithEvents dplogs As DateTimePicker
    Friend WithEvents cboyearlevel As ReaLTaiizor.Controls.ComboBoxEdit
    Friend WithEvents lblfilters As Label
    Friend WithEvents lbltime As Label
    Friend WithEvents lbllogs2 As Label
    Friend WithEvents lbldate As Label
    Friend WithEvents lbllogs As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents btnrefresh As Button
    Friend WithEvents logspanel As Panel
    Friend WithEvents Column1 As DataGridViewTextBoxColumn
    Friend WithEvents Column2 As DataGridViewTextBoxColumn
    Friend WithEvents Column4 As DataGridViewTextBoxColumn
End Class