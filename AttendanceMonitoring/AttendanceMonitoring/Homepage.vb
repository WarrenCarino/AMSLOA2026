Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Data

Public Class Homepage

    ' ================================================================
    ' CONSTANTS
    ' ================================================================
    Private Const BASE_WIDTH As Integer = 608
    Private Const BASE_HEIGHT As Integer = 1080
    Private ReadOnly ID_PICTURE_PATH As String = GetStudentPicFolder()

    Private Const PIC_BORDER As Single = 2.0F
    Private Const MODE_POLL_INTERVAL As Integer = 1000
    Private Const ANN_POLL_INTERVAL As Integer = 5000

    ' ================================================================
    ' TIMERS
    ' ================================================================
    Private clockTimer As New System.Windows.Forms.Timer()
    Private notifFadeTimer As New System.Windows.Forms.Timer()
    Private notifHoldTimer As New System.Windows.Forms.Timer()
    Private modeTimer As New System.Windows.Forms.Timer()
    Private annTimer As New System.Windows.Forms.Timer()

    ' ================================================================
    ' NOTIFICATION STATE
    ' ================================================================
    Private notifOpacity As Integer = 0
    Private isFadingIn As Boolean = False
    Private isFadingOut As Boolean = False

    Private Const NOTIF_HOLD_MS As Integer = 3000
    Private Const FADE_STEP As Integer = 15
    Private Const FADE_INTERVAL As Integer = 20

    ' ================================================================
    ' ATTENDANCE STATE
    ' ================================================================
    Private attendanceAction As String = ""
    Private currentLRN As String = ""
    Private isAutoMode As Boolean = False
    Private lastKnownMode As String = ""

    ' ================================================================
    ' ANNOUNCEMENT CHANGE DETECTION
    ' ================================================================
    Private lastAnnouncementFingerprint As String = ""

    ' ================================================================
    ' PANEL LOG ACCENT COLORS
    ' ================================================================
    Private ReadOnly COLOR_TIMEIN As Color = ColorTranslator.FromHtml("#1a7a45")
    Private ReadOnly COLOR_TIMEOUT As Color = ColorTranslator.FromHtml("#1a4db3")
    Private ReadOnly COLOR_DUPLICATE As Color = ColorTranslator.FromHtml("#f57c00")
    Private ReadOnly COLOR_INVALID As Color = ColorTranslator.FromHtml("#e53935")
    Private ReadOnly COLOR_DEFAULT As Color = Color.FromArgb(154, 179, 230)

    ' ================================================================
    ' INDICATOR COLORS
    ' ================================================================
    Private ReadOnly INDICATOR_TIMEIN As Color = ColorTranslator.FromHtml("#f5c522")
    Private ReadOnly INDICATOR_TIMEOUT As Color = Color.FromArgb(200, 50, 50)
    Private ReadOnly INDICATOR_AUTO As Color = ColorTranslator.FromHtml("#00ff00")
    Private ReadOnly INDICATOR_IDLE As Color = Color.FromArgb(180, 180, 180)

    ' ================================================================
    ' FONT FAMILIES
    ' ================================================================
    Private studentFontFamily As New FontFamily("Segoe UI Semibold")
    Private levelFontFamily As New FontFamily("Segoe UI Semibold")

    ' ================================================================
    ' EMBEDDED ANNOUNCEMENT FORM
    ' ================================================================
    Private announcementForm As Announcements
    Private Const ANN_INSET As Integer = 3
    Private Const ANN_RADIUS As Integer = 14

    ' ================================================================
    ' RECENT LOGS
    ' ================================================================
    Private recentLogBoxes As PictureBox()
    Private recentLogLRNs As New List(Of String)
    Private recentLogFilled As Boolean() = {False, False, False, False, False}

    ' ================================================================
    ' IP OVERLAY STATE
    ' ================================================================
    Private ipOverlayVisible As Boolean = False

    ' ================================================================
    ' FORM LOAD
    ' ================================================================
    Private Sub Homepage_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.DoubleBuffered = True
        Me.KeyPreview = True  ' Required so form receives KeyDown before txtLRN

        If Screen.AllScreens.Length > 1 Then
            Dim secondScreen As Screen = Screen.AllScreens(1)
            Me.StartPosition = FormStartPosition.Manual
            Me.Location = secondScreen.Bounds.Location
            Me.WindowState = FormWindowState.Normal
            Me.Size = secondScreen.Bounds.Size
        End If

        recentLogBoxes = New PictureBox() {
            prev_student1, prev_student2, prev_student3, prev_student4, prev_student5
        }

        lblAction.Visible = False

        panelStatus.BackColor = Color.FromArgb(245, 196, 0)
        Label3.BackColor = Color.Transparent
        Label3.Visible = True

        panelTime.BackColor = Color.Transparent
        panelDate.BackColor = Color.Transparent
        panelLog.BackColor = Color.Transparent

        panelAnnouncement.BorderStyle = BorderStyle.None
        panelAnnouncement.BackColor = Color.Transparent

        SetupPictureBox(id_picture)
        id_picture.BackColor = Color.Transparent
        AddHandler id_picture.Paint, AddressOf PaintMainPicture

        For Each pb In recentLogBoxes
            SetupPictureBox(pb)
            AddHandler pb.Paint, AddressOf PaintRoundedPicture
        Next

        right_arrow.BackColor = Color.Transparent
        right_arrow.SizeMode = PictureBoxSizeMode.StretchImage

        pbIndicator.BackColor = Color.Transparent
        pbIndicator.Tag = INDICATOR_IDLE
        AddHandler pbIndicator.Paint, AddressOf PaintIndicator

        AddHandler panelAnnouncement.Paint, AddressOf PaintRoundedPanelWithBorder
        AddHandler panelStatus.Paint, AddressOf PaintStatusPanel
        AddHandler panelTime.Paint, AddressOf PaintInfoPanel
        AddHandler panelDate.Paint, AddressOf PaintInfoPanel
        AddHandler panelLog.Paint, AddressOf PaintInfoPanel

        clockTimer.Interval = 1000
        AddHandler clockTimer.Tick, AddressOf ClockTick
        clockTimer.Start()
        UpdateDateTime()

        notifFadeTimer.Interval = FADE_INTERVAL
        AddHandler notifFadeTimer.Tick, AddressOf NotifFadeTick
        notifHoldTimer.Interval = NOTIF_HOLD_MS
        AddHandler notifHoldTimer.Tick, AddressOf NotifHoldTick

        modeTimer.Interval = MODE_POLL_INTERVAL
        AddHandler modeTimer.Tick, AddressOf ModePollTick
        modeTimer.Start()

        annTimer.Interval = ANN_POLL_INTERVAL
        AddHandler annTimer.Tick, AddressOf AnnPollTick
        annTimer.Start()

        If Not TestConnection() Then
            MessageBox.Show("Cannot connect to database. Please check your connection.",
                            "Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If

        SyncAttendanceModeFromDB()

        ResetPanelLog()
        RefreshRecentLogs()
        LoadAnnouncementPanel()
        ApplyResponsiveLayout()

        txtLRN.Location = New Point(-500, -500)
        txtLRN.Size = New Size(1, 1)
        txtLRN.TabStop = False
        txtLRN.BackColor = Me.BackColor
        txtLRN.ForeColor = Me.BackColor
        txtLRN.BorderStyle = BorderStyle.None

        txtLRN.Focus()
    End Sub

    ' ================================================================
    ' KEY HANDLER — Press P to toggle IP address overlay
    ' ================================================================
    Private Sub Homepage_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        If e.KeyCode = Keys.P Then
            ToggleIPOverlay()
            e.Handled = True
        End If

        If e.KeyCode = Keys.R Then
            RefreshRecentLogs()
            LoadAnnouncementPanel()
            SyncAttendanceModeFromDB()
            ResetDisplayToDefault()
            ApplyResponsiveLayout()
            txtLRN.Focus()
            e.Handled = True
        End If

        If e.KeyCode = Keys.M Then
            Me.WindowState = FormWindowState.Minimized
            e.Handled = True
        End If

    End Sub

    ' ================================================================
    ' IP OVERLAY — toggles a centered overlay showing device IP(s).
    ' Press P again or click the overlay to dismiss.
    ' ================================================================
    Private Sub ToggleIPOverlay()
        ' If overlay already exists, remove it
        Dim existing As Label = TryCast(
            Me.Controls.Find("lblIPOverlay", False).FirstOrDefault(), Label)

        If existing IsNot Nothing Then
            Me.Controls.Remove(existing)
            existing.Dispose()
            ipOverlayVisible = False
            txtLRN.Focus()
            Return
        End If

        ' Build IP address string
        Dim ipList As New System.Text.StringBuilder()
        ipList.AppendLine("Device IP Address(es)")
        ipList.AppendLine()

        Try
            Dim host As System.Net.IPHostEntry =
                System.Net.Dns.GetHostEntry(System.Net.Dns.GetHostName())

            Dim found As Boolean = False
            For Each ip As System.Net.IPAddress In host.AddressList
                If ip.AddressFamily = System.Net.Sockets.AddressFamily.InterNetwork Then
                    ipList.AppendLine("  " & ip.ToString())
                    found = True
                End If
            Next

            If Not found Then
                ipList.AppendLine("  (No IPv4 address found)")
            End If
        Catch ex As Exception
            ipList.AppendLine("  (Error retrieving IP)")
        End Try

        ipList.AppendLine()
        ipList.Append("  Click to dismiss")

        ' Create the overlay label
        Dim lbl As New Label()
        lbl.Name = "lblIPOverlay"
        lbl.AutoSize = False
        lbl.TextAlign = ContentAlignment.MiddleCenter
        lbl.Text = ipList.ToString().TrimEnd()
        lbl.Font = New Font("Consolas", 13.0F, FontStyle.Bold)
        lbl.BackColor = Color.FromArgb(220, 20, 20, 20)
        lbl.ForeColor = ColorTranslator.FromHtml("#f5c522")
        lbl.BorderStyle = BorderStyle.None
        lbl.Size = New Size(340, 160)
        lbl.Location = New Point(
            (Me.ClientSize.Width - lbl.Width) \ 2,
            (Me.ClientSize.Height - lbl.Height) \ 2)
        lbl.Cursor = Cursors.Hand

        ' Apply rounded corners
        Dim path As New GraphicsPath()
        Dim d As Integer = 24
        Dim r As New Rectangle(0, 0, lbl.Width, lbl.Height)
        path.AddArc(r.Left, r.Top, d, d, 180, 90)
        path.AddArc(r.Right - d, r.Top, d, d, 270, 90)
        path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90)
        path.AddArc(r.Left, r.Bottom - d, d, d, 90, 90)
        path.CloseFigure()
        lbl.Region = New Region(path)
        path.Dispose()

        ' Click to dismiss
        AddHandler lbl.Click, Sub(s, ev)
                                  Me.Controls.Remove(lbl)
                                  lbl.Dispose()
                                  ipOverlayVisible = False
                                  txtLRN.Focus()
                              End Sub

        Me.Controls.Add(lbl)
        lbl.BringToFront()
        ipOverlayVisible = True
        txtLRN.Focus()
    End Sub

    ' ================================================================
    ' PAINT INDICATOR
    ' ================================================================
    Private Sub PaintIndicator(sender As Object, e As PaintEventArgs)
        Dim pb As PictureBox = CType(sender, PictureBox)
        Dim g As Graphics = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias

        Dim c As Color = INDICATOR_IDLE
        If pb.Tag IsNot Nothing AndAlso TypeOf pb.Tag Is Color Then
            c = CType(pb.Tag, Color)
        End If

        Dim size As Integer = Math.Min(pb.Width, pb.Height)
        Dim ox As Integer = (pb.Width - size) \ 2
        Dim oy As Integer = (pb.Height - size) \ 2

        Using glowPen As New Pen(Color.FromArgb(60, c), CSng(size) * 0.3F)
            g.DrawEllipse(glowPen, New RectangleF(ox + 1, oy + 1, size - 3, size - 3))
        End Using

        Dim inset As Integer = CInt(size * 0.2)
        Dim dotRect As New Rectangle(ox + inset, oy + inset,
                                     size - inset * 2 - 1,
                                     size - inset * 2 - 1)
        Using br As New SolidBrush(c)
            g.FillEllipse(br, dotRect)
        End Using

        Dim hiRect As New Rectangle(dotRect.X + dotRect.Width \ 4,
                                    dotRect.Y + dotRect.Height \ 5,
                                    Math.Max(2, dotRect.Width \ 3),
                                    Math.Max(2, dotRect.Height \ 3))
        Using hiBr As New SolidBrush(Color.FromArgb(100, Color.White))
            g.FillEllipse(hiBr, hiRect)
        End Using
    End Sub

    ' ================================================================
    ' MODE POLLING
    ' ================================================================
    Private Sub ModePollTick(sender As Object, e As EventArgs)
        SyncAttendanceModeFromDB()
    End Sub

    Private Sub SyncAttendanceModeFromDB()
        Try
            Dim mode As String = GetAttendanceMode()
            If mode <> lastKnownMode Then
                lastKnownMode = mode
                SetAttendanceMode(mode)
            End If
        Catch ex As Exception
        End Try
    End Sub

    ' ================================================================
    ' ANNOUNCEMENT POLLING
    ' ================================================================
    Private Sub AnnPollTick(sender As Object, e As EventArgs)
        SyncAnnouncementsFromDB()
    End Sub

    Private Sub SyncAnnouncementsFromDB()
        Try
            Dim fingerprint As String = BuildAnnouncementFingerprint()
            If fingerprint <> lastAnnouncementFingerprint Then
                lastAnnouncementFingerprint = fingerprint
                ReloadAnnouncementPanel()
            End If
        Catch ex As Exception
        End Try
    End Sub

    Private Function BuildAnnouncementFingerprint() As String
        Try
            Dim dt As DataTable = GetAnnouncements()
            If dt Is Nothing OrElse dt.Rows.Count = 0 Then Return "EMPTY"

            Dim sb As New System.Text.StringBuilder()
            sb.Append(dt.Rows.Count.ToString())
            sb.Append("|")

            Dim rowsToCheck As Integer = Math.Min(3, dt.Rows.Count)
            For i As Integer = 0 To rowsToCheck - 1
                sb.Append(dt.Rows(i)("TITLE").ToString())
                sb.Append(dt.Rows(i)("ANNOUNCEMENT_DATE").ToString())
                sb.Append("|")
            Next

            Return sb.ToString()
        Catch ex As Exception
            Return lastAnnouncementFingerprint
        End Try
    End Function

    Private Sub ReloadAnnouncementPanel()
        Try
            If announcementForm IsNot Nothing AndAlso Not announcementForm.IsDisposed Then
                announcementForm.LoadAnnouncements()
            Else
                LoadAnnouncementPanel()
            End If
        Catch ex As Exception
        End Try
    End Sub

    ' ================================================================
    ' INFO PANEL PAINT
    ' ================================================================
    Private Sub PaintInfoPanel(sender As Object, e As PaintEventArgs)
        Dim pnl As Panel = CType(sender, Panel)
        Dim g As Graphics = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias

        Dim radius As Integer = 8
        Dim rect As New Rectangle(0, 0, pnl.Width - 1, pnl.Height - 1)
        Dim d As Integer = radius * 2
        Dim path As New GraphicsPath()
        path.AddArc(rect.Left, rect.Top, d, d, 180, 90)
        path.AddArc(rect.Right - d, rect.Top, d, d, 270, 90)
        path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90)
        path.AddArc(rect.Left, rect.Bottom - d, d, d, 90, 90)
        path.CloseFigure()

        g.SetClip(path)
        Using br As New SolidBrush(Color.White)
            g.FillPath(br, path)
        End Using
        g.ResetClip()

        Using pen As New Pen(Color.FromArgb(220, 220, 220), 1.0F)
            g.DrawPath(pen, path)
        End Using
        path.Dispose()
    End Sub

    ' ================================================================
    ' PANEL STATUS PAINT
    ' ================================================================
    Private Sub PaintStatusPanel(sender As Object, e As PaintEventArgs)
        Dim pnl As Panel = CType(sender, Panel)
        Dim g As Graphics = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias

        Dim radius As Integer = 8
        Dim rect As New Rectangle(0, 0, pnl.Width - 1, pnl.Height - 1)
        Dim d As Integer = radius * 2
        Dim path As New GraphicsPath()
        path.AddArc(rect.Left, rect.Top, d, d, 180, 90)
        path.AddArc(rect.Right - d, rect.Top, d, d, 270, 90)
        path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90)
        path.AddArc(rect.Left, rect.Bottom - d, d, d, 90, 90)
        path.CloseFigure()

        g.SetClip(path)
        Using br As New SolidBrush(pnl.BackColor)
            g.FillPath(br, path)
        End Using
        g.ResetClip()
        path.Dispose()
    End Sub

    ' ================================================================
    ' PICTUREBOX SETUP
    ' ================================================================
    Private Sub SetupPictureBox(pic As PictureBox)
        pic.BorderStyle = BorderStyle.None
        pic.SizeMode = PictureBoxSizeMode.StretchImage
        ApplyRoundedRegionToPictureBox(pic)
    End Sub

    Private Sub ApplyCircularRegion(pic As PictureBox)
        If pic.Width < 4 OrElse pic.Height < 4 Then Return
        Dim path As New GraphicsPath()
        path.AddEllipse(0, 0, pic.Width, pic.Height)
        pic.Region = New Region(path)
        path.Dispose()
    End Sub

    Private Sub ApplyRoundedRegionToPictureBox(pic As PictureBox)
        If pic.Width < 4 OrElse pic.Height < 4 Then Return
        pic.Region = New Region(New Rectangle(0, 0, pic.Width, pic.Height))
    End Sub

    ' ================================================================
    ' PICTUREBOX PAINT — circular id_picture
    ' ================================================================
    Private Sub PaintMainPicture(sender As Object, e As PaintEventArgs)
        Dim pic As PictureBox = CType(sender, PictureBox)
        Dim g As Graphics = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias
        g.InterpolationMode = InterpolationMode.HighQualityBicubic
        g.PixelOffsetMode = PixelOffsetMode.HighQuality

        Dim borderW As Single = 8.0F
        Dim half As Single = borderW / 2.0F

        Dim borderEllipse As New RectangleF(half, half,
                                             pic.Width - borderW,
                                             pic.Height - borderW)

        Dim imgInset As Single = borderW
        Dim imgEllipse As New RectangleF(imgInset, imgInset,
                                          pic.Width - imgInset * 2,
                                          pic.Height - imgInset * 2)

        Dim outerClip As New GraphicsPath()
        outerClip.AddEllipse(borderEllipse)
        g.SetClip(outerClip)
        g.Clear(Color.Transparent)
        outerClip.Dispose()

        Dim clipPath As New GraphicsPath()
        clipPath.AddEllipse(imgEllipse)
        g.SetClip(clipPath)

        Using br As New SolidBrush(Color.FromArgb(230, 230, 230))
            g.FillEllipse(br, imgEllipse)
        End Using

        If pic.BackgroundImage IsNot Nothing Then
            g.DrawImage(pic.BackgroundImage, imgEllipse)
        End If
        If pic.Image IsNot Nothing Then
            g.DrawImage(pic.Image, imgEllipse)
        End If

        g.ResetClip()
        clipPath.Dispose()

        Using pen As New Pen(ColorTranslator.FromHtml("#f5c522"), borderW)
            pen.Alignment = PenAlignment.Center
            g.DrawEllipse(pen, borderEllipse)
        End Using
    End Sub

    ' ================================================================
    ' PICTUREBOX PAINT — recent log thumbnails
    ' ================================================================
    Private Sub PaintRoundedPicture(sender As Object, e As PaintEventArgs)
        Dim pic As PictureBox = CType(sender, PictureBox)
        Dim g As Graphics = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias
        g.InterpolationMode = InterpolationMode.HighQualityBicubic
        g.PixelOffsetMode = PixelOffsetMode.HighQuality

        g.Clear(Color.White)

        Dim borderW As Integer = 3
        Dim borderRect As New Rectangle(0, 0, pic.Width - 1, pic.Height - 1)
        Dim imgRect As New Rectangle(borderW, borderW,
                                     pic.Width - borderW * 2,
                                     pic.Height - borderW * 2)

        If pic.BackgroundImage IsNot Nothing Then
            g.DrawImage(pic.BackgroundImage, imgRect)
        End If
        If pic.Image IsNot Nothing Then
            g.DrawImage(pic.Image, imgRect)
        End If

        Using pen As New Pen(ColorTranslator.FromHtml("#909090"), borderW)
            pen.Alignment = PenAlignment.Inset
            g.DrawRectangle(pen, borderRect)
        End Using
    End Sub

    ' ================================================================
    ' LOAD ID PICTURE — reads from network share
    ' ================================================================
    Private Function LoadIDPicture(lrn As String) As Image
        Dim extensions() As String = {".png", ".jpg", ".jpeg"}
        For Each ext In extensions
            Dim filePath As String = System.IO.Path.Combine(ID_PICTURE_PATH, lrn & ext)
            If System.IO.File.Exists(filePath) Then
                Dim bytes() As Byte = System.IO.File.ReadAllBytes(filePath)
                Using ms As New System.IO.MemoryStream(bytes)
                    Return Image.FromStream(ms)
                End Using
            End If
        Next
        Return Nothing
    End Function

    ' ================================================================
    ' REFRESH RECENT LOGS
    ' ================================================================
    Private Sub RefreshRecentLogs()
        Try
            Dim logs As DataTable = GetRecentAttendanceLogs(5)
            recentLogLRNs.Clear()

            For i As Integer = 0 To recentLogBoxes.Length - 1
                Dim old As Image = recentLogBoxes(i).Image
                If old IsNot Nothing Then old.Dispose()
                recentLogBoxes(i).Image = Nothing
                recentLogBoxes(i).BackgroundImage = id_picture.BackgroundImage
                recentLogBoxes(i).BackgroundImageLayout = ImageLayout.Stretch
                recentLogFilled(i) = False
                recentLogBoxes(i).Invalidate()
            Next

            If logs Is Nothing OrElse logs.Rows.Count = 0 Then
                UpdateLogSlotVisibility()
                Return
            End If

            For i As Integer = 0 To logs.Rows.Count - 1
                Dim lrn As String = logs.Rows(i)("LRN").ToString()
                recentLogLRNs.Add(lrn)
                recentLogBoxes(i).Image = LoadIDPicture(lrn)
                recentLogFilled(i) = True
                recentLogBoxes(i).Invalidate()
            Next
        Catch ex As Exception
        End Try
        UpdateLogSlotVisibility()
    End Sub

    ' ================================================================
    ' ADD NEWEST LOG TO RECENT STRIP
    ' ================================================================
    Private Sub AddToRecentLogs(lrn As String)
        Try
            Dim img As Image = LoadIDPicture(lrn)
            Dim lastIdx As Integer = recentLogBoxes.Length - 1
            Dim falling As Image = recentLogBoxes(lastIdx).Image
            If falling IsNot Nothing Then falling.Dispose()

            For i As Integer = lastIdx To 1 Step -1
                recentLogBoxes(i).Image = recentLogBoxes(i - 1).Image
                recentLogBoxes(i).BackgroundImage = id_picture.BackgroundImage
                recentLogBoxes(i).BackgroundImageLayout = ImageLayout.Stretch
                recentLogFilled(i) = recentLogFilled(i - 1)
                recentLogBoxes(i).Invalidate()
            Next

            recentLogBoxes(0).Image = img
            recentLogBoxes(0).BackgroundImage = id_picture.BackgroundImage
            recentLogBoxes(0).BackgroundImageLayout = ImageLayout.Stretch
            recentLogFilled(0) = True
            recentLogBoxes(0).Invalidate()
        Catch ex As Exception
        End Try
        UpdateLogSlotVisibility()
    End Sub

    ' ================================================================
    ' UPDATE LOG SLOT VISIBILITY
    ' ================================================================
    Private Sub UpdateLogSlotVisibility()
        For i As Integer = 0 To recentLogBoxes.Length - 1
            recentLogBoxes(i).Visible = recentLogFilled(i)
        Next
    End Sub

    ' ================================================================
    ' LOAD ANNOUNCEMENT PANEL
    ' ================================================================
    Private Sub LoadAnnouncementPanel()
        Try
            announcementForm = New Announcements()
            announcementForm.TopLevel = False
            announcementForm.FormBorderStyle = FormBorderStyle.None
            announcementForm.Dock = DockStyle.None
            announcementForm.BackColor = Color.White

            panelAnnouncement.Controls.Clear()
            panelAnnouncement.Controls.Add(announcementForm)
            announcementForm.Show()

            Dim pW As Integer = panelAnnouncement.Width
            Dim pH As Integer = panelAnnouncement.Height
            announcementForm.SetBounds(ANN_INSET, ANN_INSET,
                                       pW - ANN_INSET * 2,
                                       pH - ANN_INSET * 2)

            ApplyRoundedRegion(announcementForm, ANN_RADIUS)
            announcementForm.LoadAnnouncements()

            lastAnnouncementFingerprint = BuildAnnouncementFingerprint()
        Catch ex As Exception
        End Try
    End Sub

    ' ================================================================
    ' CLOCK
    ' ================================================================
    Private Sub ClockTick(sender As Object, e As EventArgs)
        UpdateDateTime()
    End Sub

    Private Sub UpdateDateTime()
        Dim now As DateTime = DateTime.Now
        lblTime.Text = now.ToString("hh:mm:ss")
        lblAMPM.Text = now.ToString("tt").ToUpper()
        lblDay.Text = now.ToString("dddd")
        lblDateToday.Text = now.ToString("MMMM dd, yyyy")
    End Sub

    ' ================================================================
    ' PANEL LOG — reset to awaiting state
    ' ================================================================
    Private Sub ResetPanelLog()
        lblTimeLogs.Text = "TIME IN LOGGED"
        lblTimeIn.Text = "-- : -- --"
        lblTimeIn.ForeColor = COLOR_DEFAULT
        LogBox.BackColor = COLOR_DEFAULT
        lblStatus.Text = "AWAITING SCAN"
        panelLog.Invalidate()
    End Sub

    ' ================================================================
    ' PANEL LOG — update after every scan
    ' ================================================================
    Private Sub SetPanelLog(state As String,
                             Optional timeStamp As DateTime = Nothing)

        Dim ts As String = If(timeStamp <> Nothing AndAlso
                               timeStamp <> DateTime.MinValue,
                               timeStamp.ToString("hh : mm tt").ToUpper,
                               "-- : -- --")

        Select Case state.ToUpper()
            Case "TIMEIN"
                lblTimeLogs.Text = "TIME IN LOGGED"
                lblTimeIn.Text = ts
                lblTimeIn.ForeColor = COLOR_TIMEIN
                LogBox.BackColor = COLOR_TIMEIN
                lblStatus.Text = "Timed In"
            Case "TIMEOUT"
                lblTimeLogs.Text = "TIME OUT LOGGED"
                lblTimeIn.Text = ts
                lblTimeIn.ForeColor = COLOR_TIMEOUT
                LogBox.BackColor = COLOR_TIMEOUT
                lblStatus.Text = "Dismissed"
            Case "DUPLICATE"
                lblTimeLogs.Text = "ORIGINAL TIME IN"
                lblTimeIn.Text = ts
                lblTimeIn.ForeColor = COLOR_DUPLICATE
                LogBox.BackColor = COLOR_DUPLICATE
                lblStatus.Text = "Duplicated Entry"
            Case "DUPLICATE_OUT"
                lblTimeLogs.Text = "ORIGINAL TIME OUT"
                lblTimeIn.Text = ts
                lblTimeIn.ForeColor = COLOR_DUPLICATE
                LogBox.BackColor = COLOR_DUPLICATE
                lblStatus.Text = "Duplicated Entry"
            Case "INVALID"
                lblTimeLogs.Text = "SCAN RESULT"
                lblTimeIn.Text = "FAILED"
                lblTimeIn.ForeColor = COLOR_INVALID
                LogBox.BackColor = COLOR_INVALID
                lblStatus.Text = "ID not Found"
        End Select

        panelLog.Invalidate()
    End Sub

    ' ================================================================
    ' ATTENDANCE MODE
    ' ================================================================
    Private Sub SetAttendanceMode(mode As String)
        attendanceAction = mode

        Select Case mode.ToUpper()
            Case "TIMEIN"
                isAutoMode = False
                pbIndicator.Tag = INDICATOR_TIMEIN

            Case "TIMEOUT"
                isAutoMode = False
                pbIndicator.Tag = INDICATOR_TIMEOUT

            Case "AUTO"
                isAutoMode = True
                attendanceAction = "AUTO"
                pbIndicator.Tag = INDICATOR_AUTO
        End Select

        pbIndicator.Invalidate()
        txtLRN.Focus()
    End Sub

    ' ================================================================
    ' FOCUS MANAGEMENT
    ' ================================================================
    Private Sub Homepage_Click(sender As Object, e As EventArgs) Handles MyBase.Click
        txtLRN.Focus()
    End Sub

    Private Sub Homepage_Activated(sender As Object, e As EventArgs) Handles MyBase.Activated
        txtLRN.Focus()
    End Sub

    ' ================================================================
    ' QR / LRN SCANNER INPUT
    ' ================================================================
    Private Sub txtLRN_KeyDown(sender As Object, e As KeyEventArgs) Handles txtLRN.KeyDown
        If e.KeyCode = Keys.Enter Then
            Dim scanned As String = txtLRN.Text.Trim()
            txtLRN.Text = ""
            e.SuppressKeyPress = True
            If Not String.IsNullOrEmpty(scanned) Then
                ProcessScannedLRN(scanned)
            End If
        End If
    End Sub

    ' ================================================================
    ' PROCESS SCANNED LRN
    ' ================================================================
    Public Sub ProcessScannedLRN(lrn As String)
        If String.IsNullOrEmpty(lrn) Then Return

        currentLRN = lrn.Trim()
        Dim dt As DataTable = GetStudentByLRN(currentLRN)

        If dt Is Nothing OrElse dt.Rows.Count = 0 Then
            SetPanelLog("INVALID")
            ShowStatusForm(New InvalidID)
            txtLRN.Clear()
            txtLRN.Focus()
            Return
        End If

        Dim row As DataRow = dt.Rows(0)
        lblStudent.Text = row("STUDENT_NAME").ToString().ToUpper()
        Dim strand As String = If(row("STRAND") Is DBNull.Value, "", row("STRAND").ToString().Trim())
        lblLevel.Text = If(String.IsNullOrEmpty(strand),
                           "Grade " & row("YEAR_LEVEL").ToString(),
                           "Grade " & row("YEAR_LEVEL").ToString() & " - " & strand.ToUpper())

        LayoutStudentInfoBlock()

        Dim idImg As Image = LoadIDPicture(currentLRN)
        If id_picture.Image IsNot Nothing Then
            Dim old As Image = id_picture.Image
            id_picture.Image = Nothing
            old.Dispose()
        End If
        id_picture.Image = idImg
        id_picture.Invalidate()

        If isAutoMode Then

            If Not HasTimedInToday(currentLRN) Then
                If RecordTimeIn(currentLRN) Then
                    Dim ti As DateTime = GetStudentTimeIn(currentLRN)
                    SetPanelLog("TIMEIN", ti)
                    ShowStatusForm(New TimeIn)
                    AddToRecentLogs(currentLRN)
                    txtLRN.Clear()
                Else
                    SetPanelLog("INVALID")
                    ShowStatusForm(New InvalidID)
                    txtLRN.Clear()
                End If

            Else
                Dim todayRow As DataTable = GetTodayAttendance(currentLRN)
                Dim timeInVal As DateTime = DateTime.MinValue
                Dim timeOutVal As DateTime = DateTime.MinValue

                If todayRow IsNot Nothing AndAlso todayRow.Rows.Count > 0 Then
                    Dim r As DataRow = todayRow.Rows(0)

                    If Not IsDBNull(r("TIME_IN")) Then
                        Dim tiRaw As Object = r("TIME_IN")
                        If TypeOf tiRaw Is TimeSpan Then
                            timeInVal = DateTime.Today.Add(CType(tiRaw, TimeSpan))
                        ElseIf TypeOf tiRaw Is DateTime Then
                            timeInVal = CType(tiRaw, DateTime)
                        End If
                    End If

                    If Not IsDBNull(r("TIME_OUT")) Then
                        Dim toRaw As Object = r("TIME_OUT")
                        If TypeOf toRaw Is TimeSpan Then
                            Dim toTs As TimeSpan = CType(toRaw, TimeSpan)
                            If toTs.TotalSeconds > 0 Then
                                timeOutVal = DateTime.Today.Add(toTs)
                            End If
                        ElseIf TypeOf toRaw Is DateTime Then
                            Dim toDt As DateTime = CType(toRaw, DateTime)
                            If toDt <> DateTime.MinValue Then
                                timeOutVal = toDt
                            End If
                        End If
                    End If
                End If

                If timeOutVal <> DateTime.MinValue Then
                    SetPanelLog("DUPLICATE_OUT", timeOutVal)
                    ShowStatusForm(New Duplicated)
                    txtLRN.Clear()
                    txtLRN.Focus()
                    Return
                End If

                Dim cutoff As DateTime
                If timeInVal <> DateTime.MinValue AndAlso timeInVal.Hour < 12 Then
                    cutoff = DateTime.Today.AddHours(12)
                Else
                    cutoff = DateTime.Today.AddHours(16)
                End If

                If timeInVal <> DateTime.MinValue Then
                    Dim earliestTimeOut As DateTime = timeInVal.AddMinutes(20)
                    If earliestTimeOut > cutoff Then
                        cutoff = earliestTimeOut
                    End If
                End If

                If DateTime.Now >= cutoff Then
                    If RecordTimeOut(currentLRN) Then
                        SetPanelLog("TIMEOUT", DateTime.Now)
                        ShowStatusForm(New Time_out)
                        AddToRecentLogs(currentLRN)
                        txtLRN.Clear()
                    Else
                        SetPanelLog("INVALID")
                        ShowStatusForm(New InvalidID)
                        txtLRN.Clear()
                    End If
                Else
                    SetPanelLog("DUPLICATE", timeInVal)
                    ShowStatusForm(New Duplicated)
                    txtLRN.Clear()
                    txtLRN.Focus()
                    Return
                End If
            End If

        ElseIf attendanceAction = "TIMEIN" Then

            If HasTimedInToday(currentLRN) Then
                Dim ti As DateTime = GetStudentTimeIn(currentLRN)
                SetPanelLog("DUPLICATE", ti)
                ShowStatusForm(New Duplicated)
                txtLRN.Clear()
                txtLRN.Focus()
                Return
            End If
            If RecordTimeIn(currentLRN) Then
                Dim ti As DateTime = GetStudentTimeIn(currentLRN)
                SetPanelLog("TIMEIN", ti)
                ShowStatusForm(New TimeIn)
                AddToRecentLogs(currentLRN)
                txtLRN.Clear()
            Else
                SetPanelLog("INVALID")
                ShowStatusForm(New InvalidID)
                txtLRN.Clear()
            End If

        ElseIf attendanceAction = "TIMEOUT" Then

            If Not HasTimedInToday(currentLRN) Then
                SetPanelLog("INVALID")
                ShowStatusForm(New InvalidID)
                txtLRN.Clear()
                txtLRN.Focus()
                Return
            End If
            If HasTimedOutToday(currentLRN) Then
                Dim to_ As DateTime = GetStudentTimeOut(currentLRN)
                SetPanelLog("DUPLICATE_OUT", to_)
                ShowStatusForm(New Duplicated)
                txtLRN.Clear()
                txtLRN.Focus()
                Return
            End If
            If RecordTimeOut(currentLRN) Then
                SetPanelLog("TIMEOUT", DateTime.Now)
                ShowStatusForm(New Time_out)
                AddToRecentLogs(currentLRN)
                txtLRN.Clear()
            Else
                SetPanelLog("INVALID")
                ShowStatusForm(New InvalidID)
                txtLRN.Clear()
            End If

        End If

        txtLRN.Focus()
    End Sub

    ' ================================================================
    ' LAYOUT STUDENT INFO BLOCK
    ' ================================================================
    Private Sub LayoutStudentInfoBlock()
        Dim W As Integer = Me.ClientSize.Width
        Dim H As Integer = Me.ClientSize.Height
        If W < 10 OrElse H < 10 Then Return

        Dim scaleX As Double = W / BASE_WIDTH
        Dim scaleY As Double = H / BASE_HEIGHT
        Dim fontScale As Double = Math.Max(0.4, Math.Min(Math.Min(scaleX, scaleY), 2.0))

        Dim sx As Func(Of Integer, Integer) = Function(v) Math.Max(1, CInt(v * scaleX))
        Dim sy As Func(Of Integer, Integer) = Function(v) Math.Max(1, CInt(v * scaleY))
        Dim fs As Func(Of Single, Single) = Function(v) Math.Max(6.0F, CSng(v * fontScale))

        Dim nameTop As Integer = sy(443)
        Dim nameWidth As Integer = sx(544)

        Dim statusTop As Integer = sy(620)
        Dim blockFloor As Integer = statusTop - sy(8)

        Dim subtitleH As Integer = sy(25)
        Dim gap As Integer = sy(2)

        Dim fixedRows As Integer = gap + subtitleH + gap + gap + subtitleH + gap
        Dim availableForNameAndLevel As Integer = blockFloor - nameTop - fixedRows
        availableForNameAndLevel = Math.Max(sy(20), availableForNameAndLevel)

        Dim maxNameH As Integer = CInt(availableForNameAndLevel * 0.55)
        Dim maxLevelH As Integer = availableForNameAndLevel - maxNameH

        lblStudent.SetBounds(sx(32), nameTop, nameWidth, maxNameH)
        lblStudent.TextAlign = ContentAlignment.MiddleCenter
        FitLabelText(lblStudent, studentFontFamily, fs(24), fs(8), maxNameH)

        student_lbl.SetBounds(sx(45), lblStudent.Bottom + gap, sx(518), subtitleH)
        student_lbl.Font = New Font(student_lbl.Font.FontFamily, fs(12), FontStyle.Bold)

        Dim levelTop As Integer = student_lbl.Bottom + gap
        Dim actualMaxLevelH As Integer = Math.Max(sy(20), blockFloor - levelTop - gap - subtitleH - gap)
        lblLevel.SetBounds(sx(45), levelTop, sx(518), actualMaxLevelH)
        lblLevel.TextAlign = ContentAlignment.MiddleCenter
        FitLabelText(lblLevel, levelFontFamily, fs(24), fs(8), actualMaxLevelH)

        level_lbl.SetBounds(sx(45), lblLevel.Bottom + gap, sx(518), subtitleH)
        level_lbl.Font = New Font(level_lbl.Font.FontFamily, fs(12), FontStyle.Bold)
    End Sub

    ' ================================================================
    ' RESET DISPLAY TO DEFAULTS
    ' ================================================================
    Private Sub ResetDisplayToDefault()
        lblStudent.Text = "STUDENT NAME"
        lblLevel.Text = "YEAR LEVEL - STRAND"

        LayoutStudentInfoBlock()

        Dim old As Image = id_picture.Image
        If old IsNot Nothing AndAlso old IsNot id_picture.BackgroundImage Then
            old.Dispose()
        End If
        id_picture.Image = Nothing
        id_picture.Invalidate()

        ResetPanelLog()
        RestoreIdleStatus()
    End Sub

    ' ================================================================
    ' STATUS PANEL — show result form
    ' ================================================================
    Private Sub ShowStatusForm(frm As Form)
        notifFadeTimer.Stop()
        notifHoldTimer.Stop()

        ClearStatusPanel()

        Label3.Visible = False

        frm.TopLevel = False
        frm.FormBorderStyle = FormBorderStyle.None
        frm.Dock = DockStyle.Fill
        frm.MinimumSize = New Size(0, 0)
        frm.Size = panelStatus.ClientSize

        panelStatus.Controls.Add(frm)
        frm.Show()
        frm.Size = panelStatus.ClientSize

        notifOpacity = 0
        isFadingIn = True
        isFadingOut = False
        notifFadeTimer.Start()

        txtLRN.Focus()
    End Sub

    Private Sub RestoreIdleStatus()
        ClearStatusPanel()
        panelStatus.BackColor = Color.FromArgb(245, 196, 0)
        Label3.Visible = True
    End Sub

    Private Sub ClearStatusPanel()
        For Each ctrl As Control In panelStatus.Controls.OfType(Of Form).ToList()
            ctrl.Hide()
            panelStatus.Controls.Remove(ctrl)
            ctrl.Dispose()
        Next
    End Sub

    ' ================================================================
    ' APPLY ROUNDED REGION
    ' ================================================================
    Private Sub ApplyRoundedRegion(ctrl As Control, radius As Integer)
        Dim path As New GraphicsPath()
        Dim r As New Rectangle(0, 0, ctrl.Width, ctrl.Height)
        Dim d As Integer = radius * 2
        path.AddArc(r.Left, r.Top, d, d, 180, 90)
        path.AddArc(r.Right - d, r.Top, d, d, 270, 90)
        path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90)
        path.AddArc(r.Left, r.Bottom - d, d, d, 90, 90)
        path.CloseFigure()
        ctrl.Region = New Region(path)
        path.Dispose()
    End Sub

    ' ================================================================
    ' NOTIFICATION FADE TIMERS
    ' ================================================================
    Private Sub NotifFadeTick(sender As Object, e As EventArgs)
        If isFadingIn Then
            notifOpacity = Math.Min(255, notifOpacity + FADE_STEP)
            ApplyStatusOpacity(notifOpacity)
            If notifOpacity >= 255 Then
                isFadingIn = False
                notifFadeTimer.Stop()
                notifHoldTimer.Start()
            End If

        ElseIf isFadingOut Then
            notifOpacity = Math.Max(0, notifOpacity - FADE_STEP)
            ApplyStatusOpacity(notifOpacity)
            If notifOpacity <= 0 Then
                isFadingOut = False
                notifFadeTimer.Stop()
                ResetDisplayToDefault()
            End If
        End If
    End Sub

    Private Sub NotifHoldTick(sender As Object, e As EventArgs)
        notifHoldTimer.Stop()
        isFadingOut = True
        isFadingIn = False
        notifFadeTimer.Start()
    End Sub

    Private Sub ApplyStatusOpacity(opacity As Integer)
        panelStatus.Tag = opacity
        panelStatus.Invalidate(True)
        panelStatus.Update()
    End Sub

    ' ================================================================
    ' ROUNDED PANEL WITH BORDER — panelAnnouncement
    ' ================================================================
    Private Sub PaintRoundedPanelWithBorder(sender As Object, e As PaintEventArgs)
        Dim pnl As Panel = CType(sender, Panel)
        Dim radius As Integer = 16
        Dim g As Graphics = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias

        Dim rect As New Rectangle(1, 1, pnl.Width - 2, pnl.Height - 2)
        Dim d As Integer = radius * 2
        Dim path As New GraphicsPath()
        path.AddArc(rect.Left, rect.Top, d, d, 180, 90)
        path.AddArc(rect.Right - d, rect.Top, d, d, 270, 90)
        path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90)
        path.AddArc(rect.Left, rect.Bottom - d, d, d, 90, 90)
        path.CloseFigure()

        g.SetClip(path)
        Using br As New SolidBrush(Color.White)
            g.FillRectangle(br, rect)
        End Using
        g.ResetClip()

        Using pen As New Pen(ColorTranslator.FromHtml("#909090"), 2.0F)
            g.DrawPath(pen, path)
        End Using
        path.Dispose()
    End Sub

    ' ================================================================
    ' FIT LABEL TEXT
    ' ================================================================
    Private Sub FitLabelText(lbl As Label, fontFamily As FontFamily,
                              maxFontSize As Single, minFontSize As Single,
                              Optional maxHeightPx As Integer = 0)
        If String.IsNullOrEmpty(lbl.Text) Then Return
        If fontFamily Is Nothing Then Return

        lbl.AutoSize = False
        Dim labelWidth As Integer = lbl.Width
        Dim currentSize As Single = maxFontSize

        Using g As Graphics = lbl.CreateGraphics()
            Do While currentSize > minFontSize
                Dim testFont As New Font(fontFamily, currentSize, FontStyle.Bold)
                Dim oneLineSize As SizeF = g.MeasureString(lbl.Text, testFont)
                Dim oneLineH As Integer = CInt(Math.Ceiling(testFont.GetHeight())) + 4

                If oneLineSize.Width <= labelWidth Then
                    If maxHeightPx > 0 AndAlso oneLineH > maxHeightPx Then
                        testFont.Dispose()
                        currentSize -= 0.5F
                        Continue Do
                    End If
                    lbl.Font = testFont
                    lbl.Height = oneLineH
                    testFont.Dispose()
                    Return
                End If

                Dim wrappedSize As SizeF = g.MeasureString(lbl.Text, testFont, labelWidth)
                Dim wrappedH As Integer = CInt(Math.Ceiling(wrappedSize.Height)) + 4
                Dim threeLineMaxHeight As Single = (testFont.GetHeight() * 3) + 8

                If wrappedSize.Height <= threeLineMaxHeight Then
                    If maxHeightPx > 0 AndAlso wrappedH > maxHeightPx Then
                        testFont.Dispose()
                        currentSize -= 0.5F
                        Continue Do
                    End If
                    lbl.Font = testFont
                    lbl.Height = wrappedH
                    testFont.Dispose()
                    Return
                End If

                testFont.Dispose()
                currentSize -= 0.5F
            Loop

            Dim fallbackFont As New Font(fontFamily, minFontSize, FontStyle.Bold)
            Dim fallbackSize As SizeF = g.MeasureString(lbl.Text, fallbackFont, labelWidth)
            Dim fallbackH As Integer = CInt(Math.Ceiling(fallbackSize.Height)) + 4
            lbl.Font = fallbackFont
            lbl.Height = If(maxHeightPx > 0, Math.Min(fallbackH, maxHeightPx), fallbackH)
        End Using
    End Sub

    ' ================================================================
    ' RESPONSIVE LAYOUT
    ' ================================================================
    Private Sub Homepage_Resize(sender As Object, e As EventArgs) Handles MyBase.Resize
        If Me.WindowState <> FormWindowState.Minimized Then
            ApplyResponsiveLayout()
        End If
    End Sub

    Private Sub ApplyResponsiveLayout()
        Dim W As Integer = Me.ClientSize.Width
        Dim H As Integer = Me.ClientSize.Height
        If W < 10 OrElse H < 10 Then Return

        Dim scaleX As Double = W / BASE_WIDTH
        Dim scaleY As Double = H / BASE_HEIGHT
        Dim fontScale As Double = Math.Max(0.4, Math.Min(Math.Min(scaleX, scaleY), 2.0))

        Dim sx As Func(Of Integer, Integer) = Function(v) Math.Max(1, CInt(v * scaleX))
        Dim sy As Func(Of Integer, Integer) = Function(v) Math.Max(1, CInt(v * scaleY))
        Dim fs As Func(Of Single, Single) = Function(v) Math.Max(6.0F, CSng(v * fontScale))

        txtLRN.Location = New Point(-500, -500)
        txtLRN.Size = New Size(1, 1)

        lblAction.Visible = False

        Dim indSize As Integer = Math.Max(14, sx(20))
        pbIndicator.SetBounds(sx(546), sy(94), indSize, indSize)
        pbIndicator.BackColor = Color.Transparent

        Dim indPath As New GraphicsPath()
        indPath.AddEllipse(0, 0, pbIndicator.Width, pbIndicator.Height)
        pbIndicator.Region = New Region(indPath)
        indPath.Dispose()

        pbIndicator.BringToFront()
        pbIndicator.Invalidate()

        id_picture.SetBounds(sx(147), sy(99), sx(315), sy(315))
        ApplyCircularRegion(id_picture)
        id_picture.Invalidate()

        LayoutStudentInfoBlock()

        Dim pW As Integer = sx(150)
        Dim pH As Integer = sy(75)
        Dim pY As Integer = sy(677)

        panelTime.SetBounds(sx(45), pY, pW, pH)
        ApplyRoundedRegion(panelTime, 8)
        panelTime.Invalidate()
        PictureBox1.SetBounds(0, 0, sx(6), pH)
        Label1.SetBounds(sx(14), sy(6), sx(109), sy(19))
        Label1.Font = New Font(Label1.Font.FontFamily, fs(7.0F), FontStyle.Bold)
        lblTime.SetBounds(sx(9), sy(15), sx(138), sy(45))
        lblTime.Font = New Font("Consolas", fs(16.0F), FontStyle.Bold)
        lblAMPM.SetBounds(sx(13), sy(51), sx(109), sy(19))
        lblAMPM.Font = New Font(lblAMPM.Font.FontFamily, fs(7.0F), FontStyle.Bold)

        panelDate.SetBounds(sx(229), pY, pW, pH)
        ApplyRoundedRegion(panelDate, 8)
        panelDate.Invalidate()
        PictureBox2.SetBounds(0, 0, sx(6), pH)
        Label2.SetBounds(sx(12), sy(6), sx(135), sy(19))
        Label2.Font = New Font(Label2.Font.FontFamily, fs(7.0F), FontStyle.Bold)
        lblDay.SetBounds(sx(9), sy(15), sx(138), sy(45))
        lblDay.Font = New Font(lblDay.Font.FontFamily, fs(16.0F), FontStyle.Bold)
        lblDateToday.SetBounds(sx(12), sy(51), sx(135), sy(19))
        lblDateToday.Font = New Font(lblDateToday.Font.FontFamily, fs(7.0F), FontStyle.Bold)

        panelLog.SetBounds(sx(413), pY, pW, pH)
        ApplyRoundedRegion(panelLog, 8)
        panelLog.Invalidate()
        LogBox.SetBounds(0, 0, sx(6), pH)
        lblTimeLogs.SetBounds(sx(9), sy(6), sx(135), sy(19))
        lblTimeLogs.Font = New Font(lblTimeLogs.Font.FontFamily, fs(7.0F), FontStyle.Bold)
        lblTimeIn.SetBounds(sx(9), sy(15), sx(138), sy(45))
        lblTimeIn.Font = New Font("Consolas", fs(16.0F), FontStyle.Bold)
        lblStatus.SetBounds(sx(9), sy(51), sx(135), sy(19))
        lblStatus.Font = New Font(lblStatus.Font.FontFamily, fs(7.0F), FontStyle.Bold)

        panelStatus.SetBounds(sx(187), sy(620), sx(235), sy(33))
        ApplyRoundedRegion(panelStatus, 8)
        panelStatus.Invalidate()

        Label3.SetBounds(sx(11), sy(4), sx(214), sy(25))
        Label3.Font = New Font(Label3.Font.FontFamily, fs(12.0F), FontStyle.Bold)

        PictureBox3.SetBounds(0, 0, W, sy(64))
        PictureBox3.BringToFront()

        For Each ctrl As Control In panelStatus.Controls.OfType(Of Form)
            ctrl.Size = panelStatus.ClientSize
        Next

        PictureBox5.SetBounds(sx(32), sy(789), sx(6), sy(20))
        PictureBox4.SetBounds(sx(32), sy(940), sx(6), sy(20))

        Label6.Font = New Font(Label6.Font.FontFamily, fs(12.0F), FontStyle.Bold)
        Label6.SetBounds(sx(40), sy(789), sx(531), sy(20))

        lblprev_logs.Font = New Font(lblprev_logs.Font.FontFamily, fs(12.0F), FontStyle.Bold)
        lblprev_logs.SetBounds(sx(40), sy(940), sx(531), sy(20))

        Dim annW As Integer = sx(544)
        Dim annH As Integer = sy(106)
        panelAnnouncement.SetBounds(sx(32), sy(815), annW, annH)
        panelAnnouncement.Invalidate()

        If announcementForm IsNot Nothing AndAlso Not announcementForm.IsDisposed Then
            Dim fW As Integer = annW - ANN_INSET * 2
            Dim fH As Integer = annH - ANN_INSET * 2
            announcementForm.SetBounds(ANN_INSET, ANN_INSET, fW, fH)
            ApplyRoundedRegion(announcementForm, ANN_RADIUS)
            announcementForm.ApplyResponsiveLayout(fW, fH)
        End If

        right_arrow.SetBounds(sx(34), sy(996), sx(30), sy(30))
        right_arrow.BringToFront()

        prev_student1.SetBounds(sx(75), sy(971), sx(80), sy(80))
        ApplyRoundedRegionToPictureBox(prev_student1)
        prev_student1.Invalidate()

        prev_student2.SetBounds(sx(179), sy(971), sx(80), sy(80))
        ApplyRoundedRegionToPictureBox(prev_student2)
        prev_student2.Invalidate()

        prev_student3.SetBounds(sx(283), sy(971), sx(80), sy(80))
        ApplyRoundedRegionToPictureBox(prev_student3)
        prev_student3.Invalidate()

        prev_student4.SetBounds(sx(387), sy(971), sx(80), sy(80))
        ApplyRoundedRegionToPictureBox(prev_student4)
        prev_student4.Invalidate()

        prev_student5.SetBounds(sx(491), sy(971), sx(80), sy(80))
        ApplyRoundedRegionToPictureBox(prev_student5)
        prev_student5.Invalidate()

        ' Re-center IP overlay if it's currently visible
        Dim ipOverlay As Label = TryCast(
            Me.Controls.Find("lblIPOverlay", False).FirstOrDefault(), Label)
        If ipOverlay IsNot Nothing Then
            ipOverlay.Location = New Point(
                (Me.ClientSize.Width - ipOverlay.Width) \ 2,
                (Me.ClientSize.Height - ipOverlay.Height) \ 2)
            ipOverlay.BringToFront()
        End If
    End Sub

End Class