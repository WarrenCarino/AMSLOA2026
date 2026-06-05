Imports System.Drawing.Drawing2D
Imports System.Runtime.InteropServices
Imports System.Windows.Forms.VisualStyles.VisualStyleElement

Public Class Student

    ' ══════════════════════════════════════════════════════════════════
    '  PROPERTIES — set by login.vb before Show() is called
    ' ══════════════════════════════════════════════════════════════════

    ''' <summary>The WindowState the login form was in when the user logged in.</summary>
    Public Property OpeningWindowState As FormWindowState = FormWindowState.Normal

    ''' <summary>
    ''' The restore bounds of the login form (its Normal-state size and screen position).
    ''' Used so Student opens at the exact same size/location when not maximized.
    ''' </summary>
    Public Property OpeningBounds As Rectangle = Rectangle.Empty

    ' ══════════════════════════════════════════════════════════════════
    '  PRIVATE FIELDS
    ' ══════════════════════════════════════════════════════════════════
    Private hoveredLabel As Label = Nothing
    Private activeLabel As Label = Nothing
    Private loadedForms As New Dictionary(Of Label, Form)

    ' ══════════════════════════════════════════════════════════════════
    '  DOUBLE-BUFFER / REDRAW HELPERS
    ' ══════════════════════════════════════════════════════════════════
    Protected Overrides ReadOnly Property CreateParams As System.Windows.Forms.CreateParams
        Get
            Dim cp As System.Windows.Forms.CreateParams = MyBase.CreateParams
            cp.ExStyle = cp.ExStyle Or &H2000000
            Return cp
        End Get
    End Property

    <DllImport("user32.dll")>
    Private Shared Function SendMessage(hWnd As IntPtr, msg As Integer, wParam As IntPtr, lParam As IntPtr) As IntPtr
    End Function

    Private Const WM_SETREDRAW As Integer = &HB

    Private Sub SuspendDrawing(ctrl As Control)
        SendMessage(ctrl.Handle, WM_SETREDRAW, IntPtr.Zero, IntPtr.Zero)
    End Sub

    Private Sub ResumeDrawing(ctrl As Control)
        SendMessage(ctrl.Handle, WM_SETREDRAW, New IntPtr(1), IntPtr.Zero)
        ctrl.Invalidate(True)
        ctrl.Update()
    End Sub

    Private Sub SetDoubleBuffered(ctrl As Control)
        Dim flags As Reflection.BindingFlags = Reflection.BindingFlags.SetProperty Or
                                               Reflection.BindingFlags.Instance Or
                                               Reflection.BindingFlags.NonPublic
        ctrl.GetType().InvokeMember("DoubleBuffered", flags, Nothing, ctrl, New Object() {True})
    End Sub

    ' ══════════════════════════════════════════════════════════════════
    '  FORM LOAD — apply login's window state immediately
    ' ══════════════════════════════════════════════════════════════════
    Private Sub Student_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.DoubleBuffered = True

        ' ── Resizable / full screen ───────────────────────────────────
        Me.FormBorderStyle = FormBorderStyle.Sizable
        Me.MinimumSize = New Size(900, 527)
        Me.MaximizeBox = True

        ' ── Sync window state with login form ─────────────────────────
        '    Set StartPosition to Manual so we can place it ourselves
        Me.StartPosition = FormStartPosition.Manual

        Select Case OpeningWindowState
            Case FormWindowState.Maximized
                ' Apply the restore bounds first so if the user un-maximizes
                ' later, the form snaps back to where login was.
                If OpeningBounds <> Rectangle.Empty Then
                    Me.Bounds = OpeningBounds
                End If
                Me.WindowState = FormWindowState.Maximized

            Case FormWindowState.Minimized
                ' Open minimised at the same normal-state position
                If OpeningBounds <> Rectangle.Empty Then
                    Me.Bounds = OpeningBounds
                End If
                Me.WindowState = FormWindowState.Minimized

            Case Else ' Normal
                If OpeningBounds <> Rectangle.Empty Then
                    Me.Bounds = OpeningBounds
                Else
                    Me.StartPosition = FormStartPosition.CenterScreen
                End If
                Me.WindowState = FormWindowState.Normal
        End Select

        SetDoubleBuffered(sidebar)
        SetDoubleBuffered(panel2)

        panel2.BackColor = Color.FromArgb(244, 244, 244)

        lbldashboard.Visible = True
        lblstudents.Visible = True
        lblsubscription.Visible = True
        lblattendance.Visible = True
        lbllogs.Visible = True
        lblannouncement.Visible = True
        lblsettings.Visible = True
        lbllogout.Visible = True

        pbdashboard.BackgroundImage = Nothing
        pbstudents.BackgroundImage = Nothing
        pbsubscription.BackgroundImage = Nothing
        pbattendance.BackgroundImage = Nothing
        pblogs.BackgroundImage = Nothing
        pbannouncement.BackgroundImage = Nothing
        pbsettings.BackgroundImage = Nothing
        pblogout.BackgroundImage = Nothing

        AddHandler Me.Resize, AddressOf Student_Resize
        RepositionControls()
        AddHoverEvents()

        SetPbImage(pbdashboard, GetDefaultImagePath(lbldashboard))
        SetPbImage(pbstudents, GetDefaultImagePath(lblstudents))
        SetPbImage(pbsubscription, GetDefaultImagePath(lblsubscription))
        SetPbImage(pbattendance, GetDefaultImagePath(lblattendance))
        SetPbImage(pblogs, GetDefaultImagePath(lbllogs))
        SetPbImage(pbannouncement, GetDefaultImagePath(lblannouncement))
        SetPbImage(pbsettings, GetDefaultImagePath(lblsettings))
        SetPbImage(pblogout, GetDefaultImagePath(lbllogout))

        SetAttendanceModeToAuto()

        NavLabel_Click(lbldashboard, EventArgs.Empty)
    End Sub

    ' ══════════════════════════════════════════════════════════════════
    '  NAVIGATE TO (called from child forms)
    ' ══════════════════════════════════════════════════════════════════
    Public Sub NavigateTo(target As String)
        Select Case target.ToLower()
            Case "dashboard"
                NavLabel_Click(lbldashboard, EventArgs.Empty)
            Case "students"
                NavLabel_Click(lblstudents, EventArgs.Empty)
            Case "subscription"
                NavLabel_Click(lblsubscription, EventArgs.Empty)
            Case "attendance"
                NavLabel_Click(lblattendance, EventArgs.Empty)
            Case "logs"
                NavLabel_Click(lbllogs, EventArgs.Empty)
            Case "announcement"
                NavLabel_Click(lblannouncement, EventArgs.Empty)
            Case "settings"
                NavLabel_Click(lblsettings, EventArgs.Empty)
        End Select
    End Sub

    ' ══════════════════════════════════════════════════════════════════
    '  ATTENDANCE MODE HELPER
    ' ══════════════════════════════════════════════════════════════════
    Private Sub SetAttendanceModeToAuto()
        Try
            Dim checkSql As String =
                "SELECT COUNT(*) FROM settings_table WHERE SETTING_KEY = 'attendance_mode'"
            Dim existsObj As Object = FetchScalar(checkSql, Nothing)
            Dim exists As Boolean = (existsObj IsNot Nothing AndAlso CInt(existsObj) > 0)

            Dim params As New Dictionary(Of String, Object) From {
                {"@key", "attendance_mode"},
                {"@mode", "AUTO"}
            }

            Dim sql As String = If(exists,
                "UPDATE settings_table SET FILE_PATH = @mode WHERE SETTING_KEY = @key",
                "INSERT INTO settings_table (SETTING_KEY, FILE_PATH) VALUES (@key, @mode)")

            ExecuteQuery(sql, params)
        Catch
        End Try
    End Sub

    ' ══════════════════════════════════════════════════════════════════
    '  RESIZE
    ' ══════════════════════════════════════════════════════════════════
    Private Sub Student_Resize(sender As Object, e As EventArgs)
        If Me.WindowState = FormWindowState.Minimized Then Exit Sub
        If Me.ClientSize.Width = 0 OrElse Me.ClientSize.Height = 0 Then Exit Sub
        RepositionControls()
        For Each kvp As KeyValuePair(Of Label, Form) In loadedForms
            If Not kvp.Value.IsDisposed AndAlso kvp.Value.Visible Then
                kvp.Value.Size = panel2.ClientSize
            End If
        Next
    End Sub

    ' ══════════════════════════════════════════════════════════════════
    '  IMAGE PATH HELPERS
    ' ══════════════════════════════════════════════════════════════════
    Private Function GetHoverImagePath(lbl As Label) As String
        If lbl Is lbldashboard Then Return Application.StartupPath & "\icons\dashboard_hover.png"
        If lbl Is lblstudents Then Return Application.StartupPath & "\icons\students_hover.png"
        If lbl Is lblsubscription Then Return Application.StartupPath & "\icons\subscription_hover.png"
        If lbl Is lblattendance Then Return Application.StartupPath & "\icons\attendance_hover.png"
        If lbl Is lbllogs Then Return Application.StartupPath & "\icons\logs_hover.png"
        If lbl Is lblannouncement Then Return Application.StartupPath & "\icons\announcement_hover.png"
        If lbl Is lblsettings Then Return Application.StartupPath & "\icons\settings_hover.png"
        If lbl Is lbllogout Then Return Application.StartupPath & "\icons\logout_hover.png"
        Return Nothing
    End Function

    Private Function GetDefaultImagePath(lbl As Label) As String
        If lbl Is lbldashboard Then Return Application.StartupPath & "\icons\dashboard_default.png"
        If lbl Is lblstudents Then Return Application.StartupPath & "\icons\students_default.png"
        If lbl Is lblsubscription Then Return Application.StartupPath & "\icons\subscription.png"
        If lbl Is lblattendance Then Return Application.StartupPath & "\icons\attendance_default.png"
        If lbl Is lbllogs Then Return Application.StartupPath & "\icons\logs_default.png"
        If lbl Is lblannouncement Then Return Application.StartupPath & "\icons\announcement_default.png"
        If lbl Is lblsettings Then Return Application.StartupPath & "\icons\settings_default.png"
        If lbl Is lbllogout Then Return Application.StartupPath & "\icons\logout_default.png"
        Return Nothing
    End Function

    ' ══════════════════════════════════════════════════════════════════
    '  LAYOUT
    ' ══════════════════════════════════════════════════════════════════
    Private Sub RepositionControls()
        Dim W As Integer = Me.ClientSize.Width
        Dim H As Integer = Me.ClientSize.Height
        If W < 600 OrElse H < 400 Then Exit Sub

        Dim headerH As Integer = CInt(H * 0.1F)

        ' ── Sidebar ───────────────────────────────────────────────────
        sidebar.Left = 0
        sidebar.Top = headerH
        sidebar.Width = CInt(W * 0.17F)
        sidebar.Height = H - headerH
        sidebar.BackColor = Color.White

        ' ── Content panel ─────────────────────────────────────────────
        panel2.Left = sidebar.Width
        panel2.Top = headerH
        panel2.Width = W - sidebar.Width
        panel2.Height = H - headerH

        ' Force all embedded child forms to match panel2 exactly
        For Each kvp As KeyValuePair(Of Label, Form) In loadedForms
            If Not kvp.Value.IsDisposed Then
                kvp.Value.Left = 0
                kvp.Value.Top = 0
                kvp.Value.Width = panel2.ClientSize.Width
                kvp.Value.Height = panel2.ClientSize.Height
            End If
        Next

        ' ── Sidebar items ─────────────────────────────────────────────
        Dim itemH As Integer = CInt(sidebar.Height * 0.075F)
        Dim spacing As Integer = CInt(sidebar.Height * 0.012F)
        Dim startY As Integer = CInt(sidebar.Height * 0.035F)
        Dim pbSize As Integer = CInt(itemH * 0.75F)
        Dim pbLeft As Integer = CInt(sidebar.Width * 0.08F)
        Dim lblLeft As Integer = pbLeft + pbSize + CInt(sidebar.Width * 0.05F)
        Dim fontSize As Single = Math.Max(6.5F, sidebar.Width * 0.048F)

        Dim applyRow = Sub(pb As PictureBox, lbl As Label, topPos As Integer)
                           pb.Width = pbSize
                           pb.Height = pbSize
                           pb.Left = pbLeft
                           pb.Top = topPos + CInt((itemH - pbSize) / 2)
                           pb.BackColor = Color.Transparent
                           pb.BackgroundImageLayout = ImageLayout.Stretch
                           pb.Visible = True
                           pb.BringToFront()

                           lbl.AutoSize = False
                           lbl.Left = lblLeft
                           lbl.Top = topPos
                           lbl.Width = sidebar.Width - lblLeft - CInt(sidebar.Width * 0.04F)
                           lbl.Height = itemH
                           lbl.Font = New Font("Segoe UI", fontSize, FontStyle.Bold)
                           lbl.ForeColor = If(lbl Is activeLabel, Color.White, Color.FromArgb(30, 80, 160))
                           lbl.TextAlign = ContentAlignment.MiddleLeft
                           lbl.BackColor = Color.Transparent
                           lbl.Visible = True
                           lbl.BringToFront()
                       End Sub

        Dim row0 As Integer = startY
        Dim row1 As Integer = row0 + itemH + spacing
        Dim row2 As Integer = row1 + itemH + spacing
        Dim row3 As Integer = row2 + itemH + spacing
        Dim row4 As Integer = row3 + itemH + spacing
        Dim row5 As Integer = row4 + itemH + spacing
        Dim row6 As Integer = row5 + itemH + spacing
        Dim row7 As Integer = row6 + itemH + spacing

        applyRow(pbdashboard, lbldashboard, row0)
        applyRow(pbstudents, lblstudents, row1)
        applyRow(pbsubscription, lblsubscription, row2)
        applyRow(pbattendance, lblattendance, row3)
        applyRow(pblogs, lbllogs, row4)
        applyRow(pbannouncement, lblannouncement, row5)
        applyRow(pbsettings, lblsettings, row6)
        applyRow(pblogout, lbllogout, row7)

        Dim knownLabels As Label() = {lbldashboard, lblstudents, lblsubscription,
                                       lblattendance, lbllogs, lblannouncement,
                                       lblsettings, lbllogout}
        For Each ctrl As Control In sidebar.Controls
            If TypeOf ctrl Is Label Then
                Dim l As Label = CType(ctrl, Label)
                If Not Array.Exists(knownLabels, Function(x) x Is l) Then
                    l.Visible = False
                End If
            End If
        Next

        sidebar.Refresh()
    End Sub

    ' ══════════════════════════════════════════════════════════════════
    '  PANEL SWAP (embedded child forms)
    ' ══════════════════════════════════════════════════════════════════
    Private Sub SwapPanel(lbl As Label, createForm As Func(Of Form))
        If loadedForms.ContainsKey(lbl) AndAlso
           Not loadedForms(lbl).IsDisposed AndAlso
           loadedForms(lbl).Visible Then Exit Sub

        SuspendDrawing(panel2)

        For Each kvp As KeyValuePair(Of Label, Form) In loadedForms
            If Not kvp.Value.IsDisposed Then kvp.Value.Visible = False
        Next

        If loadedForms.ContainsKey(lbl) AndAlso Not loadedForms(lbl).IsDisposed Then
            Dim existing As Form = loadedForms(lbl)
            existing.Left = 0
            existing.Top = 0
            existing.Width = panel2.ClientSize.Width
            existing.Height = panel2.ClientSize.Height
            existing.Visible = True
        Else
            Dim frm As Form = createForm()
            frm.TopLevel = False
            frm.FormBorderStyle = FormBorderStyle.None
            frm.Dock = DockStyle.None
            frm.Left = 0
            frm.Top = 0
            frm.Width = panel2.ClientSize.Width
            frm.Height = panel2.ClientSize.Height
            SetDoubleBuffered(frm)
            frm.BackColor = Color.FromArgb(244, 244, 244)
            panel2.Controls.Add(frm)
            frm.Show()
            loadedForms(lbl) = frm
        End If

        ResumeDrawing(panel2)
    End Sub

    ' ══════════════════════════════════════════════════════════════════
    '  SIDEBAR PAINT
    ' ══════════════════════════════════════════════════════════════════
    Private Sub sidebar_Paint(sender As Object, e As PaintEventArgs) Handles sidebar.Paint
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias
        e.Graphics.CompositingQuality = CompositingQuality.HighQuality
        e.Graphics.InterpolationMode = InterpolationMode.HighQualityBicubic

        If activeLabel IsNot Nothing Then
            DrawLabelBox(e.Graphics, activeLabel,
                         Color.FromArgb(220, 23, 99, 207),
                         Color.FromArgb(255, 23, 99, 207),
                         isActive:=True)
        End If

        If hoveredLabel IsNot Nothing AndAlso hoveredLabel IsNot activeLabel Then
            DrawLabelBox(e.Graphics, hoveredLabel,
                         Color.FromArgb(80, 23, 99, 207),
                         Color.FromArgb(20, 23, 99, 207),
                         isActive:=False)
        End If
    End Sub

    Private Sub DrawLabelBox(g As Graphics, lbl As Label,
                              accentColor As Color, fillColor As Color,
                              isActive As Boolean)
        Dim padding As Integer = CInt(lbl.Height * 0.13F)
        Dim barW As Integer = CInt(sidebar.Width * 0.018F)
        Dim radius As Integer = CInt(lbl.Height * 0.2F)

        Dim rect As New Rectangle(barW + 2, lbl.Top - padding,
                                  sidebar.Width - barW - 6,
                                  lbl.Height + (padding * 2))

        Using path As New GraphicsPath()
            path.AddArc(rect.X, rect.Y, radius, radius, 180, 90)
            path.AddArc(rect.Right - radius, rect.Y, radius, radius, 270, 90)
            path.AddArc(rect.Right - radius, rect.Bottom - radius, radius, radius, 0, 90)
            path.AddArc(rect.X, rect.Bottom - radius, radius, radius, 90, 90)
            path.CloseFigure()
            Using b As New SolidBrush(fillColor)
                g.FillPath(b, path)
            End Using
        End Using

        If isActive Then
            Using b As New SolidBrush(accentColor)
                g.FillRectangle(b, New Rectangle(0, lbl.Top - padding, barW, lbl.Height + padding * 2))
            End Using
        End If
    End Sub

    ' ══════════════════════════════════════════════════════════════════
    '  PICTUREBOX / LABEL HELPERS
    ' ══════════════════════════════════════════════════════════════════
    Private Function GetPictureBox(lbl As Label) As PictureBox
        If lbl Is lbldashboard Then Return pbdashboard
        If lbl Is lblstudents Then Return pbstudents
        If lbl Is lblsubscription Then Return pbsubscription
        If lbl Is lblattendance Then Return pbattendance
        If lbl Is lbllogs Then Return pblogs
        If lbl Is lblannouncement Then Return pbannouncement
        If lbl Is lblsettings Then Return pbsettings
        If lbl Is lbllogout Then Return pblogout
        Return Nothing
    End Function

    Private Sub SetPbImage(pb As PictureBox, imgPath As String)
        If pb Is Nothing OrElse Not IO.File.Exists(imgPath) Then Exit Sub
        Dim old As Image = pb.BackgroundImage
        pb.BackgroundImage = Image.FromFile(imgPath)
        If old IsNot Nothing Then old.Dispose()
    End Sub

    Private Function ResolveLabel(sender As Object) As Label
        If TypeOf sender Is Label Then Return CType(sender, Label)
        If TypeOf sender Is PictureBox Then
            Dim pb As PictureBox = CType(sender, PictureBox)
            If TypeOf pb.Tag Is Label Then Return CType(pb.Tag, Label)
        End If
        Return Nothing
    End Function

    ' ══════════════════════════════════════════════════════════════════
    '  HOVER / CLICK EVENTS
    ' ══════════════════════════════════════════════════════════════════
    Private Sub AddHoverEvents()
        Dim labels As Label() = {lbldashboard, lblstudents, lblsubscription,
                                  lblattendance, lbllogs, lblannouncement,
                                  lblsettings, lbllogout}
        For Each lbl As Label In labels
            AddHandler lbl.MouseEnter, AddressOf NavLabel_MouseEnter
            AddHandler lbl.MouseLeave, AddressOf NavLabel_MouseLeave
            AddHandler lbl.Click, AddressOf NavLabel_Click
            lbl.Cursor = Cursors.Hand

            Dim pb As PictureBox = GetPictureBox(lbl)
            If pb IsNot Nothing Then
                pb.Tag = lbl
                AddHandler pb.MouseEnter, AddressOf NavLabel_MouseEnter
                AddHandler pb.MouseLeave, AddressOf NavLabel_MouseLeave
                AddHandler pb.Click, AddressOf NavLabel_Click
                pb.Cursor = Cursors.Hand
            End If
        Next
    End Sub

    Private Sub NavLabel_MouseEnter(sender As Object, e As EventArgs)
        Dim lbl As Label = ResolveLabel(sender)
        If lbl Is Nothing Then Exit Sub
        hoveredLabel = lbl
        If lbl IsNot activeLabel Then
            GetPictureBox(lbl)?.BringToFront()
            lbl.BringToFront()
        End If
        sidebar.Refresh()
    End Sub

    Private Sub NavLabel_MouseLeave(sender As Object, e As EventArgs)
        Dim lbl As Label = ResolveLabel(sender)
        If lbl Is Nothing Then Exit Sub
        Dim cursorPos As Point = sidebar.PointToClient(Cursor.Position)
        Dim pb As PictureBox = GetPictureBox(lbl)
        Dim lblRect As New Rectangle(lbl.Left, lbl.Top, lbl.Width, lbl.Height)
        Dim pbRect As Rectangle = If(pb IsNot Nothing,
                                        New Rectangle(pb.Left, pb.Top, pb.Width, pb.Height),
                                        Rectangle.Empty)
        If lblRect.Contains(cursorPos) OrElse pbRect.Contains(cursorPos) Then Exit Sub

        hoveredLabel = Nothing
        If lbl IsNot activeLabel Then
            SetPbImage(GetPictureBox(lbl), GetDefaultImagePath(lbl))
        End If
        sidebar.Refresh()
    End Sub

    Friend Sub NavLabel_Click(sender As Object, e As EventArgs)
        Dim lbl As Label = ResolveLabel(sender)
        If lbl Is Nothing Then Return

        If lbl Is lbllogout Then
            SuspendDrawing(sidebar)
            SetPbImage(GetPictureBox(lbl), GetDefaultImagePath(lbl))
            lbl.ForeColor = Color.FromArgb(30, 80, 160)
            hoveredLabel = Nothing
            ResumeDrawing(sidebar)
            sidebar.Refresh()

            Dim confirm = MessageBox.Show("Are you sure you want to logout?",
                                          "Logout", MessageBoxButtons.YesNo,
                                          MessageBoxIcon.Question)
            If confirm = DialogResult.Yes Then
                SetAttendanceModeToAuto()
                For Each kvp As KeyValuePair(Of Label, Form) In loadedForms
                    If Not kvp.Value.IsDisposed Then
                        kvp.Value.Hide()
                        kvp.Value.Dispose()
                    End If
                Next
                loadedForms.Clear()

                ' ── Capture current window state so login re-opens identically ──
                Dim currentState As FormWindowState = Me.WindowState
                Dim currentRestoreBounds As Rectangle = Me.RestoreBounds

                Dim loginPage As New login()

                ' Apply the same window state to the new login form
                loginPage.StartPosition = FormStartPosition.Manual
                Select Case currentState
                    Case FormWindowState.Maximized
                        loginPage.Bounds = currentRestoreBounds
                        loginPage.WindowState = FormWindowState.Maximized
                    Case FormWindowState.Minimized
                        loginPage.Bounds = currentRestoreBounds
                        loginPage.WindowState = FormWindowState.Minimized
                    Case Else
                        loginPage.Bounds = currentRestoreBounds
                        loginPage.WindowState = FormWindowState.Normal
                End Select

                loginPage.Show()
                Me.Close()
            End If
            Exit Sub
        End If

        If lbl Is activeLabel Then Exit Sub

        Dim labels As Label() = {lbldashboard, lblstudents, lblsubscription,
                                  lblattendance, lbllogs, lblannouncement,
                                  lblsettings, lbllogout}

        SuspendDrawing(sidebar)

        If activeLabel IsNot Nothing Then
            SetPbImage(GetPictureBox(activeLabel), GetDefaultImagePath(activeLabel))
            activeLabel.ForeColor = Color.FromArgb(30, 80, 160)
        End If

        For Each l As Label In labels
            l.ForeColor = Color.FromArgb(30, 80, 160)
        Next

        activeLabel = lbl
        activeLabel.ForeColor = Color.White
        SetPbImage(GetPictureBox(activeLabel), GetHoverImagePath(activeLabel))
        GetPictureBox(activeLabel)?.BringToFront()
        activeLabel.BringToFront()

        ResumeDrawing(sidebar)

        If lbl Is lbldashboard Then
            SwapPanel(lbl, Function() New dashboardform())
        ElseIf lbl Is lblstudents Then
            SwapPanel(lbl, Function() New studentlistform())
        ElseIf lbl Is lblsubscription Then
            SwapPanel(lbl, Function() New Form1())
        ElseIf lbl Is lblattendance Then
            SwapPanel(lbl, Function() New attendanceform())
        ElseIf lbl Is lbllogs Then
            SwapPanel(lbl, Function() New logs())
        ElseIf lbl Is lblannouncement Then
            SwapPanel(lbl, Function() New announcementform())
        ElseIf lbl Is lblsettings Then
            SwapPanel(lbl, Function() New Settings())
        End If
    End Sub

    ' ══════════════════════════════════════════════════════════════════
    '  DESIGNER-WIRED EVENT STUBS (keep to avoid compile errors)
    ' ══════════════════════════════════════════════════════════════════
    Private Sub panel2_Paint(sender As Object, e As PaintEventArgs) Handles panel2.Paint
    End Sub

    Private Sub lbllogs_Click(sender As Object, e As EventArgs) Handles lbllogs.Click
    End Sub

    Private Sub lblsubscription_Click(sender As Object, e As EventArgs) Handles lblsubscription.Click
    End Sub

    Private Sub pbsubscription_Click(sender As Object, e As EventArgs) Handles pbsubscription.Click
    End Sub

    Private Sub Student_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
        Application.Exit()
    End Sub
End Class