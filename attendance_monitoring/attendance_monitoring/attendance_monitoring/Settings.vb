Imports System.Drawing.Drawing2D
Imports System.IO
Imports System.Security.Cryptography
Imports System.Text
Imports ClosedXML.Excel

Public Class Settings

    Protected Overrides ReadOnly Property CreateParams() As System.Windows.Forms.CreateParams
        Get
            Dim cp As System.Windows.Forms.CreateParams = MyBase.CreateParams
            cp.ExStyle = cp.ExStyle Or &H2000000
            Return cp
        End Get
    End Property

    Private ReadOnly clrPrimary As Color = Color.FromArgb(23, 99, 207)
    Private ReadOnly clrSubFg As Color = Color.FromArgb(100, 116, 139)
    Private ReadOnly clrBorder As Color = Color.FromArgb(220, 228, 240)
    Private ReadOnly clrBg As Color = Color.FromArgb(245, 248, 252)
    Private ReadOnly clrGreen As Color = Color.FromArgb(22, 163, 74)
    Private ReadOnly clrRed As Color = Color.FromArgb(185, 28, 28)
    Private ReadOnly clrOrange As Color = Color.FromArgb(234, 88, 12)
    Private ReadOnly clrDarkBg As Color = Color.FromArgb(42, 55, 75)
    Private ReadOnly clrTableHeader As Color = Color.FromArgb(30, 45, 65)

    Private ReadOnly ConfigFile As String =
        Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "picturepath.config")
    Private ReadOnly ExcelFileConfig As String =
        Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "excelpath.config")
    Private ReadOnly HistoryFile As String =
        Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "importhistory.log")

    Private WithEvents tmrClock As New Timer()
    Private tmrResize As New Timer() With {.Interval = 200}
    Private _isRepositioning As Boolean = False
    Private _lastClientSize As Size = Size.Empty

    Private currentFolderPath As String = ""
    Private _folderSavedTimestamp As String = ""
    Private _folderSaved As Boolean = False

    Private _autoOn As Boolean = False
    Private _manualMode As String = "TIMEIN"
    Private _attendanceModeSavedAt As String = ""

    Private btnAutomatic As Button
    Private btnTimeIn As Button
    Private btnTimeOut As Button
    Private pnlAttendanceCard As BufferedPanel

    ' -- Storage metrics
    Private _maxPhotoFileSize As Long = 0
    Private _maxPhotoFileName As String = ""
    Private _totalPhotoSize As Long = 0
    Private _totalPhotoCount As Integer = 0
    Private _dbSizeBytes As Long = 0
    Private _dbName As String = ""
    Private pnlStorageCard As BufferedPanel

    ' -- Change Password card
    Private pnlPasswordCard As BufferedPanel
    Private txtCurrentPassword As TextBox
    Private txtNewPassword As TextBox
    Private txtConfirmPassword As TextBox
    Private lblPasswordFeedback As Label
    Private _loggedInAdminId As Integer = 0

    ' -- SMS Template card (Time-In AND Time-Out)
    Private pnlSmsTemplateCard As BufferedPanel
    Private txtTimeInTemplate As TextBox
    Private txtTimeOutTemplate As TextBox          ' ← NEW
    Private lblSmsTemplateFeedback As Label

    Public Property LoggedInUsername As String = ""

    Private Structure ImportEntry
        Public ImportDate As String
        Public FileName As String
        Public RecordsAdded As Integer
        Public Duplicates As Integer
    End Structure
    Private _history As New List(Of ImportEntry)

    Private Shared ReadOnly StudentTableColumns As String() = {
        "LRN", "STUDENT_NAME", "YEAR_LEVEL", "STRAND",
        "SCHOOL_YEAR", "ADDRESS", "GENDER",
        "GUARDIAN_NAME", "GUARDIAN_NUMBER"
    }

    Private pnlMain As BufferedPanel
    Private pnlFolderCard As BufferedPanel
    Private txtFolderPath As TextBox
    Private btnBrowseFolder As Button
    Private btnSavePath As Button
    Private pnlTemplateCard As BufferedPanel

    ' ══════════════════════════════════════════════════════════════════
    '  FORM LOAD
    ' ══════════════════════════════════════════════════════════════════
    Private Sub Settings_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.DoubleBuffered = True
        Me.BackColor = clrBg

        Try
            Dim dbSql As String =
                "SELECT FILE_PATH, UPDATED_AT FROM settings_table " &
                "WHERE SETTING_KEY = 'student_picfolder' LIMIT 1"
            Dim dtPath As DataTable = FetchData(dbSql)
            If dtPath IsNot Nothing AndAlso dtPath.Rows.Count > 0 Then
                Dim dbPath As String = dtPath.Rows(0)("FILE_PATH").ToString().Trim()
                If dbPath <> "" Then
                    currentFolderPath = dbPath
                    _folderSaved = True
                    Dim updatedAt As Object = dtPath.Rows(0)("UPDATED_AT")
                    If updatedAt IsNot Nothing AndAlso Not IsDBNull(updatedAt) Then
                        _folderSavedTimestamp = CDate(updatedAt).ToString("yyyy-MM-dd HH:mm")
                    Else
                        _folderSavedTimestamp = "—"
                    End If
                End If
            End If
        Catch
        End Try

        If currentFolderPath = "" Then
            Try
                If File.Exists(ConfigFile) Then
                    Dim saved As String = File.ReadAllText(ConfigFile).Trim()
                    If saved <> "" Then
                        currentFolderPath = saved
                        _folderSaved = True
                        _folderSavedTimestamp = File.GetLastWriteTime(ConfigFile).ToString("yyyy-MM-dd HH:mm")
                    End If
                End If
            Catch
            End Try
        End If

        LoadAttendanceMode()

        _loggedInAdminId = General.LoggedInAdminID

        If _loggedInAdminId = 0 Then
            Dim usernameToCheck As String = If(LoggedInUsername <> "", LoggedInUsername, General.LoggedInUsername)
            If usernameToCheck <> "" Then
                Try
                    Dim adminSql As String =
                        "SELECT ADMIN_ID FROM admin_table WHERE USERNAME = @uname LIMIT 1"
                    Dim adminParams As New Dictionary(Of String, Object) From {
                        {"@uname", usernameToCheck}
                    }
                    Dim adminObj As Object = FetchScalar(adminSql, adminParams)
                    If adminObj IsNot Nothing AndAlso Not IsDBNull(adminObj) Then
                        _loggedInAdminId = CInt(adminObj)
                    End If
                Catch
                    _loggedInAdminId = 0
                End Try
            End If
        End If

        lbldate.Text = DateTime.Now.ToString("MMMM dd, yyyy")
        lbldate.ForeColor = clrPrimary
        lbldate.Font = New Font("Segoe UI Semibold", 10.0F, FontStyle.Bold)

        lbltime.Text = DateTime.Now.ToString("hh:mm:ss tt")
        lbltime.ForeColor = clrPrimary
        lbltime.Font = New Font("Segoe UI Semibold", 10.5F, FontStyle.Bold)
        lbltime.AutoSize = True

        lblSettings.Font = New Font("Segoe UI", 22.0F, FontStyle.Bold)
        lblSettings.ForeColor = clrPrimary

        tmrClock.Interval = 1000
        tmrClock.Start()
        AddHandler tmrClock.Tick, AddressOf tmrClock_Tick

        AddHandler tmrResize.Tick,
            Sub(s As Object, ev As EventArgs)
                tmrResize.Stop()
                If Me.ClientSize.Width > 100 AndAlso Me.ClientSize.Height > 100 Then
                    RepositionControls()
                End If
            End Sub

        LoadImportHistory()
        LoadStorageMetrics()
        BuildUI()

        AddHandler Me.Resize,
            Sub(s As Object, ev As EventArgs)
                If _isRepositioning Then Exit Sub
                If Me.ClientSize = _lastClientSize Then Exit Sub
                _lastClientSize = Me.ClientSize
                tmrResize.Start()
            End Sub

        _lastClientSize = Me.ClientSize
        RepositionControls()
    End Sub

    Private Sub tmrClock_Tick(sender As Object, e As EventArgs)
        lbltime.Text = DateTime.Now.ToString("hh:mm:ss tt")
    End Sub

    ' ══════════════════════════════════════════════════════════════════
    '  HASH PASSWORD
    ' ══════════════════════════════════════════════════════════════════
    Private Function HashPassword(plain As String) As String
        Using sha256 As SHA256 = SHA256.Create()
            Dim bytes() As Byte = Encoding.UTF8.GetBytes(plain)
            Dim hash() As Byte = sha256.ComputeHash(bytes)
            Dim sb As New StringBuilder()
            For Each b As Byte In hash
                sb.Append(b.ToString("x2"))
            Next
            Return sb.ToString()
        End Using
    End Function

    ' ══════════════════════════════════════════════════════════════════
    '  SMS TEMPLATE HELPERS
    ' ══════════════════════════════════════════════════════════════════
    Public Shared Function GetDefaultTemplate(key As String) As String
        Select Case key
            Case "sms_timeout_template"
                Return "LYCEUM OF ALABANG: Good day, your child {STUDENT_NAME} has safely left school at {TIME} on {DATE}."
            Case Else  ' "sms_timein_template" and any unknown key
                Return "LYCEUM OF ALABANG: Good day, your child {STUDENT_NAME} has safely arrived at school at {TIME} on {DATE}."
        End Select
    End Function

    Private Function LoadSmsTemplate(key As String) As String
        Try
            Dim sql As String =
                "SELECT FILE_PATH FROM settings_table WHERE SETTING_KEY = @key LIMIT 1"
            Dim p As New Dictionary(Of String, Object) From {{"@key", key}}
            Dim obj As Object = FetchScalar(sql, p)
            If obj IsNot Nothing AndAlso Not IsDBNull(obj) Then
                Dim v As String = obj.ToString().Trim()
                If v <> "" Then Return v
            End If
        Catch
        End Try
        Return GetDefaultTemplate(key)
    End Function

    Private Function SaveSmsTemplate(key As String, value As String) As Boolean
        Try
            Dim checkSql As String =
                "SELECT COUNT(*) FROM settings_table WHERE SETTING_KEY = @key"
            Dim cp As New Dictionary(Of String, Object) From {{"@key", key}}
            Dim existsObj As Object = FetchScalar(checkSql, cp)
            Dim exists As Boolean = (existsObj IsNot Nothing AndAlso CInt(existsObj) > 0)

            Dim p As New Dictionary(Of String, Object) From {
                {"@val", value},
                {"@key", key}
            }

            Dim sql As String = If(exists,
                "UPDATE settings_table SET FILE_PATH = @val, UPDATED_AT = NOW() WHERE SETTING_KEY = @key",
                "INSERT INTO settings_table (SETTING_KEY, FILE_PATH) VALUES (@key, @val)")

            Dim ok As Boolean = ExecuteQuery(sql, p)
            If Not ok Then
                MessageBox.Show(
                    "Could not save key '" & key & "' to settings_table." &
                    Environment.NewLine & "Check your database connection.",
                    "Save Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If
            Return ok
        Catch ex As Exception
            MessageBox.Show("Error saving SMS template (" & key & "): " & ex.Message,
                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        End Try
    End Function

    ' ── Save BOTH templates ──────────────────────────────────────────
    Private Sub SaveSmsTemplates_Click(sender As Object, e As EventArgs)
        Dim tiText As String = txtTimeInTemplate.Text.Trim()
        Dim toText As String = txtTimeOutTemplate.Text.Trim()

        ' Validate Time-In
        If tiText = "" Then
            ShowSmsTemplateFeedback("Time-In template must have content.", False)
            Return
        End If

        ' Validate Time-Out
        If toText = "" Then
            ShowSmsTemplateFeedback("Time-Out template must have content.", False)
            Return
        End If

        ' Check placeholders for Time-In
        Dim missingTi As New List(Of String)
        For Each ph As String In {"STUDENT_NAME", "TIME", "DATE"}
            If Not tiText.Contains("{" & ph & "}") Then missingTi.Add("{" & ph & "}")
        Next

        ' Check placeholders for Time-Out
        Dim missingTo As New List(Of String)
        For Each ph As String In {"STUDENT_NAME", "TIME", "DATE"}
            If Not toText.Contains("{" & ph & "}") Then missingTo.Add("{" & ph & "}")
        Next

        Dim warnLines As New List(Of String)
        If missingTi.Count > 0 Then
            warnLines.Add("Time-In missing: " & String.Join(", ", missingTi))
        End If
        If missingTo.Count > 0 Then
            warnLines.Add("Time-Out missing: " & String.Join(", ", missingTo))
        End If

        If warnLines.Count > 0 Then
            Dim warn As String = "Warning — missing placeholder(s):" &
                                 Environment.NewLine &
                                 String.Join(Environment.NewLine, warnLines) &
                                 Environment.NewLine & Environment.NewLine &
                                 "Save anyway?"
            If MessageBox.Show(warn, "Missing Placeholders",
                               MessageBoxButtons.YesNo, MessageBoxIcon.Warning) = DialogResult.No Then
                Return
            End If
        End If

        Dim ok1 As Boolean = SaveSmsTemplate("sms_timein_template", tiText)
        Dim ok2 As Boolean = SaveSmsTemplate("sms_timeout_template", toText)

        If ok1 AndAlso ok2 Then
            ShowSmsTemplateFeedback("✓  Both templates saved successfully.", True)
        ElseIf ok1 Then
            ShowSmsTemplateFeedback("✗  Time-Out template failed to save. Check your DB connection.", False)
        ElseIf ok2 Then
            ShowSmsTemplateFeedback("✗  Time-In template failed to save. Check your DB connection.", False)
        Else
            ShowSmsTemplateFeedback("✗  Both templates failed to save. Check your DB connection.", False)
        End If
    End Sub

    Private Sub ShowSmsTemplateFeedback(message As String, isSuccess As Boolean,
                                        Optional isWarning As Boolean = False)
        If lblSmsTemplateFeedback Is Nothing Then Return
        lblSmsTemplateFeedback.Text = message
        If isSuccess Then
            lblSmsTemplateFeedback.ForeColor = Color.FromArgb(22, 101, 52)
            lblSmsTemplateFeedback.BackColor = Color.FromArgb(240, 253, 244)
        ElseIf isWarning Then
            lblSmsTemplateFeedback.ForeColor = Color.FromArgb(146, 64, 14)
            lblSmsTemplateFeedback.BackColor = Color.FromArgb(255, 247, 237)
        Else
            lblSmsTemplateFeedback.ForeColor = Color.FromArgb(185, 28, 28)
            lblSmsTemplateFeedback.BackColor = Color.FromArgb(254, 242, 242)
        End If
        pnlSmsTemplateCard.Invalidate()
    End Sub

    ' ══════════════════════════════════════════════════════════════════
    '  LOAD STORAGE METRICS
    ' ══════════════════════════════════════════════════════════════════
    Private Sub LoadStorageMetrics()
        _maxPhotoFileSize = 0
        _maxPhotoFileName = ""
        _totalPhotoSize = 0
        _totalPhotoCount = 0

        Try
            Dim folderToScan As String = currentFolderPath
            If String.IsNullOrWhiteSpace(folderToScan) OrElse Not Directory.Exists(folderToScan) Then
                folderToScan = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "STUDENT PICTURES")
            End If

            If Directory.Exists(folderToScan) Then
                Dim imgExts As String() = {".png", ".jpg", ".jpeg", ".bmp"}
                For Each f As String In Directory.GetFiles(folderToScan)
                    Dim ext As String = Path.GetExtension(f).ToLower()
                    If Not imgExts.Contains(ext) Then Continue For
                    Dim fi As New FileInfo(f)
                    _totalPhotoSize += fi.Length
                    _totalPhotoCount += 1
                    If fi.Length > _maxPhotoFileSize Then
                        _maxPhotoFileSize = fi.Length
                        _maxPhotoFileName = fi.Name
                    End If
                Next
            End If
        Catch
        End Try

        _dbSizeBytes = 0
        _dbName = ""
        Try
            Dim dtDb As DataTable = FetchData(
                "SELECT table_schema AS db_name, " &
                "SUM(data_length + index_length) AS size_bytes " &
                "FROM information_schema.tables " &
                "WHERE table_schema = DATABASE() " &
                "GROUP BY table_schema")
            If dtDb IsNot Nothing AndAlso dtDb.Rows.Count > 0 Then
                _dbName = dtDb.Rows(0)("db_name").ToString()
                If Not IsDBNull(dtDb.Rows(0)("size_bytes")) Then
                    _dbSizeBytes = CLng(dtDb.Rows(0)("size_bytes"))
                End If
            End If
        Catch
        End Try
    End Sub

    Private Function FormatBytes(bytes As Long) As String
        If bytes >= 1073741824L Then
            Return String.Format("{0:F2} GB", bytes / 1073741824.0)
        ElseIf bytes >= 1048576L Then
            Return String.Format("{0:F2} MB", bytes / 1048576.0)
        ElseIf bytes >= 1024L Then
            Return String.Format("{0:F1} KB", bytes / 1024.0)
        Else
            Return bytes & " B"
        End If
    End Function

    ' ══════════════════════════════════════════════════════════════════
    '  ATTENDANCE MODE
    ' ══════════════════════════════════════════════════════════════════
    Private Sub LoadAttendanceMode()
        Try
            Dim sql As String =
                "SELECT FILE_PATH, UPDATED_AT FROM settings_table " &
                "WHERE SETTING_KEY = 'attendance_mode' LIMIT 1"
            Dim dt As DataTable = FetchData(sql)

            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                Dim mode As String = dt.Rows(0)("FILE_PATH").ToString().Trim().ToUpper()
                Dim ua As Object = dt.Rows(0)("UPDATED_AT")
                If ua IsNot Nothing AndAlso Not IsDBNull(ua) Then
                    _attendanceModeSavedAt = CDate(ua).ToString("yyyy-MM-dd HH:mm")
                End If

                Select Case mode
                    Case "TIMEIN"
                        _autoOn = False
                        _manualMode = "TIMEIN"
                    Case "TIMEOUT"
                        _autoOn = False
                        _manualMode = "TIMEOUT"
                    Case Else
                        _autoOn = True
                        If mode <> "AUTO" Then
                            SaveAttendanceMode("AUTO")
                            _attendanceModeSavedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm")
                        End If
                End Select
            Else
                _autoOn = True
                SaveAttendanceMode("AUTO")
                _attendanceModeSavedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm")
            End If
        Catch
            _autoOn = True
        End Try
    End Sub

    Private Sub SaveAttendanceMode(mode As String)
        Try
            Dim checkSql As String =
                "SELECT COUNT(*) FROM settings_table WHERE SETTING_KEY = 'attendance_mode'"
            Dim existsObj As Object = FetchScalar(checkSql, Nothing)
            Dim exists As Boolean = (existsObj IsNot Nothing AndAlso CInt(existsObj) > 0)

            Dim params As New Dictionary(Of String, Object) From {
                {"@mode", mode},
                {"@key", "attendance_mode"}
            }

            Dim sql As String = If(exists,
                "UPDATE settings_table SET FILE_PATH = @mode WHERE SETTING_KEY = @key",
                "INSERT INTO settings_table (SETTING_KEY, FILE_PATH) VALUES (@key, @mode)")

            If ExecuteQuery(sql, params) Then
                _attendanceModeSavedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm")
            Else
                MessageBox.Show("Failed to save attendance mode. Check your database connection.",
                                "Save Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If
        Catch ex As Exception
            MessageBox.Show("Error saving attendance mode: " & ex.Message,
                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub BtnAutomatic_Click(sender As Object, e As EventArgs)
        _autoOn = Not _autoOn
        If _autoOn Then
            SaveAttendanceMode("AUTO")
        Else
            SaveAttendanceMode(_manualMode)
        End If
        RefreshAttendanceButtons()
        pnlAttendanceCard.Invalidate()
    End Sub

    Private Sub BtnManualMode_Click(sender As Object, e As EventArgs)
        If _autoOn Then Exit Sub
        Dim btn As Button = DirectCast(sender, Button)
        Dim selectedMode As String = btn.Tag.ToString()
        If selectedMode = _manualMode Then Exit Sub
        _manualMode = selectedMode
        SaveAttendanceMode(_manualMode)
        RefreshAttendanceButtons()
        pnlAttendanceCard.Invalidate()
    End Sub

    Private Sub RefreshAttendanceButtons()
        If btnAutomatic Is Nothing OrElse btnTimeIn Is Nothing OrElse btnTimeOut Is Nothing Then Exit Sub

        If _autoOn Then
            btnAutomatic.Text = "⚙  Auto  ●  ON"
            btnAutomatic.BackColor = clrGreen
            btnAutomatic.ForeColor = Color.White
            btnAutomatic.FlatAppearance.BorderSize = 0

            Dim disabledFg As Color = Color.FromArgb(180, 190, 205)
            Dim disabledBg As Color = Color.FromArgb(245, 247, 250)

            btnTimeIn.BackColor = disabledBg
            btnTimeIn.ForeColor = disabledFg
            btnTimeIn.FlatAppearance.BorderColor = Color.FromArgb(220, 228, 240)
            btnTimeIn.FlatAppearance.BorderSize = 1
            btnTimeIn.Enabled = False

            btnTimeOut.BackColor = disabledBg
            btnTimeOut.ForeColor = disabledFg
            btnTimeOut.FlatAppearance.BorderColor = Color.FromArgb(220, 228, 240)
            btnTimeOut.FlatAppearance.BorderSize = 1
            btnTimeOut.Enabled = False
        Else
            btnAutomatic.Text = "⚙  Auto  ○  OFF"
            btnAutomatic.BackColor = Color.White
            btnAutomatic.ForeColor = Color.FromArgb(40, 60, 90)
            btnAutomatic.FlatAppearance.BorderColor = clrBorder
            btnAutomatic.FlatAppearance.BorderSize = 1

            btnTimeIn.Enabled = True
            btnTimeOut.Enabled = True

            If _manualMode = "TIMEIN" Then
                SetManualBtnActive(btnTimeIn, clrPrimary)
                SetManualBtnInactive(btnTimeOut)
            Else
                SetManualBtnActive(btnTimeOut, clrRed)
                SetManualBtnInactive(btnTimeIn)
            End If
        End If

        btnAutomatic.Invalidate()
        btnTimeIn.Invalidate()
        btnTimeOut.Invalidate()
    End Sub

    Private Sub SetManualBtnActive(btn As Button, activeColor As Color)
        btn.BackColor = activeColor
        btn.ForeColor = Color.White
        btn.FlatAppearance.BorderSize = 0
    End Sub

    Private Sub SetManualBtnInactive(btn As Button)
        btn.BackColor = Color.White
        btn.ForeColor = Color.FromArgb(40, 60, 90)
        btn.FlatAppearance.BorderColor = clrBorder
        btn.FlatAppearance.BorderSize = 1
    End Sub

    ' ══════════════════════════════════════════════════════════════════
    '  IMPORT HISTORY
    ' ══════════════════════════════════════════════════════════════════
    Public Shared Sub AppendImportHistory(filePath As String,
                                          recordsAdded As Integer,
                                          duplicates As Integer)
        Try
            Dim hf As String = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "importhistory.log")
            Dim line As String = String.Format("{0}|{1}|{2}|{3}",
                DateTime.Now.ToString("yyyy-MM-dd HH:mm"),
                Path.GetFileName(filePath),
                recordsAdded,
                duplicates)
            File.AppendAllLines(hf, {line})
        Catch
        End Try
    End Sub

    Private Sub LoadImportHistory()
        _history.Clear()
        Try
            If Not File.Exists(HistoryFile) Then Exit Sub
            Dim lines() As String = File.ReadAllLines(HistoryFile)
            Array.Reverse(lines)
            For Each line As String In lines
                If String.IsNullOrWhiteSpace(line) Then Continue For
                Dim parts() As String = line.Split("|"c)
                If parts.Length < 4 Then Continue For
                Dim entry As New ImportEntry()
                entry.ImportDate = parts(0).Trim()
                entry.FileName = parts(1).Trim()
                Integer.TryParse(parts(2).Trim(), entry.RecordsAdded)
                Integer.TryParse(parts(3).Trim(), entry.Duplicates)
                _history.Add(entry)
            Next
        Catch
        End Try
    End Sub

    ' ══════════════════════════════════════════════════════════════════
    '  BUFFERED PANEL
    ' ══════════════════════════════════════════════════════════════════
    Private Class BufferedPanel
        Inherits Panel
        Public Sub New()
            Me.SetStyle(ControlStyles.AllPaintingInWmPaint Or
                        ControlStyles.UserPaint Or
                        ControlStyles.OptimizedDoubleBuffer Or
                        ControlStyles.ResizeRedraw, True)
            Me.UpdateStyles()
        End Sub
        Protected Overrides ReadOnly Property CreateParams() As System.Windows.Forms.CreateParams
            Get
                Dim cp As System.Windows.Forms.CreateParams = MyBase.CreateParams
                cp.ExStyle = cp.ExStyle Or &H2000000
                Return cp
            End Get
        End Property
    End Class

    ' ══════════════════════════════════════════════════════════════════
    '  BUILD UI
    ' ══════════════════════════════════════════════════════════════════
    Private Sub BuildUI()
        pnlMain = New BufferedPanel()
        pnlMain.BackColor = clrBg
        pnlMain.AutoScroll = True
        Me.Controls.Add(pnlMain)
        pnlMain.BringToFront()

        ' ── CARD 1 — Student photos folder ──────────────────────────
        pnlFolderCard = New BufferedPanel()
        pnlFolderCard.BackColor = Color.White
        AddHandler pnlFolderCard.Paint, AddressOf FolderCard_Paint
        pnlMain.Controls.Add(pnlFolderCard)

        txtFolderPath = New TextBox()
        txtFolderPath.Font = New Font("Segoe UI", 9.5F)
        txtFolderPath.ForeColor = Color.FromArgb(30, 40, 60)
        txtFolderPath.BackColor = Color.White
        txtFolderPath.BorderStyle = BorderStyle.FixedSingle
        txtFolderPath.ReadOnly = True
        txtFolderPath.Text = currentFolderPath
        pnlFolderCard.Controls.Add(txtFolderPath)

        btnBrowseFolder = New Button()
        btnBrowseFolder.Text = "Browse"
        btnBrowseFolder.Font = New Font("Segoe UI Semibold", 9.0F, FontStyle.Bold)
        btnBrowseFolder.ForeColor = Color.FromArgb(40, 60, 90)
        btnBrowseFolder.BackColor = Color.White
        btnBrowseFolder.FlatStyle = FlatStyle.Flat
        btnBrowseFolder.FlatAppearance.BorderColor = clrBorder
        btnBrowseFolder.FlatAppearance.BorderSize = 1
        btnBrowseFolder.Cursor = Cursors.Hand
        AddHandler btnBrowseFolder.Click, AddressOf BrowseFolder_Click
        pnlFolderCard.Controls.Add(btnBrowseFolder)

        btnSavePath = New Button()
        btnSavePath.Text = "Save path"
        btnSavePath.Font = New Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
        btnSavePath.ForeColor = Color.White
        btnSavePath.BackColor = clrPrimary
        btnSavePath.FlatStyle = FlatStyle.Flat
        btnSavePath.FlatAppearance.BorderSize = 0
        btnSavePath.Cursor = Cursors.Hand
        AddHandler btnSavePath.Click, AddressOf SaveFolderPath_Click
        AddHandler btnSavePath.Paint, AddressOf RoundedBtn_Paint
        AddHandler btnSavePath.MouseEnter,
            Sub(sv As Object, ev As EventArgs) HoverBtn(btnSavePath, True, clrPrimary)
        AddHandler btnSavePath.MouseLeave,
            Sub(sv As Object, ev As EventArgs) HoverBtn(btnSavePath, False, clrPrimary)
        pnlFolderCard.Controls.Add(btnSavePath)

        ' ── CARD 2 — Excel Template ─────────────────────────────────
        pnlTemplateCard = New BufferedPanel()
        pnlTemplateCard.BackColor = Color.White
        AddHandler pnlTemplateCard.Paint, AddressOf TemplateCard_Paint
        pnlMain.Controls.Add(pnlTemplateCard)

        Dim btnDownload As New Button()
        btnDownload.Text = "Download Template"
        btnDownload.Font = New Font("Segoe UI Semibold", 10.0F, FontStyle.Bold)
        btnDownload.BackColor = clrPrimary
        btnDownload.ForeColor = Color.White
        btnDownload.FlatStyle = FlatStyle.Flat
        btnDownload.FlatAppearance.BorderSize = 0
        btnDownload.Width = 190
        btnDownload.Height = 38
        btnDownload.Cursor = Cursors.Hand
        btnDownload.Tag = "downloadTemplate"
        AddHandler btnDownload.Click, AddressOf DownloadTemplate_Click
        AddHandler btnDownload.Paint, AddressOf RoundedBtn_Paint
        AddHandler btnDownload.MouseEnter,
            Sub(sv As Object, ev As EventArgs) HoverBtn(btnDownload, True, clrPrimary)
        AddHandler btnDownload.MouseLeave,
            Sub(sv As Object, ev As EventArgs) HoverBtn(btnDownload, False, clrPrimary)
        pnlTemplateCard.Controls.Add(btnDownload)

        ' ── CARD 3 — Attendance Mode ─────────────────────────────────
        pnlAttendanceCard = New BufferedPanel()
        pnlAttendanceCard.BackColor = Color.White
        AddHandler pnlAttendanceCard.Paint, AddressOf AttendanceCard_Paint
        pnlMain.Controls.Add(pnlAttendanceCard)

        btnAutomatic = New Button()
        btnAutomatic.Text = "⚙  Auto  ○  OFF"
        btnAutomatic.Font = New Font("Segoe UI Semibold", 10.0F, FontStyle.Bold)
        btnAutomatic.FlatStyle = FlatStyle.Flat
        btnAutomatic.Cursor = Cursors.Hand
        AddHandler btnAutomatic.Click, AddressOf BtnAutomatic_Click
        AddHandler btnAutomatic.Paint, AddressOf AttendanceModeBtn_Paint
        pnlAttendanceCard.Controls.Add(btnAutomatic)

        btnTimeIn = New Button()
        btnTimeIn.Text = "⏵  Time In"
        btnTimeIn.Font = New Font("Segoe UI Semibold", 10.0F, FontStyle.Bold)
        btnTimeIn.FlatStyle = FlatStyle.Flat
        btnTimeIn.Cursor = Cursors.Hand
        btnTimeIn.Tag = "TIMEIN"
        AddHandler btnTimeIn.Click, AddressOf BtnManualMode_Click
        AddHandler btnTimeIn.Paint, AddressOf AttendanceModeBtn_Paint
        pnlAttendanceCard.Controls.Add(btnTimeIn)

        btnTimeOut = New Button()
        btnTimeOut.Text = "⏹  Time Out"
        btnTimeOut.Font = New Font("Segoe UI Semibold", 10.0F, FontStyle.Bold)
        btnTimeOut.FlatStyle = FlatStyle.Flat
        btnTimeOut.Cursor = Cursors.Hand
        btnTimeOut.Tag = "TIMEOUT"
        AddHandler btnTimeOut.Click, AddressOf BtnManualMode_Click
        AddHandler btnTimeOut.Paint, AddressOf AttendanceModeBtn_Paint
        pnlAttendanceCard.Controls.Add(btnTimeOut)

        RefreshAttendanceButtons()

        ' ── CARD 4 — Storage & Database Metrics ─────────────────────
        pnlStorageCard = New BufferedPanel()
        pnlStorageCard.BackColor = Color.White
        AddHandler pnlStorageCard.Paint, AddressOf StorageCard_Paint
        pnlMain.Controls.Add(pnlStorageCard)

        Dim btnRefreshMetrics As New Button()
        btnRefreshMetrics.Text = "↻  Refresh"
        btnRefreshMetrics.Font = New Font("Segoe UI Semibold", 9.0F, FontStyle.Bold)
        btnRefreshMetrics.BackColor = clrPrimary
        btnRefreshMetrics.ForeColor = Color.White
        btnRefreshMetrics.FlatStyle = FlatStyle.Flat
        btnRefreshMetrics.FlatAppearance.BorderSize = 0
        btnRefreshMetrics.Width = 110
        btnRefreshMetrics.Height = 32
        btnRefreshMetrics.Cursor = Cursors.Hand
        btnRefreshMetrics.Tag = "refreshMetrics"
        AddHandler btnRefreshMetrics.Click,
            Sub(sv As Object, ev As EventArgs)
                LoadStorageMetrics()
                pnlStorageCard.Invalidate()
            End Sub
        AddHandler btnRefreshMetrics.Paint, AddressOf RoundedBtn_Paint
        AddHandler btnRefreshMetrics.MouseEnter,
            Sub(sv As Object, ev As EventArgs) HoverBtn(btnRefreshMetrics, True, clrPrimary)
        AddHandler btnRefreshMetrics.MouseLeave,
            Sub(sv As Object, ev As EventArgs) HoverBtn(btnRefreshMetrics, False, clrPrimary)
        pnlStorageCard.Controls.Add(btnRefreshMetrics)

        ' ── CARD 5 — Change Password ─────────────────────────────────
        pnlPasswordCard = New BufferedPanel()
        pnlPasswordCard.BackColor = Color.White
        AddHandler pnlPasswordCard.Paint, AddressOf PasswordCard_Paint
        pnlMain.Controls.Add(pnlPasswordCard)

        txtCurrentPassword = New TextBox()
        txtCurrentPassword.Font = New Font("Segoe UI", 9.5F)
        txtCurrentPassword.ForeColor = Color.FromArgb(30, 40, 60)
        txtCurrentPassword.BackColor = Color.White
        txtCurrentPassword.BorderStyle = BorderStyle.FixedSingle
        txtCurrentPassword.UseSystemPasswordChar = True
        txtCurrentPassword.PlaceholderText = "Enter current password"
        pnlPasswordCard.Controls.Add(txtCurrentPassword)

        txtNewPassword = New TextBox()
        txtNewPassword.Font = New Font("Segoe UI", 9.5F)
        txtNewPassword.ForeColor = Color.FromArgb(30, 40, 60)
        txtNewPassword.BackColor = Color.White
        txtNewPassword.BorderStyle = BorderStyle.FixedSingle
        txtNewPassword.UseSystemPasswordChar = True
        txtNewPassword.PlaceholderText = "Enter new password (min. 6 characters)"
        pnlPasswordCard.Controls.Add(txtNewPassword)

        txtConfirmPassword = New TextBox()
        txtConfirmPassword.Font = New Font("Segoe UI", 9.5F)
        txtConfirmPassword.ForeColor = Color.FromArgb(30, 40, 60)
        txtConfirmPassword.BackColor = Color.White
        txtConfirmPassword.BorderStyle = BorderStyle.FixedSingle
        txtConfirmPassword.UseSystemPasswordChar = True
        txtConfirmPassword.PlaceholderText = "Re-enter new password"
        pnlPasswordCard.Controls.Add(txtConfirmPassword)

        lblPasswordFeedback = New Label()
        lblPasswordFeedback.Font = New Font("Segoe UI", 8.5F)
        lblPasswordFeedback.AutoSize = False
        lblPasswordFeedback.Text = ""
        pnlPasswordCard.Controls.Add(lblPasswordFeedback)

        Dim btnSavePassword As New Button()
        btnSavePassword.Text = "Update Password"
        btnSavePassword.Font = New Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
        btnSavePassword.ForeColor = Color.White
        btnSavePassword.BackColor = clrPrimary
        btnSavePassword.FlatStyle = FlatStyle.Flat
        btnSavePassword.FlatAppearance.BorderSize = 0
        btnSavePassword.Width = 160
        btnSavePassword.Height = 36
        btnSavePassword.Cursor = Cursors.Hand
        btnSavePassword.Tag = "savePassword"
        AddHandler btnSavePassword.Click, AddressOf SavePassword_Click
        AddHandler btnSavePassword.Paint, AddressOf RoundedBtn_Paint
        AddHandler btnSavePassword.MouseEnter,
            Sub(sv As Object, ev As EventArgs) HoverBtn(btnSavePassword, True, clrPrimary)
        AddHandler btnSavePassword.MouseLeave,
            Sub(sv As Object, ev As EventArgs) HoverBtn(btnSavePassword, False, clrPrimary)
        pnlPasswordCard.Controls.Add(btnSavePassword)

        ' ── CARD 6 — SMS Message Templates (Time-In AND Time-Out) ────
        pnlSmsTemplateCard = New BufferedPanel()
        pnlSmsTemplateCard.BackColor = Color.White
        AddHandler pnlSmsTemplateCard.Paint, AddressOf SmsTemplateCard_Paint
        pnlMain.Controls.Add(pnlSmsTemplateCard)

        ' Time-In template textbox
        txtTimeInTemplate = New TextBox()
        txtTimeInTemplate.Font = New Font("Segoe UI", 9.0F)
        txtTimeInTemplate.ForeColor = Color.FromArgb(30, 40, 60)
        txtTimeInTemplate.BackColor = Color.White
        txtTimeInTemplate.BorderStyle = BorderStyle.FixedSingle
        txtTimeInTemplate.Multiline = True
        txtTimeInTemplate.ScrollBars = ScrollBars.Vertical
        txtTimeInTemplate.Text = LoadSmsTemplate("sms_timein_template")
        pnlSmsTemplateCard.Controls.Add(txtTimeInTemplate)

        ' Time-Out template textbox  ← NEW
        txtTimeOutTemplate = New TextBox()
        txtTimeOutTemplate.Font = New Font("Segoe UI", 9.0F)
        txtTimeOutTemplate.ForeColor = Color.FromArgb(30, 40, 60)
        txtTimeOutTemplate.BackColor = Color.White
        txtTimeOutTemplate.BorderStyle = BorderStyle.FixedSingle
        txtTimeOutTemplate.Multiline = True
        txtTimeOutTemplate.ScrollBars = ScrollBars.Vertical
        txtTimeOutTemplate.Text = LoadSmsTemplate("sms_timeout_template")
        pnlSmsTemplateCard.Controls.Add(txtTimeOutTemplate)

        lblSmsTemplateFeedback = New Label()
        lblSmsTemplateFeedback.Font = New Font("Segoe UI", 8.5F)
        lblSmsTemplateFeedback.AutoSize = False
        lblSmsTemplateFeedback.Text = ""
        pnlSmsTemplateCard.Controls.Add(lblSmsTemplateFeedback)

        Dim btnSaveTemplates As New Button()
        btnSaveTemplates.Text = "Save Templates"
        btnSaveTemplates.Font = New Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
        btnSaveTemplates.ForeColor = Color.White
        btnSaveTemplates.BackColor = clrPrimary
        btnSaveTemplates.FlatStyle = FlatStyle.Flat
        btnSaveTemplates.FlatAppearance.BorderSize = 0
        btnSaveTemplates.Width = 160
        btnSaveTemplates.Height = 36
        btnSaveTemplates.Cursor = Cursors.Hand
        btnSaveTemplates.Tag = "saveTemplates"
        AddHandler btnSaveTemplates.Click, AddressOf SaveSmsTemplates_Click
        AddHandler btnSaveTemplates.Paint, AddressOf RoundedBtn_Paint
        AddHandler btnSaveTemplates.MouseEnter,
            Sub(sv As Object, ev As EventArgs) HoverBtn(btnSaveTemplates, True, clrPrimary)
        AddHandler btnSaveTemplates.MouseLeave,
            Sub(sv As Object, ev As EventArgs) HoverBtn(btnSaveTemplates, False, clrPrimary)
        pnlSmsTemplateCard.Controls.Add(btnSaveTemplates)

        Dim btnResetTemplates As New Button()
        btnResetTemplates.Text = "Reset to Default"
        btnResetTemplates.Font = New Font("Segoe UI Semibold", 9.0F, FontStyle.Bold)
        btnResetTemplates.ForeColor = Color.FromArgb(40, 60, 90)
        btnResetTemplates.BackColor = Color.White
        btnResetTemplates.FlatStyle = FlatStyle.Flat
        btnResetTemplates.FlatAppearance.BorderColor = clrBorder
        btnResetTemplates.FlatAppearance.BorderSize = 1
        btnResetTemplates.Width = 150
        btnResetTemplates.Height = 36
        btnResetTemplates.Cursor = Cursors.Hand
        btnResetTemplates.Tag = "resetTemplates"
        AddHandler btnResetTemplates.Click,
            Sub(sv As Object, ev As EventArgs)
                txtTimeInTemplate.Text = GetDefaultTemplate("sms_timein_template")
                txtTimeOutTemplate.Text = GetDefaultTemplate("sms_timeout_template")
                ShowSmsTemplateFeedback("Both templates reset to default (not yet saved).", False, isWarning:=True)
            End Sub
        pnlSmsTemplateCard.Controls.Add(btnResetTemplates)
    End Sub

    ' ══════════════════════════════════════════════════════════════════
    '  DOWNLOAD TEMPLATE
    ' ══════════════════════════════════════════════════════════════════
    Private Sub DownloadTemplate_Click(sender As Object, e As EventArgs)
        Using sfd As New SaveFileDialog()
            sfd.Title = "Save Excel Template"
            sfd.Filter = "Excel File (*.xlsx)|*.xlsx"
            sfd.FileName = "StudentImportTemplate"
            If sfd.ShowDialog() <> DialogResult.OK Then Exit Sub
            Try
                Using wb As New XLWorkbook()
                    Dim ws = wb.Worksheets.Add("Students")
                    For i As Integer = 0 To StudentTableColumns.Length - 1
                        Dim cell = ws.Cell(1, i + 1)
                        cell.Value = StudentTableColumns(i)
                        cell.Style.Font.Bold = True
                        cell.Style.Fill.BackgroundColor = XLColor.FromArgb(30, 45, 65)
                        cell.Style.Font.FontColor = XLColor.White
                        cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center
                        cell.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center
                        cell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin
                        cell.Style.Border.OutsideBorderColor = XLColor.FromArgb(60, 75, 90)
                    Next
                    ws.SheetView.FreezeRows(1)
                    ws.Columns().AdjustToContents()
                    For Each col In ws.Columns()
                        If col.Width < 18 Then col.Width = 18
                    Next
                    wb.SaveAs(sfd.FileName)
                End Using
                MessageBox.Show(
                    "Template saved successfully!" & Environment.NewLine & Environment.NewLine &
                    "Columns included:" & Environment.NewLine &
                    String.Join("  |  ", StudentTableColumns) & Environment.NewLine & Environment.NewLine &
                    "Fill in your student data starting from row 2.",
                    "Template Downloaded", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Catch ex As Exception
                MessageBox.Show("Could not save template: " & ex.Message,
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Using
    End Sub

    ' ══════════════════════════════════════════════════════════════════
    '  CHANGE PASSWORD
    ' ══════════════════════════════════════════════════════════════════
    Private Sub SavePassword_Click(sender As Object, e As EventArgs)
        Dim currentPw As String = txtCurrentPassword.Text.Trim()
        Dim newPw As String = txtNewPassword.Text
        Dim confirmPw As String = txtConfirmPassword.Text

        If currentPw = "" OrElse newPw = "" OrElse confirmPw = "" Then
            ShowPasswordFeedback("All three fields are required.", False)
            Return
        End If

        If newPw.Length < 6 Then
            ShowPasswordFeedback("New password must be at least 6 characters.", False)
            Return
        End If

        If newPw <> confirmPw Then
            ShowPasswordFeedback("New password and confirmation do not match.", False)
            Return
        End If

        If _loggedInAdminId = 0 Then
            _loggedInAdminId = General.LoggedInAdminID
        End If

        If _loggedInAdminId = 0 Then
            ShowPasswordFeedback("Session error — please close and reopen Settings.", False)
            Return
        End If

        Try
            Dim hashedCurrent As String = HashPassword(currentPw)

            Dim verifySql As String =
                "SELECT COUNT(*) FROM admin_table " &
                "WHERE ADMIN_ID = @id " &
                "  AND (PASSWORD = @hashed OR PASSWORD = @plain) " &
                "  AND STATUS = 'Active'"

            Dim verifyParams As New Dictionary(Of String, Object) From {
                {"@id", _loggedInAdminId},
                {"@hashed", hashedCurrent},
                {"@plain", currentPw}
            }

            Dim matchObj As Object = FetchScalar(verifySql, verifyParams)
            Dim matched As Boolean = (matchObj IsNot Nothing AndAlso CInt(matchObj) > 0)

            If Not matched Then
                ShowPasswordFeedback("Current password is incorrect.", False)
                txtCurrentPassword.Clear()
                txtCurrentPassword.Focus()
                Return
            End If

            Dim hashedNew As String = HashPassword(newPw)

            Dim updateSql As String =
                "UPDATE admin_table SET PASSWORD = @newpw WHERE ADMIN_ID = @id"

            Dim updateParams As New Dictionary(Of String, Object) From {
                {"@newpw", hashedNew},
                {"@id", _loggedInAdminId}
            }

            If ExecuteQuery(updateSql, updateParams) Then
                ShowPasswordFeedback("✓  Password updated successfully.", True)
                txtCurrentPassword.Clear()
                txtNewPassword.Clear()
                txtConfirmPassword.Clear()
            Else
                ShowPasswordFeedback("Failed to update password. Check your database connection.", False)
            End If

        Catch ex As Exception
            ShowPasswordFeedback("Error: " & ex.Message, False)
        End Try
    End Sub

    Private Sub ShowPasswordFeedback(message As String, isSuccess As Boolean)
        If lblPasswordFeedback Is Nothing Then Return
        lblPasswordFeedback.Text = message
        lblPasswordFeedback.ForeColor = If(isSuccess,
            Color.FromArgb(22, 101, 52),
            Color.FromArgb(185, 28, 28))
        lblPasswordFeedback.BackColor = If(isSuccess,
            Color.FromArgb(240, 253, 244),
            Color.FromArgb(254, 242, 242))
        pnlPasswordCard.Invalidate()
    End Sub

    ' ══════════════════════════════════════════════════════════════════
    '  REPOSITION CONTROLS
    ' ══════════════════════════════════════════════════════════════════
    Private Sub RepositionControls()
        If _isRepositioning Then Return
        _isRepositioning = True

        Dim scrollX As Integer = Math.Abs(pnlMain.AutoScrollPosition.X)
        Dim scrollY As Integer = Math.Abs(pnlMain.AutoScrollPosition.Y)

        pnlMain.SuspendLayout()

        Dim W As Integer = Me.ClientSize.Width
        Dim H As Integer = Me.ClientSize.Height
        Dim leftEdge As Integer = 24

        lblSettings.AutoSize = False
        lblSettings.Location = New Point(leftEdge, 18)
        lblSettings.Size = New Size(300, 42)

        lbldate.AutoSize = False
        lbldate.Location = New Point(leftEdge, lblSettings.Bottom + 2)
        lbldate.Size = New Size(300, 22)

        lbltime.AutoSize = True
        lbltime.Location = New Point(W - 200, lblSettings.Top + 8)

        Dim topY As Integer = lbldate.Bottom + 12
        Dim sidePad As Integer = 24
        pnlMain.Location = New Point(sidePad, topY)
        pnlMain.Size = New Size(W - sidePad * 2, H - topY - 10)

        Dim cardW As Integer = pnlMain.Width
        Dim pad As Integer = 32
        Dim btnH As Integer = 34
        Dim fileRowY As Integer = 102

        Dim browseBtnW As Integer = 88
        Dim saveBtnW As Integer = 108
        Dim txtW As Integer = cardW - pad * 2 - browseBtnW - saveBtnW - 16

        ' ── CARD 1 ──────────────────────────────────────────────────
        Dim folderCardH As Integer = If(_folderSaved AndAlso currentFolderPath <> "", 200, 170)
        pnlFolderCard.Location = New Point(0, 0)
        pnlFolderCard.Size = New Size(cardW, folderCardH)
        ApplyRoundedRegion(pnlFolderCard, 14)
        txtFolderPath.Location = New Point(pad, fileRowY)
        txtFolderPath.Size = New Size(txtW, btnH)
        btnBrowseFolder.Location = New Point(pad + txtW + 8, fileRowY)
        btnBrowseFolder.Size = New Size(browseBtnW, btnH)
        btnSavePath.Location = New Point(pad + txtW + 8 + browseBtnW + 8, fileRowY)
        btnSavePath.Size = New Size(saveBtnW, btnH)

        ' ── CARD 2 ──────────────────────────────────────────────────
        Dim templateCardH As Integer = 310
        pnlTemplateCard.Location = New Point(0, folderCardH + 20)
        pnlTemplateCard.Size = New Size(cardW, templateCardH)
        ApplyRoundedRegion(pnlTemplateCard, 14)
        For Each ctrl As Control In pnlTemplateCard.Controls
            If TypeOf ctrl Is Button Then
                Dim btn As Button = DirectCast(ctrl, Button)
                If btn.Tag?.ToString() = "downloadTemplate" Then
                    btn.Location = New Point(cardW - btn.Width - pad, templateCardH - btn.Height - 20)
                End If
            End If
        Next

        ' ── CARD 3 ──────────────────────────────────────────────────
        Dim attendanceCardH As Integer = 210
        Dim card3Top As Integer = folderCardH + 20 + templateCardH + 20
        pnlAttendanceCard.Location = New Point(0, card3Top)
        pnlAttendanceCard.Size = New Size(cardW, attendanceCardH)
        ApplyRoundedRegion(pnlAttendanceCard, 14)

        Dim autoBtnW As Integer = 180
        Dim manualBtnW As Integer = 150
        Dim modeBtnH As Integer = 46
        Dim spacing As Integer = 14
        Dim totalBtnsW As Integer = autoBtnW + manualBtnW * 2 + spacing * 2
        Dim startX As Integer = (cardW - totalBtnsW) \ 2
        Dim modeBtnY As Integer = 122

        If btnAutomatic IsNot Nothing Then
            btnAutomatic.Location = New Point(startX, modeBtnY)
            btnAutomatic.Size = New Size(autoBtnW, modeBtnH)
        End If
        If btnTimeIn IsNot Nothing Then
            btnTimeIn.Location = New Point(startX + autoBtnW + spacing, modeBtnY)
            btnTimeIn.Size = New Size(manualBtnW, modeBtnH)
        End If
        If btnTimeOut IsNot Nothing Then
            btnTimeOut.Location = New Point(startX + autoBtnW + spacing + manualBtnW + spacing, modeBtnY)
            btnTimeOut.Size = New Size(manualBtnW, modeBtnH)
        End If

        ' ── CARD 4 ──────────────────────────────────────────────────
        Dim storageCardH As Integer = 260
        Dim card4Top As Integer = card3Top + attendanceCardH + 20
        If pnlStorageCard IsNot Nothing Then
            pnlStorageCard.Location = New Point(0, card4Top)
            pnlStorageCard.Size = New Size(cardW, storageCardH)
            ApplyRoundedRegion(pnlStorageCard, 14)
            For Each ctrl As Control In pnlStorageCard.Controls
                If TypeOf ctrl Is Button Then
                    Dim btn As Button = DirectCast(ctrl, Button)
                    If btn.Tag?.ToString() = "refreshMetrics" Then
                        btn.Location = New Point(cardW - btn.Width - pad, storageCardH - btn.Height - 16)
                    End If
                End If
            Next
        End If

        ' ── CARD 5 ──────────────────────────────────────────────────
        Dim pwCardH As Integer = 280
        Dim card5Top As Integer = card4Top + storageCardH + 20
        If pnlPasswordCard IsNot Nothing Then
            pnlPasswordCard.Location = New Point(0, card5Top)
            pnlPasswordCard.Size = New Size(cardW, pwCardH)
            ApplyRoundedRegion(pnlPasswordCard, 14)

            Dim fieldW As Integer = Math.Min(420, cardW - pad * 2)
            Dim fieldH As Integer = 34
            Dim fieldSpacing As Integer = 12
            Dim firstFieldY As Integer = 94

            If txtCurrentPassword IsNot Nothing Then
                txtCurrentPassword.Location = New Point(pad, firstFieldY)
                txtCurrentPassword.Size = New Size(fieldW, fieldH)
            End If
            If txtNewPassword IsNot Nothing Then
                txtNewPassword.Location = New Point(pad, firstFieldY + fieldH + fieldSpacing)
                txtNewPassword.Size = New Size(fieldW, fieldH)
            End If
            If txtConfirmPassword IsNot Nothing Then
                txtConfirmPassword.Location = New Point(pad, firstFieldY + (fieldH + fieldSpacing) * 2)
                txtConfirmPassword.Size = New Size(fieldW, fieldH)
            End If

            Dim feedbackY As Integer = firstFieldY + (fieldH + fieldSpacing) * 3
            If lblPasswordFeedback IsNot Nothing Then
                lblPasswordFeedback.Location = New Point(pad, feedbackY)
                lblPasswordFeedback.Size = New Size(fieldW, 24)
            End If

            For Each ctrl As Control In pnlPasswordCard.Controls
                If TypeOf ctrl Is Button Then
                    Dim btn As Button = DirectCast(ctrl, Button)
                    If btn.Tag?.ToString() = "savePassword" Then
                        btn.Location = New Point(cardW - btn.Width - pad, pwCardH - btn.Height - 20)
                    End If
                End If
            Next
        End If

        ' ── CARD 6 — SMS Templates (Time-In AND Time-Out) ────────────
        ' Layout: two textboxes side by side, labels above each,
        ' feedback bar below, action buttons bottom-right.
        Dim smsCardH As Integer = 260             ' taller to fit two fields
        Dim card6Top As Integer = card5Top + pwCardH + 20
        If pnlSmsTemplateCard IsNot Nothing Then
            pnlSmsTemplateCard.Location = New Point(0, card6Top)
            pnlSmsTemplateCard.Size = New Size(cardW, smsCardH)
            ApplyRoundedRegion(pnlSmsTemplateCard, 14)

            Dim halfW As Integer = (cardW - pad * 2 - 16) \ 2   ' gap of 16 between fields
            Dim smsFieldH As Integer = 72
            Dim smsFirstY As Integer = 86

            ' Time-In textbox — left half
            If txtTimeInTemplate IsNot Nothing Then
                txtTimeInTemplate.Location = New Point(pad, smsFirstY)
                txtTimeInTemplate.Size = New Size(halfW, smsFieldH)
            End If

            ' Time-Out textbox — right half  ← NEW
            If txtTimeOutTemplate IsNot Nothing Then
                txtTimeOutTemplate.Location = New Point(pad + halfW + 16, smsFirstY)
                txtTimeOutTemplate.Size = New Size(halfW, smsFieldH)
            End If

            ' Feedback label spans full width below both fields
            Dim smsFeedbackY As Integer = smsFirstY + smsFieldH + 10
            If lblSmsTemplateFeedback IsNot Nothing Then
                lblSmsTemplateFeedback.Location = New Point(pad, smsFeedbackY)
                lblSmsTemplateFeedback.Size = New Size(cardW - pad * 2, 24)
            End If

            ' Action buttons bottom-right
            For Each ctrl As Control In pnlSmsTemplateCard.Controls
                If TypeOf ctrl Is Button Then
                    Dim btn As Button = DirectCast(ctrl, Button)
                    Select Case btn.Tag?.ToString()
                        Case "saveTemplates"
                            btn.Location = New Point(cardW - btn.Width - pad,
                                                     smsCardH - btn.Height - 20)
                        Case "resetTemplates"
                            btn.Location = New Point(cardW - btn.Width - pad - 170,
                                                     smsCardH - btn.Height - 20)
                    End Select
                End If
            Next
        End If

        pnlMain.AutoScrollMinSize = New Size(cardW, card6Top + smsCardH + 20)

        pnlMain.ResumeLayout(False)

        pnlMain.AutoScrollPosition = New Point(scrollX, scrollY)
        pnlMain.PerformLayout()
        pnlMain.AutoScrollPosition = New Point(scrollX, scrollY)

        _isRepositioning = False
    End Sub

    Private Sub ApplyRoundedRegion(pnl As Panel, radius As Integer)
        If pnl.Width <= 0 OrElse pnl.Height <= 0 Then Exit Sub
        Dim path As New GraphicsPath()
        Dim r As Integer = radius * 2
        path.AddArc(0, 0, r, r, 180, 90)
        path.AddArc(pnl.Width - r, 0, r, r, 270, 90)
        path.AddArc(pnl.Width - r, pnl.Height - r, r, r, 0, 90)
        path.AddArc(0, pnl.Height - r, r, r, 90, 90)
        path.CloseFigure()
        pnl.Region = New Region(path)
    End Sub

    ' ══════════════════════════════════════════════════════════════════
    '  PAINT HELPERS
    ' ══════════════════════════════════════════════════════════════════
    Private Sub DrawRoundedBorder(g As Graphics, W As Integer, H As Integer)
        Using bp As New Pen(clrBorder, 1.2F)
            Dim cr As Integer = 14
            Dim path As New GraphicsPath()
            path.AddArc(0, 0, cr * 2, cr * 2, 180, 90)
            path.AddArc(W - cr * 2 - 1, 0, cr * 2, cr * 2, 270, 90)
            path.AddArc(W - cr * 2 - 1, H - cr * 2 - 1, cr * 2, cr * 2, 0, 90)
            path.AddArc(0, H - cr * 2 - 1, cr * 2, cr * 2, 90, 90)
            path.CloseFigure()
            g.DrawPath(bp, path)
        End Using
    End Sub

    Private Sub DrawMetricTile(g As Graphics, x As Integer, y As Integer,
                                tileW As Integer, tileH As Integer,
                                label As String, value As String,
                                subValue As String,
                                dotColor As Color)
        Using tileBrush As New SolidBrush(Color.FromArgb(248, 250, 255))
            Dim tilePath As New GraphicsPath()
            Dim tr As Integer = 10
            tilePath.AddArc(x, y, tr * 2, tr * 2, 180, 90)
            tilePath.AddArc(x + tileW - tr * 2, y, tr * 2, tr * 2, 270, 90)
            tilePath.AddArc(x + tileW - tr * 2, y + tileH - tr * 2, tr * 2, tr * 2, 0, 90)
            tilePath.AddArc(x, y + tileH - tr * 2, tr * 2, tr * 2, 90, 90)
            tilePath.CloseFigure()
            g.FillPath(tileBrush, tilePath)
            Using tilePen As New Pen(Color.FromArgb(214, 225, 245), 1)
                g.DrawPath(tilePen, tilePath)
            End Using
        End Using

        g.FillEllipse(New SolidBrush(dotColor), x + 14, y + 14, 9, 9)

        g.DrawString(label,
                     New Font("Segoe UI Semibold", 7.5F, FontStyle.Bold),
                     New SolidBrush(Color.FromArgb(100, 116, 139)),
                     New PointF(x + 30, y + 11))

        g.DrawString(value,
                     New Font("Segoe UI Semibold", 15.0F, FontStyle.Bold),
                     New SolidBrush(Color.FromArgb(22, 34, 55)),
                     New PointF(x + 14, y + 32))

        If subValue <> "" Then
            g.DrawString(subValue,
                         New Font("Segoe UI", 7.5F, FontStyle.Italic),
                         New SolidBrush(Color.FromArgb(140, 155, 175)),
                         New PointF(x + 14, y + tileH - 22))
        End If
    End Sub

    ' ══════════════════════════════════════════════════════════════════
    '  PAINT — CARD 1
    ' ══════════════════════════════════════════════════════════════════
    Private Sub FolderCard_Paint(sender As Object, e As PaintEventArgs)
        Dim g As Graphics = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit
        Dim W As Integer = pnlFolderCard.Width
        Dim pad As Integer = 32

        g.Clear(Color.White)
        DrawRoundedBorder(g, W, pnlFolderCard.Height)

        g.DrawString("🪪", New Font("Segoe UI", 14.0F), Brushes.Black, New PointF(pad - 2, 18))
        g.DrawString("Student ID photos folder",
                     New Font("Segoe UI Semibold", 11.0F, FontStyle.Bold),
                     New SolidBrush(Color.FromArgb(22, 34, 55)),
                     New PointF(pad + 38, 22))

        Using dp As New Pen(clrBorder, 1)
            g.DrawLine(dp, pad, 56, W - pad, 56)
        End Using

        g.DrawString("FOLDER PATH",
                     New Font("Segoe UI Semibold", 7.5F, FontStyle.Bold),
                     New SolidBrush(Color.FromArgb(80, 100, 140)),
                     New PointF(pad, 68))

        Dim reqFont As New Font("Segoe UI Semibold", 6.5F, FontStyle.Bold)
        Dim sz As SizeF = g.MeasureString("REQUIRED", reqFont)
        Dim bRect As New RectangleF(pad + 90, 67, sz.Width + 10, 15)
        Using bb As New SolidBrush(Color.FromArgb(254, 226, 226))
            g.FillRectangle(bb, bRect)
        End Using
        g.DrawString("REQUIRED", reqFont, New SolidBrush(Color.FromArgb(185, 28, 28)),
                     New PointF(bRect.X + 5, bRect.Y + 1))

        If _folderSaved AndAlso currentFolderPath <> "" Then
            Dim sRect As New Rectangle(pad, 146, W - pad * 2, 28)
            Using sb As New SolidBrush(Color.FromArgb(240, 253, 244))
                g.FillRectangle(sb, sRect)
            End Using
            Using sbBorder As New Pen(Color.FromArgb(187, 247, 208), 1)
                g.DrawRectangle(sbBorder, sRect)
            End Using
            g.DrawString("✓  Path is active  ·  Last updated: " & _folderSavedTimestamp,
                         New Font("Segoe UI", 8.5F),
                         New SolidBrush(Color.FromArgb(22, 101, 52)),
                         New PointF(pad + 8, 152))
        End If
    End Sub

    ' ══════════════════════════════════════════════════════════════════
    '  PAINT — CARD 2
    ' ══════════════════════════════════════════════════════════════════
    Private Sub TemplateCard_Paint(sender As Object, e As PaintEventArgs)
        Dim g As Graphics = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit
        Dim W As Integer = pnlTemplateCard.Width
        Dim H As Integer = pnlTemplateCard.Height
        Dim pad As Integer = 32

        g.Clear(Color.White)
        DrawRoundedBorder(g, W, H)

        g.DrawString("📥", New Font("Segoe UI", 14.0F), Brushes.Black, New PointF(pad - 2, 18))
        g.DrawString("Excel import template",
                     New Font("Segoe UI Semibold", 11.0F, FontStyle.Bold),
                     New SolidBrush(Color.FromArgb(22, 34, 55)),
                     New PointF(pad + 38, 22))

        Using dp As New Pen(clrBorder, 1)
            g.DrawLine(dp, pad, 56, W - pad, 56)
        End Using

        g.DrawString("STUDENT_TABLE COLUMN STRUCTURE",
                     New Font("Segoe UI Semibold", 7.5F, FontStyle.Bold),
                     New SolidBrush(Color.FromArgb(80, 100, 140)),
                     New PointF(pad, 68))

        Dim tableX As Integer = pad
        Dim tableY As Integer = 86
        Dim colW As Integer = 110
        Dim rowH As Integer = 26
        Dim maxCols As Integer = Math.Min(StudentTableColumns.Length, CInt((W - pad * 2) / colW))

        Using hBrush As New SolidBrush(clrTableHeader)
            g.FillRectangle(hBrush, tableX, tableY, colW * maxCols, rowH)
        End Using
        Dim hFont As New Font("Segoe UI Semibold", 7.5F, FontStyle.Bold)
        For i As Integer = 0 To maxCols - 1
            g.DrawString(StudentTableColumns(i), hFont, Brushes.White,
                         New PointF(tableX + i * colW + 5, tableY + 6))
        Next
        Using hPen As New Pen(Color.FromArgb(60, 75, 90), 1)
            For i As Integer = 0 To maxCols
                g.DrawLine(hPen, tableX + i * colW, tableY, tableX + i * colW, tableY + rowH)
            Next
            g.DrawLine(hPen, tableX, tableY + rowH, tableX + maxCols * colW, tableY + rowH)
        End Using

        Dim emptyRowY As Integer = tableY + rowH
        Using emptyBrush As New SolidBrush(Color.FromArgb(250, 252, 255))
            g.FillRectangle(emptyBrush, tableX, emptyRowY, colW * maxCols, rowH)
        End Using
        g.DrawString("← your data starts here (row 2)",
                     New Font("Segoe UI", 7.0F, FontStyle.Italic),
                     New SolidBrush(Color.FromArgb(160, 175, 200)),
                     New PointF(tableX + 5, emptyRowY + 6))
        Using dPen As New Pen(Color.FromArgb(220, 228, 240), 1)
            g.DrawLine(dPen, tableX, emptyRowY + rowH, tableX + maxCols * colW, emptyRowY + rowH)
            g.DrawLine(dPen, tableX, emptyRowY, tableX, emptyRowY + rowH)
            g.DrawLine(dPen, tableX + maxCols * colW, emptyRowY, tableX + maxCols * colW, emptyRowY + rowH)
        End Using

        Dim infoY As Integer = tableY + rowH * 2 + 14
        Dim infoRect As New Rectangle(pad, infoY, W - pad * 2, 60)
        Using infoBrush As New SolidBrush(Color.FromArgb(240, 246, 255))
            g.FillRectangle(infoBrush, infoRect)
        End Using
        Using infoPen As New Pen(Color.FromArgb(214, 230, 255), 1)
            g.DrawRectangle(infoPen, infoRect)
        End Using
        g.DrawString("ⓘ  Click ""Download Template"" to get a ready-to-fill .xlsx with only the column headers in row 1.",
                     New Font("Segoe UI", 8.0F), New SolidBrush(Color.FromArgb(23, 99, 207)),
                     New PointF(pad + 8, infoY + 8))
        g.DrawString("    Fill in your student data from row 2 onwards, then use Import Excel in the Student List.",
                     New Font("Segoe UI", 8.0F), New SolidBrush(Color.FromArgb(23, 99, 207)),
                     New PointF(pad + 8, infoY + 26))
        g.DrawString("ⓘ  For Grades 1–10 leave STRAND blank. STUDENT_NAME format: Last name, First name Middle name.",
                     New Font("Segoe UI", 8.0F), New SolidBrush(Color.FromArgb(100, 116, 139)),
                     New PointF(pad + 8, infoY + 44))
    End Sub

    ' ══════════════════════════════════════════════════════════════════
    '  PAINT — CARD 3
    ' ══════════════════════════════════════════════════════════════════
    Private Sub AttendanceCard_Paint(sender As Object, e As PaintEventArgs)
        Dim g As Graphics = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit
        Dim W As Integer = pnlAttendanceCard.Width
        Dim H As Integer = pnlAttendanceCard.Height
        Dim pad As Integer = 32

        g.Clear(Color.White)
        DrawRoundedBorder(g, W, H)

        g.DrawString("🕐", New Font("Segoe UI", 14.0F), Brushes.Black, New PointF(pad - 2, 18))
        g.DrawString("Attendance mode",
                     New Font("Segoe UI Semibold", 11.0F, FontStyle.Bold),
                     New SolidBrush(Color.FromArgb(22, 34, 55)),
                     New PointF(pad + 38, 22))

        Using dp As New Pen(clrBorder, 1)
            g.DrawLine(dp, pad, 56, W - pad, 56)
        End Using

        g.DrawString("SCANNER MODE",
                     New Font("Segoe UI Semibold", 7.5F, FontStyle.Bold),
                     New SolidBrush(Color.FromArgb(80, 100, 140)),
                     New PointF(pad, 68))

        If _autoOn Then
            g.DrawString("Automatic mode ON — the scanner decides Time In / Time Out based on existing records.",
                         New Font("Segoe UI", 8.0F, FontStyle.Italic),
                         New SolidBrush(Color.FromArgb(22, 101, 52)),
                         New PointF(pad, 84))
        Else
            Dim manualLabel As String = If(_manualMode = "TIMEIN", "Time In", "Time Out")
            g.DrawString($"Manual mode — scanner is locked to [{manualLabel}] for every scan.",
                         New Font("Segoe UI", 8.0F, FontStyle.Italic),
                         New SolidBrush(Color.FromArgb(80, 100, 140)),
                         New PointF(pad, 84))
        End If

        If _attendanceModeSavedAt <> "" Then
            g.DrawString("Last updated: " & _attendanceModeSavedAt,
                         New Font("Segoe UI", 7.5F),
                         New SolidBrush(Color.FromArgb(180, 190, 210)),
                         New PointF(pad, 100))
        End If

        Dim hintY As Integer = 178
        If _autoOn Then
            g.DrawString("ⓘ  Click [Auto] again to turn off automatic mode and unlock manual selection.",
                         New Font("Segoe UI", 7.5F),
                         New SolidBrush(Color.FromArgb(160, 175, 200)),
                         New PointF(pad, hintY))
        Else
            g.DrawString("ⓘ  Turn on [Auto] to let the system detect timing automatically, or pick Time In / Time Out manually.",
                         New Font("Segoe UI", 7.5F),
                         New SolidBrush(Color.FromArgb(160, 175, 200)),
                         New PointF(pad, hintY))
        End If
    End Sub

    ' ══════════════════════════════════════════════════════════════════
    '  PAINT — CARD 4
    ' ══════════════════════════════════════════════════════════════════
    Private Sub StorageCard_Paint(sender As Object, e As PaintEventArgs)
        Dim g As Graphics = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit
        Dim W As Integer = pnlStorageCard.Width
        Dim H As Integer = pnlStorageCard.Height
        Dim pad As Integer = 32

        g.Clear(Color.White)
        DrawRoundedBorder(g, W, H)

        g.DrawString("💾", New Font("Segoe UI", 14.0F), Brushes.Black, New PointF(pad - 2, 18))
        g.DrawString("Storage & database metrics",
                     New Font("Segoe UI Semibold", 11.0F, FontStyle.Bold),
                     New SolidBrush(Color.FromArgb(22, 34, 55)),
                     New PointF(pad + 38, 22))

        Using dp As New Pen(clrBorder, 1)
            g.DrawLine(dp, pad, 56, W - pad, 56)
        End Using

        g.DrawString("STORAGE OVERVIEW",
                     New Font("Segoe UI Semibold", 7.5F, FontStyle.Bold),
                     New SolidBrush(Color.FromArgb(80, 100, 140)),
                     New PointF(pad, 68))

        Dim tileY As Integer = 86
        Dim tileH As Integer = 110
        Dim spacing2 As Integer = 14
        Dim tileW As Integer = (W - pad * 2 - spacing2 * 2) \ 3

        Dim maxSizeVal As String = If(_maxPhotoFileSize = 0, "—", FormatBytes(_maxPhotoFileSize))
        Dim maxSizeSub As String = If(_maxPhotoFileName <> "", _maxPhotoFileName, "No photos found")
        DrawMetricTile(g, pad, tileY, tileW, tileH,
                       "MAX PHOTO FILE SIZE", maxSizeVal, maxSizeSub,
                       Color.FromArgb(234, 88, 12))

        Dim totalSizeVal As String = If(_totalPhotoSize = 0, "—", FormatBytes(_totalPhotoSize))
        Dim totalSizeSub As String = If(_totalPhotoCount > 0,
            _totalPhotoCount & " photo" & If(_totalPhotoCount = 1, "", "s") & " on disk",
            "No photos found")
        DrawMetricTile(g, pad + tileW + spacing2, tileY, tileW, tileH,
                       "TOTAL PHOTOS SIZE", totalSizeVal, totalSizeSub,
                       Color.FromArgb(23, 99, 207))

        Dim dbSizeVal As String = If(_dbSizeBytes = 0, "—", FormatBytes(_dbSizeBytes))
        Dim dbSizeSub As String = If(_dbName <> "", "DB: " & _dbName, "Could not read DB size")
        DrawMetricTile(g, pad + (tileW + spacing2) * 2, tileY, tileW, tileH,
                       "DATABASE SIZE", dbSizeVal, dbSizeSub,
                       Color.FromArgb(22, 163, 74))

        Dim hintY As Integer = tileY + tileH + 14
        g.DrawString("ⓘ  Photo sizes are scanned from the configured student pictures folder.  " &
                     "Database size is read from information_schema.",
                     New Font("Segoe UI", 7.5F),
                     New SolidBrush(Color.FromArgb(160, 175, 200)),
                     New PointF(pad, hintY))
    End Sub

    ' ══════════════════════════════════════════════════════════════════
    '  PAINT — CARD 5
    ' ══════════════════════════════════════════════════════════════════
    Private Sub PasswordCard_Paint(sender As Object, e As PaintEventArgs)
        Dim g As Graphics = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit
        Dim W As Integer = pnlPasswordCard.Width
        Dim H As Integer = pnlPasswordCard.Height
        Dim pad As Integer = 32

        g.Clear(Color.White)
        DrawRoundedBorder(g, W, H)

        g.DrawString("🔑", New Font("Segoe UI", 14.0F), Brushes.Black, New PointF(pad - 2, 18))
        g.DrawString("Change password",
                     New Font("Segoe UI Semibold", 11.0F, FontStyle.Bold),
                     New SolidBrush(Color.FromArgb(22, 34, 55)),
                     New PointF(pad + 38, 22))

        Using dp As New Pen(clrBorder, 1)
            g.DrawLine(dp, pad, 56, W - pad, 56)
        End Using

        Dim fieldH As Integer = 34
        Dim fieldSpacing As Integer = 12
        Dim firstY As Integer = 94

        g.DrawString("CURRENT PASSWORD",
                     New Font("Segoe UI Semibold", 7.5F, FontStyle.Bold),
                     New SolidBrush(Color.FromArgb(80, 100, 140)),
                     New PointF(pad, firstY - 16))

        g.DrawString("NEW PASSWORD",
                     New Font("Segoe UI Semibold", 7.5F, FontStyle.Bold),
                     New SolidBrush(Color.FromArgb(80, 100, 140)),
                     New PointF(pad, firstY + fieldH + fieldSpacing - 16))

        g.DrawString("CONFIRM NEW PASSWORD",
                     New Font("Segoe UI Semibold", 7.5F, FontStyle.Bold),
                     New SolidBrush(Color.FromArgb(80, 100, 140)),
                     New PointF(pad, firstY + (fieldH + fieldSpacing) * 2 - 16))

        If lblPasswordFeedback IsNot Nothing AndAlso lblPasswordFeedback.Text <> "" Then
            Dim fbRect As New Rectangle(lblPasswordFeedback.Left - 8,
                                         lblPasswordFeedback.Top - 2,
                                         lblPasswordFeedback.Width + 16,
                                         lblPasswordFeedback.Height + 4)
            Using fb As New SolidBrush(lblPasswordFeedback.BackColor)
                g.FillRectangle(fb, fbRect)
            End Using
        End If

        g.DrawString("ⓘ  Password is hashed with SHA-256 before saving.  Changes take effect on the next login.",
                     New Font("Segoe UI", 7.5F),
                     New SolidBrush(Color.FromArgb(160, 175, 200)),
                     New PointF(pad, H - 30))
    End Sub

    ' ══════════════════════════════════════════════════════════════════
    '  PAINT — CARD 6  (SMS Templates — Time-In AND Time-Out)
    ' ══════════════════════════════════════════════════════════════════
    Private Sub SmsTemplateCard_Paint(sender As Object, e As PaintEventArgs)
        Dim g As Graphics = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit
        Dim W As Integer = pnlSmsTemplateCard.Width
        Dim H As Integer = pnlSmsTemplateCard.Height
        Dim pad As Integer = 32

        g.Clear(Color.White)
        DrawRoundedBorder(g, W, H)

        g.DrawString("💬", New Font("Segoe UI", 14.0F), Brushes.Black, New PointF(pad - 2, 18))
        g.DrawString("SMS message templates",
                     New Font("Segoe UI Semibold", 11.0F, FontStyle.Bold),
                     New SolidBrush(Color.FromArgb(22, 34, 55)),
                     New PointF(pad + 38, 22))

        Using dp As New Pen(clrBorder, 1)
            g.DrawLine(dp, pad, 56, W - pad, 56)
        End Using

        Dim smsFirstY As Integer = 86
        Dim halfW As Integer = (W - pad * 2 - 16) \ 2

        ' Column labels
        g.DrawString("TIME-IN MESSAGE",
                     New Font("Segoe UI Semibold", 7.5F, FontStyle.Bold),
                     New SolidBrush(Color.FromArgb(23, 99, 207)),       ' blue for Time-In
                     New PointF(pad, smsFirstY - 16))

        g.DrawString("TIME-OUT MESSAGE",
                     New Font("Segoe UI Semibold", 7.5F, FontStyle.Bold),
                     New SolidBrush(Color.FromArgb(185, 28, 28)),       ' red for Time-Out
                     New PointF(pad + halfW + 16, smsFirstY - 16))

        ' Hint / placeholder info box below both textboxes
        Dim smsFieldH As Integer = 72
        Dim hintBoxY As Integer = smsFirstY + smsFieldH + 44
        Dim hintBoxRect As New Rectangle(pad, hintBoxY, W - pad * 2, 46)
        Using hb As New SolidBrush(Color.FromArgb(240, 246, 255))
            g.FillRectangle(hb, hintBoxRect)
        End Using
        Using hp As New Pen(Color.FromArgb(214, 230, 255), 1)
            g.DrawRectangle(hp, hintBoxRect)
        End Using
        g.DrawString("ⓘ  Available placeholders — replaced automatically when sending:",
                     New Font("Segoe UI Semibold", 7.5F, FontStyle.Bold),
                     New SolidBrush(Color.FromArgb(23, 99, 207)),
                     New PointF(pad + 8, hintBoxY + 6))
        g.DrawString("    {STUDENT_NAME}  ·  {TIME}  ·  {DATE}",
                     New Font("Segoe UI", 8.0F),
                     New SolidBrush(Color.FromArgb(23, 99, 207)),
                     New PointF(pad + 8, hintBoxY + 24))

        ' Feedback label background (if any message is showing)
        If lblSmsTemplateFeedback IsNot Nothing AndAlso lblSmsTemplateFeedback.Text <> "" Then
            Dim fbRect As New Rectangle(lblSmsTemplateFeedback.Left - 8,
                                         lblSmsTemplateFeedback.Top - 2,
                                         lblSmsTemplateFeedback.Width + 16,
                                         lblSmsTemplateFeedback.Height + 4)
            Using fb As New SolidBrush(lblSmsTemplateFeedback.BackColor)
                g.FillRectangle(fb, fbRect)
            End Using
        End If
    End Sub

    ' ══════════════════════════════════════════════════════════════════
    '  ATTENDANCE MODE BUTTON PAINT
    ' ══════════════════════════════════════════════════════════════════
    Private Sub AttendanceModeBtn_Paint(sender As Object, e As PaintEventArgs)
        Dim btn As Button = DirectCast(sender, Button)
        Dim g As Graphics = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias

        Dim radius As Integer = 10
        Dim rect As New Rectangle(1, 1, btn.Width - 3, btn.Height - 3)
        Dim path As New GraphicsPath()
        path.AddArc(rect.X, rect.Y, radius * 2, radius * 2, 180, 90)
        path.AddArc(rect.Right - radius * 2, rect.Y, radius * 2, radius * 2, 270, 90)
        path.AddArc(rect.Right - radius * 2, rect.Bottom - radius * 2, radius * 2, radius * 2, 0, 90)
        path.AddArc(rect.X, rect.Bottom - radius * 2, radius * 2, radius * 2, 90, 90)
        path.CloseFigure()

        g.Clear(If(btn.Parent IsNot Nothing, btn.Parent.BackColor, Color.White))

        Using fb As New SolidBrush(btn.BackColor)
            g.FillPath(fb, path)
        End Using

        Dim isWhite As Boolean = (btn.BackColor.R > 230 AndAlso btn.BackColor.G > 230 AndAlso btn.BackColor.B > 230)
        If isWhite Then
            Using bp As New Pen(clrBorder, 1.5F)
                g.DrawPath(bp, path)
            End Using
        End If

        Using sf As New StringFormat() With {
            .Alignment = StringAlignment.Center,
            .LineAlignment = StringAlignment.Center
        }
            g.DrawString(btn.Text, btn.Font, New SolidBrush(btn.ForeColor),
                         New RectangleF(0, 0, btn.Width, btn.Height), sf)
        End Using
    End Sub

    ' ══════════════════════════════════════════════════════════════════
    '  ROUNDED BUTTON PAINT
    ' ══════════════════════════════════════════════════════════════════
    Private Sub RoundedBtn_Paint(sender As Object, e As PaintEventArgs)
        Dim btn As Button = DirectCast(sender, Button)
        Dim radius As Integer = CInt(btn.Height * 0.38F)
        Dim rect As New Rectangle(0, 0, btn.Width - 1, btn.Height - 1)
        Dim path As New GraphicsPath()

        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias
        e.Graphics.Clear(If(btn.Parent IsNot Nothing, btn.Parent.BackColor, Color.White))

        path.AddArc(rect.X, rect.Y, radius, radius, 180, 90)
        path.AddArc(rect.Right - radius, rect.Y, radius, radius, 270, 90)
        path.AddArc(rect.Right - radius, rect.Bottom - radius, radius, radius, 0, 90)
        path.AddArc(rect.X, rect.Bottom - radius, radius, radius, 90, 90)
        path.CloseFigure()

        e.Graphics.FillPath(New SolidBrush(btn.BackColor), path)
        Using sf As New StringFormat() With {.Alignment = StringAlignment.Center,
                                              .LineAlignment = StringAlignment.Center}
            e.Graphics.DrawString(btn.Text, btn.Font, Brushes.White, rect, sf)
        End Using
    End Sub

    Private Sub HoverBtn(btn As Button, isEnter As Boolean, baseColor As Color)
        btn.BackColor = If(isEnter, Color.FromArgb(18, 80, 170), baseColor)
        btn.Invalidate()
    End Sub

    ' ══════════════════════════════════════════════════════════════════
    '  FOLDER ACTIONS
    ' ══════════════════════════════════════════════════════════════════
    Private Sub BrowseFolder_Click(sender As Object, e As EventArgs)
        Using fbd As New FolderBrowserDialog()
            fbd.Description = "Select the folder for student pictures"
            fbd.ShowNewFolderButton = True
            fbd.SelectedPath = If(currentFolderPath <> "", currentFolderPath,
                                   Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments))
            If fbd.ShowDialog() <> DialogResult.OK Then Exit Sub
            currentFolderPath = fbd.SelectedPath
            txtFolderPath.Text = currentFolderPath
            _folderSaved = False
            pnlFolderCard.Invalidate()
        End Using
    End Sub

    Private Sub SaveFolderPath_Click(sender As Object, e As EventArgs)
        If String.IsNullOrWhiteSpace(currentFolderPath) Then
            MessageBox.Show("Please select a folder first.", "No Folder",
                            MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If
        Try
            Dim checkSql As String =
                "SELECT COUNT(*) FROM settings_table WHERE SETTING_KEY = @key"
            Dim checkParams As New Dictionary(Of String, Object) From {{"@key", "student_picfolder"}}
            Dim existsObj As Object = FetchScalar(checkSql, checkParams)
            Dim exists As Boolean = (existsObj IsNot Nothing AndAlso CInt(existsObj) > 0)

            Dim params As New Dictionary(Of String, Object) From {
                {"@path", currentFolderPath},
                {"@key", "student_picfolder"}
            }
            Dim sql As String = If(exists,
                "UPDATE settings_table SET FILE_PATH = @path WHERE SETTING_KEY = @key",
                "INSERT INTO settings_table (SETTING_KEY, FILE_PATH) VALUES (@key, @path)")

            If ExecuteQuery(sql, params) Then
                Try : File.WriteAllText(ConfigFile, currentFolderPath) : Catch : End Try
                _folderSaved = True
                _folderSavedTimestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm")
                LoadStorageMetrics()
                RepositionControls()
                pnlFolderCard.Invalidate()
                If pnlStorageCard IsNot Nothing Then
                    pnlStorageCard.Invalidate()
                End If
            Else
                MessageBox.Show("Failed to save path to database. Check your connection.",
                                "Save Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If
        Catch ex As Exception
            MessageBox.Show("Could not save: " & ex.Message, "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ══════════════════════════════════════════════════════════════════
    '  STUBS
    ' ══════════════════════════════════════════════════════════════════
    Private Sub lblstudentlist_Click(sender As Object, e As EventArgs)
    End Sub

End Class