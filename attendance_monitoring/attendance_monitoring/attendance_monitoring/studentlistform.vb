Imports System.IO
Imports System.Drawing.Drawing2D
Imports System.Drawing.Imaging
Imports System.Runtime.InteropServices
Imports System.Linq

Public Class studentlistform

    Private Declare Function ShowScrollBar Lib "user32" (
        hWnd As IntPtr, wBar As Integer, bShow As Boolean) As Boolean
    Private Const SB_VERT As Integer = 1
    Private Const SB_HORIZ As Integer = 0
    Private Const SB_BOTH As Integer = 3

    Private Sub HideScrollBar(ctrl As Control, Optional bar As Integer = SB_BOTH)
        Try
            ShowScrollBar(ctrl.Handle, bar, False)
        Catch
        End Try
    End Sub

    Private Const ROW_HEIGHT As Integer = 60
    Private Const HEADER_HEIGHT As Integer = 28
    Private Const PAGINATION_HEIGHT As Integer = 52

    Private WithEvents tmrClock As New Timer()
    Private pnlGridContainer As Panel
    Private pnlTableWrapper As Panel
    Private hoveredRow As Integer = -1

    Private _allRows As New List(Of (cells As Object(), tag As Dictionary(Of String, String)))
    Private _currentPage As Integer = 1
    Private _pageSize As Integer = 13
    Private _totalPages As Integer = 1
    Private pnlPagination As Panel
    Private lblPageInfo As Label
    Private btnPrevPage As Button
    Private btnNextPage As Button
    Private btnFirstPage As Button
    Private btnLastPage As Button

    Private lblRecords As Label
    Private btnStrandDrop As Button
    Private btnYearDrop As Button
    Private btnImportExcelDyn As Button
    Private btnBatchPhoto As Button
    Private btnResizePhotos As Button

    Private _newImportedLRNs As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
    Private StudentPictureFolder As String = ""

    Private ReadOnly clrPrimary As Color = Color.FromArgb(23, 99, 207)
    Private ReadOnly clrPrimaryLight As Color = Color.FromArgb(240, 246, 255)
    Private ReadOnly clrPrimaryMid As Color = Color.FromArgb(214, 230, 255)
    Private ReadOnly clrBorder As Color = Color.FromArgb(228, 235, 248)
    Private ReadOnly clrBodyFg As Color = Color.FromArgb(22, 34, 55)
    Private ReadOnly clrSubFg As Color = Color.FromArgb(100, 116, 139)
    Private ReadOnly clrRowEven As Color = Color.FromArgb(247, 250, 255)
    Private ReadOnly clrNewRow As Color = Color.FromArgb(220, 252, 231)
    Private ReadOnly clrNewRowHover As Color = Color.FromArgb(134, 239, 172)
    Private ReadOnly clrNewRowFg As Color = Color.FromArgb(6, 95, 70)
    Private ReadOnly clrImportBtn As Color = Color.FromArgb(23, 99, 207)
    Private ReadOnly clrImportBtnHover As Color = Color.FromArgb(18, 80, 170)
    Private ReadOnly clrBatchBtn As Color = Color.FromArgb(23, 99, 207)
    Private ReadOnly clrBatchBtnHover As Color = Color.FromArgb(18, 80, 170)

    ' ══════════════════════════════════════════════════════════════════
    '  ENFORCE GRID SIZE — call whenever layout changes
    '  Sizes dtgstudentlist to exactly fit pnlTableWrapper and
    '  locks every existing row to ROW_HEIGHT pixels.
    ' ══════════════════════════════════════════════════════════════════
    Private Sub EnforceGridSize()
        If pnlTableWrapper Is Nothing OrElse dtgstudentlist Is Nothing Then Exit Sub
        Dim targetW As Integer = pnlTableWrapper.ClientSize.Width
        Dim targetH As Integer = pnlTableWrapper.ClientSize.Height
        If targetW <= 0 OrElse targetH <= 0 Then Exit Sub

        dtgstudentlist.SuspendLayout()
        dtgstudentlist.Left = 0
        dtgstudentlist.Top = 0
        dtgstudentlist.Width = targetW
        dtgstudentlist.Height = targetH
        dtgstudentlist.ColumnHeadersHeight = HEADER_HEIGHT
        dtgstudentlist.RowTemplate.Height = ROW_HEIGHT

        For Each row As DataGridViewRow In dtgstudentlist.Rows
            If row.Height <> ROW_HEIGHT Then row.Height = ROW_HEIGHT
        Next
        dtgstudentlist.ResumeLayout()
    End Sub

    ' ══════════════════════════════════════════════════════════════════
    '  LOAD STUDENT PICTURE FOLDER FROM DATABASE
    ' ══════════════════════════════════════════════════════════════════
    Private Sub LoadStudentPictureFolderFromDB()
        Try
            Dim dtPath As DataTable = FetchData(
                "SELECT FILE_PATH FROM settings_table WHERE SETTING_KEY = 'student_picfolder' LIMIT 1")
            If dtPath IsNot Nothing AndAlso dtPath.Rows.Count > 0 Then
                Dim savedPath As String = dtPath.Rows(0)(0).ToString().Trim()
                If Directory.Exists(savedPath) Then
                    StudentPictureFolder = savedPath
                End If
            End If
        Catch
        End Try
    End Sub

    Private Function LoadAndCheckPhoto(sourcePath As String,
                                       ByRef imgWidth As Integer,
                                       ByRef imgHeight As Integer,
                                       ByRef errMsg As String) As Bitmap
        errMsg = ""
        imgWidth = 0 : imgHeight = 0
        Try
            Dim bytes() As Byte = File.ReadAllBytes(sourcePath)
            Using ms As New MemoryStream(bytes)
                Dim tmp As Image = Image.FromStream(ms)
                imgWidth = tmp.Width : imgHeight = tmp.Height
                If imgWidth > 500 OrElse imgHeight > 500 Then
                    tmp.Dispose()
                    errMsg = String.Format("Image is {0}×{1} — must be 500×500 or smaller.", imgWidth, imgHeight)
                    Return Nothing
                End If
                Dim bmp As New Bitmap(tmp)
                tmp.Dispose()
                Return bmp
            End Using
        Catch ex As Exception
            errMsg = "Could not read the image file: " & ex.Message
            Return Nothing
        End Try
    End Function

    Private Function SaveOptimizedPhoto(optimizedBmp As Bitmap,
                                        destPath As String,
                                        ByRef errMsg As String) As Boolean
        errMsg = ""
        Try
            Dim jpegCodec As ImageCodecInfo = Nothing
            For Each codec As ImageCodecInfo In ImageCodecInfo.GetImageEncoders()
                If codec.MimeType = "image/jpeg" Then jpegCodec = codec : Exit For
            Next
            Dim encoderParams As New EncoderParameters(1)
            encoderParams.Param(0) = New EncoderParameter(Encoder.Quality, 92L)
            Dim imageBytes() As Byte
            Using ms As New MemoryStream()
                If jpegCodec IsNot Nothing Then
                    optimizedBmp.Save(ms, jpegCodec, encoderParams)
                Else
                    optimizedBmp.Save(ms, ImageFormat.Jpeg)
                End If
                imageBytes = ms.ToArray()
            End Using
            File.WriteAllBytes(destPath, imageBytes)
            Return True
        Catch ex As Exception
            errMsg = ex.Message
            Return False
        End Try
    End Function

    Private Function ShowCustomDialog(title As String, message As String,
                                      subMessage As String,
                                      iconChar As String, iconBg As Color, iconFg As Color,
                                      Optional btn1Text As String = "OK",
                                      Optional btn2Text As String = "",
                                      Optional btn1IsPrimary As Boolean = True) As Integer
        Dim result As Integer = 0
        Dim dlgW As Integer = 460
        Dim hasSecondBtn As Boolean = (btn2Text <> "")
        Dim msgLines As Integer = Math.Max(1, CInt(Math.Ceiling(message.Length / 52.0)))
        Dim subLines As Integer = If(subMessage <> "", Math.Max(1, CInt(Math.Ceiling(subMessage.Length / 60.0))), 0)
        Dim dlgH As Integer = 80 + (msgLines * 22) + (subLines * 18) + 80

        Dim clrDlgBg As Color = Color.FromArgb(15, 72, 168)
        Dim clrSubPanelBg As Color = Color.FromArgb(10, 55, 140)
        Dim clrSubPanelBorder As Color = Color.FromArgb(60, 120, 220)

        Dim dlg As New Form()
        dlg.Text = "" : dlg.FormBorderStyle = FormBorderStyle.None
        dlg.StartPosition = FormStartPosition.CenterParent
        dlg.BackColor = clrDlgBg
        dlg.Width = dlgW : dlg.Height = dlgH
        dlg.ShowInTaskbar = False

        Dim rc As Integer = 14
        Dim rPath As New GraphicsPath()
        rPath.AddArc(0, 0, rc * 2, rc * 2, 180, 90)
        rPath.AddArc(dlgW - rc * 2, 0, rc * 2, rc * 2, 270, 90)
        rPath.AddArc(dlgW - rc * 2, dlgH - rc * 2, rc * 2, rc * 2, 0, 90)
        rPath.AddArc(0, dlgH - rc * 2, rc * 2, rc * 2, 90, 90)
        rPath.CloseFigure()
        dlg.Region = New Region(rPath)

        AddHandler dlg.Paint,
            Sub(ds As Object, de As PaintEventArgs)
                de.Graphics.SmoothingMode = SmoothingMode.AntiAlias
                Using gb As New LinearGradientBrush(
                        New Point(0, 0), New Point(dlgW, dlg.Height),
                        Color.FromArgb(15, 72, 168), Color.FromArgb(23, 99, 207))
                    Dim bgPath As New GraphicsPath()
                    bgPath.AddArc(0, 0, rc * 2, rc * 2, 180, 90)
                    bgPath.AddArc(dlgW - rc * 2, 0, rc * 2, rc * 2, 270, 90)
                    bgPath.AddArc(dlgW - rc * 2, dlg.Height - rc * 2, rc * 2, rc * 2, 0, 90)
                    bgPath.AddArc(0, dlg.Height - rc * 2, rc * 2, rc * 2, 90, 90)
                    bgPath.CloseFigure()
                    de.Graphics.FillPath(gb, bgPath)
                End Using
                Using sb As New SolidBrush(Color.FromArgb(15, 255, 255, 255))
                    Dim pts() As Point = {New Point(0, 0), New Point(dlgW \ 2, 0),
                                          New Point(dlgW \ 4, dlg.Height), New Point(0, dlg.Height)}
                    de.Graphics.FillPolygon(sb, pts)
                End Using
                Using borderPen As New Pen(Color.FromArgb(60, 120, 220), 1.2F)
                    Dim borderPath As New GraphicsPath()
                    borderPath.AddArc(0, 0, rc * 2, rc * 2, 180, 90)
                    borderPath.AddArc(dlgW - rc * 2, 0, rc * 2, rc * 2, 270, 90)
                    borderPath.AddArc(dlgW - rc * 2, dlg.Height - rc * 2, rc * 2, rc * 2, 0, 90)
                    borderPath.AddArc(0, dlg.Height - rc * 2, rc * 2, rc * 2, 90, 90)
                    borderPath.CloseFigure()
                    de.Graphics.DrawPath(borderPen, borderPath)
                End Using
            End Sub

        Dim pnlIcon As New Panel()
        pnlIcon.Size = New Size(50, 50)
        pnlIcon.Location = New Point(24, 24)
        pnlIcon.BackColor = Color.Transparent
        AddHandler pnlIcon.Paint,
            Sub(ic As Object, ie As PaintEventArgs)
                ie.Graphics.SmoothingMode = SmoothingMode.AntiAlias
                ie.Graphics.FillEllipse(New SolidBrush(Color.FromArgb(40, 255, 255, 255)), 0, 0, 49, 49)
                ie.Graphics.FillEllipse(Brushes.White, 4, 4, 41, 41)
                Using sf As New StringFormat() With {.Alignment = StringAlignment.Center,
                                                      .LineAlignment = StringAlignment.Center}
                    ie.Graphics.DrawString(iconChar,
                        New Font("Segoe UI Symbol", 18.0F, FontStyle.Bold),
                        New SolidBrush(clrPrimary),
                        New Rectangle(4, 4, 41, 41), sf)
                End Using
            End Sub
        dlg.Controls.Add(pnlIcon)

        Dim lblDlgTitle As New Label()
        lblDlgTitle.Text = title
        lblDlgTitle.Font = New Font("Segoe UI Semibold", 11.0F, FontStyle.Bold)
        lblDlgTitle.ForeColor = Color.White
        lblDlgTitle.BackColor = Color.Transparent
        lblDlgTitle.AutoSize = False
        lblDlgTitle.Width = dlgW - 100 : lblDlgTitle.Height = 26
        lblDlgTitle.Location = New Point(84, 22)
        lblDlgTitle.TextAlign = ContentAlignment.MiddleLeft
        dlg.Controls.Add(lblDlgTitle)

        Dim lblMsg As New Label()
        lblMsg.Text = message
        lblMsg.Font = New Font("Segoe UI", 9.5F)
        lblMsg.ForeColor = Color.FromArgb(220, 235, 255)
        lblMsg.BackColor = Color.Transparent
        lblMsg.AutoSize = False
        lblMsg.Width = dlgW - 100 : lblMsg.Height = msgLines * 22 + 4
        lblMsg.Location = New Point(84, 52)
        lblMsg.TextAlign = ContentAlignment.TopLeft
        dlg.Controls.Add(lblMsg)

        Dim nextY As Integer = lblMsg.Bottom + 4

        If subMessage <> "" Then
            Dim pnlSub As New Panel()
            pnlSub.BackColor = Color.Transparent
            pnlSub.Size = New Size(dlgW - 48, subLines * 18 + 14)
            pnlSub.Location = New Point(24, nextY)
            AddHandler pnlSub.Paint,
                Sub(sp As Object, se As PaintEventArgs)
                    se.Graphics.SmoothingMode = SmoothingMode.AntiAlias
                    Dim subPath As New GraphicsPath()
                    Dim sr As Integer = 6
                    subPath.AddArc(0, 0, sr * 2, sr * 2, 180, 90)
                    subPath.AddArc(pnlSub.Width - sr * 2, 0, sr * 2, sr * 2, 270, 90)
                    subPath.AddArc(pnlSub.Width - sr * 2, pnlSub.Height - sr * 2, sr * 2, sr * 2, 0, 90)
                    subPath.AddArc(0, pnlSub.Height - sr * 2, sr * 2, sr * 2, 90, 90)
                    subPath.CloseFigure()
                    se.Graphics.FillPath(New SolidBrush(clrSubPanelBg), subPath)
                    Using pen As New Pen(clrSubPanelBorder, 1)
                        se.Graphics.DrawPath(pen, subPath)
                    End Using
                End Sub
            dlg.Controls.Add(pnlSub)

            Dim lblSub As New Label()
            lblSub.Text = subMessage
            lblSub.Font = New Font("Segoe UI Semibold", 8.5F, FontStyle.Bold)
            lblSub.ForeColor = Color.FromArgb(180, 210, 255)
            lblSub.BackColor = Color.Transparent
            lblSub.AutoSize = False
            lblSub.Size = New Size(pnlSub.Width - 20, pnlSub.Height)
            lblSub.Location = New Point(10, 0)
            lblSub.TextAlign = ContentAlignment.MiddleLeft
            pnlSub.Controls.Add(lblSub)
            nextY = pnlSub.Bottom + 8
        End If

        Dim pnlDiv As New Panel()
        pnlDiv.BackColor = Color.FromArgb(50, 120, 210)
        pnlDiv.Size = New Size(dlgW - 48, 1)
        pnlDiv.Location = New Point(24, nextY + 4)
        dlg.Controls.Add(pnlDiv)

        Dim btnAreaY As Integer = pnlDiv.Bottom + 12

        If hasSecondBtn Then
            Dim btn2 As New Button()
            btn2.Text = btn2Text
            btn2.FlatStyle = FlatStyle.Flat
            btn2.FlatAppearance.BorderSize = 1
            btn2.FlatAppearance.BorderColor = Color.FromArgb(100, 160, 240)
            btn2.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 80, 170)
            btn2.BackColor = Color.FromArgb(10, 55, 140)
            btn2.ForeColor = Color.White
            btn2.Font = New Font("Segoe UI Semibold", 9.0F, FontStyle.Bold)
            btn2.Size = New Size(110, 36)
            btn2.Location = New Point(dlgW - 240, btnAreaY)
            btn2.Cursor = Cursors.Hand
            AddHandler btn2.Click,
                Sub(sb2 As Object, eb2 As EventArgs)
                    result = 2
                    dlg.Close()
                End Sub
            dlg.Controls.Add(btn2)
        End If

        Dim btn1 As New Button()
        btn1.Text = btn1Text
        btn1.FlatStyle = FlatStyle.Flat
        btn1.FlatAppearance.BorderSize = 0
        btn1.FlatAppearance.MouseOverBackColor = Color.FromArgb(240, 246, 255)
        btn1.BackColor = Color.White
        btn1.ForeColor = clrPrimary
        btn1.Font = New Font("Segoe UI Semibold", 9.0F, FontStyle.Bold)
        btn1.Size = New Size(110, 36)
        btn1.Location = New Point(dlgW - 120, btnAreaY)
        btn1.Cursor = Cursors.Hand

        AddHandler btn1.Paint,
            Sub(bp As Object, be As PaintEventArgs)
                Dim b As Button = DirectCast(bp, Button)
                Dim isHov As Boolean = b.ClientRectangle.Contains(b.PointToClient(Control.MousePosition))
                Dim fillClr As Color = If(isHov, Color.FromArgb(235, 242, 255), Color.White)
                Dim br2 As Integer = CInt(b.Height * 0.4F)
                Dim gp As New GraphicsPath()
                be.Graphics.SmoothingMode = SmoothingMode.AntiAlias
                be.Graphics.Clear(clrDlgBg)
                gp.AddArc(0, 0, br2, br2, 180, 90)
                gp.AddArc(b.Width - br2, 0, br2, br2, 270, 90)
                gp.AddArc(b.Width - br2, b.Height - br2, br2, br2, 0, 90)
                gp.AddArc(0, b.Height - br2, br2, br2, 90, 90)
                gp.CloseFigure()
                be.Graphics.FillPath(New SolidBrush(fillClr), gp)
                Using sf As New StringFormat() With {.Alignment = StringAlignment.Center,
                                                      .LineAlignment = StringAlignment.Center}
                    be.Graphics.DrawString(b.Text, b.Font, New SolidBrush(clrPrimary),
                                           New Rectangle(0, 0, b.Width, b.Height), sf)
                End Using
            End Sub
        AddHandler btn1.MouseEnter,
            Sub(mb As Object, mev As EventArgs)
                DirectCast(mb, Button).Invalidate()
            End Sub
        AddHandler btn1.MouseLeave,
            Sub(mb As Object, mev As EventArgs)
                DirectCast(mb, Button).Invalidate()
            End Sub
        AddHandler btn1.Click,
            Sub(sb1 As Object, eb1 As EventArgs)
                result = 1
                dlg.Close()
            End Sub
        dlg.Controls.Add(btn1)

        dlg.Height = btnAreaY + 36 + 16

        Dim newPath As New GraphicsPath()
        newPath.AddArc(0, 0, rc * 2, rc * 2, 180, 90)
        newPath.AddArc(dlgW - rc * 2, 0, rc * 2, rc * 2, 270, 90)
        newPath.AddArc(dlgW - rc * 2, dlg.Height - rc * 2, rc * 2, rc * 2, 0, 90)
        newPath.AddArc(0, dlg.Height - rc * 2, rc * 2, rc * 2, 90, 90)
        newPath.CloseFigure()
        dlg.Region = New Region(newPath)

        dlg.ShowDialog()
        Return result
    End Function

    ' ══════════════════════════════════════════════════════════════════
    '  FORM LOAD
    ' ══════════════════════════════════════════════════════════════════
    Private Sub studentlistform_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.DoubleBuffered = True
        Me.MinimumSize = New Size(0, 0)
        Me.AutoScaleMode = AutoScaleMode.None

        LoadStudentPictureFolderFromDB()

        studentlistpanel.Dock = DockStyle.Fill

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

        ' ── Explicit positioning — NO Dock so rows never stretch ──
        dtgstudentlist.Dock = DockStyle.None
        dtgstudentlist.Location = New Point(0, 0)
        pnlTableWrapper.Controls.Add(dtgstudentlist)
        pnlGridContainer.BringToFront()

        lblRecords = New Label()
        lblRecords.AutoSize = False
        lblRecords.TextAlign = ContentAlignment.MiddleRight
        lblRecords.Font = New Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
        lblRecords.ForeColor = clrSubFg
        lblRecords.BackColor = Color.Transparent
        lblRecords.Text = "0 records"
        studentlistpanel.Controls.Add(lblRecords)
        lblRecords.BringToFront()

        btnImportExcelDyn = New Button()
        btnImportExcelDyn.FlatStyle = FlatStyle.Flat
        btnImportExcelDyn.FlatAppearance.BorderSize = 0
        btnImportExcelDyn.BackColor = clrImportBtn
        btnImportExcelDyn.ForeColor = Color.White
        btnImportExcelDyn.Cursor = Cursors.Hand
        btnImportExcelDyn.Text = "Import Excel"
        btnImportExcelDyn.Font = New Font("Segoe UI Semibold", 9.0F, FontStyle.Bold)
        btnImportExcelDyn.UseVisualStyleBackColor = False
        AddHandler btnImportExcelDyn.Click, AddressOf BtnImportExcel_Click
        AddHandler btnImportExcelDyn.Paint, AddressOf BtnImportExcel_Paint
        AddHandler btnImportExcelDyn.MouseEnter, AddressOf BtnImportExcel_MouseEnter
        AddHandler btnImportExcelDyn.MouseLeave, AddressOf BtnImportExcel_MouseLeave
        studentlistpanel.Controls.Add(btnImportExcelDyn)
        btnImportExcelDyn.BringToFront()

        btnBatchPhoto = New Button()
        btnBatchPhoto.FlatStyle = FlatStyle.Flat
        btnBatchPhoto.FlatAppearance.BorderSize = 0
        btnBatchPhoto.BackColor = clrBatchBtn
        btnBatchPhoto.ForeColor = Color.White
        btnBatchPhoto.Cursor = Cursors.Hand
        btnBatchPhoto.Text = "Batch Photos"
        btnBatchPhoto.Font = New Font("Segoe UI Semibold", 9.0F, FontStyle.Bold)
        btnBatchPhoto.UseVisualStyleBackColor = False
        btnBatchPhoto.AutoSize = False
        btnBatchPhoto.AutoEllipsis = False
        btnBatchPhoto.TextAlign = ContentAlignment.MiddleCenter
        AddHandler btnBatchPhoto.Click, AddressOf BtnBatchPhoto_Click
        AddHandler btnBatchPhoto.Paint, AddressOf BtnBatchPhoto_Paint
        AddHandler btnBatchPhoto.MouseEnter, AddressOf BtnBatchPhoto_MouseEnter
        AddHandler btnBatchPhoto.MouseLeave, AddressOf BtnBatchPhoto_MouseLeave
        studentlistpanel.Controls.Add(btnBatchPhoto)
        btnBatchPhoto.BringToFront()

        btnResizePhotos = New Button()
        btnResizePhotos.FlatStyle = FlatStyle.Flat
        btnResizePhotos.FlatAppearance.BorderSize = 0
        btnResizePhotos.BackColor = Color.FromArgb(22, 163, 74)
        btnResizePhotos.ForeColor = Color.White
        btnResizePhotos.Cursor = Cursors.Hand
        btnResizePhotos.Text = "Resize Photos"
        btnResizePhotos.Font = New Font("Segoe UI Semibold", 9.0F, FontStyle.Bold)
        btnResizePhotos.UseVisualStyleBackColor = False
        btnResizePhotos.AutoSize = False
        btnResizePhotos.AutoEllipsis = False
        btnResizePhotos.TextAlign = ContentAlignment.MiddleCenter
        AddHandler btnResizePhotos.Click, AddressOf BtnResizePhotos_Click
        AddHandler btnResizePhotos.Paint,
        Sub(sv As Object, ev As PaintEventArgs)
            If btnResizePhotos Is Nothing Then Exit Sub
            DrawRoundedButton(ev, btnResizePhotos, btnResizePhotos.BackColor)
        End Sub
        AddHandler btnResizePhotos.MouseEnter,
        Sub(sv As Object, ev As EventArgs)
            If btnResizePhotos Is Nothing Then Exit Sub
            btnResizePhotos.BackColor = Color.FromArgb(15, 130, 60) : btnResizePhotos.Invalidate()
        End Sub
        AddHandler btnResizePhotos.MouseLeave,
        Sub(sv As Object, ev As EventArgs)
            If btnResizePhotos Is Nothing Then Exit Sub
            btnResizePhotos.BackColor = Color.FromArgb(22, 163, 74) : btnResizePhotos.Invalidate()
        End Sub
        studentlistpanel.Controls.Add(btnResizePhotos)
        btnResizePhotos.BringToFront()

        AddHandler studentlistpanel.Resize, AddressOf studentlistform_Resize
        AddHandler Me.Resize, AddressOf Form_SizeChanged

        ConfigureGrid()
        BuildColumns()

        Dim testResult As DataTable = FetchData("SELECT 1")
        If testResult Is Nothing Then
            ShowCustomDialog("Database Offline",
            "Could not connect to the database.",
            "Check that MySQL is running and your db.config file is correct.",
            "!", Color.FromArgb(254, 226, 226), Color.FromArgb(185, 28, 28), "OK")
        End If

        RemoveHandler cbostrand.SelectedIndexChanged, AddressOf Filter_Changed
        RemoveHandler cboyearlevel.SelectedIndexChanged, AddressOf Filter_Changed
        PopulateFilterCombos()
        AddHandler cbostrand.SelectedIndexChanged, AddressOf Filter_Changed
        AddHandler cboyearlevel.SelectedIndexChanged, AddressOf Filter_Changed

        StyleFilterControls()
        BuildPaginationBar()
        LoadStudents()

        tmrClock.Interval = 1000
        tmrClock.Start()

        BeginInvoke(Sub()
                        RepositionControls()
                        PositionPaginationBar()
                        EnforceGridSize()
                        ForceColumnWidths()
                        HideScrollBar(dtgstudentlist, SB_VERT)
                        pnlGridContainer.SendToBack()
                        If btnStrandDrop IsNot Nothing Then btnStrandDrop.BringToFront()
                        If btnYearDrop IsNot Nothing Then btnYearDrop.BringToFront()
                        If btnImportExcelDyn IsNot Nothing Then btnImportExcelDyn.BringToFront()
                        If btnBatchPhoto IsNot Nothing Then btnBatchPhoto.BringToFront()
                        If btnResizePhotos IsNot Nothing Then btnResizePhotos.BringToFront()
                        If lblRecords IsNot Nothing Then lblRecords.BringToFront()
                    End Sub)
    End Sub

    Private Sub Form_SizeChanged(sender As Object, e As EventArgs)
        BeginInvoke(Sub()
                        RepositionControls()
                        PositionPaginationBar()
                        EnforceGridSize()
                        ForceColumnWidths()
                        HideScrollBar(dtgstudentlist, SB_VERT)
                        If btnImportExcelDyn IsNot Nothing Then btnImportExcelDyn.BringToFront()
                        If btnBatchPhoto IsNot Nothing Then btnBatchPhoto.BringToFront()
                        If btnResizePhotos IsNot Nothing Then btnResizePhotos.BringToFront()
                        If btnStrandDrop IsNot Nothing Then btnStrandDrop.BringToFront()
                        If btnYearDrop IsNot Nothing Then btnYearDrop.BringToFront()
                        If lblRecords IsNot Nothing Then lblRecords.BringToFront()
                    End Sub)
    End Sub

    ' ══════════════════════════════════════════════════════════════════
    '  CONFIGURE GRID
    ' ══════════════════════════════════════════════════════════════════
    Private Sub ConfigureGrid()
        With dtgstudentlist
            .BorderStyle = BorderStyle.None
            .CellBorderStyle = DataGridViewCellBorderStyle.None
            .BackgroundColor = Color.White
            .EnableHeadersVisualStyles = False
            .RowHeadersVisible = False
            .AllowUserToAddRows = False
            .AllowUserToDeleteRows = False
            .MultiSelect = False
            .ReadOnly = False
            .SelectionMode = DataGridViewSelectionMode.FullRowSelect
            .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            .AllowUserToResizeColumns = False
            .AllowUserToResizeRows = False          ' ← prevent user from dragging row heights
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
            .ColumnHeadersHeight = HEADER_HEIGHT
            .RowTemplate.Height = ROW_HEIGHT
        End With
        dtgstudentlist.Columns.Clear()
        AddHandler dtgstudentlist.CellPainting, AddressOf Grid_CellPainting
        AddHandler dtgstudentlist.RowPrePaint, AddressOf Grid_RowPrePaint
        AddHandler dtgstudentlist.MouseMove, AddressOf Grid_MouseMove
        AddHandler dtgstudentlist.MouseLeave, AddressOf Grid_MouseLeave
        AddHandler dtgstudentlist.MouseDown, AddressOf Grid_MouseDown
        AddHandler dtgstudentlist.CellBeginEdit, AddressOf Grid_CellBeginEdit
        AddHandler dtgstudentlist.MouseWheel, AddressOf Grid_MouseWheel
        ' Lock row heights whenever a new row is added
        AddHandler dtgstudentlist.RowsAdded,
            Sub(sv As Object, ev As DataGridViewRowsAddedEventArgs)
                For i As Integer = ev.RowIndex To ev.RowIndex + ev.RowCount - 1
                    If i >= 0 AndAlso i < dtgstudentlist.RowCount Then
                        dtgstudentlist.Rows(i).Height = ROW_HEIGHT
                    End If
                Next
            End Sub
    End Sub

    ' ══════════════════════════════════════════════════════════════════
    '  BUILD COLUMNS
    ' ══════════════════════════════════════════════════════════════════
    Private Sub BuildColumns()
        dtgstudentlist.Columns.Clear()

        Dim cols() As (name As String, header As String, weight As Single) = {
            ("LRN", "LRN", 120),
            ("StudentName", "STUDENT NAME", 280),
            ("YearLevel", "YEAR LEVEL", 90),
            ("Strand", "STRAND", 110),
            ("SchoolYear", "SCHOOL YEAR", 110),
            ("Action", "ACTION", 90)
        }

        For Each c In cols
            Dim col As New DataGridViewTextBoxColumn()
            col.Name = c.name
            col.HeaderText = c.header
            col.ReadOnly = (c.name <> "Action")
            col.Resizable = DataGridViewTriState.False
            col.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            col.FillWeight = c.weight
            col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
            col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
            col.DefaultCellStyle.NullValue = If(c.name = "Action", "view", "")
            dtgstudentlist.Columns.Add(col)
        Next
    End Sub

    Private Function GetStudentPhotoPath(lrn As String) As String
        If String.IsNullOrWhiteSpace(lrn) OrElse lrn = "—" Then Return ""
        If String.IsNullOrWhiteSpace(StudentPictureFolder) Then LoadStudentPictureFolderFromDB()
        Dim searchDirs() As String = {
            StudentPictureFolder,
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "STUDENT PICTURES"),
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Photos")
        }
        Dim extensions() As String = {".jpg", ".png", ".jpeg", ".bmp"}
        For Each dir As String In searchDirs
            If String.IsNullOrWhiteSpace(dir) OrElse Not Directory.Exists(dir) Then Continue For
            For Each ext As String In extensions
                Dim fp As String = Path.Combine(dir, lrn & ext)
                If File.Exists(fp) Then Return fp
            Next
        Next
        Return ""
    End Function

    Private Function LoadStudentPhoto(lrn As String) As Image
        If String.IsNullOrWhiteSpace(StudentPictureFolder) Then LoadStudentPictureFolderFromDB()
        Try
            Dim path As String = GetStudentPhotoPath(lrn)
            If path <> "" Then
                Dim bytes() As Byte = File.ReadAllBytes(path)
                Using ms As New MemoryStream(bytes)
                    Return New Bitmap(Image.FromStream(ms))
                End Using
            End If
        Catch
        End Try
        Return Nothing
    End Function

    Private Function UpdateStudentPhoto(lrn As String, newImagePath As String,
                                        ByRef errMsg As String) As String
        errMsg = ""
        Try
            If String.IsNullOrWhiteSpace(StudentPictureFolder) Then LoadStudentPictureFolderFromDB()
            Dim targetFolder As String = StudentPictureFolder
            If String.IsNullOrWhiteSpace(targetFolder) OrElse Not Directory.Exists(targetFolder) Then
                targetFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "STUDENT PICTURES")
            End If
            If Not Directory.Exists(targetFolder) Then Directory.CreateDirectory(targetFolder)
            Dim imgW As Integer = 0, imgH As Integer = 0
            Dim checkErr As String = ""
            Dim bmp As Bitmap = LoadAndCheckPhoto(newImagePath, imgW, imgH, checkErr)
            If bmp Is Nothing Then errMsg = checkErr : Return ""
            For Each oldExt As String In {".png", ".jpeg", ".bmp"}
                Dim oldFile As String = Path.Combine(targetFolder, lrn & oldExt)
                If File.Exists(oldFile) Then Try : File.Delete(oldFile) : Catch : End Try
            Next
            Dim destPath As String = Path.Combine(targetFolder, lrn & ".jpg")
            Dim saveErr As String = ""
            Dim saved As Boolean = SaveOptimizedPhoto(bmp, destPath, saveErr)
            bmp.Dispose()
            If Not saved Then errMsg = "Could not save photo: " & saveErr : Return ""
            If String.IsNullOrWhiteSpace(StudentPictureFolder) Then StudentPictureFolder = targetFolder
            Return destPath
        Catch ex As Exception
            errMsg = ex.Message
            Return ""
        End Try
    End Function

    Private Function GetStrandBadge(s As String) As (bg As Color, fg As Color)
        Dim palettes() As (Color, Color) = {
            (Color.FromArgb(209, 250, 229), Color.FromArgb(6, 95, 70)),
            (Color.FromArgb(254, 243, 199), Color.FromArgb(146, 64, 14)),
            (Color.FromArgb(237, 233, 254), Color.FromArgb(91, 33, 182)),
            (Color.FromArgb(255, 237, 213), Color.FromArgb(154, 52, 18)),
            (Color.FromArgb(204, 251, 241), Color.FromArgb(19, 78, 74))
        }
        Return palettes(Math.Abs(s.GetHashCode()) Mod 5)
    End Function

    Private Sub PopulateFilterCombos()
        cbostrand.Items.Clear()
        cbostrand.Items.Add("All strands")
        Try
            Dim dt As DataTable = FetchData(
                "SELECT DISTINCT STRAND FROM student_table " &
                "WHERE STRAND IS NOT NULL AND STRAND <> '' ORDER BY STRAND")
            If dt IsNot Nothing Then
                For Each dr As DataRow In dt.Rows
                    cbostrand.Items.Add(dr(0).ToString().Trim())
                Next
            End If
        Catch
        End Try
        cbostrand.SelectedIndex = 0

        cboyearlevel.Items.Clear()
        cboyearlevel.Items.Add("All year levels")
        Try
            Dim dt2 As DataTable = FetchData(
                "SELECT DISTINCT YEAR_LEVEL FROM student_table " &
                "WHERE YEAR_LEVEL IS NOT NULL ORDER BY CAST(YEAR_LEVEL AS UNSIGNED) ASC")
            If dt2 IsNot Nothing Then
                For Each dr As DataRow In dt2.Rows
                    cboyearlevel.Items.Add(dr(0).ToString().Trim())
                Next
            End If
        Catch
        End Try
        cboyearlevel.SelectedIndex = 0
    End Sub

    Private Sub Filter_Changed(sender As Object, e As EventArgs)
        UpdateDropBtnText()
        LoadStudents()
    End Sub

    Private Sub StyleFilterControls()
        cbostrand.Visible = False
        cboyearlevel.Visible = False
        txtsearch.Font = New Font("Segoe UI", 9.5F)
        txtsearch.ForeColor = clrBodyFg
        txtsearch.BackColor = Color.White

        If btnStrandDrop Is Nothing Then
            btnStrandDrop = New Button()
            btnStrandDrop.FlatStyle = FlatStyle.Flat
            btnStrandDrop.FlatAppearance.BorderSize = 0
            btnStrandDrop.BackColor = clrPrimary
            btnStrandDrop.ForeColor = Color.White
            btnStrandDrop.Cursor = Cursors.Hand
            btnStrandDrop.Tag = "strand"
            AddHandler btnStrandDrop.Paint, AddressOf DropBtn_Paint
            AddHandler btnStrandDrop.Click, AddressOf DropBtn_Click
            AddHandler btnStrandDrop.MouseEnter,
                Sub(sv As Object, ev As EventArgs) DirectCast(sv, Button).Invalidate()
            AddHandler btnStrandDrop.MouseLeave,
                Sub(sv As Object, ev As EventArgs) DirectCast(sv, Button).Invalidate()
            studentlistpanel.Controls.Add(btnStrandDrop)
            btnStrandDrop.BringToFront()
        End If

        If btnYearDrop Is Nothing Then
            btnYearDrop = New Button()
            btnYearDrop.FlatStyle = FlatStyle.Flat
            btnYearDrop.FlatAppearance.BorderSize = 0
            btnYearDrop.BackColor = clrPrimary
            btnYearDrop.ForeColor = Color.White
            btnYearDrop.Cursor = Cursors.Hand
            btnYearDrop.Tag = "year"
            AddHandler btnYearDrop.Paint, AddressOf DropBtn_Paint
            AddHandler btnYearDrop.Click, AddressOf DropBtn_Click
            AddHandler btnYearDrop.MouseEnter,
                Sub(sv As Object, ev As EventArgs) DirectCast(sv, Button).Invalidate()
            AddHandler btnYearDrop.MouseLeave,
                Sub(sv As Object, ev As EventArgs) DirectCast(sv, Button).Invalidate()
            studentlistpanel.Controls.Add(btnYearDrop)
            btnYearDrop.BringToFront()
        End If

        UpdateDropBtnText()
    End Sub

    Private Sub UpdateDropBtnText()
        If btnStrandDrop IsNot Nothing Then btnStrandDrop.Invalidate()
        If btnYearDrop IsNot Nothing Then btnYearDrop.Invalidate()
    End Sub

    Private Sub DropBtn_Paint(sender As Object, e As PaintEventArgs)
        Dim btn As Button = DirectCast(sender, Button)
        Dim isHover As Boolean = btn.ClientRectangle.Contains(btn.PointToClient(Control.MousePosition))
        Dim fillColor As Color = If(isHover, Color.FromArgb(18, 80, 170), clrPrimary)
        Dim radius As Integer = CInt(btn.Height * 0.45F)
        Dim rect As New Rectangle(0, 0, btn.Width - 1, btn.Height - 1)
        Dim path As New GraphicsPath()
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias
        e.Graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit
        e.Graphics.Clear(If(btn.Parent IsNot Nothing, btn.Parent.BackColor, Color.FromArgb(244, 244, 244)))
        path.AddArc(rect.X, rect.Y, radius, radius, 180, 90)
        path.AddArc(rect.Right - radius, rect.Y, radius, radius, 270, 90)
        path.AddArc(rect.Right - radius, rect.Bottom - radius, radius, radius, 0, 90)
        path.AddArc(rect.X, rect.Bottom - radius, radius, radius, 90, 90)
        path.CloseFigure()
        e.Graphics.FillPath(New SolidBrush(fillColor), path)
        Dim labelText As String = If(btn.Tag?.ToString() = "strand",
            If(cbostrand.SelectedItem IsNot Nothing, cbostrand.SelectedItem.ToString(), "All strands"),
            If(cboyearlevel.SelectedItem IsNot Nothing, cboyearlevel.SelectedItem.ToString(), "All year levels"))
        Using sf As New StringFormat() With {.Alignment = StringAlignment.Center,
                                              .LineAlignment = StringAlignment.Center,
                                              .Trimming = StringTrimming.EllipsisCharacter}
            e.Graphics.DrawString(labelText & " ▾", New Font("Segoe UI Semibold", 9.0F, FontStyle.Bold),
                                  Brushes.White, New RectangleF(4, 0, btn.Width - 8, btn.Height), sf)
        End Using
    End Sub

    Private Sub DropBtn_Click(sender As Object, e As EventArgs)
        Dim btn As Button = DirectCast(sender, Button)
        If btn.Tag?.ToString() = "strand" Then cbostrand.DroppedDown = True Else cboyearlevel.DroppedDown = True
    End Sub

    Private Function SafeStr(dr As DataRow, colName As String) As String
        If Not dr.Table.Columns.Contains(colName) Then Return ""
        If IsDBNull(dr(colName)) Then Return ""
        Dim raw As String = dr(colName).ToString().Trim()
        If raw.Equals("NULL", StringComparison.OrdinalIgnoreCase) Then Return ""
        Return raw
    End Function

    ' ══════════════════════════════════════════════════════════════════
    '  LOAD STUDENTS
    ' ══════════════════════════════════════════════════════════════════
    Private Sub LoadStudents()
        Dim selectedStrand As String = If(cbostrand.SelectedItem IsNot Nothing,
                                          cbostrand.SelectedItem.ToString(), "All strands")
        Dim selectedLevel As String = If(cboyearlevel.SelectedItem IsNot Nothing,
                                         cboyearlevel.SelectedItem.ToString(), "All year levels")
        Dim conditions As New List(Of String)
        Dim params As New Dictionary(Of String, Object)
        If selectedLevel <> "All year levels" Then
            conditions.Add("YEAR_LEVEL = @year_level")
            params.Add("@year_level", selectedLevel)
        End If
        If selectedStrand <> "All strands" Then
            conditions.Add("STRAND = @strand")
            params.Add("@strand", selectedStrand)
        End If
        Dim where As String = If(conditions.Count > 0, "WHERE " & String.Join(" AND ", conditions), "")
        Dim sql As String =
            "SELECT STUDENT_ID, LRN, STUDENT_NAME, YEAR_LEVEL, STRAND, " &
            "       ADDRESS, GENDER, GUARDIAN_NAME, GUARDIAN_NUMBER, SCHOOL_YEAR " &
            "FROM student_table " & where & " ORDER BY CAST(YEAR_LEVEL AS UNSIGNED) ASC, STUDENT_NAME ASC"

        Dim dt As DataTable = FetchData(sql, params)
        dtgstudentlist.Rows.Clear()
        _allRows.Clear()

        If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
            For Each dr As DataRow In dt.Rows
                Dim sID As String = SafeStr(dr, "STUDENT_ID")
                Dim lrn As String = SafeStr(dr, "LRN")
                Dim sName As String = SafeStr(dr, "STUDENT_NAME")
                Dim yLevel As String = SafeStr(dr, "YEAR_LEVEL")
                Dim strand As String = SafeStr(dr, "STRAND")
                Dim addr As String = SafeStr(dr, "ADDRESS")
                Dim gen As String = SafeStr(dr, "GENDER")
                Dim gName As String = SafeStr(dr, "GUARDIAN_NAME")
                Dim gNum As String = SafeStr(dr, "GUARDIAN_NUMBER")
                Dim sy As String = SafeStr(dr, "SCHOOL_YEAR")

                Dim i As Integer = dtgstudentlist.Rows.Add()
                Dim row As DataGridViewRow = dtgstudentlist.Rows(i)
                row.Height = ROW_HEIGHT
                row.Cells("LRN").Value = lrn
                row.Cells("StudentName").Value = sName
                row.Cells("YearLevel").Value = yLevel
                row.Cells("Strand").Value = strand
                row.Cells("SchoolYear").Value = sy
                row.Cells("Action").Value = "view"
                row.Tag = New Dictionary(Of String, String) From {
                    {"StudentID", sID}, {"LRN", lrn}, {"StudentName", sName},
                    {"YearLevel", yLevel}, {"Strand", strand},
                    {"Address", addr}, {"Gender", gen},
                    {"GuardianName", gName}, {"GuardianNumber", gNum},
                    {"SchoolYear", sy}
                }
            Next
        End If

        txtsearch.Clear()
        StoreAllRowsAndRefresh()
    End Sub

    Private Sub SearchStudents()
        Dim keyword As String = txtsearch.Text.Trim().ToLower()
        If String.IsNullOrEmpty(keyword) Then
            _currentPage = 1 : RenderCurrentPage() : UpdateRecordsLabel() : Return
        End If
        Dim filtered As New List(Of (cells As Object(), tag As Dictionary(Of String, String)))
        For Each entry In _allRows
            For Each cell As Object In entry.cells
                If cell IsNot Nothing AndAlso cell.ToString().ToLower().Contains(keyword) Then
                    filtered.Add(entry) : Exit For
                End If
            Next
        Next
        Dim backup = _allRows
        _allRows = filtered
        _currentPage = 1
        RenderCurrentPage()
        _allRows = backup
        If lblPageInfo IsNot Nothing Then
            lblPageInfo.Text = String.Format("{0} result(s) for ""{1}""",
                                             filtered.Count, txtsearch.Text.Trim())
        End If
        UpdateRecordsLabel(filtered.Count)
    End Sub

    Private Sub txtsearch_KeyDown(sender As Object, e As KeyEventArgs) Handles txtsearch.KeyDown
        If e.KeyCode = Keys.Enter Then SearchStudents() : e.SuppressKeyPress = True
        If e.KeyCode = Keys.Escape Then txtsearch.Clear() : SearchStudents() : e.SuppressKeyPress = True
    End Sub

    Private Sub txtsearch_Enter(sender As Object, e As EventArgs) Handles txtsearch.Enter
        txtsearch.SelectAll()
    End Sub

    Private Sub StoreAllRowsAndRefresh()
        _allRows.Clear()
        For Each row As DataGridViewRow In dtgstudentlist.Rows
            Dim cells(dtgstudentlist.Columns.Count - 1) As Object
            For i As Integer = 0 To dtgstudentlist.Columns.Count - 1
                cells(i) = row.Cells(i).Value
            Next
            _allRows.Add((cells, TryCast(row.Tag, Dictionary(Of String, String))))
        Next
        _currentPage = 1
        UpdateRecordsLabel()
        RenderCurrentPage()
    End Sub

    ' ══════════════════════════════════════════════════════════════════
    '  RENDER CURRENT PAGE — rows are hard-locked to ROW_HEIGHT
    ' ══════════════════════════════════════════════════════════════════
    Private Sub RenderCurrentPage()
        If _allRows.Count = 0 Then _totalPages = 1 Else _totalPages = CInt(Math.Ceiling(_allRows.Count / _pageSize))
        If _currentPage < 1 Then _currentPage = 1
        If _currentPage > _totalPages Then _currentPage = _totalPages

        Dim startIdx As Integer = (_currentPage - 1) * _pageSize
        Dim endIdx As Integer = Math.Min(startIdx + _pageSize - 1, _allRows.Count - 1)

        dtgstudentlist.SuspendLayout()
        dtgstudentlist.RowTemplate.Height = ROW_HEIGHT
        dtgstudentlist.Rows.Clear()

        For i As Integer = startIdx To endIdx
            Dim entry = _allRows(i)
            Dim newIdx As Integer = dtgstudentlist.Rows.Add()
            dtgstudentlist.Rows(newIdx).Height = ROW_HEIGHT   ' lock immediately after add
            For c As Integer = 0 To Math.Min(entry.cells.Length - 1, dtgstudentlist.Columns.Count - 1)
                dtgstudentlist.Rows(newIdx).Cells(c).Value = entry.cells(c)
            Next
            dtgstudentlist.Rows(newIdx).Cells("Action").Value = "view"
            dtgstudentlist.Rows(newIdx).Tag = entry.tag
        Next

        dtgstudentlist.ResumeLayout()

        ' Enforce grid size AFTER layout so no stretching occurs
        EnforceGridSize()
        HideScrollBar(dtgstudentlist, SB_VERT)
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
            pnlGridContainer.Controls.Remove(pnlPagination) : pnlPagination.Dispose()
        End If
        Dim barH As Integer = 38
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
                b.Size = New Size(36, 32)
                b.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold)
                b.Cursor = Cursors.Hand : b.BackColor = Color.White
                b.ForeColor = clrPrimary : b.UseVisualStyleBackColor = False
                Return b
            End Function
        btnFirstPage = MakeBtn("«") : btnPrevPage = MakeBtn("‹")
        btnNextPage = MakeBtn("›") : btnLastPage = MakeBtn("»")
        lblPageInfo = New Label()
        lblPageInfo.AutoSize = False : lblPageInfo.Width = 200 : lblPageInfo.Height = 32
        lblPageInfo.TextAlign = ContentAlignment.MiddleCenter
        lblPageInfo.Font = New Font("Segoe UI Semibold", 8.5F, FontStyle.Bold)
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
                                       btnFirstPage.Width + btnPrevPage.Width + 6, 36))
                Using dp As New Pen(Color.FromArgb(210, 225, 245), 1)
                    ev.Graphics.DrawLine(dp, btnFirstPage.Right, btnFirstPage.Top + 5,
                                             btnFirstPage.Right, btnFirstPage.Bottom - 5)
                End Using
                DrawPill(New Rectangle(btnNextPage.Left - 2, btnNextPage.Top - 2,
                                       btnNextPage.Width + btnLastPage.Width + 6, 36))
                Using dp2 As New Pen(Color.FromArgb(210, 225, 245), 1)
                    ev.Graphics.DrawLine(dp2, btnNextPage.Right, btnNextPage.Top + 5,
                                              btnNextPage.Right, btnNextPage.Bottom - 5)
                End Using
            End Sub
        pnlPagination.Controls.AddRange({btnFirstPage, btnPrevPage, lblPageInfo, btnNextPage, btnLastPage})
        pnlGridContainer.Controls.Add(pnlPagination)
        PositionPaginationBar()
        UpdatePaginationControls()
    End Sub

    Private Sub PositionPaginationBar()
        If pnlPagination Is Nothing OrElse pnlGridContainer Is Nothing Then Exit Sub

        Dim W As Integer = pnlGridContainer.ClientSize.Width
        Dim H As Integer = pnlGridContainer.ClientSize.Height

        pnlPagination.Left = 0
        pnlPagination.Top = H - PAGINATION_HEIGHT
        pnlPagination.Width = W
        pnlPagination.Height = PAGINATION_HEIGHT
        pnlPagination.BringToFront()

        Dim wrapperH As Integer = Math.Max(1, H - PAGINATION_HEIGHT)
        pnlTableWrapper.Left = 0
        pnlTableWrapper.Top = 0
        pnlTableWrapper.Width = W
        pnlTableWrapper.Height = wrapperH

        ' Size the grid explicitly — never Dock Fill
        dtgstudentlist.Left = 0
        dtgstudentlist.Top = 0
        dtgstudentlist.Width = W
        dtgstudentlist.Height = wrapperH

        dtgstudentlist.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        For Each col As DataGridViewColumn In dtgstudentlist.Columns
            col.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            col.Resizable = DataGridViewTriState.False
        Next

        Dim sidePad As Integer = 16
        Dim midY As Integer = (PAGINATION_HEIGHT - 32) \ 2
        btnFirstPage.Location = New Point(sidePad, midY)
        btnPrevPage.Location = New Point(sidePad + 36, midY)
        btnLastPage.Location = New Point(W - sidePad - 36, midY)
        btnNextPage.Location = New Point(btnLastPage.Left - 36, midY)
        lblPageInfo.Location = New Point((W - lblPageInfo.Width) \ 2, midY)

        pnlPagination.Invalidate()
    End Sub

    Private Sub ForceColumnWidths()
        If dtgstudentlist Is Nothing Then Exit Sub

        Dim targetW As Integer = If(pnlTableWrapper IsNot Nothing AndAlso pnlTableWrapper.ClientSize.Width > 0,
                                    pnlTableWrapper.ClientSize.Width,
                                    pnlGridContainer.ClientSize.Width)
        If targetW <= 0 Then Exit Sub

        dtgstudentlist.Width = targetW
        dtgstudentlist.Height = If(pnlTableWrapper IsNot Nothing,
                                   pnlTableWrapper.ClientSize.Height,
                                   pnlGridContainer.ClientSize.Height)

        dtgstudentlist.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None

        Dim visibleCols As New List(Of DataGridViewColumn)
        For Each col As DataGridViewColumn In dtgstudentlist.Columns
            If col.Visible Then visibleCols.Add(col)
        Next
        If visibleCols.Count = 0 Then Exit Sub

        Dim totalWeight As Single = visibleCols.Sum(Function(c) c.FillWeight)
        Dim allocated As Integer = 0
        For i As Integer = 0 To visibleCols.Count - 2
            Dim colW As Integer = Math.Max(10, CInt(targetW * (visibleCols(i).FillWeight / totalWeight)))
            visibleCols(i).Width = colW
            allocated += colW
        Next
        visibleCols(visibleCols.Count - 1).Width = Math.Max(10, targetW - allocated)

        dtgstudentlist.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dtgstudentlist.Invalidate()
    End Sub

    ' ══════════════════════════════════════════════════════════════════
    '  GRID PAINTING
    ' ══════════════════════════════════════════════════════════════════
    Private Sub Grid_CellPainting(sender As Object, e As DataGridViewCellPaintingEventArgs)
        If e.RowIndex < 0 AndAlso e.ColumnIndex < 0 Then Exit Sub
        Dim g As Graphics = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit

        If e.RowIndex < 0 Then
            e.Handled = True
            g.FillRectangle(New SolidBrush(clrPrimary), e.CellBounds)
            If e.ColumnIndex >= 0 AndAlso e.ColumnIndex < dtgstudentlist.Columns.Count - 1 Then
                Using sep As New Pen(Color.FromArgb(45, 255, 255, 255), 1)
                    g.DrawLine(sep, e.CellBounds.Right - 1, e.CellBounds.Top + 8,
                               e.CellBounds.Right - 1, e.CellBounds.Bottom - 8)
                End Using
            End If
            Dim hText As String = If(e.FormattedValue IsNot Nothing, e.FormattedValue.ToString().ToUpper(), "")
            Using sf As New StringFormat() With {.Alignment = StringAlignment.Center,
                                                  .LineAlignment = StringAlignment.Center,
                                                  .Trimming = StringTrimming.EllipsisCharacter}
                g.DrawString(hText, New Font("Segoe UI Semibold", 8.0F, FontStyle.Bold), Brushes.White,
                             New Rectangle(e.CellBounds.X + 4, e.CellBounds.Y,
                                           e.CellBounds.Width - 8, e.CellBounds.Height), sf)
            End Using
            Exit Sub
        End If

        e.Handled = True
        Dim isHover As Boolean = (e.RowIndex = hoveredRow)
        Dim isSelected As Boolean = dtgstudentlist.Rows(e.RowIndex).Selected
        Dim isEven As Boolean = (e.RowIndex Mod 2 = 1)

        Dim rowLrn As String = ""
        Dim rowDict As Dictionary(Of String, String) =
            TryCast(dtgstudentlist.Rows(e.RowIndex).Tag, Dictionary(Of String, String))
        If rowDict IsNot Nothing AndAlso rowDict.ContainsKey("LRN") Then rowLrn = rowDict("LRN")
        Dim isNewImport As Boolean = (Not String.IsNullOrEmpty(rowLrn) AndAlso
                                      _newImportedLRNs.Contains(rowLrn))

        Dim rowBg As Color = If(isSelected, clrPrimaryMid,
                            If(isHover AndAlso isNewImport, clrNewRowHover,
                            If(isHover, clrPrimaryLight,
                            If(isNewImport, clrNewRow,
                            If(isEven, clrRowEven, Color.White)))))

        g.FillRectangle(New SolidBrush(rowBg), e.CellBounds)
        Using linePen As New Pen(clrBorder, 1)
            g.DrawLine(linePen, e.CellBounds.Left, e.CellBounds.Bottom - 1,
                       e.CellBounds.Right, e.CellBounds.Bottom - 1)
        End Using
        If isNewImport AndAlso e.ColumnIndex = 0 Then
            g.FillRectangle(New SolidBrush(Color.FromArgb(34, 197, 94)),
                            e.CellBounds.X, e.CellBounds.Y + 4, 4, e.CellBounds.Height - 8)
        End If

        Dim colName As String = If(e.ColumnIndex >= 0, dtgstudentlist.Columns(e.ColumnIndex).Name, "")

        Dim rawCellVal As Object = e.FormattedValue
        Dim cellVal As String = ""
        If rawCellVal IsNot Nothing Then
            cellVal = rawCellVal.ToString().Trim()
            If cellVal.Equals("NULL", StringComparison.OrdinalIgnoreCase) Then cellVal = ""
        End If

        If colName = "Action" Then
            Dim btnW As Integer = 80, btnH As Integer = 24
            Dim btnX As Integer = e.CellBounds.X + (e.CellBounds.Width - btnW) \ 2
            Dim btnY As Integer = e.CellBounds.Y + (e.CellBounds.Height - btnH) \ 2
            Dim btnRect As New Rectangle(btnX, btnY, btnW, btnH)
            Dim bp As New GraphicsPath()
            Dim br As Integer = 7
            bp.AddArc(btnRect.X, btnRect.Y, br * 2, br * 2, 180, 90)
            bp.AddArc(btnRect.Right - br * 2, btnRect.Y, br * 2, br * 2, 270, 90)
            bp.AddArc(btnRect.Right - br * 2, btnRect.Bottom - br * 2, br * 2, br * 2, 0, 90)
            bp.AddArc(btnRect.X, btnRect.Bottom - br * 2, br * 2, br * 2, 90, 90)
            bp.CloseFigure()
            If isHover OrElse isSelected Then
                g.FillPath(New SolidBrush(clrPrimary), bp)
                Using sf As New StringFormat() With {.Alignment = StringAlignment.Center,
                                                      .LineAlignment = StringAlignment.Center}
                    g.DrawString("View Details", New Font("Segoe UI Semibold", 7.0F, FontStyle.Bold),
                                 Brushes.White, btnRect, sf)
                End Using
            Else
                g.FillPath(New SolidBrush(Color.FromArgb(230, 242, 255)), bp)
                Using borderPen As New Pen(clrPrimary, 1.2F) : g.DrawPath(borderPen, bp) : End Using
                Using sf As New StringFormat() With {.Alignment = StringAlignment.Center,
                                                      .LineAlignment = StringAlignment.Center}
                    g.DrawString("View Details", New Font("Segoe UI Semibold", 7.0F, FontStyle.Bold),
                                 New SolidBrush(clrPrimary), btnRect, sf)
                End Using
            End If
            Exit Sub
        End If

        If colName = "Strand" AndAlso cellVal <> "" Then
            Dim badge = GetStrandBadge(cellVal)
            Dim bW As Integer = Math.Min(e.CellBounds.Width - 12, 70)
            Dim bH As Integer = 20
            Dim bRect As New Rectangle(e.CellBounds.X + (e.CellBounds.Width - bW) \ 2,
                                       e.CellBounds.Y + (e.CellBounds.Height - bH) \ 2, bW, bH)
            Dim bp As New GraphicsPath()
            bp.AddArc(bRect.X, bRect.Y, 10, 10, 180, 90)
            bp.AddArc(bRect.Right - 10, bRect.Y, 10, 10, 270, 90)
            bp.AddArc(bRect.Right - 10, bRect.Bottom - 10, 10, 10, 0, 90)
            bp.AddArc(bRect.X, bRect.Bottom - 10, 10, 10, 90, 90)
            bp.CloseFigure()
            g.FillPath(New SolidBrush(badge.bg), bp)
            Using sf As New StringFormat() With {.Alignment = StringAlignment.Center,
                                                  .LineAlignment = StringAlignment.Center,
                                                  .Trimming = StringTrimming.EllipsisCharacter}
                g.DrawString(cellVal, New Font("Segoe UI Semibold", 7.0F, FontStyle.Bold),
                             New SolidBrush(badge.fg), bRect, sf)
            End Using
            Exit Sub
        End If

        Dim fg As Color = If(isSelected, clrPrimary, If(isNewImport, clrNewRowFg, clrBodyFg))
        Using sf As New StringFormat() With {.Alignment = StringAlignment.Center,
                                              .LineAlignment = StringAlignment.Center,
                                              .Trimming = StringTrimming.EllipsisCharacter}
            g.DrawString(cellVal, New Font("Segoe UI", 8.5F), New SolidBrush(fg), e.CellBounds, sf)
        End Using
    End Sub

    Private Sub Grid_RowPrePaint(sender As Object, e As DataGridViewRowPrePaintEventArgs)
        e.PaintParts = e.PaintParts And Not DataGridViewPaintParts.Focus
    End Sub

    Private Sub Grid_MouseMove(sender As Object, e As MouseEventArgs)
        Dim hit = dtgstudentlist.HitTest(e.X, e.Y)
        If hit.RowIndex <> hoveredRow Then hoveredRow = hit.RowIndex : dtgstudentlist.Invalidate()
    End Sub

    Private Sub Grid_MouseLeave(sender As Object, e As EventArgs)
        hoveredRow = -1 : dtgstudentlist.Invalidate()
    End Sub

    Private Sub Grid_CellBeginEdit(sender As Object, e As DataGridViewCellCancelEventArgs)
        If e.RowIndex >= 0 AndAlso e.ColumnIndex >= 0 Then
            If dtgstudentlist.Columns(e.ColumnIndex).Name = "Action" Then e.Cancel = True
        End If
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

    Private Sub Grid_MouseDown(sender As Object, e As MouseEventArgs)
        If e.Button <> MouseButtons.Left Then Exit Sub
        Dim hit As DataGridView.HitTestInfo = dtgstudentlist.HitTest(e.X, e.Y)
        If hit.RowIndex < 0 OrElse hit.ColumnIndex < 0 Then Exit Sub
        If dtgstudentlist.Columns(hit.ColumnIndex).Name <> "Action" Then Exit Sub
        Dim cellRect As Rectangle = dtgstudentlist.GetCellDisplayRectangle(hit.ColumnIndex, hit.RowIndex, False)
        Dim btnW As Integer = 80, btnH As Integer = 24
        Dim btnRect As New Rectangle(
            cellRect.X + (cellRect.Width - btnW) \ 2,
            cellRect.Y + (cellRect.Height - btnH) \ 2, btnW, btnH)
        If Not btnRect.Contains(e.X, e.Y) Then Exit Sub

        Dim row As DataGridViewRow = dtgstudentlist.Rows(hit.RowIndex)
        Dim dict As Dictionary(Of String, String) = TryCast(row.Tag, Dictionary(Of String, String))
        Dim TagVal As Func(Of String, String) =
            Function(key As String) As String
                If dict IsNot Nothing AndAlso dict.ContainsKey(key) Then
                    Dim v As String = dict(key).Trim()
                    Return If(String.IsNullOrWhiteSpace(v), "—", v)
                End If
                Return "—"
            End Function

        ShowStudentDetails(
            TagVal("StudentID"), TagVal("LRN"), TagVal("StudentName"),
            TagVal("YearLevel"), TagVal("Strand"), TagVal("Address"),
            TagVal("Gender"), TagVal("GuardianName"),
            TagVal("GuardianNumber"), TagVal("SchoolYear"))
    End Sub

    Private Sub ShowStudentDetails(studentID As String, lrn As String, studentName As String,
                                   yearLevel As String, strand As String, address As String,
                                   gender As String, guardian As String,
                                   contact As String, schoolYear As String)
        Dim popW As Integer = 480, headerH As Integer = 170, avatarSize As Integer = 96, rowH As Integer = 44
        Dim clrBlue As Color = Color.FromArgb(23, 99, 207)
        Dim clrCard As Color = Color.FromArgb(245, 248, 255)
        Dim clrLabelFg As Color = Color.FromArgb(23, 99, 207)
        Dim clrValFg As Color = Color.FromArgb(22, 34, 55)
        Dim clrSubFg2 As Color = Color.FromArgb(100, 130, 180)
        Dim clrDivider As Color = Color.FromArgb(210, 225, 248)

        Dim fields() As (label As String, value As String) = {
            ("Student ID", studentID), ("LRN", lrn), ("Year Level", yearLevel),
            ("Strand", strand), ("School Year", schoolYear), ("Gender", gender),
            ("Address", address), ("Guardian", guardian), ("Contact No.", contact)
        }

        Dim cardPad As Integer = 20
        Dim cardH As Integer = cardPad + 34 + 22 + 32 + (fields.Length * rowH) + 70
        Dim popH As Integer = headerH + cardH

        Dim popup As New Form()
        popup.Text = "" : popup.StartPosition = FormStartPosition.CenterParent
        popup.FormBorderStyle = FormBorderStyle.None
        popup.BackColor = clrBlue : popup.Width = popW : popup.Height = popH
        popup.ShowInTaskbar = False

        Dim rc As Integer = 24
        Dim rPath As New GraphicsPath()
        rPath.AddArc(0, 0, rc * 2, rc * 2, 180, 90)
        rPath.AddArc(popW - rc * 2, 0, rc * 2, rc * 2, 270, 90)
        rPath.AddArc(popW - rc * 2, popH - rc * 2, rc * 2, rc * 2, 0, 90)
        rPath.AddArc(0, popH - rc * 2, rc * 2, rc * 2, 90, 90)
        rPath.CloseFigure()
        popup.Region = New Region(rPath)

        Dim pnlOuter As New Panel() : pnlOuter.Dock = DockStyle.Fill : pnlOuter.BackColor = clrBlue
        popup.Controls.Add(pnlOuter)

        Dim pnlHeader As New Panel()
        pnlHeader.BackColor = clrBlue : pnlHeader.Location = New Point(0, 0)
        pnlHeader.Size = New Size(popW, headerH)
        pnlOuter.Controls.Add(pnlHeader)

        Dim btnClose As New Button()
        btnClose.Text = "✕" : btnClose.FlatStyle = FlatStyle.Flat
        btnClose.FlatAppearance.BorderSize = 0
        btnClose.FlatAppearance.MouseOverBackColor = Color.FromArgb(60, 255, 255, 255)
        btnClose.BackColor = Color.Transparent : btnClose.ForeColor = Color.White
        btnClose.Font = New Font("Segoe UI", 11.0F, FontStyle.Bold)
        btnClose.Size = New Size(36, 36) : btnClose.Location = New Point(popW - 46, 10)
        btnClose.Cursor = Cursors.Hand
        AddHandler btnClose.Click, Sub(sv As Object, ev As EventArgs) popup.Close()
        pnlHeader.Controls.Add(btnClose)

        Dim currentLrn As String = If(lrn = "—", "", lrn)
        Dim pnlAvatar As New Panel()
        pnlAvatar.Size = New Size(avatarSize, avatarSize)
        pnlAvatar.Location = New Point((popW - avatarSize) \ 2, (headerH - avatarSize) \ 2)
        pnlAvatar.BackColor = Color.Transparent : pnlAvatar.Cursor = Cursors.Hand
        pnlAvatar.Tag = LoadStudentPhoto(currentLrn)

        AddHandler pnlAvatar.Paint,
            Sub(sv As Object, ev As PaintEventArgs)
                ev.Graphics.SmoothingMode = SmoothingMode.AntiAlias
                ev.Graphics.FillEllipse(New SolidBrush(Color.FromArgb(80, 255, 255, 255)),
                                        -4, -4, avatarSize + 7, avatarSize + 7)
                ev.Graphics.FillEllipse(Brushes.White, 0, 0, avatarSize - 1, avatarSize - 1)
                Dim innerRect As New Rectangle(4, 4, avatarSize - 9, avatarSize - 9)
                Dim photo As Image = TryCast(pnlAvatar.Tag, Image)
                If photo IsNot Nothing Then
                    Dim cp As New GraphicsPath() : cp.AddEllipse(innerRect)
                    Dim saved = ev.Graphics.Clip
                    ev.Graphics.SetClip(cp)
                    ev.Graphics.DrawImage(photo, innerRect)
                    ev.Graphics.Clip = saved : cp.Dispose()
                Else
                    ev.Graphics.FillEllipse(New SolidBrush(Color.FromArgb(50, 130, 230)), innerRect)
                    Dim initials As String = ""
                    Dim nameSrc As String = If(String.IsNullOrWhiteSpace(studentName) OrElse
                                               studentName = "—", "?", studentName)
                    For Each p As String In nameSrc.Split(" "c)
                        If p.Length > 0 Then initials &= p(0).ToString().ToUpper()
                        If initials.Length >= 2 Then Exit For
                    Next
                    If initials = "" Then initials = "?"
                    Using sf2 As New StringFormat() With {.Alignment = StringAlignment.Center,
                                                           .LineAlignment = StringAlignment.Center}
                        ev.Graphics.DrawString(initials, New Font("Segoe UI Semibold", 24.0F, FontStyle.Bold),
                                               Brushes.White, innerRect, sf2)
                    End Using
                End If
            End Sub

        AddHandler pnlAvatar.Click,
            Sub(sv As Object, ev As EventArgs)
                If String.IsNullOrWhiteSpace(currentLrn) Then
                    ShowCustomDialog("No LRN", "No LRN on record for this student.", "",
                                     "!", Color.FromArgb(254, 226, 226), Color.FromArgb(185, 28, 28), "OK")
                    Exit Sub
                End If
                Using ofd As New OpenFileDialog()
                    ofd.Filter = "Image Files (*.png;*.jpg;*.jpeg;*.bmp)|*.png;*.jpg;*.jpeg;*.bmp"
                    If String.IsNullOrWhiteSpace(StudentPictureFolder) Then LoadStudentPictureFolderFromDB()
                    If Not String.IsNullOrWhiteSpace(StudentPictureFolder) AndAlso
                       Directory.Exists(StudentPictureFolder) Then
                        ofd.InitialDirectory = StudentPictureFolder
                    End If
                    If ofd.ShowDialog() <> DialogResult.OK Then Exit Sub
                    Try
                        Dim bytes() As Byte = File.ReadAllBytes(ofd.FileName)
                        Using ms As New MemoryStream(bytes)
                            Using tmp As Image = Image.FromStream(ms)
                                If tmp.Width > 500 OrElse tmp.Height > 500 Then
                                    ShowCustomDialog("Photo Too Large",
                                        String.Format("This photo is {0}×{1} pixels.", tmp.Width, tmp.Height),
                                        "Maximum allowed size is 500×500. Please resize the photo first.",
                                        "!", Color.FromArgb(254, 226, 226), Color.FromArgb(185, 28, 28), "OK")
                                    Exit Sub
                                End If
                            End Using
                        End Using
                    Catch
                        ShowCustomDialog("Error", "Could not read the image file.", "",
                                         "!", Color.FromArgb(254, 226, 226), Color.FromArgb(185, 28, 28), "OK")
                        Exit Sub
                    End Try
                    Dim photoErr As String = ""
                    Dim savedPath As String = UpdateStudentPhoto(currentLrn, ofd.FileName, photoErr)
                    If savedPath <> "" Then
                        Dim savedBytes() As Byte = File.ReadAllBytes(savedPath)
                        Dim newImg As Image
                        Using ms As New MemoryStream(savedBytes)
                            newImg = New Bitmap(Image.FromStream(ms))
                        End Using
                        Dim oldImg As Image = TryCast(pnlAvatar.Tag, Image)
                        pnlAvatar.Tag = newImg : pnlAvatar.Invalidate()
                        If oldImg IsNot Nothing Then Try : oldImg.Dispose() : Catch : End Try
                    Else
                        ShowCustomDialog("Error", "Failed to save photo.", photoErr,
                                         "!", Color.FromArgb(254, 226, 226), Color.FromArgb(185, 28, 28),
                                         "OK", "", False)
                    End If
                End Using
            End Sub

        pnlHeader.Controls.Add(pnlAvatar)

        Dim lblCam As New Label()
        lblCam.Text = "click photo to change  (max 500×500)"
        lblCam.Font = New Font("Segoe UI", 7.5F)
        lblCam.ForeColor = Color.FromArgb(180, 220, 255)
        lblCam.BackColor = Color.Transparent : lblCam.AutoSize = True
        lblCam.Location = New Point((popW - 200) \ 2, pnlAvatar.Bottom + 4)
        pnlHeader.Controls.Add(lblCam)

        Dim pnlCard As New Panel()
        pnlCard.BackColor = clrCard : pnlCard.Location = New Point(0, headerH)
        pnlCard.Size = New Size(popW, cardH)
        pnlOuter.Controls.Add(pnlCard)

        Dim lblName As New Label()
        lblName.Text = If(String.IsNullOrWhiteSpace(studentName) OrElse studentName = "—",
                          "Unknown Student", studentName)
        lblName.Font = New Font("Segoe UI Semibold", 14.0F, FontStyle.Bold)
        lblName.ForeColor = clrValFg : lblName.BackColor = Color.Transparent
        lblName.AutoSize = False : lblName.TextAlign = ContentAlignment.MiddleCenter
        lblName.Width = popW - 40 : lblName.Height = 34 : lblName.Location = New Point(20, cardPad)
        pnlCard.Controls.Add(lblName)

        Dim lblSY As New Label()
        lblSY.Text = If(schoolYear = "—", "—", "S.Y. " & schoolYear) &
                     "   ·   " & If(yearLevel = "—", "—", "Grade " & yearLevel)
        lblSY.Font = New Font("Segoe UI", 9.0F) : lblSY.ForeColor = clrSubFg2
        lblSY.BackColor = Color.Transparent : lblSY.AutoSize = False
        lblSY.TextAlign = ContentAlignment.MiddleCenter : lblSY.Width = popW - 40
        lblSY.Height = 22 : lblSY.Location = New Point(20, cardPad + 36)
        pnlCard.Controls.Add(lblSY)

        Dim pnlDiv As New Panel()
        pnlDiv.BackColor = clrDivider : pnlDiv.Size = New Size(popW - 60, 1)
        pnlDiv.Location = New Point(30, cardPad + 36 + 28) : pnlCard.Controls.Add(pnlDiv)

        Dim yPos As Integer = cardPad + 36 + 32
        For Each field In fields
            Dim lblKey As New Label()
            lblKey.Text = field.label
            lblKey.Font = New Font("Segoe UI Semibold", 8.5F, FontStyle.Bold)
            lblKey.ForeColor = clrLabelFg : lblKey.BackColor = Color.Transparent
            lblKey.AutoSize = False : lblKey.Size = New Size(120, rowH)
            lblKey.Location = New Point(36, yPos) : lblKey.TextAlign = ContentAlignment.MiddleLeft
            pnlCard.Controls.Add(lblKey)

            Dim rawVal As String = If(String.IsNullOrWhiteSpace(field.value) OrElse
                                      field.value = "—", "—", field.value)
            Dim lblVal As New Label()
            lblVal.Text = rawVal
            lblVal.Font = New Font("Segoe UI", 9.5F)
            lblVal.ForeColor = If(rawVal = "—", clrSubFg2, clrValFg)
            lblVal.BackColor = Color.Transparent : lblVal.AutoSize = False
            lblVal.Size = New Size(popW - 180, rowH)
            lblVal.Location = New Point(160, yPos) : lblVal.TextAlign = ContentAlignment.MiddleLeft
            pnlCard.Controls.Add(lblVal)

            Dim pnlMicro As New Panel()
            pnlMicro.BackColor = clrDivider : pnlMicro.Size = New Size(popW - 72, 1)
            pnlMicro.Location = New Point(36, yPos + rowH - 1) : pnlCard.Controls.Add(pnlMicro)
            yPos += rowH
        Next

        Dim btnDone As New Button()
        btnDone.Text = "Close" : btnDone.FlatStyle = FlatStyle.Flat
        btnDone.FlatAppearance.BorderSize = 0 : btnDone.BackColor = clrBlue
        btnDone.ForeColor = Color.White
        btnDone.Font = New Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
        btnDone.Size = New Size(140, 40)
        btnDone.Location = New Point((popW - 140) \ 2, yPos + 12)
        btnDone.Cursor = Cursors.Hand
        AddHandler btnDone.Click, Sub(sv As Object, ev As EventArgs) popup.Close()
        pnlCard.Controls.Add(btnDone)

        AddHandler popup.FormClosed,
            Sub(sv As Object, ev As FormClosedEventArgs)
                Dim img As Image = TryCast(pnlAvatar.Tag, Image)
                If img IsNot Nothing Then Try : img.Dispose() : Catch : End Try
            End Sub

        popup.ShowDialog(Me)
    End Sub

    Private Sub BtnResizePhotos_Click(sender As Object, e As EventArgs)
        If String.IsNullOrWhiteSpace(StudentPictureFolder) Then LoadStudentPictureFolderFromDB()
        Using ofd As New OpenFileDialog()
            ofd.Title = "Select Photos to Resize"
            ofd.Filter = "Image Files (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp"
            ofd.Multiselect = True
            If Not String.IsNullOrWhiteSpace(StudentPictureFolder) AndAlso
               Directory.Exists(StudentPictureFolder) Then
                ofd.InitialDirectory = StudentPictureFolder
            End If
            If ofd.ShowDialog() <> DialogResult.OK OrElse ofd.FileNames.Length = 0 Then Exit Sub
            ShowResizePickerDialog(ofd.FileNames.ToList())
        End Using
    End Sub

    Private Sub ShowResizePickerDialog(filePaths As List(Of String))
        Dim popW As Integer = 820, popH As Integer = 580
        Dim clrRed As Color = Color.FromArgb(254, 226, 226)
        Dim clrRedFg As Color = Color.FromArgb(185, 28, 28)
        Dim clrGreen As Color = Color.FromArgb(220, 252, 231)
        Dim clrGreenFg As Color = Color.FromArgb(6, 95, 70)

        Dim fileInfos As New List(Of (path As String, w As Integer, h As Integer))
        For Each fp As String In filePaths
            Try
                Dim bytes() As Byte = File.ReadAllBytes(fp)
                Using ms As New MemoryStream(bytes)
                    Using tmp As Image = Image.FromStream(ms)
                        fileInfos.Add((fp, tmp.Width, tmp.Height))
                    End Using
                End Using
            Catch
                fileInfos.Add((fp, 0, 0))
            End Try
        Next

        Dim popup As New Form()
        popup.Text = "" : popup.FormBorderStyle = FormBorderStyle.None
        popup.StartPosition = FormStartPosition.CenterParent
        popup.BackColor = clrPrimary
        popup.Width = popW : popup.Height = popH
        popup.ShowInTaskbar = False

        Dim rc As Integer = 20
        Dim rPath As New GraphicsPath()
        rPath.AddArc(0, 0, rc * 2, rc * 2, 180, 90)
        rPath.AddArc(popW - rc * 2, 0, rc * 2, rc * 2, 270, 90)
        rPath.AddArc(popW - rc * 2, popH - rc * 2, rc * 2, rc * 2, 0, 90)
        rPath.AddArc(0, popH - rc * 2, rc * 2, rc * 2, 90, 90)
        rPath.CloseFigure()
        popup.Region = New Region(rPath)

        Dim pnlTop As New Panel()
        pnlTop.BackColor = clrPrimary
        pnlTop.Dock = DockStyle.Top : pnlTop.Height = 72
        popup.Controls.Add(pnlTop)

        Dim lblTitle As New Label()
        lblTitle.Text = "Resize Photos"
        lblTitle.Font = New Font("Segoe UI Semibold", 14.0F, FontStyle.Bold)
        lblTitle.ForeColor = Color.White : lblTitle.BackColor = Color.Transparent
        lblTitle.AutoSize = True : lblTitle.Location = New Point(24, 12)
        pnlTop.Controls.Add(lblTitle)

        Dim oversizedCount As Integer = fileInfos.Where(Function(f) f.w > 500 OrElse f.h > 500).Count()
        Dim lblSummary As New Label()
        lblSummary.Text = String.Format("{0} photo(s) selected   ·   {1} bigger than 500×500",
                                        fileInfos.Count, oversizedCount)
        lblSummary.Font = New Font("Segoe UI", 9.0F)
        lblSummary.ForeColor = Color.FromArgb(180, 210, 255)
        lblSummary.BackColor = Color.Transparent
        lblSummary.AutoSize = True : lblSummary.Location = New Point(24, 44)
        pnlTop.Controls.Add(lblSummary)

        Dim btnX As New Button()
        btnX.Text = "✕" : btnX.FlatStyle = FlatStyle.Flat : btnX.FlatAppearance.BorderSize = 0
        btnX.FlatAppearance.MouseOverBackColor = Color.FromArgb(60, 255, 255, 255)
        btnX.BackColor = Color.Transparent : btnX.ForeColor = Color.White
        btnX.Font = New Font("Segoe UI", 11.0F, FontStyle.Bold)
        btnX.Size = New Size(36, 36) : btnX.Location = New Point(popW - 46, 18)
        btnX.Cursor = Cursors.Hand
        AddHandler btnX.Click, Sub(sv As Object, ev As EventArgs) popup.Close()
        pnlTop.Controls.Add(btnX)

        Dim pnlBody As New Panel()
        pnlBody.BackColor = Color.FromArgb(245, 248, 255)
        pnlBody.Location = New Point(0, 72)
        pnlBody.Size = New Size(popW, popH - 72)
        popup.Controls.Add(pnlBody)

        Dim btnSelectAll As New Button()
        btnSelectAll.Text = "Select All" : btnSelectAll.FlatStyle = FlatStyle.Flat
        btnSelectAll.FlatAppearance.BorderSize = 1
        btnSelectAll.FlatAppearance.BorderColor = clrPrimary
        btnSelectAll.BackColor = Color.White : btnSelectAll.ForeColor = clrPrimary
        btnSelectAll.Font = New Font("Segoe UI Semibold", 8.5F, FontStyle.Bold)
        btnSelectAll.Size = New Size(90, 28) : btnSelectAll.Location = New Point(16, 12)
        btnSelectAll.Cursor = Cursors.Hand
        pnlBody.Controls.Add(btnSelectAll)

        Dim btnDeselectAll As New Button()
        btnDeselectAll.Text = "Deselect All" : btnDeselectAll.FlatStyle = FlatStyle.Flat
        btnDeselectAll.FlatAppearance.BorderSize = 1
        btnDeselectAll.FlatAppearance.BorderColor = Color.FromArgb(190, 210, 245)
        btnDeselectAll.BackColor = Color.White : btnDeselectAll.ForeColor = Color.FromArgb(80, 100, 140)
        btnDeselectAll.Font = New Font("Segoe UI Semibold", 8.5F, FontStyle.Bold)
        btnDeselectAll.Size = New Size(90, 28) : btnDeselectAll.Location = New Point(114, 12)
        btnDeselectAll.Cursor = Cursors.Hand
        pnlBody.Controls.Add(btnDeselectAll)

        Dim pnlScroll As New Panel()
        pnlScroll.Location = New Point(16, 50)
        pnlScroll.Size = New Size(popW - 32, popH - 72 - 50 - 60)
        pnlScroll.BackColor = Color.White
        pnlScroll.AutoScroll = True
        pnlScroll.BorderStyle = BorderStyle.None
        pnlBody.Controls.Add(pnlScroll)

        Dim thumbSize As Integer = 110, thumbPad As Integer = 14
        Dim cols As Integer = Math.Max(1, (pnlScroll.Width - thumbPad) \ (thumbSize + thumbPad))
        Dim checkBoxes As New List(Of CheckBox)
        Dim row As Integer = 0, col As Integer = 0

        For Each item In fileInfos
            Dim isOversized As Boolean = (item.w > 500 OrElse item.h > 500)
            Dim cardBg As Color = If(isOversized, clrRed, clrGreen)
            Dim cardFg As Color = If(isOversized, clrRedFg, clrGreenFg)
            Dim xPos As Integer = thumbPad + col * (thumbSize + thumbPad)
            Dim yPos As Integer = thumbPad + row * (thumbSize + 54 + thumbPad)
            Dim card As New Panel()
            card.Size = New Size(thumbSize, thumbSize + 50)
            card.Location = New Point(xPos, yPos)
            card.BackColor = cardBg
            pnlScroll.Controls.Add(card)

            Dim pb As New PictureBox()
            pb.Size = New Size(thumbSize, thumbSize) : pb.Location = New Point(0, 0)
            pb.SizeMode = PictureBoxSizeMode.Zoom
            pb.BackColor = If(isOversized, Color.FromArgb(255, 240, 240), Color.FromArgb(240, 253, 244))
            Try
                Dim bytes() As Byte = File.ReadAllBytes(item.path)
                Using ms As New MemoryStream(bytes)
                    Dim tmp As Image = Image.FromStream(ms)
                    Dim tScale As Double = Math.Min(thumbSize / CDbl(tmp.Width), thumbSize / CDbl(tmp.Height))
                    Dim tW As Integer = Math.Max(1, CInt(tmp.Width * tScale))
                    Dim tH As Integer = Math.Max(1, CInt(tmp.Height * tScale))
                    Dim thumb As New Bitmap(tW, tH)
                    Using g As Graphics = Graphics.FromImage(thumb)
                        g.InterpolationMode = InterpolationMode.HighQualityBicubic
                        g.DrawImage(tmp, 0, 0, tW, tH)
                    End Using
                    tmp.Dispose()
                    pb.Image = thumb
                End Using
            Catch
                pb.BackColor = Color.FromArgb(220, 220, 220)
            End Try
            card.Controls.Add(pb)

            Dim lblName As New Label()
            Dim fname As String = Path.GetFileNameWithoutExtension(item.path)
            If fname.Length > 14 Then fname = fname.Substring(0, 12) & "…"
            lblName.Text = fname
            lblName.Font = New Font("Segoe UI Semibold", 7.0F, FontStyle.Bold)
            lblName.ForeColor = cardFg : lblName.BackColor = Color.Transparent
            lblName.AutoSize = False : lblName.Size = New Size(thumbSize, 16)
            lblName.Location = New Point(0, thumbSize + 2)
            lblName.TextAlign = ContentAlignment.MiddleCenter
            card.Controls.Add(lblName)

            Dim lblDim As New Label()
            If item.w > 0 Then
                lblDim.Text = item.w & "×" & item.h
                lblDim.ForeColor = If(isOversized, Color.FromArgb(185, 28, 28), Color.FromArgb(22, 130, 60))
            Else
                lblDim.Text = "unreadable"
                lblDim.ForeColor = Color.FromArgb(150, 150, 150)
            End If
            lblDim.Font = New Font("Segoe UI", 6.5F)
            lblDim.BackColor = Color.Transparent
            lblDim.AutoSize = False : lblDim.Size = New Size(thumbSize, 16)
            lblDim.Location = New Point(0, thumbSize + 18)
            lblDim.TextAlign = ContentAlignment.MiddleCenter
            card.Controls.Add(lblDim)

            If isOversized Then
                Dim lblBig As New Label()
                lblBig.Text = "too big"
                lblBig.Font = New Font("Segoe UI", 6.0F, FontStyle.Bold)
                lblBig.ForeColor = clrRedFg
                lblBig.BackColor = Color.FromArgb(255, 200, 200)
                lblBig.Size = New Size(40, 14) : lblBig.Location = New Point(2, 2)
                lblBig.TextAlign = ContentAlignment.MiddleCenter
                card.Controls.Add(lblBig) : lblBig.BringToFront()
            End If

            Dim chk As New CheckBox()
            chk.Size = New Size(20, 20) : chk.Location = New Point(thumbSize - 22, 2)
            chk.BackColor = Color.White
            chk.Checked = isOversized
            chk.Cursor = Cursors.Hand
            chk.Tag = item.path
            card.Controls.Add(chk) : chk.BringToFront()
            checkBoxes.Add(chk)

            AddHandler card.Click, Sub(sv As Object, ev As EventArgs)
                                       Dim c As CheckBox = DirectCast(DirectCast(sv, Panel).Controls.OfType(Of CheckBox).First(), CheckBox)
                                       c.Checked = Not c.Checked
                                   End Sub
            AddHandler pb.Click, Sub(sv As Object, ev As EventArgs) chk.Checked = Not chk.Checked

            col += 1
            If col >= cols Then col = 0 : row += 1
        Next

        AddHandler btnSelectAll.Click, Sub(sv As Object, ev As EventArgs)
                                           For Each c As CheckBox In checkBoxes : c.Checked = True : Next
                                       End Sub
        AddHandler btnDeselectAll.Click, Sub(sv As Object, ev As EventArgs)
                                             For Each c As CheckBox In checkBoxes : c.Checked = False : Next
                                         End Sub

        Dim bottomY As Integer = popH - 72 - 52
        Dim lblHint As New Label()
        lblHint.Text = "Red = bigger than 500×500   ·   Green = already OK"
        lblHint.Font = New Font("Segoe UI", 8.0F, FontStyle.Italic)
        lblHint.ForeColor = clrSubFg : lblHint.BackColor = Color.Transparent
        lblHint.AutoSize = False : lblHint.Size = New Size(500, 36)
        lblHint.Location = New Point(16, bottomY + 8)
        lblHint.TextAlign = ContentAlignment.MiddleLeft
        pnlBody.Controls.Add(lblHint)

        Dim btnCancel As New Button()
        btnCancel.Text = "Cancel" : btnCancel.FlatStyle = FlatStyle.Flat
        btnCancel.FlatAppearance.BorderSize = 1 : btnCancel.FlatAppearance.BorderColor = clrPrimary
        btnCancel.BackColor = Color.White : btnCancel.ForeColor = clrPrimary
        btnCancel.Font = New Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
        btnCancel.Size = New Size(110, 38) : btnCancel.Location = New Point(popW - 274, bottomY + 6)
        btnCancel.Cursor = Cursors.Hand
        AddHandler btnCancel.Click, Sub(sv As Object, ev As EventArgs) popup.Close()
        pnlBody.Controls.Add(btnCancel)

        Dim btnResize As New Button()
        btnResize.Text = "Resize Checked"
        btnResize.FlatStyle = FlatStyle.Flat : btnResize.FlatAppearance.BorderSize = 0
        btnResize.BackColor = Color.FromArgb(22, 163, 74) : btnResize.ForeColor = Color.White
        btnResize.Font = New Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
        btnResize.Size = New Size(150, 38) : btnResize.Location = New Point(popW - 158, bottomY + 6)
        btnResize.Cursor = Cursors.Hand
        pnlBody.Controls.Add(btnResize)

        AddHandler btnResize.Click,
            Sub(sv As Object, ev As EventArgs)
                Dim toResize As New List(Of (path As String, w As Integer, h As Integer))
                For Each chk As CheckBox In checkBoxes
                    If chk.Checked Then
                        Dim fp As String = chk.Tag.ToString()
                        Dim info = fileInfos.Where(Function(f) f.path = fp).FirstOrDefault()
                        If info.path IsNot Nothing Then toResize.Add(info)
                    End If
                Next

                If toResize.Count = 0 Then
                    ShowCustomDialog("Nothing Selected", "Please check at least one photo.", "",
                        "!", Color.FromArgb(254, 243, 199), Color.FromArgb(146, 64, 14), "OK")
                    Exit Sub
                End If

                popup.Close()

                Dim resizedCount As Integer = 0, failed As Integer = 0
                Dim failedNames As New List(Of String)
                Dim resizedDetails As New List(Of String)

                For Each item In toResize
                    Try
                        Dim bytes() As Byte = File.ReadAllBytes(item.path)
                        Dim srcBmp As Bitmap
                        Using ms As New MemoryStream(bytes)
                            Dim tmp As Image = Image.FromStream(ms)
                            srcBmp = New Bitmap(tmp) : tmp.Dispose()
                        End Using
                        Dim scale As Double = Math.Min(500.0 / srcBmp.Width, 500.0 / srcBmp.Height)
                        Dim newW As Integer = Math.Max(1, CInt(Math.Floor(srcBmp.Width * scale)))
                        Dim newH As Integer = Math.Max(1, CInt(Math.Floor(srcBmp.Height * scale)))
                        Dim resizedBmp As New Bitmap(newW, newH)
                        Using g As Graphics = Graphics.FromImage(resizedBmp)
                            g.InterpolationMode = InterpolationMode.HighQualityBicubic
                            g.SmoothingMode = SmoothingMode.HighQuality
                            g.PixelOffsetMode = PixelOffsetMode.HighQuality
                            g.CompositingQuality = CompositingQuality.HighQuality
                            g.DrawImage(srcBmp, 0, 0, newW, newH)
                        End Using
                        srcBmp.Dispose()
                        Dim destPath As String = Path.Combine(
                            Path.GetDirectoryName(item.path),
                            Path.GetFileNameWithoutExtension(item.path) & ".jpg")
                        Dim saveErr As String = ""
                        Dim ok As Boolean = SaveOptimizedPhoto(resizedBmp, destPath, saveErr)
                        resizedBmp.Dispose()
                        If ok AndAlso Not String.Equals(item.path, destPath, StringComparison.OrdinalIgnoreCase) Then
                            Try : File.Delete(item.path) : Catch : End Try
                        End If
                        If ok Then
                            resizedCount += 1
                            resizedDetails.Add(String.Format("{0} ({1}×{2} → {3}×{4})",
                                Path.GetFileNameWithoutExtension(item.path), item.w, item.h, newW, newH))
                        Else
                            failed += 1 : failedNames.Add(Path.GetFileName(item.path))
                        End If
                    Catch ex As Exception
                        failed += 1 : failedNames.Add(Path.GetFileName(item.path))
                    End Try
                Next

                ShowCustomDialog(
                    If(failed > 0, "Resize Complete with Errors", "Resize Complete"),
                    String.Format("{0} photo(s) resized successfully.", resizedCount),
                    (String.Join(", ", resizedDetails) & If(failed > 0, "  " & failed & " failed: " & String.Join(", ", failedNames), "")).Trim(),
                    If(failed > 0, "!", "✓"),
                    If(failed > 0, Color.FromArgb(254, 226, 226), Color.FromArgb(220, 252, 231)),
                    If(failed > 0, Color.FromArgb(185, 28, 28), Color.FromArgb(22, 163, 74)), "OK")
            End Sub

        popup.ShowDialog(Me)
    End Sub

    Private Sub BtnBatchPhoto_Click(sender As Object, e As EventArgs)
        ShowBatchPhotoUpload()
    End Sub
    Private Sub BtnBatchPhoto_Paint(sender As Object, e As PaintEventArgs)
        If btnBatchPhoto Is Nothing Then Exit Sub
        DrawRoundedButton(e, btnBatchPhoto, btnBatchPhoto.BackColor)
    End Sub
    Private Sub BtnBatchPhoto_MouseEnter(sender As Object, e As EventArgs)
        If btnBatchPhoto Is Nothing Then Exit Sub
        btnBatchPhoto.BackColor = clrBatchBtnHover : btnBatchPhoto.Invalidate()
    End Sub
    Private Sub BtnBatchPhoto_MouseLeave(sender As Object, e As EventArgs)
        If btnBatchPhoto Is Nothing Then Exit Sub
        btnBatchPhoto.BackColor = clrBatchBtn : btnBatchPhoto.Invalidate()
    End Sub

    Private Sub ShowBatchPhotoUpload()
        LoadStudentPictureFolderFromDB()
        If String.IsNullOrWhiteSpace(StudentPictureFolder) OrElse
           Not Directory.Exists(StudentPictureFolder) Then
            ShowCustomDialog("Folder Not Set",
                "No student pictures folder is configured.",
                "Please go to Settings and save a folder path first.",
                "!", Color.FromArgb(254, 243, 199), Color.FromArgb(146, 64, 14), "OK")
            Exit Sub
        End If

        Dim knownLRNs As New Dictionary(Of String, String)(StringComparer.OrdinalIgnoreCase)
        For Each entry In _allRows
            Dim tag As Dictionary(Of String, String) = entry.tag
            If tag IsNot Nothing AndAlso tag.ContainsKey("LRN") AndAlso
               tag.ContainsKey("StudentName") AndAlso tag("LRN") <> "" Then
                If Not knownLRNs.ContainsKey(tag("LRN")) Then knownLRNs(tag("LRN")) = tag("StudentName")
            End If
        Next

        Using ofd As New OpenFileDialog()
            ofd.Title = "Select Student Photos — filename must match LRN"
            ofd.Filter = "Image Files (*.png;*.jpg;*.jpeg;*.bmp)|*.png;*.jpg;*.jpeg;*.bmp"
            ofd.Multiselect = True
            ofd.InitialDirectory = StudentPictureFolder
            If ofd.ShowDialog() <> DialogResult.OK OrElse ofd.FileNames.Length = 0 Then Exit Sub

            Dim matched As New List(Of (lrn As String, name As String, filePath As String))
            Dim unmatched As New List(Of String)
            For Each fp As String In ofd.FileNames
                Dim lrnKey As String = Path.GetFileNameWithoutExtension(fp).Trim()
                If knownLRNs.ContainsKey(lrnKey) Then
                    matched.Add((lrnKey, knownLRNs(lrnKey), fp))
                Else
                    unmatched.Add(Path.GetFileName(fp))
                End If
            Next
            ShowBatchPhotoPreview(matched, unmatched)
        End Using
    End Sub

    Private Sub ShowBatchPhotoPreview(
            matched As List(Of (lrn As String, name As String, filePath As String)),
            unmatched As List(Of String))

        Dim popW As Integer = 820, popH As Integer = 580
        Dim clrGreen As Color = Color.FromArgb(220, 252, 231)
        Dim clrGreenFg As Color = Color.FromArgb(6, 95, 70)
        Dim clrYellow As Color = Color.FromArgb(254, 243, 199)
        Dim clrYellowFg As Color = Color.FromArgb(146, 64, 14)

        Dim popup As New Form()
        popup.Text = "" : popup.FormBorderStyle = FormBorderStyle.None
        popup.StartPosition = FormStartPosition.CenterParent
        popup.BackColor = clrPrimary
        popup.Width = popW : popup.Height = popH
        popup.ShowInTaskbar = False

        Dim rc As Integer = 20
        Dim rPath As New GraphicsPath()
        rPath.AddArc(0, 0, rc * 2, rc * 2, 180, 90)
        rPath.AddArc(popW - rc * 2, 0, rc * 2, rc * 2, 270, 90)
        rPath.AddArc(popW - rc * 2, popH - rc * 2, rc * 2, rc * 2, 0, 90)
        rPath.AddArc(0, popH - rc * 2, rc * 2, rc * 2, 90, 90)
        rPath.CloseFigure()
        popup.Region = New Region(rPath)

        Dim pnlTop As New Panel()
        pnlTop.BackColor = clrPrimary
        pnlTop.Dock = DockStyle.Top : pnlTop.Height = 72
        popup.Controls.Add(pnlTop)

        Dim lblTitle As New Label()
        lblTitle.Text = "Batch Photo Upload"
        lblTitle.Font = New Font("Segoe UI Semibold", 14.0F, FontStyle.Bold)
        lblTitle.ForeColor = Color.White : lblTitle.BackColor = Color.Transparent
        lblTitle.AutoSize = True : lblTitle.Location = New Point(24, 12)
        pnlTop.Controls.Add(lblTitle)

        Dim lblSummary As New Label()
        lblSummary.Text = String.Format("{0} matched   ·   {1} unrecognized", matched.Count, unmatched.Count)
        lblSummary.Font = New Font("Segoe UI", 9.0F)
        lblSummary.ForeColor = Color.FromArgb(180, 210, 255)
        lblSummary.BackColor = Color.Transparent
        lblSummary.AutoSize = True : lblSummary.Location = New Point(24, 44)
        pnlTop.Controls.Add(lblSummary)

        Dim btnX As New Button()
        btnX.Text = "✕" : btnX.FlatStyle = FlatStyle.Flat : btnX.FlatAppearance.BorderSize = 0
        btnX.FlatAppearance.MouseOverBackColor = Color.FromArgb(60, 255, 255, 255)
        btnX.BackColor = Color.Transparent : btnX.ForeColor = Color.White
        btnX.Font = New Font("Segoe UI", 11.0F, FontStyle.Bold)
        btnX.Size = New Size(36, 36) : btnX.Location = New Point(popW - 46, 18)
        btnX.Cursor = Cursors.Hand
        AddHandler btnX.Click, Sub(sv As Object, ev As EventArgs) popup.Close()
        pnlTop.Controls.Add(btnX)

        Dim pnlBody As New Panel()
        pnlBody.BackColor = Color.FromArgb(245, 248, 255)
        pnlBody.Location = New Point(0, 72)
        pnlBody.Size = New Size(popW, popH - 72)
        popup.Controls.Add(pnlBody)

        Dim btnTabMatched As New Button()
        Dim btnTabUnmatched As New Button()

        Dim StyleTab As Action(Of Button, Boolean) =
            Sub(b As Button, active As Boolean)
                b.FlatStyle = FlatStyle.Flat : b.FlatAppearance.BorderSize = 0
                b.BackColor = If(active, clrPrimary, Color.FromArgb(224, 232, 248))
                b.ForeColor = If(active, Color.White, clrPrimary)
                b.Font = New Font("Segoe UI Semibold", 9.0F, FontStyle.Bold)
                b.Cursor = Cursors.Hand : b.Size = New Size(200, 34)
                b.FlatAppearance.MouseOverBackColor = Color.FromArgb(18, 80, 170)
            End Sub

        btnTabMatched.Text = String.Format("✓  Matched ({0})", matched.Count)
        btnTabUnmatched.Text = String.Format("⚠  Unrecognized ({0})", unmatched.Count)
        btnTabMatched.Location = New Point(16, 14)
        btnTabUnmatched.Location = New Point(224, 14)
        StyleTab(btnTabMatched, True) : StyleTab(btnTabUnmatched, False)
        pnlBody.Controls.Add(btnTabMatched)
        pnlBody.Controls.Add(btnTabUnmatched)

        Dim pnlScroll As New Panel()
        pnlScroll.Location = New Point(16, 58)
        pnlScroll.Size = New Size(popW - 32, popH - 72 - 58 - 60)
        pnlScroll.BackColor = Color.White
        pnlScroll.AutoScroll = True
        pnlScroll.BorderStyle = BorderStyle.None
        pnlBody.Controls.Add(pnlScroll)

        Dim LoadTab As Action(Of String) =
            Sub(tabKey As String)
                StyleTab(btnTabMatched, tabKey = "matched")
                StyleTab(btnTabUnmatched, tabKey = "unmatched")
                Dim toRemove As New List(Of Control)
                For Each ctrl As Control In pnlScroll.Controls : toRemove.Add(ctrl) : Next
                For Each ctrl In toRemove
                    If TypeOf ctrl Is PictureBox Then
                        Dim pb As PictureBox = DirectCast(ctrl, PictureBox)
                        If pb.Image IsNot Nothing Then Try : pb.Image.Dispose() : Catch : End Try
                    End If
                    pnlScroll.Controls.Remove(ctrl) : ctrl.Dispose()
                Next

                If tabKey = "matched" Then
                    Dim thumbSize As Integer = 110, thumbPad As Integer = 14
                    Dim cols As Integer = Math.Max(1, (pnlScroll.Width - thumbPad) \ (thumbSize + thumbPad))
                    Dim row As Integer = 0, col As Integer = 0
                    For Each item In matched
                        Dim xPos As Integer = thumbPad + col * (thumbSize + thumbPad)
                        Dim yPos As Integer = thumbPad + row * (thumbSize + 54 + thumbPad)
                        Dim card As New Panel()
                        card.Size = New Size(thumbSize, thumbSize + 50)
                        card.Location = New Point(xPos, yPos)
                        card.BackColor = clrGreen
                        pnlScroll.Controls.Add(card)
                        Dim pb As New PictureBox()
                        pb.Size = New Size(thumbSize, thumbSize) : pb.Location = New Point(0, 0)
                        pb.SizeMode = PictureBoxSizeMode.Zoom
                        pb.BackColor = Color.FromArgb(240, 253, 244)
                        Try
                            Dim bytes() As Byte = File.ReadAllBytes(item.filePath)
                            Using ms As New MemoryStream(bytes)
                                Dim tmp As Image = Image.FromStream(ms)
                                Dim tScale As Double = Math.Min(thumbSize / CDbl(tmp.Width), thumbSize / CDbl(tmp.Height))
                                Dim tW As Integer = Math.Max(1, CInt(tmp.Width * tScale))
                                Dim tH As Integer = Math.Max(1, CInt(tmp.Height * tScale))
                                Dim thumb As New Bitmap(tW, tH)
                                Using g As Graphics = Graphics.FromImage(thumb)
                                    g.InterpolationMode = InterpolationMode.HighQualityBicubic
                                    g.DrawImage(tmp, 0, 0, tW, tH)
                                End Using
                                tmp.Dispose() : pb.Image = thumb
                            End Using
                        Catch
                            pb.BackColor = Color.FromArgb(220, 240, 220)
                        End Try
                        card.Controls.Add(pb)
                        Dim lblLRN As New Label()
                        lblLRN.Text = item.lrn
                        lblLRN.Font = New Font("Segoe UI Semibold", 7.0F, FontStyle.Bold)
                        lblLRN.ForeColor = clrGreenFg : lblLRN.BackColor = Color.Transparent
                        lblLRN.AutoSize = False : lblLRN.Size = New Size(thumbSize, 16)
                        lblLRN.Location = New Point(0, thumbSize + 2)
                        lblLRN.TextAlign = ContentAlignment.MiddleCenter
                        card.Controls.Add(lblLRN)
                        Dim shortName As String = item.name
                        If shortName.Length > 16 Then shortName = shortName.Substring(0, 14) & "…"
                        Dim lblNm As New Label()
                        lblNm.Text = shortName : lblNm.ForeColor = clrGreenFg
                        lblNm.Font = New Font("Segoe UI", 6.5F)
                        lblNm.BackColor = Color.Transparent
                        lblNm.AutoSize = False : lblNm.Size = New Size(thumbSize, 16)
                        lblNm.Location = New Point(0, thumbSize + 18)
                        lblNm.TextAlign = ContentAlignment.MiddleCenter
                        card.Controls.Add(lblNm)
                        col += 1
                        If col >= cols Then col = 0 : row += 1
                    Next
                    If matched.Count = 0 Then
                        Dim lblEmpty As New Label()
                        lblEmpty.Text = "No matched photos found."
                        lblEmpty.Font = New Font("Segoe UI", 9.5F, FontStyle.Italic)
                        lblEmpty.ForeColor = Color.FromArgb(140, 160, 190) : lblEmpty.AutoSize = False
                        lblEmpty.Size = New Size(pnlScroll.Width - 32, 60)
                        lblEmpty.Location = New Point(16, 20) : lblEmpty.TextAlign = ContentAlignment.MiddleCenter
                        pnlScroll.Controls.Add(lblEmpty)
                    End If
                Else
                    Dim yOff As Integer = 12
                    For Each fname In unmatched
                        Dim pnlRow As New Panel()
                        pnlRow.Size = New Size(pnlScroll.Width - 32, 36)
                        pnlRow.Location = New Point(16, yOff) : pnlRow.BackColor = clrYellow
                        pnlScroll.Controls.Add(pnlRow)
                        Dim lblWarn As New Label()
                        lblWarn.Text = "⚠  " & fname & "  — LRN not found"
                        lblWarn.Font = New Font("Segoe UI", 8.5F) : lblWarn.ForeColor = clrYellowFg
                        lblWarn.BackColor = Color.Transparent : lblWarn.AutoSize = False
                        lblWarn.Size = New Size(pnlRow.Width - 16, 36)
                        lblWarn.Location = New Point(8, 0) : lblWarn.TextAlign = ContentAlignment.MiddleLeft
                        pnlRow.Controls.Add(lblWarn) : yOff += 44
                    Next
                End If
            End Sub

        AddHandler btnTabMatched.Click, Sub(sv As Object, ev As EventArgs) LoadTab("matched")
        AddHandler btnTabUnmatched.Click, Sub(sv As Object, ev As EventArgs) LoadTab("unmatched")
        LoadTab("matched")

        Dim bottomY As Integer = popH - 72 - 52
        Dim btnCancel As New Button()
        btnCancel.Text = "Cancel" : btnCancel.FlatStyle = FlatStyle.Flat
        btnCancel.FlatAppearance.BorderSize = 1 : btnCancel.FlatAppearance.BorderColor = clrPrimary
        btnCancel.BackColor = Color.White : btnCancel.ForeColor = clrPrimary
        btnCancel.Font = New Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
        btnCancel.Size = New Size(110, 38) : btnCancel.Location = New Point(popW - 258, bottomY + 6)
        btnCancel.Cursor = Cursors.Hand
        AddHandler btnCancel.Click, Sub(sv As Object, ev As EventArgs) popup.Close()
        pnlBody.Controls.Add(btnCancel)

        Dim btnConfirm As New Button()
        btnConfirm.Text = String.Format("Save {0} Photo(s)", matched.Count)
        btnConfirm.FlatStyle = FlatStyle.Flat : btnConfirm.FlatAppearance.BorderSize = 0
        btnConfirm.BackColor = If(matched.Count > 0, clrPrimary, Color.FromArgb(160, 185, 220))
        btnConfirm.ForeColor = Color.White
        btnConfirm.Font = New Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
        btnConfirm.Size = New Size(138, 38) : btnConfirm.Location = New Point(popW - 154, bottomY + 6)
        btnConfirm.Cursor = If(matched.Count > 0, Cursors.Hand, Cursors.Default)
        btnConfirm.Enabled = (matched.Count > 0)
        pnlBody.Controls.Add(btnConfirm)

        AddHandler btnConfirm.Click,
            Sub(sv As Object, ev As EventArgs)
                Dim saved As Integer = 0, overridden As Integer = 0
                Dim failed As Integer = 0, rejected As Integer = 0
                Dim failedNames As New List(Of String)
                Dim rejectedNames As New List(Of String)
                For Each item In matched
                    Try
                        Dim imgW As Integer = 0, imgH As Integer = 0
                        Dim checkErr As String = ""
                        Dim bmp As Bitmap = LoadAndCheckPhoto(item.filePath, imgW, imgH, checkErr)
                        If bmp Is Nothing Then
                            rejected += 1
                            rejectedNames.Add(String.Format("{0} ({1}×{2})", item.lrn, imgW, imgH))
                            Continue For
                        End If
                        For Each oldExt As String In {".png", ".jpeg", ".bmp"}
                            Dim oldFile As String = Path.Combine(StudentPictureFolder, item.lrn & oldExt)
                            If File.Exists(oldFile) Then Try : File.Delete(oldFile) : Catch : End Try
                        Next
                        Dim finalPath As String = Path.Combine(StudentPictureFolder, item.lrn & ".jpg")
                        Dim hadExisting As Boolean = File.Exists(finalPath)
                        Dim saveErr As String = ""
                        Dim ok As Boolean = SaveOptimizedPhoto(bmp, finalPath, saveErr)
                        bmp.Dispose()
                        If Not ok Then failed += 1 : failedNames.Add(item.lrn) : Continue For
                        saved += 1
                        If hadExisting Then overridden += 1
                    Catch ex As Exception
                        failed += 1 : failedNames.Add(item.lrn)
                    End Try
                Next
                popup.Close()
                Dim hasErrors As Boolean = (failed > 0 OrElse rejected > 0)
                Dim resultSub As String = ""
                If rejected > 0 Then resultSub &= String.Format("{0} rejected (too big): {1}  ", rejected, String.Join(", ", rejectedNames))
                If overridden > 0 Then resultSub &= String.Format("{0} overridden.  ", overridden)
                If failed > 0 Then resultSub &= String.Format("{0} failed: {1}", failed, String.Join(", ", failedNames))
                ShowCustomDialog(
                    If(hasErrors, "Upload Complete with Errors", "Batch Upload Complete"),
                    String.Format("{0} photo(s) saved successfully.", saved),
                    resultSub.Trim(),
                    If(hasErrors, "!", "✓"),
                    If(hasErrors, Color.FromArgb(254, 226, 226), Color.FromArgb(220, 252, 231)),
                    If(hasErrors, Color.FromArgb(185, 28, 28), Color.FromArgb(22, 163, 74)), "OK")
            End Sub

        popup.ShowDialog(Me)
    End Sub

    ' ══════════════════════════════════════════════════════════════════
    '  IMPORT EXCEL
    ' ══════════════════════════════════════════════════════════════════
    Private Sub BtnImportExcel_Click(sender As Object, e As EventArgs)
        Using ofd As New OpenFileDialog()
            ofd.Title = "Select Excel File to Import"
            ofd.Filter = "Excel Files (*.xlsx;*.xls)|*.xlsx;*.xls"
            If ofd.ShowDialog() <> DialogResult.OK Then Exit Sub
            ImportFromExcel(ofd.FileName)
        End Using
    End Sub
    Private Sub BtnImportExcel_Paint(sender As Object, e As PaintEventArgs)
        If btnImportExcelDyn Is Nothing Then Exit Sub
        DrawRoundedButton(e, btnImportExcelDyn, btnImportExcelDyn.BackColor)
    End Sub
    Private Sub BtnImportExcel_MouseEnter(sender As Object, e As EventArgs)
        If btnImportExcelDyn Is Nothing Then Exit Sub
        btnImportExcelDyn.BackColor = clrImportBtnHover : btnImportExcelDyn.Invalidate()
    End Sub
    Private Sub BtnImportExcel_MouseLeave(sender As Object, e As EventArgs)
        If btnImportExcelDyn Is Nothing Then Exit Sub
        btnImportExcelDyn.BackColor = clrImportBtn : btnImportExcelDyn.Invalidate()
    End Sub

    Private Sub ImportFromExcel(filePath As String)
        Dim importedRows As New List(Of Dictionary(Of String, String))
        Dim skippedIncomplete As New List(Of String)

        Try
            Using wb As New ClosedXML.Excel.XLWorkbook(filePath)
                Dim ws = wb.Worksheet(1)
                Dim headerMap As New Dictionary(Of String, Integer)(StringComparer.OrdinalIgnoreCase)
                Dim lastCol As Integer = ws.LastColumnUsed().ColumnNumber()
                For c As Integer = 1 To lastCol
                    Dim h As String = ws.Cell(1, c).GetString().Trim()
                    If h <> "" AndAlso Not headerMap.ContainsKey(h) Then headerMap(h) = c
                Next

                Dim GetColIdx As Func(Of String(), Integer) =
                    Function(aliases As String()) As Integer
                        For Each a In aliases
                            If headerMap.ContainsKey(a) Then Return headerMap(a)
                        Next
                        Return -1
                    End Function

                Dim idxLRN As Integer = GetColIdx({"LRN"})
                Dim idxName As Integer = GetColIdx({"STUDENT_NAME", "STUDENT NAME", "Name", "StudentName"})
                Dim idxYear As Integer = GetColIdx({"YEAR_LEVEL", "YEAR LEVEL", "Year Level", "YearLevel"})
                Dim idxStrand As Integer = GetColIdx({"STRAND", "Strand"})
                Dim idxAddr As Integer = GetColIdx({"ADDRESS", "Address"})
                Dim idxGender As Integer = GetColIdx({"GENDER", "Gender"})
                Dim idxGuard As Integer = GetColIdx({"GUARDIAN_NAME", "GUARDIAN NAME", "Guardian Name", "Guardian"})
                Dim idxGNum As Integer = GetColIdx({"GUARDIAN_NUMBER", "GUARDIAN NUMBER", "Guardian Number", "Contact"})
                Dim idxSY As Integer = GetColIdx({"SCHOOL_YEAR", "SCHOOL YEAR", "School Year", "SchoolYear"})

                Dim CellVal As Func(Of Integer, Integer, String) =
                    Function(rowNum As Integer, colNum As Integer) As String
                        If colNum < 1 Then Return ""
                        Dim raw As String = ws.Cell(rowNum, colNum).GetString().Trim()
                        If raw.Equals("NULL", StringComparison.OrdinalIgnoreCase) Then Return ""
                        Return raw
                    End Function

                Dim lastRow As Integer = ws.LastRowUsed().RowNumber()
                For r As Integer = 2 To lastRow
                    Dim d As New Dictionary(Of String, String)
                    d("LRN") = CellVal(r, idxLRN)
                    d("StudentName") = CellVal(r, idxName)
                    d("YearLevel") = CellVal(r, idxYear)
                    d("Strand") = CellVal(r, idxStrand)
                    d("Address") = CellVal(r, idxAddr)
                    d("Gender") = CellVal(r, idxGender)
                    d("GuardianName") = CellVal(r, idxGuard)
                    d("GuardianNumber") = CellVal(r, idxGNum)
                    d("SchoolYear") = CellVal(r, idxSY)

                    If d("LRN") = "" AndAlso d("StudentName") = "" Then Continue For

                    Dim missingFields As New List(Of String)
                    If d("LRN") = "" Then missingFields.Add("LRN")
                    If d("StudentName") = "" Then missingFields.Add("Name")
                    If d("YearLevel") = "" Then missingFields.Add("Year Level")
                    If d("Address") = "" Then missingFields.Add("Address")
                    If d("GuardianName") = "" Then missingFields.Add("Guardian Name")
                    If d("GuardianNumber") = "" Then missingFields.Add("Guardian Number")
                    If d("SchoolYear") = "" Then missingFields.Add("School Year")

                    If missingFields.Count > 0 Then
                        Dim identifier As String =
                            If(d("StudentName") <> "", d("StudentName"),
                            If(d("LRN") <> "", "LRN " & d("LRN"), "Row " & r))
                        skippedIncomplete.Add(String.Format("Row {0} ({1})  —  Missing: {2}",
                            r, identifier, String.Join(", ", missingFields)))
                        Continue For
                    End If
                    importedRows.Add(d)
                Next
            End Using
        Catch ex As Exception
            ShowCustomDialog("Import Error", "Failed to read Excel file.", ex.Message,
                             "!", Color.FromArgb(254, 226, 226), Color.FromArgb(185, 28, 28), "OK", "", False)
            Exit Sub
        End Try

        If importedRows.Count = 0 AndAlso skippedIncomplete.Count = 0 Then
            ShowCustomDialog("Import", "No valid rows found in the Excel file.",
                             "Make sure row 1 has headers: LRN, STUDENT_NAME, YEAR_LEVEL, ADDRESS, GUARDIAN_NAME, GUARDIAN_NUMBER, SCHOOL_YEAR",
                             "!", Color.FromArgb(254, 243, 199), Color.FromArgb(146, 64, 14), "OK")
            Exit Sub
        End If

        Dim existingByLRN As New Dictionary(Of String, Dictionary(Of String, String))(StringComparer.OrdinalIgnoreCase)
        Dim existingNames As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
        Try
            Dim dtExist As DataTable = FetchData(
                "SELECT LRN, STUDENT_NAME, YEAR_LEVEL, STRAND, ADDRESS, " &
                "       GENDER, GUARDIAN_NAME, GUARDIAN_NUMBER, SCHOOL_YEAR " &
                "FROM student_table WHERE LRN IS NOT NULL AND LRN <> ''")
            If dtExist IsNot Nothing Then
                For Each dr As DataRow In dtExist.Rows
                    Dim dbLrn As String = dr("LRN").ToString().Trim()
                    Dim dbName As String = dr("STUDENT_NAME").ToString().Trim().ToLower()
                    If dbLrn <> "" Then
                        Dim existing As New Dictionary(Of String, String)
                        existing("StudentName") = dr("STUDENT_NAME").ToString().Trim()
                        existing("YearLevel") = dr("YEAR_LEVEL").ToString().Trim()
                        Dim dbStrand As String = dr("STRAND").ToString().Trim()
                        existing("Strand") = If(dbStrand.Equals("NULL", StringComparison.OrdinalIgnoreCase), "", dbStrand)
                        existing("Address") = dr("ADDRESS").ToString().Trim()
                        existing("Gender") = dr("GENDER").ToString().Trim()
                        existing("GuardianName") = dr("GUARDIAN_NAME").ToString().Trim()
                        existing("GuardianNumber") = dr("GUARDIAN_NUMBER").ToString().Trim()
                        existing("SchoolYear") = dr("SCHOOL_YEAR").ToString().Trim()
                        existingByLRN(dbLrn) = existing
                    End If
                    If dbName <> "" Then existingNames.Add(dbName)
                Next
            End If
        Catch
        End Try

        Dim seenInFile As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
        Dim dupInFile As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
        For Each d In importedRows
            If d("LRN") <> "" Then
                If seenInFile.Contains(d("LRN")) Then dupInFile.Add(d("LRN"))
                seenInFile.Add(d("LRN"))
            End If
        Next

        Dim compareFields() As String = {"StudentName", "YearLevel", "Strand",
                                          "Address", "Gender", "GuardianName",
                                          "GuardianNumber", "SchoolYear"}

        Dim newRows As New List(Of Dictionary(Of String, String))
        Dim dupRows As New List(Of Dictionary(Of String, String))
        Dim updateRows As New List(Of Dictionary(Of String, String))

        For Each d In importedRows
            Dim lrn As String = d("LRN").Trim()
            Dim name As String = d("StudentName").Trim().ToLower()

            If lrn <> "" AndAlso dupInFile.Contains(lrn) Then
                dupRows.Add(d) : Continue For
            End If

            If lrn <> "" AndAlso existingByLRN.ContainsKey(lrn) Then
                Dim dbData As Dictionary(Of String, String) = existingByLRN(lrn)
                Dim hasDiff As Boolean = False
                For Each fld As String In compareFields
                    Dim incomingVal As String = If(d.ContainsKey(fld), d(fld), "")
                    Dim existingVal As String = If(dbData.ContainsKey(fld), dbData(fld), "")
                    If Not String.Equals(incomingVal, existingVal, StringComparison.OrdinalIgnoreCase) Then
                        hasDiff = True : Exit For
                    End If
                Next
                If hasDiff Then
                    Dim merged As New Dictionary(Of String, String)(d)
                    For Each fld As String In compareFields
                        merged("Old_" & fld) = If(dbData.ContainsKey(fld), dbData(fld), "")
                    Next
                    updateRows.Add(merged)
                Else
                    dupRows.Add(d)
                End If
            ElseIf name <> "" AndAlso existingNames.Contains(name) Then
                dupRows.Add(d)
            Else
                newRows.Add(d)
                If name <> "" Then existingNames.Add(name)
            End If
        Next

        ShowImportPreview(newRows, dupRows, skippedIncomplete, updateRows)
    End Sub

    Private Sub ShowImportPreview(newRows As List(Of Dictionary(Of String, String)),
                                   dupRows As List(Of Dictionary(Of String, String)),
                                   skippedRows As List(Of String),
                                   updateRows As List(Of Dictionary(Of String, String)))

        Dim popW As Integer = 960, popH As Integer = 640
        Dim clrDeepBlue As Color = Color.FromArgb(15, 72, 168)
        Dim clrMidBlue As Color = Color.FromArgb(23, 99, 207)
        Dim clrBodyBg As Color = Color.FromArgb(248, 250, 255)
        Dim clrCardBg As Color = Color.White
        Dim clrBorderLine As Color = Color.FromArgb(220, 230, 248)
        Dim clrSkipBg As Color = Color.FromArgb(254, 226, 226)
        Dim clrSkipFg As Color = Color.FromArgb(185, 28, 28)
        Dim clrUpdateBg As Color = Color.FromArgb(254, 243, 199)
        Dim clrUpdateFg As Color = Color.FromArgb(146, 64, 14)
        Dim clrOldVal As Color = Color.FromArgb(200, 80, 60)
        Dim clrNewVal As Color = Color.FromArgb(22, 130, 60)

        Dim popup As New Form()
        popup.Text = "" : popup.FormBorderStyle = FormBorderStyle.None
        popup.StartPosition = FormStartPosition.CenterParent
        popup.BackColor = clrDeepBlue
        popup.Width = popW : popup.Height = popH
        popup.ShowInTaskbar = False

        Dim rc As Integer = 18
        Dim rPath As New GraphicsPath()
        rPath.AddArc(0, 0, rc * 2, rc * 2, 180, 90)
        rPath.AddArc(popW - rc * 2, 0, rc * 2, rc * 2, 270, 90)
        rPath.AddArc(popW - rc * 2, popH - rc * 2, rc * 2, rc * 2, 0, 90)
        rPath.AddArc(0, popH - rc * 2, rc * 2, rc * 2, 90, 90)
        rPath.CloseFigure()
        popup.Region = New Region(rPath)

        Dim headerH As Integer = 88
        Dim pnlTop As New Panel()
        pnlTop.BackColor = clrDeepBlue
        pnlTop.Size = New Size(popW, headerH)
        pnlTop.Location = New Point(0, 0)
        popup.Controls.Add(pnlTop)

        AddHandler pnlTop.Paint,
            Sub(sv As Object, ev As PaintEventArgs)
                Using gb As New LinearGradientBrush(New Point(0, 0), New Point(popW, headerH),
                                                    clrDeepBlue, clrMidBlue)
                    ev.Graphics.FillRectangle(gb, 0, 0, popW, headerH)
                End Using
            End Sub

        Dim lblTitle As New Label()
        lblTitle.Text = "Import Preview"
        lblTitle.Font = New Font("Segoe UI Semibold", 16.0F, FontStyle.Bold)
        lblTitle.ForeColor = Color.White : lblTitle.BackColor = Color.Transparent
        lblTitle.AutoSize = True : lblTitle.Location = New Point(78, 18)
        pnlTop.Controls.Add(lblTitle)

        Dim lblSummary As New Label()
        lblSummary.Text = String.Format("{0} new   ·   {1} updates   ·   {2} duplicates   ·   {3} skipped",
                                        newRows.Count, updateRows.Count, dupRows.Count, skippedRows.Count)
        lblSummary.Font = New Font("Segoe UI", 9.0F)
        lblSummary.ForeColor = Color.FromArgb(185, 215, 255)
        lblSummary.BackColor = Color.Transparent
        lblSummary.AutoSize = True : lblSummary.Location = New Point(79, 52)
        pnlTop.Controls.Add(lblSummary)

        Dim btnX As New Button()
        btnX.Text = "✕" : btnX.FlatStyle = FlatStyle.Flat : btnX.FlatAppearance.BorderSize = 0
        btnX.FlatAppearance.MouseOverBackColor = Color.FromArgb(55, 255, 255, 255)
        btnX.BackColor = Color.Transparent : btnX.ForeColor = Color.White
        btnX.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold)
        btnX.Size = New Size(34, 34) : btnX.Location = New Point(popW - 44, 14)
        btnX.Cursor = Cursors.Hand
        AddHandler btnX.Click, Sub(sv As Object, ev As EventArgs) popup.Close()
        pnlTop.Controls.Add(btnX)

        Dim pnlBody As New Panel()
        pnlBody.BackColor = clrBodyBg
        pnlBody.Location = New Point(0, headerH)
        pnlBody.Size = New Size(popW, popH - headerH)
        popup.Controls.Add(pnlBody)

        Dim tabY As Integer = 14
        Dim btnTabNew As New Button()
        Dim btnTabUpdate As New Button()
        Dim btnTabDup As New Button()
        Dim btnTabSkip As New Button()
        Dim activeTab As String = "new"

        Dim PaintTab As Action(Of Object, PaintEventArgs, String) =
            Sub(sv As Object, ev As PaintEventArgs, tabKey As String)
                Dim b As Button = DirectCast(sv, Button)
                Dim isActive As Boolean = (activeTab = tabKey)
                ev.Graphics.SmoothingMode = SmoothingMode.AntiAlias
                ev.Graphics.Clear(clrBodyBg)
                Dim fill As Color = If(isActive, clrMidBlue, clrCardBg)
                Dim r2 As Integer = 8
                Dim gp As New GraphicsPath()
                gp.AddArc(0, 0, r2 * 2, r2 * 2, 180, 90)
                gp.AddArc(b.Width - r2 * 2, 0, r2 * 2, r2 * 2, 270, 90)
                gp.AddLine(b.Width, b.Height, 0, b.Height)
                gp.CloseFigure()
                ev.Graphics.FillPath(New SolidBrush(fill), gp)
                If Not isActive Then
                    Using pen As New Pen(clrBorderLine, 1) : ev.Graphics.DrawPath(pen, gp) : End Using
                End If
                Using sf As New StringFormat() With {.Alignment = StringAlignment.Center,
                                                      .LineAlignment = StringAlignment.Center}
                    ev.Graphics.DrawString(b.Text, New Font("Segoe UI Semibold", 8.5F, FontStyle.Bold),
                        New SolidBrush(If(isActive, Color.White, Color.FromArgb(80, 100, 140))),
                        New Rectangle(0, 0, b.Width, b.Height), sf)
                End Using
            End Sub

        btnTabNew.Text = String.Format("✚  New  ({0})", newRows.Count)
        btnTabUpdate.Text = String.Format("✎  Updates  ({0})", updateRows.Count)
        btnTabDup.Text = String.Format("⊘  Duplicates  ({0})", dupRows.Count)
        btnTabSkip.Text = String.Format("⚠  Skipped  ({0})", skippedRows.Count)

        btnTabNew.Location = New Point(20, tabY)
        btnTabUpdate.Location = New Point(175, tabY)
        btnTabDup.Location = New Point(330, tabY)
        btnTabSkip.Location = New Point(485, tabY)

        For Each tb As Button In {btnTabNew, btnTabUpdate, btnTabDup, btnTabSkip}
            tb.FlatStyle = FlatStyle.Flat : tb.FlatAppearance.BorderSize = 0
            tb.BackColor = clrCardBg : tb.ForeColor = Color.FromArgb(80, 100, 140)
            tb.Font = New Font("Segoe UI Semibold", 8.5F, FontStyle.Bold)
            tb.Cursor = Cursors.Hand : tb.Size = New Size(148, 34)
            tb.FlatAppearance.MouseOverBackColor = Color.FromArgb(235, 241, 255)
            pnlBody.Controls.Add(tb)
        Next

        AddHandler btnTabNew.Paint, Sub(sv As Object, ev As PaintEventArgs) PaintTab(sv, ev, "new")
        AddHandler btnTabUpdate.Paint, Sub(sv As Object, ev As PaintEventArgs) PaintTab(sv, ev, "update")
        AddHandler btnTabDup.Paint, Sub(sv As Object, ev As PaintEventArgs) PaintTab(sv, ev, "dup")
        AddHandler btnTabSkip.Paint, Sub(sv As Object, ev As PaintEventArgs) PaintTab(sv, ev, "skip")

        Dim gridCardTop As Integer = tabY + 34
        Dim gridCardH As Integer = popH - headerH - gridCardTop - 68

        Dim pnlGridCard As New Panel()
        pnlGridCard.Location = New Point(20, gridCardTop)
        pnlGridCard.Size = New Size(popW - 40, gridCardH)
        pnlGridCard.BackColor = clrCardBg
        pnlBody.Controls.Add(pnlGridCard)

        Dim dgPreview As New DataGridView()
        dgPreview.Location = New Point(1, 1)
        dgPreview.Size = New Size(pnlGridCard.Width - 2, pnlGridCard.Height - 2)
        dgPreview.BackgroundColor = Color.White : dgPreview.BorderStyle = BorderStyle.None
        dgPreview.CellBorderStyle = DataGridViewCellBorderStyle.None
        dgPreview.RowHeadersVisible = False : dgPreview.AllowUserToAddRows = False
        dgPreview.ReadOnly = True
        dgPreview.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgPreview.EnableHeadersVisualStyles = False
        dgPreview.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(245, 248, 255)
        dgPreview.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(80, 100, 140)
        dgPreview.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI Semibold", 8.0F, FontStyle.Bold)
        dgPreview.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft
        dgPreview.ColumnHeadersDefaultCellStyle.Padding = New Padding(12, 0, 0, 0)
        dgPreview.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        dgPreview.ColumnHeadersHeight = 36
        dgPreview.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None
        dgPreview.DefaultCellStyle.Font = New Font("Segoe UI", 8.5F)
        dgPreview.DefaultCellStyle.ForeColor = Color.FromArgb(30, 45, 70)
        dgPreview.DefaultCellStyle.BackColor = Color.White
        dgPreview.DefaultCellStyle.SelectionBackColor = Color.FromArgb(230, 240, 255)
        dgPreview.DefaultCellStyle.SelectionForeColor = clrMidBlue
        dgPreview.DefaultCellStyle.Padding = New Padding(12, 0, 0, 0)
        dgPreview.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 252, 255)
        dgPreview.RowTemplate.Height = ROW_HEIGHT
        dgPreview.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgPreview.MultiSelect = False : dgPreview.ScrollBars = ScrollBars.None
        dgPreview.Cursor = Cursors.Hand

        AddHandler dgPreview.MouseWheel,
            Sub(mws As Object, mwe As MouseEventArgs)
                Try
                    Dim dg As DataGridView = DirectCast(mws, DataGridView)
                    Dim first As Integer = dg.FirstDisplayedScrollingRowIndex
                    dg.FirstDisplayedScrollingRowIndex = If(mwe.Delta < 0,
                        Math.Min(first + 3, dg.RowCount - 1), Math.Max(first - 3, 0))
                Catch
                End Try
            End Sub

        Dim colDefs() As (hdr As String, weight As Single) = {
            ("Status", 80), ("LRN", 110), ("Student Name", 240),
            ("Year Level", 80), ("Strand", 90), ("School Year", 100)
        }
        For Each cd In colDefs
            Dim c As New DataGridViewTextBoxColumn()
            c.HeaderText = cd.hdr : c.ReadOnly = True
            c.FillWeight = cd.weight : c.Resizable = DataGridViewTriState.False
            dgPreview.Columns.Add(c)
        Next
        pnlGridCard.Controls.Add(dgPreview)

        Dim pnlUpdateScroll As New Panel()
        pnlUpdateScroll.Location = New Point(1, 1)
        pnlUpdateScroll.Size = New Size(pnlGridCard.Width - 2, pnlGridCard.Height - 2)
        pnlUpdateScroll.BackColor = Color.White
        pnlUpdateScroll.AutoScroll = True
        pnlUpdateScroll.Visible = False
        pnlGridCard.Controls.Add(pnlUpdateScroll)

        Dim updateDecisions As New Dictionary(Of String, Boolean)(StringComparer.OrdinalIgnoreCase)
        For Each d In updateRows
            updateDecisions(d("LRN")) = False
        Next

        Dim fieldLabels As New Dictionary(Of String, String) From {
            {"StudentName", "Name"}, {"YearLevel", "Year Level"},
            {"Strand", "Strand"}, {"Address", "Address"},
            {"Gender", "Gender"}, {"GuardianName", "Guardian"},
            {"GuardianNumber", "Contact"}, {"SchoolYear", "School Year"}
        }

        Dim BuildUpdatePanel As Action =
            Sub()
                Dim oldCtrls As New List(Of Control)
                For Each c As Control In pnlUpdateScroll.Controls : oldCtrls.Add(c) : Next
                For Each c As Control In oldCtrls
                    pnlUpdateScroll.Controls.Remove(c) : c.Dispose()
                Next

                Dim yOff As Integer = 10
                For Each d In updateRows
                    Dim lrn As String = d("LRN")
                    Dim cardW As Integer = pnlUpdateScroll.ClientSize.Width - 24

                    Dim changedFlds As New List(Of String)
                    For Each fld As String In {"StudentName", "YearLevel", "Strand", "Address",
                                               "Gender", "GuardianName", "GuardianNumber", "SchoolYear"}
                        Dim nv As String = If(d.ContainsKey(fld), d(fld), "")
                        Dim ov As String = If(d.ContainsKey("Old_" & fld), d("Old_" & fld), "")
                        If Not String.Equals(nv, ov, StringComparison.OrdinalIgnoreCase) Then
                            changedFlds.Add(fld)
                        End If
                    Next

                    Dim cardPad As Integer = 10
                    Dim cardH As Integer = 36 + (changedFlds.Count * 26) + 44

                    Dim card As New Panel()
                    card.Size = New Size(cardW, cardH)
                    card.Location = New Point(12, yOff)
                    card.BackColor = clrUpdateBg
                    card.Tag = lrn
                    pnlUpdateScroll.Controls.Add(card)

                    Dim lblHdr As New Label()
                    lblHdr.Text = String.Format("LRN {0}  —  {1}", lrn,
                                                If(d.ContainsKey("StudentName"), d("StudentName"), ""))
                    lblHdr.Font = New Font("Segoe UI Semibold", 9.0F, FontStyle.Bold)
                    lblHdr.ForeColor = clrUpdateFg : lblHdr.BackColor = Color.Transparent
                    lblHdr.AutoSize = False : lblHdr.Size = New Size(cardW - 20, 30)
                    lblHdr.Location = New Point(cardPad, 4)
                    lblHdr.TextAlign = ContentAlignment.MiddleLeft
                    card.Controls.Add(lblHdr)

                    Dim diffY As Integer = 34
                    For Each fld As String In changedFlds
                        Dim dispLabel As String = If(fieldLabels.ContainsKey(fld), fieldLabels(fld), fld)
                        Dim oldVal As String = If(d.ContainsKey("Old_" & fld), d("Old_" & fld), "")
                        Dim newVal As String = If(d.ContainsKey(fld), d(fld), "")
                        Dim halfW As Integer = (cardW - 110) \ 2

                        Dim lblField As New Label()
                        lblField.Text = dispLabel & ":"
                        lblField.Font = New Font("Segoe UI Semibold", 7.5F, FontStyle.Bold)
                        lblField.ForeColor = Color.FromArgb(100, 80, 30)
                        lblField.BackColor = Color.Transparent : lblField.AutoSize = False
                        lblField.Size = New Size(90, 22) : lblField.Location = New Point(cardPad, diffY)
                        lblField.TextAlign = ContentAlignment.MiddleLeft
                        card.Controls.Add(lblField)

                        Dim lblOld As New Label()
                        lblOld.Text = If(oldVal = "", "(empty)", oldVal)
                        lblOld.Font = New Font("Segoe UI", 7.5F, FontStyle.Strikeout)
                        lblOld.ForeColor = clrOldVal : lblOld.BackColor = Color.Transparent
                        lblOld.AutoSize = False : lblOld.Size = New Size(halfW, 22)
                        lblOld.Location = New Point(cardPad + 94, diffY)
                        lblOld.TextAlign = ContentAlignment.MiddleLeft
                        card.Controls.Add(lblOld)

                        Dim lblArrow As New Label()
                        lblArrow.Text = "→"
                        lblArrow.Font = New Font("Segoe UI", 8.0F, FontStyle.Bold)
                        lblArrow.ForeColor = Color.FromArgb(120, 100, 50)
                        lblArrow.BackColor = Color.Transparent : lblArrow.AutoSize = False
                        lblArrow.Size = New Size(18, 22)
                        lblArrow.Location = New Point(cardPad + 94 + halfW + 2, diffY)
                        lblArrow.TextAlign = ContentAlignment.MiddleCenter
                        card.Controls.Add(lblArrow)

                        Dim lblNew As New Label()
                        lblNew.Text = If(newVal = "", "(empty)", newVal)
                        lblNew.Font = New Font("Segoe UI Semibold", 7.5F, FontStyle.Bold)
                        lblNew.ForeColor = clrNewVal : lblNew.BackColor = Color.Transparent
                        lblNew.AutoSize = False : lblNew.Size = New Size(halfW, 22)
                        lblNew.Location = New Point(cardPad + 94 + halfW + 22, diffY)
                        lblNew.TextAlign = ContentAlignment.MiddleLeft
                        card.Controls.Add(lblNew)

                        diffY += 26
                    Next

                    Dim willOverwrite As Boolean = If(updateDecisions.ContainsKey(lrn), updateDecisions(lrn), False)
                    Dim btnToggle As New Button()
                    btnToggle.Size = New Size(160, 26)
                    btnToggle.Location = New Point(cardW - 168, diffY + 6)
                    btnToggle.FlatStyle = FlatStyle.Flat
                    btnToggle.FlatAppearance.BorderSize = 1
                    btnToggle.Cursor = Cursors.Hand
                    btnToggle.Tag = lrn

                    Dim RefreshToggleBtn As Action(Of Button, Boolean) =
                        Sub(btn As Button, ow As Boolean)
                            btn.Text = If(ow, "✓  Will Overwrite", "✗  Skip (keep old)")
                            btn.BackColor = If(ow, Color.FromArgb(22, 163, 74), Color.White)
                            btn.ForeColor = If(ow, Color.White, Color.FromArgb(185, 28, 28))
                            btn.FlatAppearance.BorderColor = If(ow,
                                Color.FromArgb(15, 130, 60), Color.FromArgb(200, 80, 60))
                            btn.Font = New Font("Segoe UI Semibold", 8.0F, FontStyle.Bold)
                            btn.Invalidate()
                        End Sub

                    RefreshToggleBtn(btnToggle, willOverwrite)

                    Dim capturedLrn As String = lrn
                    Dim capturedRefresh As Action(Of Button, Boolean) = RefreshToggleBtn

                    AddHandler btnToggle.Click,
                        Sub(sv As Object, ev As EventArgs)
                            Dim b As Button = DirectCast(sv, Button)
                            Dim currentLrnKey As String = b.Tag.ToString()
                            Dim nowOverwrite As Boolean = Not updateDecisions(currentLrnKey)

                            If nowOverwrite Then
                                Dim studentNameForDlg As String = ""
                                For Each row As Dictionary(Of String, String) In updateRows
                                    If String.Equals(row("LRN"), currentLrnKey, StringComparison.OrdinalIgnoreCase) Then
                                        studentNameForDlg = If(row.ContainsKey("StudentName"), row("StudentName"), "")
                                        Exit For
                                    End If
                                Next
                                Dim dlgResult As Integer = ShowCustomDialog(
                                    "Confirm Overwrite",
                                    String.Format("Overwrite existing data for {0}?",
                                                  If(studentNameForDlg <> "", studentNameForDlg, "LRN " & currentLrnKey)),
                                    "The highlighted fields will be replaced with the new values from Excel. This cannot be undone.",
                                    "?", Color.FromArgb(254, 243, 199), Color.FromArgb(146, 64, 14),
                                    "Yes, Overwrite", "Cancel", True)
                                If dlgResult <> 1 Then Exit Sub
                            End If

                            updateDecisions(currentLrnKey) = nowOverwrite
                            capturedRefresh(b, nowOverwrite)
                        End Sub

                    card.Controls.Add(btnToggle)
                    yOff += cardH + 10
                Next

                If updateRows.Count = 0 Then
                    Dim lblEmpty As New Label()
                    lblEmpty.Text = "No conflicting updates found."
                    lblEmpty.Font = New Font("Segoe UI", 9.5F, FontStyle.Italic)
                    lblEmpty.ForeColor = Color.FromArgb(140, 160, 190)
                    lblEmpty.AutoSize = False
                    lblEmpty.Size = New Size(pnlUpdateScroll.Width - 32, 60)
                    lblEmpty.Location = New Point(16, 20)
                    lblEmpty.TextAlign = ContentAlignment.MiddleCenter
                    pnlUpdateScroll.Controls.Add(lblEmpty)
                End If
            End Sub

        BuildUpdatePanel()

        Dim pnlSkipScroll As New Panel()
        pnlSkipScroll.Location = New Point(1, 1)
        pnlSkipScroll.Size = New Size(pnlGridCard.Width - 2, pnlGridCard.Height - 2)
        pnlSkipScroll.BackColor = Color.White
        pnlSkipScroll.AutoScroll = True
        pnlSkipScroll.Visible = False
        pnlGridCard.Controls.Add(pnlSkipScroll)

        Dim ySkip As Integer = 12
        For Each skipLine As String In skippedRows
            Dim pnlRow As New Panel()
            pnlRow.Size = New Size(pnlSkipScroll.Width - 32, 40)
            pnlRow.Location = New Point(16, ySkip)
            pnlRow.BackColor = clrSkipBg
            pnlSkipScroll.Controls.Add(pnlRow)
            Dim lblSkip As New Label()
            lblSkip.Text = "⚠  " & skipLine
            lblSkip.Font = New Font("Segoe UI", 8.5F) : lblSkip.ForeColor = clrSkipFg
            lblSkip.BackColor = Color.Transparent : lblSkip.AutoSize = False
            lblSkip.Size = New Size(pnlRow.Width - 16, 40)
            lblSkip.Location = New Point(8, 0) : lblSkip.TextAlign = ContentAlignment.MiddleLeft
            pnlRow.Controls.Add(lblSkip)
            ySkip += 48
        Next

        Dim LoadTab2 As Action(Of String) =
            Sub(tabKey As String)
                activeTab = tabKey
                btnTabNew.Invalidate() : btnTabUpdate.Invalidate()
                btnTabDup.Invalidate() : btnTabSkip.Invalidate()

                dgPreview.Visible = False
                pnlUpdateScroll.Visible = False
                pnlSkipScroll.Visible = False

                Select Case tabKey
                    Case "new", "dup"
                        dgPreview.Visible = True
                        dgPreview.Rows.Clear()
                        Dim src = If(tabKey = "new", newRows, dupRows)
                        Dim statusText = If(tabKey = "new", "New", "Duplicate")
                        For Each d In src
                            Dim i As Integer = dgPreview.Rows.Add()
                            dgPreview.Rows(i).Height = ROW_HEIGHT
                            dgPreview.Rows(i).Cells(0).Value = statusText
                            dgPreview.Rows(i).Cells(1).Value = d("LRN")
                            dgPreview.Rows(i).Cells(2).Value = d("StudentName")
                            dgPreview.Rows(i).Cells(3).Value = d("YearLevel")
                            dgPreview.Rows(i).Cells(4).Value = d("Strand")
                            dgPreview.Rows(i).Cells(5).Value = d("SchoolYear")
                        Next
                    Case "update"
                        pnlUpdateScroll.Visible = True
                    Case "skip"
                        pnlSkipScroll.Visible = True
                End Select
            End Sub

        AddHandler btnTabNew.Click, Sub(sv As Object, ev As EventArgs) LoadTab2("new")
        AddHandler btnTabUpdate.Click, Sub(sv As Object, ev As EventArgs) LoadTab2("update")
        AddHandler btnTabDup.Click, Sub(sv As Object, ev As EventArgs) LoadTab2("dup")
        AddHandler btnTabSkip.Click, Sub(sv As Object, ev As EventArgs) LoadTab2("skip")
        LoadTab2("new")

        Dim bottomBarY As Integer = popH - headerH - 62
        Dim pnlBottom As New Panel()
        pnlBottom.Location = New Point(0, bottomBarY)
        pnlBottom.Size = New Size(popW, 62) : pnlBottom.BackColor = clrBodyBg
        pnlBody.Controls.Add(pnlBottom)

        Dim btnCancel As New Button()
        btnCancel.Text = "Cancel" : btnCancel.FlatStyle = FlatStyle.Flat
        btnCancel.FlatAppearance.BorderSize = 1
        btnCancel.FlatAppearance.BorderColor = Color.FromArgb(190, 210, 245)
        btnCancel.BackColor = Color.White : btnCancel.ForeColor = Color.FromArgb(80, 100, 140)
        btnCancel.Font = New Font("Segoe UI Semibold", 9.0F, FontStyle.Bold)
        btnCancel.Size = New Size(110, 36) : btnCancel.Location = New Point(popW - 320, 13)
        btnCancel.Cursor = Cursors.Hand
        AddHandler btnCancel.Click, Sub(sv As Object, ev As EventArgs) popup.Close()
        pnlBottom.Controls.Add(btnCancel)

        Dim btnSelectAllUpdates As New Button()
        btnSelectAllUpdates.Text = "Overwrite All Updates"
        btnSelectAllUpdates.FlatStyle = FlatStyle.Flat
        btnSelectAllUpdates.FlatAppearance.BorderSize = 1
        btnSelectAllUpdates.FlatAppearance.BorderColor = Color.FromArgb(146, 64, 14)
        btnSelectAllUpdates.BackColor = Color.White
        btnSelectAllUpdates.ForeColor = Color.FromArgb(146, 64, 14)
        btnSelectAllUpdates.Font = New Font("Segoe UI Semibold", 8.5F, FontStyle.Bold)
        btnSelectAllUpdates.Size = New Size(168, 36)
        btnSelectAllUpdates.Location = New Point(20, 13)
        btnSelectAllUpdates.Cursor = Cursors.Hand
        btnSelectAllUpdates.Visible = (updateRows.Count > 0)

        AddHandler btnSelectAllUpdates.Click,
            Sub(sv As Object, ev As EventArgs)
                If updateRows.Count = 0 Then Exit Sub
                Dim dlgResult2 As Integer = ShowCustomDialog(
                    "Confirm Overwrite All",
                    String.Format("Overwrite ALL {0} student record(s) with updated data?", updateRows.Count),
                    "Every field difference in the Updates tab will be replaced. This cannot be undone.",
                    "?", Color.FromArgb(254, 243, 199), Color.FromArgb(146, 64, 14),
                    "Yes, Overwrite All", "Cancel", True)
                If dlgResult2 <> 1 Then Exit Sub
                For Each d In updateRows
                    updateDecisions(d("LRN")) = True
                Next
                BuildUpdatePanel()
                LoadTab2("update")
            End Sub
        pnlBottom.Controls.Add(btnSelectAllUpdates)

        Dim hasNew As Boolean = (newRows.Count > 0)
        Dim btnConfirm As New Button()
        btnConfirm.Text = If(hasNew,
            String.Format("Import  {0}  Students  →", newRows.Count),
            "Save Updates →")
        btnConfirm.FlatStyle = FlatStyle.Flat : btnConfirm.FlatAppearance.BorderSize = 0
        btnConfirm.BackColor = If(hasNew OrElse updateRows.Count > 0, clrMidBlue, Color.FromArgb(180, 200, 230))
        btnConfirm.ForeColor = Color.White
        btnConfirm.Font = New Font("Segoe UI Semibold", 9.0F, FontStyle.Bold)
        btnConfirm.Size = New Size(190, 36) : btnConfirm.Location = New Point(popW - 202, 13)
        btnConfirm.Cursor = If(hasNew OrElse updateRows.Count > 0, Cursors.Hand, Cursors.Default)
        btnConfirm.Enabled = (hasNew OrElse updateRows.Count > 0)
        pnlBottom.Controls.Add(btnConfirm)

        AddHandler btnConfirm.Click,
            Sub(sv As Object, ev As EventArgs)
                Dim inserted As Integer = 0, insertErrors As Integer = 0
                Dim updated As Integer = 0, updateErrors As Integer = 0
                Dim failedLRNs As New List(Of String)

                Dim insertSql As String =
                    "INSERT INTO student_table " &
                    "(LRN, STUDENT_NAME, YEAR_LEVEL, STRAND, ADDRESS, GENDER, " &
                    " GUARDIAN_NAME, GUARDIAN_NUMBER, SCHOOL_YEAR) " &
                    "VALUES (@lrn, @name, @year, @strand, @addr, @gender, @guardian, @gnum, @sy)"

                For Each d In newRows
                    Dim p As New Dictionary(Of String, Object) From {
                        {"@lrn", If(d("LRN") = "", CObj(DBNull.Value), CObj(d("LRN")))},
                        {"@name", If(d("StudentName") = "", CObj(DBNull.Value), CObj(d("StudentName")))},
                        {"@year", If(d("YearLevel") = "", CObj(DBNull.Value), CObj(d("YearLevel")))},
                        {"@strand", If(d("Strand") = "", CObj(DBNull.Value), CObj(d("Strand")))},
                        {"@addr", If(d("Address") = "", CObj(DBNull.Value), CObj(d("Address")))},
                        {"@gender", If(d("Gender") = "", CObj(DBNull.Value), CObj(d("Gender")))},
                        {"@guardian", If(d("GuardianName") = "", CObj(DBNull.Value), CObj(d("GuardianName")))},
                        {"@gnum", If(d("GuardianNumber") = "", CObj(DBNull.Value), CObj(d("GuardianNumber")))},
                        {"@sy", If(d("SchoolYear") = "", CObj(DBNull.Value), CObj(d("SchoolYear")))}
                    }
                    If ExecuteNonQuery(insertSql, p) Then
                        inserted += 1
                        If d("LRN") <> "" Then _newImportedLRNs.Add(d("LRN"))
                    Else
                        insertErrors += 1
                        failedLRNs.Add(If(d("LRN") <> "", d("LRN"), d("StudentName")))
                    End If
                Next

                Dim updateSql As String =
                    "UPDATE student_table SET " &
                    "  STUDENT_NAME    = @name,   YEAR_LEVEL     = @year," &
                    "  STRAND          = @strand,  ADDRESS        = @addr," &
                    "  GENDER          = @gender,  GUARDIAN_NAME  = @guardian," &
                    "  GUARDIAN_NUMBER = @gnum,    SCHOOL_YEAR    = @sy " &
                    "WHERE LRN = @lrn"

                For Each d In updateRows
                    Dim lrnKey As String = d("LRN")
                    If Not updateDecisions.ContainsKey(lrnKey) OrElse
                       Not updateDecisions(lrnKey) Then Continue For

                    Dim p As New Dictionary(Of String, Object) From {
                        {"@lrn", CObj(lrnKey)},
                        {"@name", If(d("StudentName") = "", CObj(DBNull.Value), CObj(d("StudentName")))},
                        {"@year", If(d("YearLevel") = "", CObj(DBNull.Value), CObj(d("YearLevel")))},
                        {"@strand", If(d("Strand") = "", CObj(DBNull.Value), CObj(d("Strand")))},
                        {"@addr", If(d("Address") = "", CObj(DBNull.Value), CObj(d("Address")))},
                        {"@gender", If(d("Gender") = "", CObj(DBNull.Value), CObj(d("Gender")))},
                        {"@guardian", If(d("GuardianName") = "", CObj(DBNull.Value), CObj(d("GuardianName")))},
                        {"@gnum", If(d("GuardianNumber") = "", CObj(DBNull.Value), CObj(d("GuardianNumber")))},
                        {"@sy", If(d("SchoolYear") = "", CObj(DBNull.Value), CObj(d("SchoolYear")))}
                    }
                    If ExecuteNonQuery(updateSql, p) Then
                        updated += 1
                    Else
                        updateErrors += 1
                        failedLRNs.Add("(update) " & lrnKey)
                    End If
                Next

                popup.Close()

                Dim totalErrors As Integer = insertErrors + updateErrors
                Dim summaryMsg As String = ""
                If inserted > 0 Then summaryMsg &= String.Format("{0} student(s) imported.  ", inserted)
                If updated > 0 Then summaryMsg &= String.Format("{0} student(s) updated.  ", updated)
                If summaryMsg = "" Then summaryMsg = "Nothing was saved."

                Dim subMsg As String = ""
                If dupRows.Count > 0 Then subMsg &= String.Format("{0} duplicate(s) skipped.  ", dupRows.Count)
                Dim skippedUpdates As Integer = updateRows.Where(
                    Function(d) Not updateDecisions.ContainsKey(d("LRN")) OrElse
                                Not updateDecisions(d("LRN"))).Count()
                If skippedUpdates > 0 Then subMsg &= String.Format("{0} update(s) skipped.  ", skippedUpdates)
                If totalErrors > 0 Then subMsg &= String.Format("{0} error(s): {1}", totalErrors, String.Join(", ", failedLRNs))

                ShowCustomDialog(
                    If(totalErrors > 0, "Import Complete with Errors", "Import Complete"),
                    summaryMsg.Trim(),
                    subMsg.Trim(),
                    If(totalErrors > 0, "!", "✓"),
                    If(totalErrors > 0, Color.FromArgb(254, 226, 226), Color.FromArgb(220, 252, 231)),
                    If(totalErrors > 0, Color.FromArgb(185, 28, 28), Color.FromArgb(22, 163, 74)), "OK")

                PopulateFilterCombos()
                LoadStudents()
            End Sub

        popup.ShowDialog(Me)
    End Sub

    Private Function ExecuteNonQuery(sql As String,
                                     Optional params As Dictionary(Of String, Object) = Nothing) As Boolean
        Try
            Dim cleanParams As Dictionary(Of String, Object) = Nothing
            If params IsNot Nothing Then
                cleanParams = New Dictionary(Of String, Object)
                For Each kvp In params
                    cleanParams(kvp.Key) = If(kvp.Value Is DBNull.Value, Nothing, kvp.Value)
                Next
            End If
            Return ExecuteQuery(sql, cleanParams)
        Catch
            Return False
        End Try
    End Function

    Private Sub tmrClock_Tick(sender As Object, e As EventArgs) Handles tmrClock.Tick
        lbltime.Text = DateTime.Now.ToString("hh:mm:ss tt")
        lbldate.Text = DateTime.Now.ToString("MMMM dd, yyyy")
    End Sub

    Private Sub studentlistform_Resize(sender As Object, e As EventArgs)
        If Me.ClientSize.Width = 0 OrElse Me.ClientSize.Height = 0 Then Exit Sub
        BeginInvoke(Sub()
                        RepositionControls()
                        PositionPaginationBar()
                        EnforceGridSize()
                        ForceColumnWidths()
                        HideScrollBar(dtgstudentlist, SB_VERT)
                        If btnImportExcelDyn IsNot Nothing Then btnImportExcelDyn.BringToFront()
                        If btnBatchPhoto IsNot Nothing Then btnBatchPhoto.BringToFront()
                        If btnResizePhotos IsNot Nothing Then btnResizePhotos.BringToFront()
                        If btnStrandDrop IsNot Nothing Then btnStrandDrop.BringToFront()
                        If btnYearDrop IsNot Nothing Then btnYearDrop.BringToFront()
                        If lblRecords IsNot Nothing Then lblRecords.BringToFront()
                    End Sub)
    End Sub

    Private Sub RepositionControls()
        Dim W As Integer = studentlistpanel.ClientSize.Width
        Dim H As Integer = studentlistpanel.ClientSize.Height
        If W <= 0 OrElse H <= 0 Then Exit Sub

        Dim mL As Integer = 10
        Dim mT As Integer = 8
        Dim mR As Integer = 8
        Dim mB As Integer = 6
        Dim gap As Integer = 4
        Dim ctrlH As Integer = 24
        Dim gRight As Integer = W - mR

        lblstudentlist.AutoSize = False
        lblstudentlist.Left = mL : lblstudentlist.Top = mT
        lblstudentlist.Width = 200 : lblstudentlist.Height = 24
        lblstudentlist.Font = New Font("Segoe UI", 12.0F, FontStyle.Bold)
        lblstudentlist.ForeColor = clrPrimary

        lbldate.AutoSize = False
        lbldate.Text = DateTime.Now.ToString("MMMM dd, yyyy")
        lbldate.Left = mL : lbldate.Top = lblstudentlist.Bottom + 1
        lbldate.Width = 200 : lbldate.Height = 14
        lbldate.Font = New Font("Segoe UI Semibold", 7.5F, FontStyle.Bold)
        lbldate.ForeColor = clrPrimary

        lbltime.AutoSize = False
        lbltime.Width = 120 : lbltime.Height = 16
        lbltime.Left = gRight - 120 : lbltime.Top = lbldate.Top
        lbltime.Font = New Font("Segoe UI Semibold", 8.0F, FontStyle.Bold)
        lbltime.ForeColor = clrPrimary
        lbltime.TextAlign = ContentAlignment.MiddleRight

        Dim row1Top As Integer = lbldate.Bottom + 8

        Dim strandW As Integer = 98
        Dim yearW As Integer = 106
        Dim searchW As Integer = 115
        Dim leftGroupW As Integer = searchW + gap + strandW + gap + yearW

        Dim rRefresh As Integer = 26
        Dim rImport As Integer = 76
        Dim rBatch As Integer = 76
        Dim rResize As Integer = 76
        Dim rRecords As Integer = 62
        Dim rightGroupW As Integer = rRecords + gap + rResize + gap + rBatch + gap + rImport + gap + rRefresh

        Dim totalNeeded As Integer = mL + leftGroupW + gap + rightGroupW + mR
        Dim useTwoRows As Boolean = (totalNeeded > W)

        If useTwoRows Then
            Dim availR As Integer = W - mL - mR
            Dim baseR As Integer = rRecords + gap + rResize + gap + rBatch + gap + rImport + gap + rRefresh
            If baseR > availR Then
                Dim scale As Double = availR / CDbl(baseR)
                rRecords = Math.Max(45, CInt(rRecords * scale))
                rResize = Math.Max(55, CInt(rResize * scale))
                rBatch = Math.Max(55, CInt(rBatch * scale))
                rImport = Math.Max(55, CInt(rImport * scale))
                rRefresh = Math.Max(22, CInt(rRefresh * scale))
            End If
        Else
            Dim availR As Integer = W - mL - leftGroupW - gap - mR
            If rightGroupW > availR Then
                Dim scale As Double = availR / CDbl(rightGroupW)
                rRecords = Math.Max(45, CInt(rRecords * scale))
                rResize = Math.Max(55, CInt(rResize * scale))
                rBatch = Math.Max(55, CInt(rBatch * scale))
                rImport = Math.Max(55, CInt(rImport * scale))
                rRefresh = Math.Max(22, CInt(rRefresh * scale))
            End If
        End If

        txtsearch.Width = searchW : txtsearch.Height = ctrlH
        txtsearch.Left = mL : txtsearch.Top = row1Top
        txtsearch.Font = New Font("Segoe UI", 8.5F)
        txtsearch.BackColor = Color.White
        txtsearch.BorderStyle = BorderStyle.FixedSingle

        cbostrand.Width = strandW : cbostrand.Height = ctrlH
        cbostrand.Left = txtsearch.Right + gap : cbostrand.Top = row1Top

        cboyearlevel.Width = yearW : cboyearlevel.Height = ctrlH
        cboyearlevel.Left = cbostrand.Right + gap : cboyearlevel.Top = row1Top

        If btnStrandDrop IsNot Nothing Then
            btnStrandDrop.Left = cbostrand.Left : btnStrandDrop.Top = row1Top
            btnStrandDrop.Width = strandW : btnStrandDrop.Height = ctrlH
            btnStrandDrop.AutoSize = False : btnStrandDrop.AutoEllipsis = False
            btnStrandDrop.TextAlign = ContentAlignment.MiddleCenter
            btnStrandDrop.Font = New Font("Segoe UI Semibold", 7.5F, FontStyle.Bold)
            btnStrandDrop.Invalidate()
        End If

        If btnYearDrop IsNot Nothing Then
            btnYearDrop.Left = cboyearlevel.Left : btnYearDrop.Top = row1Top
            btnYearDrop.Width = yearW : btnYearDrop.Height = ctrlH
            btnYearDrop.AutoSize = False : btnYearDrop.AutoEllipsis = False
            btnYearDrop.TextAlign = ContentAlignment.MiddleCenter
            btnYearDrop.Font = New Font("Segoe UI Semibold", 7.5F, FontStyle.Bold)
            btnYearDrop.Invalidate()
        End If

        Dim btnRowTop As Integer = If(useTwoRows, row1Top + ctrlH + 4, row1Top)
        Dim cur As Integer = gRight
        Dim btnFontSize As Single = If(rImport < 65, 6.5F, 7.5F)

        btnrefresh.Width = rRefresh : btnrefresh.Height = ctrlH
        btnrefresh.Left = cur - rRefresh : btnrefresh.Top = btnRowTop
        btnrefresh.Font = New Font("Segoe UI Symbol", 10.0F)
        btnrefresh.ForeColor = Color.White : btnrefresh.BackColor = clrPrimary
        btnrefresh.FlatStyle = FlatStyle.Flat
        btnrefresh.FlatAppearance.BorderSize = 0
        btnrefresh.Text = "↻" : btnrefresh.Cursor = Cursors.Hand
        btnrefresh.Invalidate()
        cur -= (rRefresh + gap)

        If btnImportExcelDyn IsNot Nothing Then
            btnImportExcelDyn.Width = rImport : btnImportExcelDyn.Height = ctrlH
            btnImportExcelDyn.Left = cur - rImport : btnImportExcelDyn.Top = btnRowTop
            btnImportExcelDyn.Font = New Font("Segoe UI Semibold", btnFontSize, FontStyle.Bold)
            btnImportExcelDyn.Text = "Import Excel"
            btnImportExcelDyn.Invalidate()
            cur -= (rImport + gap)
        End If

        If btnBatchPhoto IsNot Nothing Then
            btnBatchPhoto.Width = rBatch : btnBatchPhoto.Height = ctrlH
            btnBatchPhoto.Left = cur - rBatch : btnBatchPhoto.Top = btnRowTop
            btnBatchPhoto.Font = New Font("Segoe UI Semibold", btnFontSize, FontStyle.Bold)
            btnBatchPhoto.Text = "Batch Photos"
            btnBatchPhoto.Invalidate()
            cur -= (rBatch + gap)
        End If

        If btnResizePhotos IsNot Nothing Then
            btnResizePhotos.Width = rResize : btnResizePhotos.Height = ctrlH
            btnResizePhotos.Left = cur - rResize : btnResizePhotos.Top = btnRowTop
            btnResizePhotos.Font = New Font("Segoe UI Semibold", btnFontSize, FontStyle.Bold)
            btnResizePhotos.Text = "Resize Photos"
            btnResizePhotos.Invalidate()
            cur -= (rResize + gap)
        End If

        If lblRecords IsNot Nothing Then
            lblRecords.Width = rRecords : lblRecords.Height = ctrlH
            lblRecords.Left = cur - rRecords : lblRecords.Top = btnRowTop
            lblRecords.Font = New Font("Segoe UI Semibold", btnFontSize, FontStyle.Bold)
            lblRecords.ForeColor = clrSubFg
            lblRecords.TextAlign = ContentAlignment.MiddleRight
        End If

        Dim barH As Integer = 40
        Dim gridTop As Integer = btnRowTop + ctrlH + 8

        pnlGridContainer.Left = mL : pnlGridContainer.Top = gridTop
        pnlGridContainer.Width = W - mL - mR
        pnlGridContainer.Height = Math.Max(barH + 20, H - mB - gridTop)
        pnlGridContainer.Tag = 10
        pnlGridContainer.Invalidate()
        ApplyRoundedRegion(pnlGridContainer)

        ' ── Size wrapper and grid explicitly — never rely on Dock ──
        Dim wrapH As Integer = Math.Max(1, pnlGridContainer.ClientSize.Height - PAGINATION_HEIGHT)
        pnlTableWrapper.Left = 0 : pnlTableWrapper.Top = 0
        pnlTableWrapper.Width = pnlGridContainer.ClientSize.Width
        pnlTableWrapper.Height = wrapH

        dtgstudentlist.Left = 0 : dtgstudentlist.Top = 0
        dtgstudentlist.Width = pnlTableWrapper.Width
        dtgstudentlist.Height = wrapH

        dtgstudentlist.ColumnHeadersHeight = HEADER_HEIGHT
        dtgstudentlist.RowTemplate.Height = ROW_HEIGHT

        ' Lock every visible row to ROW_HEIGHT
        For Each row As DataGridViewRow In dtgstudentlist.Rows
            If row.Height <> ROW_HEIGHT Then row.Height = ROW_HEIGHT
        Next

        For Each col As DataGridViewColumn In dtgstudentlist.Columns
            col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
            col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
            col.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            col.Resizable = DataGridViewTriState.False
        Next

        pnlGridContainer.SendToBack()
        If btnStrandDrop IsNot Nothing Then btnStrandDrop.BringToFront()
        If btnYearDrop IsNot Nothing Then btnYearDrop.BringToFront()
        If btnImportExcelDyn IsNot Nothing Then btnImportExcelDyn.BringToFront()
        If btnBatchPhoto IsNot Nothing Then btnBatchPhoto.BringToFront()
        If btnResizePhotos IsNot Nothing Then btnResizePhotos.BringToFront()
        If lblRecords IsNot Nothing Then lblRecords.BringToFront()
    End Sub

    Private Sub ApplyRoundedRegion(pnl As Panel)
        If pnl Is Nothing OrElse pnl.Width <= 0 OrElse pnl.Height <= 0 Then Exit Sub
        Dim radius As Integer = If(pnl.Tag IsNot Nothing, CInt(pnl.Tag), 14)
        Dim path As New GraphicsPath()
        Dim r As Integer = radius * 2
        path.AddArc(0, 0, r, r, 180, 90)
        path.AddArc(pnl.Width - r, 0, r, r, 270, 90)
        path.AddArc(pnl.Width - r, pnl.Height - r, r, r, 0, 90)
        path.AddArc(0, pnl.Height - r, r, r, 90, 90)
        path.CloseFigure()
        pnl.Region = New Region(path)
    End Sub

    Private Sub pnlGridContainer_Resize(sender As Object, e As EventArgs)
        ApplyRoundedRegion(pnlGridContainer)
    End Sub

    Private Sub pnlGridContainer_Paint(sender As Object, e As PaintEventArgs)
        Dim pnl As Panel = DirectCast(sender, Panel)
        Dim radius As Integer = If(pnl.Tag IsNot Nothing, CInt(pnl.Tag), 14)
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
        txtsearch.Clear()
        _newImportedLRNs.Clear()
        LoadStudentPictureFolderFromDB()
        PopulateFilterCombos()
        LoadStudents()
    End Sub

    Private Sub btnrefresh_Paint(sender As Object, e As PaintEventArgs) Handles btnrefresh.Paint
        DrawRoundedButton(e, btnrefresh, btnrefresh.BackColor)
    End Sub

    Private Sub btnrefresh_MouseEnter(sender As Object, e As EventArgs) Handles btnrefresh.MouseEnter
        btnrefresh.BackColor = Color.FromArgb(18, 80, 170) : btnrefresh.Invalidate()
    End Sub

    Private Sub btnrefresh_MouseLeave(sender As Object, e As EventArgs) Handles btnrefresh.MouseLeave
        btnrefresh.BackColor = clrPrimary : btnrefresh.Invalidate()
    End Sub

    Private Sub lblstudentlist_Click(sender As Object, e As EventArgs) Handles lblstudentlist.Click
    End Sub

    Private Sub studentlistpanel_Paint(sender As Object, e As PaintEventArgs) Handles studentlistpanel.Paint
    End Sub

    Private Sub dtgstudentlist_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dtgstudentlist.CellContentClick
    End Sub

End Class