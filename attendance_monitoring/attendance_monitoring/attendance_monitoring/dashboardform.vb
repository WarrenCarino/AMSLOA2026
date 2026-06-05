Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Windows.Forms
Imports System.Data
Imports System.IO
Imports System.Text

Public Class dashboardform
    Inherits Form

    Private mainScroll As Panel
    Private contentPanel As Panel

    Private ReadOnly clrBlue As Color = Color.FromArgb(23, 99, 207)
    Private ReadOnly clrBg As Color = Color.FromArgb(244, 244, 244)
    Private ReadOnly clrCard As Color = Color.White
    Private ReadOnly clrGreen As Color = Color.FromArgb(34, 197, 94)
    Private ReadOnly clrRed As Color = Color.FromArgb(239, 68, 68)
    Private ReadOnly clrOrange As Color = Color.FromArgb(249, 115, 22)
    Private ReadOnly clrPurple As Color = Color.FromArgb(139, 92, 246)
    Private ReadOnly clrText As Color = Color.FromArgb(30, 41, 59)
    Private ReadOnly clrMuted As Color = Color.FromArgb(100, 116, 139)
    Private ReadOnly clrBorder As Color = Color.FromArgb(226, 232, 240)

    Private _totalStudents As Integer = 0
    Private _presentToday As Integer = 0
    Private _activeSubscriptions As Integer = 0
    Private _smsSentToday As Integer = 0
    Private _barValues As Integer() = {0, 0, 0, 0, 0}
    Private ReadOnly barDays As String() = {"Mon", "Tue", "Wed", "Thu", "Fri"}
    Private _announcements As DataTable = Nothing
    Private _strandData As New List(Of (strand As String, present As Integer, total As Integer))

    Private _autoRefreshTimer As System.Windows.Forms.Timer
    Private _lastAttendanceCount As Integer = -1
    Private _lastSmsCount As Integer = -1
    Private _isRefreshing As Boolean = False

    Public Sub New()
        Me.DoubleBuffered = True
        Me.BackColor = clrBg
        BuildUI()
    End Sub

    ' ══════════════════════════════════════════════════════════════════
    '  DATA LOADING
    ' ══════════════════════════════════════════════════════════════════
    Private Sub LoadDashboardData()
        Dim today As String = DateTime.Now.ToString("yyyy-MM-dd")

        Dim scalarTS = FetchScalar("SELECT COUNT(*) FROM student_table")
        _totalStudents = If(scalarTS IsNot Nothing AndAlso scalarTS IsNot DBNull.Value,
                            Convert.ToInt32(scalarTS), 0)

        Dim scalarP = FetchScalar(
            "SELECT COUNT(*) FROM attendance_table WHERE ATTENDANCE_DATE = @d",
            New Dictionary(Of String, Object) From {{"@d", today}})
        _presentToday = If(scalarP IsNot Nothing AndAlso scalarP IsNot DBNull.Value,
                           Convert.ToInt32(scalarP), 0)

        ' COUNT all SMS sent today: STATUS 1 (time-in SMS), 2 (time-out SMS), 3 (both sent)
        ' STATUS = 3 counts as 2 SMS (one for time-in, one for time-out)
        Dim scalarSMS = FetchScalar(
            "SELECT SUM(CASE WHEN STATUS = 1 THEN 1 " &
            "               WHEN STATUS = 2 THEN 1 " &
            "               WHEN STATUS = 3 THEN 2 " &
            "               ELSE 0 END) " &
            "FROM attendance_table WHERE ATTENDANCE_DATE = @d",
            New Dictionary(Of String, Object) From {{"@d", today}})
        _smsSentToday = If(scalarSMS IsNot Nothing AndAlso scalarSMS IsNot DBNull.Value,
                           Convert.ToInt32(scalarSMS), 0)

        Dim scalarSub = FetchScalar(
            "SELECT COUNT(*) FROM subscription_table WHERE SUBSCRIPTION_EXPIRY >= @d",
            New Dictionary(Of String, Object) From {{"@d", today}})
        _activeSubscriptions = If(scalarSub IsNot Nothing AndAlso scalarSub IsNot DBNull.Value,
                                  Convert.ToInt32(scalarSub), 0)

        Dim dow As Integer = CInt(DateTime.Today.DayOfWeek)
        Dim daysFromMon As Integer = If(dow = 0, 6, dow - 1)
        Dim monday As DateTime = DateTime.Today.AddDays(-daysFromMon)

        For i As Integer = 0 To 4
            Dim dayDate As String = monday.AddDays(i).ToString("yyyy-MM-dd")
            Dim scalarDay = FetchScalar(
                "SELECT COUNT(*) FROM attendance_table WHERE ATTENDANCE_DATE = @d",
                New Dictionary(Of String, Object) From {{"@d", dayDate}})
            _barValues(i) = If(scalarDay IsNot Nothing AndAlso scalarDay IsNot DBNull.Value,
                               Convert.ToInt32(scalarDay), 0)
        Next

        _announcements = FetchData(
            "SELECT TITLE, DESCRIPTION, ANNOUNCEMENT_DATE, STATUS " &
            "FROM announcement_table " &
            "ORDER BY ANNOUNCEMENT_DATE DESC LIMIT 3")

        LoadStrandData(today)
    End Sub

    Private Sub LoadStrandData(today As String)
        _strandData.Clear()

        Dim dtGroups As DataTable = FetchData(
        "SELECT YEAR_LEVEL, STRAND, COUNT(*) AS total " &
        "FROM student_table " &
        "GROUP BY YEAR_LEVEL, STRAND " &
        "ORDER BY YEAR_LEVEL, STRAND")

        If dtGroups Is Nothing Then Return

        For Each sRow As DataRow In dtGroups.Rows
            Dim rawStrand As String = If(IsDBNull(sRow("STRAND")), "", sRow("STRAND").ToString().Trim())
            Dim rawYear As String = If(IsDBNull(sRow("YEAR_LEVEL")), "", sRow("YEAR_LEVEL").ToString().Trim())
            Dim totalCount As Integer = Convert.ToInt32(sRow("total"))

            Dim yl As Integer = 0
            Integer.TryParse(rawYear, yl)
            Dim gradeLabel As String
            If yl = 0 Then
                gradeLabel = "Kinder"
            Else
                gradeLabel = "Gr." & yl
            End If

            Dim displayName As String
            If rawStrand <> "" Then
                displayName = gradeLabel & " · " & rawStrand
            Else
                displayName = gradeLabel
            End If

            Dim scalarPresent = FetchScalar(
            "SELECT COUNT(*) FROM attendance_table a " &
            "INNER JOIN student_table s ON a.LRN = s.LRN " &
            "WHERE DATE(a.ATTENDANCE_DATE) = @d " &
            "AND s.YEAR_LEVEL = @yr " &
            "AND (s.STRAND = @strand OR (@strand = '' AND (s.STRAND IS NULL OR s.STRAND = '')))",
            New Dictionary(Of String, Object) From {
                {"@d", today},
                {"@yr", rawYear},
                {"@strand", rawStrand}
            })

            Dim presentCount As Integer = If(scalarPresent IsNot Nothing AndAlso scalarPresent IsNot DBNull.Value,
                                         Convert.ToInt32(scalarPresent), 0)

            _strandData.Add((displayName, presentCount, totalCount))
        Next
    End Sub

    ' ══════════════════════════════════════════════════════════════════
    '  AUTO-REFRESH
    ' ══════════════════════════════════════════════════════════════════
    Private Sub StartAutoRefresh()
        _autoRefreshTimer = New System.Windows.Forms.Timer()
        _autoRefreshTimer.Interval = 5000
        AddHandler _autoRefreshTimer.Tick, AddressOf AutoRefresh_Tick
        _autoRefreshTimer.Start()
    End Sub

    Private Sub AutoRefresh_Tick(sender As Object, e As EventArgs)
        If _isRefreshing Then Return
        _isRefreshing = True

        Try
            Dim today As String = DateTime.Now.ToString("yyyy-MM-dd")
            Dim currentAttendance As Integer = 0
            Dim currentSms As Integer = 0

            Dim scalarA = FetchScalar(
                "SELECT COUNT(*) FROM attendance_table WHERE ATTENDANCE_DATE = @d",
                New Dictionary(Of String, Object) From {{"@d", today}})
            currentAttendance = If(scalarA IsNot Nothing AndAlso scalarA IsNot DBNull.Value,
                                   Convert.ToInt32(scalarA), 0)

            ' COUNT all SMS sent today: STATUS 1 (time-in SMS), 2 (time-out SMS), 3 (both sent)
            ' STATUS = 3 counts as 2 SMS (one for time-in, one for time-out)
            Dim scalarS = FetchScalar(
                "SELECT SUM(CASE WHEN STATUS = 1 THEN 1 " &
                "               WHEN STATUS = 2 THEN 1 " &
                "               WHEN STATUS = 3 THEN 2 " &
                "               ELSE 0 END) " &
                "FROM attendance_table WHERE ATTENDANCE_DATE = @d",
                New Dictionary(Of String, Object) From {{"@d", today}})
            currentSms = If(scalarS IsNot Nothing AndAlso scalarS IsNot DBNull.Value,
                            Convert.ToInt32(scalarS), 0)

            If currentAttendance <> _lastAttendanceCount OrElse currentSms <> _lastSmsCount Then
                _lastAttendanceCount = currentAttendance
                _lastSmsCount = currentSms
                LoadDashboardData()
                LayoutContent()
                PulseLiveIndicator()
            End If

        Catch ex As Exception
            Debug.WriteLine("AutoRefresh error: " & ex.Message)
        Finally
            _isRefreshing = False
        End Try
    End Sub

    Private Sub PulseLiveIndicator()
        Dim matches = contentPanel.Controls.Find("liveDot", True)
        If matches Is Nothing OrElse matches.Length = 0 Then Return

        Dim dot As Label = TryCast(matches(0), Label)
        If dot Is Nothing Then Return

        dot.ForeColor = Color.White

        Dim flashTimer As New System.Windows.Forms.Timer()
        flashTimer.Interval = 500
        AddHandler flashTimer.Tick, Sub(s, ev)
                                        dot.ForeColor = clrGreen
                                        flashTimer.Stop()
                                        flashTimer.Dispose()
                                    End Sub
        flashTimer.Start()
    End Sub

    Protected Overrides Sub OnFormClosed(e As FormClosedEventArgs)
        If _autoRefreshTimer IsNot Nothing Then
            _autoRefreshTimer.Stop()
            _autoRefreshTimer.Dispose()
            _autoRefreshTimer = Nothing
        End If
        MyBase.OnFormClosed(e)
    End Sub

    ' ══════════════════════════════════════════════════════════════════
    '  BUILD UI SHELL
    ' ══════════════════════════════════════════════════════════════════
    Private Sub BuildUI()
        mainScroll = New Panel()
        mainScroll.Dock = DockStyle.Fill
        mainScroll.AutoScroll = True
        mainScroll.BackColor = clrBg
        Me.Controls.Add(mainScroll)

        contentPanel = New Panel()
        contentPanel.BackColor = clrBg
        contentPanel.AutoSize = False
        mainScroll.Controls.Add(contentPanel)

        AddHandler mainScroll.Resize, AddressOf OnScrollResize
        AddHandler Me.Load, AddressOf DashboardForm_Load
    End Sub

    Private Sub DashboardForm_Load(sender As Object, e As EventArgs)
        LoadDashboardData()
        LayoutContent()
        StartAutoRefresh()
    End Sub

    Private Sub OnScrollResize(sender As Object, e As EventArgs)
        LayoutContent()
    End Sub

    Private Sub LayoutContent()
        Dim W As Integer = mainScroll.ClientSize.Width
        If W < 10 Then Return

        contentPanel.Controls.Clear()

        Dim pad As Integer = 14
        Dim gap As Integer = 10
        Dim curY As Integer = pad

        curY = BuildHeader(pad, curY, W) + gap
        curY = BuildStatCards(pad, curY, W, gap) + gap
        curY = BuildChartsRow(pad, curY, W, gap) + gap
        curY = BuildBottomRow(pad, curY, W, gap) + pad

        contentPanel.Width = W
        contentPanel.Height = curY
    End Sub

    ' ══════════════════════════════════════════════════════════════════
    '  HEADER  — dynamic greeting from General.LoggedInUsername
    ' ══════════════════════════════════════════════════════════════════
    Private Function BuildHeader(pad As Integer, y As Integer, W As Integer) As Integer
        ' ── Title ─────────────────────────────────────────────────────
        Dim lbl As New Label()
        lbl.Text = "Dashboard"
        lbl.Font = New Font("Segoe UI", 15, FontStyle.Bold)
        lbl.ForeColor = clrText
        lbl.AutoSize = True
        lbl.Location = New Point(pad, y)
        contentPanel.Controls.Add(lbl)

        ' ── Dynamic greeting ──────────────────────────────────────────
        Dim hour As Integer = DateTime.Now.Hour
        Dim greeting As String
        If hour < 12 Then
            greeting = "Good morning"
        ElseIf hour < 18 Then
            greeting = "Good afternoon"
        Else
            greeting = "Good evening"
        End If

        Dim displayName As String = General.LoggedInUsername
        If String.IsNullOrWhiteSpace(displayName) Then displayName = "Admin"

        Dim sub_ As New Label()
        sub_.Text = greeting & ", " & displayName & " — here's your overview for today."
        sub_.Font = New Font("Segoe UI", 8.5F)
        sub_.ForeColor = clrMuted
        sub_.AutoSize = True
        sub_.Location = New Point(pad, y + 24)
        contentPanel.Controls.Add(sub_)

        ' ── Live indicator ────────────────────────────────────────────
        Dim liveDot As New Label()
        liveDot.Name = "liveDot"
        liveDot.Text = "● LIVE"
        liveDot.Font = New Font("Segoe UI", 7.5F, FontStyle.Bold)
        liveDot.ForeColor = clrGreen
        liveDot.AutoSize = True
        liveDot.Location = New Point(pad, y + 40)
        contentPanel.Controls.Add(liveDot)

        ' ── Date/time chip ────────────────────────────────────────────
        Dim dateLbl As New Label()
        dateLbl.Text = DateTime.Now.ToString("dddd, MMMM d, yyyy")
        dateLbl.Font = New Font("Segoe UI", 8.0F)
        dateLbl.ForeColor = clrMuted
        dateLbl.AutoSize = True
        dateLbl.Location = New Point(pad + 56, y + 42)
        contentPanel.Controls.Add(dateLbl)

        ' ── Buttons ───────────────────────────────────────────────────
        Dim btnW As Integer = 90
        Dim btnH As Integer = 28

        Dim btnEx As New Button()
        btnEx.Text = "Export"
        btnEx.Font = New Font("Segoe UI", 8.5F)
        btnEx.ForeColor = clrText
        btnEx.BackColor = Color.White
        btnEx.FlatStyle = FlatStyle.Flat
        btnEx.FlatAppearance.BorderColor = clrBorder
        btnEx.FlatAppearance.BorderSize = 1
        btnEx.Size = New Size(btnW, btnH)
        btnEx.Location = New Point(W - pad - btnW - 6 - btnW, y + 6)
        btnEx.Cursor = Cursors.Hand
        contentPanel.Controls.Add(btnEx)
        AddHandler btnEx.Click, AddressOf ExportDashboard_Click

        Dim btnRef As New Button()
        btnRef.Text = "Refresh"
        btnRef.Font = New Font("Segoe UI", 8.5F, FontStyle.Bold)
        btnRef.ForeColor = Color.White
        btnRef.BackColor = clrBlue
        btnRef.FlatStyle = FlatStyle.Flat
        btnRef.FlatAppearance.BorderSize = 0
        btnRef.Size = New Size(btnW, btnH)
        btnRef.Location = New Point(W - pad - btnW, y + 6)
        btnRef.Cursor = Cursors.Hand
        contentPanel.Controls.Add(btnRef)
        AddHandler btnRef.Click, Sub(s, ev)
                                     LoadDashboardData()
                                     LayoutContent()
                                 End Sub

        Return y + 58
    End Function

    ' ══════════════════════════════════════════════════════════════════
    '  EXPORT — saves a CSV summary of today's dashboard to Desktop
    ' ══════════════════════════════════════════════════════════════════
    Private Sub ExportDashboard_Click(sender As Object, e As EventArgs)
        Try
            Dim today As String = DateTime.Now.ToString("yyyy-MM-dd")
            Dim fileName As String = "Dashboard_Export_" & today & ".csv"

            Using dlg As New SaveFileDialog()
                dlg.Title = "Export Dashboard Summary"
                dlg.Filter = "CSV File (*.csv)|*.csv"
                dlg.FileName = fileName
                dlg.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop)

                If dlg.ShowDialog() <> DialogResult.OK Then Return

                Dim sb As New StringBuilder()

                ' ── Summary section ───────────────────────────────────
                sb.AppendLine("DASHBOARD EXPORT")
                sb.AppendLine("Generated," & DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"))
                sb.AppendLine("Exported By," & General.LoggedInUsername)
                sb.AppendLine()

                sb.AppendLine("SUMMARY")
                sb.AppendLine("Metric,Value")
                sb.AppendLine("Total Students," & _totalStudents)
                sb.AppendLine("Attendance Today," & _presentToday)
                sb.AppendLine("SMS Sent Today," & _smsSentToday)
                sb.AppendLine("Active Subscriptions," & _activeSubscriptions)
                sb.AppendLine()

                ' ── Weekly bar values ─────────────────────────────────
                sb.AppendLine("WEEKLY ATTENDANCE (This Week)")
                sb.AppendLine("Day,Count")
                For i As Integer = 0 To 4
                    sb.AppendLine(barDays(i) & "," & _barValues(i))
                Next
                sb.AppendLine()

                ' ── Strand breakdown ──────────────────────────────────
                sb.AppendLine("ATTENDANCE BY STRAND / GRADE")
                sb.AppendLine("Group,Present,Total,Percentage")
                For Each entry In _strandData
                    Dim pct As Integer = If(entry.total > 0, CInt(entry.present / CDbl(entry.total) * 100), 0)
                    sb.AppendLine($"{entry.strand},{entry.present},{entry.total},{pct}%")
                Next
                sb.AppendLine()

                ' ── Today's attendance log ────────────────────────────
                sb.AppendLine("TODAY'S ATTENDANCE LOG")
                sb.AppendLine("Student Name,Year Level,Strand,Time In,Time Out,Date,SMS Status")

                Dim sqlLog As String =
                    "SELECT s.STUDENT_NAME, s.YEAR_LEVEL, s.STRAND, " &
                    "       a.TIME_IN, a.TIME_OUT, a.ATTENDANCE_DATE, a.STATUS " &
                    "FROM attendance_table a " &
                    "INNER JOIN student_table s ON a.LRN = s.LRN " &
                    "WHERE DATE(a.ATTENDANCE_DATE) = @d " &
                    "ORDER BY a.ATTENDANCE_ID DESC"

                Dim dt As DataTable = FetchData(sqlLog,
                    New Dictionary(Of String, Object) From {{"@d", today}})

                If dt IsNot Nothing Then
                    For Each dr As DataRow In dt.Rows
                        Dim name As String = If(IsDBNull(dr("STUDENT_NAME")), "", dr("STUDENT_NAME").ToString())
                        Dim yr As String = If(IsDBNull(dr("YEAR_LEVEL")), "", dr("YEAR_LEVEL").ToString())
                        Dim st As String = If(IsDBNull(dr("STRAND")), "", dr("STRAND").ToString())
                        Dim ti As String = If(IsDBNull(dr("TIME_IN")), "", dr("TIME_IN").ToString())
                        Dim tOut As String = If(IsDBNull(dr("TIME_OUT")), "", dr("TIME_OUT").ToString())
                        Dim dt2 As String = If(IsDBNull(dr("ATTENDANCE_DATE")), "", dr("ATTENDANCE_DATE").ToString())
                        Dim statusVal As Integer = If(IsDBNull(dr("STATUS")), 0, Convert.ToInt32(dr("STATUS")))

                        Dim smsStatus As String
                        Select Case statusVal
                            Case 0 : smsStatus = "No SMS"
                            Case 1 : smsStatus = "Time-In SMS Sent"
                            Case 2 : smsStatus = "Time-Out SMS Sent"
                            Case 3 : smsStatus = "Both SMS Sent"
                            Case Else : smsStatus = statusVal.ToString()
                        End Select

                        ' Wrap in quotes in case names contain commas
                        sb.AppendLine($"""{name}"",{yr},{st},{ti},{tOut},{dt2},{smsStatus}")
                    Next
                End If

                File.WriteAllText(dlg.FileName, sb.ToString(), Encoding.UTF8)
                MessageBox.Show("Dashboard exported successfully!" & Environment.NewLine & dlg.FileName,
                                "Export Complete", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End Using

        Catch ex As Exception
            MessageBox.Show("Export failed: " & ex.Message, "Export Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ══════════════════════════════════════════════════════════════════
    '  STAT CARDS
    ' ══════════════════════════════════════════════════════════════════
    Private Function BuildStatCards(pad As Integer, y As Integer, W As Integer, gap As Integer) As Integer
        Dim innerW As Integer = W - pad * 2
        Dim cardW As Integer = CInt((innerW - gap * 3) / 4)
        Dim cardH As Integer = 88
        Dim iconSize As Integer = 36

        Dim recordsText As String = If(_presentToday > 0,
            _presentToday.ToString() & " scanned today", "No scans today")

        Dim smsText As String = If(_smsSentToday > 0,
            _smsSentToday.ToString() & " sent", "No SMS sent today")
        Dim smsSubColor As Color = If(_smsSentToday > 0, clrGreen, clrOrange)

        Dim cards() As (title As String, value As String, sub_ As String,
                        subColor As Color, iconBg As Color, symbol As String) = {
            ("TOTAL STUDENTS", _totalStudents.ToString(), "All enrolled students", clrGreen, clrBlue, "👥"),
            ("ATTENDANCE TODAY", _presentToday.ToString(), recordsText, clrGreen, clrGreen, "✓"),
            ("SMS SENT TODAY", _smsSentToday.ToString(), smsText, smsSubColor, clrOrange, "✉"),
            ("ACTIVE SUBSCRIPTIONS", _activeSubscriptions.ToString(), $"{_activeSubscriptions} active", clrGreen, clrPurple, "🗒")
        }

        For i As Integer = 0 To 3
            Dim x As Integer = pad + i * (cardW + gap)
            Dim c = cards(i)
            Dim card As Panel = MakeRoundCard(x, y, cardW, cardH)

            Dim t As New Label()
            t.Text = c.title
            t.Font = New Font("Segoe UI", 6.5F, FontStyle.Bold)
            t.ForeColor = clrMuted
            t.AutoSize = False
            t.Size = New Size(cardW - iconSize - 20, 16)
            t.Location = New Point(10, 10)
            t.TextAlign = ContentAlignment.MiddleLeft
            card.Controls.Add(t)

            Dim v As New Label()
            v.Text = c.value
            v.Font = New Font("Segoe UI", 20, FontStyle.Bold)
            v.ForeColor = clrText
            v.AutoSize = True
            v.Location = New Point(10, 24)
            card.Controls.Add(v)

            Dim s As New Label()
            s.Text = c.sub_
            s.Font = New Font("Segoe UI", 7.5F)
            s.ForeColor = c.subColor
            s.AutoSize = False
            s.Size = New Size(cardW - 14, 16)
            s.Location = New Point(10, cardH - 22)
            s.TextAlign = ContentAlignment.MiddleLeft
            card.Controls.Add(s)

            Dim iconX As Integer = cardW - iconSize - 8
            Dim pb As New Panel()
            pb.Size = New Size(iconSize, iconSize)
            pb.Location = New Point(iconX, 10)
            pb.BackColor = c.iconBg
            AddRoundCorners(pb, 10)
            card.Controls.Add(pb)
            pb.BringToFront()

            Dim iconLbl As New Label()
            iconLbl.Text = c.symbol
            iconLbl.Font = New Font("Segoe UI", 12)
            iconLbl.ForeColor = Color.White
            iconLbl.TextAlign = ContentAlignment.MiddleCenter
            iconLbl.Dock = DockStyle.Fill
            iconLbl.BackColor = Color.Transparent
            pb.Controls.Add(iconLbl)

            contentPanel.Controls.Add(card)
        Next

        Return y + cardH
    End Function

    ' ══════════════════════════════════════════════════════════════════
    '  CHARTS ROW
    ' ══════════════════════════════════════════════════════════════════
    Private Function BuildChartsRow(pad As Integer, y As Integer, W As Integer, gap As Integer) As Integer
        Dim innerW As Integer = W - pad * 2
        Dim leftW As Integer = CInt(innerW * 0.6)
        Dim rightW As Integer = innerW - leftW - gap
        Dim rowH As Integer = 210

        ' ── Left — weekly bar chart ───────────────────────────────────
        Dim leftCard As Panel = MakeRoundCard(pad, y, leftW, rowH)
        AddHandler leftCard.Paint, AddressOf WeeklyChart_Paint

        Dim wTitle As New Label()
        wTitle.Text = "Weekly Attendance"
        wTitle.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        wTitle.ForeColor = clrText
        wTitle.AutoSize = True
        wTitle.Location = New Point(14, 12)
        leftCard.Controls.Add(wTitle)

        Dim wSub As New Label()
        wSub.Text = "Mon – Fri this week"
        wSub.Font = New Font("Segoe UI", 7.5F)
        wSub.ForeColor = clrMuted
        wSub.AutoSize = True
        wSub.Location = New Point(14, 28)
        leftCard.Controls.Add(wSub)

        Dim legPresent As New Label()
        legPresent.Text = "■ Records"
        legPresent.Font = New Font("Segoe UI", 7.5F)
        legPresent.ForeColor = clrBlue
        legPresent.AutoSize = True
        legPresent.Location = New Point(leftW - 75, 14)
        leftCard.Controls.Add(legPresent)

        contentPanel.Controls.Add(leftCard)

        ' ── Right — strand bars ───────────────────────────────────────
        Dim rightCard As Panel = MakeRoundCard(pad + leftW + gap, y, rightW, rowH)

        Dim bTitle As New Label()
        bTitle.Text = "Attendance by Strand"
        bTitle.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        bTitle.ForeColor = clrText
        bTitle.AutoSize = True
        bTitle.Location = New Point(14, 12)
        rightCard.Controls.Add(bTitle)

        Dim bSub As New Label()
        bSub.Text = "Today's scan rate per track"
        bSub.Font = New Font("Segoe UI", 7.5F)
        bSub.ForeColor = clrMuted
        bSub.AutoSize = True
        bSub.Location = New Point(14, 28)
        rightCard.Controls.Add(bSub)

        Dim headerH As Integer = 48
        Dim clipH As Integer = rowH - headerH - 6

        Dim clipPanel As New Panel()
        clipPanel.Location = New Point(0, headerH)
        clipPanel.Size = New Size(rightW, clipH)
        clipPanel.BackColor = Color.Transparent
        rightCard.Controls.Add(clipPanel)

        Dim strandScroll As New Panel()
        strandScroll.Location = New Point(0, 0)
        strandScroll.BackColor = Color.Transparent
        clipPanel.Controls.Add(strandScroll)

        BuildStrandBars(strandScroll, rightW, rowH - headerH)

        Dim contentH As Integer = 0
        For Each ctrl As Control In strandScroll.Controls
            Dim bottom As Integer = ctrl.Top + ctrl.Height
            If bottom > contentH Then contentH = bottom
        Next
        contentH += 8
        strandScroll.Size = New Size(rightW, contentH)

        Dim scrollY As Integer = 0
        Dim maxScroll As Integer = Math.Max(0, contentH - clipH)

        Dim doScroll As Action(Of Integer) =
            Sub(delta As Integer)
                scrollY = Math.Max(0, Math.Min(maxScroll, scrollY + delta))
                strandScroll.Top = -scrollY
            End Sub

        Dim wheelHandler As MouseEventHandler =
            Sub(s As Object, ev As MouseEventArgs)
                doScroll(-ev.Delta \ 3)
            End Sub

        Dim focusOnEnter As EventHandler =
            Sub(s As Object, ev As EventArgs)
                clipPanel.Focus()
            End Sub

        AddHandler rightCard.MouseWheel, wheelHandler
        AddHandler rightCard.MouseEnter, focusOnEnter
        AddHandler clipPanel.MouseWheel, wheelHandler
        AddHandler clipPanel.MouseEnter, Sub(s As Object, ev As EventArgs) clipPanel.Focus()
        AddHandler strandScroll.MouseWheel, wheelHandler
        AddHandler strandScroll.MouseEnter, focusOnEnter

        For Each ctrl As Control In strandScroll.Controls
            AddHandler ctrl.MouseWheel, wheelHandler
            AddHandler ctrl.MouseEnter, focusOnEnter
        Next

        contentPanel.Controls.Add(rightCard)

        Return y + rowH
    End Function

    ' ══════════════════════════════════════════════════════════════════
    '  STRAND BARS
    ' ══════════════════════════════════════════════════════════════════
    Private Sub BuildStrandBars(card As Panel, cardW As Integer, cardH As Integer)
        Dim maxBarW As Integer = cardW - 28

        If _strandData.Count = 0 Then
            Dim noData As New Label()
            noData.Text = "No data available."
            noData.Font = New Font("Segoe UI", 8.5F)
            noData.ForeColor = clrMuted
            noData.AutoSize = True
            noData.Location = New Point(14, 8)
            card.Controls.Add(noData)
            Return
        End If

        Dim palette As Color() = {
            clrBlue, clrGreen, clrOrange, clrPurple, clrRed,
            Color.FromArgb(6, 182, 212),
            Color.FromArgb(245, 158, 11),
            Color.FromArgb(16, 185, 129),
            Color.FromArgb(99, 102, 241),
            Color.FromArgb(236, 72, 153)
        }

        Dim rowH As Integer = 38
        Dim barStartY As Integer = 4

        For idx As Integer = 0 To _strandData.Count - 1
            Dim entry = _strandData(idx)
            Dim barY As Integer = barStartY + idx * rowH
            Dim barColor As Color = palette(idx Mod palette.Length)
            Dim fillRatio As Double = If(entry.total > 0, entry.present / CDbl(entry.total), 0)

            Dim strandLbl As New Label()
            strandLbl.Text = entry.strand
            strandLbl.Font = New Font("Segoe UI", 8.0F)
            strandLbl.ForeColor = clrText
            strandLbl.AutoSize = True
            strandLbl.Location = New Point(14, barY)
            card.Controls.Add(strandLbl)

            Dim pct As Integer = If(entry.total > 0, CInt(fillRatio * 100), 0)
            Dim countLbl As New Label()
            countLbl.Text = $"{entry.present} / {entry.total}  ({pct}%)"
            countLbl.Font = New Font("Segoe UI", 7.5F, FontStyle.Bold)
            countLbl.ForeColor = clrText
            countLbl.AutoSize = True
            countLbl.Location = New Point(cardW - 110, barY)
            card.Controls.Add(countLbl)

            Dim trackBar As New Panel()
            trackBar.Location = New Point(14, barY + 16)
            trackBar.Size = New Size(maxBarW, 8)
            trackBar.BackColor = clrBorder
            AddRoundCorners(trackBar, 4)
            card.Controls.Add(trackBar)

            If fillRatio > 0 Then
                Dim fillW As Integer = Math.Max(CInt(maxBarW * fillRatio), 8)
                Dim fillBar As New Panel()
                fillBar.Location = New Point(0, 0)
                fillBar.Size = New Size(fillW, 8)
                fillBar.BackColor = barColor
                AddRoundCorners(fillBar, 4)
                trackBar.Controls.Add(fillBar)
                fillBar.BringToFront()
            End If
        Next
    End Sub

    ' ══════════════════════════════════════════════════════════════════
    '  WEEKLY BAR CHART PAINT
    ' ══════════════════════════════════════════════════════════════════
    Private Sub WeeklyChart_Paint(sender As Object, e As PaintEventArgs)
        Dim card As Panel = CType(sender, Panel)
        Dim g As Graphics = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias

        Dim chartTop As Integer = 58
        Dim chartBottom As Integer = card.Height - 28
        Dim chartH As Integer = chartBottom - chartTop
        Dim chartLeft As Integer = 36
        Dim chartRight As Integer = card.Width - 14
        Dim chartW As Integer = chartRight - chartLeft

        Dim niceCeil As Integer = If(_totalStudents = 0, 5,
                                     CInt(Math.Ceiling(_totalStudents / 5.0) * 5))
        Dim gridLines As Integer = 4

        Using gridPen As New Pen(Color.FromArgb(220, 226, 240), 1)
            gridPen.DashStyle = DashStyle.Dash
            For gi As Integer = 0 To gridLines
                Dim lineY As Integer = chartBottom - CInt(chartH * gi / gridLines)
                g.DrawLine(gridPen, chartLeft, lineY, chartRight, lineY)

                Dim gridVal As Integer = CInt(niceCeil * gi / gridLines)
                Using fntGrid As New Font("Segoe UI", 7.0F)
                    Using brushGrid As New SolidBrush(clrMuted)
                        Dim sf As New StringFormat() With {
                            .Alignment = StringAlignment.Far,
                            .LineAlignment = StringAlignment.Center}
                        g.DrawString(gridVal.ToString(), fntGrid, brushGrid,
                                     New RectangleF(0, lineY - 10, chartLeft - 4, 20), sf)
                    End Using
                End Using
            Next
        End Using

        Dim slotW As Integer = CInt(chartW / 5)
        Dim barW As Integer = CInt(slotW * 0.45)
        Dim barOffset As Integer = CInt((slotW - barW) / 2)

        For i As Integer = 0 To 4
            Dim bx As Integer = chartLeft + i * slotW + barOffset
            Dim slotCenterX As Integer = chartLeft + i * slotW + CInt(slotW / 2)
            Dim val As Integer = _barValues(i)

            If val > 0 Then
                Dim bh As Integer = CInt(chartH * val / niceCeil)
                Dim by_ As Integer = chartBottom - bh

                Using br As New SolidBrush(clrBlue)
                    DrawRoundedTopRect(g, br, New Rectangle(bx, by_, barW, bh), 4)
                End Using

                Dim sf As New StringFormat() With {
                    .Alignment = StringAlignment.Center,
                    .LineAlignment = StringAlignment.Far}
                Using fnt As New Font("Segoe UI", 7.5F, FontStyle.Bold)
                    Using tb As New SolidBrush(clrText)
                        g.DrawString(val.ToString(), fnt, tb,
                                     New RectangleF(bx, by_ - 16, barW, 16), sf)
                    End Using
                End Using
            End If

            Dim sf2 As New StringFormat() With {
                .Alignment = StringAlignment.Center,
                .LineAlignment = StringAlignment.Near}
            Using fnt2 As New Font("Segoe UI", 7.5F)
                Using mb As New SolidBrush(clrMuted)
                    g.DrawString(barDays(i), fnt2, mb,
                                 New RectangleF(slotCenterX - slotW \ 2, chartBottom + 4, slotW, 18), sf2)
                End Using
            End Using
        Next
    End Sub

    Private Sub DrawRoundedTopRect(g As Graphics, br As SolidBrush, rect As Rectangle, radius As Integer)
        If rect.Height <= 0 Then Return
        If rect.Height < radius * 2 Then radius = CInt(rect.Height / 2)
        Using path As New GraphicsPath()
            path.AddArc(rect.X, rect.Y, radius * 2, radius * 2, 180, 90)
            path.AddArc(rect.Right - radius * 2, rect.Y, radius * 2, radius * 2, 270, 90)
            path.AddLine(rect.Right, rect.Bottom, rect.X, rect.Bottom)
            path.CloseFigure()
            g.FillPath(br, path)
        End Using
    End Sub

    ' ══════════════════════════════════════════════════════════════════
    '  BOTTOM ROW
    ' ══════════════════════════════════════════════════════════════════
    Private Function BuildBottomRow(pad As Integer, y As Integer, W As Integer, gap As Integer) As Integer
        Dim innerW As Integer = W - pad * 2
        Dim leftW As Integer = CInt(innerW * 0.62)
        Dim rightW As Integer = innerW - leftW - gap
        Dim rowH As Integer = 220

        ' ── LEFT — Overview Logs ──────────────────────────────────────
        Dim leftCard As Panel = MakeRoundCard(pad, y, leftW, rowH)

        Dim raTitle As New Label()
        raTitle.Text = "Overview Logs"
        raTitle.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        raTitle.ForeColor = clrText
        raTitle.AutoSize = True
        raTitle.Location = New Point(14, 12)
        leftCard.Controls.Add(raTitle)

        Dim subTitle As New Label()
        subTitle.Text = "Today's recent time records"
        subTitle.Font = New Font("Segoe UI", 7.5F)
        subTitle.ForeColor = clrMuted
        subTitle.AutoSize = True
        subTitle.Location = New Point(14, 28)
        leftCard.Controls.Add(subTitle)

        Dim vaLink As New Label()
        vaLink.Text = "View all"
        vaLink.Font = New Font("Segoe UI", 8.5F)
        vaLink.ForeColor = clrBlue
        vaLink.AutoSize = True
        vaLink.Location = New Point(leftW - 62, 14)
        vaLink.Cursor = Cursors.Hand
        leftCard.Controls.Add(vaLink)
        AddHandler vaLink.Click, Sub(s, ev) OpenAttendanceForm()

        Dim col1X As Integer = 10
        Dim col2X As Integer = 36
        Dim col3X As Integer = CInt(leftW * 0.42)
        Dim col4X As Integer = CInt(leftW * 0.57)
        Dim col5X As Integer = CInt(leftW * 0.72)
        Dim col6X As Integer = CInt(leftW * 0.86)
        Dim headerY As Integer = 46

        Dim colHeaders() As (txt As String, x As Integer) = {
            ("#", col1X), ("STUDENT NAME", col2X), ("YR / STRAND", col3X),
            ("TIME IN", col4X), ("TIME OUT", col5X), ("DATE", col6X)
        }
        For Each h In colHeaders
            Dim hLbl As New Label()
            hLbl.Text = h.txt
            hLbl.Font = New Font("Segoe UI", 6.5F, FontStyle.Bold)
            hLbl.ForeColor = clrMuted
            hLbl.AutoSize = True
            hLbl.Location = New Point(h.x, headerY)
            leftCard.Controls.Add(hLbl)
        Next

        Dim hdrDiv As New Label()
        hdrDiv.BorderStyle = BorderStyle.FixedSingle
        hdrDiv.Size = New Size(leftW - 24, 1)
        hdrDiv.Location = New Point(12, headerY + 14)
        hdrDiv.BackColor = clrBorder
        leftCard.Controls.Add(hdrDiv)

        Dim today As String = DateTime.Now.ToString("yyyy-MM-dd")
        Dim sql As String =
            "SELECT s.STUDENT_NAME, s.YEAR_LEVEL, s.STRAND, " &
            "       a.TIME_IN, a.TIME_OUT, a.ATTENDANCE_DATE " &
            "FROM attendance_table a " &
            "INNER JOIN student_table s ON a.LRN = s.LRN " &
            "WHERE DATE(a.ATTENDANCE_DATE) = @d " &
            "ORDER BY a.ATTENDANCE_ID DESC LIMIT 4"

        Dim dt As DataTable = FetchData(sql,
            New Dictionary(Of String, Object) From {{"@d", today}})

        If dt Is Nothing OrElse dt.Rows.Count = 0 Then
            Dim noData As New Label()
            noData.Text = "No log records for today."
            noData.Font = New Font("Segoe UI", 8.5F)
            noData.ForeColor = clrMuted
            noData.AutoSize = True
            noData.Location = New Point(14, 72)
            leftCard.Controls.Add(noData)
        Else
            Dim avatarColors As Color() = {
                Color.FromArgb(23, 99, 207), Color.FromArgb(34, 197, 94),
                Color.FromArgb(249, 115, 22), Color.FromArgb(139, 92, 246)
            }
            Dim rowStart As Integer = 64
            Dim rowHeight As Integer = 38

            For idx As Integer = 0 To dt.Rows.Count - 1
                Dim dr = dt.Rows(idx)
                Dim fullName As String = If(IsDBNull(dr("STUDENT_NAME")), "", dr("STUDENT_NAME").ToString().Trim())
                Dim yearLevel As String = If(IsDBNull(dr("YEAR_LEVEL")), "", dr("YEAR_LEVEL").ToString().Trim())
                Dim strand As String = If(IsDBNull(dr("STRAND")), "", dr("STRAND").ToString().Trim())
                Dim timeIn As String = If(IsDBNull(dr("TIME_IN")), "—", dr("TIME_IN").ToString())
                Dim timeOut As String = If(IsDBNull(dr("TIME_OUT")), "N/A", dr("TIME_OUT").ToString())
                Dim attDate As String = If(IsDBNull(dr("ATTENDANCE_DATE")), "",
                                           CDate(dr("ATTENDANCE_DATE")).ToString("M/d/yy"))

                Dim nameParts As String() = fullName.Split(" "c)
                Dim initials As String = ""
                If nameParts.Length >= 1 AndAlso nameParts(0).Length > 0 Then initials &= nameParts(0)(0)
                If nameParts.Length >= 2 AndAlso nameParts(nameParts.Length - 1).Length > 0 Then
                    initials &= nameParts(nameParts.Length - 1)(0)
                End If
                initials = initials.ToUpper()

                Dim yl As Integer = 0
                Integer.TryParse(yearLevel, yl)
                Dim yearStrand As String
                If yl = 0 Then
                    yearStrand = "Kinder"
                ElseIf yl >= 1 AndAlso yl <= 10 Then
                    yearStrand = "Gr. " & yl
                Else
                    yearStrand = "Gr." & yl & If(strand <> "", " · " & strand, "")
                End If

                Dim rowY As Integer = rowStart + idx * rowHeight
                Dim midY As Integer = rowY + CInt(rowHeight / 2) - 10

                Dim numLbl As New Label()
                numLbl.Text = (idx + 1).ToString()
                numLbl.Font = New Font("Segoe UI", 7.5F)
                numLbl.ForeColor = clrMuted
                numLbl.Size = New Size(20, 18)
                numLbl.Location = New Point(col1X, midY)
                numLbl.TextAlign = ContentAlignment.MiddleCenter
                leftCard.Controls.Add(numLbl)

                Dim av As New Panel()
                av.Size = New Size(24, 24)
                av.Location = New Point(col2X, rowY + CInt(rowHeight / 2) - 12)
                av.BackColor = avatarColors(idx Mod avatarColors.Length)
                AddRoundCorners(av, 12)
                leftCard.Controls.Add(av)
                av.BringToFront()

                Dim avLbl As New Label()
                avLbl.Text = initials
                avLbl.Font = New Font("Segoe UI", 6.5F, FontStyle.Bold)
                avLbl.ForeColor = Color.White
                avLbl.TextAlign = ContentAlignment.MiddleCenter
                avLbl.Dock = DockStyle.Fill
                avLbl.BackColor = Color.Transparent
                av.Controls.Add(avLbl)

                Dim nameLbl As New Label()
                nameLbl.Text = fullName
                nameLbl.Font = New Font("Segoe UI", 8.5F, FontStyle.Bold)
                nameLbl.ForeColor = clrText
                nameLbl.Size = New Size(col3X - col2X - 30, 18)
                nameLbl.Location = New Point(col2X + 28, midY)
                nameLbl.TextAlign = ContentAlignment.MiddleLeft
                leftCard.Controls.Add(nameLbl)

                Dim ysLbl As New Label()
                ysLbl.Text = yearStrand
                ysLbl.Font = New Font("Segoe UI", 8.0F)
                ysLbl.ForeColor = clrBlue
                ysLbl.Size = New Size(col4X - col3X - 4, 18)
                ysLbl.Location = New Point(col3X, midY)
                ysLbl.TextAlign = ContentAlignment.MiddleLeft
                leftCard.Controls.Add(ysLbl)

                Dim tiLbl As New Label()
                tiLbl.Text = timeIn
                tiLbl.Font = New Font("Segoe UI", 8.0F)
                tiLbl.ForeColor = clrGreen
                tiLbl.Size = New Size(col5X - col4X - 4, 18)
                tiLbl.Location = New Point(col4X, midY)
                tiLbl.TextAlign = ContentAlignment.MiddleLeft
                leftCard.Controls.Add(tiLbl)

                Dim toLbl As New Label()
                toLbl.Text = timeOut
                toLbl.ForeColor = If(timeOut = "N/A", clrMuted, clrOrange)
                toLbl.Font = New Font("Segoe UI", 8.0F)
                toLbl.Size = New Size(col6X - col5X - 4, 18)
                toLbl.Location = New Point(col5X, midY)
                toLbl.TextAlign = ContentAlignment.MiddleLeft
                leftCard.Controls.Add(toLbl)

                Dim dtLbl As New Label()
                dtLbl.Text = attDate
                dtLbl.Font = New Font("Segoe UI", 8.0F)
                dtLbl.ForeColor = clrMuted
                dtLbl.Size = New Size(leftW - col6X - 12, 18)
                dtLbl.Location = New Point(col6X, midY)
                dtLbl.TextAlign = ContentAlignment.MiddleLeft
                leftCard.Controls.Add(dtLbl)

                If idx < dt.Rows.Count - 1 Then
                    Dim rowDiv As New Label()
                    rowDiv.BorderStyle = BorderStyle.FixedSingle
                    rowDiv.Size = New Size(leftW - 24, 1)
                    rowDiv.Location = New Point(12, rowY + rowHeight - 1)
                    rowDiv.BackColor = clrBorder
                    leftCard.Controls.Add(rowDiv)
                End If
            Next
        End If

        contentPanel.Controls.Add(leftCard)

        ' ── RIGHT — Latest Announcements ──────────────────────────────
        Dim rightCard As Panel = MakeRoundCard(pad + leftW + gap, y, rightW, rowH)

        Dim anTitle As New Label()
        anTitle.Text = "Latest Announcements"
        anTitle.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        anTitle.ForeColor = clrText
        anTitle.AutoSize = True
        anTitle.Location = New Point(14, 12)
        rightCard.Controls.Add(anTitle)

        Dim vaLink2 As New Label()
        vaLink2.Text = "View all"
        vaLink2.Font = New Font("Segoe UI", 8.5F)
        vaLink2.ForeColor = clrBlue
        vaLink2.AutoSize = True
        vaLink2.Location = New Point(rightW - 58, 14)
        vaLink2.Cursor = Cursors.Hand
        rightCard.Controls.Add(vaLink2)
        AddHandler vaLink2.Click, Sub(s, ev) OpenAnnouncementForm()

        Dim anStart As Integer = 42

        If _announcements Is Nothing OrElse _announcements.Rows.Count = 0 Then
            Dim noAnn As New Label()
            noAnn.Text = "No announcements yet."
            noAnn.Font = New Font("Segoe UI", 8.5F)
            noAnn.ForeColor = clrMuted
            noAnn.AutoSize = True
            noAnn.Location = New Point(14, anStart)
            rightCard.Controls.Add(noAnn)
        Else
            For idx As Integer = 0 To _announcements.Rows.Count - 1
                Dim dr = _announcements.Rows(idx)

                Dim annTitle As String = If(IsDBNull(dr("TITLE")), "", dr("TITLE").ToString().Trim())
                Dim annDesc As String = If(IsDBNull(dr("DESCRIPTION")), "", dr("DESCRIPTION").ToString().Trim())
                Dim annStatus As String = If(IsDBNull(dr("STATUS")), "", dr("STATUS").ToString().Trim())

                Dim annDateStr As String = ""
                If Not IsDBNull(dr("ANNOUNCEMENT_DATE")) Then
                    Try
                        annDateStr = CDate(dr("ANNOUNCEMENT_DATE")).ToString("MMM d, yyyy")
                    Catch
                        annDateStr = dr("ANNOUNCEMENT_DATE").ToString()
                    End Try
                End If

                Dim badgeColor As Color
                Select Case annStatus.ToLower()
                    Case "active" : badgeColor = clrGreen
                    Case "upcoming" : badgeColor = clrOrange
                    Case "inactive", "expired" : badgeColor = clrRed
                    Case Else : badgeColor = clrMuted
                End Select

                Dim titleLbl As New Label()
                titleLbl.Text = annTitle
                titleLbl.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
                titleLbl.ForeColor = clrText
                titleLbl.Size = New Size(rightW - 76, 18)
                titleLbl.Location = New Point(14, anStart)
                rightCard.Controls.Add(titleLbl)

                Dim badgeLbl As New Label()
                badgeLbl.Text = annStatus
                badgeLbl.Font = New Font("Segoe UI", 7.0F, FontStyle.Bold)
                badgeLbl.ForeColor = badgeColor
                badgeLbl.AutoSize = True
                badgeLbl.Location = New Point(rightW - 60, anStart + 2)
                rightCard.Controls.Add(badgeLbl)

                Dim descLbl As New Label()
                descLbl.Text = annDesc
                descLbl.Font = New Font("Segoe UI", 8.0F)
                descLbl.ForeColor = clrMuted
                descLbl.Size = New Size(rightW - 28, 28)
                descLbl.Location = New Point(14, anStart + 16)
                rightCard.Controls.Add(descLbl)

                Dim dateLbl As New Label()
                dateLbl.Text = annDateStr
                dateLbl.Font = New Font("Segoe UI", 7.5F)
                dateLbl.ForeColor = clrMuted
                dateLbl.AutoSize = True
                dateLbl.Location = New Point(14, anStart + 46)
                rightCard.Controls.Add(dateLbl)

                If idx < _announcements.Rows.Count - 1 Then
                    Dim divLn As New Label()
                    divLn.BorderStyle = BorderStyle.FixedSingle
                    divLn.Size = New Size(rightW - 28, 1)
                    divLn.Location = New Point(14, anStart + 62)
                    divLn.BackColor = clrBorder
                    rightCard.Controls.Add(divLn)
                End If

                anStart += 70
            Next
        End If

        contentPanel.Controls.Add(rightCard)
        Return y + rowH
    End Function

    ' ══════════════════════════════════════════════════════════════════
    '  NAVIGATION HELPERS
    ' ══════════════════════════════════════════════════════════════════
    Private Sub OpenAttendanceForm()
        Dim parent As Student = TryCast(Me.ParentForm, Student)
        If parent IsNot Nothing Then
            parent.NavigateTo("attendance")
        Else
            Dim f As New attendanceform()
            f.Show()
        End If
    End Sub

    Private Sub OpenAnnouncementForm()
        Dim parent As Student = TryCast(Me.ParentForm, Student)
        If parent IsNot Nothing Then
            parent.NavigateTo("announcement")
        Else
            Dim f As New announcementform()
            f.Show()
        End If
    End Sub

    ' ══════════════════════════════════════════════════════════════════
    '  HELPERS — rounded cards & panels
    ' ══════════════════════════════════════════════════════════════════
    Private Function MakeRoundCard(x As Integer, y As Integer, w As Integer, h As Integer) As Panel
        Dim p As New Panel()
        p.Location = New Point(x, y)
        p.Size = New Size(w, h)
        p.BackColor = clrCard

        AddHandler p.Paint, Sub(sender As Object, e As PaintEventArgs)
                                Dim g = e.Graphics
                                g.SmoothingMode = SmoothingMode.AntiAlias
                                Dim radius As Integer = 10
                                Dim rect As New Rectangle(0, 0, p.Width - 2, p.Height - 2)
                                Using path As New GraphicsPath()
                                    path.AddArc(rect.X, rect.Y, radius * 2, radius * 2, 180, 90)
                                    path.AddArc(rect.Right - radius * 2, rect.Y, radius * 2, radius * 2, 270, 90)
                                    path.AddArc(rect.Right - radius * 2, rect.Bottom - radius * 2, radius * 2, radius * 2, 0, 90)
                                    path.AddArc(rect.X, rect.Bottom - radius * 2, radius * 2, radius * 2, 90, 90)
                                    path.CloseFigure()
                                    Using b As New SolidBrush(clrCard)
                                        g.FillPath(b, path)
                                    End Using
                                    Using pen As New Pen(clrBorder, 1)
                                        g.DrawPath(pen, path)
                                    End Using
                                End Using
                            End Sub
        Return p
    End Function

    Private Sub AddRoundCorners(ctrl As Panel, radius As Integer)
        AddHandler ctrl.Paint, Sub(sender As Object, e As PaintEventArgs)
                                   Dim g = e.Graphics
                                   g.SmoothingMode = SmoothingMode.AntiAlias
                                   Dim rect As New Rectangle(0, 0, ctrl.Width - 1, ctrl.Height - 1)
                                   Dim r As Integer = Math.Min(radius, Math.Min(ctrl.Width, ctrl.Height) \ 2)
                                   Using path As New GraphicsPath()
                                       path.AddArc(rect.X, rect.Y, r * 2, r * 2, 180, 90)
                                       path.AddArc(rect.Right - r * 2, rect.Y, r * 2, r * 2, 270, 90)
                                       path.AddArc(rect.Right - r * 2, rect.Bottom - r * 2, r * 2, r * 2, 0, 90)
                                       path.AddArc(rect.X, rect.Bottom - r * 2, r * 2, r * 2, 90, 90)
                                       path.CloseFigure()
                                       Using b As New SolidBrush(ctrl.BackColor)
                                           g.FillPath(b, path)
                                       End Using
                                   End Using
                               End Sub
    End Sub

    Private Sub dashboardform_Load_1(sender As Object, e As EventArgs) Handles MyBase.Load
    End Sub

End Class