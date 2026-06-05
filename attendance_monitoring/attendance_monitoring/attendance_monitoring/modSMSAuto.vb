Imports MySql.Data.MySqlClient
Imports System.Text

Module modSMSAuto

    Private _isSending As Boolean = False

    Private Class PendingSMS
        Public Property AttendanceID As Integer
        Public Property LRN As String
        Public Property StudentName As String
        Public Property GuardianNumber As String
        Public Property MsgType As String
    End Class

    Private Function GetCurrentStatus(attendanceID As Integer) As Integer
        Try
            Using conn As MySqlConnection = General.GetConnection()
                conn.Open()
                Using cmd As New MySqlCommand(
                    "SELECT STATUS FROM attendance_table WHERE ATTENDANCE_ID = @id LIMIT 1", conn)
                    cmd.Parameters.AddWithValue("@id", attendanceID)
                    Dim result As Object = cmd.ExecuteScalar()
                    If result IsNot Nothing AndAlso Not IsDBNull(result) Then
                        Return Convert.ToInt32(result)
                    End If
                End Using
            End Using
        Catch
        End Try
        Return -1
    End Function

    ' ════════════════════════════════════════════════════════════════
    '  PROCESS AUTO SEND — Time-In SMS (STATUS = 0)
    '  Only sends if:
    '    • STATUS = 0 (not yet sent)
    '    • TIME_IN IS NOT NULL
    '    • TIME_OUT IS NULL  (student has NOT yet timed out)
    '      — prevents sending Time-In SMS after student already left
    ' ════════════════════════════════════════════════════════════════
    Public Sub ProcessAutoSend(
            logCallback As Action(Of String),
            buildMsgCallback As Func(Of Integer, String, String, String),
            sendCallback As Action(Of Integer, String, String, String, String),
            timeInOnlyMode As Boolean,
            timeInOutMode As Boolean,
            gradeFilter As List(Of Integer),
            autoSendTimer As System.Windows.Forms.Timer)

        If _isSending Then
            logCallback("AUTO TIME-IN: Still processing previous batch — skipped this tick.")
            Return
        End If

        If gradeFilter Is Nothing OrElse gradeFilter.Count = 0 Then
            logCallback("AUTO TIME-IN: No grade levels selected — skipping.")
            Return
        End If

        If Not timeInOnlyMode AndAlso Not timeInOutMode Then
            logCallback("AUTO TIME-IN: No SMS mode active — skipping.")
            Return
        End If

        Dim gradeIn As String = String.Join(",", gradeFilter)
        Dim pendingRows As New List(Of PendingSMS)

        Try
            ' Always require TIME_OUT IS NULL for Time-In SMS
            ' (student must still be present / not yet timed-out)
            Dim sql As String =
                "SELECT a.ATTENDANCE_ID, a.LRN, s.STUDENT_NAME, s.GUARDIAN_NUMBER, " &
                "       'TIMEIN' AS MSG_TYPE " &
                "FROM attendance_table a " &
                "INNER JOIN student_table s ON a.LRN = s.LRN " &
                "INNER JOIN subscription_table sub " &
                "        ON a.LRN = sub.LRN " &
                "       AND sub.SUBSCRIPTION_START  <= CURDATE() " &
                "       AND sub.SUBSCRIPTION_EXPIRY >= CURDATE() " &
                "       AND sub.SUBSCRIPTION_PLAN  <> 'No Subscription' " &
                "WHERE a.ATTENDANCE_DATE = CURDATE() " &
                "  AND a.STATUS          = 0 " &
                "  AND a.TIME_IN         IS NOT NULL " &
                "  AND a.TIME_OUT        IS NULL " &
                "  AND s.GUARDIAN_NUMBER IS NOT NULL " &
                "  AND s.GUARDIAN_NUMBER <> '' " &
                "  AND s.YEAR_LEVEL IN (" & gradeIn & ")"

            Using conn As MySqlConnection = General.GetConnection()
                conn.Open()
                Using cmd As New MySqlCommand(sql, conn)
                    Using dr As MySqlDataReader = cmd.ExecuteReader()
                        While dr.Read()
                            pendingRows.Add(New PendingSMS With {
                                .AttendanceID = Convert.ToInt32(dr("ATTENDANCE_ID")),
                                .LRN = dr("LRN").ToString(),
                                .StudentName = dr("STUDENT_NAME").ToString(),
                                .GuardianNumber = dr("GUARDIAN_NUMBER").ToString().Trim(),
                                .MsgType = dr("MSG_TYPE").ToString()
                            })
                        End While
                    End Using
                End Using
            End Using

            logCallback("AUTO TIME-IN: Found " & pendingRows.Count & " pending record(s) (STATUS=0, no TIME_OUT yet).")

        Catch ex As Exception
            logCallback("AUTO TIME-IN query error: " & ex.Message)
            Return
        End Try

        If pendingRows.Count = 0 Then Return

        _isSending = True
        autoSendTimer.Stop()
        logCallback("AUTO TIME-IN: Timer paused during send batch.")

        Task.Run(Sub()
                     Try
                         For i As Integer = 0 To pendingRows.Count - 1
                             Dim row As PendingSMS = pendingRows(i)
                             Try
                                 Dim currentStatus As Integer = GetCurrentStatus(row.AttendanceID)
                                 If currentStatus <> 0 Then
                                     logCallback("AUTO TIME-IN: Skipping ID " & row.AttendanceID &
                                                 " (" & row.StudentName & ") — STATUS already " &
                                                 currentStatus & ".")
                                     Continue For
                                 End If

                                 Dim message As String = buildMsgCallback(
                                     row.AttendanceID, row.StudentName, row.MsgType)

                                 logCallback("AUTO: Sending TIMEIN SMS → guardian of " &
                                             row.StudentName & " (" & row.GuardianNumber & ")")

                                 sendCallback(row.AttendanceID, row.GuardianNumber,
                                              message, row.StudentName, row.MsgType)

                             Catch ex As Exception
                                 logCallback("AUTO: Error processing " &
                                             row.StudentName & " — " & ex.Message)
                             End Try

                             If i < pendingRows.Count - 1 Then
                                 Threading.Thread.Sleep(20000)
                             End If
                         Next

                     Finally
                         _isSending = False
                         logCallback("AUTO TIME-IN: Batch complete. Restarting timer...")
                         System.Windows.Forms.Application.OpenForms(0).Invoke(
                             Sub() autoSendTimer.Start())
                         logCallback("AUTO TIME-IN: Timer resumed.")
                     End Try
                 End Sub)

    End Sub

    ' ════════════════════════════════════════════════════════════════
    '  PROMOTE TIMED-OUT RECORDS — STATUS 1 → 2
    '
    '  Conditions to promote:
    '    • STATUS = 1  (Time-In SMS already sent)
    '    • TIME_OUT IS NOT NULL  (student has actually timed out)
    '
    '  This means a student must FIRST have their Time-In SMS sent
    '  (STATUS=1) AND must have a recorded TIME_OUT before the
    '  record is promoted to STATUS=2 (ready for Time-Out SMS).
    ' ════════════════════════════════════════════════════════════════
    Public Sub PromoteTimedOutRecords(
            logCallback As Action(Of String),
            gradeFilter As List(Of Integer))

        If gradeFilter Is Nothing OrElse gradeFilter.Count = 0 Then
            logCallback("AUTO PROMOTE: No grade levels selected — skipping.")
            Return
        End If

        Dim gradeIn As String = String.Join(",", gradeFilter)

        Try
            Dim sql As String =
                "UPDATE attendance_table a " &
                "INNER JOIN student_table s ON a.LRN = s.LRN " &
                "SET a.STATUS = 2 " &
                "WHERE a.ATTENDANCE_DATE = CURDATE() " &
                "  AND a.STATUS          = 1 " &
                "  AND a.TIME_OUT        IS NOT NULL " &
                "  AND s.YEAR_LEVEL IN (" & gradeIn & ")"

            Using conn As MySqlConnection = General.GetConnection()
                conn.Open()
                Using cmd As New MySqlCommand(sql, conn)
                    Dim rowsAffected As Integer = cmd.ExecuteNonQuery()
                    If rowsAffected > 0 Then
                        logCallback("AUTO PROMOTE: " & rowsAffected &
                                    " record(s) promoted STATUS 1 → 2 (TIME_OUT recorded).")
                    Else
                        logCallback("AUTO PROMOTE: No records ready for promotion yet (needs STATUS=1 AND TIME_OUT).")
                    End If
                End Using
            End Using

        Catch ex As Exception
            logCallback("AUTO PROMOTE error: " & ex.Message)
        End Try

    End Sub

    ' ════════════════════════════════════════════════════════════════
    '  PROCESS AUTO SEND TIME-OUT — Time-Out SMS (STATUS = 2)
    '
    '  Only picks up records where:
    '    • STATUS = 2  (promoted after TIME_OUT was recorded)
    '    • TIME_OUT IS NOT NULL  (double-check — should always be true at STATUS=2)
    '
    '  This guarantees we never send a Time-Out SMS unless the
    '  student has an actual TIME_OUT value in the database.
    ' ════════════════════════════════════════════════════════════════
    Public Sub ProcessAutoSendTimeOut(
            logCallback As Action(Of String),
            buildMsgCallback As Func(Of Integer, String, String, String),
            sendCallback As Action(Of Integer, String, String, String, String),
            gradeFilter As List(Of Integer),
            autoSendTimer As System.Windows.Forms.Timer)

        If _isSending Then
            logCallback("AUTO TIME-OUT: Still processing previous batch — skipped this tick.")
            Return
        End If

        If gradeFilter Is Nothing OrElse gradeFilter.Count = 0 Then
            logCallback("AUTO TIME-OUT: No grade levels selected — skipping.")
            Return
        End If

        Dim gradeIn As String = String.Join(",", gradeFilter)
        Dim pendingRows As New List(Of PendingSMS)

        Try
            Dim sql As String =
                "SELECT a.ATTENDANCE_ID, a.LRN, s.STUDENT_NAME, s.GUARDIAN_NUMBER, " &
                "       'TIMEOUT' AS MSG_TYPE " &
                "FROM attendance_table a " &
                "INNER JOIN student_table s ON a.LRN = s.LRN " &
                "INNER JOIN subscription_table sub " &
                "        ON a.LRN = sub.LRN " &
                "       AND sub.SUBSCRIPTION_START  <= CURDATE() " &
                "       AND sub.SUBSCRIPTION_EXPIRY >= CURDATE() " &
                "       AND sub.SUBSCRIPTION_PLAN  <> 'No Subscription' " &
                "WHERE a.ATTENDANCE_DATE = CURDATE() " &
                "  AND a.STATUS          = 2 " &
                "  AND a.TIME_OUT        IS NOT NULL " &
                "  AND s.GUARDIAN_NUMBER IS NOT NULL " &
                "  AND s.GUARDIAN_NUMBER <> '' " &
                "  AND s.YEAR_LEVEL IN (" & gradeIn & ")"

            Using conn As MySqlConnection = General.GetConnection()
                conn.Open()
                Using cmd As New MySqlCommand(sql, conn)
                    Using dr As MySqlDataReader = cmd.ExecuteReader()
                        While dr.Read()
                            pendingRows.Add(New PendingSMS With {
                                .AttendanceID = Convert.ToInt32(dr("ATTENDANCE_ID")),
                                .LRN = dr("LRN").ToString(),
                                .StudentName = dr("STUDENT_NAME").ToString(),
                                .GuardianNumber = dr("GUARDIAN_NUMBER").ToString().Trim(),
                                .MsgType = dr("MSG_TYPE").ToString()
                            })
                        End While
                    End Using
                End Using
            End Using

            logCallback("AUTO TIME-OUT: Found " & pendingRows.Count &
                        " pending record(s) (STATUS=2, TIME_OUT confirmed).")

        Catch ex As Exception
            logCallback("AUTO TIME-OUT query error: " & ex.Message)
            Return
        End Try

        If pendingRows.Count = 0 Then Return

        _isSending = True
        autoSendTimer.Stop()
        logCallback("AUTO TIME-OUT: Timer paused during send batch.")

        Task.Run(Sub()
                     Try
                         For i As Integer = 0 To pendingRows.Count - 1
                             Dim row As PendingSMS = pendingRows(i)
                             Try
                                 Dim currentStatus As Integer = GetCurrentStatus(row.AttendanceID)
                                 If currentStatus <> 2 Then
                                     logCallback("AUTO TIME-OUT: Skipping ID " & row.AttendanceID &
                                                 " (" & row.StudentName & ") — STATUS already " &
                                                 currentStatus &
                                                 If(currentStatus = 3, " (already sent).", "."))
                                     Continue For
                                 End If

                                 Dim message As String = buildMsgCallback(
                                     row.AttendanceID, row.StudentName, row.MsgType)

                                 logCallback("AUTO: Sending TIMEOUT SMS → guardian of " &
                                             row.StudentName & " (" & row.GuardianNumber & ")")

                                 sendCallback(row.AttendanceID, row.GuardianNumber,
                                              message, row.StudentName, row.MsgType)

                             Catch ex As Exception
                                 logCallback("AUTO: TimeOut error processing " &
                                             row.StudentName & " — " & ex.Message)
                             End Try

                             If i < pendingRows.Count - 1 Then
                                 Threading.Thread.Sleep(20000)
                             End If
                         Next

                     Finally
                         _isSending = False
                         logCallback("AUTO TIME-OUT: Batch complete. Restarting timer...")
                         System.Windows.Forms.Application.OpenForms(0).Invoke(
                             Sub() autoSendTimer.Start())
                         logCallback("AUTO TIME-OUT: Timer resumed.")
                     End Try
                 End Sub)

    End Sub

End Module