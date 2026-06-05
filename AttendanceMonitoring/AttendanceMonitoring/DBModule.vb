Imports MySql.Data.MySqlClient
Imports System.Data

Module DBModule

    Private Const CONNECTION_STRING As String =
        "Server=localhost;Port=3306;Database=attendance_monitoring;Uid=root;Pwd=;CharSet=utf8mb4;"
    '"Server=192.168.1.81;Port=3306;Database=attendance_monitoring;Uid=AMSLOA;Pwd=ams2026;CharSet=utf8mb4;"


    ' ======================================================
    ' CONNECTION
    ' ======================================================
    Public Function GetConnection() As MySqlConnection
        Return New MySqlConnection(CONNECTION_STRING)
    End Function

    Public Function TestConnection() As Boolean
        Try
            Using conn As MySqlConnection = GetConnection()
                conn.Open()
                Return True
            End Using
        Catch ex As Exception
            MessageBox.Show("Connection failed: " & ex.Message, "Database Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        End Try
    End Function

    ' ======================================================
    ' GET STUDENT INFO BY LRN
    ' Returns STUDENT_NAME, YEAR_LEVEL, STRAND from student_table
    ' ======================================================
    Public Function GetStudentByLRN(lrn As String) As DataTable
        Dim dt As New DataTable()
        Try
            Using conn As MySqlConnection = GetConnection()
                conn.Open()
                Dim query As String =
                        "SELECT STUDENT_ID, LRN, STUDENT_NAME, YEAR_LEVEL, STRAND, " &
                        "SCHOOL_YEAR, ADDRESS, GENDER, GUARDIAN_NAME, GUARDIAN_NUMBER " &
                        "FROM student_table WHERE LRN = @lrn"
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@lrn", lrn.Trim())
                    Using adapter As New MySqlDataAdapter(cmd)
                        adapter.Fill(dt)
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error fetching student: " & ex.Message, "Database Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        Return dt
    End Function

    ' ======================================================
    ' GET TODAY'S ATTENDANCE RECORD FOR A STUDENT
    ' ======================================================
    Public Function GetTodayAttendance(lrn As String) As DataTable
        Dim dt As New DataTable()
        Try
            Using conn As MySqlConnection = GetConnection()
                conn.Open()
                Dim query As String =
                        "SELECT * FROM attendance_table " &
                        "WHERE LRN = @lrn " &
                        "AND ATTENDANCE_DATE = CURDATE()"
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@lrn", lrn.Trim())
                    Using adapter As New MySqlDataAdapter(cmd)
                        adapter.Fill(dt)
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error fetching attendance: " & ex.Message, "Database Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        Return dt
    End Function

    ' ======================================================
    ' CHECK IF STUDENT ALREADY HAS TIME IN TODAY
    ' Handles both NULL and 00:00:00 edge cases
    ' ======================================================
    Public Function HasTimedInToday(lrn As String) As Boolean
        Try
            Using conn As MySqlConnection = GetConnection()
                conn.Open()
                Dim query As String =
                        "SELECT COUNT(*) FROM attendance_table " &
                        "WHERE LRN = @lrn " &
                        "AND ATTENDANCE_DATE = CURDATE() " &
                        "AND TIME_IN IS NOT NULL " &
                        "AND TIME_IN != '00:00:00'"
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@lrn", lrn.Trim())
                    Dim count As Integer = Convert.ToInt32(cmd.ExecuteScalar())
                    Return count > 0
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error checking time in: " & ex.Message, "Database Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        End Try
    End Function

    ' ======================================================
    ' CHECK IF STUDENT ALREADY HAS TIME OUT TODAY
    ' Handles both NULL and 00:00:00 edge cases
    ' ======================================================
    Public Function HasTimedOutToday(lrn As String) As Boolean
        Try
            Using conn As MySqlConnection = GetConnection()
                conn.Open()
                Dim query As String =
                        "SELECT COUNT(*) FROM attendance_table " &
                        "WHERE LRN = @lrn " &
                        "AND ATTENDANCE_DATE = CURDATE() " &
                        "AND TIME_OUT IS NOT NULL " &
                        "AND TIME_OUT != '00:00:00'"
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@lrn", lrn.Trim())
                    Dim count As Integer = Convert.ToInt32(cmd.ExecuteScalar())
                    Return count > 0
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error checking time out: " & ex.Message, "Database Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        End Try
    End Function

    ' ======================================================
    ' RECORD TIME IN
    ' Only inserts if no valid time in exists today
    ' ======================================================
    Public Function RecordTimeIn(lrn As String) As Boolean
        Try
            If HasTimedInToday(lrn.Trim()) Then
                Return False
            End If

            Using conn As MySqlConnection = GetConnection()
                conn.Open()
                Dim query As String =
                        "INSERT INTO attendance_table " &
                        "(LRN, TIME_IN, ATTENDANCE_DATE) " &
                        "VALUES (@lrn, TIME(NOW()), CURDATE())"
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@lrn", lrn.Trim())
                    cmd.ExecuteNonQuery()
                End Using
            End Using
            Return True
        Catch ex As Exception
            MessageBox.Show("Error recording time in: " & ex.Message, "Database Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        End Try
    End Function

    ' ======================================================
    ' RECORD TIME OUT
    ' Updates where TIME_OUT is NULL or 00:00:00
    ' ======================================================
    Public Function RecordTimeOut(lrn As String) As Boolean
        Try
            If Not HasTimedInToday(lrn.Trim()) Then
                Return False
            End If

            If HasTimedOutToday(lrn.Trim()) Then
                Return False
            End If

            Using conn As MySqlConnection = GetConnection()
                conn.Open()
                Dim query As String =
                        "UPDATE attendance_table " &
                        "SET TIME_OUT = TIME(NOW()) " &
                        "WHERE LRN = @lrn " &
                        "AND ATTENDANCE_DATE = CURDATE() " &
                        "AND (TIME_OUT IS NULL OR TIME_OUT = '00:00:00')"
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@lrn", lrn.Trim())
                    Dim rows As Integer = cmd.ExecuteNonQuery()
                    Return rows > 0
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error recording time out: " & ex.Message, "Database Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        End Try
    End Function

    ' ======================================================
    ' GET ALL ACTIVE ANNOUNCEMENTS
    ' ======================================================
    Public Function GetAnnouncements() As DataTable
        Dim dt As New DataTable()
        Try
            Using conn As MySqlConnection = GetConnection()
                conn.Open()
                Dim query As String =
                        "SELECT TITLE, DESCRIPTION, ANNOUNCEMENT_DATE " &
                        "FROM announcement_table " &
                        "WHERE STATUS = 'Active' " &
                        "ORDER BY ANNOUNCEMENT_DATE DESC"
                Using cmd As New MySqlCommand(query, conn)
                    Using adapter As New MySqlDataAdapter(cmd)
                        adapter.Fill(dt)
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error fetching announcements: " & ex.Message, "Database Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        Return dt
    End Function

    ' ======================================================
    ' GET RECENT ATTENDANCE LOGS
    ' ======================================================
    Public Function GetRecentAttendanceLogs(count As Integer) As DataTable
        Dim dt As New DataTable()
        Try
            Using conn As MySqlConnection = GetConnection()
                conn.Open()
                Dim query As String =
                        "SELECT a.LRN, s.STUDENT_NAME, s.YEAR_LEVEL, s.STRAND, " &
                        "a.TIME_IN, a.TIME_OUT " &
                        "FROM attendance_table a " &
                        "INNER JOIN student_table s ON a.LRN = s.LRN " &
                        "WHERE a.ATTENDANCE_DATE = CURDATE() " &
                        "ORDER BY a.TIME_IN DESC " &
                        "LIMIT @count"
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@count", count)
                    Using adapter As New MySqlDataAdapter(cmd)
                        adapter.Fill(dt)
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error fetching recent logs: " & ex.Message, "Database Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        Return dt
    End Function

    ' ======================================================
    ' GET STUDENT TIME IN
    ' Returns the exact TIME_IN as a full DateTime for today.
    ' ======================================================
    Public Function GetStudentTimeIn(lrn As String) As DateTime
        Try
            Using conn As MySqlConnection = GetConnection()
                conn.Open()
                ' Fetch TIME_IN as a raw TimeSpan, then combine with today's date
                Dim query As String =
                        "SELECT TIME_IN " &
                        "FROM attendance_table " &
                        "WHERE LRN = @lrn " &
                        "AND ATTENDANCE_DATE = CURDATE() " &
                        "AND TIME_IN IS NOT NULL " &
                        "AND TIME_IN != '00:00:00' " &
                        "LIMIT 1"
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@lrn", lrn.Trim())
                    Dim result As Object = cmd.ExecuteScalar()
                    If result IsNot Nothing AndAlso Not IsDBNull(result) Then
                        ' MySql.Data returns TIME columns as TimeSpan
                        If TypeOf result Is TimeSpan Then
                            Return DateTime.Today.Add(CType(result, TimeSpan))
                        End If
                        ' Fallback: try direct DateTime conversion
                        Return DateTime.Today.Add(Convert.ToDateTime(result).TimeOfDay)
                    End If
                End Using
            End Using
        Catch ex As Exception
            ' Silently continue
        End Try
        Return DateTime.MinValue
    End Function

    ' ======================================================
    ' GET STUDENT TIME OUT
    ' Returns the exact TIME_OUT as a full DateTime for today.
    ' ======================================================
    Public Function GetStudentTimeOut(lrn As String) As DateTime
        Try
            Using conn As MySqlConnection = GetConnection()
                conn.Open()
                ' Fetch TIME_OUT as a raw TimeSpan, then combine with today's date
                Dim query As String =
                        "SELECT TIME_OUT " &
                        "FROM attendance_table " &
                        "WHERE LRN = @lrn " &
                        "AND ATTENDANCE_DATE = CURDATE() " &
                        "AND TIME_OUT IS NOT NULL " &
                        "AND TIME_OUT != '00:00:00' " &
                        "LIMIT 1"
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@lrn", lrn.Trim())
                    Dim result As Object = cmd.ExecuteScalar()
                    If result IsNot Nothing AndAlso Not IsDBNull(result) Then
                        ' MySql.Data returns TIME columns as TimeSpan
                        If TypeOf result Is TimeSpan Then
                            Return DateTime.Today.Add(CType(result, TimeSpan))
                        End If
                        ' Fallback: try direct DateTime conversion
                        Return DateTime.Today.Add(Convert.ToDateTime(result).TimeOfDay)
                    End If
                End Using
            End Using
        Catch ex As Exception
            ' Silently continue
        End Try
        Return DateTime.MinValue
    End Function

    ' ======================================================
    ' GET PENDING TIME OUT STUDENTS
    ' Returns all students who timed in today but have no
    ' TIME_OUT yet. Used by the AUTO background timer.
    ' ======================================================
    Public Function GetPendingTimeOutStudents() As DataTable
        Dim dt As New DataTable()
        Try
            Using conn As MySqlConnection = GetConnection()
                conn.Open()
                Dim query As String =
                        "SELECT LRN, TIME_IN " &
                        "FROM attendance_table " &
                        "WHERE ATTENDANCE_DATE = CURDATE() " &
                        "AND TIME_IN IS NOT NULL " &
                        "AND TIME_IN != '00:00:00' " &
                        "AND (TIME_OUT IS NULL OR TIME_OUT = '00:00:00')"
                Using cmd As New MySqlCommand(query, conn)
                    Using adapter As New MySqlDataAdapter(cmd)
                        adapter.Fill(dt)
                    End Using
                End Using
            End Using
        Catch ex As Exception
            ' Silently continue
        End Try
        Return dt
    End Function

    ' ======================================================
    ' GET ATTENDANCE MODE FROM SETTINGS TABLE
    ' ======================================================
    Public Function GetAttendanceMode() As String
        Try
            Using conn As MySqlConnection = GetConnection()
                conn.Open()
                Dim query As String =
                        "SELECT FILE_PATH FROM settings_table " &
                        "WHERE SETTING_KEY = 'attendance_mode' " &
                        "LIMIT 1"
                Using cmd As New MySqlCommand(query, conn)
                    Dim result As Object = cmd.ExecuteScalar()
                    If result IsNot Nothing AndAlso Not IsDBNull(result) Then
                        Dim mode As String = result.ToString().Trim().ToUpper()
                        If mode = "TIMEIN" OrElse mode = "TIMEOUT" OrElse mode = "AUTO" Then
                            Return mode
                        End If
                    End If
                End Using
            End Using
        Catch ex As Exception
            ' Silently fail — keep current mode
        End Try
        Return "TIMEIN" ' Safe default
    End Function

    ' ======================================================
    ' GET STUDENT PICTURE FOLDER FROM SETTINGS TABLE
    ' ======================================================
    Public Function GetStudentPicFolder() As String
        Try
            Using conn As MySqlConnection = GetConnection()
                conn.Open()
                Dim query As String =
                        "SELECT FILE_PATH FROM settings_table " &
                        "WHERE SETTING_KEY = 'student_picfolder' " &
                        "LIMIT 1"
                Using cmd As New MySqlCommand(query, conn)
                    Dim result As Object = cmd.ExecuteScalar()
                    If result IsNot Nothing AndAlso Not IsDBNull(result) Then
                        Dim path As String = result.ToString().Trim()
                        If Not String.IsNullOrEmpty(path) Then
                            Return path
                        End If
                    End If
                End Using
            End Using
        Catch ex As Exception
            ' Silently fail — caller will use fallback
        End Try
        Return ""
    End Function

End Module