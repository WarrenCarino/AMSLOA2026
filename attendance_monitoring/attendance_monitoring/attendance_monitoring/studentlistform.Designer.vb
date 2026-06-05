<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class studentlistform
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
        studentlistpanel = New Panel()
        btnrefresh = New Button()
        cboyearlevel = New ComboBox()
        cbostrand = New ComboBox()
        txtsearch = New TextBox()
        lbltime = New Label()
        lbldate = New Label()
        lblstudentlist = New Label()
        dtgstudentlist = New DataGridView()
        studentlistpanel.SuspendLayout()
        CType(dtgstudentlist, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' studentlistpanel
        ' 
        studentlistpanel.BackColor = Color.FromArgb(CByte(244), CByte(246), CByte(252))
        studentlistpanel.Controls.Add(btnrefresh)
        studentlistpanel.Controls.Add(cboyearlevel)
        studentlistpanel.Controls.Add(cbostrand)
        studentlistpanel.Controls.Add(txtsearch)
        studentlistpanel.Controls.Add(lbltime)
        studentlistpanel.Controls.Add(lbldate)
        studentlistpanel.Controls.Add(lblstudentlist)
        studentlistpanel.Controls.Add(dtgstudentlist)
        studentlistpanel.Dock = DockStyle.Fill
        studentlistpanel.Location = New Point(0, 0)
        studentlistpanel.Name = "studentlistpanel"
        studentlistpanel.Size = New Size(750, 474)
        studentlistpanel.TabIndex = 0
        ' 
        ' btnrefresh
        ' 
        btnrefresh.BackColor = Color.FromArgb(CByte(23), CByte(99), CByte(207))
        btnrefresh.Cursor = Cursors.Hand
        btnrefresh.FlatAppearance.BorderSize = 0
        btnrefresh.FlatStyle = FlatStyle.Flat
        btnrefresh.Font = New Font("Segoe UI Symbol", 10.0F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnrefresh.ForeColor = Color.White
        btnrefresh.Location = New Point(720, 58)
        btnrefresh.Name = "btnrefresh"
        btnrefresh.Size = New Size(26, 24)
        btnrefresh.TabIndex = 7
        btnrefresh.Text = "↻"
        btnrefresh.UseVisualStyleBackColor = False
        ' 
        ' cboyearlevel
        ' 
        cboyearlevel.DropDownStyle = ComboBoxStyle.DropDownList
        cboyearlevel.Font = New Font("Segoe UI", 8.5F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        cboyearlevel.FormattingEnabled = True
        cboyearlevel.Location = New Point(237, 58)
        cboyearlevel.Name = "cboyearlevel"
        cboyearlevel.Size = New Size(106, 24)
        cboyearlevel.TabIndex = 6
        cboyearlevel.Visible = False
        ' 
        ' cbostrand
        ' 
        cbostrand.DropDownStyle = ComboBoxStyle.DropDownList
        cbostrand.Font = New Font("Segoe UI", 8.5F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        cbostrand.FormattingEnabled = True
        cbostrand.Location = New Point(133, 58)
        cbostrand.Name = "cbostrand"
        cbostrand.Size = New Size(98, 24)
        cbostrand.TabIndex = 5
        cbostrand.Visible = False
        ' 
        ' txtsearch
        ' 
        txtsearch.BackColor = Color.White
        txtsearch.BorderStyle = BorderStyle.FixedSingle
        txtsearch.Font = New Font("Segoe UI", 8.5F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtsearch.Location = New Point(10, 58)
        txtsearch.Name = "txtsearch"
        txtsearch.Size = New Size(115, 24)
        txtsearch.TabIndex = 4
        ' 
        ' lbltime
        ' 
        lbltime.Font = New Font("Segoe UI Semibold", 8.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lbltime.ForeColor = Color.FromArgb(CByte(23), CByte(99), CByte(207))
        lbltime.Location = New Point(620, 24)
        lbltime.Name = "lbltime"
        lbltime.Size = New Size(120, 14)
        lbltime.TabIndex = 3
        lbltime.Text = "12:00:00 AM"
        lbltime.TextAlign = ContentAlignment.MiddleRight
        ' 
        ' lbldate
        ' 
        lbldate.AutoSize = False
        lbldate.Font = New Font("Segoe UI Semibold", 7.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lbldate.ForeColor = Color.FromArgb(CByte(23), CByte(99), CByte(207))
        lbldate.Location = New Point(10, 24)
        lbldate.Name = "lbldate"
        lbldate.Size = New Size(200, 14)
        lbldate.TabIndex = 2
        lbldate.Text = "January 01, 2025"
        ' 
        ' lblstudentlist
        ' 
        lblstudentlist.AutoSize = False
        lblstudentlist.Font = New Font("Segoe UI", 12.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblstudentlist.ForeColor = Color.FromArgb(CByte(23), CByte(99), CByte(207))
        lblstudentlist.Location = New Point(10, 8)
        lblstudentlist.Name = "lblstudentlist"
        lblstudentlist.Size = New Size(200, 24)
        lblstudentlist.TabIndex = 1
        lblstudentlist.Text = "Student List"
        ' 
        ' dtgstudentlist
        ' 
        dtgstudentlist.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        dtgstudentlist.ColumnHeadersHeight = 28
        dtgstudentlist.Location = New Point(0, 0)
        dtgstudentlist.Name = "dtgstudentlist"
        dtgstudentlist.Size = New Size(750, 380)
        dtgstudentlist.TabIndex = 0
        dtgstudentlist.RowTemplate.Height = 30
        ' 
        ' studentlistform
        ' 
        AutoScaleDimensions = New SizeF(7.0F, 15.0F)
        AutoScaleMode = AutoScaleMode.None
        BackColor = Color.FromArgb(CByte(244), CByte(246), CByte(252))
        ClientSize = New Size(750, 474)
        Controls.Add(studentlistpanel)
        Font = New Font("Segoe UI", 9.0F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        MinimumSize = New Size(0, 0)
        Name = "studentlistform"
        Text = "Student List"
        studentlistpanel.ResumeLayout(False)
        studentlistpanel.PerformLayout()
        CType(dtgstudentlist, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents studentlistpanel As System.Windows.Forms.Panel
    Friend WithEvents dtgstudentlist As System.Windows.Forms.DataGridView
    Friend WithEvents lblstudentlist As System.Windows.Forms.Label
    Friend WithEvents lbldate As System.Windows.Forms.Label
    Friend WithEvents lbltime As System.Windows.Forms.Label
    Friend WithEvents txtsearch As System.Windows.Forms.TextBox
    Friend WithEvents cbostrand As System.Windows.Forms.ComboBox
    Friend WithEvents cboyearlevel As System.Windows.Forms.ComboBox
    Friend WithEvents btnrefresh As System.Windows.Forms.Button

End Class