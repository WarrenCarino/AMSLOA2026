Imports System.Drawing.Drawing2D
Imports System.Security.Cryptography
Imports System.Text

Public Class login

    Private btnConfigDB As New Button()

    Private Sub login_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' ── Resizable / full screen — matches Student form ──────────
        Me.FormBorderStyle = FormBorderStyle.Sizable
        Me.MinimumSize = New Size(900, 527)
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.MaximizeBox = True

        ' ── Setup Configure DB button ──────────────────────────
        btnConfigDB.Text = "⚙ Configure Database"
        btnConfigDB.Cursor = Cursors.Hand
        btnConfigDB.BackColor = Color.FromArgb(240, 242, 245)
        btnConfigDB.ForeColor = Color.FromArgb(51, 51, 51)
        btnConfigDB.Font = New Font("Tahoma", 9, FontStyle.Regular)
        btnConfigDB.FlatStyle = FlatStyle.Flat
        btnConfigDB.FlatAppearance.BorderColor = Color.FromArgb(200, 200, 200)
        AddHandler btnConfigDB.Click, AddressOf btnConfigDB_Click
        Me.Controls.Add(btnConfigDB)
        ' ───────────────────────────────────────────────────────

        RepositionControls()

        ' ── Show IP Configuration Dialog ────────
        ShowIPConfigurationDialog()

        ' ── On every startup, force attendance mode to AUTO ────────
        SetAttendanceModeToAuto()
    End Sub

    Private Sub login_Resize(sender As Object, e As EventArgs) Handles MyBase.Resize
        RepositionControls()
    End Sub

    ' ══════════════════════════════════════════════════════════════════
    '  CONFIGURE DATABASE BUTTON CLICK
    ' ══════════════════════════════════════════════════════════════════
    Private Sub btnConfigDB_Click(sender As Object, e As EventArgs)
        ShowIPConfigurationDialog()
    End Sub

    ' ══════════════════════════════════════════════════════════════════
    '  IP ADDRESS CONFIGURATION DIALOG
    ' ══════════════════════════════════════════════════════════════════
    Private Sub ShowIPConfigurationDialog()
        Dim form As New Form()
        form.Text = "Database Configuration"
        form.Width = 420
        form.Height = 265
        form.StartPosition = FormStartPosition.CenterScreen
        form.FormBorderStyle = FormBorderStyle.FixedDialog
        form.MaximizeBox = False
        form.MinimizeBox = False
        form.BackColor = Color.White

        Dim lblTitle As New Label()
        lblTitle.Text = "Where is the database hosted?"
        lblTitle.Left = 20
        lblTitle.Top = 20
        lblTitle.Width = 370
        lblTitle.Font = New Font("Tahoma", 11, FontStyle.Bold)
        form.Controls.Add(lblTitle)

        Dim rdoLocalhost As New RadioButton()
        rdoLocalhost.Text = "This computer (localhost)"
        rdoLocalhost.Left = 20
        rdoLocalhost.Top = 58
        rdoLocalhost.Width = 370
        rdoLocalhost.Font = New Font("Tahoma", 10)
        rdoLocalhost.Checked = (General.DatabaseIP.ToLower() = "localhost")
        form.Controls.Add(rdoLocalhost)

        Dim rdoCustom As New RadioButton()
        rdoCustom.Text = "Another computer (enter IP address)"
        rdoCustom.Left = 20
        rdoCustom.Top = 88
        rdoCustom.Width = 370
        rdoCustom.Font = New Font("Tahoma", 10)
        rdoCustom.Checked = (General.DatabaseIP.ToLower() <> "localhost")
        form.Controls.Add(rdoCustom)

        Dim txtIP As New TextBox()
        txtIP.Text = If(General.DatabaseIP.ToLower() = "localhost", "", General.DatabaseIP)
        txtIP.Left = 40
        txtIP.Top = 118
        txtIP.Width = 350
        txtIP.Height = 30
        txtIP.Font = New Font("Tahoma", 11)
        txtIP.BorderStyle = BorderStyle.FixedSingle
        txtIP.Enabled = rdoCustom.Checked
        txtIP.PlaceholderText = "e.g. 192.168.1.135"
        form.Controls.Add(txtIP)

        AddHandler rdoLocalhost.CheckedChanged, Sub()
                                                    If rdoLocalhost.Checked Then
                                                        txtIP.Enabled = False
                                                        txtIP.Text = ""
                                                    End If
                                                End Sub

        AddHandler rdoCustom.CheckedChanged, Sub()
                                                 If rdoCustom.Checked Then
                                                     txtIP.Enabled = True
                                                     txtIP.Focus()
                                                 End If
                                             End Sub

        Dim btnOK As New Button()
        btnOK.Text = "Connect"
        btnOK.Left = 115
        btnOK.Top = 168
        btnOK.Width = 130
        btnOK.Height = 42
        btnOK.BackColor = Color.FromArgb(23, 99, 207)
        btnOK.ForeColor = Color.White
        btnOK.Font = New Font("Tahoma", 10, FontStyle.Bold)
        btnOK.Cursor = Cursors.Hand
        form.Controls.Add(btnOK)

        Dim btnCancel As New Button()
        btnCancel.Text = "Cancel"
        btnCancel.Left = 255
        btnCancel.Top = 168
        btnCancel.Width = 130
        btnCancel.Height = 42
        btnCancel.BackColor = Color.FromArgb(209, 213, 219)
        btnCancel.ForeColor = Color.FromArgb(51, 51, 51)
        btnCancel.Font = New Font("Tahoma", 10, FontStyle.Bold)
        btnCancel.Cursor = Cursors.Hand
        form.Controls.Add(btnCancel)

        AddHandler btnOK.Click, Sub()
                                    If rdoLocalhost.Checked Then
                                        ' ── LOCALHOST: set flag, GSM will be active ──
                                        General.DatabaseIP = "localhost"
                                        General.IsLocalConnection = True
                                        If General.TestConnection() Then
                                            MessageBox.Show("Connected successfully to localhost.", "Success",
                                                            MessageBoxButtons.OK, MessageBoxIcon.Information)
                                            form.DialogResult = DialogResult.OK
                                            form.Close()
                                        Else
                                            MessageBox.Show("Failed to connect to localhost. Make sure MySQL is running on this computer.",
                                                            "Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                                        End If
                                    Else
                                        ' ── IP ADDRESS: set flag, GSM will be skipped ──
                                        Dim ipAddress As String = txtIP.Text.Trim()
                                        If ValidateIPAddress(ipAddress) Then
                                            General.DatabaseIP = ipAddress
                                            General.IsLocalConnection = False
                                            If General.TestConnection() Then
                                                MessageBox.Show("Connected successfully to " & ipAddress & ".", "Success",
                                                                MessageBoxButtons.OK, MessageBoxIcon.Information)
                                                form.DialogResult = DialogResult.OK
                                                form.Close()
                                            Else
                                                MessageBox.Show("Failed to connect to " & ipAddress & ". Please check the IP address and try again.",
                                                                "Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                                            End If
                                        Else
                                            MessageBox.Show("Invalid IP address. Please enter a valid IP (e.g. 192.168.1.135) or choose localhost.",
                                                            "Invalid Format", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                                            txtIP.Focus()
                                        End If
                                    End If
                                End Sub

        AddHandler btnCancel.Click, Sub()
                                        form.DialogResult = DialogResult.Cancel
                                        form.Close()
                                    End Sub

        form.ShowDialog()
    End Sub

    ' ══════════════════════════════════════════════════════════════════
    '  VALIDATE IP ADDRESS FORMAT
    ' ══════════════════════════════════════════════════════════════════
    Private Function ValidateIPAddress(ip As String) As Boolean
        Try
            If String.IsNullOrWhiteSpace(ip) Then Return False
            Dim ipPattern As String = "^(\d{1,3}\.){3}\d{1,3}$|^[a-zA-Z0-9.-]+$"
            If System.Text.RegularExpressions.Regex.IsMatch(ip, ipPattern) Then
                If ip.Contains(".") AndAlso System.Text.RegularExpressions.Regex.IsMatch(ip, "^(\d{1,3}\.){3}\d{1,3}$") Then
                    Dim octets() As String = ip.Split("."c)
                    If octets.Length = 4 Then
                        For Each octet In octets
                            Dim num As Integer
                            If Not Integer.TryParse(octet, num) OrElse num < 0 OrElse num > 255 Then
                                Return False
                            End If
                        Next
                    Else
                        Return False
                    End If
                End If
                Return True
            End If
            Return False
        Catch
            Return False
        End Try
    End Function

    ' ══════════════════════════════════════════════════════════════════
    '  HASH PASSWORD — SHA-256 to match MySQL SHA2(..., 256)
    ' ══════════════════════════════════════════════════════════════════
    Private Function HashPassword(password As String) As String
        Using sha256 As SHA256 = SHA256.Create()
            Dim bytes As Byte() = sha256.ComputeHash(Encoding.UTF8.GetBytes(password))
            Dim sb As New StringBuilder()
            For Each b As Byte In bytes
                sb.Append(b.ToString("x2"))
            Next
            Return sb.ToString()
        End Using
    End Function

    ' ══════════════════════════════════════════════════════════════════
    '  AUTHENTICATE USER AGAINST admin_table
    '  Tries SHA-256 first, then plain text as fallback
    ' ══════════════════════════════════════════════════════════════════
    Private Function AuthenticateUser(username As String, password As String) As DataRow
        Try
            Dim hashedPassword As String = HashPassword(password)

            Dim sql As String =
                "SELECT * FROM admin_table
                  WHERE USERNAME = @username
                    AND (PASSWORD = @hashed OR PASSWORD = @plain)
                    AND STATUS = 'Active'
                  LIMIT 1"

            Dim params As New Dictionary(Of String, Object) From {
                {"@username", username},
                {"@hashed", hashedPassword},
                {"@plain", password}
            }

            Dim dt As DataTable = FetchData(sql, params)

            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                Return dt.Rows(0)
            End If

            Return Nothing
        Catch ex As Exception
            MessageBox.Show("Authentication error: " & ex.Message, "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return Nothing
        End Try
    End Function

    ' ══════════════════════════════════════════════════════════════════
    '  SET ATTENDANCE MODE TO AUTO ON STARTUP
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
            ' Silently ignore — DB may not be ready yet
        End Try
    End Sub

    ' ══════════════════════════════════════════════════════════════════
    '  REPOSITION CONTROLS — fully responsive to any window size
    ' ══════════════════════════════════════════════════════════════════
    Private Sub RepositionControls()
        Dim W As Integer = Me.ClientSize.Width
        Dim H As Integer = Me.ClientSize.Height

        Dim rightPanelStart As Integer = CInt(0.5F * W)
        Dim rightPanelWidth As Integer = W - rightPanelStart
        Dim tbWidth As Integer = CInt(rightPanelWidth * 0.7F)
        Dim centerX As Integer = rightPanelStart + CInt((rightPanelWidth - tbWidth) / 2)

        BigTextBox1.Left = centerX
        BigTextBox1.Top = CInt(0.38F * H)
        BigTextBox1.Width = tbWidth

        BigTextBox2.Left = centerX
        BigTextBox2.Top = CInt(0.55F * H)
        BigTextBox2.Width = tbWidth

        Dim btnWidth As Integer = CInt(rightPanelWidth * 0.35F)
        Dim btnHeight As Integer = CInt(0.07F * H)
        btnlogin.Width = btnWidth
        btnlogin.Height = btnHeight
        btnlogin.Left = rightPanelStart + CInt((rightPanelWidth - btnWidth) / 2)
        btnlogin.Top = CInt(0.7F * H)

        ' ── Position the Configure DB button below the login button ──
        btnConfigDB.Width = CInt(rightPanelWidth * 0.5F)
        btnConfigDB.Height = 28
        btnConfigDB.Left = rightPanelStart + CInt((rightPanelWidth - btnConfigDB.Width) / 2)
        btnConfigDB.Top = btnlogin.Top + btnlogin.Height + 10
        ' ─────────────────────────────────────────────────────────────

        ApplyRoundedRegion()
    End Sub

    Private Sub ApplyRoundedRegion()
        If btnlogin IsNot Nothing AndAlso btnlogin.Height > 0 Then
            RoundButton(btnlogin, btnlogin.Height \ 3)
        End If
    End Sub

    Private Sub RoundButton(btn As ReaLTaiizor.Controls.Button, radius As Integer)
        Dim path As New GraphicsPath()
        Dim rect As New Rectangle(0, 0, btn.Width, btn.Height)
        Dim d As Integer = radius * 2
        path.AddArc(rect.X, rect.Y, d, d, 180, 90)
        path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90)
        path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90)
        path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90)
        path.CloseFigure()
        btn.Region = New Region(path)
    End Sub

    ' ══════════════════════════════════════════════════════════════════
    '  LOGIN BUTTON
    ' ══════════════════════════════════════════════════════════════════
    Private Sub btnlogin_Click(sender As Object, e As EventArgs) Handles btnlogin.Click
        Dim username As String = BigTextBox1.Text.Trim()
        Dim password As String = BigTextBox2.Text.Trim()

        If String.IsNullOrWhiteSpace(username) OrElse String.IsNullOrWhiteSpace(password) Then
            MessageBox.Show("Please enter your username and password.", "Login Required",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim userRow As DataRow = AuthenticateUser(username, password)

        If userRow IsNot Nothing Then
            ' ── Store credentials globally so ALL forms can read them ──
            General.LoggedInAdminID = CInt(userRow("ADMIN_ID"))
            General.LoggedInUsername = userRow("USERNAME").ToString()
            General.LoggedInPosition = userRow("POSITION").ToString()

            ' ── Capture current window state and bounds before hiding ──
            Dim currentWindowState As FormWindowState = Me.WindowState
            Dim currentBounds As Rectangle = Me.Bounds
            Dim currentRestoreBounds As Rectangle = Me.RestoreBounds

            ' ── Open Student form and sync its window state ────────────
            Dim studentForm As New Student()

            studentForm.OpeningWindowState = currentWindowState
            studentForm.OpeningBounds = If(currentWindowState = FormWindowState.Normal,
                                           currentBounds,
                                           currentRestoreBounds)

            studentForm.Show()
            Me.Hide()
        Else
            MessageBox.Show("Invalid username or password, or your account is inactive." &
                            Environment.NewLine & "Please try again.",
                            "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            BigTextBox2.Text = ""
            BigTextBox2.Focus()
        End If
    End Sub

    ' ══════════════════════════════════════════════════════════════════
    '  HELPER — Open Settings
    ' ══════════════════════════════════════════════════════════════════
    Public Shared Sub OpenSettings()
        Dim settingsForm As New Settings()
        settingsForm.LoggedInUsername = General.LoggedInUsername
        settingsForm.Show()
    End Sub

    Private Sub login_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        Application.Exit()
    End Sub
End Class