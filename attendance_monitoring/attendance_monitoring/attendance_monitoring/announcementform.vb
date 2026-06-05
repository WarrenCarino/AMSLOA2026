Imports System.Drawing.Drawing2D

Public Class announcementform

    Private WithEvents tmrClock As New Timer()
    Private pnlGridContainer As Panel
    Private pnlTableWrapper As Panel
    Private hoveredRow As Integer = -1
    Private _selectedAnnouncementID As Integer = -1
    Private _selectedStatus As String = "Active"

    ' ── Color palette ─────────────────────────────────────────────────
    Private ReadOnly clrPrimary As Color = Color.FromArgb(23, 99, 207)
    Private ReadOnly clrPrimaryLight As Color = Color.FromArgb(240, 246, 255)
    Private ReadOnly clrPrimaryMid As Color = Color.FromArgb(214, 230, 255)
    Private ReadOnly clrBorder As Color = Color.FromArgb(228, 235, 248)
    Private ReadOnly clrBodyFg As Color = Color.FromArgb(22, 34, 55)
    Private ReadOnly clrSubFg As Color = Color.FromArgb(100, 116, 139)
    Private ReadOnly clrRowEven As Color = Color.FromArgb(247, 250, 255)
    Private ReadOnly clrActive As Color = Color.FromArgb(220, 245, 220)
    Private ReadOnly clrInactive As Color = Color.FromArgb(255, 230, 230)
    Private ReadOnly clrActiveFg As Color = Color.FromArgb(30, 130, 30)
    Private ReadOnly clrInactiveFg As Color = Color.FromArgb(180, 30, 30)

    ' ══════════════════════════════════════════════════════════════════
    '  FORM LOAD
    ' ══════════════════════════════════════════════════════════════════
    Private Sub announcementform_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.DoubleBuffered = True

        pnlGridContainer = New Panel()
        pnlGridContainer.BackColor = Color.White
        pnlGridContainer.BorderStyle = BorderStyle.None
        AddHandler pnlGridContainer.Paint, AddressOf pnlGridContainer_Paint
        AddHandler pnlGridContainer.Resize, AddressOf pnlGridContainer_Resize
        studentlistpanel.Controls.Add(pnlGridContainer)

        pnlTableWrapper = New Panel()
        pnlTableWrapper.BackColor = Color.White
        pnlTableWrapper.BorderStyle = BorderStyle.None
        pnlGridContainer.Controls.Add(pnlTableWrapper)
        dtgannouncement.Dock = DockStyle.Fill
        pnlTableWrapper.Controls.Add(dtgannouncement)

        dpannouncement.Format = DateTimePickerFormat.Custom
        dpannouncement.CustomFormat = "MM/dd/yyyy"
        dpannouncement.Value = DateTime.Now
        dpannouncement.CalendarForeColor = clrPrimary
        dpannouncement.CalendarTitleBackColor = clrPrimary
        dpannouncement.CalendarTitleForeColor = Color.White
        dpannouncement.CalendarMonthBackground = Color.White
        dpannouncement.ForeColor = clrPrimary

        txttitle.BorderStyle = BorderStyle.FixedSingle
        txttitle.ForeColor = clrBodyFg
        txtdescription.BorderStyle = BorderStyle.FixedSingle
        txtdescription.ForeColor = clrBodyFg
        txtdescription.Multiline = True
        txtdescription.ScrollBars = ScrollBars.None

        AddHandler Me.Resize, AddressOf announcementform_Resize

        ConfigureGrid()
        RepositionControls()
        LoadAnnouncements()

        tmrClock.Interval = 1000
        tmrClock.Start()
    End Sub

    ' ══════════════════════════════════════════════════════════════════
    '  CONFIGURE GRID
    ' ══════════════════════════════════════════════════════════════════
    Private Sub ConfigureGrid()
        With dtgannouncement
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
            .Cursor = Cursors.Hand
            .ScrollBars = ScrollBars.None
            .ColumnHeadersDefaultCellStyle.BackColor = clrPrimary
            .ColumnHeadersDefaultCellStyle.ForeColor = Color.White
            .ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI Semibold", 8.5F, FontStyle.Bold)
            .ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
            .ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
            .ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None
            .DefaultCellStyle.Font = New Font("Segoe UI", 9.0F)
            .DefaultCellStyle.ForeColor = clrBodyFg
            .DefaultCellStyle.BackColor = Color.White
            .DefaultCellStyle.SelectionBackColor = clrPrimaryMid
            .DefaultCellStyle.SelectionForeColor = clrPrimary
            .AlternatingRowsDefaultCellStyle.BackColor = clrRowEven
            .AlternatingRowsDefaultCellStyle.SelectionBackColor = clrPrimaryMid
            .AlternatingRowsDefaultCellStyle.SelectionForeColor = clrPrimary
            .Margin = New Padding(0)
        End With
        dtgannouncement.RowTemplate.Height = 52
        dtgannouncement.Columns.Clear()

        Dim cols() As (name As String, header As String, weight As Single) = {
            ("colID", "ID", 50),
            ("colTitle", "TITLE", 250),
            ("colDate", "DATE", 110),
            ("colDescription", "DESCRIPTION", 390),
            ("colStatus", "STATUS", 100)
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
            dtgannouncement.Columns.Add(col)
        Next

        AddHandler dtgannouncement.CellPainting, AddressOf Grid_CellPainting
        AddHandler dtgannouncement.RowPrePaint, AddressOf Grid_RowPrePaint
        AddHandler dtgannouncement.MouseMove, AddressOf Grid_MouseMove
        AddHandler dtgannouncement.MouseLeave, AddressOf Grid_MouseLeave
        AddHandler dtgannouncement.SelectionChanged, AddressOf Grid_SelectionChanged
        AddHandler dtgannouncement.MouseWheel, AddressOf Grid_MouseWheel
    End Sub

    ' ══════════════════════════════════════════════════════════════════
    '  NORMALIZE STATUS
    ' ══════════════════════════════════════════════════════════════════
    Private Function NormalizeStatus(raw As String) As String
        Select Case raw.Trim().ToLower()
            Case "1", "active"
                Return "Active"
            Case "0", "inactive"
                Return "Inactive"
            Case Else
                Return "Active"
        End Select
    End Function

    ' ══════════════════════════════════════════════════════════════════
    '  GRID PAINTING
    ' ══════════════════════════════════════════════════════════════════
    Private Sub Grid_CellPainting(sender As Object, e As DataGridViewCellPaintingEventArgs)
        If e.RowIndex < 0 AndAlso e.ColumnIndex < 0 Then Exit Sub
        Dim g As Graphics = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit

        ' ── Header row ────────────────────────────────────────────────
        If e.RowIndex < 0 Then
            e.Handled = True
            g.FillRectangle(New SolidBrush(clrPrimary), e.CellBounds)
            If e.ColumnIndex >= 0 AndAlso e.ColumnIndex < dtgannouncement.Columns.Count - 1 Then
                Using sep As New Pen(Color.FromArgb(45, 255, 255, 255), 1)
                    g.DrawLine(sep, e.CellBounds.Right - 1, e.CellBounds.Top + 8,
                               e.CellBounds.Right - 1, e.CellBounds.Bottom - 8)
                End Using
            End If
            Dim hText As String = If(e.FormattedValue IsNot Nothing,
                                     e.FormattedValue.ToString().ToUpper(), "")
            Using sf As New StringFormat() With {.Alignment = StringAlignment.Center,
                                                  .LineAlignment = StringAlignment.Center,
                                                  .Trimming = StringTrimming.EllipsisCharacter}
                g.DrawString(hText, New Font("Segoe UI Semibold", 8.0F, FontStyle.Bold),
                             Brushes.White,
                             New Rectangle(e.CellBounds.X + 4, e.CellBounds.Y,
                                           e.CellBounds.Width - 8, e.CellBounds.Height), sf)
            End Using
            Exit Sub
        End If

        ' ── Data rows ─────────────────────────────────────────────────
        e.Handled = True
        Dim isHover As Boolean = (e.RowIndex = hoveredRow)
        Dim isSelected As Boolean = dtgannouncement.Rows(e.RowIndex).Selected
        Dim isEven As Boolean = (e.RowIndex Mod 2 = 1)
        Dim colName As String = If(e.ColumnIndex >= 0,
                                   dtgannouncement.Columns(e.ColumnIndex).Name, "")

        Dim rowStatusVal As String = "Active"
        Try
            Dim raw As Object = dtgannouncement.Rows(e.RowIndex).Cells("colStatus").Value
            rowStatusVal = NormalizeStatus(If(raw IsNot Nothing, raw.ToString(), "Active"))
        Catch
        End Try
        Dim isActive As Boolean = (rowStatusVal = "Active")

        Dim rowBg As Color
        If isSelected Then
            rowBg = clrPrimaryMid
        ElseIf isHover Then
            rowBg = clrPrimaryLight
        ElseIf isActive Then
            rowBg = If(isEven, Color.FromArgb(232, 248, 232), Color.FromArgb(240, 252, 240))
        Else
            rowBg = If(isEven, Color.FromArgb(255, 238, 238), Color.FromArgb(255, 245, 245))
        End If

        g.FillRectangle(New SolidBrush(rowBg), e.CellBounds)

        Using linePen As New Pen(clrBorder, 1)
            g.DrawLine(linePen, e.CellBounds.Left, e.CellBounds.Bottom - 1,
                       e.CellBounds.Right, e.CellBounds.Bottom - 1)
        End Using

        Dim cellVal As String = If(e.FormattedValue IsNot Nothing,
                                   e.FormattedValue.ToString(), "")
        If colName = "colStatus" Then cellVal = NormalizeStatus(cellVal)

        Dim fg As Color = If(isSelected, clrPrimary, clrBodyFg)

        ' ── STATUS badge ──────────────────────────────────────────────
        If colName = "colStatus" Then
            Dim badgeIsActive As Boolean = (cellVal = "Active")
            Dim badgeBg As Color = If(badgeIsActive, Color.FromArgb(34, 197, 94), Color.FromArgb(239, 68, 68))

            Dim badgeW As Integer = Math.Min(72, e.CellBounds.Width - 16)
            Dim badgeH As Integer = 22
            Dim badgeX As Integer = e.CellBounds.X + (e.CellBounds.Width - badgeW) \ 2
            Dim badgeY As Integer = e.CellBounds.Y + (e.CellBounds.Height - badgeH) \ 2
            Dim badgeRect As New Rectangle(badgeX, badgeY, badgeW, badgeH)

            Dim gp As New GraphicsPath()
            Dim r As Integer = 10
            gp.AddArc(badgeRect.X, badgeRect.Y, r * 2, r * 2, 180, 90)
            gp.AddArc(badgeRect.Right - r * 2, badgeRect.Y, r * 2, r * 2, 270, 90)
            gp.AddArc(badgeRect.Right - r * 2, badgeRect.Bottom - r * 2, r * 2, r * 2, 0, 90)
            gp.AddArc(badgeRect.X, badgeRect.Bottom - r * 2, r * 2, r * 2, 90, 90)
            gp.CloseFigure()
            g.FillPath(New SolidBrush(badgeBg), gp)

            Using sf As New StringFormat() With {.Alignment = StringAlignment.Center,
                                                  .LineAlignment = StringAlignment.Center}
                g.DrawString(cellVal, New Font("Segoe UI Semibold", 7.5F, FontStyle.Bold),
                             New SolidBrush(Color.White), badgeRect, sf)
            End Using

        ElseIf colName = "colDescription" Then
            Using sf As New StringFormat() With {.LineAlignment = StringAlignment.Center,
                                                  .Trimming = StringTrimming.EllipsisCharacter}
                g.DrawString(cellVal, New Font("Segoe UI", 9.0F), New SolidBrush(fg),
                             New Rectangle(e.CellBounds.X + 20, e.CellBounds.Y,
                                           e.CellBounds.Width - 22, e.CellBounds.Height), sf)
            End Using
        Else
            Using sf As New StringFormat() With {.Alignment = StringAlignment.Center,
                                                  .LineAlignment = StringAlignment.Center,
                                                  .Trimming = StringTrimming.EllipsisCharacter}
                g.DrawString(cellVal, New Font("Segoe UI", 9.0F), New SolidBrush(fg),
                             e.CellBounds, sf)
            End Using
        End If
    End Sub

    Private Sub Grid_RowPrePaint(sender As Object, e As DataGridViewRowPrePaintEventArgs)
        e.PaintParts = e.PaintParts And Not DataGridViewPaintParts.Focus
    End Sub

    Private Sub Grid_MouseMove(sender As Object, e As MouseEventArgs)
        Dim hit = dtgannouncement.HitTest(e.X, e.Y)
        If hit.RowIndex <> hoveredRow Then
            hoveredRow = hit.RowIndex : dtgannouncement.Invalidate()
        End If
    End Sub

    Private Sub Grid_MouseLeave(sender As Object, e As EventArgs)
        hoveredRow = -1 : dtgannouncement.Invalidate()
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

    ' ══════════════════════════════════════════════════════════════════
    '  ROW SELECTED → POPULATE FORM FIELDS
    ' ══════════════════════════════════════════════════════════════════
    Private Sub Grid_SelectionChanged(sender As Object, e As EventArgs)
        If dtgannouncement.SelectedRows.Count = 0 Then Exit Sub
        Dim row As DataGridViewRow = dtgannouncement.SelectedRows(0)
        If row.Tag Is Nothing Then Exit Sub

        _selectedAnnouncementID = CInt(row.Tag.ToString())
        txttitle.Text = SafeCellStr(row, "colTitle")
        txtdescription.Text = SafeCellStr(row, "colDescription")
        _selectedStatus = NormalizeStatus(SafeCellStr(row, "colStatus"))
        UpdateToggleButtonLabel()

        Dim dateStr As String = SafeCellStr(row, "colDate")
        Dim parsedDate As DateTime
        If DateTime.TryParse(dateStr, parsedDate) Then
            dpannouncement.Value = parsedDate
        Else
            dpannouncement.Value = DateTime.Now
        End If
    End Sub

    Private Sub UpdateToggleButtonLabel()
        If _selectedAnnouncementID < 0 Then
            btnToggleStatus.Text = "Set Inactive"
            btnToggleStatus.BackColor = Color.FromArgb(150, 150, 150)
        ElseIf _selectedStatus = "Active" Then
            btnToggleStatus.Text = "Set Inactive"
            btnToggleStatus.BackColor = Color.FromArgb(200, 50, 50)
        Else
            btnToggleStatus.Text = "Set Active"
            btnToggleStatus.BackColor = Color.FromArgb(34, 139, 34)
        End If
        btnToggleStatus.Invalidate()
    End Sub

    Private Function SafeCellStr(row As DataGridViewRow, colName As String) As String
        Try
            If row.Cells(colName).Value IsNot Nothing Then
                Return row.Cells(colName).Value.ToString()
            End If
        Catch
        End Try
        Return ""
    End Function

    ' ══════════════════════════════════════════════════════════════════
    '  LOAD ANNOUNCEMENTS
    ' ══════════════════════════════════════════════════════════════════
    Private Sub LoadAnnouncements()
        Dim sql As String =
            "SELECT ANNOUNCEMENT_ID, TITLE, DESCRIPTION, " &
            "DATE_FORMAT(ANNOUNCEMENT_DATE, '%m/%d/%Y') AS ANNOUNCEMENT_DATE, " &
            "STATUS " &
            "FROM announcement_table " &
            "ORDER BY ANNOUNCEMENT_DATE DESC"

        Dim dt As DataTable = FetchData(sql)
        dtgannouncement.Rows.Clear()

        If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
            For Each dr As DataRow In dt.Rows
                Dim i As Integer = dtgannouncement.Rows.Add()
                dtgannouncement.Rows(i).Cells("colID").Value = dr("ANNOUNCEMENT_ID").ToString()
                dtgannouncement.Rows(i).Cells("colTitle").Value = dr("TITLE").ToString()
                dtgannouncement.Rows(i).Cells("colDate").Value = dr("ANNOUNCEMENT_DATE").ToString()
                dtgannouncement.Rows(i).Cells("colDescription").Value = dr("DESCRIPTION").ToString()
                dtgannouncement.Rows(i).Cells("colStatus").Value =
                    NormalizeStatus(dr("STATUS").ToString())
                dtgannouncement.Rows(i).Tag = dr("ANNOUNCEMENT_ID").ToString()
            Next
        End If

        HideScrollBar(dtgannouncement)
        ClearForm()
    End Sub

    Private Declare Function ShowScrollBar Lib "user32" (
        hWnd As IntPtr, wBar As Integer, bShow As Boolean) As Boolean
    Private Const SB_BOTH As Integer = 3

    Private Sub HideScrollBar(ctrl As Control)
        Try : ShowScrollBar(ctrl.Handle, SB_BOTH, False) : Catch : End Try
    End Sub

    ' ══════════════════════════════════════════════════════════════════
    '  ADD
    ' ══════════════════════════════════════════════════════════════════
    Private Sub btnadd_Click(sender As Object, e As EventArgs) Handles btnadd.Click
        Dim title As String = txttitle.Text.Trim()
        Dim desc As String = txtdescription.Text.Trim()
        Dim dt As String = dpannouncement.Value.ToString("yyyy-MM-dd HH:mm:ss")

        If String.IsNullOrWhiteSpace(title) Then
            MsgBox("Please enter a title.", MsgBoxStyle.Exclamation, "Validation")
            txttitle.Focus() : Exit Sub
        End If
        If String.IsNullOrWhiteSpace(desc) Then
            MsgBox("Please enter a description.", MsgBoxStyle.Exclamation, "Validation")
            txtdescription.Focus() : Exit Sub
        End If

        Dim sql As String =
            "INSERT INTO announcement_table (TITLE, DESCRIPTION, ANNOUNCEMENT_DATE, STATUS) " &
            "VALUES (@title, @desc, @dt, 'Active')"
        Dim params As New Dictionary(Of String, Object) From {
            {"@title", title}, {"@desc", desc}, {"@dt", dt}
        }

        If ExecuteNonQuery(sql, params) Then
            MsgBox("Announcement added successfully.", MsgBoxStyle.Information, "Success")
            LoadAnnouncements()
        Else
            MsgBox("Failed to add announcement.", MsgBoxStyle.Critical, "Error")
        End If
    End Sub

    ' ══════════════════════════════════════════════════════════════════
    '  UPDATE
    ' ══════════════════════════════════════════════════════════════════
    Private Sub btnupdate_Click(sender As Object, e As EventArgs) Handles btnupdate.Click
        If _selectedAnnouncementID < 0 Then
            MsgBox("Please select a row to update.", MsgBoxStyle.Exclamation, "No Selection")
            Exit Sub
        End If

        Dim title As String = txttitle.Text.Trim()
        Dim desc As String = txtdescription.Text.Trim()
        Dim dt As String = dpannouncement.Value.ToString("yyyy-MM-dd HH:mm:ss")

        If String.IsNullOrWhiteSpace(title) Then
            MsgBox("Please enter a title.", MsgBoxStyle.Exclamation, "Validation")
            txttitle.Focus() : Exit Sub
        End If
        If String.IsNullOrWhiteSpace(desc) Then
            MsgBox("Please enter a description.", MsgBoxStyle.Exclamation, "Validation")
            txtdescription.Focus() : Exit Sub
        End If

        Dim sql As String =
            "UPDATE announcement_table " &
            "SET TITLE=@title, DESCRIPTION=@desc, ANNOUNCEMENT_DATE=@dt " &
            "WHERE ANNOUNCEMENT_ID=@id"
        Dim params As New Dictionary(Of String, Object) From {
            {"@title", title}, {"@desc", desc},
            {"@dt", dt}, {"@id", _selectedAnnouncementID}
        }

        If ExecuteNonQuery(sql, params) Then
            MsgBox("Announcement updated successfully.", MsgBoxStyle.Information, "Success")
            LoadAnnouncements()
        Else
            MsgBox("Failed to update announcement.", MsgBoxStyle.Critical, "Error")
        End If
    End Sub

    ' ══════════════════════════════════════════════════════════════════
    '  TOGGLE STATUS
    ' ══════════════════════════════════════════════════════════════════
    Private Sub btnToggleStatus_Click(sender As Object, e As EventArgs) Handles btnToggleStatus.Click
        If _selectedAnnouncementID < 0 Then
            MsgBox("Please select an announcement row first.",
                   MsgBoxStyle.Exclamation, "No Selection")
            Exit Sub
        End If

        Dim newStatus As String = If(_selectedStatus = "Active", "Inactive", "Active")

        Dim confirm As MsgBoxResult =
            MsgBox("Set this announcement to " & newStatus & "?",
                   MsgBoxStyle.Question Or MsgBoxStyle.YesNo, "Confirm")
        If confirm <> MsgBoxResult.Yes Then Exit Sub

        Dim sql As String =
            "UPDATE announcement_table SET STATUS=@status WHERE ANNOUNCEMENT_ID=@id"
        Dim params As New Dictionary(Of String, Object) From {
            {"@status", newStatus}, {"@id", _selectedAnnouncementID}
        }

        If ExecuteNonQuery(sql, params) Then
            MsgBox("Status changed to " & newStatus & ".", MsgBoxStyle.Information, "Updated")
            LoadAnnouncements()
        Else
            MsgBox("Failed to update status.", MsgBoxStyle.Critical, "Error")
        End If
    End Sub

    ' ══════════════════════════════════════════════════════════════════
    '  CLEAR FORM
    ' ══════════════════════════════════════════════════════════════════
    Private Sub btnclear_Click(sender As Object, e As EventArgs) Handles btnclear.Click
        ClearForm()
    End Sub

    Private Sub ClearForm()
        _selectedAnnouncementID = -1
        _selectedStatus = "Active"
        txttitle.Clear()
        txtdescription.Clear()
        dpannouncement.Value = DateTime.Now
        If dtgannouncement.SelectedRows.Count > 0 Then
            dtgannouncement.ClearSelection()
        End If
        UpdateToggleButtonLabel()
    End Sub

    ' ══════════════════════════════════════════════════════════════════
    '  EXECUTE NON-QUERY
    ' ══════════════════════════════════════════════════════════════════
    Private Function ExecuteNonQuery(sql As String,
            Optional params As Dictionary(Of String, Object) = Nothing) As Boolean
        Try
            Return ExecuteQuery(sql, params)
        Catch ex As Exception
            Return False
        End Try
    End Function

    ' ══════════════════════════════════════════════════════════════════
    '  CLOCK
    ' ══════════════════════════════════════════════════════════════════
    Private Sub tmrClock_Tick(sender As Object, e As EventArgs) Handles tmrClock.Tick
        lbltime.Text = DateTime.Now.ToString("hh:mm:ss tt")
    End Sub

    Private Sub announcementform_Resize(sender As Object, e As EventArgs)
        If Me.ClientSize.Width = 0 OrElse Me.ClientSize.Height = 0 Then Exit Sub
        RepositionControls()
    End Sub

    ' ══════════════════════════════════════════════════════════════════
    '  LAYOUT
    ' ══════════════════════════════════════════════════════════════════
    Private Sub RepositionControls()
        studentlistpanel.Location = New Point(0, 0)
        studentlistpanel.Size = Me.ClientSize

        Dim W As Integer = studentlistpanel.Width
        Dim H As Integer = studentlistpanel.Height
        If W < 10 OrElse H < 10 Then Exit Sub

        Dim scale As Single = Math.Min(W / 1280.0F, H / 720.0F)

        Dim fontSizeTitle As Single = Math.Max(8.0F, 22.0F * scale)
        Dim fontSizeDate As Single = Math.Max(6.0F, 13.0F * scale)
        Dim fontSizeLabel As Single = Math.Max(6.0F, 11.0F * scale)
        Dim fontSizeCombo As Single = Math.Max(5.0F, 9.0F * scale)
        Dim fontSizeBtn As Single = Math.Max(5.0F, 11.0F * scale)
        Dim fontSizeTime As Single = Math.Max(6.0F, 13.0F * scale)
        Dim fontSizeGrid As Single = Math.Max(5.0F, 9.0F * scale)
        Dim fontSizeInput As Single = Math.Max(5.0F, 10.0F * scale)

        Dim mL As Integer = CInt(40 * scale)
        Dim mT As Integer = CInt(15 * scale)
        Dim mR As Integer = CInt(50 * scale)
        Dim mB As Integer = CInt(15 * scale)
        Dim gap As Integer = CInt(8 * scale)
        Dim rowH As Integer = CInt(30 * scale)
        Dim rowGap As Integer = CInt(8 * scale)
        Dim dtpH As Integer = CInt(28 * scale)
        Dim dtpW As Integer = CInt(145 * scale)
        Dim descH As Integer = CInt(68 * scale)
        Dim cornerR As Integer = CInt(10 * scale)
        Dim btnH As Integer = CInt(30 * scale)
        Dim btnW As Integer = CInt(95 * scale)
        Dim btnGap As Integer = CInt(6 * scale)
        Dim lblW As Integer = CInt(120 * scale)
        Dim inputW As Integer = CInt(400 * scale)
        Dim rightEdge As Integer = W - mR

        ' ── Header ───────────────────────────────────────────────────
        lblannouncement.AutoSize = False
        lblannouncement.Left = mL : lblannouncement.Top = mT
        lblannouncement.Width = CInt(320 * scale) : lblannouncement.Height = CInt(32 * scale)
        lblannouncement.Font = New Font("Segoe UI", fontSizeTitle, FontStyle.Bold)
        lblannouncement.ForeColor = clrPrimary

        lbldate.AutoSize = False
        lbldate.Text = DateTime.Now.ToString("MMMM dd, yyyy")
        lbldate.Left = mL : lbldate.Top = lblannouncement.Bottom + CInt(4 * scale)
        lbldate.Width = CInt(260 * scale) : lbldate.Height = CInt(30 * scale)
        lbldate.Font = New Font("Segoe UI Semibold", fontSizeDate, FontStyle.Bold)
        lbldate.ForeColor = clrPrimary

        lbltime.AutoSize = False
        lbltime.Text = DateTime.Now.ToString("hh:mm:ss tt")
        lbltime.Width = CInt(160 * scale) : lbltime.Height = CInt(30 * scale)
        lbltime.Left = rightEdge - lbltime.Width : lbltime.Top = lbldate.Top
        lbltime.Font = New Font("Segoe UI Semibold", fontSizeTime, FontStyle.Bold)
        lbltime.ForeColor = clrPrimary : lbltime.TextAlign = ContentAlignment.MiddleRight

        ' ── Form fields ──────────────────────────────────────────────
        Dim secTop As Integer = lbldate.Bottom + CInt(25 * scale)
        Dim inputLeft As Integer = mL + lblW + gap

        lbltitle.AutoSize = False
        lbltitle.Left = mL : lbltitle.Top = secTop
        lbltitle.Width = lblW : lbltitle.Height = rowH
        lbltitle.Font = New Font("Segoe UI Semibold", fontSizeLabel, FontStyle.Bold)
        lbltitle.ForeColor = clrPrimary : lbltitle.TextAlign = ContentAlignment.MiddleLeft

        txttitle.Left = inputLeft : txttitle.Top = secTop
        txttitle.Width = inputW : txttitle.Height = rowH
        txttitle.Font = New Font("Segoe UI", fontSizeInput)

        Dim dateY As Integer = secTop + rowH + rowGap
        lbldateannouncement.AutoSize = False
        lbldateannouncement.Left = mL : lbldateannouncement.Top = dateY
        lbldateannouncement.Width = lblW : lbldateannouncement.Height = dtpH
        lbldateannouncement.Font = New Font("Segoe UI Semibold", fontSizeLabel, FontStyle.Bold)
        lbldateannouncement.ForeColor = clrPrimary
        lbldateannouncement.TextAlign = ContentAlignment.MiddleLeft

        dpannouncement.Left = inputLeft : dpannouncement.Top = dateY
        dpannouncement.Width = dtpW
        dpannouncement.Font = New Font("Segoe UI Semibold", fontSizeCombo, FontStyle.Bold)

        Dim descY As Integer = dateY + dtpH + rowGap
        lbldescription.AutoSize = False
        lbldescription.Left = mL : lbldescription.Top = descY
        lbldescription.Width = lblW : lbldescription.Height = rowH
        lbldescription.Font = New Font("Segoe UI Semibold", fontSizeLabel, FontStyle.Bold)
        lbldescription.ForeColor = clrPrimary : lbldescription.TextAlign = ContentAlignment.TopLeft

        txtdescription.Left = inputLeft : txtdescription.Top = descY
        txtdescription.Width = inputW : txtdescription.Height = descH
        txtdescription.Font = New Font("Segoe UI", fontSizeInput)

        ' ── Buttons ──────────────────────────────────────────────────
        ' Layout: Row 1 → Add | Update
        '         Row 2 → Set Inactive/Active (same size as old Delete) | Clear
        Dim col2L As Integer = rightEdge - btnW
        Dim col1L As Integer = col2L - btnGap - btnW
        Dim row1T As Integer = secTop
        Dim row2T As Integer = secTop + btnH + btnGap

        StyleActionBtn(btnadd, col1L, row1T, btnW, btnH, fontSizeBtn,
                       clrPrimary, Color.White) : btnadd.Text = "Add"
        StyleActionBtn(btnupdate, col2L, row1T, btnW, btnH, fontSizeBtn,
                       clrPrimary, Color.White) : btnupdate.Text = "Update"

        ' Set Inactive — same width/height as the old Delete button
        btnToggleStatus.Width = btnW
        btnToggleStatus.Height = btnH
        btnToggleStatus.Left = col1L
        btnToggleStatus.Top = row2T
        btnToggleStatus.Font = New Font("Segoe UI Semibold", fontSizeBtn, FontStyle.Bold)
        btnToggleStatus.ForeColor = Color.White
        btnToggleStatus.FlatStyle = FlatStyle.Flat
        btnToggleStatus.FlatAppearance.BorderSize = 0
        btnToggleStatus.Cursor = Cursors.Hand
        btnToggleStatus.BringToFront()
        UpdateToggleButtonLabel()

        btnclear.Width = btnW : btnclear.Height = btnH
        btnclear.Left = col2L : btnclear.Top = row2T
        btnclear.Font = New Font("Segoe UI Semibold", fontSizeBtn, FontStyle.Bold)
        btnclear.ForeColor = clrPrimary : btnclear.BackColor = Color.White
        btnclear.FlatStyle = FlatStyle.Flat
        btnclear.FlatAppearance.BorderColor = clrPrimary
        btnclear.FlatAppearance.BorderSize = 1
        btnclear.Text = "Clear" : btnclear.Cursor = Cursors.Hand
        btnclear.BringToFront() : btnclear.Invalidate()

        ' ── Grid container ────────────────────────────────────────────
        Dim gridTop As Integer = txtdescription.Bottom + CInt(18 * scale)
        Dim gridBottom As Integer = H - mB

        pnlGridContainer.Left = mL : pnlGridContainer.Top = gridTop
        pnlGridContainer.Width = rightEdge - mL
        pnlGridContainer.Height = Math.Max(20, gridBottom - gridTop)
        pnlGridContainer.Tag = cornerR
        pnlGridContainer.BringToFront()
        pnlGridContainer.Invalidate()
        ApplyRoundedRegion(pnlGridContainer)

        pnlTableWrapper.Left = 0 : pnlTableWrapper.Top = 0
        pnlTableWrapper.Width = pnlGridContainer.ClientSize.Width
        pnlTableWrapper.Height = pnlGridContainer.ClientSize.Height

        dtgannouncement.ColumnHeadersHeight = CInt(40 * scale)
        dtgannouncement.RowTemplate.Height = CInt(48 * scale)
        dtgannouncement.DefaultCellStyle.Font = New Font("Segoe UI", fontSizeGrid)
        For Each col As DataGridViewColumn In dtgannouncement.Columns
            col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
            col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
            col.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            col.Resizable = DataGridViewTriState.False
        Next
    End Sub

    Private Sub StyleActionBtn(btn As Button, l As Integer, t As Integer,
                                w As Integer, h As Integer, fontSize As Single,
                                bg As Color, fg As Color)
        btn.Width = w : btn.Height = h : btn.Left = l : btn.Top = t
        btn.Font = New Font("Segoe UI Semibold", fontSize, FontStyle.Bold)
        btn.ForeColor = fg : btn.BackColor = bg
        btn.FlatStyle = FlatStyle.Flat : btn.FlatAppearance.BorderSize = 0
        btn.Cursor = Cursors.Hand : btn.BringToFront() : btn.Invalidate()
    End Sub

    ' ══════════════════════════════════════════════════════════════════
    '  ROUNDED CONTAINER
    ' ══════════════════════════════════════════════════════════════════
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
        path.AddArc(rect.Right - radius * 2, rect.Bottom - radius * 2,
                    radius * 2, radius * 2, 0, 90)
        path.AddArc(rect.X, rect.Bottom - radius * 2, radius * 2, radius * 2, 90, 90)
        path.CloseFigure()
        e.Graphics.FillPath(New SolidBrush(Color.White), path)
        Using borderPen As New Pen(Color.FromArgb(210, 225, 245), 1.5F)
            e.Graphics.DrawPath(borderPen, path)
        End Using
    End Sub

    ' ══════════════════════════════════════════════════════════════════
    '  ROUNDED BUTTON PAINTERS
    ' ══════════════════════════════════════════════════════════════════
    Private Sub btnadd_Paint(sender As Object, e As PaintEventArgs) Handles btnadd.Paint
        DrawRoundedButton(e, btnadd, btnadd.BackColor, Color.White)
    End Sub
    Private Sub btnupdate_Paint(sender As Object, e As PaintEventArgs) Handles btnupdate.Paint
        DrawRoundedButton(e, btnupdate, btnupdate.BackColor, Color.White)
    End Sub
    Private Sub btnclear_Paint(sender As Object, e As PaintEventArgs) Handles btnclear.Paint
        DrawRoundedButton(e, btnclear, btnclear.BackColor, clrPrimary, clrPrimary)
    End Sub
    Private Sub btnToggleStatus_Paint(sender As Object, e As PaintEventArgs) Handles btnToggleStatus.Paint
        DrawRoundedButton(e, btnToggleStatus, btnToggleStatus.BackColor, Color.White)
    End Sub

    Private Sub DrawRoundedButton(e As PaintEventArgs, btn As Button,
                                   fill As Color, textColor As Color,
                                   Optional borderColor As Color = Nothing)
        Dim radius As Integer = CInt(btn.Height * 0.4F)
        Dim rect As New Rectangle(0, 0, btn.Width - 1, btn.Height - 1)
        Dim path As New GraphicsPath()
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias
        e.Graphics.Clear(If(btn.Parent IsNot Nothing, btn.Parent.BackColor, Color.White))
        path.AddArc(rect.X, rect.Y, radius, radius, 180, 90)
        path.AddArc(rect.Right - radius, rect.Y, radius, radius, 270, 90)
        path.AddArc(rect.Right - radius, rect.Bottom - radius, radius, radius, 0, 90)
        path.AddArc(rect.X, rect.Bottom - radius, radius, radius, 90, 90)
        path.CloseFigure()
        e.Graphics.FillPath(New SolidBrush(fill), path)
        If borderColor <> Nothing AndAlso borderColor <> Color.Empty Then
            e.Graphics.DrawPath(New Pen(borderColor, 1.5F), path)
        End If
        Using sf As New StringFormat() With {.Alignment = StringAlignment.Center,
                                              .LineAlignment = StringAlignment.Center}
            e.Graphics.DrawString(btn.Text, btn.Font, New SolidBrush(textColor),
                                  New RectangleF(rect.X, rect.Y, rect.Width, rect.Height), sf)
        End Using
    End Sub

    ' ══════════════════════════════════════════════════════════════════
    '  HOVER EFFECTS
    ' ══════════════════════════════════════════════════════════════════
    Private Sub btnadd_MouseEnter(s As Object, e As EventArgs) Handles btnadd.MouseEnter
        btnadd.BackColor = Color.FromArgb(18, 80, 170) : btnadd.Invalidate()
    End Sub
    Private Sub btnadd_MouseLeave(s As Object, e As EventArgs) Handles btnadd.MouseLeave
        btnadd.BackColor = clrPrimary : btnadd.Invalidate()
    End Sub
    Private Sub btnupdate_MouseEnter(s As Object, e As EventArgs) Handles btnupdate.MouseEnter
        btnupdate.BackColor = Color.FromArgb(18, 80, 170) : btnupdate.Invalidate()
    End Sub
    Private Sub btnupdate_MouseLeave(s As Object, e As EventArgs) Handles btnupdate.MouseLeave
        btnupdate.BackColor = clrPrimary : btnupdate.Invalidate()
    End Sub
    Private Sub btnclear_MouseEnter(s As Object, e As EventArgs) Handles btnclear.MouseEnter
        btnclear.BackColor = Color.FromArgb(235, 241, 255) : btnclear.Invalidate()
    End Sub
    Private Sub btnclear_MouseLeave(s As Object, e As EventArgs) Handles btnclear.MouseLeave
        btnclear.BackColor = Color.White : btnclear.Invalidate()
    End Sub
    Private Sub btnToggleStatus_MouseEnter(s As Object, e As EventArgs) Handles btnToggleStatus.MouseEnter
        If _selectedStatus = "Active" Then
            btnToggleStatus.BackColor = Color.FromArgb(160, 30, 30)
        Else
            btnToggleStatus.BackColor = Color.FromArgb(22, 110, 22)
        End If
        btnToggleStatus.Invalidate()
    End Sub
    Private Sub btnToggleStatus_MouseLeave(s As Object, e As EventArgs) Handles btnToggleStatus.MouseLeave
        UpdateToggleButtonLabel()
    End Sub

    ' ══════════════════════════════════════════════════════════════════
    '  STUBS
    ' ══════════════════════════════════════════════════════════════════
    Private Sub lbldateannouncement_Click(sender As Object,
            e As EventArgs) Handles lbldateannouncement.Click
    End Sub
    Private Sub dtgannouncement_CellContentClick(sender As Object,
            e As DataGridViewCellEventArgs) Handles dtgannouncement.CellContentClick
    End Sub
    Private Sub studentlistpanel_Paint(sender As Object,
            e As PaintEventArgs) Handles studentlistpanel.Paint
    End Sub

End Class