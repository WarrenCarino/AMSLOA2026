Imports System.Drawing.Drawing2D

Public Class logs

    Private Declare Function ShowScrollBar Lib "user32" (
        hWnd As IntPtr, wBar As Integer, bShow As Boolean) As Boolean
    Private Const SB_VERT As Integer = 1
    Private Const SB_BOTH As Integer = 3

    Private Sub HideScrollBar(ctrl As Control, Optional bar As Integer = SB_BOTH)
        Try
            ShowScrollBar(ctrl.Handle, bar, False)
        Catch
        End Try
    End Sub

    Private WithEvents tmrClock As New Timer()
    Private pnlGridContainer As Panel
    Private pnlTableWrapper As Panel
    Private hoveredRow As Integer = -1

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
    Private lblRecords As Label
    Private btnExportDyn As Button

    Private _strandList As New List(Of String)

    Private ReadOnly clrPrimary As Color = Color.FromArgb(23, 99, 207)
    Private ReadOnly clrPrimaryLight As Color = Color.FromArgb(240, 246, 255)
    Private ReadOnly clrPrimaryMid As Color = Color.FromArgb(214, 230, 255)
    Private ReadOnly clrBorder As Color = Color.FromArgb(228, 235, 248)
    Private ReadOnly clrBodyFg As Color = Color.FromArgb(22, 34, 55)
    Private ReadOnly clrSubFg As Color = Color.FromArgb(100, 116, 139)
    Private ReadOnly clrRowEven As Color = Color.FromArgb(247, 250, 255)

    Private Sub logs_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.DoubleBuffered = True
        logspanel.Dock = DockStyle.Fill

        pnlGridContainer = New Panel()
        pnlGridContainer.BackColor = Color.White
        pnlGridContainer.BorderStyle = BorderStyle.None
        AddHandler pnlGridContainer.Paint, AddressOf pnlGridContainer_Paint
        AddHandler pnlGridContainer.Resize, AddressOf pnlGridContainer_Resize
        logspanel.Controls.Add(pnlGridContainer)

        pnlTableWrapper = New Panel()
        pnlTableWrapper.BackColor = Color.White
        pnlTableWrapper.BorderStyle = BorderStyle.None
        pnlGridContainer.Controls.Add(pnlTableWrapper)
        dtglogs.Dock = DockStyle.Fill
        pnlTableWrapper.Controls.Add(dtglogs)
        pnlGridContainer.BringToFront()

        lblRecords = New Label()
        lblRecords.AutoSize = False
        lblRecords.TextAlign = ContentAlignment.MiddleRight
        lblRecords.Font = New Font("Segoe UI Semibold", 7.5F, FontStyle.Bold)
        lblRecords.ForeColor = clrSubFg
        lblRecords.BackColor = Color.Transparent
        lblRecords.Text = "0 records"
        logspanel.Controls.Add(lblRecords)
        lblRecords.BringToFront()

        btnExportDyn = New Button()
        btnExportDyn.FlatStyle = FlatStyle.Flat
        btnExportDyn.FlatAppearance.BorderSize = 0
        btnExportDyn.BackColor = Color.FromArgb(22, 163, 74)
        btnExportDyn.ForeColor = Color.White
        btnExportDyn.Cursor = Cursors.Hand
        btnExportDyn.Text = "Export CSV"
        btnExportDyn.Font = New Font("Segoe UI Semibold", 7.5F, FontStyle.Bold)
        btnExportDyn.UseVisualStyleBackColor = False
        btnExportDyn.AutoSize = False
        AddHandler btnExportDyn.Click, AddressOf BtnExport_Click
        AddHandler btnExportDyn.Paint,
            Sub(sv As Object, ev As PaintEventArgs)
                If btnExportDyn Is Nothing Then Exit Sub
                DrawRoundedButton(ev, btnExportDyn, btnExportDyn.BackColor)
            End Sub
        AddHandler btnExportDyn.MouseEnter,
            Sub(sv As Object, ev As EventArgs)
                If btnExportDyn Is Nothing Then Exit Sub
                btnExportDyn.BackColor = Color.FromArgb(15, 130, 60)
                btnExportDyn.Invalidate()
            End Sub
        AddHandler btnExportDyn.MouseLeave,
            Sub(sv As Object, ev As EventArgs)
                If btnExportDyn Is Nothing Then Exit Sub
                btnExportDyn.BackColor = Color.FromArgb(22, 163, 74)
                btnExportDyn.Invalidate()
            End Sub
        logspanel.Controls.Add(btnExportDyn)
        btnExportDyn.BringToFront()

        dplogs.Format = DateTimePickerFormat.Custom
        dplogs.CustomFormat = "MM/dd/yyyy"
        dplogs.Value = DateTime.Now
        dplogs.CalendarForeColor = clrPrimary
        dplogs.CalendarTitleBackColor = clrPrimary
        dplogs.CalendarTitleForeColor = Color.White
        dplogs.CalendarMonthBackground = Color.White
        dplogs.ForeColor = clrPrimary

        LoadStrandsAndBuildCombo()

        AddHandler Me.Resize, AddressOf logs_Resize
        AddHandler cboyearlevel.SelectedIndexChanged, AddressOf Filter_Changed
        AddHandler dplogs.ValueChanged, AddressOf Filter_Changed

        ConfigureGrid()
        BuildColumns()
        RepositionControls()
        BuildPaginationBar()
        LoadLogs()

        btnExportDyn.BringToFront()

        tmrClock.Interval = 1000
        tmrClock.Start()

        BeginInvoke(Sub() ForceColumnWidths())
    End Sub

    Private Sub LoadStrandsAndBuildCombo()
        _strandList.Clear()
        Dim strandSql As String =
            "SELECT DISTINCT STRAND FROM student_table " &
            "WHERE YEAR_LEVEL IN (11, 12) " &
            "AND STRAND IS NOT NULL AND TRIM(STRAND) <> '' " &
            "ORDER BY STRAND ASC"
        Dim strandDt As DataTable = FetchData(strandSql)
        If strandDt IsNot Nothing Then
            For Each dr As DataRow In strandDt.Rows
                Dim s As String = dr(0).ToString().Trim()
                If s <> "" Then _strandList.Add(s)
            Next
        End If

        RemoveHandler cboyearlevel.SelectedIndexChanged, AddressOf Filter_Changed
        cboyearlevel.Items.Clear()
        cboyearlevel.Items.Add("All Year Levels")
        cboyearlevel.Items.Add("Kindergarten")
        For i As Integer = 1 To 10
            cboyearlevel.Items.Add("Grade " & i)
        Next
        For Each strand As String In _strandList
            cboyearlevel.Items.Add(strand)
        Next
        cboyearlevel.SelectedIndex = 0
        AddHandler cboyearlevel.SelectedIndexChanged, AddressOf Filter_Changed
    End Sub

    Private Sub ConfigureGrid()
        With dtglogs
            .BorderStyle = BorderStyle.None
            .CellBorderStyle = DataGridViewCellBorderStyle.None
            .BackgroundColor = Color.White
            .EnableHeadersVisualStyles = False
            .RowHeadersVisible = False
            .AllowUserToAddRows = False
            .AllowUserToDeleteRows = False
            .MultiSelect = False
            .ReadOnly = True
            .SelectionMode = DataGridViewSelectionMode.FullRowSelect
            .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            .AllowUserToResizeColumns = False
            .Cursor = Cursors.Default
            .ScrollBars = ScrollBars.None
            .ColumnHeadersDefaultCellStyle.BackColor = clrPrimary
            .ColumnHeadersDefaultCellStyle.ForeColor = Color.White
            .ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI Semibold", 8.0F, FontStyle.Bold)
            .ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
            .ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
            .ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None
            .DefaultCellStyle.Font = New Font("Segoe UI", 8.0F)
            .DefaultCellStyle.ForeColor = clrBodyFg
            .DefaultCellStyle.BackColor = Color.White
            .DefaultCellStyle.SelectionBackColor = clrPrimaryMid
            .DefaultCellStyle.SelectionForeColor = clrPrimary
            .AlternatingRowsDefaultCellStyle.BackColor = clrRowEven
            .AlternatingRowsDefaultCellStyle.SelectionBackColor = clrPrimaryMid
            .AlternatingRowsDefaultCellStyle.SelectionForeColor = clrPrimary
            .Margin = New Padding(0)
        End With
        dtglogs.RowTemplate.Height = 60
        dtglogs.Columns.Clear()
        AddHandler dtglogs.CellPainting, AddressOf Grid_CellPainting
        AddHandler dtglogs.RowPrePaint, AddressOf Grid_RowPrePaint
        AddHandler dtglogs.MouseMove, AddressOf Grid_MouseMove
        AddHandler dtglogs.MouseLeave, AddressOf Grid_MouseLeave
        AddHandler dtglogs.MouseWheel, AddressOf Grid_MouseWheel
    End Sub

    Private Sub BuildColumns()
        dtglogs.Columns.Clear()
        Dim cols() As (name As String, header As String, weight As Single) = {
            ("RowNum", "NO", 50),
            ("LevelStrand", "LEVEL/STRAND", 220),
            ("StudentCount", "STUDENT COUNT", 140),
            ("LogDate", "LOG DATE", 160)
        }
        For Each c In cols
            Dim col As New DataGridViewTextBoxColumn()
            col.Name = c.name
            col.HeaderText = c.header
            col.ReadOnly = True
            col.Resizable = DataGridViewTriState.False
            col.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            col.FillWeight = c.weight
            col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
            col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
            dtglogs.Columns.Add(col)
        Next
    End Sub

    Private Sub LoadLogs()
        Dim selectedDate As DateTime = dplogs.Value.Date
        Dim selectedItem As String = If(cboyearlevel.SelectedItem IsNot Nothing,
                                        cboyearlevel.SelectedItem.ToString(), "All Year Levels")

        Dim masterList As New List(Of String)
        masterList.Add("Kindergarten")
        For i As Integer = 1 To 10
            masterList.Add("Grade " & i)
        Next
        masterList.AddRange(_strandList)

        Dim countSql As String =
            "SELECT " &
            "  CASE " &
            "    WHEN s.YEAR_LEVEL = 0 THEN 'Kindergarten' " &
            "    WHEN s.YEAR_LEVEL BETWEEN 1 AND 10 THEN CONCAT('Grade ', s.YEAR_LEVEL) " &
            "    WHEN s.YEAR_LEVEL IN (11, 12) AND s.STRAND IS NOT NULL AND TRIM(s.STRAND) <> '' THEN TRIM(s.STRAND) " &
            "    ELSE CONCAT('Grade ', s.YEAR_LEVEL) " &
            "  END AS LevelLabel, " &
            "  COUNT(DISTINCT a.LRN) AS StudentCount " &
            "FROM attendance_table a " &
            "INNER JOIN student_table s ON a.LRN = s.LRN " &
            "WHERE DATE(a.ATTENDANCE_DATE) = @logdate AND a.TIME_IN IS NOT NULL " &
            "GROUP BY LevelLabel"

        Dim countParams As New Dictionary(Of String, Object)
        countParams.Add("@logdate", selectedDate.ToString("yyyy-MM-dd"))
        Dim countDt As DataTable = FetchData(countSql, countParams)

        Dim countMap As New Dictionary(Of String, Integer)(StringComparer.OrdinalIgnoreCase)
        If countDt IsNot Nothing Then
            For Each dr As DataRow In countDt.Rows
                Dim lbl As String = If(IsDBNull(dr("LevelLabel")), "", dr("LevelLabel").ToString().Trim())
                Dim cnt As Integer = If(IsDBNull(dr("StudentCount")), 0, CInt(dr("StudentCount")))
                If lbl <> "" Then countMap(lbl) = cnt
            Next
        End If

        Dim filteredList As New List(Of String)
        If selectedItem = "All Year Levels" Then
            filteredList.AddRange(masterList)
        ElseIf selectedItem = "Kindergarten" Then
            filteredList.Add("Kindergarten")
        ElseIf selectedItem.StartsWith("Grade ") Then
            filteredList.Add(selectedItem)
        ElseIf _strandList.Contains(selectedItem, StringComparer.OrdinalIgnoreCase) Then
            filteredList.Add(selectedItem)
        Else
            filteredList.AddRange(masterList)
        End If

        _allRows.Clear()
        Dim rowNum As Integer = 1
        Dim logDateDisplay As String = selectedDate.ToString("MMMM dd, yyyy")
        For Each lbl As String In filteredList
            Dim cnt As Integer = If(countMap.ContainsKey(lbl), countMap(lbl), 0)
            _allRows.Add(New Object() {rowNum, lbl, cnt, logDateDisplay})
            rowNum += 1
        Next

        _currentPage = 1
        UpdateRecordsLabel(_allRows.Count)
        RenderCurrentPage()
    End Sub

    Private Sub Filter_Changed(sender As Object, e As EventArgs)
        LoadLogs()
    End Sub

    Private Sub RenderCurrentPage()
        If _allRows.Count = 0 Then _totalPages = 1 Else _totalPages = CInt(Math.Ceiling(_allRows.Count / _pageSize))
        If _currentPage < 1 Then _currentPage = 1
        If _currentPage > _totalPages Then _currentPage = _totalPages
        Dim startIdx As Integer = (_currentPage - 1) * _pageSize
        Dim endIdx As Integer = Math.Min(startIdx + _pageSize - 1, _allRows.Count - 1)
        dtglogs.SuspendLayout()
        dtglogs.Rows.Clear()
        For i As Integer = startIdx To endIdx
            Dim cells As Object() = _allRows(i)
            Dim newIdx As Integer = dtglogs.Rows.Add()
            dtglogs.Rows(newIdx).Height = 28
            For c As Integer = 0 To Math.Min(cells.Length - 1, dtglogs.Columns.Count - 1)
                dtglogs.Rows(newIdx).Cells(c).Value = cells(c)
            Next
        Next
        dtglogs.ResumeLayout()
        HideScrollBar(dtglogs, SB_VERT)
        UpdatePaginationControls()
    End Sub

    Private Sub GoToPage(pageNumber As Integer)
        If pageNumber < 1 Then pageNumber = 1
        If pageNumber > _totalPages Then pageNumber = _totalPages
        _currentPage = pageNumber
        RenderCurrentPage()
    End Sub

    Private Sub UpdateRecordsLabel(Optional count As Integer = -1)
        If lblRecords Is Nothing Then Exit Sub
        Dim n As Integer = If(count >= 0, count, _allRows.Count)
        lblRecords.Text = n.ToString("N0") & " record" & If(n = 1, "", "s")
    End Sub

    Private Sub UpdatePaginationControls()
        If lblPageInfo Is Nothing Then Exit Sub
        lblPageInfo.Text = String.Format("Page {0} of {1}", _currentPage, _totalPages)
        Dim canPrev As Boolean = (_currentPage > 1)
        Dim canNext As Boolean = (_currentPage < _totalPages)
        btnFirstPage.Enabled = canPrev : btnPrevPage.Enabled = canPrev
        btnNextPage.Enabled = canNext : btnLastPage.Enabled = canNext
        btnFirstPage.ForeColor = If(canPrev, clrPrimary, Color.FromArgb(180, 200, 230))
        btnPrevPage.ForeColor = If(canPrev, clrPrimary, Color.FromArgb(180, 200, 230))
        btnNextPage.ForeColor = If(canNext, clrPrimary, Color.FromArgb(180, 200, 230))
        btnLastPage.ForeColor = If(canNext, clrPrimary, Color.FromArgb(180, 200, 230))
    End Sub

    Private Sub BuildPaginationBar()
        If pnlPagination IsNot Nothing Then
            pnlGridContainer.Controls.Remove(pnlPagination)
            pnlPagination.Dispose()
        End If
        Dim barH As Integer = 42
        pnlPagination = New Panel()
        pnlPagination.BackColor = Color.FromArgb(250, 252, 255)
        pnlPagination.Height = barH

        Dim MakeBtn As Func(Of String, Button) =
            Function(txt As String) As Button
                Dim b As New Button()
                b.Text = txt : b.FlatStyle = FlatStyle.Flat
                b.FlatAppearance.BorderSize = 0
                b.FlatAppearance.MouseOverBackColor = Color.FromArgb(235, 244, 255)
                b.FlatAppearance.MouseDownBackColor = Color.FromArgb(210, 230, 255)
                b.Size = New Size(30, 26)
                b.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
                b.Cursor = Cursors.Hand : b.BackColor = Color.White
                b.ForeColor = clrPrimary : b.UseVisualStyleBackColor = False
                Return b
            End Function

        btnFirstPage = MakeBtn("«") : btnPrevPage = MakeBtn("‹")
        btnNextPage = MakeBtn("›") : btnLastPage = MakeBtn("»")

        lblPageInfo = New Label()
        lblPageInfo.AutoSize = False : lblPageInfo.Width = 160 : lblPageInfo.Height = 26
        lblPageInfo.TextAlign = ContentAlignment.MiddleCenter
        lblPageInfo.Font = New Font("Segoe UI Semibold", 8.0F, FontStyle.Bold)
        lblPageInfo.ForeColor = clrPrimary : lblPageInfo.BackColor = Color.Transparent
        lblPageInfo.Text = "Page 1 of 1"

        AddHandler btnFirstPage.Click, Sub(sv As Object, ev As EventArgs) GoToPage(1)
        AddHandler btnPrevPage.Click, Sub(sv As Object, ev As EventArgs) GoToPage(_currentPage - 1)
        AddHandler btnNextPage.Click, Sub(sv As Object, ev As EventArgs) GoToPage(_currentPage + 1)
        AddHandler btnLastPage.Click, Sub(sv As Object, ev As EventArgs) GoToPage(_totalPages)

        AddHandler pnlPagination.Paint,
            Sub(sv As Object, ev As PaintEventArgs)
                Using p As New Pen(Color.FromArgb(220, 230, 245), 1)
                    ev.Graphics.DrawLine(p, 0, 0, pnlPagination.Width, 0)
                End Using
                ev.Graphics.SmoothingMode = SmoothingMode.AntiAlias
                Dim r As Integer = 8
                Dim DrawPill As Action(Of Rectangle) =
                    Sub(pr As Rectangle)
                        Dim gp As New GraphicsPath()
                        gp.AddArc(pr.X, pr.Y, r * 2, r * 2, 180, 90)
                        gp.AddArc(pr.Right - r * 2, pr.Y, r * 2, r * 2, 270, 90)
                        gp.AddArc(pr.Right - r * 2, pr.Bottom - r * 2, r * 2, r * 2, 0, 90)
                        gp.AddArc(pr.X, pr.Bottom - r * 2, r * 2, r * 2, 90, 90)
                        gp.CloseFigure()
                        ev.Graphics.FillPath(Brushes.White, gp)
                        Using pen As New Pen(Color.FromArgb(210, 225, 245), 1.2F)
                            ev.Graphics.DrawPath(pen, gp)
                        End Using
                    End Sub
                DrawPill(New Rectangle(btnFirstPage.Left - 2, btnFirstPage.Top - 2,
                                       btnFirstPage.Width + btnPrevPage.Width + 6, 30))
                Using dp As New Pen(Color.FromArgb(210, 225, 245), 1)
                    ev.Graphics.DrawLine(dp, btnFirstPage.Right, btnFirstPage.Top + 4,
                                             btnFirstPage.Right, btnFirstPage.Bottom - 4)
                End Using
                DrawPill(New Rectangle(btnNextPage.Left - 2, btnNextPage.Top - 2,
                                       btnNextPage.Width + btnLastPage.Width + 6, 30))
                Using dp2 As New Pen(Color.FromArgb(210, 225, 245), 1)
                    ev.Graphics.DrawLine(dp2, btnNextPage.Right, btnNextPage.Top + 4,
                                              btnNextPage.Right, btnNextPage.Bottom - 4)
                End Using
            End Sub

        pnlPagination.Controls.AddRange({btnFirstPage, btnPrevPage, lblPageInfo, btnNextPage, btnLastPage})
        pnlGridContainer.Controls.Add(pnlPagination)
        PositionPaginationBar()
        UpdatePaginationControls()
    End Sub

    Private Sub PositionPaginationBar()
        If pnlPagination Is Nothing OrElse pnlGridContainer Is Nothing Then Exit Sub
        Dim barH As Integer = 42
        Dim W As Integer = pnlGridContainer.ClientSize.Width
        Dim H As Integer = pnlGridContainer.ClientSize.Height
        pnlPagination.Left = 0 : pnlPagination.Top = H - barH
        pnlPagination.Width = W : pnlPagination.Height = barH
        pnlPagination.BringToFront()
        pnlTableWrapper.Width = W : pnlTableWrapper.Height = H - barH
        Dim sidePad As Integer = 16
        Dim midY As Integer = (barH - 26) \ 2
        btnFirstPage.Location = New Point(sidePad, midY)
        btnPrevPage.Location = New Point(sidePad + 30, midY)
        btnLastPage.Location = New Point(W - sidePad - 30, midY)
        btnNextPage.Location = New Point(btnLastPage.Left - 30, midY)
        lblPageInfo.Location = New Point((W - lblPageInfo.Width) \ 2, midY)
        pnlPagination.Invalidate()
    End Sub

    Private Sub ForceColumnWidths()
        If dtglogs.ClientSize.Width <= 0 Then Exit Sub
        dtglogs.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        For Each col As DataGridViewColumn In dtglogs.Columns
            If Not col.Visible Then Continue For
            col.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            col.Resizable = DataGridViewTriState.False
        Next
        dtglogs.Invalidate()
    End Sub

    Private Sub Grid_CellPainting(sender As Object, e As DataGridViewCellPaintingEventArgs)
        If e.RowIndex < 0 AndAlso e.ColumnIndex < 0 Then Exit Sub
        Dim g As Graphics = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit

        If e.RowIndex < 0 Then
            e.Handled = True
            g.FillRectangle(New SolidBrush(clrPrimary), e.CellBounds)
            If e.ColumnIndex >= 0 AndAlso e.ColumnIndex < dtglogs.Columns.Count - 1 Then
                Using sep As New Pen(Color.FromArgb(45, 255, 255, 255), 1)
                    g.DrawLine(sep, e.CellBounds.Right - 1, e.CellBounds.Top + 6,
                               e.CellBounds.Right - 1, e.CellBounds.Bottom - 6)
                End Using
            End If
            Dim hText As String = If(e.FormattedValue IsNot Nothing, e.FormattedValue.ToString().ToUpper(), "")
            Using sf As New StringFormat() With {.Alignment = StringAlignment.Center,
                                                  .LineAlignment = StringAlignment.Center,
                                                  .Trimming = StringTrimming.EllipsisCharacter}
                g.DrawString(hText, New Font("Segoe UI Semibold", 7.5F, FontStyle.Bold), Brushes.White,
                             New Rectangle(e.CellBounds.X + 2, e.CellBounds.Y,
                                           e.CellBounds.Width - 4, e.CellBounds.Height), sf)
            End Using
            Exit Sub
        End If

        e.Handled = True
        Dim isHover As Boolean = (e.RowIndex = hoveredRow)
        Dim isSelected As Boolean = dtglogs.Rows(e.RowIndex).Selected
        Dim isEven As Boolean = (e.RowIndex Mod 2 = 1)
        Dim rowBg As Color = If(isSelected, clrPrimaryMid,
                            If(isHover, clrPrimaryLight,
                            If(isEven, clrRowEven, Color.White)))
        g.FillRectangle(New SolidBrush(rowBg), e.CellBounds)
        Using linePen As New Pen(clrBorder, 1)
            g.DrawLine(linePen, e.CellBounds.Left, e.CellBounds.Bottom - 1,
                       e.CellBounds.Right, e.CellBounds.Bottom - 1)
        End Using

        Dim colName As String = If(e.ColumnIndex >= 0, dtglogs.Columns(e.ColumnIndex).Name, "")
        Dim cellVal As String = If(e.FormattedValue IsNot Nothing, e.FormattedValue.ToString(), "")

        If colName = "StudentCount" Then
            Dim bW As Integer = 50 : Dim bH As Integer = 20
            Dim bRect As New Rectangle(e.CellBounds.X + (e.CellBounds.Width - bW) \ 2,
                                       e.CellBounds.Y + (e.CellBounds.Height - bH) \ 2, bW, bH)
            Dim bp As New GraphicsPath()
            bp.AddArc(bRect.X, bRect.Y, 10, 10, 180, 90)
            bp.AddArc(bRect.Right - 10, bRect.Y, 10, 10, 270, 90)
            bp.AddArc(bRect.Right - 10, bRect.Bottom - 10, 10, 10, 0, 90)
            bp.AddArc(bRect.X, bRect.Bottom - 10, 10, 10, 90, 90)
            bp.CloseFigure()
            Dim isZero As Boolean = (cellVal = "0" OrElse cellVal = "")
            Dim pillColor As Color = If(isZero, Color.FromArgb(230, 235, 245), clrPrimaryMid)
            Dim textColor As Color = If(isZero, clrSubFg, clrPrimary)
            g.FillPath(New SolidBrush(pillColor), bp)
            Using sf As New StringFormat() With {.Alignment = StringAlignment.Center,
                                                  .LineAlignment = StringAlignment.Center}
                g.DrawString(cellVal, New Font("Segoe UI Semibold", 8.0F, FontStyle.Bold),
                             New SolidBrush(textColor), bRect, sf)
            End Using
            Exit Sub
        End If

        Dim fgClr As Color = If(isSelected, clrPrimary, clrBodyFg)
        Dim cellFont As Font = If(colName = "LevelStrand",
                                  New Font("Segoe UI Semibold", 8.0F),
                                  New Font("Segoe UI", 8.0F))
        Using sf As New StringFormat() With {.Alignment = StringAlignment.Center,
                                              .LineAlignment = StringAlignment.Center,
                                              .Trimming = StringTrimming.EllipsisCharacter}
            g.DrawString(cellVal, cellFont, New SolidBrush(fgClr), e.CellBounds, sf)
        End Using
    End Sub

    Private Sub Grid_RowPrePaint(sender As Object, e As DataGridViewRowPrePaintEventArgs)
        e.PaintParts = e.PaintParts And Not DataGridViewPaintParts.Focus
    End Sub

    Private Sub Grid_MouseMove(sender As Object, e As MouseEventArgs)
        Dim hit = dtglogs.HitTest(e.X, e.Y)
        If hit.RowIndex <> hoveredRow Then
            hoveredRow = hit.RowIndex
            dtglogs.Invalidate()
        End If
    End Sub

    Private Sub Grid_MouseLeave(sender As Object, e As EventArgs)
        hoveredRow = -1
        dtglogs.Invalidate()
    End Sub

    Private Sub Grid_MouseWheel(sender As Object, e As MouseEventArgs)
        Dim dgv As DataGridView = DirectCast(sender, DataGridView)
        Try
            Dim firstRow As Integer = dgv.FirstDisplayedScrollingRowIndex
            If e.Delta < 0 Then
                Dim newFirst As Integer = Math.Min(firstRow + 3, dgv.RowCount - 1)
                If newFirst >= 0 Then dgv.FirstDisplayedScrollingRowIndex = newFirst
            Else
                dgv.FirstDisplayedScrollingRowIndex = Math.Max(firstRow - 3, 0)
            End If
        Catch
        End Try
    End Sub

    Private Sub BtnExport_Click(sender As Object, e As EventArgs)
        If _allRows.Count = 0 Then
            MsgBox("No records to export.", MsgBoxStyle.Information, "Export")
            Exit Sub
        End If
        Using sfd As New SaveFileDialog()
            sfd.Title = "Export Logs"
            sfd.Filter = "CSV File (*.csv)|*.csv"
            sfd.FileName = "attendance_logs_" & dplogs.Value.ToString("yyyyMMdd") & ".csv"
            If sfd.ShowDialog() <> DialogResult.OK Then Exit Sub
            Try
                Dim sb As New System.Text.StringBuilder()
                sb.AppendLine("NO,LEVEL/STRAND,STUDENT COUNT,LOG DATE")
                For Each row As Object() In _allRows
                    sb.AppendLine(String.Join(",", Array.ConvertAll(row,
                        Function(o As Object) """" & If(o IsNot Nothing,
                            o.ToString().Replace("""", """"""), "") & """")))
                Next
                IO.File.WriteAllText(sfd.FileName, sb.ToString(), System.Text.Encoding.UTF8)
                MsgBox("Exported successfully:" & Environment.NewLine & sfd.FileName,
                       MsgBoxStyle.Information, "Export Complete")
            Catch ex As Exception
                MsgBox("Export failed: " & ex.Message, MsgBoxStyle.Critical, "Export Error")
            End Try
        End Using
    End Sub

    Private Sub tmrClock_Tick(sender As Object, e As EventArgs) Handles tmrClock.Tick
        lbltime.Text = DateTime.Now.ToString("hh:mm:ss tt")
    End Sub

    Private Sub logs_Resize(sender As Object, e As EventArgs)
        If Me.ClientSize.Width = 0 OrElse Me.ClientSize.Height = 0 Then Exit Sub
        RepositionControls()
        PositionPaginationBar()
        If btnExportDyn IsNot Nothing Then btnExportDyn.BringToFront()
        BeginInvoke(Sub() ForceColumnWidths())
    End Sub

    Private Sub RepositionControls()
        Dim W As Integer = Me.ClientSize.Width
        Dim H As Integer = Me.ClientSize.Height
        If W < 200 OrElse H < 200 Then Exit Sub

        Dim mL As Integer = 16
        Dim mR As Integer = 16
        Dim mB As Integer = 10
        Dim gap As Integer = 6
        Dim ctrlH As Integer = 24
        Dim gRight As Integer = W - mR

        ' ── Title ─────────────────────────────────────────────────
        lbllogs.AutoSize = False
        lbllogs.Left = mL : lbllogs.Top = 8
        lbllogs.Width = 250 : lbllogs.Height = 26
        lbllogs.Font = New Font("Segoe UI", 13.0F, FontStyle.Bold)
        lbllogs.ForeColor = clrPrimary

        ' ── Date ──────────────────────────────────────────────────
        lbldate.AutoSize = False
        lbldate.Text = DateTime.Now.ToString("MMMM dd, yyyy")
        lbldate.Left = mL : lbldate.Top = lbllogs.Bottom + 2
        lbldate.Width = 200 : lbldate.Height = 18
        lbldate.Font = New Font("Segoe UI Semibold", 8.0F, FontStyle.Bold)
        lbldate.ForeColor = clrPrimary

        ' ── Time ──────────────────────────────────────────────────
        lbltime.AutoSize = False
        lbltime.Width = 120 : lbltime.Height = 18
        lbltime.Left = gRight - 120 : lbltime.Top = lbldate.Top
        lbltime.Font = New Font("Segoe UI Semibold", 8.0F, FontStyle.Bold)
        lbltime.ForeColor = clrPrimary
        lbltime.TextAlign = ContentAlignment.MiddleRight

        ' ── Filter row ────────────────────────────────────────────
        Dim filterTop As Integer = lbldate.Bottom + 8

        ' Refresh button — far right
        btnrefresh.Width = 26 : btnrefresh.Height = ctrlH
        btnrefresh.Left = gRight - 26 : btnrefresh.Top = filterTop
        btnrefresh.Font = New Font("Segoe UI Symbol", 9.0F)
        btnrefresh.ForeColor = Color.White
        btnrefresh.BackColor = clrPrimary
        btnrefresh.FlatStyle = FlatStyle.Flat
        btnrefresh.FlatAppearance.BorderSize = 0
        btnrefresh.Text = "↻" : btnrefresh.Cursor = Cursors.Hand
        btnrefresh.Invalidate()

        ' Export button — left of refresh
        If btnExportDyn IsNot Nothing Then
            btnExportDyn.Width = 82 : btnExportDyn.Height = ctrlH
            btnExportDyn.Left = btnrefresh.Left - 82 - gap
            btnExportDyn.Top = filterTop
            btnExportDyn.Font = New Font("Segoe UI Semibold", 7.5F, FontStyle.Bold)
            btnExportDyn.Invalidate()
        End If

        ' Records label — left of export
        If lblRecords IsNot Nothing Then
            lblRecords.Width = 70 : lblRecords.Height = ctrlH
            lblRecords.Left = If(btnExportDyn IsNot Nothing,
                                 btnExportDyn.Left - 70 - gap,
                                 gRight - 70 - gap)
            lblRecords.Top = filterTop
            lblRecords.Font = New Font("Segoe UI Semibold", 7.5F, FontStyle.Bold)
            lblRecords.ForeColor = clrSubFg
            lblRecords.TextAlign = ContentAlignment.MiddleRight
        End If

        ' "Date:" label
        lbllogs2.AutoSize = False
        lbllogs2.Left = mL : lbllogs2.Top = filterTop
        lbllogs2.Width = 34 : lbllogs2.Height = ctrlH
        lbllogs2.Font = New Font("Segoe UI Semibold", 7.5F, FontStyle.Bold)
        lbllogs2.ForeColor = clrPrimary
        lbllogs2.TextAlign = ContentAlignment.MiddleLeft

        ' DateTimePicker
        dplogs.Width = 100
        dplogs.Left = lbllogs2.Right + gap
        dplogs.Top = filterTop + (ctrlH - dplogs.Height) \ 2
        dplogs.Font = New Font("Segoe UI", 7.5F)

        ' "Level:" label
        lblfilters.AutoSize = False
        lblfilters.Width = 40 : lblfilters.Height = ctrlH
        lblfilters.Left = dplogs.Right + 10 : lblfilters.Top = filterTop
        lblfilters.Font = New Font("Segoe UI Semibold", 7.5F, FontStyle.Bold)
        lblfilters.ForeColor = clrPrimary
        lblfilters.Text = "Level:"
        lblfilters.TextAlign = ContentAlignment.MiddleLeft

        ' Year level combo
        cboyearlevel.Width = 95 : cboyearlevel.Height = ctrlH
        cboyearlevel.Left = lblfilters.Right + 4
        cboyearlevel.Top = filterTop
        cboyearlevel.Font = New Font("Segoe UI Semibold", 7.5F)
        cboyearlevel.ForeColor = clrPrimary
        cboyearlevel.ItemHeight = 18
        cboyearlevel.DropDownHeight = 80

        ' ── Grid container ────────────────────────────────────────
        Dim barH As Integer = 42
        Dim gridTop As Integer = filterTop + ctrlH + 8
        pnlGridContainer.Left = mL : pnlGridContainer.Top = gridTop
        pnlGridContainer.Width = W - mL - mR
        pnlGridContainer.Height = Math.Max(barH + 20, H - mB - gridTop)
        pnlGridContainer.Tag = 10
        pnlGridContainer.Invalidate()
        ApplyRoundedRegion(pnlGridContainer)

        pnlTableWrapper.Left = 0 : pnlTableWrapper.Top = 0
        pnlTableWrapper.Width = pnlGridContainer.ClientSize.Width
        pnlTableWrapper.Height = pnlGridContainer.ClientSize.Height - barH

        dtglogs.ColumnHeadersHeight = 30
        dtglogs.RowTemplate.Height = 60
        For Each col As DataGridViewColumn In dtglogs.Columns
            col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
            col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
            col.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            col.Resizable = DataGridViewTriState.False
        Next
    End Sub

    Private Sub pnlGridContainer_Resize(sender As Object, e As EventArgs)
        ApplyRoundedRegion(pnlGridContainer)
    End Sub

    Private Sub ApplyRoundedRegion(pnl As Panel)
        If pnl Is Nothing OrElse pnl.Width <= 0 OrElse pnl.Height <= 0 Then Exit Sub
        Dim radius As Integer = If(pnl.Tag IsNot Nothing, CInt(pnl.Tag), 10)
        Dim path As New GraphicsPath()
        Dim r As Integer = radius * 2
        path.AddArc(0, 0, r, r, 180, 90)
        path.AddArc(pnl.Width - r, 0, r, r, 270, 90)
        path.AddArc(pnl.Width - r, pnl.Height - r, r, r, 0, 90)
        path.AddArc(0, pnl.Height - r, r, r, 90, 90)
        path.CloseFigure()
        pnl.Region = New Region(path)
    End Sub

    Private Sub pnlGridContainer_Paint(sender As Object, e As PaintEventArgs)
        Dim pnl As Panel = DirectCast(sender, Panel)
        Dim radius As Integer = If(pnl.Tag IsNot Nothing, CInt(pnl.Tag), 10)
        Dim rect As New Rectangle(0, 0, pnl.Width - 1, pnl.Height - 1)
        Dim path As New GraphicsPath()
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias
        path.AddArc(rect.X, rect.Y, radius * 2, radius * 2, 180, 90)
        path.AddArc(rect.Right - radius * 2, rect.Y, radius * 2, radius * 2, 270, 90)
        path.AddArc(rect.Right - radius * 2, rect.Bottom - radius * 2, radius * 2, radius * 2, 0, 90)
        path.AddArc(rect.X, rect.Bottom - radius * 2, radius * 2, radius * 2, 90, 90)
        path.CloseFigure()
        e.Graphics.FillPath(New SolidBrush(Color.White), path)
        Using borderPen As New Pen(Color.FromArgb(210, 225, 245), 1.5F)
            e.Graphics.DrawPath(borderPen, path)
        End Using
    End Sub

    Private Sub DrawRoundedButton(e As PaintEventArgs, btn As Button, fillColor As Color)
        Dim radius As Integer = CInt(btn.Height * 0.45F)
        Dim rect As New Rectangle(0, 0, btn.Width - 1, btn.Height - 1)
        Dim path As New GraphicsPath()
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias
        e.Graphics.Clear(If(btn.Parent IsNot Nothing, btn.Parent.BackColor, Color.White))
        path.AddArc(rect.X, rect.Y, radius, radius, 180, 90)
        path.AddArc(rect.Right - radius, rect.Y, radius, radius, 270, 90)
        path.AddArc(rect.Right - radius, rect.Bottom - radius, radius, radius, 0, 90)
        path.AddArc(rect.X, rect.Bottom - radius, radius, radius, 90, 90)
        path.CloseFigure()
        e.Graphics.FillPath(New SolidBrush(fillColor), path)
        Using sf As New StringFormat() With {.Alignment = StringAlignment.Center,
                                              .LineAlignment = StringAlignment.Center}
            e.Graphics.DrawString(btn.Text, btn.Font, Brushes.White, rect, sf)
        End Using
    End Sub

    Private Sub btnrefresh_Click(sender As Object, e As EventArgs) Handles btnrefresh.Click
        LoadStrandsAndBuildCombo()
        LoadLogs()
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

    Private Sub logspanel_Paint(sender As Object, e As PaintEventArgs) Handles logspanel.Paint
    End Sub

End Class