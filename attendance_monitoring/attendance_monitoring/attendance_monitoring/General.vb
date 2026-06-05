Imports MySql.Data.MySqlClient
Imports System.Data

Module General

    Private _databaseIP As String = "localhost"
    Private Const DATABASE_PORT As Integer = 3306
    Private Const DATABASE_NAME As String = "attendance_monitoring"
    Private Const DATABASE_UID As String = "AMSLOA"
    Private Const DATABASE_PWD As String = "ams2026"

    ' ======================================================
    ' DATABASE IP
    ' ======================================================
    Public Property DatabaseIP As String
        Get
            Return _databaseIP
        End Get
        Set(value As String)
            _databaseIP = value
        End Set
    End Property

    ' ======================================================
    ' LOGGED-IN USER SESSION
    ' ======================================================
    Public LoggedInAdminID As Integer = 0
    Public LoggedInUsername As String = ""
    Public LoggedInPosition As String = ""

    ' ======================================================
    ' CONNECTION TYPE FLAG
    ' True  = localhost (GSM/serial active)
    ' False = remote IP (GSM/serial disabled)
    ' ======================================================
    Public IsLocalConnection As Boolean = True

    ' ======================================================
    ' CONNECTION STRING
    ' ======================================================
    Private Function GetConnectionString() As String
        Return $"Server={_databaseIP};Port={DATABASE_PORT};Database={DATABASE_NAME};Uid={DATABASE_UID};Pwd={DATABASE_PWD};CharSet=utf8mb4;"
    End Function

    ' ======================================================
    ' CONNECTION
    ' ======================================================
    Public Function GetConnection() As MySqlConnection
        Return New MySqlConnection(GetConnectionString())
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
    ' EXECUTE QUERY — INSERT / UPDATE / DELETE
    ' ======================================================
    Public Function ExecuteQuery(sql As String,
                                 Optional params As Dictionary(Of String, Object) = Nothing) As Boolean
        Try
            Using conn As MySqlConnection = GetConnection()
                conn.Open()
                Using cmd As New MySqlCommand(sql, conn)
                    cmd.CommandTimeout = 30
                    If params IsNot Nothing Then
                        For Each kvp In params
                            cmd.Parameters.AddWithValue(kvp.Key,
                                If(kvp.Value Is Nothing, CObj(DBNull.Value), kvp.Value))
                        Next
                    End If
                    cmd.ExecuteNonQuery()
                    Return True
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Query failed: " & ex.Message, "Database Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        End Try
    End Function

    ' ======================================================
    ' FETCH DATA — SELECT → DataTable
    ' ======================================================
    Public Function FetchData(sql As String,
                              Optional params As Dictionary(Of String, Object) = Nothing) As DataTable
        Dim dt As New DataTable()
        Try
            Using conn As MySqlConnection = GetConnection()
                conn.Open()
                Using cmd As New MySqlCommand(sql, conn)
                    cmd.CommandTimeout = 30
                    If params IsNot Nothing Then
                        For Each kvp In params
                            cmd.Parameters.AddWithValue(kvp.Key,
                                If(kvp.Value Is Nothing, CObj(DBNull.Value), kvp.Value))
                        Next
                    End If
                    Using adapter As New MySqlDataAdapter(cmd)
                        adapter.Fill(dt)
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Fetch failed: " & ex.Message, "Database Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        Return dt
    End Function

    ' ======================================================
    ' FETCH SCALAR — COUNT, MAX, single value
    ' ======================================================
    Public Function FetchScalar(sql As String,
                                Optional params As Dictionary(Of String, Object) = Nothing) As Object
        Try
            Using conn As MySqlConnection = GetConnection()
                conn.Open()
                Using cmd As New MySqlCommand(sql, conn)
                    cmd.CommandTimeout = 30
                    If params IsNot Nothing Then
                        For Each kvp In params
                            cmd.Parameters.AddWithValue(kvp.Key,
                                If(kvp.Value Is Nothing, CObj(DBNull.Value), kvp.Value))
                        Next
                    End If
                    Return cmd.ExecuteScalar()
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Scalar fetch failed: " & ex.Message, "Database Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return Nothing
        End Try
    End Function

End Module