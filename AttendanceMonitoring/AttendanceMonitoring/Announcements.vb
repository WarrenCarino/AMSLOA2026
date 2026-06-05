Imports System.Data

Public Class Announcements

    ' ================================================================
    ' BASE DIMENSIONS — match Designer: ClientSize = 544 × 106
    ' ================================================================
    Private Const BASE_WIDTH As Integer = 544
    Private Const BASE_HEIGHT As Integer = 106

    ' ================================================================
    ' ANNOUNCEMENT DATA HOLDER
    ' ================================================================
    Private Class AnnouncementItem
        Public Property Title As String
        Public Property Description As String
        Public Property DateStamp As String
    End Class

    Private announcements As New List(Of AnnouncementItem)()
    Private currentIndex As Integer = 0

    ' ================================================================
    ' ROTATE TIMER — switches announcement every 5 seconds
    ' ================================================================
    Private rotateTimer As New System.Windows.Forms.Timer()
    Private Const ROTATE_INTERVAL_MS As Integer = 5000

    ' ================================================================
    ' FADE TIMER
    ' Me.Opacity has no effect on embedded non-top-level forms.
    ' Fade works by animating the alpha of each label's ForeColor.
    ' ================================================================
    Private fadeTimer As New System.Windows.Forms.Timer()
    Private fadeAlpha As Integer = 255
    Private isFadingOut As Boolean = False
    Private Const FADE_STEP As Integer = 20
    Private Const FADE_INTERVAL_MS As Integer = 20

    ' ================================================================
    ' FORM LOAD
    ' ================================================================
    Private Sub Announcements_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.DoubleBuffered = True

        rotateTimer.Interval = ROTATE_INTERVAL_MS
        AddHandler rotateTimer.Tick, AddressOf RotateTick

        fadeTimer.Interval = FADE_INTERVAL_MS
        AddHandler fadeTimer.Tick, AddressOf FadeTick
    End Sub

    ' ================================================================
    ' LOAD ANNOUNCEMENTS FROM DB
    ' ================================================================
    Public Sub LoadAnnouncements()
        announcements.Clear()
        rotateTimer.Stop()
        fadeTimer.Stop()

        Try
            Dim dt As DataTable = GetAnnouncements()

            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                For Each row As DataRow In dt.Rows
                    Dim item As New AnnouncementItem()
                    item.Title = row("TITLE").ToString()
                    item.Description = row("DESCRIPTION").ToString()

                    Dim parsedDate As DateTime
                    If DateTime.TryParse(row("ANNOUNCEMENT_DATE").ToString(), parsedDate) Then
                        item.DateStamp = parsedDate.ToString("MMMM d, yyyy")
                    Else
                        item.DateStamp = row("ANNOUNCEMENT_DATE").ToString()
                    End If

                    announcements.Add(item)
                Next
            End If
        Catch ex As Exception
            ' Fall through to placeholder
        End Try

        If announcements.Count = 0 Then
            Dim placeholder As New AnnouncementItem()
            placeholder.Title = "No Announcements"
            placeholder.Description = "There are currently no announcements to display."
            placeholder.DateStamp = DateTime.Now.ToString("MMMM d, yyyy")
            announcements.Add(placeholder)
        End If

        currentIndex = 0
        DisplayCurrent()

        If announcements.Count > 1 Then
            rotateTimer.Start()
        End If
    End Sub

    ' ================================================================
    ' DISPLAY CURRENT ANNOUNCEMENT
    ' ================================================================
    Private Sub DisplayCurrent()
        If announcements.Count = 0 Then Return

        Dim item As AnnouncementItem = announcements(currentIndex)
        lblTitle.Text = item.Title
        lblDescription.Text = item.Description
        lblDate.Text = item.DateStamp

        fadeAlpha = 255
        ApplyFadeAlpha(255)
    End Sub

    ' ================================================================
    ' APPLY ALPHA TO ALL LABELS (fade effect)
    ' ================================================================
    Private Sub ApplyFadeAlpha(alpha As Integer)
        alpha = Math.Max(0, Math.Min(255, alpha))
        lblTitle.ForeColor = Color.FromArgb(alpha, 30, 30, 30)
        lblDescription.ForeColor = Color.FromArgb(alpha, 50, 50, 50)
        lblDate.ForeColor = Color.FromArgb(alpha, 85, 85, 85)
        PictureBox5.Invalidate()
    End Sub

    ' ================================================================
    ' ROTATE TIMER TICK
    ' ================================================================
    Private Sub RotateTick(sender As Object, e As EventArgs)
        rotateTimer.Stop()
        isFadingOut = True
        fadeAlpha = 255
        fadeTimer.Start()
    End Sub

    ' ================================================================
    ' FADE TIMER TICK
    ' ================================================================
    Private Sub FadeTick(sender As Object, e As EventArgs)
        If isFadingOut Then
            fadeAlpha -= FADE_STEP
            If fadeAlpha <= 0 Then
                fadeAlpha = 0
                ApplyFadeAlpha(0)
                fadeTimer.Stop()
                isFadingOut = False
                currentIndex = (currentIndex + 1) Mod announcements.Count
                DisplayCurrent()
                fadeAlpha = 0
                ApplyFadeAlpha(0)
                fadeTimer.Start()
            Else
                ApplyFadeAlpha(fadeAlpha)
            End If
        Else
            fadeAlpha += FADE_STEP
            If fadeAlpha >= 255 Then
                fadeAlpha = 255
                ApplyFadeAlpha(255)
                fadeTimer.Stop()
                rotateTimer.Start()
            Else
                ApplyFadeAlpha(fadeAlpha)
            End If
        End If
    End Sub

    ' ================================================================
    ' RESPONSIVE LAYOUT
    '
    ' Designer baseline (544×106):
    '   PictureBox5  — icon:        Location(12,9)   Size(23,23)
    '   lblTitle     — title:       Location(41,9)   Size(347,23)
    '   lblDate      — date:        Location(394,10) Size(138,23)
    '   lblDescription — body:      Location(12,37)  Size(520,61)
    '
    ' Row 1 (Y≈9):  [icon 23×23] [title ──────────────] [date right-aligned]
    ' Row 2 (Y≈37): [description spanning full width, height fills to bottom]
    ' ================================================================
    Public Sub ApplyResponsiveLayout(panelWidth As Integer, panelHeight As Integer)
        If panelWidth < 10 OrElse panelHeight < 10 Then Return

        Dim scaleX As Double = panelWidth / BASE_WIDTH
        Dim scaleY As Double = panelHeight / BASE_HEIGHT
        Dim fontScale As Double = Math.Max(0.4, Math.Min(Math.Min(scaleX, scaleY), 2.0))

        Dim sx As Func(Of Integer, Integer) = Function(v) Math.Max(1, CInt(v * scaleX))
        Dim sy As Func(Of Integer, Integer) = Function(v) Math.Max(1, CInt(v * scaleY))
        Dim fs As Func(Of Single, Single) = Function(v) Math.Max(6.0F, CSng(v * fontScale))

        ' ── Row 1: icon + title + date — Designer Y=9 ─────────────
        Dim row1Y As Integer = sy(9)
        Dim iconSize As Integer = sy(23)

        ' PictureBox5 (icon) — Designer: Location(12,9) Size(23,23)
        PictureBox5.SetBounds(sx(12), row1Y, iconSize, iconSize)

        ' lblTitle — Designer: Location(41,9) Size(347,23)
        lblTitle.Font = New Font("Segoe UI", fs(12.0F), FontStyle.Bold)
        lblTitle.SetBounds(sx(41), row1Y, sx(347), sy(23))
        lblTitle.TextAlign = ContentAlignment.MiddleLeft

        ' lblDate — Designer: Location(394,10) Size(138,23)
        lblDate.Font = New Font("Segoe UI Semibold", fs(10.0F), FontStyle.Bold)
        lblDate.SetBounds(sx(394), sy(10), sx(138), sy(23))
        lblDate.TextAlign = ContentAlignment.MiddleRight

        ' ── Row 2: description — Designer: Location(12,37) Size(520,61)
        lblDescription.Font = New Font("Segoe UI Semibold", fs(10.0F), FontStyle.Bold)
        lblDescription.AutoSize = False
        lblDescription.SetBounds(sx(12), sy(37), sx(520), sy(61))
    End Sub

End Class