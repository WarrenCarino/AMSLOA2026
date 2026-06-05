Imports MySql.Data.MySqlClient
Imports System.Drawing.Drawing2D
Imports System.IO.Ports
Imports System.Runtime.InteropServices

Public Class Form1

    Private _lastGridHash As String = ""
    Private _isInitializing As Boolean = False

    Private ReadOnly clrPrimary As Color = Color.FromArgb(24, 95, 165)
    Private ReadOnly clrPrimaryLight As Color = Color.FromArgb(230, 241, 251)
    Private ReadOnly clrPrimaryMid As Color = Color.FromArgb(181, 212, 244)
    Private ReadOnly clrBorder As Color = Color.FromArgb(217, 229, 245)
    Private ReadOnly clrBodyFg As Color = Color.FromArgb(26, 31, 54)
    Private ReadOnly clrSubFg As Color = Color.FromArgb(107, 117, 144)
    Private ReadOnly clrRowEven As Color = Color.FromArgb(244, 246, 252)
    Private ReadOnly clrGreen As Color = Color.FromArgb(59, 109, 17)
    Private ReadOnly clrGreenBg As Color = Color.FromArgb(234, 243, 222)
    Private ReadOnly clrRed As Color = Color.FromArgb(163, 45, 45)
    Private ReadOnly clrLogBg As Color = Color.FromArgb(26, 31, 54)
    Private ReadOnly clrLogTime As Color = Color.FromArgb(55, 138, 221)
    Private ReadOnly clrLogWarn As Color = Color.FromArgb(239, 159, 39)
    Private ReadOnly clrLogInfo As Color = Color.FromArgb(93, 202, 165)
    Private ReadOnly clrPageBg As Color = Color.FromArgb(244, 246, 252)
    Private ReadOnly clrOrange As Color = Color.FromArgb(194, 65, 12)
    Private ReadOnly clrOrangeBg As Color = Color.FromArgb(255, 237, 213)

    Private Const REF_W As Single = 900.0F
    Private Const REF_H As Single = 527.0F

    Private WithEvents ClockTimer As New System.Windows.Forms.Timer()
    Private _isAutoMode As Boolean = True
    Private hoveredRow As Integer = -1
    Private _smsTypeMode As String = "TIMEIN"

    Private BtnSmsTimeIn As Button
    Private BtnSmsTimeBoth As Button

    Private pnlGridContainer As Panel
    Private pnlTableWrapper As Panel
    Private pnlLogContainer As Panel

    Private selectedAttendanceID As Integer = -1
    Private selectedStudentName As String = ""
    Private selectedGuardianNumber As String = ""
    Private selectedLRN As String = ""

    Private _gradeChecked As New Dictionary(Of Button, Boolean)

    Private pnlGradeCard As Panel
    Private pnlFilterRow As Panel
    Private lblGradeCount As Label

    Private chkKinder As Button

    Private WithEvents tmrComDetect As New System.Windows.Forms.Timer()
    Private _lastKnownPorts As New HashSet(Of String)

    <DllImport("user32.dll")>
    Private Shared Function ShowScrollBar(hWnd As IntPtr, wBar As Integer, bShow As Boolean) As Boolean
    End Function
    Private Const SB_BOTH As Integer = 3

    Private Sub SuppressButtonFlicker(btn As Button)
        btn.FlatStyle = FlatStyle.Flat
        btn.FlatAppearance.BorderSize = 0
        btn.FlatAppearance.MouseOverBackColor = Color.Empty
        btn.FlatAppearance.MouseDownBackColor = Color.Empty
        btn.UseVisualStyleBackColor = False
        SetDoubleBuffered(btn)
    End Sub

    Private Sub SuppressAllButtonFlicker()
        For Each btn As Button In {BtnAuto, BtnManual, btnsendSMS, btnInsertSave,
                                    btnInsertCancel, btnViewSubscriptions,
                                    btnRefresh, btnClear}
            SuppressButtonFlicker(btn)
        Next
        For Each btn As Button In GradeButtons()
            SuppressButtonFlicker(btn)
        Next
        If BtnSmsTimeIn IsNot Nothing Then SuppressButtonFlicker(BtnSmsTimeIn)
        If BtnSmsTimeBoth IsNot Nothing Then SuppressButtonFlicker(BtnSmsTimeBoth)
    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.DoubleBuffered = True
        SetStyle(ControlStyles.OptimizedDoubleBuffer Or ControlStyles.AllPaintingInWmPaint, True)

        Dim dgvType As Type = studentlistpanel.GetType()
        Dim pi As Reflection.PropertyInfo = dgvType.GetProperty("DoubleBuffered",
            Reflection.BindingFlags.Instance Or Reflection.BindingFlags.NonPublic)
        pi?.SetValue(studentlistpanel, True, Nothing)

        chkKinder = New Button() With {
            .Name = "chkKinder",
            .Text = "Kinder",
            .Tag = "0",
            .FlatStyle = FlatStyle.Flat,
            .UseVisualStyleBackColor = False,
            .Cursor = Cursors.Hand
        }
        chkKinder.FlatAppearance.BorderSize = 0
        chkKinder.FlatAppearance.MouseOverBackColor = Color.Empty
        chkKinder.FlatAppearance.MouseDownBackColor = Color.Empty

        BtnSmsTimeIn = New Button() With {
            .Name = "BtnSmsTimeIn",
            .Text = "⏱ Time-In Only",
            .FlatStyle = FlatStyle.Flat,
            .UseVisualStyleBackColor = False,
            .Cursor = Cursors.Hand
        }
        BtnSmsTimeIn.FlatAppearance.BorderSize = 0
        BtnSmsTimeIn.FlatAppearance.MouseOverBackColor = Color.Empty
        BtnSmsTimeIn.FlatAppearance.MouseDownBackColor = Color.Empty
        studentlistpanel.Controls.Add(BtnSmsTimeIn)

        BtnSmsTimeBoth = New Button() With {
            .Name = "BtnSmsTimeBoth",
            .Text = "⏱ Time-In & Out",
            .FlatStyle = FlatStyle.Flat,
            .UseVisualStyleBackColor = False,
            .Cursor = Cursors.Hand
        }
        BtnSmsTimeBoth.FlatAppearance.BorderSize = 0
        BtnSmsTimeBoth.FlatAppearance.MouseOverBackColor = Color.Empty
        BtnSmsTimeBoth.FlatAppearance.MouseDownBackColor = Color.Empty
        studentlistpanel.Controls.Add(BtnSmsTimeBoth)

        SuppressAllButtonFlicker()

        AddHandler modSerial.DataReceived, AddressOf modSerial_DataReceived

        RefreshAndAutoConnectCom()

        tmrComDetect.Interval = 3000
        tmrComDetect.Start()

        BuildFilterRow()
        grpGradeFilter.Visible = False
        WireGradeFilterEvents()

        tmrAutoSend.Interval = 10000
        tmrAutoSend.Start()

        tmrGridRefresh.Interval = 3000
        tmrGridRefresh.Start()

        pnlGridContainer = New Panel() With {
            .BackColor = Color.White,
            .BorderStyle = BorderStyle.None
        }
        AddHandler pnlGridContainer.Paint, AddressOf pnlGridContainer_Paint
        AddHandler pnlGridContainer.Resize, AddressOf pnlGridContainer_Resize
        studentlistpanel.Controls.Add(pnlGridContainer)

        pnlTableWrapper = New Panel() With {
            .BackColor = Color.White,
            .BorderStyle = BorderStyle.None
        }
        pnlGridContainer.Controls.Add(pnlTableWrapper)
        dgv_attendance.Dock = DockStyle.Fill
        pnlTableWrapper.Controls.Add(dgv_attendance)

        pnlLogContainer = New Panel() With {
            .BackColor = clrLogBg,
            .BorderStyle = BorderStyle.None
        }
        AddHandler pnlLogContainer.Paint, AddressOf pnlLogContainer_Paint
        AddHandler pnlLogContainer.Resize, AddressOf pnlLogContainer_Resize
        studentlistpanel.Controls.Add(pnlLogContainer)

        lbLogs.DrawMode = DrawMode.OwnerDrawFixed
        AddHandler lbLogs.DrawItem, AddressOf lbLogs_DrawItem
        lbLogs.Dock = DockStyle.Fill
        pnlLogContainer.Controls.Add(lbLogs)

        AddHandler BtnAuto.Paint, AddressOf BtnAuto_Paint
        AddHandler BtnManual.Paint, AddressOf BtnManual_Paint
        AddHandler btnsendSMS.Paint, AddressOf btnsendSMS_Paint
        AddHandler btnInsertSave.Paint, AddressOf btnInsertSave_Paint
        AddHandler btnInsertCancel.Paint, AddressOf btnInsertCancel_Paint
        AddHandler btnViewSubscriptions.Paint, AddressOf btnViewSubscriptions_Paint
        AddHandler btnRefresh.Paint, AddressOf btnRefresh_Paint
        AddHandler btnClear.Paint, AddressOf btnClear_Paint

        AddHandler BtnSmsTimeIn.Paint, Sub(s, ev)
                                           DrawRoundedButton(ev, BtnSmsTimeIn,
                                               BtnSmsTimeIn.BackColor, BtnSmsTimeIn.ForeColor)
                                       End Sub
        AddHandler BtnSmsTimeBoth.Paint, Sub(s, ev)
                                             DrawRoundedButton(ev, BtnSmsTimeBoth,
                                                 BtnSmsTimeBoth.BackColor, BtnSmsTimeBoth.ForeColor)
                                         End Sub

        AddHandler BtnAuto.MouseEnter, AddressOf BtnAuto_MouseEnter
        AddHandler BtnAuto.MouseLeave, AddressOf BtnAuto_MouseLeave
        AddHandler BtnManual.MouseEnter, AddressOf BtnManual_MouseEnter
        AddHandler BtnManual.MouseLeave, AddressOf BtnManual_MouseLeave
        AddHandler btnsendSMS.MouseEnter, AddressOf btnsendSMS_MouseEnter
        AddHandler btnsendSMS.MouseLeave, AddressOf btnsendSMS_MouseLeave
        AddHandler btnInsertSave.MouseEnter, AddressOf btnInsertSave_MouseEnter
        AddHandler btnInsertSave.MouseLeave, AddressOf btnInsertSave_MouseLeave
        AddHandler btnInsertCancel.MouseEnter, AddressOf btnInsertCancel_MouseEnter
        AddHandler btnInsertCancel.MouseLeave, AddressOf btnInsertCancel_MouseLeave
        AddHandler btnViewSubscriptions.MouseEnter, AddressOf btnViewSubscriptions_MouseEnter
        AddHandler btnViewSubscriptions.MouseLeave, AddressOf btnViewSubscriptions_MouseLeave
        AddHandler btnRefresh.MouseEnter, AddressOf btnRefresh_MouseEnter
        AddHandler btnRefresh.MouseLeave, AddressOf btnRefresh_MouseLeave
        AddHandler btnClear.MouseEnter, AddressOf btnClear_MouseEnter
        AddHandler btnClear.MouseLeave, AddressOf btnClear_MouseLeave

        AddHandler BtnSmsTimeIn.MouseEnter, Sub(s, ev)
                                                BtnSmsTimeIn.BackColor = Color.FromArgb(18, 80, 150)
                                                BtnSmsTimeIn.ForeColor = Color.White
                                                BtnSmsTimeIn.Invalidate()
                                            End Sub
        AddHandler BtnSmsTimeIn.MouseLeave, Sub(s, ev)
                                                If _smsTypeMode = "TIMEIN" Then
                                                    BtnSmsTimeIn.BackColor = clrPrimary
                                                    BtnSmsTimeIn.ForeColor = Color.White
                                                Else
                                                    BtnSmsTimeIn.BackColor = Color.FromArgb(226, 232, 240)
                                                    BtnSmsTimeIn.ForeColor = clrSubFg
                                                End If
                                                BtnSmsTimeIn.Invalidate()
                                            End Sub
        AddHandler BtnSmsTimeBoth.MouseEnter, Sub(s, ev)
                                                  BtnSmsTimeBoth.BackColor = Color.FromArgb(154, 52, 18)
                                                  BtnSmsTimeBoth.ForeColor = Color.White
                                                  BtnSmsTimeBoth.Invalidate()
                                              End Sub
        AddHandler BtnSmsTimeBoth.MouseLeave, Sub(s, ev)
                                                  If _smsTypeMode = "BOTH" Then
                                                      BtnSmsTimeBoth.BackColor = Color.FromArgb(234, 88, 12)
                                                      BtnSmsTimeBoth.ForeColor = Color.White
                                                  Else
                                                      BtnSmsTimeBoth.BackColor = Color.FromArgb(226, 232, 240)
                                                      BtnSmsTimeBoth.ForeColor = clrSubFg
                                                  End If
                                                  BtnSmsTimeBoth.Invalidate()
                                              End Sub

        AddHandler BtnSmsTimeIn.Click, Sub(s, ev) SetSmsTimeInMode()
        AddHandler BtnSmsTimeBoth.Click, Sub(s, ev) SetSmsTimeBothMode()

        AddHandler btnInsertSave.Click, AddressOf btnInsertSave_Click
        AddHandler btnInsertCancel.Click, AddressOf btnInsertCancel_Click
        AddHandler btnViewSubscriptions.Click, AddressOf btnViewSubscriptions_Click

        AddHandler pnlInsertSubscription.Paint, AddressOf pnlInsert_Paint
        AddHandler pnlInsertSubscription.Resize, AddressOf pnlInsert_Resize

        pnlInsertSubscription.BackColor = Color.White
        lblInsertTitle.BackColor = Color.Transparent
        lblInsertSubtitle.BackColor = Color.Transparent

        StyleInsertTextBox(txtInsertLRN)
        StyleInsertTextBox(txtInsertStudentName)
        StyleInsertTextBox(txtInsertGuardianName)
        StyleInsertTextBox(txtInsertGuardianNumber)
        StyleInsertLabel(lblInsertLRN)
        StyleInsertLabel(lblInsertStudentName)
        StyleInsertLabel(lblInsertGuardianName)
        StyleInsertLabel(lblInsertGuardianNumber)
        StyleInsertLabel(lblInsertPlan)

        AddHandler txtInsertLRN.Leave, AddressOf txtInsertLRN_Leave

        pnlInsertScroll.BackColor = Color.White
        pnlInsertScroll.BorderStyle = BorderStyle.None

        AddHandler pnlInsertScroll.MouseWheel, AddressOf pnlInsertScroll_MouseWheel
        For Each ctrl As Control In pnlInsertScroll.Controls
            AddHandler ctrl.MouseWheel, AddressOf pnlInsertScroll_MouseWheel
        Next

        cmbInsertPlan.BackColor = Color.White
        cmbInsertPlan.ForeColor = clrBodyFg
        cmbInsertPlan.Font = New Font("Segoe UI", 9.0F)
        cmbInsertPlan.FlatStyle = FlatStyle.Flat
        cmbInsertPlan.DropDownStyle = ComboBoxStyle.DropDownList
        If cmbInsertPlan.Items.Count = 0 Then
            cmbInsertPlan.Items.AddRange(New String() {"1 MONTH", "3 MONTHS", "10 MONTHS"})
        End If
        If cmbInsertPlan.Items.Count > 0 Then cmbInsertPlan.SelectedIndex = 0

        ConfigureGrid()
        AddHandler Me.Resize, AddressOf Form1_Resize

        ClockTimer.Interval = 1000
        ClockTimer.Start()

        pnlInsertSubscription.Visible = True
        LoadAttendanceGrid()
        RepositionControls()

        _isInitializing = True
        LoadAttendanceModeSetting()
        LoadSmsTypeMode()
        _isInitializing = False

        SetDoubleBuffered(studentlistpanel)
        SetDoubleBuffered(pnlGridContainer)
        SetDoubleBuffered(pnlLogContainer)
        SetDoubleBuffered(pnlTableWrapper)
        SetDoubleBuffered(pnlInsertSubscription)
        SetDoubleBuffered(pnlInsertScroll)
        SetDoubleBuffered(pnlFilterRow)
        SetDoubleBuffered(pnlGradeCard)
        AppendLog("System started.")
    End Sub

    Private Sub RefreshAndAutoConnectCom()
        If modSerial.SerialPort1.IsOpen Then
            Dim stillThere As Boolean = SerialPort.GetPortNames().Contains(modSerial.SerialPort1.PortName)
            If stillThere Then Exit Sub
            Try
                modSerial.SerialPort1.Close()
            Catch
            End Try
            AppendLog("WARNING: " & modSerial.SerialPort1.PortName & " disconnected. Scanning for new port...")
            UpdateModemStatusLabel("", False)
        End If

        Dim currentPorts As String() = SerialPort.GetPortNames()
        Dim currentSet As New HashSet(Of String)(currentPorts)

        If currentSet.SetEquals(_lastKnownPorts) AndAlso cmbPorts.Items.Count > 0 Then
            If Not modSerial.SerialPort1.IsOpen AndAlso cmbPorts.Items.Count > 0 Then
                TryConnectCom(cmbPorts.Items(0).ToString())
            End If
            Return
        End If

        _lastKnownPorts = currentSet

        Dim preferredPorts As String() = {"COM8", "COM4", "COM5", "COM6"}
        cmbPorts.Items.Clear()
        For Each p As String In preferredPorts
            If currentPorts.Contains(p) Then cmbPorts.Items.Add(p)
        Next
        For Each p As String In currentPorts
            If Not preferredPorts.Contains(p) Then cmbPorts.Items.Add(p)
        Next

        If cmbPorts.Items.Count = 0 Then
            AppendLog("No COM ports found. GSM module may not be connected.")
            UpdateModemStatusLabel("", False)
            Return
        End If

        cmbPorts.SelectedIndex = 0
        TryConnectCom(cmbPorts.Items(0).ToString())
    End Sub

    Private Sub TryConnectCom(portName As String)
        If String.IsNullOrWhiteSpace(portName) Then Exit Sub
        Try
            If modSerial.SerialPort1.IsOpen Then modSerial.SerialPort1.Close()
            modSerial.OpenSerial(portName)
            If modSerial.SerialPort1.IsOpen Then
                AppendLog("GSM module auto-connected: " & portName)
                UpdateModemStatusLabel(portName, True)
                If cmbPorts.Items.Contains(portName) Then
                    cmbPorts.SelectedItem = portName
                End If
            Else
                AppendLog("WARNING: Could not open " & portName)
                UpdateModemStatusLabel(portName, False)
            End If
        Catch ex As Exception
            AppendLog("COM connect error (" & portName & "): " & ex.Message)
            UpdateModemStatusLabel(portName, False)
        End Try
    End Sub

    Private Sub UpdateModemStatusLabel(portName As String, connected As Boolean)
        If Me.InvokeRequired Then
            Me.Invoke(Sub() UpdateModemStatusLabel(portName, connected))
            Return
        End If
        If connected Then
            lblModemStatus.Text = "GSM: Connected (" & portName & ")"
            lblModemStatus.ForeColor = clrGreen
        Else
            lblModemStatus.Text = "GSM: Not connected"
            lblModemStatus.ForeColor = clrRed
        End If
    End Sub

    Private Sub tmrComDetect_Tick(sender As Object, e As EventArgs) Handles tmrComDetect.Tick
        Dim currentPorts As New HashSet(Of String)(SerialPort.GetPortNames())
        Dim added As New HashSet(Of String)(currentPorts)
        added.ExceptWith(_lastKnownPorts)
        Dim removed As New HashSet(Of String)(_lastKnownPorts)
        removed.ExceptWith(currentPorts)
        If added.Count > 0 OrElse removed.Count > 0 Then
            Me.Invoke(Sub() RefreshAndAutoConnectCom())
        ElseIf Not modSerial.SerialPort1.IsOpen AndAlso currentPorts.Count > 0 Then
            Me.Invoke(Sub() TryConnectCom(cmbPorts.Items(0).ToString()))
        End If
    End Sub

    Private Sub pnlInsertScroll_MouseWheel(sender As Object, e As MouseEventArgs)
        Dim scrollAmount As Integer = -e.Delta \ 3
        Dim currentY As Integer = -pnlInsertScroll.AutoScrollPosition.Y
        Dim maxScroll As Integer = Math.Max(0,
            pnlInsertScroll.DisplayRectangle.Height - pnlInsertScroll.ClientSize.Height)
        Dim newPos As Integer = Math.Max(0, Math.Min(currentY + scrollAmount, maxScroll))
        pnlInsertScroll.AutoScrollPosition = New Point(0, newPos)
    End Sub

    Private Sub Form1_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        ClockTimer.Stop()
        tmrAutoSend.Stop()
        tmrGridRefresh.Stop()
        tmrComDetect.Stop()
        If modSerial.SerialPort1.IsOpen Then modSerial.SerialPort1.Close()
    End Sub

    Private Sub ClockTimer_Tick(sender As Object, e As EventArgs) Handles ClockTimer.Tick
        Dim newTime As String = DateTime.Now.ToString("hh:mm:ss tt")
        Dim newDate As String = DateTime.Now.ToString("MMMM dd, yyyy")
        If lblTime.Text <> newTime Then lblTime.Text = newTime
        If lblDate.Text <> newDate Then lblDate.Text = newDate
    End Sub

    Private Sub tmrGridRefresh_Tick(sender As Object, e As EventArgs) Handles tmrGridRefresh.Tick
        Try
            Using connExp As MySqlConnection = General.GetConnection()
                connExp.Open()
                Dim sqlExpire As String =
                    "UPDATE subscription_table SET Status = 'Inactive' " &
                    "WHERE SUBSCRIPTION_EXPIRY <= CURDATE() AND Status = 'Active'"
                Using cmdExp As New MySqlCommand(sqlExpire, connExp)
                    cmdExp.ExecuteNonQuery()
                End Using
            End Using

            Dim checkedGrades As New List(Of String)
            For Each kvp In _gradeChecked
                If kvp.Value AndAlso kvp.Key.Tag IsNot Nothing Then checkedGrades.Add(kvp.Key.Tag.ToString())
            Next
            If checkedGrades.Count = 0 Then Return

            Dim gradeFilter As String = String.Join(",", checkedGrades)
            Using conn As MySqlConnection = General.GetConnection()
                conn.Open()
                Dim sql As String =
                "SELECT COUNT(*) AS TOTAL, " &
                "IFNULL(SUM(CASE WHEN a.STATUS >= 1 THEN 1 ELSE 0 END), 0) AS SENT_COUNT, " &
                "IFNULL(SUM(CASE WHEN a.STATUS = 2 THEN 1 ELSE 0 END), 0) AS TIMEOUT_PENDING, " &
                "IFNULL(SUM(CASE WHEN a.TIME_OUT IS NOT NULL THEN 1 ELSE 0 END), 0) AS HAS_TIMEOUT " &
                "FROM attendance_table a " &
                "INNER JOIN student_table s ON a.LRN = s.LRN " &
                "INNER JOIN subscription_table sub ON a.LRN = sub.LRN " &
                "WHERE a.ATTENDANCE_DATE = CURDATE() " &
                "  AND s.YEAR_LEVEL IN (" & gradeFilter & ") " &
                "  AND sub.Status = 'Active' " &
                "  AND sub.SUBSCRIPTION_PLAN <> 'No Subscription'"

                Using cmd As New MySqlCommand(sql, conn)
                    Using reader = cmd.ExecuteReader()
                        If reader.Read() Then
                            Dim newHash As String =
                                reader("TOTAL").ToString() & "|" &
                                reader("SENT_COUNT").ToString() & "|" &
                                reader("TIMEOUT_PENDING").ToString() & "|" &
                                reader("HAS_TIMEOUT").ToString() & "|" &
                                _smsTypeMode
                            If newHash <> _lastGridHash Then
                                _lastGridHash = newHash
                                reader.Close()
                                LoadAttendanceGrid()
                            End If
                        End If
                    End Using
                End Using
            End Using
        Catch
        End Try
    End Sub

    Private Sub BuildFilterRow()
        pnlFilterRow = New Panel() With {
            .BackColor = Color.Transparent,
            .BorderStyle = BorderStyle.None
        }
        studentlistpanel.Controls.Add(pnlFilterRow)

        pnlGradeCard = New Panel() With {
            .BackColor = Color.White,
            .BorderStyle = BorderStyle.None,
            .Tag = 6
        }
        AddHandler pnlGradeCard.Paint, AddressOf PnlGradeCard_Paint
        AddHandler pnlGradeCard.Resize, AddressOf PnlGradeCard_Resize
        pnlFilterRow.Controls.Add(pnlGradeCard)

        Dim pnlGradeHeader As New Panel() With {
            .Name = "pnlGradeHeader",
            .BackColor = clrPrimary,
            .Dock = DockStyle.Top,
            .Height = 22
        }
        pnlGradeCard.Controls.Add(pnlGradeHeader)
        AddHandler pnlGradeHeader.Paint, AddressOf PnlGradeHeader_Paint

        Dim lblGradeTitle As New Label() With {
            .Text = "GRADE LEVEL",
            .Font = New Font("Segoe UI", 6.5F, FontStyle.Bold),
            .ForeColor = Color.White,
            .BackColor = Color.Transparent,
            .AutoSize = False,
            .TextAlign = ContentAlignment.MiddleLeft,
            .Location = New Point(8, 0),
            .Size = New Size(120, 22)
        }
        pnlGradeHeader.Controls.Add(lblGradeTitle)

        lblGradeCount = New Label() With {
            .Name = "lblGradeCount",
            .Text = "13 / 13 selected",
            .Font = New Font("Segoe UI", 6.0F),
            .ForeColor = Color.FromArgb(200, 220, 255),
            .BackColor = Color.Transparent,
            .AutoSize = False,
            .TextAlign = ContentAlignment.MiddleRight,
            .Dock = DockStyle.Right,
            .Width = 90
        }
        pnlGradeHeader.Controls.Add(lblGradeCount)

        Dim pnlGradeBody As New Panel() With {
            .Name = "pnlGradeBody",
            .BackColor = Color.Transparent,
            .Location = New Point(0, 22),
            .Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right Or AnchorStyles.Bottom
        }
        pnlGradeCard.Controls.Add(pnlGradeBody)

        For Each btn As Button In GradeButtons()
            pnlGradeBody.Controls.Add(btn)
        Next
        pnlGradeBody.Controls.Add(lnkSelectAll)
        pnlGradeBody.Controls.Add(lnkDeselectAll)
    End Sub

    Private Sub PnlGradeCard_Paint(sender As Object, e As PaintEventArgs)
        DrawFilterCard(e, DirectCast(sender, Panel))
    End Sub
    Private Sub PnlGradeCard_Resize(sender As Object, e As EventArgs)
        ApplyRoundedRegion(DirectCast(sender, Panel))
    End Sub

    Private Sub DrawFilterCard(e As PaintEventArgs, pnl As Panel)
        Dim radius As Integer = 6
        Dim rect As New Rectangle(0, 0, pnl.Width - 1, pnl.Height - 1)
        Dim path As New GraphicsPath()
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias
        path.AddArc(rect.X, rect.Y, radius * 2, radius * 2, 180, 90)
        path.AddArc(rect.Right - radius * 2, rect.Y, radius * 2, radius * 2, 270, 90)
        path.AddArc(rect.Right - radius * 2, rect.Bottom - radius * 2, radius * 2, radius * 2, 0, 90)
        path.AddArc(rect.X, rect.Bottom - radius * 2, radius * 2, radius * 2, 90, 90)
        path.CloseFigure()
        e.Graphics.FillPath(New SolidBrush(Color.White), path)
        Using bp As New Pen(clrBorder, 1.0F)
            e.Graphics.DrawPath(bp, path)
        End Using
    End Sub

    Private Sub PnlGradeHeader_Paint(sender As Object, e As PaintEventArgs)
        DrawCardHeader(e, DirectCast(sender, Panel))
    End Sub

    Private Sub DrawCardHeader(e As PaintEventArgs, pnl As Panel)
        Dim g As Graphics = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias
        g.FillRectangle(New SolidBrush(clrPrimary), 0, 0, pnl.Width, pnl.Height)
        Using ap As New Pen(Color.FromArgb(40, 255, 255, 255), 1)
            g.DrawLine(ap, 0, pnl.Height - 1, pnl.Width, pnl.Height - 1)
        End Using
    End Sub

    Private Sub OpenSerial()
        If cmbPorts.Text = "" Then Exit Sub
        modSerial.OpenSerial(cmbPorts.Text)
        If modSerial.SerialPort1.IsOpen Then
            AppendLog("Serial port opened: " & cmbPorts.Text)
            UpdateModemStatusLabel(cmbPorts.Text, True)
        Else
            UpdateModemStatusLabel(cmbPorts.Text, False)
        End If
    End Sub

    Private Sub cmbPorts_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbPorts.SelectedIndexChanged
        If Not _isInitializing Then
            TryConnectCom(cmbPorts.Text)
        End If
    End Sub

    Private Sub modSerial_DataReceived(data As String)
        Me.Invoke(Sub()
                      AppendLog("From Arduino: " & data)
                      If data.Trim().ToUpper().Contains("SMS_OK") OrElse data.Trim().ToUpper().Contains("+CMGS") Then
                          AppendLog("SMS delivery confirmed by Arduino.")
                      End If
                  End Sub)
    End Sub

    Private Sub LoadAttendanceModeSetting()
        Try
            Dim sql As String = "SELECT FILE_PATH FROM settings_table WHERE SETTING_KEY = 'attendance_mode' ORDER BY SETTING_ID DESC LIMIT 1"
            Dim result As Object = General.FetchScalar(sql)
            If result IsNot Nothing Then
                Dim savedMode As String = result.ToString().Trim().ToUpper()
                If savedMode = "MANUAL" Then
                    SetManualMode()
                Else
                    SetAutoMode()
                End If
            Else
                SetAutoMode()
            End If
        Catch ex As Exception
            AppendLog("Load attendance mode error: " & ex.Message)
            SetAutoMode()
        End Try
    End Sub

    Private Sub SaveAttendanceMode(value As String)
        Try
            Dim sql As String = "INSERT INTO settings_table (SETTING_KEY, FILE_PATH) VALUES ('subscription_mode', @val) " &
                                "ON DUPLICATE KEY UPDATE FILE_PATH = @val"
            Dim params As New Dictionary(Of String, Object) From {{"@val", value}}
            General.ExecuteQuery(sql, params)
        Catch ex As Exception
            AppendLog("Save attendance mode error: " & ex.Message)
        End Try
    End Sub

    Private Sub SetSmsTimeInMode()
        _smsTypeMode = "TIMEIN"
        BtnSmsTimeIn.BackColor = clrPrimary
        BtnSmsTimeIn.ForeColor = Color.White
        BtnSmsTimeBoth.BackColor = Color.FromArgb(226, 232, 240)
        BtnSmsTimeBoth.ForeColor = clrSubFg
        BtnSmsTimeIn.Invalidate()
        BtnSmsTimeBoth.Invalidate()
        ApplyRoundedButton(BtnSmsTimeIn)
        ApplyRoundedButton(BtnSmsTimeBoth)
        If Not _isInitializing Then
            SaveSmsTypeMode("TIMEIN")
            AppendLog("=== SMS Type → Time-In Only ===")
        End If
    End Sub

    Private Sub SetSmsTimeBothMode()
        _smsTypeMode = "BOTH"
        BtnSmsTimeBoth.BackColor = Color.FromArgb(234, 88, 12)
        BtnSmsTimeBoth.ForeColor = Color.White
        BtnSmsTimeIn.BackColor = Color.FromArgb(226, 232, 240)
        BtnSmsTimeIn.ForeColor = clrSubFg
        BtnSmsTimeIn.Invalidate()
        BtnSmsTimeBoth.Invalidate()
        ApplyRoundedButton(BtnSmsTimeIn)
        ApplyRoundedButton(BtnSmsTimeBoth)
        If Not _isInitializing Then
            SaveSmsTypeMode("BOTH")
            AppendLog("=== SMS Type → Time-In & Time-Out ===")
        End If
    End Sub

    Private Sub SaveSmsTypeMode(value As String)
        Try
            Dim sql As String =
                "INSERT INTO settings_table (SETTING_KEY, FILE_PATH) VALUES ('sms_mode', @val) " &
                "ON DUPLICATE KEY UPDATE FILE_PATH = @val"
            Dim params As New Dictionary(Of String, Object) From {{"@val", value}}
            General.ExecuteQuery(sql, params)
        Catch ex As Exception
            AppendLog("Save SMS type mode error: " & ex.Message)
        End Try
    End Sub

    Private Sub LoadSmsTypeMode()
        Try
            Dim sql As String =
                "SELECT FILE_PATH FROM settings_table WHERE SETTING_KEY = 'sms_mode' ORDER BY SETTING_ID DESC LIMIT 1"
            Dim result As Object = General.FetchScalar(sql)
            If result IsNot Nothing AndAlso result.ToString().Trim().ToUpper() = "BOTH" Then
                SetSmsTimeBothMode()
            Else
                SetSmsTimeInMode()
            End If
        Catch ex As Exception
            AppendLog("Load SMS type mode error: " & ex.Message)
            SetSmsTimeInMode()
        End Try
    End Sub

    Private Function GradeButtons() As Button()
        Return New Button() {chkKinder,
                             chkGrade1, chkGrade2, chkGrade3, chkGrade4, chkGrade5, chkGrade6,
                             chkGrade7, chkGrade8, chkGrade9, chkGrade10, chkGrade11, chkGrade12}
    End Function

    Private Sub WireGradeFilterEvents()
        For Each btn As Button In GradeButtons()
            _gradeChecked(btn) = True
            ApplyGradePillStyle(btn, True)
            AddHandler btn.Paint, AddressOf GradePill_Paint
            AddHandler btn.Click, AddressOf GradePill_Click
            AddHandler btn.MouseEnter, AddressOf GradePill_MouseEnter
            AddHandler btn.MouseLeave, AddressOf GradePill_MouseLeave
            btn.FlatStyle = FlatStyle.Flat
            btn.FlatAppearance.BorderSize = 0
            btn.FlatAppearance.BorderColor = Color.Empty
            btn.FlatAppearance.MouseOverBackColor = Color.Empty
            btn.FlatAppearance.MouseDownBackColor = Color.Empty
            btn.UseVisualStyleBackColor = False
            ApplyRoundedButton(btn)
        Next
        UpdateGradeCountBadge()
    End Sub

    Private Sub ApplyGradePillStyle(btn As Button, isChecked As Boolean)
        btn.BackColor = If(isChecked, clrPrimary, Color.FromArgb(244, 246, 251))
        btn.ForeColor = If(isChecked, Color.White, Color.FromArgb(154, 163, 191))
    End Sub

    Private Sub GradePill_Paint(sender As Object, e As PaintEventArgs)
        Dim btn As Button = DirectCast(sender, Button)
        Dim isOn As Boolean = If(_gradeChecked.TryGetValue(btn, Nothing), _gradeChecked(btn), True)
        DrawPillButton(e, btn, btn.BackColor, btn.ForeColor, If(isOn, Color.Empty, clrBorder))
    End Sub

    Private Sub GradePill_Click(sender As Object, e As EventArgs)
        Dim btn As Button = DirectCast(sender, Button)
        Dim current As Boolean = True
        _gradeChecked.TryGetValue(btn, current)
        Dim nowOn As Boolean = Not current
        _gradeChecked(btn) = nowOn
        ApplyGradePillStyle(btn, nowOn)
        btn.Invalidate()
        UpdateGradeCountBadge()
        LoadAttendanceGrid()
    End Sub

    Private Sub GradePill_MouseEnter(sender As Object, e As EventArgs)
        Dim btn As Button = DirectCast(sender, Button)
        Dim isOn As Boolean = True
        _gradeChecked.TryGetValue(btn, isOn)
        btn.BackColor = If(isOn, Color.FromArgb(18, 80, 150), clrPrimaryMid)
        btn.Invalidate()
    End Sub

    Private Sub GradePill_MouseLeave(sender As Object, e As EventArgs)
        Dim btn As Button = DirectCast(sender, Button)
        Dim isOn As Boolean = True
        _gradeChecked.TryGetValue(btn, isOn)
        ApplyGradePillStyle(btn, isOn)
        btn.Invalidate()
    End Sub

    Private Sub UpdateGradeCountBadge()
        If lblGradeCount Is Nothing Then Exit Sub
        Dim count As Integer = _gradeChecked.Values.Where(Function(v) v).Count()
        lblGradeCount.Text = count & " / 13 selected"
    End Sub

    Private Sub lnkSelectAll_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles lnkSelectAll.LinkClicked
        For Each btn As Button In _gradeChecked.Keys.ToList()
            _gradeChecked(btn) = True
            ApplyGradePillStyle(btn, True)
            btn.Invalidate()
        Next
        UpdateGradeCountBadge()
        LoadAttendanceGrid()
    End Sub

    Private Sub lnkDeselectAll_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles lnkDeselectAll.LinkClicked
        For Each btn As Button In _gradeChecked.Keys.ToList()
            _gradeChecked(btn) = False
            ApplyGradePillStyle(btn, False)
            btn.Invalidate()
        Next
        UpdateGradeCountBadge()
        LoadAttendanceGrid()
    End Sub

    Private Sub tmrAutoSend_Tick(sender As Object, e As EventArgs) Handles tmrAutoSend.Tick
        If Not _isAutoMode Then Exit Sub

        Dim checkedGrades As New List(Of Integer)
        For Each kvp In _gradeChecked
            If kvp.Value AndAlso kvp.Key.Tag IsNot Nothing Then
                checkedGrades.Add(Convert.ToInt32(kvp.Key.Tag))
            End If
        Next

        If checkedGrades.Count = 0 Then
            AppendLog("AUTO tick: No grade levels selected — skipped.")
            Exit Sub
        End If

        Dim isTimeInOnly As Boolean = (_smsTypeMode = "TIMEIN")
        Dim isTimeInOut As Boolean = (_smsTypeMode = "BOTH")

        AppendLog("AUTO tick — SMS mode: " & _smsTypeMode &
                  " | Grades: " & String.Join(",", checkedGrades))

        Dim sendCb As Action(Of Integer, String, String, String, String) =
            Sub(aID, phone, msg, name, mtype)
                SendSMSAndUpdate(aID, phone, msg, name, mtype)
            End Sub

        modSMSAuto.ProcessAutoSend(
            AddressOf AppendLog,
            AddressOf BuildMessage,
            sendCb,
            isTimeInOnly,
            isTimeInOut,
            checkedGrades,
            tmrAutoSend)

        If isTimeInOut Then
            modSMSAuto.PromoteTimedOutRecords(AddressOf AppendLog, checkedGrades)
            modSMSAuto.ProcessAutoSendTimeOut(
                AddressOf AppendLog,
                AddressOf BuildMessage,
                sendCb,
                checkedGrades,
                tmrAutoSend)
        Else
            AppendLog("AUTO tick: Time-Out SMS skipped (Time-In Only mode active).")
        End If
    End Sub

    Private Sub dgv_attendance_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgv_attendance.CellClick
        If e.RowIndex < 0 OrElse _isAutoMode Then Exit Sub
        Dim row As DataGridViewRow = dgv_attendance.Rows(e.RowIndex)
        Try
            selectedAttendanceID = Convert.ToInt32(row.Cells("ATTENDANCE_ID").Value)
        Catch
            selectedAttendanceID = -1
        End Try
        Try
            selectedLRN = row.Cells("colLRN").Value.ToString()
            selectedStudentName = row.Cells("colName").Value.ToString()
        Catch
            Exit Sub
        End Try
        Try
            Dim sql As String = "SELECT GUARDIAN_NUMBER FROM student_table WHERE LRN = @lrn"
            Dim params As New Dictionary(Of String, Object) From {{"@lrn", selectedLRN}}
            Dim result As Object = General.FetchScalar(sql, params)
            selectedGuardianNumber = If(result IsNot Nothing, result.ToString(), "")
        Catch ex As Exception
            AppendLog("Guardian lookup error: " & ex.Message)
        End Try
        btnsendSMS.Enabled = True
    End Sub

    ' ══════════════════════════════════════════════════════════════════
    '  GET MESSAGE TYPE  ← FIXED
    '  STATUS 0  + no TIME_OUT  → TIMEIN
    '  STATUS 1  + TIME_OUT     → TIMEOUT  (manual skips auto-promote)
    '  STATUS 2                 → TIMEOUT  (already promoted by auto)
    '  anything else            → NONE
    ' ══════════════════════════════════════════════════════════════════
    Private Function GetMessageType(attendanceID As Integer) As String
        Try
            Dim sql As String =
                "SELECT TIME_IN, TIME_OUT, STATUS FROM attendance_table WHERE ATTENDANCE_ID = @id"
            Dim params As New Dictionary(Of String, Object) From {{"@id", attendanceID}}
            Dim dt As DataTable = General.FetchData(sql, params)

            If dt.Rows.Count > 0 Then
                Dim row As DataRow = dt.Rows(0)
                Dim status As Integer = Convert.ToInt32(row("STATUS"))
                Dim hasTimeOut As Boolean =
                    row("TIME_OUT") IsNot Nothing AndAlso
                    Not IsDBNull(row("TIME_OUT")) AndAlso
                    row("TIME_OUT").ToString() <> ""

                Select Case status
                    Case 0
                        ' Only offer Time-In if student hasn't timed out yet
                        Return If(Not hasTimeOut, "TIMEIN", "NONE")
                    Case 1
                        ' Time-In SMS sent. If BOTH mode and TIME_OUT exists → send Timeout SMS
                        If _smsTypeMode = "BOTH" AndAlso hasTimeOut Then
                            Return "TIMEOUT"
                        End If
                        Return "NONE"
                    Case 2
                        ' Promoted by auto-promote. Ready for Timeout SMS in BOTH mode.
                        If _smsTypeMode = "BOTH" Then Return "TIMEOUT"
                        Return "NONE"
                    Case 3
                        ' All done
                        Return "NONE"
                    Case Else
                        Return "NONE"
                End Select
            End If
        Catch ex As Exception
            AppendLog("GetMessageType error: " & ex.Message)
        End Try
        Return "NONE"
    End Function

    Private Function LoadSmsTemplateFromDb(key As String) As String
        Try
            Dim sql As String =
                "SELECT FILE_PATH FROM settings_table WHERE SETTING_KEY = @key LIMIT 1"
            Dim p As New Dictionary(Of String, Object) From {{"@key", key}}
            Dim obj As Object = General.FetchScalar(sql, p)
            If obj IsNot Nothing AndAlso Not IsDBNull(obj) Then
                Dim v As String = obj.ToString().Trim()
                If v <> "" Then Return v
            End If
        Catch ex As Exception
            AppendLog("Template load error: " & ex.Message)
        End Try
        Return Settings.GetDefaultTemplate(key)
    End Function

    Private Function BuildMessage(attendanceID As Integer, studentName As String, msgType As String) As String
        Dim timeStr As String = ""
        Dim dateStr As String = ""
        Try
            Dim sql As String =
                "SELECT TIME_IN, TIME_OUT, ATTENDANCE_DATE " &
                "FROM attendance_table WHERE ATTENDANCE_ID = @id"
            Dim params As New Dictionary(Of String, Object) From {{"@id", attendanceID}}
            Dim dt As DataTable = General.FetchData(sql, params)
            If dt.Rows.Count > 0 Then
                Dim row As DataRow = dt.Rows(0)
                dateStr = Convert.ToDateTime(row("ATTENDANCE_DATE")).ToString("MMMM dd, yyyy")
                If msgType = "TIMEOUT" Then
                    Dim rawOut As Object = row("TIME_OUT")
                    timeStr = If(rawOut IsNot Nothing AndAlso Not IsDBNull(rawOut),
                                 FormatTime(rawOut.ToString()),
                                 DateTime.Now.ToString("hh:mm tt"))
                Else
                    timeStr = FormatTime(row("TIME_IN").ToString())
                End If
            End If
        Catch ex As Exception
            AppendLog("BuildMessage DB error: " & ex.Message)
            timeStr = DateTime.Now.ToString("hh:mm tt")
            dateStr = DateTime.Now.ToString("MMMM dd, yyyy")
        End Try

        Dim templateKey As String = If(msgType = "TIMEOUT", "sms_timeout_template", "sms_timein_template")
        Dim template As String = LoadSmsTemplateFromDb(templateKey)
        template = template.Replace("{STUDENT_NAME}", studentName)
        template = template.Replace("{TIME}", timeStr)
        template = template.Replace("{DATE}", dateStr)
        Return template
    End Function

    Private Sub SendSMSAndUpdate(attendanceID As Integer, phone As String,
                                  message As String, studentName As String,
                                  msgType As String)
        If Not modSerial.SerialPort1.IsOpen Then
            AppendLog("WARNING: GSM module not connected. Attempting to reconnect...")
            RefreshAndAutoConnectCom()
            If Not modSerial.SerialPort1.IsOpen Then
                AppendLog("FAILED: Could not open any serial port.")
                MessageBox.Show("GSM module not connected. Please check that your device is plugged in.")
                Exit Sub
            End If
        End If

        Dim rawResponse As String = ""
        Dim success As Boolean = modSerial.SendSMS(phone, message, rawResponse)

        If success Then
            AppendLog("SMS sent to guardian of " & studentName & " (" & phone & ")")
            AppendLog("Message: " & message)
            AppendLog("Modem response: " & rawResponse)
            If msgType = "TIMEOUT" Then
                UpdateStatusTimeOut(attendanceID)
            Else
                UpdateStatusTimeIn(attendanceID)
            End If
            LoadAttendanceGrid()
        Else
            Dim failReason As String = If(String.IsNullOrWhiteSpace(rawResponse), "Send failed", rawResponse)
            AppendLog("FAILED to send SMS for " & studentName & " — " & failReason)
            RecordSmsFailure(attendanceID, failReason)
        End If
    End Sub

    ' ══════════════════════════════════════════════════════════════════
    '  MANUAL SEND BUTTON  ← FIXED
    '  Promotes STATUS 1 → 2 inline before sending timeout SMS so that
    '  UpdateStatusTimeOut (WHERE STATUS = 2) always finds the record.
    ' ══════════════════════════════════════════════════════════════════
    Private Sub BtnSendSms_Click(sender As Object, e As EventArgs) Handles btnsendSMS.Click
        If _isAutoMode Then
            AppendLog("Switch to Manual mode to use this button.")
            Exit Sub
        End If

        If selectedAttendanceID = -1 Then
            MessageBox.Show("Please select a student row first.")
            Exit Sub
        End If

        Dim msgType As String = GetMessageType(selectedAttendanceID)

        AppendLog("MANUAL: Selected ID=" & selectedAttendanceID &
                  " | Student=" & selectedStudentName &
                  " | Resolved msgType=" & msgType &
                  " | SMS mode=" & _smsTypeMode)

        If msgType = "NONE" Then
            MessageBox.Show("No pending SMS for the selected student." & vbCrLf & vbCrLf &
                            "This means the SMS was already sent, or the student " &
                            "timed out before the Time-In SMS was sent.",
                            "Nothing to Send", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        If selectedGuardianNumber = "" Then
            MessageBox.Show("No guardian number on file for this student.")
            Exit Sub
        End If

        ' ── KEY FIX: promote STATUS 1 → 2 before sending timeout SMS ─
        ' Manual flow never calls PromoteTimedOutRecords, so we do it
        ' inline here. Without this, UpdateStatusTimeOut's WHERE STATUS=2
        ' never matches and the record stays at STATUS=1 forever.
        If msgType = "TIMEOUT" Then
            Try
                Dim promoteSql As String =
                    "UPDATE attendance_table SET STATUS = 2 " &
                    "WHERE ATTENDANCE_ID = @id AND STATUS = 1 AND TIME_OUT IS NOT NULL"
                Dim promoteParams As New Dictionary(Of String, Object) From {{"@id", selectedAttendanceID}}
                General.ExecuteQuery(promoteSql, promoteParams)
                AppendLog("MANUAL: Promoted ID " & selectedAttendanceID &
                          " STATUS 1 → 2 before timeout send.")
            Catch ex As Exception
                AppendLog("MANUAL: Promote error — " & ex.Message)
            End Try
        End If

        Dim message As String = BuildMessage(selectedAttendanceID, selectedStudentName, msgType)

        AppendLog("MANUAL: Sending " & msgType & " SMS to " &
                  selectedStudentName & " (" & selectedGuardianNumber & ")")

        Dim capturedID As Integer = selectedAttendanceID
        Dim capturedPhone As String = selectedGuardianNumber
        Dim capturedName As String = selectedStudentName
        Dim capturedMsg As String = message
        Dim capturedType As String = msgType

        selectedAttendanceID = -1
        selectedStudentName = ""
        selectedGuardianNumber = ""
        selectedLRN = ""
        btnsendSMS.Enabled = False

        Task.Run(Sub()
                     SendSMSAndUpdate(capturedID, capturedPhone, capturedMsg, capturedName, capturedType)
                 End Sub)
    End Sub

    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        LoadAttendanceGrid() : AppendLog("Grid refreshed.")
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        lbLogs.Items.Clear()
    End Sub

    Private Sub txtInsertLRN_Leave(sender As Object, e As EventArgs)
        Dim lrn As String = txtInsertLRN.Text.Trim()
        If String.IsNullOrWhiteSpace(lrn) Then Return
        Try
            Dim sql As String = "SELECT STUDENT_NAME, GUARDIAN_NAME, GUARDIAN_NUMBER FROM student_table WHERE LRN = @lrn LIMIT 1"
            Dim params As New Dictionary(Of String, Object) From {{"@lrn", lrn}}
            Dim dt As DataTable = General.FetchData(sql, params)
            If dt.Rows.Count > 0 Then
                Dim row As DataRow = dt.Rows(0)
                txtInsertStudentName.Text = row("STUDENT_NAME").ToString()
                txtInsertGuardianName.Text = row("GUARDIAN_NAME").ToString()
                txtInsertGuardianNumber.Text = row("GUARDIAN_NUMBER").ToString()
                AppendLog("Autofilled: LRN " & lrn)
                CheckAndShowExistingSubscription(lrn)
            End If
        Catch ex As Exception
            AppendLog("Autofill error: " & ex.Message)
        End Try
    End Sub

    Private Sub CheckAndShowExistingSubscription(lrn As String)
        Try
            Dim sqlCheck As String =
                "SELECT SUBSCRIPTION_PLAN, SUBSCRIPTION_START, SUBSCRIPTION_EXPIRY " &
                "FROM subscription_table " &
                "WHERE LRN = @lrn AND Status = 'Active' " &
                "  AND SUBSCRIPTION_PLAN <> 'No Subscription' " &
                "ORDER BY SUBSCRIPTION_EXPIRY DESC LIMIT 1"
            Dim p As New Dictionary(Of String, Object) From {{"@lrn", lrn}}
            Dim dt As DataTable = General.FetchData(sqlCheck, p)

            If dt.Rows.Count > 0 Then
                Dim row As DataRow = dt.Rows(0)
                Dim plan As String = row("SUBSCRIPTION_PLAN").ToString()
                Dim startD As String = Convert.ToDateTime(row("SUBSCRIPTION_START")).ToString("MMMM dd, yyyy")
                Dim expiryD As String = Convert.ToDateTime(row("SUBSCRIPTION_EXPIRY")).ToString("MMMM dd, yyyy")

                MsgBox("This student already has an ACTIVE subscription!" & vbCrLf & vbCrLf &
                       "Plan       : " & plan & vbCrLf &
                       "Started    : " & startD & vbCrLf &
                       "Expires on : " & expiryD & vbCrLf & vbCrLf &
                       "If you save now, the existing subscription will be EXTENDED." & vbCrLf &
                       "To renew an expired subscription, use the 'Subscriptions' manager.",
                       MsgBoxStyle.Information, "Active Subscription Found")
            End If
        Catch ex As Exception
            AppendLog("Subscription check error: " & ex.Message)
        End Try
    End Sub

    Private Sub btnInsertSave_Click(sender As Object, e As EventArgs)
        Dim lrn As String = txtInsertLRN.Text.Trim()
        Dim studentName As String = txtInsertStudentName.Text.Trim()
        Dim guardianName As String = txtInsertGuardianName.Text.Trim()
        Dim guardianNumber As String = txtInsertGuardianNumber.Text.Trim()

        If String.IsNullOrWhiteSpace(lrn) Then
            MsgBox("Please enter the LRN.", MsgBoxStyle.Exclamation, "Missing Field")
            txtInsertLRN.Focus() : Return
        End If
        If String.IsNullOrWhiteSpace(studentName) Then
            MsgBox("Please enter the student name.", MsgBoxStyle.Exclamation, "Missing Field")
            txtInsertStudentName.Focus() : Return
        End If
        If String.IsNullOrWhiteSpace(guardianName) Then
            MsgBox("Please enter the guardian name.", MsgBoxStyle.Exclamation, "Missing Field")
            txtInsertGuardianName.Focus() : Return
        End If
        If String.IsNullOrWhiteSpace(guardianNumber) Then
            MsgBox("Please enter the guardian number.", MsgBoxStyle.Exclamation, "Missing Field")
            txtInsertGuardianNumber.Focus() : Return
        End If

        Dim planMap As New Dictionary(Of String, Integer) From {
            {"1 MONTH", 1}, {"3 MONTHS", 3}, {"10 MONTHS", 10}
        }
        Dim planName As String = If(cmbInsertPlan.SelectedItem IsNot Nothing,
                                    cmbInsertPlan.SelectedItem.ToString().Trim(), "")
        If String.IsNullOrWhiteSpace(planName) OrElse Not planMap.ContainsKey(planName) Then
            MsgBox("Please select a subscription plan.", MsgBoxStyle.Exclamation, "Missing Field")
            cmbInsertPlan.Focus() : Return
        End If
        Dim monthsToAdd As Integer = planMap(planName)

        Try
            Using conn As MySqlConnection = General.GetConnection()
                conn.Open()
                Using tx As MySqlTransaction = conn.BeginTransaction()
                    Try
                        Dim sqlStudent As String =
                            "INSERT INTO student_table (LRN, STUDENT_NAME, GUARDIAN_NAME, GUARDIAN_NUMBER) " &
                            "VALUES (@lrn, @sname, @gname, @gnum) ON DUPLICATE KEY UPDATE " &
                            "STUDENT_NAME=VALUES(STUDENT_NAME), " &
                            "GUARDIAN_NAME=VALUES(GUARDIAN_NAME), " &
                            "GUARDIAN_NUMBER=VALUES(GUARDIAN_NUMBER)"
                        Using cmd As New MySqlCommand(sqlStudent, conn, tx)
                            cmd.Parameters.AddWithValue("@lrn", lrn)
                            cmd.Parameters.AddWithValue("@sname", studentName)
                            cmd.Parameters.AddWithValue("@gname", guardianName)
                            cmd.Parameters.AddWithValue("@gnum", guardianNumber)
                            cmd.ExecuteNonQuery()
                        End Using

                        Dim existingSubId As Integer = -1
                        Dim existingExpiry As Date = Date.MinValue
                        Dim existingStart As Date = Date.MinValue
                        Dim existingPlan As String = ""

                        Dim sqlCheck As String =
                            "SELECT SUBSCRIPTION_ID, SUBSCRIPTION_START, SUBSCRIPTION_EXPIRY, SUBSCRIPTION_PLAN " &
                            "FROM subscription_table " &
                            "WHERE LRN = @lrn AND Status = 'Active' " &
                            "  AND SUBSCRIPTION_PLAN <> 'No Subscription' " &
                            "ORDER BY SUBSCRIPTION_EXPIRY DESC LIMIT 1"
                        Using cmd As New MySqlCommand(sqlCheck, conn, tx)
                            cmd.Parameters.AddWithValue("@lrn", lrn)
                            Using rdr = cmd.ExecuteReader()
                                If rdr.Read() Then
                                    existingSubId = Convert.ToInt32(rdr("SUBSCRIPTION_ID"))
                                    existingExpiry = Convert.ToDateTime(rdr("SUBSCRIPTION_EXPIRY"))
                                    existingStart = Convert.ToDateTime(rdr("SUBSCRIPTION_START"))
                                    existingPlan = rdr("SUBSCRIPTION_PLAN").ToString()
                                End If
                            End Using
                        End Using

                        If existingSubId > 0 Then
                            Dim isSamePlan As Boolean = String.Equals(existingPlan.Trim(),
                                                                      planName.Trim(),
                                                                      StringComparison.OrdinalIgnoreCase)
                            If isSamePlan Then
                                tx.Rollback()
                                MsgBox("This student already has an ACTIVE """ & existingPlan & """ subscription!" & vbCrLf & vbCrLf &
                                       "Started    : " & existingStart.ToString("MMMM dd, yyyy") & vbCrLf &
                                       "Expires on : " & existingExpiry.ToString("MMMM dd, yyyy") & vbCrLf & vbCrLf &
                                       "No changes were made." & vbCrLf &
                                       "To add more months, select a plan from the Subscription Manager (Renew), " &
                                       "or choose a different plan here to extend.",
                                       MsgBoxStyle.Exclamation, "Duplicate Subscription")
                                Return
                            End If

                            Dim confirmResult As MsgBoxResult =
                                MsgBox("This student has an ACTIVE """ & existingPlan & """ subscription" & vbCrLf &
                                       "that expires on " & existingExpiry.ToString("MMMM dd, yyyy") & "." & vbCrLf & vbCrLf &
                                       "Do you want to EXTEND it by " & monthsToAdd & " month(s) with plan """ & planName & """?" & vbCrLf &
                                       "New expiry will be: " & existingExpiry.AddMonths(monthsToAdd).ToString("MMMM dd, yyyy"),
                                       MsgBoxStyle.YesNo Or MsgBoxStyle.Question, "Extend Subscription?")

                            If confirmResult <> MsgBoxResult.Yes Then
                                tx.Rollback()
                                Return
                            End If

                            Dim newExpiry As Date = existingExpiry.AddMonths(monthsToAdd)
                            Dim sqlExtend As String =
                                "UPDATE subscription_table " &
                                "SET SUBSCRIPTION_EXPIRY = @newExpiry, " &
                                "    SUBSCRIPTION_PLAN   = @plan, " &
                                "    Status = 'Active' " &
                                "WHERE SUBSCRIPTION_ID = @subId"
                            Using cmd As New MySqlCommand(sqlExtend, conn, tx)
                                cmd.Parameters.AddWithValue("@newExpiry", newExpiry)
                                cmd.Parameters.AddWithValue("@plan", planName)
                                cmd.Parameters.AddWithValue("@subId", existingSubId)
                                cmd.ExecuteNonQuery()
                            End Using

                            tx.Commit()
                            AppendLog("Subscription EXTENDED — LRN: " & lrn &
                                      " | Added: " & monthsToAdd & " month(s)" &
                                      " | Old expiry: " & existingExpiry.ToString("MMM dd, yyyy") &
                                      " → New expiry: " & newExpiry.ToString("MMM dd, yyyy"))
                            MsgBox("Subscription extended successfully!" & vbCrLf & vbCrLf &
                                   "Student          : " & studentName & vbCrLf &
                                   "Plan added       : " & planName & vbCrLf &
                                   "Started          : " & existingStart.ToString("MMMM dd, yyyy") & vbCrLf &
                                   "Previous expiry  : " & existingExpiry.ToString("MMMM dd, yyyy") & vbCrLf &
                                   "New expiry       : " & newExpiry.ToString("MMMM dd, yyyy"),
                                   MsgBoxStyle.Information, "Extended")
                        Else
                            Dim startDate As Date = Date.Today
                            Dim expiryDate As Date = Date.Today.AddMonths(monthsToAdd)

                            Using cmd As New MySqlCommand(
                                "DELETE FROM subscription_table WHERE LRN = @lrn", conn, tx)
                                cmd.Parameters.AddWithValue("@lrn", lrn)
                                cmd.ExecuteNonQuery()
                            End Using

                            Using cmd As New MySqlCommand(
                                "INSERT INTO subscription_table " &
                                "(LRN, SUBSCRIPTION_PLAN, SUBSCRIPTION_START, SUBSCRIPTION_EXPIRY, Status) " &
                                "VALUES (@lrn, @plan, @start, @expiry, 'Active')", conn, tx)
                                cmd.Parameters.AddWithValue("@lrn", lrn)
                                cmd.Parameters.AddWithValue("@plan", planName)
                                cmd.Parameters.AddWithValue("@start", startDate)
                                cmd.Parameters.AddWithValue("@expiry", expiryDate)
                                cmd.ExecuteNonQuery()
                            End Using

                            tx.Commit()
                            AppendLog("Subscription saved — LRN: " & lrn &
                                      " | Plan: " & planName &
                                      " | Start: " & startDate.ToString("MMM dd, yyyy") &
                                      " | Expiry: " & expiryDate.ToString("MMM dd, yyyy") &
                                      " | Status: Active")
                            MsgBox("Subscription saved successfully!" & vbCrLf & vbCrLf &
                                   "Student    : " & studentName & vbCrLf &
                                   "Plan       : " & planName & vbCrLf &
                                   "Start date : " & startDate.ToString("MMMM dd, yyyy") & vbCrLf &
                                   "Expiry date: " & expiryDate.ToString("MMMM dd, yyyy") & vbCrLf &
                                   "Status     : Active",
                                   MsgBoxStyle.Information, "Success")
                        End If

                        ClearInsertFields()
                        LoadAttendanceGrid()

                    Catch exInner As Exception
                        tx.Rollback()
                        Throw
                    End Try
                End Using
            End Using
        Catch ex As Exception
            AppendLog("Save error: " & ex.Message)
            MsgBox("Failed to save: " & ex.Message, MsgBoxStyle.Critical, "Error")
        End Try
    End Sub

    Private Sub btnInsertCancel_Click(sender As Object, e As EventArgs)
        ClearInsertFields()
    End Sub

    Private Sub ClearInsertFields()
        txtInsertLRN.Clear() : txtInsertStudentName.Clear()
        txtInsertGuardianName.Clear() : txtInsertGuardianNumber.Clear()
        If cmbInsertPlan.Items.Count > 0 Then cmbInsertPlan.SelectedIndex = 0
    End Sub

    Private Sub btnViewSubscriptions_Click(sender As Object, e As EventArgs)
        ShowSubscriptionsOverlay(False)
    End Sub

    Private Sub ShowSubscriptionsOverlay(Optional startOnExpired As Boolean = False)
        Dim snapBmp As New Bitmap(Me.ClientSize.Width, Me.ClientSize.Height)
        Me.DrawToBitmap(snapBmp, New Rectangle(0, 0, Me.ClientSize.Width, Me.ClientSize.Height))

        Using g As Graphics = Graphics.FromImage(snapBmp)
            Using tint As New SolidBrush(Color.FromArgb(170, 10, 20, 40))
                g.FillRectangle(tint, 0, 0, snapBmp.Width, snapBmp.Height)
            End Using
        End Using

        Dim overlay As New Panel() With {
            .Size = Me.ClientSize,
            .Location = New Point(0, 0),
            .BackColor = Color.Black
        }
        SetDoubleBuffered(overlay)
        AddHandler overlay.Paint, Sub(s2, ev2) ev2.Graphics.DrawImage(snapBmp, 0, 0)

        Me.Controls.Add(overlay)
        overlay.BringToFront()

        Dim modal As New Panel() With {
            .BackColor = Color.White,
            .Size = New Size(CInt(Me.ClientSize.Width * 0.88), CInt(Me.ClientSize.Height * 0.88)),
            .Tag = 10
        }
        modal.Location = New Point((Me.ClientSize.Width - modal.Width) \ 2,
                                   (Me.ClientSize.Height - modal.Height) \ 2)
        SetDoubleBuffered(modal)
        overlay.Controls.Add(modal)

        AddHandler modal.Paint, Sub(s2, ev2)
                                    Dim pnl As Panel = DirectCast(s2, Panel)
                                    Dim g As Graphics = ev2.Graphics
                                    g.SmoothingMode = SmoothingMode.AntiAlias
                                    Dim radius As Integer = 10
                                    Dim rect As New Rectangle(0, 0, pnl.Width - 1, pnl.Height - 1)
                                    Dim path As New GraphicsPath()
                                    path.AddArc(rect.X, rect.Y, radius * 2, radius * 2, 180, 90)
                                    path.AddArc(rect.Right - radius * 2, rect.Y, radius * 2, radius * 2, 270, 90)
                                    path.AddArc(rect.Right - radius * 2, rect.Bottom - radius * 2, radius * 2, radius * 2, 0, 90)
                                    path.AddArc(rect.X, rect.Bottom - radius * 2, radius * 2, radius * 2, 90, 90)
                                    path.CloseFigure()
                                    g.FillRectangle(Brushes.White, 0, 0, pnl.Width, pnl.Height)
                                    g.FillPath(Brushes.White, path)
                                    Using bp As New Pen(clrBorder, 1.0F)
                                        g.DrawPath(bp, path)
                                    End Using
                                End Sub

        AddHandler modal.Resize, Sub(s2, ev2)
                                     Dim pnl As Panel = DirectCast(s2, Panel)
                                     If pnl.Width <= 0 OrElse pnl.Height <= 0 Then Exit Sub
                                     Dim r As Integer = 20
                                     Dim path As New GraphicsPath()
                                     path.AddArc(0, 0, r, r, 180, 90)
                                     path.AddArc(pnl.Width - r, 0, r, r, 270, 90)
                                     path.AddArc(pnl.Width - r, pnl.Height - r, r, r, 0, 90)
                                     path.AddArc(0, pnl.Height - r, r, r, 90, 90)
                                     path.CloseFigure()
                                     pnl.Region = New Region(path)
                                 End Sub

        If modal.Width > 0 AndAlso modal.Height > 0 Then
            Dim r As Integer = 20
            Dim path As New GraphicsPath()
            path.AddArc(0, 0, r, r, 180, 90)
            path.AddArc(modal.Width - r, 0, r, r, 270, 90)
            path.AddArc(modal.Width - r, modal.Height - r, r, r, 0, 90)
            path.AddArc(0, modal.Height - r, r, r, 90, 90)
            path.CloseFigure()
            modal.Region = New Region(path)
        End If

        Dim pnlHeader As New Panel() With {
            .BackColor = clrPrimary,
            .Dock = DockStyle.Top,
            .Height = 50
        }
        SetDoubleBuffered(pnlHeader)
        modal.Controls.Add(pnlHeader)

        Dim activeCount As Integer = 0
        Dim expiredCount As Integer = 0

        AddHandler pnlHeader.Paint, Sub(s2, ev2)
                                        Dim g As Graphics = ev2.Graphics
                                        g.SmoothingMode = SmoothingMode.AntiAlias
                                        g.FillRectangle(New SolidBrush(clrPrimary), 0, 0, pnlHeader.Width, pnlHeader.Height)
                                        Using sf As New StringFormat() With {.Alignment = StringAlignment.Near, .LineAlignment = StringAlignment.Center}
                                            g.DrawString("Subscription Manager",
                                                         New Font("Segoe UI Semibold", 10, FontStyle.Bold),
                                                         Brushes.White,
                                                         New RectangleF(14, 2, pnlHeader.Width - 60, 26), sf)
                                        End Using
                                        Using sf2 As New StringFormat() With {.Alignment = StringAlignment.Near, .LineAlignment = StringAlignment.Center}
                                            g.DrawString("Active: " & activeCount & "   |   Expired: " & expiredCount,
                                                         New Font("Segoe UI", 7.0F),
                                                         New SolidBrush(Color.FromArgb(200, 214, 230, 255)),
                                                         New RectangleF(14, 28, pnlHeader.Width - 60, 18), sf2)
                                        End Using
                                    End Sub

        Dim btnClose As New Button() With {
            .Text = "✕",
            .FlatStyle = FlatStyle.Flat,
            .UseVisualStyleBackColor = False,
            .BackColor = Color.Transparent,
            .ForeColor = Color.White,
            .Font = New Font("Segoe UI", 10, FontStyle.Bold),
            .Size = New Size(32, 32),
            .Cursor = Cursors.Hand,
            .Top = 9
        }
        btnClose.FlatAppearance.BorderSize = 0
        btnClose.FlatAppearance.MouseOverBackColor = Color.Empty
        btnClose.FlatAppearance.MouseDownBackColor = Color.Empty
        SetDoubleBuffered(btnClose)

        AddHandler btnClose.Paint, Sub(s2, ev2)
                                       Dim btn2 As Button = DirectCast(s2, Button)
                                       ev2.Graphics.SmoothingMode = SmoothingMode.AntiAlias
                                       ev2.Graphics.FillRectangle(New SolidBrush(btn2.BackColor), btn2.ClientRectangle)
                                       Using sf As New StringFormat() With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center}
                                           ev2.Graphics.DrawString(btn2.Text, btn2.Font,
                                               New SolidBrush(btn2.ForeColor),
                                               New RectangleF(0, 0, btn2.Width, btn2.Height), sf)
                                       End Using
                                   End Sub
        AddHandler btnClose.MouseEnter, Sub(s2, ev2)
                                            btnClose.BackColor = Color.FromArgb(60, 255, 255, 255)
                                            btnClose.Invalidate()
                                        End Sub
        AddHandler btnClose.MouseLeave, Sub(s2, ev2)
                                            btnClose.BackColor = Color.Transparent
                                            btnClose.Invalidate()
                                        End Sub

        Dim closeAction As Action = Sub()
                                        Me.Controls.Remove(overlay)
                                        overlay.Dispose()
                                        snapBmp.Dispose()
                                    End Sub

        AddHandler pnlHeader.Resize, Sub(s2, ev2) btnClose.Left = pnlHeader.Width - 38
        AddHandler btnClose.Click, Sub(s2, ev2) closeAction()
        AddHandler overlay.Click, Sub(s2, ev2)
                                      If Not modal.Bounds.Contains(overlay.PointToClient(Cursor.Position)) Then
                                          closeAction()
                                      End If
                                  End Sub

        pnlHeader.Controls.Add(btnClose)
        btnClose.Left = pnlHeader.Width - 38
        btnClose.BringToFront()

        Dim tabH As Integer = 36
        Dim pnlTabs As New Panel() With {
            .BackColor = Color.FromArgb(245, 248, 253),
            .Height = tabH,
            .Top = 50,
            .Left = 0,
            .Width = modal.Width,
            .Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        }
        SetDoubleBuffered(pnlTabs)
        modal.Controls.Add(pnlTabs)

        AddHandler pnlTabs.Paint, Sub(s2, ev2)
                                      ev2.Graphics.FillRectangle(New SolidBrush(Color.FromArgb(245, 248, 253)), pnlTabs.ClientRectangle)
                                      Using bp As New Pen(clrBorder, 1)
                                          ev2.Graphics.DrawLine(bp, 0, pnlTabs.Height - 1, pnlTabs.Width, pnlTabs.Height - 1)
                                      End Using
                                  End Sub

        Dim activeTabSelected As Boolean = Not startOnExpired
        Dim dgvActive As DataGridView = Nothing
        Dim dgvExpired As DataGridView = Nothing
        Dim pnlActiveGrid As Panel = Nothing
        Dim pnlExpiredGrid As Panel = Nothing

        Dim btnTabActive As New Button()
        Dim btnTabExpired As New Button()

        Dim tabContentTop As Integer = 50 + tabH
        Dim tabContentH As Integer = modal.Height - tabContentTop

        pnlActiveGrid = New Panel() With {
            .Left = 0,
            .Top = tabContentTop,
            .Width = modal.Width,
            .Height = tabContentH,
            .Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right Or AnchorStyles.Bottom,
            .BackColor = Color.White
        }
        SetDoubleBuffered(pnlActiveGrid)
        modal.Controls.Add(pnlActiveGrid)

        dgvActive = BuildSubGrid()
        dgvActive.Dock = DockStyle.Fill
        pnlActiveGrid.Controls.Add(dgvActive)

        pnlExpiredGrid = New Panel() With {
            .Left = 0,
            .Top = tabContentTop,
            .Width = modal.Width,
            .Height = tabContentH,
            .Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right Or AnchorStyles.Bottom,
            .BackColor = Color.White
        }
        SetDoubleBuffered(pnlExpiredGrid)
        modal.Controls.Add(pnlExpiredGrid)

        dgvExpired = BuildSubGrid(isExpired:=True)
        dgvExpired.Dock = DockStyle.Fill
        pnlExpiredGrid.Controls.Add(dgvExpired)

        Dim pnlRenewBar As New Panel() With {
            .BackColor = Color.FromArgb(255, 247, 237),
            .Dock = DockStyle.Bottom,
            .Height = 46,
            .Padding = New Padding(0)
        }
        SetDoubleBuffered(pnlRenewBar)
        pnlExpiredGrid.Controls.Add(pnlRenewBar)
        pnlRenewBar.BringToFront()

        AddHandler pnlRenewBar.Paint, Sub(s2, ev2)
                                          ev2.Graphics.FillRectangle(New SolidBrush(Color.FromArgb(255, 247, 237)), pnlRenewBar.ClientRectangle)
                                          Using bp As New Pen(Color.FromArgb(253, 186, 116), 1)
                                              ev2.Graphics.DrawLine(bp, 0, 0, pnlRenewBar.Width, 0)
                                          End Using
                                      End Sub

        Dim lblRenewHint As New Label() With {
            .Text = "Select a row then choose a plan to renew from today.",
            .Font = New Font("Segoe UI", 7.5F),
            .ForeColor = clrOrange,
            .BackColor = Color.Transparent,
            .AutoSize = False,
            .TextAlign = ContentAlignment.MiddleLeft,
            .Anchor = AnchorStyles.Left Or AnchorStyles.Top Or AnchorStyles.Bottom,
            .Left = 12,
            .Top = 0,
            .Width = 260,
            .Height = 46
        }
        pnlRenewBar.Controls.Add(lblRenewHint)

        Dim btnDoRenew As New Button() With {
            .Text = "RENEW",
            .BackColor = clrOrange,
            .ForeColor = Color.White,
            .FlatStyle = FlatStyle.Flat,
            .UseVisualStyleBackColor = False,
            .Font = New Font("Segoe UI Semibold", 8.0F, FontStyle.Bold),
            .Width = 90,
            .Height = 28,
            .Anchor = AnchorStyles.Right Or AnchorStyles.Top,
            .Top = (46 - 28) \ 2,
            .Cursor = Cursors.Hand
        }
        btnDoRenew.FlatAppearance.BorderSize = 0
        btnDoRenew.FlatAppearance.MouseOverBackColor = Color.Empty
        btnDoRenew.FlatAppearance.MouseDownBackColor = Color.Empty
        btnDoRenew.Left = pnlRenewBar.Width - 90 - 8
        SetDoubleBuffered(btnDoRenew)
        pnlRenewBar.Controls.Add(btnDoRenew)

        AddHandler pnlRenewBar.Resize, Sub(s2, ev2)
                                           btnDoRenew.Left = pnlRenewBar.Width - btnDoRenew.Width - 8
                                       End Sub

        Dim cmbRenewPlan As New ComboBox() With {
            .Font = New Font("Segoe UI", 8),
            .FlatStyle = FlatStyle.Flat,
            .BackColor = Color.White,
            .Width = 110,
            .Anchor = AnchorStyles.Right Or AnchorStyles.Top
        }
        cmbRenewPlan.Items.AddRange(New String() {"1 MONTH", "3 MONTHS", "10 MONTHS"})
        cmbRenewPlan.SelectedIndex = 0
        cmbRenewPlan.Top = (46 - cmbRenewPlan.Height) \ 2
        cmbRenewPlan.Left = pnlRenewBar.Width - btnDoRenew.Width - cmbRenewPlan.Width - 16
        pnlRenewBar.Controls.Add(cmbRenewPlan)

        AddHandler pnlRenewBar.Resize, Sub(s2, ev2)
                                           cmbRenewPlan.Left = pnlRenewBar.Width - btnDoRenew.Width - cmbRenewPlan.Width - 16
                                       End Sub

        AddHandler btnDoRenew.Paint, Sub(s2, ev2)
                                         DrawRoundedButton(ev2, DirectCast(s2, Button),
                                             DirectCast(s2, Button).BackColor, Color.White)
                                     End Sub
        AddHandler btnDoRenew.MouseEnter, Sub(s2, ev2)
                                              btnDoRenew.BackColor = Color.FromArgb(154, 52, 18)
                                              btnDoRenew.Invalidate()
                                          End Sub
        AddHandler btnDoRenew.MouseLeave, Sub(s2, ev2)
                                              btnDoRenew.BackColor = clrOrange
                                              btnDoRenew.Invalidate()
                                          End Sub

        AddHandler btnDoRenew.Click, Sub(s2, ev2)
                                         If dgvExpired.SelectedRows.Count = 0 Then
                                             MsgBox("Please select a student row in the Expired tab to renew.",
                                                    MsgBoxStyle.Information, "No Selection")
                                             Return
                                         End If

                                         Dim selRow As DataGridViewRow = dgvExpired.SelectedRows(0)
                                         Dim lrnVal As String = selRow.Cells(0).Value?.ToString()
                                         Dim nameVal As String = selRow.Cells(1).Value?.ToString()
                                         If String.IsNullOrWhiteSpace(lrnVal) Then Return

                                         Dim planLabel As String = cmbRenewPlan.SelectedItem.ToString()
                                         Dim monthsMap As New Dictionary(Of String, Integer) From {
                                             {"1 MONTH", 1}, {"3 MONTHS", 3}, {"10 MONTHS", 10}}
                                         Dim months As Integer = monthsMap(planLabel)
                                         Dim newStart As Date = Date.Today
                                         Dim newExpiry As Date = Date.Today.AddMonths(months)

                                         Try
                                             Using conn2 As MySqlConnection = General.GetConnection()
                                                 conn2.Open()
                                                 Using tx2 As MySqlTransaction = conn2.BeginTransaction()
                                                     Try
                                                         Using cmd2 As New MySqlCommand(
                                                             "DELETE FROM subscription_table WHERE LRN = @lrn",
                                                             conn2, tx2)
                                                             cmd2.Parameters.AddWithValue("@lrn", lrnVal)
                                                             cmd2.ExecuteNonQuery()
                                                         End Using
                                                         Using cmd2 As New MySqlCommand(
                                                             "INSERT INTO subscription_table " &
                                                             "(LRN, SUBSCRIPTION_PLAN, SUBSCRIPTION_START, SUBSCRIPTION_EXPIRY, Status) " &
                                                             "VALUES (@lrn, @plan, @start, @expiry, 'Active')",
                                                             conn2, tx2)
                                                             cmd2.Parameters.AddWithValue("@lrn", lrnVal)
                                                             cmd2.Parameters.AddWithValue("@plan", planLabel)
                                                             cmd2.Parameters.AddWithValue("@start", newStart)
                                                             cmd2.Parameters.AddWithValue("@expiry", newExpiry)
                                                             cmd2.ExecuteNonQuery()
                                                         End Using
                                                         tx2.Commit()
                                                     Catch exInner As Exception
                                                         tx2.Rollback()
                                                         Throw
                                                     End Try
                                                 End Using
                                             End Using

                                             AppendLog("Renewed — LRN: " & lrnVal & " | " & nameVal &
                                                       " | Plan: " & planLabel &
                                                       " | Expiry: " & newExpiry.ToString("MMM dd, yyyy") &
                                                       " | Status: Active")
                                             MsgBox("Subscription renewed!" & vbCrLf &
                                                    "Student : " & nameVal & vbCrLf &
                                                    "Plan    : " & planLabel & vbCrLf &
                                                    "Expiry  : " & newExpiry.ToString("MMMM dd, yyyy") & vbCrLf &
                                                    "Status  : Active",
                                                    MsgBoxStyle.Information, "Renewed")

                                             dgvExpired.Rows.Clear()
                                             LoadExpiredGrid(dgvExpired, expiredCount)
                                             dgvActive.Rows.Clear()
                                             LoadActiveGrid(dgvActive, activeCount)
                                             pnlHeader.Invalidate()
                                             LoadAttendanceGrid()

                                         Catch ex As Exception
                                             AppendLog("Renew error: " & ex.Message)
                                             MsgBox("Renewal failed: " & ex.Message, MsgBoxStyle.Critical, "Error")
                                         End Try
                                     End Sub

        Dim switchToActive As Action = Sub()
                                           activeTabSelected = True
                                           pnlActiveGrid.Visible = True
                                           pnlExpiredGrid.Visible = False
                                           btnTabActive.BackColor = Color.White
                                           btnTabActive.ForeColor = clrPrimary
                                           btnTabExpired.BackColor = Color.Transparent
                                           btnTabExpired.ForeColor = clrSubFg
                                           btnTabActive.Invalidate()
                                           btnTabExpired.Invalidate()
                                       End Sub

        Dim switchToExpired As Action = Sub()
                                            activeTabSelected = False
                                            pnlActiveGrid.Visible = False
                                            pnlExpiredGrid.Visible = True
                                            btnTabExpired.BackColor = Color.White
                                            btnTabExpired.ForeColor = clrOrange
                                            btnTabActive.BackColor = Color.Transparent
                                            btnTabActive.ForeColor = clrSubFg
                                            btnTabActive.Invalidate()
                                            btnTabExpired.Invalidate()
                                        End Sub

        Dim tabBtnH As Integer = tabH - 4
        Dim tabBtnW As Integer = 150

        btnTabActive.Text = "✅  Active"
        btnTabActive.FlatStyle = FlatStyle.Flat
        btnTabActive.FlatAppearance.BorderSize = 0
        btnTabActive.FlatAppearance.MouseOverBackColor = Color.Empty
        btnTabActive.FlatAppearance.MouseDownBackColor = Color.Empty
        btnTabActive.UseVisualStyleBackColor = False
        btnTabActive.Font = New Font("Segoe UI Semibold", 8, FontStyle.Bold)
        btnTabActive.Size = New Size(tabBtnW, tabBtnH)
        btnTabActive.Left = 8
        btnTabActive.Top = 2
        btnTabActive.Cursor = Cursors.Hand
        SetDoubleBuffered(btnTabActive)
        pnlTabs.Controls.Add(btnTabActive)

        btnTabExpired.Text = "⚠  Expired"
        btnTabExpired.FlatStyle = FlatStyle.Flat
        btnTabExpired.FlatAppearance.BorderSize = 0
        btnTabExpired.FlatAppearance.MouseOverBackColor = Color.Empty
        btnTabExpired.FlatAppearance.MouseDownBackColor = Color.Empty
        btnTabExpired.UseVisualStyleBackColor = False
        btnTabExpired.Font = New Font("Segoe UI Semibold", 8, FontStyle.Bold)
        btnTabExpired.Size = New Size(tabBtnW, tabBtnH)
        btnTabExpired.Left = 8 + tabBtnW + 4
        btnTabExpired.Top = 2
        btnTabExpired.Cursor = Cursors.Hand
        SetDoubleBuffered(btnTabExpired)
        pnlTabs.Controls.Add(btnTabExpired)

        AddHandler btnTabActive.Paint, Sub(s2, ev2)
                                           Dim btn2 As Button = DirectCast(s2, Button)
                                           Dim g2 As Graphics = ev2.Graphics
                                           g2.SmoothingMode = SmoothingMode.AntiAlias
                                           g2.FillRectangle(New SolidBrush(btn2.BackColor), btn2.ClientRectangle)
                                           If activeTabSelected Then
                                               Using bp As New Pen(clrPrimary, 2)
                                                   g2.DrawLine(bp, 0, btn2.Height - 2, btn2.Width, btn2.Height - 2)
                                               End Using
                                           End If
                                           Using sf As New StringFormat() With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center}
                                               g2.DrawString(btn2.Text, btn2.Font, New SolidBrush(btn2.ForeColor),
                                                             New RectangleF(0, 0, btn2.Width, btn2.Height), sf)
                                           End Using
                                       End Sub

        AddHandler btnTabExpired.Paint, Sub(s2, ev2)
                                            Dim btn2 As Button = DirectCast(s2, Button)
                                            Dim g2 As Graphics = ev2.Graphics
                                            g2.SmoothingMode = SmoothingMode.AntiAlias
                                            g2.FillRectangle(New SolidBrush(btn2.BackColor), btn2.ClientRectangle)
                                            If Not activeTabSelected Then
                                                Using bp As New Pen(clrOrange, 2)
                                                    g2.DrawLine(bp, 0, btn2.Height - 2, btn2.Width, btn2.Height - 2)
                                                End Using
                                            End If
                                            Using sf As New StringFormat() With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center}
                                                g2.DrawString(btn2.Text, btn2.Font, New SolidBrush(btn2.ForeColor),
                                                              New RectangleF(0, 0, btn2.Width, btn2.Height), sf)
                                            End Using
                                        End Sub

        AddHandler btnTabActive.Click, Sub(s2, ev2) switchToActive()
        AddHandler btnTabExpired.Click, Sub(s2, ev2) switchToExpired()

        Try
            LoadActiveGrid(dgvActive, activeCount)
            LoadExpiredGrid(dgvExpired, expiredCount)
            pnlHeader.Invalidate()
            AppendLog("Subscription manager opened — Active: " & activeCount & " | Expired: " & expiredCount)
        Catch ex As Exception
            AppendLog("Subscription view error: " & ex.Message)
            MsgBox("Failed to load subscriptions: " & ex.Message, MsgBoxStyle.Critical, "Error")
        End Try

        If startOnExpired Then
            switchToExpired()
        Else
            switchToActive()
        End If
    End Sub

    Private Function BuildSubGrid(Optional isExpired As Boolean = False) As DataGridView
        Dim dgv As New DataGridView() With {
            .BorderStyle = BorderStyle.None,
            .CellBorderStyle = DataGridViewCellBorderStyle.None,
            .BackgroundColor = Color.White,
            .EnableHeadersVisualStyles = False,
            .RowHeadersVisible = False,
            .AllowUserToAddRows = False,
            .AllowUserToDeleteRows = False,
            .ReadOnly = True,
            .MultiSelect = False,
            .SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            .AllowUserToResizeColumns = False,
            .Cursor = Cursors.Hand,
            .ScrollBars = ScrollBars.Vertical,
            .ColumnHeadersHeight = 32
        }
        dgv.ColumnHeadersDefaultCellStyle.BackColor = If(isExpired, clrOrange, clrPrimary)
        dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White
        dgv.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI Semibold", 7.5F, FontStyle.Bold)
        dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None
        dgv.DefaultCellStyle.Font = New Font("Segoe UI", 8)
        dgv.DefaultCellStyle.ForeColor = clrBodyFg
        dgv.DefaultCellStyle.BackColor = Color.White
        dgv.DefaultCellStyle.SelectionBackColor = If(isExpired, clrOrangeBg, clrPrimaryMid)
        dgv.DefaultCellStyle.SelectionForeColor = If(isExpired, clrOrange, clrPrimary)
        dgv.AlternatingRowsDefaultCellStyle.BackColor = clrRowEven
        dgv.AlternatingRowsDefaultCellStyle.SelectionBackColor = If(isExpired, clrOrangeBg, clrPrimaryMid)
        dgv.AlternatingRowsDefaultCellStyle.SelectionForeColor = If(isExpired, clrOrange, clrPrimary)
        dgv.RowTemplate.Height = 36
        SetDoubleBuffered(dgv)

        Dim hdrColor As Color = If(isExpired, clrOrange, clrPrimary)
        Dim selBg As Color = If(isExpired, clrOrangeBg, clrPrimaryMid)
        Dim selFg As Color = If(isExpired, clrOrange, clrPrimary)

        Dim subHeaders As String() = {"LRN", "STUDENT NAME", "GUARDIAN NAME", "GUARDIAN NUMBER", "LAST PLAN", "START DATE", "EXPIRY DATE"}
        Dim subWeights As Single() = {110, 200, 175, 155, 160, 110, 110}
        For i As Integer = 0 To subHeaders.Length - 1
            Dim col As New DataGridViewTextBoxColumn() With {
                .HeaderText = subHeaders(i),
                .ReadOnly = True,
                .Resizable = DataGridViewTriState.False,
                .AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                .FillWeight = subWeights(i)
            }
            col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
            col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
            dgv.Columns.Add(col)
        Next

        AddHandler dgv.CellPainting, Sub(s2, ev2)
                                         ev2.Handled = True
                                         If ev2.RowIndex < 0 Then
                                             ev2.Graphics.FillRectangle(New SolidBrush(hdrColor), ev2.CellBounds)
                                             Dim hTxt As String = If(ev2.FormattedValue IsNot Nothing, ev2.FormattedValue.ToString().ToUpper(), "")
                                             Using sf As New StringFormat() With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center}
                                                 ev2.Graphics.DrawString(hTxt, New Font("Segoe UI Semibold", 7.0F, FontStyle.Bold),
                                                                         Brushes.White, ev2.CellBounds, sf)
                                             End Using
                                             Exit Sub
                                         End If
                                         Dim isEvenRow As Boolean = (ev2.RowIndex Mod 2 = 1)
                                         Dim isSelectedRow As Boolean = dgv.Rows(ev2.RowIndex).Selected
                                         Dim rowBg As Color = If(isSelectedRow, selBg, If(isEvenRow, clrRowEven, Color.White))
                                         ev2.Graphics.FillRectangle(New SolidBrush(rowBg), ev2.CellBounds)
                                         Using lp As New Pen(clrBorder, 1)
                                             ev2.Graphics.DrawLine(lp, ev2.CellBounds.Left, ev2.CellBounds.Bottom - 1,
                                                                   ev2.CellBounds.Right, ev2.CellBounds.Bottom - 1)
                                         End Using
                                         Dim cellVal As String = If(ev2.FormattedValue IsNot Nothing, ev2.FormattedValue.ToString(), "")
                                         Using sf As New StringFormat() With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center}
                                             ev2.Graphics.DrawString(cellVal, New Font("Segoe UI", 8.0F),
                                                                     New SolidBrush(If(isSelectedRow, selFg, clrBodyFg)),
                                                                     ev2.CellBounds, sf)
                                         End Using
                                     End Sub

        AddHandler dgv.RowPrePaint, Sub(s2, ev2) ev2.PaintParts = ev2.PaintParts And Not DataGridViewPaintParts.Focus

        AddHandler dgv.MouseWheel, Sub(sw As Object, ew As MouseEventArgs)
                                       Dim gv As DataGridView = DirectCast(sw, DataGridView)
                                       If gv.RowCount = 0 Then Return
                                       Try
                                           Dim first As Integer = gv.FirstDisplayedScrollingRowIndex
                                           If ew.Delta < 0 Then
                                               gv.FirstDisplayedScrollingRowIndex = Math.Min(first + 3, gv.RowCount - 1)
                                           Else
                                               gv.FirstDisplayedScrollingRowIndex = Math.Max(first - 3, 0)
                                           End If
                                       Catch
                                       End Try
                                       DirectCast(ew, HandledMouseEventArgs).Handled = True
                                   End Sub

        Return dgv
    End Function

    Private Sub LoadActiveGrid(dgv As DataGridView, ByRef count As Integer)
        dgv.Rows.Clear()
        Using conn As MySqlConnection = General.GetConnection()
            conn.Open()
            Dim sql As String =
                "SELECT s.LRN, s.STUDENT_NAME, s.GUARDIAN_NAME, s.GUARDIAN_NUMBER, " &
                "sub.SUBSCRIPTION_PLAN, sub.SUBSCRIPTION_START, sub.SUBSCRIPTION_EXPIRY " &
                "FROM subscription_table sub INNER JOIN student_table s ON sub.LRN = s.LRN " &
                "WHERE sub.Status = 'Active' AND sub.SUBSCRIPTION_PLAN <> 'No Subscription' " &
                "ORDER BY sub.SUBSCRIPTION_EXPIRY ASC, s.STUDENT_NAME ASC"
            Dim dt As New DataTable()
            Dim da As New MySqlDataAdapter(sql, conn)
            da.Fill(dt)
            For Each dr As DataRow In dt.Rows
                Dim ri As Integer = dgv.Rows.Add()
                dgv.Rows(ri).Cells(0).Value = dr("LRN").ToString()
                dgv.Rows(ri).Cells(1).Value = dr("STUDENT_NAME").ToString()
                dgv.Rows(ri).Cells(2).Value = dr("GUARDIAN_NAME").ToString()
                dgv.Rows(ri).Cells(3).Value = dr("GUARDIAN_NUMBER").ToString()
                dgv.Rows(ri).Cells(4).Value = dr("SUBSCRIPTION_PLAN").ToString()
                dgv.Rows(ri).Cells(5).Value = Convert.ToDateTime(dr("SUBSCRIPTION_START")).ToString("MMM dd, yyyy")
                dgv.Rows(ri).Cells(6).Value = Convert.ToDateTime(dr("SUBSCRIPTION_EXPIRY")).ToString("MMM dd, yyyy")
            Next
            count = dt.Rows.Count
        End Using
    End Sub

    Private Sub LoadExpiredGrid(dgv As DataGridView, ByRef count As Integer)
        dgv.Rows.Clear()
        Using conn As MySqlConnection = General.GetConnection()
            conn.Open()
            Dim sql As String =
                "SELECT s.LRN, s.STUDENT_NAME, s.GUARDIAN_NAME, s.GUARDIAN_NUMBER, " &
                "sub.SUBSCRIPTION_PLAN, sub.SUBSCRIPTION_START, sub.SUBSCRIPTION_EXPIRY " &
                "FROM subscription_table sub INNER JOIN student_table s ON sub.LRN = s.LRN " &
                "WHERE sub.Status = 'Inactive' AND sub.SUBSCRIPTION_PLAN <> 'No Subscription' " &
                "AND sub.SUBSCRIPTION_ID = (" &
                "    SELECT SUBSCRIPTION_ID FROM subscription_table sub2 " &
                "    WHERE sub2.LRN = sub.LRN AND sub2.Status = 'Inactive' " &
                "    AND sub2.SUBSCRIPTION_PLAN <> 'No Subscription' " &
                "    ORDER BY sub2.SUBSCRIPTION_EXPIRY DESC LIMIT 1" &
                ") " &
                "ORDER BY sub.SUBSCRIPTION_EXPIRY DESC, s.STUDENT_NAME ASC"
            Dim dt As New DataTable()
            Dim da As New MySqlDataAdapter(sql, conn)
            da.Fill(dt)
            For Each dr As DataRow In dt.Rows
                Dim ri As Integer = dgv.Rows.Add()
                dgv.Rows(ri).Cells(0).Value = dr("LRN").ToString()
                dgv.Rows(ri).Cells(1).Value = dr("STUDENT_NAME").ToString()
                dgv.Rows(ri).Cells(2).Value = dr("GUARDIAN_NAME").ToString()
                dgv.Rows(ri).Cells(3).Value = dr("GUARDIAN_NUMBER").ToString()
                dgv.Rows(ri).Cells(4).Value = dr("SUBSCRIPTION_PLAN").ToString()
                dgv.Rows(ri).Cells(5).Value = Convert.ToDateTime(dr("SUBSCRIPTION_START")).ToString("MMM dd, yyyy")
                dgv.Rows(ri).Cells(6).Value = Convert.ToDateTime(dr("SUBSCRIPTION_EXPIRY")).ToString("MMM dd, yyyy")
            Next
            count = dt.Rows.Count
        End Using
    End Sub

    Private Sub StyleInsertTextBox(txt As TextBox)
        txt.BackColor = clrPrimaryLight : txt.ForeColor = clrBodyFg
        txt.BorderStyle = BorderStyle.FixedSingle : txt.Font = New Font("Segoe UI", 8.0F)
        AddHandler txt.Enter, Sub(s, ev) txt.BackColor = Color.White
        AddHandler txt.Leave, Sub(s, ev) txt.BackColor = clrPrimaryLight
    End Sub

    Private Sub StyleInsertLabel(lbl As Label)
        lbl.BackColor = Color.Transparent : lbl.ForeColor = clrBodyFg
        lbl.Font = New Font("Segoe UI Semibold", 7.0F, FontStyle.Bold)
    End Sub

    Private Sub pnlInsert_Paint(sender As Object, e As PaintEventArgs)
        Dim pnl As Panel = DirectCast(sender, Panel)
        Dim g As Graphics = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias
        Dim headerH As Integer = 50
        g.FillRectangle(New SolidBrush(clrPrimary), 0, 0, pnl.Width, headerH)
        Using ap As New Pen(clrPrimaryMid, 2)
            g.DrawLine(ap, 0, headerH, pnl.Width, headerH)
        End Using
        Using sfTitle As New StringFormat() With {.Alignment = StringAlignment.Near, .LineAlignment = StringAlignment.Center}
            g.DrawString("Insert Subscription", New Font("Segoe UI Semibold", 9, FontStyle.Bold),
                         Brushes.White, New RectangleF(12, 4, pnl.Width - 24, 22), sfTitle)
        End Using
        Using sfSub As New StringFormat() With {.Alignment = StringAlignment.Near, .LineAlignment = StringAlignment.Center}
            g.DrawString("Fill in the fields to add a new record.", New Font("Segoe UI", 6.5F),
                         New SolidBrush(Color.FromArgb(214, 230, 255)), New RectangleF(12, 28, pnl.Width - 24, 16), sfSub)
        End Using
    End Sub

    Private Sub pnlInsert_Resize(sender As Object, e As EventArgs)
        DirectCast(sender, Panel).Invalidate()
    End Sub

    Private Sub DrawPillButton(e As PaintEventArgs, btn As Button,
                               fill As Color, textColor As Color,
                               Optional borderColor As Color = Nothing)
        Dim radius As Integer = btn.Height \ 2
        Dim rect As New Rectangle(0, 0, btn.Width - 1, btn.Height - 1)
        Dim path As New GraphicsPath()
        Dim g As Graphics = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit
        g.SetClip(New Rectangle(0, 0, btn.Width, btn.Height))
        path.AddArc(rect.X, rect.Y, radius * 2, radius * 2, 180, 90)
        path.AddArc(rect.Right - radius * 2, rect.Y, radius * 2, radius * 2, 270, 90)
        path.AddArc(rect.Right - radius * 2, rect.Bottom - radius * 2, radius * 2, radius * 2, 0, 90)
        path.AddArc(rect.X, rect.Bottom - radius * 2, radius * 2, radius * 2, 90, 90)
        path.CloseFigure()
        g.FillRectangle(New SolidBrush(If(btn.Parent IsNot Nothing, btn.Parent.BackColor, Color.White)), 0, 0, btn.Width + 1, btn.Height + 1)
        g.FillPath(New SolidBrush(fill), path)
        If borderColor <> Color.Empty Then
            g.DrawPath(New Pen(borderColor, 1.0F), path)
        End If
        Using sf As New StringFormat() With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center}
            g.DrawString(btn.Text, btn.Font, New SolidBrush(textColor),
                         New RectangleF(rect.X, rect.Y, rect.Width, rect.Height), sf)
        End Using
        g.ResetClip()
    End Sub

    Private Sub ConfigureGrid()
        With dgv_attendance
            .BorderStyle = BorderStyle.None : .CellBorderStyle = DataGridViewCellBorderStyle.None
            .BackgroundColor = Color.White : .EnableHeadersVisualStyles = False
            .RowHeadersVisible = False : .AllowUserToAddRows = False : .AllowUserToDeleteRows = False
            .MultiSelect = False : .ReadOnly = True : .SelectionMode = DataGridViewSelectionMode.FullRowSelect
            .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill : .AllowUserToResizeColumns = False
            .Cursor = Cursors.Hand : .ScrollBars = ScrollBars.Vertical
            .ColumnHeadersDefaultCellStyle.BackColor = clrPrimary
            .ColumnHeadersDefaultCellStyle.ForeColor = Color.White
            .ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI Semibold", 7.5F, FontStyle.Bold)
            .ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
            .ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
            .ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None
            .DefaultCellStyle.Font = New Font("Segoe UI", 8.0F) : .DefaultCellStyle.ForeColor = clrBodyFg
            .DefaultCellStyle.BackColor = Color.White : .DefaultCellStyle.SelectionBackColor = clrPrimaryMid
            .DefaultCellStyle.SelectionForeColor = clrPrimary
            .AlternatingRowsDefaultCellStyle.BackColor = clrRowEven
            .AlternatingRowsDefaultCellStyle.SelectionBackColor = clrPrimaryMid
            .AlternatingRowsDefaultCellStyle.SelectionForeColor = clrPrimary
            .Margin = New Padding(0)
        End With
        dgv_attendance.RowTemplate.Height = 34
        dgv_attendance.Columns.Clear()

        Dim colNames As String() = {"colLRN", "colName", "colGuardian", "colPhone", "colPlan", "colTimeIn", "colTimeOut", "colStatus"}
        Dim colHeaders As String() = {"LRN", "STUDENT NAME", "GUARDIAN NAME", "GUARDIAN NUMBER", "SUBSCRIPTION PLAN", "TIME IN", "TIME OUT", "SMS STATUS"}
        Dim colWeights As Single() = {120, 190, 165, 145, 145, 70, 70, 95}

        For i As Integer = 0 To colNames.Length - 1
            Dim col As New DataGridViewTextBoxColumn() With {
                .Name = colNames(i),
                .HeaderText = colHeaders(i),
                .ReadOnly = True,
                .Resizable = DataGridViewTriState.False,
                .AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                .FillWeight = colWeights(i)
            }
            col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
            col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
            dgv_attendance.Columns.Add(col)
        Next

        Dim colStatusInt As New DataGridViewTextBoxColumn() With {
            .Name = "colStatusInt",
            .Visible = False
        }
        dgv_attendance.Columns.Add(colStatusInt)

        Dim colHidden As New DataGridViewTextBoxColumn() With {
            .Name = "ATTENDANCE_ID",
            .Visible = False
        }
        dgv_attendance.Columns.Add(colHidden)

        AddHandler dgv_attendance.CellPainting, AddressOf Grid_CellPainting
        AddHandler dgv_attendance.RowPrePaint, AddressOf Grid_RowPrePaint
        AddHandler dgv_attendance.MouseMove, AddressOf Grid_MouseMove
        AddHandler dgv_attendance.MouseLeave, AddressOf Grid_MouseLeave
        AddHandler dgv_attendance.MouseWheel, AddressOf Grid_MouseWheel
    End Sub

    Private Sub Grid_CellPainting(sender As Object, e As DataGridViewCellPaintingEventArgs)
        If e.RowIndex < 0 AndAlso e.ColumnIndex < 0 Then Exit Sub
        Dim g As Graphics = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit

        If e.RowIndex < 0 Then
            e.Handled = True
            g.FillRectangle(New SolidBrush(clrPrimary), e.CellBounds)
            If e.ColumnIndex >= 0 AndAlso e.ColumnIndex < dgv_attendance.Columns.Count - 1 Then
                Using sep As New Pen(Color.FromArgb(45, 255, 255, 255), 1)
                    g.DrawLine(sep, e.CellBounds.Right - 1, e.CellBounds.Top + 6, e.CellBounds.Right - 1, e.CellBounds.Bottom - 6)
                End Using
            End If
            Using sf As New StringFormat() With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center, .Trimming = StringTrimming.EllipsisCharacter}
                g.DrawString(If(e.FormattedValue IsNot Nothing, e.FormattedValue.ToString().ToUpper(), ""),
                             New Font("Segoe UI Semibold", 7.0F, FontStyle.Bold), Brushes.White,
                             New Rectangle(e.CellBounds.X + 2, e.CellBounds.Y, e.CellBounds.Width - 4, e.CellBounds.Height), sf)
            End Using
            Exit Sub
        End If

        e.Handled = True
        Dim isHover As Boolean = (e.RowIndex = hoveredRow)
        Dim isSelected As Boolean = dgv_attendance.Rows(e.RowIndex).Selected
        Dim isEven As Boolean = (e.RowIndex Mod 2 = 1)
        Dim colName As String = If(e.ColumnIndex >= 0, dgv_attendance.Columns(e.ColumnIndex).Name, "")

        Dim rowStatus As String = "Pending"
        Dim rowStatusInt As Integer = 0
        Try
            Dim rawStat As Object = dgv_attendance.Rows(e.RowIndex).Cells("colStatus").Value
            rowStatus = If(rawStat IsNot Nothing, rawStat.ToString(), "Pending")
            Dim rawInt As Object = dgv_attendance.Rows(e.RowIndex).Cells("colStatusInt").Value
            If rawInt IsNot Nothing AndAlso Not IsDBNull(rawInt) Then
                Integer.TryParse(rawInt.ToString(), rowStatusInt)
            End If
        Catch
        End Try

        Dim rowBg As Color
        If isSelected Then
            rowBg = clrPrimaryMid
        ElseIf isHover Then
            rowBg = clrPrimaryLight
        ElseIf rowStatus = "All Sent ✓" Then
            rowBg = If(isEven, Color.FromArgb(210, 248, 225), Color.FromArgb(220, 252, 231))
        ElseIf rowStatus = "Time-In ✓" Then
            rowBg = If(isEven, Color.FromArgb(220, 240, 255), Color.FromArgb(230, 245, 255))
        ElseIf rowStatus = "Timeout Pending" Then
            rowBg = If(isEven, Color.FromArgb(255, 243, 220), Color.FromArgb(255, 250, 235))
        Else
            rowBg = If(isEven, Color.FromArgb(255, 235, 235), Color.FromArgb(255, 243, 243))
        End If

        g.FillRectangle(New SolidBrush(rowBg), e.CellBounds)
        Using linePen As New Pen(clrBorder, 1)
            g.DrawLine(linePen, e.CellBounds.Left, e.CellBounds.Bottom - 1, e.CellBounds.Right, e.CellBounds.Bottom - 1)
        End Using

        Dim cellVal As String = If(e.FormattedValue IsNot Nothing, e.FormattedValue.ToString(), "")
        Dim fg As Color = If(isSelected, clrPrimary, clrBodyFg)

        If colName = "colStatus" Then
            Dim badgeBg As Color
            Dim badgeFg As Color
            Dim dotColor As Color

            Select Case cellVal
                Case "All Sent ✓"
                    badgeBg = clrGreenBg : badgeFg = clrGreen
                    dotColor = Color.FromArgb(99, 153, 34)
                Case "Time-In ✓"
                    badgeBg = Color.FromArgb(219, 234, 254) : badgeFg = Color.FromArgb(29, 78, 216)
                    dotColor = Color.FromArgb(59, 130, 246)
                Case "Timeout Pending"
                    badgeBg = clrOrangeBg : badgeFg = clrOrange
                    dotColor = Color.FromArgb(234, 88, 12)
                Case Else
                    badgeBg = Color.FromArgb(252, 235, 235) : badgeFg = clrRed
                    dotColor = Color.FromArgb(226, 75, 74)
            End Select

            Dim badgeW As Integer = Math.Min(100, e.CellBounds.Width - 8)
            Dim badgeH As Integer = 18
            Dim badgeX As Integer = e.CellBounds.X + (e.CellBounds.Width - badgeW) \ 2
            Dim badgeY As Integer = e.CellBounds.Y + (e.CellBounds.Height - badgeH) \ 2
            Dim badgeRect As New Rectangle(badgeX, badgeY, badgeW, badgeH)
            Dim gp As New GraphicsPath()
            Dim rr As Integer = 9
            gp.AddArc(badgeRect.X, badgeRect.Y, rr * 2, rr * 2, 180, 90)
            gp.AddArc(badgeRect.Right - rr * 2, badgeRect.Y, rr * 2, rr * 2, 270, 90)
            gp.AddArc(badgeRect.Right - rr * 2, badgeRect.Bottom - rr * 2, rr * 2, rr * 2, 0, 90)
            gp.AddArc(badgeRect.X, badgeRect.Bottom - rr * 2, rr * 2, rr * 2, 90, 90)
            gp.CloseFigure()
            e.Graphics.FillPath(New SolidBrush(badgeBg), gp)
            e.Graphics.FillEllipse(New SolidBrush(dotColor), badgeX + 5, badgeY + (badgeH - 5) \ 2, 5, 5)
            Using sf As New StringFormat() With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center}
                e.Graphics.DrawString(cellVal, New Font("Segoe UI Semibold", 5.5F, FontStyle.Bold),
                                      New SolidBrush(badgeFg),
                                      New RectangleF(badgeX + 4, badgeY, badgeW - 4, badgeH), sf)
            End Using

        ElseIf colName = "colTimeOut" Then
            If cellVal = "" OrElse cellVal = "—" Then
                Using sf As New StringFormat() With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center}
                    g.DrawString("—", New Font("Segoe UI", 8.0F),
                                 New SolidBrush(Color.FromArgb(180, 180, 200)), e.CellBounds, sf)
                End Using
            Else
                Dim toFg As Color
                If isSelected Then
                    toFg = clrPrimary
                ElseIf rowStatusInt = 2 Then
                    toFg = clrOrange
                ElseIf rowStatusInt = 3 Then
                    toFg = clrGreen
                Else
                    toFg = clrBodyFg
                End If
                Using sf As New StringFormat() With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center}
                    g.DrawString(cellVal, New Font("Segoe UI Semibold", 7.5F),
                                 New SolidBrush(toFg), e.CellBounds, sf)
                End Using
            End If

        ElseIf colName = "colTimeIn" Then
            Dim tiFg As Color = If(isSelected, clrPrimary, clrBodyFg)
            Using sf As New StringFormat() With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center}
                g.DrawString(If(cellVal = "", "—", cellVal),
                             New Font("Segoe UI", 7.5F),
                             New SolidBrush(If(cellVal = "", Color.FromArgb(180, 180, 200), tiFg)),
                             e.CellBounds, sf)
            End Using

        Else
            Using sf As New StringFormat() With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center, .Trimming = StringTrimming.EllipsisCharacter}
                g.DrawString(cellVal, New Font("Segoe UI", 8.0F), New SolidBrush(fg), e.CellBounds, sf)
            End Using
        End If
    End Sub

    Private Sub Grid_RowPrePaint(sender As Object, e As DataGridViewRowPrePaintEventArgs)
        e.PaintParts = e.PaintParts And Not DataGridViewPaintParts.Focus
    End Sub

    Private Sub Grid_MouseMove(sender As Object, e As MouseEventArgs)
        Dim hit = dgv_attendance.HitTest(e.X, e.Y)
        If hit.RowIndex <> hoveredRow Then
            hoveredRow = hit.RowIndex
            dgv_attendance.Invalidate()
        End If
    End Sub

    Private Sub Grid_MouseLeave(sender As Object, e As EventArgs)
        hoveredRow = -1 : dgv_attendance.Invalidate()
    End Sub

    Private Sub Grid_MouseWheel(sender As Object, e As MouseEventArgs)
        Dim dgv As DataGridView = TryCast(sender, DataGridView)
        If dgv Is Nothing OrElse dgv.RowCount = 0 Then Return
        Try
            Dim first As Integer = dgv.FirstDisplayedScrollingRowIndex
            If e.Delta < 0 Then
                dgv.FirstDisplayedScrollingRowIndex = Math.Min(first + 3, dgv.RowCount - 1)
            Else
                dgv.FirstDisplayedScrollingRowIndex = Math.Max(first - 3, 0)
            End If
        Catch
        End Try
    End Sub

    Private Sub DrawRoundedPanel(e As PaintEventArgs, pnl As Panel)
        Dim radius As Integer = If(pnl.Tag IsNot Nothing AndAlso IsNumeric(pnl.Tag), CInt(pnl.Tag), 8)
        Dim rect As New Rectangle(0, 0, pnl.Width - 1, pnl.Height - 1)
        Dim path As New GraphicsPath()
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias
        e.Graphics.FillRectangle(Brushes.White, 0, 0, pnl.Width, pnl.Height)
        path.AddArc(rect.X, rect.Y, radius * 2, radius * 2, 180, 90)
        path.AddArc(rect.Right - radius * 2, rect.Y, radius * 2, radius * 2, 270, 90)
        path.AddArc(rect.Right - radius * 2, rect.Bottom - radius * 2, radius * 2, radius * 2, 0, 90)
        path.AddArc(rect.X, rect.Bottom - radius * 2, radius * 2, radius * 2, 90, 90)
        path.CloseFigure()
        e.Graphics.FillPath(Brushes.White, path)
        Using borderPen As New Pen(clrBorder, 1.0F)
            e.Graphics.DrawPath(borderPen, path)
        End Using
    End Sub

    Private Sub ApplyRoundedRegion(pnl As Panel)
        If pnl Is Nothing OrElse pnl.Width <= 0 OrElse pnl.Height <= 0 Then Exit Sub
        Dim radius As Integer = If(pnl.Tag IsNot Nothing AndAlso IsNumeric(pnl.Tag), CInt(pnl.Tag), 6)
        Dim r As Integer = radius * 2
        Dim path As New GraphicsPath()
        path.AddArc(0, 0, r, r, 180, 90)
        path.AddArc(pnl.Width - r, 0, r, r, 270, 90)
        path.AddArc(pnl.Width - r, pnl.Height - r, r, r, 0, 90)
        path.AddArc(0, pnl.Height - r, r, r, 90, 90)
        path.CloseFigure()
        pnl.Region = New Region(path)
    End Sub

    Private Sub pnlGridContainer_Paint(sender As Object, e As PaintEventArgs)
        DrawRoundedPanel(e, pnlGridContainer)
    End Sub
    Private Sub pnlGridContainer_Resize(sender As Object, e As EventArgs)
        ApplyRoundedRegion(pnlGridContainer)
    End Sub

    Private Sub pnlLogContainer_Paint(sender As Object, e As PaintEventArgs)
        Dim pnl As Panel = pnlLogContainer
        Dim g As Graphics = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias
        Dim radius As Integer = If(pnl.Tag IsNot Nothing AndAlso IsNumeric(pnl.Tag), CInt(pnl.Tag), 6)
        Dim rect As New Rectangle(0, 0, pnl.Width - 1, pnl.Height - 1)
        Dim path As New GraphicsPath()
        path.AddArc(rect.X, rect.Y, radius * 2, radius * 2, 180, 90)
        path.AddArc(rect.Right - radius * 2, rect.Y, radius * 2, radius * 2, 270, 90)
        path.AddArc(rect.Right - radius * 2, rect.Bottom - radius * 2, radius * 2, radius * 2, 0, 90)
        path.AddArc(rect.X, rect.Bottom - radius * 2, radius * 2, radius * 2, 90, 90)
        path.CloseFigure()
        g.FillPath(New SolidBrush(clrLogBg), path)
    End Sub
    Private Sub pnlLogContainer_Resize(sender As Object, e As EventArgs)
        ApplyRoundedRegion(pnlLogContainer)
    End Sub

    Private Sub lbLogs_DrawItem(sender As Object, e As DrawItemEventArgs)
        If e.Index < 0 Then Return
        Dim text As String = lbLogs.Items(e.Index).ToString()
        e.Graphics.FillRectangle(New SolidBrush(clrLogBg), e.Bounds)
        Dim x As Integer = e.Bounds.X + 5
        Dim y As Integer = e.Bounds.Y + (e.Bounds.Height - e.Font.Height) \ 2
        If text.Length > 10 AndAlso text(0) = "["c Then
            Dim closeBracket As Integer = text.IndexOf("]"c)
            If closeBracket > 0 Then
                Dim timestamp As String = text.Substring(0, closeBracket + 1)
                Dim rest As String = text.Substring(closeBracket + 1)
                e.Graphics.DrawString(timestamp, e.Font, New SolidBrush(clrLogTime), x, y)
                x += CInt(e.Graphics.MeasureString(timestamp, e.Font).Width)
                Dim msgColor As Color = clrLogInfo
                If rest.ToUpper().Contains("WARNING") OrElse rest.ToUpper().Contains("WARN") OrElse rest.ToUpper().Contains("NO COM") Then
                    msgColor = clrLogWarn
                ElseIf rest.ToUpper().Contains("FAILED") OrElse rest.ToUpper().Contains("ERROR") Then
                    msgColor = clrRed
                ElseIf rest.Contains("System started") OrElse rest.Contains("AUTO mode") OrElse rest.Contains("MANUAL mode") Then
                    msgColor = Color.White
                End If
                e.Graphics.DrawString(rest, e.Font, New SolidBrush(msgColor), x, y)
                Return
            End If
        End If
        e.Graphics.DrawString(text, e.Font, New SolidBrush(clrLogInfo), x, y)
    End Sub

    Private Sub DrawRoundedButton(e As PaintEventArgs, btn As Button,
                                  fill As Color, textColor As Color,
                                  Optional borderColor As Color = Nothing)
        Dim radius As Integer = 5
        Dim r As Integer = radius * 2
        Dim rect As New Rectangle(0, 0, btn.Width - 1, btn.Height - 1)
        Dim path As New GraphicsPath()
        Dim g As Graphics = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit
        path.AddArc(rect.X, rect.Y, r, r, 180, 90)
        path.AddArc(rect.Right - r, rect.Y, r, r, 270, 90)
        path.AddArc(rect.Right - r, rect.Bottom - r, r, r, 0, 90)
        path.AddArc(rect.X, rect.Bottom - r, r, r, 90, 90)
        path.CloseFigure()
        g.FillRectangle(New SolidBrush(If(btn.Parent IsNot Nothing, btn.Parent.BackColor, clrPageBg)), 0, 0, btn.Width + 1, btn.Height + 1)
        g.SetClip(path)
        g.FillPath(New SolidBrush(fill), path)
        g.ResetClip()
        If borderColor <> Color.Empty Then
            g.DrawPath(New Pen(borderColor, 1.0F), path)
        End If
        Using sf As New StringFormat() With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center}
            g.DrawString(btn.Text, btn.Font, New SolidBrush(textColor),
                         New RectangleF(rect.X, rect.Y, rect.Width, rect.Height), sf)
        End Using
    End Sub

    Private Sub BtnAuto_Paint(sender As Object, e As PaintEventArgs)
        DrawRoundedButton(e, BtnAuto, BtnAuto.BackColor, Color.White)
    End Sub
    Private Sub BtnManual_Paint(sender As Object, e As PaintEventArgs)
        If BtnManual.BackColor = Color.FromArgb(226, 232, 240) Then
            DrawRoundedButton(e, BtnManual, BtnManual.BackColor, clrSubFg)
        Else
            DrawRoundedButton(e, BtnManual, BtnManual.BackColor, Color.White)
        End If
    End Sub
    Private Sub btnsendSMS_Paint(sender As Object, e As PaintEventArgs)
        DrawRoundedButton(e, btnsendSMS, btnsendSMS.BackColor, Color.White)
    End Sub
    Private Sub btnInsertSave_Paint(sender As Object, e As PaintEventArgs)
        DrawRoundedButton(e, btnInsertSave, btnInsertSave.BackColor, Color.White)
    End Sub
    Private Sub btnInsertCancel_Paint(sender As Object, e As PaintEventArgs)
        DrawRoundedButton(e, btnInsertCancel, btnInsertCancel.BackColor, clrSubFg, clrBorder)
    End Sub
    Private Sub btnViewSubscriptions_Paint(sender As Object, e As PaintEventArgs)
        DrawRoundedButton(e, btnViewSubscriptions, btnViewSubscriptions.BackColor, Color.White)
    End Sub
    Private Sub btnRefresh_Paint(sender As Object, e As PaintEventArgs)
        DrawRoundedButton(e, btnRefresh, btnRefresh.BackColor, Color.White)
    End Sub
    Private Sub btnClear_Paint(sender As Object, e As PaintEventArgs)
        DrawRoundedButton(e, btnClear, btnClear.BackColor, Color.White)
    End Sub

    Private Sub BtnAuto_MouseEnter(s As Object, e As EventArgs)
        If BtnAuto.Enabled Then BtnAuto.BackColor = Color.FromArgb(18, 80, 150) : BtnAuto.Invalidate()
    End Sub
    Private Sub BtnAuto_MouseLeave(s As Object, e As EventArgs)
        BtnAuto.BackColor = If(_isAutoMode, clrPrimary, Color.FromArgb(226, 232, 240)) : BtnAuto.Invalidate()
    End Sub
    Private Sub BtnManual_MouseEnter(s As Object, e As EventArgs)
        If BtnManual.Enabled Then BtnManual.BackColor = Color.FromArgb(18, 80, 150) : BtnManual.Invalidate()
    End Sub
    Private Sub BtnManual_MouseLeave(s As Object, e As EventArgs)
        BtnManual.BackColor = If(Not _isAutoMode, Color.FromArgb(234, 88, 12), Color.FromArgb(226, 232, 240)) : BtnManual.Invalidate()
    End Sub
    Private Sub btnsendSMS_MouseEnter(s As Object, e As EventArgs)
        btnsendSMS.BackColor = Color.FromArgb(22, 163, 74) : btnsendSMS.Invalidate()
    End Sub
    Private Sub btnsendSMS_MouseLeave(s As Object, e As EventArgs)
        btnsendSMS.BackColor = Color.FromArgb(34, 197, 94) : btnsendSMS.Invalidate()
    End Sub
    Private Sub btnInsertSave_MouseEnter(s As Object, e As EventArgs)
        btnInsertSave.BackColor = Color.FromArgb(18, 80, 150) : btnInsertSave.Invalidate()
    End Sub
    Private Sub btnInsertSave_MouseLeave(s As Object, e As EventArgs)
        btnInsertSave.BackColor = clrPrimary : btnInsertSave.Invalidate()
    End Sub
    Private Sub btnInsertCancel_MouseEnter(s As Object, e As EventArgs)
        btnInsertCancel.BackColor = clrPrimaryLight : btnInsertCancel.Invalidate()
    End Sub
    Private Sub btnInsertCancel_MouseLeave(s As Object, e As EventArgs)
        btnInsertCancel.BackColor = Color.White : btnInsertCancel.Invalidate()
    End Sub
    Private Sub btnViewSubscriptions_MouseEnter(s As Object, e As EventArgs)
        btnViewSubscriptions.BackColor = Color.FromArgb(18, 80, 150) : btnViewSubscriptions.Invalidate()
    End Sub
    Private Sub btnViewSubscriptions_MouseLeave(s As Object, e As EventArgs)
        btnViewSubscriptions.BackColor = clrPrimary : btnViewSubscriptions.Invalidate()
    End Sub
    Private Sub btnRefresh_MouseEnter(s As Object, e As EventArgs)
        btnRefresh.BackColor = Color.FromArgb(18, 80, 150) : btnRefresh.Invalidate()
    End Sub
    Private Sub btnRefresh_MouseLeave(s As Object, e As EventArgs)
        btnRefresh.BackColor = clrPrimary : btnRefresh.Invalidate()
    End Sub
    Private Sub btnClear_MouseEnter(s As Object, e As EventArgs)
        btnClear.BackColor = Color.FromArgb(80, 96, 115) : btnClear.Invalidate()
    End Sub
    Private Sub btnClear_MouseLeave(s As Object, e As EventArgs)
        btnClear.BackColor = Color.FromArgb(100, 116, 139) : btnClear.Invalidate()
    End Sub

    Private Sub Form1_Resize(sender As Object, e As EventArgs)
        If Me.ClientSize.Width = 0 OrElse Me.ClientSize.Height = 0 Then Exit Sub
        RepositionControls()
    End Sub

    Private Sub RepositionControls()
        If pnlGridContainer Is Nothing OrElse pnlLogContainer Is Nothing OrElse pnlTableWrapper Is Nothing Then Exit Sub

        Dim W As Integer = studentlistpanel.Width
        Dim H As Integer = studentlistpanel.Height
        If W < 10 OrElse H < 10 Then Exit Sub

        studentlistpanel.BackColor = clrPageBg

        Dim scaleX As Single = W / REF_W
        Dim scaleY As Single = H / REF_H
        Dim scale As Single = Math.Min(scaleX, scaleY)

        Dim fontTitle As Single = 13.0F
        Dim fontDate As Single = 7.5F
        Dim fontTime As Single = 7.5F
        Dim fontBtn As Single = 7.0F
        Dim fontGrid As Single = 7.5F
        Dim fontSub As Single = 7.0F
        Dim fontBadge As Single = 6.5F
        Dim fontLog As Single = 7.5F
        Dim fontInsert As Single = 8.0F
        Dim fontInsertLabel As Single = 6.5F
        Dim fontGrade As Single = 7.0F

        Dim mL As Integer = CInt(16 * scaleX)
        Dim mB As Integer = CInt(8 * scaleY)
        Dim mT As Integer = CInt(8 * scaleY)
        Dim btnH As Integer = CInt(22 * scaleY)
        Dim btnW As Integer = CInt(72 * scaleX)
        Dim btnGap As Integer = CInt(4 * scaleX)
        Dim cornerR As Integer = 6
        Dim colGap As Integer = CInt(8 * scaleX)

        Dim insertColW As Integer = Math.Min(CInt(240 * scaleX), CInt(W * 0.27F))
        insertColW = Math.Max(170, insertColW)

        Dim leftX As Integer = mL
        Dim leftW As Integer = W - mL - insertColW - colGap - mL
        Dim insertLeft As Integer = leftX + leftW + colGap
        Dim formRight As Integer = W - mL

        Dim titleH As Integer = CInt(24 * scaleY)
        lblTitle.AutoSize = False
        lblTitle.Left = leftX
        lblTitle.Top = mT
        lblTitle.Width = Math.Min(CInt(360 * scaleX), leftW)
        lblTitle.Height = titleH
        lblTitle.Font = New Font("Segoe UI", fontTitle, FontStyle.Bold)
        lblTitle.ForeColor = clrPrimary
        lblTitle.Text = "SMS SUBSCRIPTION"
        lblTitle.BackColor = clrPageBg
        lblTitle.BringToFront()

        lblDate.AutoSize = False
        lblDate.Text = DateTime.Now.ToString("MMMM dd, yyyy")
        lblDate.Left = leftX
        lblDate.Top = lblTitle.Bottom + CInt(1 * scaleY)
        lblDate.Width = CInt(200 * scaleX)
        lblDate.Height = CInt(16 * scaleY)
        lblDate.Font = New Font("Segoe UI Semibold", fontDate, FontStyle.Bold)
        lblDate.ForeColor = clrPrimary
        lblDate.BackColor = clrPageBg
        lblDate.BringToFront()

        lblTime.AutoSize = False
        lblTime.Height = CInt(20 * scaleY)
        lblTime.Width = CInt(120 * scaleX)
        lblTime.Left = formRight - lblTime.Width
        lblTime.Top = lblDate.Top
        lblTime.Font = New Font("Segoe UI Semibold", fontTime, FontStyle.Bold)
        lblTime.ForeColor = clrPrimary
        lblTime.TextAlign = ContentAlignment.MiddleCenter
        lblTime.BackColor = clrPrimaryLight
        ApplyRoundedLabel(lblTime)
        lblTime.BringToFront()

        Dim barTop As Integer = lblDate.Bottom + CInt(6 * scaleY)

        For Each btn As Button In {BtnAuto, BtnManual, btnsendSMS, btnInsertSave,
                                    btnInsertCancel, btnViewSubscriptions,
                                    btnRefresh, btnClear}
            btn.FlatStyle = FlatStyle.Flat
            btn.FlatAppearance.BorderSize = 0
            btn.FlatAppearance.MouseOverBackColor = Color.Empty
            btn.FlatAppearance.MouseDownBackColor = Color.Empty
            btn.UseVisualStyleBackColor = False
        Next

        BtnAuto.Width = btnW : BtnAuto.Height = btnH
        BtnAuto.Left = leftX : BtnAuto.Top = barTop
        BtnAuto.Font = New Font("Segoe UI Semibold", fontBtn, FontStyle.Bold)
        BtnAuto.Cursor = Cursors.Hand : BtnAuto.BringToFront()

        BtnManual.Width = btnW : BtnManual.Height = btnH
        BtnManual.Left = BtnAuto.Right + btnGap : BtnManual.Top = barTop
        BtnManual.Font = New Font("Segoe UI Semibold", fontBtn, FontStyle.Bold)
        BtnManual.Cursor = Cursors.Hand : BtnManual.BringToFront()

        Dim sendSmsW As Integer = CInt(85 * scaleX)
        btnsendSMS.Width = sendSmsW : btnsendSMS.Height = btnH
        btnsendSMS.Left = BtnManual.Right + btnGap : btnsendSMS.Top = barTop
        btnsendSMS.Font = New Font("Segoe UI Semibold", fontBtn, FontStyle.Bold)
        btnsendSMS.Cursor = Cursors.Hand : btnsendSMS.BringToFront()
        ApplyRoundedButton(btnsendSMS)

        Dim afterBtn As Integer = BtnManual.Right + btnGap + sendSmsW + btnGap

        lblRecordCount.AutoSize = False : lblRecordCount.Left = afterBtn
        lblRecordCount.Top = barTop + CInt(1 * scaleY) : lblRecordCount.Width = CInt(58 * scaleX)
        lblRecordCount.Height = CInt(20 * scaleY) : lblRecordCount.Font = New Font("Segoe UI", fontSub)
        lblRecordCount.ForeColor = clrSubFg : lblRecordCount.BackColor = Color.FromArgb(226, 232, 240)
        lblRecordCount.TextAlign = ContentAlignment.MiddleCenter
        ApplyRoundedLabel(lblRecordCount)
        lblRecordCount.BringToFront()

        Dim viewSubW As Integer = Math.Max(95, CInt(115 * scaleX))
        btnViewSubscriptions.Left = lblRecordCount.Right + btnGap : btnViewSubscriptions.Top = barTop
        btnViewSubscriptions.Width = viewSubW : btnViewSubscriptions.Height = btnH
        btnViewSubscriptions.Font = New Font("Segoe UI Semibold", Math.Max(5.5F, 6.5F * scale), FontStyle.Bold)
        btnViewSubscriptions.Cursor = Cursors.Hand : btnViewSubscriptions.BringToFront()
        ApplyRoundedButton(btnViewSubscriptions)

        Dim cmbW As Integer = Math.Max(90, CInt(105 * scaleX))
        cmbPorts.Top = barTop + CInt(1 * scaleY) : cmbPorts.Width = cmbW
        cmbPorts.Left = formRight - cmbW : cmbPorts.Font = New Font("Segoe UI", fontSub)
        cmbPorts.FlatStyle = FlatStyle.Flat : cmbPorts.BackColor = Color.White
        cmbPorts.BringToFront()

        lblPortLabel.AutoSize = False : lblPortLabel.Text = "COM Port:"
        lblPortLabel.Height = CInt(20 * scaleY) : lblPortLabel.Top = barTop + CInt(2 * scaleY)
        lblPortLabel.Font = New Font("Segoe UI", fontSub) : lblPortLabel.ForeColor = clrSubFg
        lblPortLabel.BackColor = Color.Transparent : lblPortLabel.Width = CInt(58 * scaleX)
        lblPortLabel.Left = cmbPorts.Left - lblPortLabel.Width - CInt(3 * scaleX)
        lblPortLabel.BringToFront()

        Dim statusTop As Integer = barTop + btnH + CInt(3 * scaleY)
        lblModemStatus.AutoSize = False : lblModemStatus.Left = leftX : lblModemStatus.Top = statusTop
        lblModemStatus.Width = CInt(220 * scaleX) : lblModemStatus.Height = CInt(13 * scaleY)
        lblModemStatus.Font = New Font("Segoe UI", fontSub) : lblModemStatus.BackColor = Color.Transparent
        lblModemStatus.BringToFront()

        lblPollStatus.AutoSize = False : lblPollStatus.Left = lblModemStatus.Right + CInt(10 * scaleX)
        lblPollStatus.Top = statusTop : lblPollStatus.Width = CInt(160 * scaleX) : lblPollStatus.Height = CInt(13 * scaleY)
        lblPollStatus.Font = New Font("Segoe UI", fontSub) : lblPollStatus.ForeColor = clrSubFg
        lblPollStatus.BackColor = Color.Transparent
        lblPollStatus.BringToFront()

        Dim hdrH As Integer = 22
        Dim pillRowH As Integer = Math.Max(16, CInt(18 * scaleY))
        Dim pillGap As Integer = CInt(3 * scaleX)
        Dim bodyPadV As Integer = CInt(5 * scaleY)
        Dim filterCardH As Integer = hdrH + bodyPadV + pillRowH * 2 + pillGap + bodyPadV + CInt(14 * scaleY)
        filterCardH = Math.Max(filterCardH, CInt(70 * scaleY))

        Dim filterTop As Integer = statusTop + CInt(16 * scaleY) + CInt(5 * scaleY)
        filterTop = Math.Max(filterTop, lblTitle.Bottom + CInt(52 * scaleY))

        pnlFilterRow.Left = leftX : pnlFilterRow.Top = filterTop
        pnlFilterRow.Width = leftW : pnlFilterRow.Height = filterCardH
        pnlFilterRow.BringToFront()

        pnlGradeCard.Left = 0 : pnlGradeCard.Top = 0
        pnlGradeCard.Width = leftW : pnlGradeCard.Height = filterCardH
        pnlGradeCard.Tag = cornerR
        ApplyRoundedRegion(pnlGradeCard) : pnlGradeCard.Invalidate()

        Dim pnlGradeHeader As Panel = TryCast(pnlGradeCard.Controls.Find("pnlGradeHeader", False).FirstOrDefault(), Panel)
        If pnlGradeHeader IsNot Nothing Then
            pnlGradeHeader.Height = hdrH
            If lblGradeCount IsNot Nothing Then lblGradeCount.Width = CInt(90 * scaleX)
            pnlGradeHeader.Invalidate()
        End If

        Dim pnlGradeBody As Panel = TryCast(pnlGradeCard.Controls.Find("pnlGradeBody", False).FirstOrDefault(), Panel)
        If pnlGradeBody IsNot Nothing Then
            pnlGradeBody.Left = 0 : pnlGradeBody.Top = hdrH
            pnlGradeBody.Width = leftW : pnlGradeBody.Height = filterCardH - hdrH

            Dim allGradeBtns As Button() = GradeButtons()
            Dim perRow As Integer = 7
            Dim padL As Integer = CInt(6 * scaleX) : Dim padR As Integer = CInt(6 * scaleX)
            Dim sp As Integer = CInt(3 * scaleX)
            Dim availW As Integer = leftW - padL - padR
            Dim pillW As Integer = (availW - sp * (perRow - 1)) \ perRow

            For idx As Integer = 0 To allGradeBtns.Length - 1
                Dim col As Integer = idx Mod perRow
                Dim row As Integer = idx \ perRow
                Dim btn As Button = allGradeBtns(idx)
                btn.AutoSize = False
                btn.Width = pillW : btn.Height = pillRowH
                btn.Left = padL + col * (pillW + sp)
                btn.Top = bodyPadV + row * (pillRowH + pillGap)
                btn.Font = New Font("Segoe UI", fontGrade, FontStyle.Bold)
                btn.FlatStyle = FlatStyle.Flat
                btn.FlatAppearance.BorderSize = 0
                btn.FlatAppearance.BorderColor = Color.Empty
                btn.FlatAppearance.MouseOverBackColor = Color.Empty
                btn.FlatAppearance.MouseDownBackColor = Color.Empty
                btn.UseVisualStyleBackColor = False
                btn.Invalidate()
                ApplyRoundedButton(btn, 3)
            Next

            Dim lnkFont As New Font("Segoe UI", Math.Max(5.5F, 6.5F * scale))
            Dim linksY As Integer = bodyPadV + pillRowH * 2 + pillGap + CInt(2 * scaleY)

            If lnkDeselectAll IsNot Nothing Then
                lnkDeselectAll.AutoSize = True : lnkDeselectAll.Font = lnkFont
                lnkDeselectAll.Top = linksY
                lnkDeselectAll.Left = pnlGradeBody.Width - lnkDeselectAll.PreferredWidth - CInt(6 * scaleX)
                lnkDeselectAll.BringToFront()
            End If
            If lnkSelectAll IsNot Nothing Then
                lnkSelectAll.AutoSize = True : lnkSelectAll.Font = lnkFont
                lnkSelectAll.Top = linksY
                lnkSelectAll.Left = If(lnkDeselectAll IsNot Nothing,
                                       lnkDeselectAll.Left - lnkSelectAll.PreferredWidth - CInt(6 * scaleX),
                                       pnlGradeBody.Width - CInt(100 * scaleX))
                lnkSelectAll.BringToFront()
            End If
        End If

        Dim contentTop As Integer = filterTop + filterCardH + CInt(6 * scaleY)
        Dim contentH As Integer = H - contentTop - mB
        Dim logLabelH As Integer = CInt(14 * scaleY)
        Dim logGap As Integer = CInt(4 * scaleY)
        Dim secGap2 As Integer = CInt(6 * scaleY)
        Dim totalInner As Integer = contentH - logLabelH - logGap - secGap2
        Dim utilBtnH As Integer = CInt(18 * scaleY)
        Dim utilBtnW As Integer = CInt(65 * scaleX)
        Dim gridH As Integer = Math.Max(60, CInt(totalInner * 0.65F))
        Dim logH As Integer = Math.Max(50, totalInner - gridH)

        pnlGridContainer.Left = leftX : pnlGridContainer.Top = contentTop
        pnlGridContainer.Width = leftW : pnlGridContainer.Height = gridH
        pnlGridContainer.Tag = cornerR : pnlGridContainer.BringToFront() : pnlGridContainer.Invalidate()
        ApplyRoundedRegion(pnlGridContainer)
        pnlTableWrapper.Left = 0 : pnlTableWrapper.Top = 0
        pnlTableWrapper.Width = pnlGridContainer.ClientSize.Width
        pnlTableWrapper.Height = pnlGridContainer.ClientSize.Height
        dgv_attendance.ColumnHeadersHeight = CInt(28 * scaleY)
        dgv_attendance.RowTemplate.Height = CInt(30 * scaleY)
        dgv_attendance.DefaultCellStyle.Font = New Font("Segoe UI", fontGrid)
        For Each col As DataGridViewColumn In dgv_attendance.Columns
            col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
            col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
            col.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            col.Resizable = DataGridViewTriState.False
        Next

        Dim logLabelTop As Integer = pnlGridContainer.Bottom + secGap2
        lblLogTitle.AutoSize = False : lblLogTitle.Left = leftX : lblLogTitle.Top = logLabelTop
        lblLogTitle.Width = CInt(130 * scaleX) : lblLogTitle.Height = logLabelH
        lblLogTitle.Text = "System Logs"
        lblLogTitle.Font = New Font("Segoe UI Semibold", fontBadge, FontStyle.Bold)
        lblLogTitle.ForeColor = clrSubFg : lblLogTitle.BackColor = Color.Transparent
        lblLogTitle.BringToFront()

        btnRefresh.Width = utilBtnW : btnRefresh.Height = utilBtnH
        btnRefresh.Top = logLabelTop + (logLabelH - utilBtnH) \ 2
        btnRefresh.Left = leftX + leftW - utilBtnW * 2 - btnGap
        btnRefresh.Font = New Font("Segoe UI Semibold", Math.Max(5.0F, 6.0F * scale), FontStyle.Bold)
        btnRefresh.BringToFront()

        btnClear.Width = utilBtnW : btnClear.Height = utilBtnH
        btnClear.Top = btnRefresh.Top : btnClear.Left = leftX + leftW - utilBtnW
        btnClear.Font = New Font("Segoe UI Semibold", Math.Max(5.0F, 6.0F * scale), FontStyle.Bold)
        btnClear.BringToFront()

        Dim logTop As Integer = logLabelTop + logLabelH + logGap
        Dim logBottom As Integer = logTop + logH
        pnlLogContainer.BackColor = clrLogBg
        pnlLogContainer.Left = leftX : pnlLogContainer.Top = logTop
        pnlLogContainer.Width = leftW : pnlLogContainer.Height = logH
        pnlLogContainer.Tag = cornerR : pnlLogContainer.BringToFront() : pnlLogContainer.Invalidate()
        ApplyRoundedRegion(pnlLogContainer)
        lbLogs.Font = New Font("Consolas", fontLog)
        lbLogs.ForeColor = clrLogInfo : lbLogs.BackColor = clrLogBg : lbLogs.BorderStyle = BorderStyle.None

        If BtnSmsTimeIn IsNot Nothing AndAlso BtnSmsTimeBoth IsNot Nothing Then
            Dim smsBtnH As Integer = btnH
            Dim smsBtnW As Integer = (insertColW - btnGap) \ 2

            BtnSmsTimeIn.Left = insertLeft
            BtnSmsTimeIn.Top = filterTop
            BtnSmsTimeIn.Width = smsBtnW
            BtnSmsTimeIn.Height = smsBtnH
            BtnSmsTimeIn.Font = New Font("Segoe UI Semibold", Math.Max(5.5F, fontBtn * scale), FontStyle.Bold)
            BtnSmsTimeIn.BringToFront()
            ApplyRoundedButton(BtnSmsTimeIn)

            BtnSmsTimeBoth.Left = insertLeft + smsBtnW + btnGap
            BtnSmsTimeBoth.Top = filterTop
            BtnSmsTimeBoth.Width = smsBtnW
            BtnSmsTimeBoth.Height = smsBtnH
            BtnSmsTimeBoth.Font = New Font("Segoe UI Semibold", Math.Max(5.5F, fontBtn * scale), FontStyle.Bold)
            BtnSmsTimeBoth.BringToFront()
            ApplyRoundedButton(BtnSmsTimeBoth)
        End If

        Dim insertPanelTop As Integer = filterTop + btnH + CInt(4 * scaleY)

        If pnlInsertSubscription IsNot Nothing Then
            Dim iW As Integer = insertColW
            Dim pad As Integer = CInt(10 * scaleX)
            Dim fieldW As Integer = iW - pad * 2
            Dim fieldH As Integer = Math.Max(22, CInt(22 * scaleY))
            Dim labelH2 As Integer = Math.Max(12, CInt(12 * scaleY))
            Dim lbl2fld As Integer = Math.Max(2, CInt(3 * scaleY))
            Dim secGap3 As Integer = Math.Max(CInt(8 * scaleY), CInt(10 * scaleY))
            Dim saveBtnH As Integer = Math.Max(28, CInt(28 * scaleY))
            Dim btnSp As Integer = Math.Max(4, CInt(5 * scaleY))
            Dim insertHeaderH As Integer = 50

            Dim insertTotalH As Integer = logBottom - insertPanelTop

            pnlInsertSubscription.Left = insertLeft
            pnlInsertSubscription.Top = insertPanelTop
            pnlInsertSubscription.Width = iW
            pnlInsertSubscription.Height = insertTotalH
            pnlInsertSubscription.Visible = True
            pnlInsertSubscription.BringToFront()
            pnlInsertSubscription.Invalidate()

            lblInsertTitle.Visible = False : lblInsertSubtitle.Visible = False
            pnlInsertScroll.Left = 0 : pnlInsertScroll.Top = insertHeaderH
            pnlInsertScroll.Width = iW : pnlInsertScroll.Height = Math.Max(1, insertTotalH - insertHeaderH)
            pnlInsertScroll.AutoScroll = True

            For Each ctrl As Control In pnlInsertScroll.Controls
                RemoveHandler ctrl.MouseWheel, AddressOf pnlInsertScroll_MouseWheel
                AddHandler ctrl.MouseWheel, AddressOf pnlInsertScroll_MouseWheel
            Next

            Dim curY As Integer = CInt(4 * scaleY)

            lblInsertLRN.AutoSize = False : lblInsertLRN.Left = pad : lblInsertLRN.Top = curY
            lblInsertLRN.Width = fieldW : lblInsertLRN.Height = labelH2
            lblInsertLRN.Font = New Font("Segoe UI Semibold", fontInsertLabel, FontStyle.Bold)
            lblInsertLRN.ForeColor = clrBodyFg : lblInsertLRN.BackColor = Color.Transparent
            curY += labelH2 + lbl2fld
            txtInsertLRN.Left = pad : txtInsertLRN.Top = curY : txtInsertLRN.Width = fieldW : txtInsertLRN.Height = fieldH
            txtInsertLRN.Font = New Font("Segoe UI", fontInsert) : curY += fieldH + secGap3

            lblInsertStudentName.AutoSize = False : lblInsertStudentName.Left = pad : lblInsertStudentName.Top = curY
            lblInsertStudentName.Width = fieldW : lblInsertStudentName.Height = labelH2
            lblInsertStudentName.Font = New Font("Segoe UI Semibold", fontInsertLabel, FontStyle.Bold)
            lblInsertStudentName.ForeColor = clrBodyFg : lblInsertStudentName.BackColor = Color.Transparent
            curY += labelH2 + lbl2fld
            txtInsertStudentName.Left = pad : txtInsertStudentName.Top = curY : txtInsertStudentName.Width = fieldW : txtInsertStudentName.Height = fieldH
            txtInsertStudentName.Font = New Font("Segoe UI", fontInsert) : curY += fieldH + secGap3

            lblInsertGuardianName.AutoSize = False : lblInsertGuardianName.Left = pad : lblInsertGuardianName.Top = curY
            lblInsertGuardianName.Width = fieldW : lblInsertGuardianName.Height = labelH2
            lblInsertGuardianName.Font = New Font("Segoe UI Semibold", fontInsertLabel, FontStyle.Bold)
            lblInsertGuardianName.ForeColor = clrBodyFg : lblInsertGuardianName.BackColor = Color.Transparent
            curY += labelH2 + lbl2fld
            txtInsertGuardianName.Left = pad : txtInsertGuardianName.Top = curY : txtInsertGuardianName.Width = fieldW : txtInsertGuardianName.Height = fieldH
            txtInsertGuardianName.Font = New Font("Segoe UI", fontInsert) : curY += fieldH + secGap3

            lblInsertGuardianNumber.AutoSize = False : lblInsertGuardianNumber.Left = pad : lblInsertGuardianNumber.Top = curY
            lblInsertGuardianNumber.Width = fieldW : lblInsertGuardianNumber.Height = labelH2
            lblInsertGuardianNumber.Font = New Font("Segoe UI Semibold", fontInsertLabel, FontStyle.Bold)
            lblInsertGuardianNumber.ForeColor = clrBodyFg : lblInsertGuardianNumber.BackColor = Color.Transparent
            curY += labelH2 + lbl2fld
            txtInsertGuardianNumber.Left = pad : txtInsertGuardianNumber.Top = curY : txtInsertGuardianNumber.Width = fieldW : txtInsertGuardianNumber.Height = fieldH
            txtInsertGuardianNumber.Font = New Font("Segoe UI", fontInsert) : curY += fieldH + secGap3

            lblInsertPlan.AutoSize = False : lblInsertPlan.Left = pad : lblInsertPlan.Top = curY
            lblInsertPlan.Width = fieldW : lblInsertPlan.Height = labelH2
            lblInsertPlan.Font = New Font("Segoe UI Semibold", fontInsertLabel, FontStyle.Bold)
            lblInsertPlan.ForeColor = clrBodyFg : lblInsertPlan.BackColor = Color.Transparent
            curY += labelH2 + lbl2fld

            cmbInsertPlan.Left = pad
            cmbInsertPlan.Top = curY
            cmbInsertPlan.Width = fieldW
            cmbInsertPlan.Font = New Font("Segoe UI", fontInsert)
            curY += cmbInsertPlan.Height + secGap3

            btnInsertSave.Left = pad : btnInsertSave.Top = curY
            btnInsertSave.Width = fieldW : btnInsertSave.Height = saveBtnH
            btnInsertSave.Font = New Font("Segoe UI Semibold", fontInsertLabel, FontStyle.Bold)
            curY += saveBtnH + btnSp

            btnInsertCancel.Left = pad : btnInsertCancel.Top = curY
            btnInsertCancel.Width = fieldW : btnInsertCancel.Height = saveBtnH
            btnInsertCancel.Font = New Font("Segoe UI Semibold", fontInsertLabel, FontStyle.Bold)
            curY += saveBtnH + Math.Max(10, CInt(10 * scaleY))
        End If

        lblTitle.BringToFront()
        lblDate.BringToFront()
        lblTime.BringToFront()
        lblModemStatus.BringToFront()
        lblPollStatus.BringToFront()
        lblRecordCount.BringToFront()
        lblPortLabel.BringToFront()
        cmbPorts.BringToFront()
        btnViewSubscriptions.BringToFront()
        pnlFilterRow.BringToFront()
        If BtnSmsTimeIn IsNot Nothing Then BtnSmsTimeIn.BringToFront()
        If BtnSmsTimeBoth IsNot Nothing Then BtnSmsTimeBoth.BringToFront()
    End Sub

    Private Sub ApplyRoundedLabel(lbl As Label)
        If lbl.Width <= 0 OrElse lbl.Height <= 0 Then Exit Sub
        Dim radius As Integer = lbl.Height \ 2
        Dim path As New GraphicsPath()
        path.AddArc(0, 0, radius * 2, radius * 2, 180, 90)
        path.AddArc(lbl.Width - radius * 2, 0, radius * 2, radius * 2, 270, 90)
        path.AddArc(lbl.Width - radius * 2, lbl.Height - radius * 2, radius * 2, radius * 2, 0, 90)
        path.AddArc(0, lbl.Height - radius * 2, radius * 2, radius * 2, 90, 90)
        path.CloseFigure()
        lbl.Region = New Region(path)
    End Sub

    Private Sub ApplyRoundedButton(btn As Button, Optional radius As Integer = 4)
        If btn.Width <= 0 OrElse btn.Height <= 0 Then Exit Sub
        Dim r As Integer = Math.Min(radius * 2, Math.Min(btn.Width - 1, btn.Height - 1))
        Dim path As New GraphicsPath()
        path.AddArc(0, 0, r, r, 180, 90)
        path.AddArc(btn.Width - r - 1, 0, r, r, 270, 90)
        path.AddArc(btn.Width - r - 1, btn.Height - r - 1, r, r, 0, 90)
        path.AddArc(0, btn.Height - r - 1, r, r, 90, 90)
        path.CloseFigure()
        btn.Region = New Region(path)
    End Sub

    Private Sub SetAutoMode()
        _isAutoMode = True
        BtnAuto.Enabled = True : BtnManual.Enabled = True
        btnsendSMS.Visible = False
        BtnAuto.BackColor = clrPrimary : BtnManual.BackColor = Color.FromArgb(226, 232, 240)
        BtnAuto.Text = "⚡  AUTO" : BtnManual.Text = "✋  MANUAL"
        BtnAuto.Invalidate() : BtnManual.Invalidate()
        selectedAttendanceID = -1
        selectedStudentName = ""
        selectedGuardianNumber = ""
        selectedLRN = ""
        If Not _isInitializing Then
            SaveAttendanceMode("AUTO")
            RepositionControls()
            AppendLog("=== AUTO mode ===")
        End If
    End Sub

    Private Sub SetManualMode()
        _isAutoMode = False
        BtnManual.Enabled = False : BtnAuto.Enabled = True
        btnsendSMS.Visible = True : btnsendSMS.BackColor = Color.FromArgb(34, 197, 94)
        btnsendSMS.Enabled = False
        btnsendSMS.Text = "📤  SEND SMS"
        BtnManual.BackColor = Color.FromArgb(234, 88, 12)
        BtnAuto.BackColor = Color.FromArgb(226, 232, 240)
        BtnAuto.Text = "⚡  AUTO" : BtnManual.Text = "✋  MANUAL"
        BtnAuto.Invalidate() : BtnManual.Invalidate() : btnsendSMS.Invalidate()
        If Not _isInitializing Then
            SaveAttendanceMode("MANUAL")
            LoadAttendanceGrid()
            RepositionControls()
            AppendLog("=== MANUAL mode ===")
        End If
    End Sub

    Private Sub BtnAuto_Click(sender As Object, e As EventArgs) Handles BtnAuto.Click
        SetAutoMode()
    End Sub

    Private Sub BtnManual_Click(sender As Object, e As EventArgs) Handles BtnManual.Click
        SetManualMode()
    End Sub

    ' ══════════════════════════════════════════════════════════════════
    '  STATUS UPDATES  ← FIXED
    '  UpdateStatusTimeIn  : STATUS 0 → 1
    '  UpdateStatusTimeOut : STATUS 1 OR 2 → 3
    '    Accepts both 1 and 2 because manual sends promote 1→2 inline
    '    just before calling this, but a tiny race could still leave
    '    the record at STATUS=1 when this UPDATE fires.
    ' ══════════════════════════════════════════════════════════════════
    Private Sub UpdateStatusTimeIn(attendanceId As Integer)
        Try
            Dim checkSql As String =
                "SELECT STATUS FROM attendance_table WHERE ATTENDANCE_ID = @id LIMIT 1"
            Dim checkParams As New Dictionary(Of String, Object) From {{"@id", attendanceId}}
            Dim currentStatusObj As Object = General.FetchScalar(checkSql, checkParams)

            If currentStatusObj Is Nothing OrElse IsDBNull(currentStatusObj) Then
                AppendLog("WARNING: No attendance record found for ID " & attendanceId & " — cannot update status.")
                Return
            End If

            Dim statusVal As Integer = Convert.ToInt32(currentStatusObj)

            Select Case statusVal
                Case 1
                    AppendLog("INFO: ID " & attendanceId & " is already STATUS=1 (Time-In SMS was already sent). No update needed.")
                    Return
                Case 2
                    AppendLog("INFO: ID " & attendanceId & " is STATUS=2 (Timeout Pending) — Time-In already sent. Skipping.")
                    Return
                Case 3
                    AppendLog("INFO: ID " & attendanceId & " is STATUS=3 (All Sent) — no update needed.")
                    Return
                Case 0
                    ' Expected — proceed
                Case Else
                    AppendLog("WARNING: ID " & attendanceId & " has unexpected STATUS=" & statusVal & ". Skipping update.")
                    Return
            End Select

            Dim sql As String =
                "UPDATE attendance_table SET STATUS = 1 " &
                "WHERE ATTENDANCE_ID = @id AND STATUS = 0"
            Dim params As New Dictionary(Of String, Object) From {{"@id", attendanceId}}
            If General.ExecuteQuery(sql, params) Then
                AppendLog("STATUS 0 → 1  (Time-In SMS sent, ID " & attendanceId & ")")
            Else
                AppendLog("WARNING: STATUS update for Time-In had no effect (ID " & attendanceId & ").")
            End If
        Catch ex As Exception
            AppendLog("DB update error (TimeIn): " & ex.Message)
        End Try
    End Sub

    Private Sub UpdateStatusTimeOut(attendanceId As Integer)
        Try
            ' Accept STATUS 1 or 2:
            '   STATUS 2 = promoted by auto-promote (normal auto path)
            '   STATUS 1 = manual send where promote ran inline but a
            '              race left it at 1 — this covers that edge case
            Dim sql As String =
                "UPDATE attendance_table SET STATUS = 3 " &
                "WHERE ATTENDANCE_ID = @id AND STATUS IN (1, 2)"
            Dim params As New Dictionary(Of String, Object) From {{"@id", attendanceId}}
            If General.ExecuteQuery(sql, params) Then
                AppendLog("STATUS → 3  (Time-Out SMS sent, ID " & attendanceId & ")")
            Else
                AppendLog("WARNING: STATUS update for Time-Out had no effect (ID " & attendanceId & ").")
            End If
        Catch ex As Exception
            AppendLog("DB update error (TimeOut): " & ex.Message)
        End Try
    End Sub

    Private Sub RecordSmsFailure(attendanceId As Integer, reason As String)
        Try
            Dim sql As String = "INSERT INTO sms_failure_log(ATTENDANCE_ID,FAIL_REASON) VALUES(@id,@r)"
            Dim params As New Dictionary(Of String, Object) From {{"@id", attendanceId}, {"@r", reason}}
            General.ExecuteQuery(sql, params)
        Catch ex As Exception
            AppendLog("DB failure log error: " & ex.Message)
        End Try
    End Sub

    Private Sub LoadAttendanceGrid()
        Try
            Dim checkedGrades As New List(Of String)
            For Each kvp In _gradeChecked
                If kvp.Value AndAlso kvp.Key.Tag IsNot Nothing Then checkedGrades.Add(kvp.Key.Tag.ToString())
            Next

            If checkedGrades.Count = 0 Then
                If dgv_attendance.InvokeRequired Then
                    dgv_attendance.Invoke(Sub() dgv_attendance.Rows.Clear())
                Else
                    dgv_attendance.Rows.Clear()
                End If
                _lastGridHash = ""
                AppendLog("No grade levels selected — grid cleared.")
                Return
            End If

            Dim gradeFilter As String = String.Join(",", checkedGrades)
            Using conn As MySqlConnection = General.GetConnection()
                conn.Open()
                Dim sql As String =
                "SELECT a.ATTENDANCE_ID, a.LRN, s.STUDENT_NAME, s.GUARDIAN_NAME, s.GUARDIAN_NUMBER, " &
                "       IFNULL(sub.SUBSCRIPTION_PLAN,'No Subscription') AS SUBSCRIPTION_PLAN, " &
                "       a.TIME_IN, a.TIME_OUT, a.STATUS, " &
                "       CASE a.STATUS " &
                "           WHEN 0 THEN 'Pending' " &
                "           WHEN 1 THEN 'Time-In ✓' " &
                "           WHEN 2 THEN 'Timeout Pending' " &
                "           WHEN 3 THEN 'All Sent ✓' " &
                "           ELSE 'Pending' " &
                "       END AS SMS_STATUS " &
                "FROM attendance_table a " &
                "INNER JOIN student_table s ON a.LRN = s.LRN " &
                "LEFT  JOIN subscription_table sub " &
                "        ON a.LRN = sub.LRN " &
                "       AND sub.Status = 'Active' " &
                "       AND sub.SUBSCRIPTION_PLAN <> 'No Subscription' " &
                "WHERE a.ATTENDANCE_DATE = CURDATE() " &
                "  AND s.YEAR_LEVEL IN (" & gradeFilter & ") " &
                "  AND sub.SUBSCRIPTION_PLAN IS NOT NULL " &
                "ORDER BY a.ATTENDANCE_ID ASC"

                Dim dt As New DataTable()
                Dim da As New MySqlDataAdapter(sql, conn)
                da.Fill(dt)

                If dgv_attendance.InvokeRequired Then
                    dgv_attendance.Invoke(Sub() PopulateGrid(dt))
                Else
                    PopulateGrid(dt)
                End If
            End Using
        Catch ex As Exception
            AppendLog("Grid load error: " & ex.Message)
        End Try
    End Sub

    Private Sub PopulateGrid(dt As DataTable)
        dgv_attendance.SuspendLayout()
        dgv_attendance.Visible = False
        dgv_attendance.Rows.Clear()

        For Each dr As DataRow In dt.Rows
            Dim i As Integer = dgv_attendance.Rows.Add()
            dgv_attendance.Rows(i).Cells("ATTENDANCE_ID").Value = dr("ATTENDANCE_ID").ToString()
            dgv_attendance.Rows(i).Cells("colLRN").Value = dr("LRN").ToString()
            dgv_attendance.Rows(i).Cells("colName").Value = dr("STUDENT_NAME").ToString()
            dgv_attendance.Rows(i).Cells("colGuardian").Value = dr("GUARDIAN_NAME").ToString()
            dgv_attendance.Rows(i).Cells("colPhone").Value = dr("GUARDIAN_NUMBER").ToString()
            dgv_attendance.Rows(i).Cells("colPlan").Value = dr("SUBSCRIPTION_PLAN").ToString()
            dgv_attendance.Rows(i).Cells("colStatus").Value = dr("SMS_STATUS").ToString()
            dgv_attendance.Rows(i).Cells("colStatusInt").Value = dr("STATUS").ToString()

            Dim rawIn As Object = dr("TIME_IN")
            dgv_attendance.Rows(i).Cells("colTimeIn").Value =
                If(rawIn IsNot Nothing AndAlso Not IsDBNull(rawIn) AndAlso rawIn.ToString() <> "",
                   FormatTime(rawIn.ToString()), "")

            Dim rawOut As Object = dr("TIME_OUT")
            dgv_attendance.Rows(i).Cells("colTimeOut").Value =
                If(rawOut IsNot Nothing AndAlso Not IsDBNull(rawOut) AndAlso rawOut.ToString() <> "",
                   FormatTime(rawOut.ToString()), "")
        Next

        lblRecordCount.Text = dt.Rows.Count & " record" & If(dt.Rows.Count = 1, "", "s")
        dgv_attendance.Visible = True
        dgv_attendance.ResumeLayout()
    End Sub

    Private Sub SetDoubleBuffered(ctrl As Control)
        Dim pi As Reflection.PropertyInfo = ctrl.GetType().GetProperty("DoubleBuffered",
            Reflection.BindingFlags.Instance Or Reflection.BindingFlags.NonPublic)
        If pi IsNot Nothing Then pi.SetValue(ctrl, True, Nothing)
    End Sub

    Private Sub HideScrollBar(ctrl As Control)
        Try
            ShowScrollBar(ctrl.Handle, SB_BOTH, False)
        Catch
        End Try
    End Sub

    Private Function FormatTime(rawTime As String) As String
        Try
            Return DateTime.Today.Add(TimeSpan.Parse(rawTime)).ToString("hh:mm tt")
        Catch
            Return rawTime
        End Try
    End Function

    Private Sub AppendLog(message As String)
        If lbLogs.InvokeRequired Then
            lbLogs.Invoke(Sub() AppendLog(message)) : Return
        End If
        lbLogs.Items.Add("[" & DateTime.Now.ToString("HH:mm:ss") & "] " & message)
        lbLogs.SelectedIndex = lbLogs.Items.Count - 1
    End Sub

    Public Class PendingSmsRecord
        Public Property AttendanceId As Integer
        Public Property Lrn As String
        Public Property StudentName As String
        Public Property GuardianName As String
        Public Property GuardianNumber As String
        Public Property SubscriptionPlan As String
        Public Property SubscriptionExpiry As Date
        Public Property SmsType As String
        Public Property TimeValue As String
    End Class

    Public Class BufferedDataGridView
        Inherits DataGridView
        Sub New()
            Me.DoubleBuffered = True
            SetStyle(ControlStyles.OptimizedDoubleBuffer Or
                 ControlStyles.AllPaintingInWmPaint Or
                 ControlStyles.UserPaint, True)
        End Sub
    End Class

    Private Sub studentlistpanel_Paint(sender As Object, e As PaintEventArgs) Handles studentlistpanel.Paint
    End Sub

End Class