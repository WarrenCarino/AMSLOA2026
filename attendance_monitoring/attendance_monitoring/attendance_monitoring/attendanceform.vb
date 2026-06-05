Imports MySql.Data.MySqlClient
Imports System.Drawing.Drawing2D
' ── REQUIRED NuGet package: ClosedXML (Install-Package ClosedXML) ──
Imports ClosedXML.Excel

Public Class attendanceform

    Private WithEvents tmrClock As New Timer()
    Private pnlGridContainer As Panel
    Private pnlTableWrapper As Panel
    Private hoveredRow As Integer = -1

    ' ── Pagination fields ─────────────────────────────────────────────
    Private _allRows As New List(Of Object())
    Private _currentPage As Integer = 1
    Private _pageSize As Integer = 20
    Private _totalPages As Integer = 1
    Private pnlPagination As Panel
    Private lblPageInfo As Label
    Private btnPrevPage As Button
    Private btnNextPage As Button
    Private btnFirstPage As Button
    Private btnLastPage As Button

    ' ── Palette ───────────────────────────────────────────────────────
    Private ReadOnly clrPrimary As Color = Color.FromArgb(23, 99, 207)
    Private ReadOnly clrPrimaryLight As Color = Color.FromArgb(240, 246, 255)
    Private ReadOnly clrPrimaryMid As Color = Color.FromArgb(214, 230, 255)
    Private ReadOnly clrBorder As Color = Color.FromArgb(228, 235, 248)
    Private ReadOnly clrBodyFg As Color = Color.FromArgb(22, 34, 55)
    Private ReadOnly clrSubFg As Color = Color.FromArgb(100, 116, 139)
    Private ReadOnly clrRowEven As Color = Color.FromArgb(250, 252, 255)

    ' ══════════════════════════════════════════════════════════════════
    '  FORM LOAD
    ' ══════════════════════════════════════════════════════════════════
    Private Sub attendanceform_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.DoubleBuffered = True
        SetStyle(ControlStyles.OptimizedDoubleBuffer Or ControlStyles.AllPaintingInWmPaint, True)

        pnlGridContainer = New Panel()
        pnlGridContainer.BackColor = Color.White
        pnlGridContainer.BorderStyle = BorderStyle.None
        AddHandler pnlGridContainer.Paint, AddressOf pnlGridContainer_Paint
        Me.Controls.Add(pnlGridContainer)

        pnlTableWrapper = New Panel()
        pnlTableWrapper.BackColor = Color.White
        pnlTableWrapper.BorderStyle = BorderStyle.None
        pnlGridContainer.Controls.Add(pnlTableWrapper)
        pnlTableWrapper.Controls.Add(dtgattendancelist)

        pnlGridContainer.BringToFront()

        dtgattendancelist.AutoGenerateColumns = False
        dtgattendancelist.Columns.Clear()

        Dim colID As New DataGridViewTextBoxColumn() With {.Name = "colID", .HeaderText = "ID", .DataPropertyName = "ID", .MinimumWidth = 40, .FillWeight = 50, .AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill}
        Dim colName As New DataGridViewTextBoxColumn() With {.Name = "colName", .HeaderText = "STUDENT NAME", .DataPropertyName = "Student Name", .MinimumWidth = 100, .FillWeight = 200, .AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill}
        Dim colYear As New DataGridViewTextBoxColumn() With {.Name = "colYear", .HeaderText = "YEAR LEVEL", .DataPropertyName = "Year Level", .MinimumWidth = 60, .FillWeight = 80, .AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill}
        Dim colStrand As New DataGridViewTextBoxColumn() With {.Name = "colStrand", .HeaderText = "STRAND", .DataPropertyName = "Strand", .MinimumWidth = 60, .FillWeight = 80, .AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill}
        Dim colTimeIn As New DataGridViewTextBoxColumn() With {.Name = "colTimeIn", .HeaderText = "TIME IN", .DataPropertyName = "Time In", .MinimumWidth = 60, .FillWeight = 90, .AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill}
        Dim colTimeOut As New DataGridViewTextBoxColumn() With {.Name = "colTimeOut", .HeaderText = "TIME OUT", .DataPropertyName = "Time Out", .MinimumWidth = 60, .FillWeight = 90, .AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill}
        Dim colDate As New DataGridViewTextBoxColumn() With {.Name = "colDate", .HeaderText = "DATE", .DataPropertyName = "Date", .MinimumWidth = 80, .FillWeight = 100, .AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill}

        dtgattendancelist.Columns.AddRange(colID, colName, colYear, colStrand, colTimeIn, colTimeOut, colDate)
        dtgattendancelist.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill

        For Each col As DataGridViewColumn In dtgattendancelist.Columns
            col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
            col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
            col.SortMode = DataGridViewColumnSortMode.NotSortable
        Next

        AddHandler dtgattendancelist.MouseMove, AddressOf Grid_MouseMove
        AddHandler dtgattendancelist.MouseLeave, AddressOf Grid_MouseLeave
        AddHandler dtgattendancelist.RowPrePaint, AddressOf Grid_RowPrePaint

        For Each dp As DateTimePicker In {dpattendance, dpattendance2}
            dp.Format = DateTimePickerFormat.Custom
            dp.CustomFormat = "MM/dd/yyyy"
            dp.CalendarForeColor = clrPrimary
            dp.CalendarTitleBackColor = clrPrimary
            dp.CalendarTitleForeColor = Color.White
            dp.CalendarMonthBackground = Color.White
            dp.ForeColor = clrPrimary
        Next

        Try
            Using conn As MySqlConnection = General.GetConnection()
                conn.Open()
                Dim cmdRange As New MySqlCommand(
                    "SELECT MIN(ATTENDANCE_DATE), MAX(ATTENDANCE_DATE) FROM attendance_table", conn)
                Dim rdr As MySqlDataReader = cmdRange.ExecuteReader()
                If rdr.Read() AndAlso Not rdr.IsDBNull(0) Then
                    dpattendance.Value = rdr.GetDateTime(0)
                    dpattendance2.Value = rdr.GetDateTime(1)
                Else
                    dpattendance.Value = DateTime.Now
                    dpattendance2.Value = DateTime.Now
                End If
                rdr.Close()
            End Using
        Catch
            dpattendance.Value = DateTime.Now
            dpattendance2.Value = DateTime.Now
        End Try

        AddHandler Me.Resize, AddressOf attendanceform_Resize
        RepositionControls()
        PopulateYearLevels()

        tmrClock.Interval = 1000
        tmrClock.Start()

        StyleSearchControls()
        BuildPaginationBar()
        SetDoubleBuffered(studentlistpanel)
        SetDoubleBuffered(pnlGridContainer)
        SetDoubleBuffered(pnlTableWrapper)
        SetDoubleBuffered(pnlPagination)

        LoadAttendanceData()
    End Sub

    ' ══════════════════════════════════════════════════════════════════
    '  REFRESH BUTTON
    ' ══════════════════════════════════════════════════════════════════
    Private Sub btnrefresh_Click(sender As Object, e As EventArgs) Handles btnrefresh.Click
        txtsearch.Clear()
        _currentPage = 1
        LoadAttendanceData()
    End Sub

    Private Sub btnrefresh_Paint(sender As Object, e As PaintEventArgs) Handles btnrefresh.Paint
        DrawRoundedButton(e, btnrefresh, btnrefresh.BackColor)
    End Sub

    Private Sub btnrefresh_MouseEnter(sender As Object, e As EventArgs) Handles btnrefresh.MouseEnter
        btnrefresh.BackColor = Color.FromArgb(18, 80, 170)
        btnrefresh.Invalidate()
    End Sub

    Private Sub btnrefresh_MouseLeave(sender As Object, e As EventArgs) Handles btnrefresh.MouseLeave
        btnrefresh.BackColor = clrPrimary
        btnrefresh.Invalidate()
    End Sub

    ' ══════════════════════════════════════════════════════════════════
    '  PAGINATION CORE
    ' ══════════════════════════════════════════════════════════════════
    Private Sub StoreAllRowsAndRefresh()
        _allRows.Clear()
        If dtgattendancelist.DataSource IsNot Nothing Then
            Dim dt As DataTable = TryCast(dtgattendancelist.DataSource, DataTable)
            If dt IsNot Nothing Then
                For Each dr As DataRow In dt.Rows
                    Dim cells(dtgattendancelist.Columns.Count - 1) As Object
                    For i As Integer = 0 To dtgattendancelist.Columns.Count - 1
                        Dim col As DataGridViewColumn = dtgattendancelist.Columns(i)
                        If col.DataPropertyName <> "" AndAlso dt.Columns.Contains(col.DataPropertyName) Then
                            cells(i) = dr(col.DataPropertyName)
                        End If
                    Next
                    _allRows.Add(cells)
                Next
                _currentPage = 1
                RenderCurrentPage()
                Return
            End If
        End If
        For Each row As DataGridViewRow In dtgattendancelist.Rows
            Dim cells(dtgattendancelist.Columns.Count - 1) As Object
            For i As Integer = 0 To dtgattendancelist.Columns.Count - 1
                cells(i) = row.Cells(i).Value
            Next
            _allRows.Add(cells)
        Next
        _currentPage = 1
        RenderCurrentPage()
    End Sub

    Private Sub EnsureColumns()
        If dtgattendancelist.Columns.Count > 0 Then Exit Sub
        dtgattendancelist.AutoGenerateColumns = False
        Dim colID As New DataGridViewTextBoxColumn() With {.Name = "colID", .HeaderText = "ID", .DataPropertyName = "ID", .MinimumWidth = 40, .FillWeight = 50, .AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill}
        Dim colName As New DataGridViewTextBoxColumn() With {.Name = "colName", .HeaderText = "STUDENT NAME", .DataPropertyName = "Student Name", .MinimumWidth = 100, .FillWeight = 200, .AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill}
        Dim colYear As New DataGridViewTextBoxColumn() With {.Name = "colYear", .HeaderText = "YEAR LEVEL", .DataPropertyName = "Year Level", .MinimumWidth = 60, .FillWeight = 80, .AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill}
        Dim colStrand As New DataGridViewTextBoxColumn() With {.Name = "colStrand", .HeaderText = "STRAND", .DataPropertyName = "Strand", .MinimumWidth = 60, .FillWeight = 80, .AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill}
        Dim colTimeIn As New DataGridViewTextBoxColumn() With {.Name = "colTimeIn", .HeaderText = "TIME IN", .DataPropertyName = "Time In", .MinimumWidth = 60, .FillWeight = 90, .AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill}
        Dim colTimeOut As New DataGridViewTextBoxColumn() With {.Name = "colTimeOut", .HeaderText = "TIME OUT", .DataPropertyName = "Time Out", .MinimumWidth = 60, .FillWeight = 90, .AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill}
        Dim colDate As New DataGridViewTextBoxColumn() With {.Name = "colDate", .HeaderText = "DATE", .DataPropertyName = "Date", .MinimumWidth = 80, .FillWeight = 100, .AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill}
        dtgattendancelist.Columns.AddRange(colID, colName, colYear, colStrand, colTimeIn, colTimeOut, colDate)
        dtgattendancelist.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        For Each col As DataGridViewColumn In dtgattendancelist.Columns
            col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
            col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
            col.SortMode = DataGridViewColumnSortMode.NotSortable
        Next
    End Sub

    Private Sub RenderCurrentPage()
        If _allRows.Count = 0 Then
            _totalPages = 1
        Else
            _totalPages = CInt(Math.Ceiling(_allRows.Count / _pageSize))
        End If
        If _currentPage < 1 Then _currentPage = 1
        If _currentPage > _totalPages Then _currentPage = _totalPages

        Dim startIdx As Integer = (_currentPage - 1) * _pageSize
        Dim endIdx As Integer = Math.Min(startIdx + _pageSize - 1, _allRows.Count - 1)

        dtgattendancelist.DataSource = Nothing
        EnsureColumns()
        dtgattendancelist.SuspendLayout()
        dtgattendancelist.Rows.Clear()

        Dim scale As Single = Math.Min(Me.ClientSize.Width / 1920.0F, Me.ClientSize.Height / 1080.0F)
        Dim rowH As Integer = Math.Max(44, CInt(62 * scale))
        dtgattendancelist.RowTemplate.Height = rowH

        For i As Integer = startIdx To endIdx
            Dim cells As Object() = _allRows(i)
            Dim newIdx As Integer = dtgattendancelist.Rows.Add()
            dtgattendancelist.Rows(newIdx).Height = rowH
            For c As Integer = 0 To dtgattendancelist.Columns.Count - 1
                If c < cells.Length Then dtgattendancelist.Rows(newIdx).Cells(c).Value = cells(c)
            Next
        Next
        dtgattendancelist.ResumeLayout()
        UpdatePaginationControls()
    End Sub

    Private Sub GoToPage(pageNumber As Integer)
        If pageNumber < 1 Then pageNumber = 1
        If pageNumber > _totalPages Then pageNumber = _totalPages
        _currentPage = pageNumber
        RenderCurrentPage()
    End Sub

    Private Sub UpdatePaginationControls()
        If lblPageInfo Is Nothing Then Exit Sub
        Dim startItem As Integer = If(_allRows.Count = 0, 0, (_currentPage - 1) * _pageSize + 1)
        Dim endItem As Integer = Math.Min(_currentPage * _pageSize, _allRows.Count)
        lblPageInfo.Text = String.Format("Page {0} of {1} ",
                                         _currentPage, _totalPages, startItem, endItem, _allRows.Count)
        Dim canPrev As Boolean = (_currentPage > 1)
        Dim canNext As Boolean = (_currentPage < _totalPages)
        btnFirstPage.Enabled = canPrev
        btnPrevPage.Enabled = canPrev
        btnNextPage.Enabled = canNext
        btnLastPage.Enabled = canNext
        btnFirstPage.ForeColor = If(canPrev, clrPrimary, Color.FromArgb(180, 200, 230))
        btnPrevPage.ForeColor = If(canPrev, clrPrimary, Color.FromArgb(180, 200, 230))
        btnNextPage.ForeColor = If(canNext, clrPrimary, Color.FromArgb(180, 200, 230))
        btnLastPage.ForeColor = If(canNext, clrPrimary, Color.FromArgb(180, 200, 230))
        Me.Text = "Attendance — " & _allRows.Count & " row(s)  |  Page " & _currentPage & " of " & _totalPages
    End Sub

    ' ══════════════════════════════════════════════════════════════════
    '  BUILD PAGINATION BAR
    ' ══════════════════════════════════════════════════════════════════
    Private Sub BuildPaginationBar()
        If pnlPagination IsNot Nothing Then
            pnlGridContainer.Controls.Remove(pnlPagination)
            pnlPagination.Dispose()
        End If

        Dim barH As Integer = 52
        pnlPagination = New Panel()
        pnlPagination.BackColor = Color.FromArgb(250, 252, 255)
        pnlPagination.Height = barH

        AddHandler pnlPagination.Paint,
            Sub(s As Object, ev As PaintEventArgs)
                Using p As New Pen(Color.FromArgb(220, 230, 245), 1)
                    ev.Graphics.DrawLine(p, 0, 0, pnlPagination.Width, 0)
                End Using
                ev.Graphics.SmoothingMode = SmoothingMode.AntiAlias
                If btnFirstPage IsNot Nothing AndAlso btnPrevPage IsNot Nothing Then
                    Dim leftRect As New Rectangle(btnFirstPage.Left - 2, btnFirstPage.Top - 2,
                                                  btnFirstPage.Width + btnPrevPage.Width + 6, btnFirstPage.Height + 4)
                    DrawPill(ev.Graphics, leftRect)
                    Using divPen As New Pen(Color.FromArgb(210, 225, 245), 1)
                        ev.Graphics.DrawLine(divPen, btnFirstPage.Right, btnFirstPage.Top + 5,
                                                     btnFirstPage.Right, btnFirstPage.Bottom - 5)
                    End Using
                End If
                If btnNextPage IsNot Nothing AndAlso btnLastPage IsNot Nothing Then
                    Dim rightRect As New Rectangle(btnNextPage.Left - 2, btnNextPage.Top - 2,
                                                   btnNextPage.Width + btnLastPage.Width + 6, btnNextPage.Height + 4)
                    DrawPill(ev.Graphics, rightRect)
                    Using divPen2 As New Pen(Color.FromArgb(210, 225, 245), 1)
                        ev.Graphics.DrawLine(divPen2, btnNextPage.Right, btnNextPage.Top + 5,
                                                      btnNextPage.Right, btnNextPage.Bottom - 5)
                    End Using
                End If
            End Sub

        Dim btnW As Integer = 36
        Dim btnH As Integer = 32
        Dim btnFont As New Font("Segoe UI", 9.5F, FontStyle.Bold)

        Dim MakeBtn As Func(Of String, Button) =
            Function(txt As String) As Button
                Dim b As New Button()
                b.Text = txt
                b.FlatStyle = FlatStyle.Flat
                b.FlatAppearance.BorderSize = 0
                b.FlatAppearance.BorderColor = Color.White
                b.FlatAppearance.MouseOverBackColor = Color.FromArgb(235, 244, 255)
                b.FlatAppearance.MouseDownBackColor = Color.FromArgb(210, 230, 255)
                b.Size = New Size(btnW, btnH)
                b.Font = btnFont
                b.Cursor = Cursors.Hand
                b.BackColor = Color.White
                b.ForeColor = clrPrimary
                b.TextAlign = ContentAlignment.MiddleCenter
                b.UseVisualStyleBackColor = False
                Return b
            End Function

        btnFirstPage = MakeBtn("«")
        btnPrevPage = MakeBtn("‹")
        btnNextPage = MakeBtn("›")
        btnLastPage = MakeBtn("»")

        lblPageInfo = New Label()
        lblPageInfo.AutoSize = False
        lblPageInfo.Width = 260
        lblPageInfo.Height = btnH
        lblPageInfo.TextAlign = ContentAlignment.MiddleCenter
        lblPageInfo.Font = New Font("Segoe UI Semibold", 8.5F, FontStyle.Bold)
        lblPageInfo.ForeColor = clrPrimary
        lblPageInfo.BackColor = Color.Transparent
        lblPageInfo.Text = "Page 1 of 1"

        AddHandler btnFirstPage.Click, Sub(s, ev) GoToPage(1)
        AddHandler btnPrevPage.Click, Sub(s, ev) GoToPage(_currentPage - 1)
        AddHandler btnNextPage.Click, Sub(s, ev) GoToPage(_currentPage + 1)
        AddHandler btnLastPage.Click, Sub(s, ev) GoToPage(_totalPages)

        pnlPagination.Controls.AddRange({btnFirstPage, btnPrevPage, lblPageInfo, btnNextPage, btnLastPage})
        pnlGridContainer.Controls.Add(pnlPagination)

        PositionPaginationBar()
        UpdatePaginationControls()
    End Sub

    Private Sub DrawPill(g As Graphics, rect As Rectangle)
        Dim r As Integer = 8
        Dim gp As New GraphicsPath()
        gp.AddArc(rect.X, rect.Y, r * 2, r * 2, 180, 90)
        gp.AddArc(rect.Right - r * 2, rect.Y, r * 2, r * 2, 270, 90)
        gp.AddArc(rect.Right - r * 2, rect.Bottom - r * 2, r * 2, r * 2, 0, 90)
        gp.AddArc(rect.X, rect.Bottom - r * 2, r * 2, r * 2, 90, 90)
        gp.CloseFigure()
        g.FillPath(Brushes.White, gp)
        Using pen As New Pen(Color.FromArgb(210, 225, 245), 1.2F)
            g.DrawPath(pen, gp)
        End Using
    End Sub

    Private Sub PositionPaginationBar()
        If pnlPagination Is Nothing OrElse pnlGridContainer Is Nothing Then Exit Sub
        Dim barH As Integer = 52
        Dim W As Integer = pnlGridContainer.Width

        pnlPagination.Left = 0
        pnlPagination.Top = pnlGridContainer.Height - barH
        pnlPagination.Width = W
        pnlPagination.Height = barH
        pnlPagination.BringToFront()

        pnlTableWrapper.Height = pnlGridContainer.Height - barH
        dtgattendancelist.Height = pnlTableWrapper.Height

        Dim sidePad As Integer = 16
        Dim midY As Integer = (barH - btnFirstPage.Height) \ 2

        btnFirstPage.Location = New Point(sidePad, midY)
        btnPrevPage.Location = New Point(sidePad + btnFirstPage.Width, midY)
        btnLastPage.Location = New Point(W - sidePad - btnLastPage.Width, midY)
        btnNextPage.Location = New Point(btnLastPage.Left - btnNextPage.Width, midY)
        lblPageInfo.Location = New Point((W - lblPageInfo.Width) \ 2, midY)

        pnlPagination.Invalidate()
    End Sub

    ' ══════════════════════════════════════════════════════════════════
    '  SEARCH
    ' ══════════════════════════════════════════════════════════════════
    Private Sub SearchAttendance()
        Dim keyword As String = txtsearch.Text.Trim().ToLower()
        If String.IsNullOrEmpty(keyword) Then
            _currentPage = 1
            RenderCurrentPage()
            Me.Text = "Attendance — " & _allRows.Count & " row(s) loaded"
            Return
        End If
        Dim filtered As New List(Of Object())
        For Each cells As Object() In _allRows
            For Each cell As Object In cells
                If cell IsNot Nothing AndAlso cell.ToString().ToLower().Contains(keyword) Then
                    filtered.Add(cells)
                    Exit For
                End If
            Next
        Next
        Dim backup As List(Of Object()) = _allRows
        _allRows = filtered
        _currentPage = 1
        RenderCurrentPage()
        _allRows = backup
        If lblPageInfo IsNot Nothing Then
            lblPageInfo.Text = String.Format("{0} result(s) for ""{1}""", filtered.Count, txtsearch.Text.Trim())
        End If
        Me.Text = "Attendance — " & filtered.Count & " row(s) found for """ & txtsearch.Text.Trim() & """"
    End Sub

    Private Sub btnsearch_Click(sender As Object, e As EventArgs) Handles btnsearch.Click
        SearchAttendance()
    End Sub

    Private Sub txtsearch_KeyDown(sender As Object, e As KeyEventArgs) Handles txtsearch.KeyDown
        If e.KeyCode = Keys.Enter Then
            SearchAttendance()
            e.SuppressKeyPress = True
        ElseIf e.KeyCode = Keys.Escape Then
            txtsearch.Clear()
            SearchAttendance()
            e.SuppressKeyPress = True
        End If
    End Sub

    Private Sub txtsearch_Enter(sender As Object, e As EventArgs) Handles txtsearch.Enter
        txtsearch.SelectAll()
    End Sub

    Private Sub StyleSearchControls()
        txtsearch.Font = New Font("Segoe UI", 9.5F)
        txtsearch.ForeColor = clrBodyFg
        txtsearch.BackColor = Color.White

        btnsearch.FlatStyle = FlatStyle.Flat
        btnsearch.FlatAppearance.BorderSize = 0
        btnsearch.BackColor = clrPrimary
        btnsearch.ForeColor = Color.White
        btnsearch.Font = New Font("Segoe UI Semibold", 7.5F, FontStyle.Bold)
        btnsearch.Text = ""
        btnsearch.Cursor = Cursors.Hand

        btnexport.FlatStyle = FlatStyle.Flat
        btnexport.FlatAppearance.BorderSize = 0
        btnexport.BackColor = clrPrimary
        btnexport.ForeColor = Color.White
        btnexport.Font = New Font("Segoe UI Semibold", 7.5F, FontStyle.Bold)
        btnexport.Text = "⬇ Export"
        btnexport.Cursor = Cursors.Hand

        btnrefresh.FlatStyle = FlatStyle.Flat
        btnrefresh.FlatAppearance.BorderSize = 0
        btnrefresh.BackColor = clrPrimary
        btnrefresh.ForeColor = Color.White
        btnrefresh.Font = New Font("Segoe UI Semibold", 7.0F, FontStyle.Bold)
        btnrefresh.Text = "↻ Refresh"
        btnrefresh.Cursor = Cursors.Hand
    End Sub

    Private Sub btnsearch_MouseEnter(sender As Object, e As EventArgs) Handles btnsearch.MouseEnter
        btnsearch.BackColor = Color.FromArgb(18, 80, 170) : btnsearch.Invalidate()
    End Sub

    Private Sub btnsearch_MouseLeave(sender As Object, e As EventArgs) Handles btnsearch.MouseLeave
        btnsearch.BackColor = clrPrimary : btnsearch.Invalidate()
    End Sub

    Private Sub btnsearch_Paint(sender As Object, e As PaintEventArgs) Handles btnsearch.Paint
        Dim radius As Integer = CInt(btnsearch.Height * 0.45F)
        Dim rect As New Rectangle(0, 0, btnsearch.Width - 1, btnsearch.Height - 1)
        Dim path As New GraphicsPath()
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias
        e.Graphics.Clear(btnsearch.Parent.BackColor)
        path.AddArc(rect.X, rect.Y, radius, radius, 180, 90)
        path.AddArc(rect.Right - radius, rect.Y, radius, radius, 270, 90)
        path.AddArc(rect.Right - radius, rect.Bottom - radius, radius, radius, 0, 90)
        path.AddArc(rect.X, rect.Bottom - radius, radius, radius, 90, 90)
        path.CloseFigure()
        e.Graphics.FillPath(New SolidBrush(btnsearch.BackColor), path)
        Dim sf As New StringFormat() With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center}
        TextRenderer.DrawText(e.Graphics, "Search", btnsearch.Font, rect, Color.White,
    TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter Or TextFormatFlags.EndEllipsis)
    End Sub

    ' ══════════════════════════════════════════════════════════════════
    '  CLOCK
    ' ══════════════════════════════════════════════════════════════════
    Private Sub tmrClock_Tick(sender As Object, e As EventArgs) Handles tmrClock.Tick
        Dim newTime As String = DateTime.Now.ToString("hh:mm:ss tt")
        If lbltime.Text <> newTime Then lbltime.Text = newTime
    End Sub
    Private Sub attendanceform_Resize(sender As Object, e As EventArgs)
        If Me.ClientSize.Width = 0 OrElse Me.ClientSize.Height = 0 Then Exit Sub
        RepositionControls()
        PositionPaginationBar()
    End Sub

    Private Sub PopulateYearLevels()
        cboyearlevel.Items.Clear()
        cboyearlevel.Items.Add("All")
        cboyearlevel.Items.Add("11")
        cboyearlevel.Items.Add("12")
        If cboyearlevel.Items.Count > 0 Then cboyearlevel.SelectedIndex = 0
    End Sub

    ' ══════════════════════════════════════════════════════════════════
    '  LOAD ATTENDANCE
    ' ══════════════════════════════════════════════════════════════════
    Private Sub LoadAttendanceData()
        Try
            Using conn As MySqlConnection = General.GetConnection()
                conn.Open()

                Dim fromDate As String = dpattendance.Value.ToString("yyyy-MM-dd")
                Dim toDate As String = dpattendance2.Value.ToString("yyyy-MM-dd")
                Dim yearLevel As String = If(cboyearlevel.SelectedItem IsNot Nothing,
                                             cboyearlevel.SelectedItem.ToString(), "All")

                Dim query As String
                If yearLevel = "All" Then
                    query = "SELECT
                                a.ATTENDANCE_ID           AS ID,
                                s.STUDENT_NAME            AS `Student Name`,
                                s.YEAR_LEVEL              AS `Year Level`,
                                s.STRAND                  AS Strand,
                                a.TIME_IN                 AS `Time In`,
                                IFNULL(a.TIME_OUT, 'N/A') AS `Time Out`,
                                a.ATTENDANCE_DATE         AS `Date`
                             FROM attendance_table a
                             INNER JOIN student_table s ON a.LRN = s.LRN
                             WHERE a.ATTENDANCE_DATE BETWEEN @fromDate AND @toDate
                             ORDER BY a.ATTENDANCE_DATE, a.ATTENDANCE_ID"
                Else
                    query = "SELECT
                                a.ATTENDANCE_ID           AS ID,
                                s.STUDENT_NAME            AS `Student Name`,
                                s.YEAR_LEVEL              AS `Year Level`,
                                s.STRAND                  AS Strand,
                                a.TIME_IN                 AS `Time In`,
                                IFNULL(a.TIME_OUT, 'N/A') AS `Time Out`,
                                a.ATTENDANCE_DATE         AS `Date`
                             FROM attendance_table a
                             INNER JOIN student_table s ON a.LRN = s.LRN
                             WHERE a.ATTENDANCE_DATE BETWEEN @fromDate AND @toDate
                               AND s.YEAR_LEVEL = @yearLevel
                             ORDER BY a.ATTENDANCE_DATE, a.ATTENDANCE_ID"
                End If

                Dim cmd As New MySqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@fromDate", fromDate)
                cmd.Parameters.AddWithValue("@toDate", toDate)
                If yearLevel <> "All" Then cmd.Parameters.AddWithValue("@yearLevel", yearLevel)

                Dim adapter As New MySqlDataAdapter(cmd)
                Dim dt As New DataTable()
                adapter.Fill(dt)

                dtgattendancelist.DataSource = dt
                dtgattendancelist.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
                For Each col As DataGridViewColumn In dtgattendancelist.Columns
                    col.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
                    Select Case col.Name
                        Case "colID" : col.FillWeight = 50
                        Case "colName" : col.FillWeight = 200
                        Case "colYear" : col.FillWeight = 80
                        Case "colStrand" : col.FillWeight = 80
                        Case "colTimeIn" : col.FillWeight = 90
                        Case "colTimeOut" : col.FillWeight = 90
                        Case "colDate" : col.FillWeight = 100
                    End Select
                    col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                    col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
                    col.SortMode = DataGridViewColumnSortMode.NotSortable
                Next
            End Using

            txtsearch.Clear()
            StoreAllRowsAndRefresh()

        Catch ex As Exception
            MessageBox.Show("Error loading attendance data: " & ex.Message,
                            "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub dpattendance_ValueChanged(sender As Object, e As EventArgs) Handles dpattendance.ValueChanged
        LoadAttendanceData()
    End Sub

    Private Sub dpattendance2_ValueChanged(sender As Object, e As EventArgs) Handles dpattendance2.ValueChanged
        LoadAttendanceData()
    End Sub

    Private Sub cboyearlevel_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboyearlevel.SelectedIndexChanged
        LoadAttendanceData()
    End Sub

    ' ══════════════════════════════════════════════════════════════════
    '  REPOSITION CONTROLS
    ' ══════════════════════════════════════════════════════════════════
    Private Sub RepositionControls()
        Dim W As Integer = Me.ClientSize.Width
        Dim H As Integer = Me.ClientSize.Height
        If W < 200 OrElse H < 200 Then Exit Sub

        Dim marginLeft As Integer = 16
        Dim marginRight As Integer = 16
        Dim marginBottom As Integer = 10
        Dim gridRightEdge As Integer = W - marginRight
        Dim cornerRadius As Integer = 10

        ' ── TITLE ROW ─────────────────────────────────────────────────
        lblattendancelist.AutoSize = False
        lblattendancelist.Left = marginLeft
        lblattendancelist.Top = 8
        lblattendancelist.Width = 220
        lblattendancelist.Height = 26
        lblattendancelist.Font = New Font("Segoe UI", 13.0F, FontStyle.Bold)
        lblattendancelist.ForeColor = clrPrimary

        ' ── DATE + TIME ROW ───────────────────────────────────────────
        lbldate.AutoSize = False
        lbldate.Text = DateTime.Now.ToString("MMMM dd, yyyy")
        lbldate.Left = marginLeft
        lbldate.Top = lblattendancelist.Bottom + 2
        lbldate.Width = 200
        lbldate.Height = 18
        lbldate.Font = New Font("Segoe UI Semibold", 8.0F, FontStyle.Bold)
        lbldate.ForeColor = clrPrimary

        lbltime.AutoSize = False
        lbltime.Width = 120
        lbltime.Height = 18
        lbltime.Left = gridRightEdge - lbltime.Width
        lbltime.Top = lbldate.Top
        lbltime.Font = New Font("Segoe UI Semibold", 8.0F, FontStyle.Bold)
        lbltime.ForeColor = clrPrimary
        lbltime.TextAlign = ContentAlignment.MiddleRight

        ' ── ROW 1: Date label + pickers + Filter + ComboBox ──────────
        Dim row1Top As Integer = lbldate.Bottom + 6
        Dim ctrlH As Integer = 24

        lblattendancedate.AutoSize = False
        lblattendancedate.Left = marginLeft
        lblattendancedate.Top = row1Top
        lblattendancedate.Width = 32
        lblattendancedate.Height = ctrlH
        lblattendancedate.Font = New Font("Segoe UI Semibold", 7.5F, FontStyle.Bold)
        lblattendancedate.ForeColor = clrPrimary
        lblattendancedate.TextAlign = ContentAlignment.MiddleLeft

        dpattendance.Width = 100
        dpattendance.Left = lblattendancedate.Right + 4
        dpattendance.Top = row1Top + (ctrlH - dpattendance.Height) \ 2
        dpattendance.Font = New Font("Segoe UI", 7.5F)

        dpattendance2.Width = 100
        dpattendance2.Left = dpattendance.Right + 6
        dpattendance2.Top = dpattendance.Top
        dpattendance2.Font = New Font("Segoe UI", 7.5F)

        lblfilter.AutoSize = False
        lblfilter.Width = 46
        lblfilter.Height = ctrlH
        lblfilter.Left = gridRightEdge - 110 - 46 - 4
        lblfilter.Top = row1Top
        lblfilter.Font = New Font("Segoe UI Semibold", 7.5F, FontStyle.Bold)
        lblfilter.ForeColor = clrPrimary
        lblfilter.TextAlign = ContentAlignment.MiddleRight

        cboyearlevel.Width = 110
        cboyearlevel.Height = ctrlH
        cboyearlevel.Left = gridRightEdge - 110
        cboyearlevel.Top = row1Top
        cboyearlevel.Font = New Font("Segoe UI Semibold", 7.5F, FontStyle.Bold)
        cboyearlevel.ForeColor = clrPrimary
        cboyearlevel.DropDownStyle = ComboBoxStyle.DropDownList
        cboyearlevel.DrawMode = DrawMode.OwnerDrawFixed
        cboyearlevel.ItemHeight = 20
        cboyearlevel.DropDownHeight = 90

        ' ── ROW 2: Search + Buttons ───────────────────────────────────
        Dim row2Top As Integer = row1Top + ctrlH + 5
        Dim bW As Integer = 68
        Dim bH As Integer = ctrlH

        txtsearch.Multiline = True
        txtsearch.Width = 180
        txtsearch.Height = bH
        txtsearch.Left = marginLeft
        txtsearch.Top = row2Top
        txtsearch.Font = New Font("Segoe UI", 8.0F)
        txtsearch.ForeColor = clrBodyFg
        txtsearch.BackColor = Color.White
        txtsearch.BorderStyle = BorderStyle.FixedSingle
        txtsearch.TextAlign = HorizontalAlignment.Left

        btnsearch.Width = bW
        btnsearch.Height = bH
        btnsearch.Left = txtsearch.Right + 4
        btnsearch.Top = row2Top
        btnsearch.Font = New Font("Segoe UI Semibold", 7.5F, FontStyle.Bold)
        btnsearch.ForeColor = Color.White
        btnsearch.BackColor = clrPrimary
        btnsearch.FlatStyle = FlatStyle.Flat
        btnsearch.FlatAppearance.BorderSize = 0
        btnsearch.Cursor = Cursors.Hand
        btnsearch.Invalidate()

        btnexport.Width = bW
        btnexport.Height = bH
        btnexport.Left = btnsearch.Right + 4
        btnexport.Top = row2Top
        btnexport.Font = New Font("Segoe UI Semibold", 7.5F, FontStyle.Bold)
        btnexport.ForeColor = Color.White
        btnexport.BackColor = clrPrimary
        btnexport.FlatStyle = FlatStyle.Flat
        btnexport.FlatAppearance.BorderSize = 0
        btnexport.Text = "⬇ Export"
        btnexport.Cursor = Cursors.Hand
        btnexport.Invalidate()

        btnrefresh.Width = bW
        btnrefresh.Height = bH
        btnrefresh.Left = btnexport.Right + 4
        btnrefresh.Top = row2Top
        btnrefresh.Font = New Font("Segoe UI Semibold", 7.5F, FontStyle.Bold)
        btnrefresh.ForeColor = Color.White
        btnrefresh.BackColor = clrPrimary
        btnrefresh.FlatStyle = FlatStyle.Flat
        btnrefresh.FlatAppearance.BorderSize = 0
        btnrefresh.Text = "↻ Refresh"
        btnrefresh.Cursor = Cursors.Hand
        btnrefresh.Invalidate()

        ' ── GRID ──────────────────────────────────────────────────────
        Dim barH As Integer = 42
        Dim gridTop As Integer = row2Top + bH + 8
        Dim gridBottom As Integer = H - marginBottom

        pnlGridContainer.Left = marginLeft
        pnlGridContainer.Top = gridTop
        pnlGridContainer.Width = W - marginLeft - marginRight
        pnlGridContainer.Height = Math.Max(barH + 20, gridBottom - gridTop)
        pnlGridContainer.BackColor = Color.White
        pnlGridContainer.Tag = cornerRadius
        pnlGridContainer.Invalidate()

        pnlTableWrapper.Left = 0
        pnlTableWrapper.Top = 0
        pnlTableWrapper.Width = pnlGridContainer.Width
        pnlTableWrapper.Height = pnlGridContainer.Height - barH
        pnlTableWrapper.BackColor = Color.White

        dtgattendancelist.Left = 0
        dtgattendancelist.Top = 0
        dtgattendancelist.Width = pnlTableWrapper.Width
        dtgattendancelist.Height = pnlTableWrapper.Height

        dtgattendancelist.Font = New Font("Segoe UI", 8.0F)
        dtgattendancelist.EnableHeadersVisualStyles = False
        dtgattendancelist.RowHeadersVisible = False
        dtgattendancelist.BorderStyle = BorderStyle.None
        dtgattendancelist.BackgroundColor = Color.White
        dtgattendancelist.CellBorderStyle = DataGridViewCellBorderStyle.None
        dtgattendancelist.GridColor = clrBorder
        dtgattendancelist.Margin = New Padding(0)
        dtgattendancelist.ColumnHeadersHeight = 32
        dtgattendancelist.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        dtgattendancelist.RowTemplate.Height = 28
        dtgattendancelist.DefaultCellStyle.Font = New Font("Segoe UI", 8.0F)
        dtgattendancelist.DefaultCellStyle.BackColor = Color.White
        dtgattendancelist.DefaultCellStyle.SelectionBackColor = clrPrimaryMid
        dtgattendancelist.DefaultCellStyle.SelectionForeColor = clrPrimary
        dtgattendancelist.AlternatingRowsDefaultCellStyle.BackColor = clrRowEven
        dtgattendancelist.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dtgattendancelist.ReadOnly = True
        dtgattendancelist.AllowUserToAddRows = False
        dtgattendancelist.AllowUserToDeleteRows = False
        dtgattendancelist.MultiSelect = False
        dtgattendancelist.Cursor = Cursors.Hand
    End Sub
    ' ══════════════════════════════════════════════════════════════════
    '  CELL PAINTING
    ' ══════════════════════════════════════════════════════════════════
    Private Sub dtgattendancelist_CellPainting(sender As Object, e As DataGridViewCellPaintingEventArgs) Handles dtgattendancelist.CellPainting
        Dim g As Graphics = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit

        If e.RowIndex < 0 Then
            g.FillRectangle(New SolidBrush(clrPrimary), e.CellBounds)
            If e.ColumnIndex < dtgattendancelist.Columns.Count - 1 Then
                Using sep As New Pen(Color.FromArgb(45, 255, 255, 255), 1)
                    g.DrawLine(sep, e.CellBounds.Right - 1, e.CellBounds.Top + 10,
                                    e.CellBounds.Right - 1, e.CellBounds.Bottom - 10)
                End Using
            End If
            Dim headerText As String = If(e.FormattedValue IsNot Nothing,
                                          e.FormattedValue.ToString().ToUpper(), "")
            Using sf As New StringFormat() With {
                .Alignment = StringAlignment.Center,
                .LineAlignment = StringAlignment.Center,
                .Trimming = StringTrimming.EllipsisCharacter}
                g.DrawString(headerText, New Font("Segoe UI Semibold", 8.0F, FontStyle.Bold),
                             Brushes.White,
                             New Rectangle(e.CellBounds.X + 4, e.CellBounds.Y,
                                           e.CellBounds.Width - 8, e.CellBounds.Height), sf)
            End Using
            e.Handled = True
            Exit Sub
        End If

        Dim isHover As Boolean = (e.RowIndex = hoveredRow)
        Dim isSelected As Boolean = dtgattendancelist.Rows(e.RowIndex).Selected
        Dim isEven As Boolean = (e.RowIndex Mod 2 = 1)

        Dim rowBg As Color
        If isSelected Then
            rowBg = clrPrimaryMid
        ElseIf isHover Then
            rowBg = clrPrimaryLight
        ElseIf isEven Then
            rowBg = clrRowEven
        Else
            rowBg = Color.White
        End If

        g.FillRectangle(New SolidBrush(rowBg), e.CellBounds)

        Using linePen As New Pen(clrBorder, 1)
            g.DrawLine(linePen, e.CellBounds.Left, e.CellBounds.Bottom - 1,
                                e.CellBounds.Right, e.CellBounds.Bottom - 1)
        End Using

        Dim cellVal As String = If(e.FormattedValue IsNot Nothing, e.FormattedValue.ToString(), "")
        Dim fg As Color = If(isSelected, clrPrimary, clrBodyFg)

        Using sf As New StringFormat() With {
            .Alignment = StringAlignment.Center,
            .LineAlignment = StringAlignment.Center,
            .Trimming = StringTrimming.EllipsisCharacter}
            g.DrawString(cellVal, New Font("Segoe UI", 9.0F), New SolidBrush(fg), e.CellBounds, sf)
        End Using

        e.Handled = True
    End Sub

    ' ══════════════════════════════════════════════════════════════════
    '  ROUNDED CONTAINER PAINT
    ' ══════════════════════════════════════════════════════════════════
    Private Sub pnlGridContainer_Paint(sender As Object, e As PaintEventArgs)
        Dim pnl As Panel = DirectCast(sender, Panel)
        Dim radius As Integer = If(pnl.Tag IsNot Nothing, CInt(pnl.Tag), 18)
        Dim rect As New Rectangle(0, 0, pnl.Width - 1, pnl.Height - 1)
        Dim path As New GraphicsPath()
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias
        e.Graphics.Clear(pnl.Parent.BackColor)
        path.AddArc(rect.X, rect.Y, radius * 2, radius * 2, 180, 90)
        path.AddArc(rect.Right - radius * 2, rect.Y, radius * 2, radius * 2, 270, 90)
        path.AddArc(rect.Right - radius * 2, rect.Bottom - radius * 2, radius * 2, radius * 2, 0, 90)
        path.AddArc(rect.X, rect.Bottom - radius * 2, radius * 2, radius * 2, 90, 90)
        path.CloseFigure()
        e.Graphics.FillPath(New SolidBrush(Color.White), path)
        pnl.Region = New Region(path)
    End Sub

    ' ══════════════════════════════════════════════════════════════════
    '  EXPORT BUTTON
    ' ══════════════════════════════════════════════════════════════════
    Private Sub btnexport_Click(sender As Object, e As EventArgs) Handles btnexport.Click
        ExportExcel()
    End Sub

    Private Sub btnexport_Paint(sender As Object, e As PaintEventArgs) Handles btnexport.Paint
        DrawRoundedButton(e, btnexport, btnexport.BackColor)
    End Sub

    Private Sub DrawRoundedButton(e As PaintEventArgs, btn As Button, fillColor As Color)
        Dim radius As Integer = CInt(btn.Height * 0.45F)
        Dim rect As New Rectangle(0, 0, btn.Width - 1, btn.Height - 1)
        Dim path As New GraphicsPath()
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias
        e.Graphics.Clear(btn.Parent.BackColor)
        path.AddArc(rect.X, rect.Y, radius, radius, 180, 90)
        path.AddArc(rect.Right - radius, rect.Y, radius, radius, 270, 90)
        path.AddArc(rect.Right - radius, rect.Bottom - radius, radius, radius, 0, 90)
        path.AddArc(rect.X, rect.Bottom - radius, radius, radius, 90, 90)
        path.CloseFigure()
        e.Graphics.FillPath(New SolidBrush(fillColor), path)
        Dim sf As New StringFormat() With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center}
        e.Graphics.DrawString(btn.Text, btn.Font, Brushes.White, rect, sf)
    End Sub

    Private Sub btnexport_MouseEnter(sender As Object, e As EventArgs) Handles btnexport.MouseEnter
        btnexport.BackColor = Color.FromArgb(18, 80, 170) : btnexport.Invalidate()
    End Sub

    Private Sub btnexport_MouseLeave(sender As Object, e As EventArgs) Handles btnexport.MouseLeave
        btnexport.BackColor = clrPrimary : btnexport.Invalidate()
    End Sub

    ' ══════════════════════════════════════════════════════════════════
    '  EXPORT EXCEL
    ' ══════════════════════════════════════════════════════════════════
    Private Sub ExportExcel()
        Try
            Dim rowsToExport As New List(Of Object())
            Dim searchKeyword As String = txtsearch.Text.Trim()

            If String.IsNullOrWhiteSpace(searchKeyword) Then
                rowsToExport.AddRange(_allRows)
            Else
                Dim keyword As String = searchKeyword.ToLower()
                For Each cells As Object() In _allRows
                    For Each cell As Object In cells
                        If cell IsNot Nothing AndAlso cell.ToString().ToLower().Contains(keyword) Then
                            rowsToExport.Add(cells)
                            Exit For
                        End If
                    Next
                Next
            End If

            If rowsToExport.Count = 0 Then
                MessageBox.Show("No records to export.",
                                "Export", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Exit Sub
            End If

            Dim sfd As New SaveFileDialog()
            sfd.Filter = "Excel Files (*.xlsx)|*.xlsx"
            sfd.FileName = "Attendance_" &
                           dpattendance.Value.ToString("yyyyMMdd") &
                           "_to_" &
                           dpattendance2.Value.ToString("yyyyMMdd") &
                           If(Not String.IsNullOrWhiteSpace(searchKeyword),
                              "_" & searchKeyword, "")

            If sfd.ShowDialog() <> DialogResult.OK Then Exit Sub

            Using wb As New XLWorkbook()
                Dim ws As IXLWorksheet = wb.Worksheets.Add("Attendance")

                Dim xlPrimary As XLColor = XLColor.FromArgb(23, 99, 207)
                Dim xlPrimaryLight As XLColor = XLColor.FromArgb(240, 246, 255)
                Dim xlRowEven As XLColor = XLColor.FromArgb(250, 252, 255)
                Dim xlBorder As XLColor = XLColor.FromArgb(228, 235, 248)
                Dim xlBodyFg As XLColor = XLColor.FromArgb(22, 34, 55)
                Dim xlWhite As XLColor = XLColor.White

                Dim yearLevel As String = If(cboyearlevel.SelectedItem IsNot Nothing,
                                             cboyearlevel.SelectedItem.ToString(), "All")
                Dim totalCols As Integer = dtgattendancelist.Columns.Count
                Dim lastColLetter As String = XLHelper.GetColumnLetterFromNumber(totalCols)

                ws.Range("A1:" & lastColLetter & "1").Merge()
                ws.Cell("A1").Value = "ATTENDANCE REPORT"
                ws.Cell("A1").Style.Font.Bold = True
                ws.Cell("A1").Style.Font.FontSize = 16
                ws.Cell("A1").Style.Font.FontColor = xlWhite
                ws.Cell("A1").Style.Fill.BackgroundColor = xlPrimary
                ws.Cell("A1").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center
                ws.Cell("A1").Style.Alignment.Vertical = XLAlignmentVerticalValues.Center
                ws.Row(1).Height = 30

                ws.Range("A2:" & lastColLetter & "2").Merge()
                Dim filterNote As String = If(Not String.IsNullOrWhiteSpace(searchKeyword),
                                              "   |   Filter: """ & searchKeyword & """", "")
                ws.Cell("A2").Value = "Date Range: " &
                    dpattendance.Value.ToString("MMMM dd, yyyy") & "  to  " &
                    dpattendance2.Value.ToString("MMMM dd, yyyy") &
                    "   |   Year Level: " & yearLevel & filterNote
                ws.Cell("A2").Style.Font.FontSize = 10
                ws.Cell("A2").Style.Font.FontColor = xlPrimary
                ws.Cell("A2").Style.Fill.BackgroundColor = xlPrimaryLight
                ws.Cell("A2").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center
                ws.Row(2).Height = 20

                ws.Range("A3:" & lastColLetter & "3").Merge()
                ws.Cell("A3").Value = "Exported: " &
                                      DateTime.Now.ToString("MMMM dd, yyyy  hh:mm tt") &
                                      "   |   Total Records: " & rowsToExport.Count
                ws.Cell("A3").Style.Font.FontSize = 9
                ws.Cell("A3").Style.Font.Italic = True
                ws.Cell("A3").Style.Font.FontColor = XLColor.FromArgb(100, 116, 139)
                ws.Cell("A3").Style.Fill.BackgroundColor = xlWhite
                ws.Cell("A3").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center
                ws.Row(3).Height = 16

                ws.Row(4).Height = 6

                Dim headerRow As Integer = 5
                For c As Integer = 0 To totalCols - 1
                    Dim cell As IXLCell = ws.Cell(headerRow, c + 1)
                    cell.Value = dtgattendancelist.Columns(c).HeaderText
                    cell.Style.Font.Bold = True
                    cell.Style.Font.FontSize = 10
                    cell.Style.Font.FontColor = xlWhite
                    cell.Style.Fill.BackgroundColor = xlPrimary
                    cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center
                    cell.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center
                    cell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin
                    cell.Style.Border.OutsideBorderColor = XLColor.FromArgb(45, 130, 230)
                Next
                ws.Row(headerRow).Height = 22

                For rowIdx As Integer = 0 To rowsToExport.Count - 1
                    Dim dataRow As Integer = headerRow + 1 + rowIdx
                    Dim cells As Object() = rowsToExport(rowIdx)
                    Dim isEven As Boolean = (rowIdx Mod 2 = 1)
                    Dim bgColor As XLColor = If(isEven, xlRowEven, xlWhite)

                    For c As Integer = 0 To totalCols - 1
                        Dim cell As IXLCell = ws.Cell(dataRow, c + 1)
                        Dim rawVal As Object = If(c < cells.Length, cells(c), Nothing)

                        If rawVal Is Nothing OrElse rawVal.ToString() = "" Then
                            cell.Value = ""
                        ElseIf TypeOf rawVal Is Date Then
                            cell.Value = CDate(rawVal)
                            cell.Style.NumberFormat.Format = "MM/dd/yyyy"
                        ElseIf TypeOf rawVal Is TimeSpan Then
                            cell.Value = DateTime.Today.Add(CType(rawVal, TimeSpan))
                            cell.Style.NumberFormat.Format = "hh:mm:ss AM/PM"
                        Else
                            Dim strVal As String = rawVal.ToString()
                            Dim numVal As Double
                            If Double.TryParse(strVal, numVal) Then
                                cell.Value = numVal
                            Else
                                cell.Value = strVal
                            End If
                        End If

                        cell.Style.Fill.BackgroundColor = bgColor
                        cell.Style.Font.FontColor = xlBodyFg
                        cell.Style.Font.FontSize = 10
                        cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center
                        cell.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center
                        cell.Style.Border.BottomBorder = XLBorderStyleValues.Thin
                        cell.Style.Border.BottomBorderColor = xlBorder
                    Next
                    ws.Row(dataRow).Height = 18
                Next

                Dim summaryRow As Integer = headerRow + rowsToExport.Count + 1
                ws.Range("A" & summaryRow & ":" & lastColLetter & summaryRow).Merge()
                ws.Cell(summaryRow, 1).Value = "Total Records: " & rowsToExport.Count
                ws.Cell(summaryRow, 1).Style.Font.Bold = True
                ws.Cell(summaryRow, 1).Style.Font.FontSize = 10
                ws.Cell(summaryRow, 1).Style.Font.FontColor = xlPrimary
                ws.Cell(summaryRow, 1).Style.Fill.BackgroundColor = xlPrimaryLight
                ws.Cell(summaryRow, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right
                ws.Row(summaryRow).Height = 18

                ws.Column(1).Width = 8
                ws.Column(2).Width = 32
                ws.Column(3).Width = 14
                ws.Column(4).Width = 14
                ws.Column(5).Width = 14
                ws.Column(6).Width = 14
                ws.Column(7).Width = 16

                ws.SheetView.FreezeRows(headerRow)
                ws.Range(ws.Cell(headerRow, 1), ws.Cell(headerRow, totalCols)).SetAutoFilter()

                wb.SaveAs(sfd.FileName)
            End Using

            MessageBox.Show("Excel exported successfully! (" & rowsToExport.Count & " records)",
                            "Export", MessageBoxButtons.OK, MessageBoxIcon.Information)

        Catch ex As Exception
            MessageBox.Show("Excel export failed: " & ex.Message & Environment.NewLine &
                            "Make sure the ClosedXML NuGet package is installed.",
                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ══════════════════════════════════════════════════════════════════
    '  MISC
    ' ══════════════════════════════════════════════════════════════════
    Private Sub cboyearlevel_DrawItem(sender As Object, e As DrawItemEventArgs) Handles cboyearlevel.DrawItem
        If e.Index < 0 Then Exit Sub
        e.Graphics.FillRectangle(New SolidBrush(clrPrimary), e.Bounds)
        Dim sf As New StringFormat() With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center}
        e.Graphics.DrawString(cboyearlevel.Items(e.Index).ToString(),
                              cboyearlevel.Font, Brushes.White, e.Bounds, sf)
        e.DrawFocusRectangle()
    End Sub
    Private Sub SetDoubleBuffered(ctrl As Control)
        Dim pi As Reflection.PropertyInfo = ctrl.GetType().GetProperty("DoubleBuffered",
        Reflection.BindingFlags.Instance Or Reflection.BindingFlags.NonPublic)
        If pi IsNot Nothing Then pi.SetValue(ctrl, True, Nothing)
    End Sub

    Private Sub Grid_MouseWheel(sender As Object, e As HandledMouseEventArgs)
        e.Handled = True
        Dim rowsToScroll As Integer = SystemInformation.MouseWheelScrollLines
        Dim direction As Integer = If(e.Delta > 0, -1, 1)
        Dim newFirst As Integer = dtgattendancelist.FirstDisplayedScrollingRowIndex + (direction * rowsToScroll)
        newFirst = Math.Max(0, Math.Min(newFirst, dtgattendancelist.RowCount - 1))
        If dtgattendancelist.RowCount > 0 Then
            dtgattendancelist.FirstDisplayedScrollingRowIndex = newFirst
        End If
    End Sub

    Private Sub Grid_MouseMove(sender As Object, e As MouseEventArgs)
        Dim hit = dtgattendancelist.HitTest(e.X, e.Y)
        If hit.RowIndex <> hoveredRow Then
            hoveredRow = hit.RowIndex
            dtgattendancelist.Invalidate()
        End If
    End Sub

    Private Sub Grid_MouseLeave(sender As Object, e As EventArgs)
        hoveredRow = -1
        dtgattendancelist.Invalidate()
    End Sub

    Private Sub Grid_RowPrePaint(sender As Object, e As DataGridViewRowPrePaintEventArgs)
        e.PaintParts = e.PaintParts And Not DataGridViewPaintParts.Focus
    End Sub

    Private Sub dtgattendancelist_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dtgattendancelist.CellContentClick
    End Sub

    Private Sub studentlistpanel_Paint(sender As Object, e As PaintEventArgs) Handles studentlistpanel.Paint
    End Sub

End Class

' ══════════════════════════════════════════════════════════════════
'  CUSTOM DATAGRIDVIEW — mouse-wheel scrollable, scrollbar hidden
' ══════════════════════════════════════════════════════════════════
Public Class NoScrollBarGrid
    Inherits DataGridView

    Private Const WM_PAINT As Integer = &HF
    Private Const WM_SIZE As Integer = &H5
    Private Const WM_VSCROLL As Integer = &H115
    Private Const WM_NCCALCSIZE As Integer = &H83
    Private Const SB_VERT As Integer = 1

    <System.Runtime.InteropServices.DllImport("user32.dll")>
    Private Shared Function ShowScrollBar(hWnd As IntPtr, wBar As Integer, bShow As Boolean) As Boolean
    End Function

    Sub New()
        Me.ScrollBars = ScrollBars.Vertical
    End Sub

    Private Sub HideBar()
        ShowScrollBar(Me.Handle, SB_VERT, False)
    End Sub

    Protected Overrides Sub WndProc(ByRef m As Message)
        MyBase.WndProc(m)
        Select Case m.Msg
            Case WM_NCCALCSIZE, WM_PAINT, WM_SIZE, WM_VSCROLL
                HideBar()
        End Select
    End Sub

    Protected Overrides Sub OnScroll(e As ScrollEventArgs)
        MyBase.OnScroll(e)
        HideBar()
    End Sub

    Protected Overrides Sub OnLayout(levent As LayoutEventArgs)
        MyBase.OnLayout(levent)
        HideBar()
    End Sub

    Protected Overrides Sub OnRowsAdded(e As DataGridViewRowsAddedEventArgs)
        MyBase.OnRowsAdded(e)
        HideBar()
    End Sub

    Protected Overrides Sub OnRowsRemoved(e As DataGridViewRowsRemovedEventArgs)
        MyBase.OnRowsRemoved(e)
        HideBar()
    End Sub
End Class