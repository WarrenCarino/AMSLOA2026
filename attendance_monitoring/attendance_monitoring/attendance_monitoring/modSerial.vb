Imports System.IO.Ports
Imports System.Text

Module modSerial

    Public WithEvents SerialPort1 As New SerialPort()
    Public Event DataReceived(data As String)

    Private _responseBuffer As New StringBuilder()

    Public Sub OpenSerial(portName As String)
        If SerialPort1.IsOpen Then SerialPort1.Close()
        SerialPort1.BaudRate = 9600
        SerialPort1.Parity = Parity.None
        SerialPort1.DataBits = 8
        SerialPort1.StopBits = StopBits.One
        SerialPort1.NewLine = vbLf
        SerialPort1.ReadTimeout = 3000

        Dim tryPorts As New List(Of String) From {portName, "COM3", "COM4", "COM5", "COM6"}
        Dim available As String() = SerialPort.GetPortNames()

        For Each p As String In tryPorts
            If available.Contains(p) Then
                SerialPort1.PortName = p
                Try
                    SerialPort1.Open()
                    Return
                Catch ex As Exception
                    ' Try next port
                End Try
            End If
        Next

        MessageBox.Show("Could not open any GSM COM port (tried: " &
                        String.Join(", ", tryPorts.Distinct()) & ").")
    End Sub

    Public Function SendSMS(phone As String, message As String,
                            ByRef rawResponse As String) As Boolean
        rawResponse = ""

        If Not SerialPort1.IsOpen Then
            rawResponse = "PORT_NOT_OPEN"
            Return False
        End If

        Dim normalised As String = NormalisePhone(phone)

        Try
            ' Clear buffer before sending
            SerialPort1.DiscardInBuffer()
            _responseBuffer.Clear()

            Dim command As String = "SMS:" & normalised & "|" & message & vbLf
            SerialPort1.Write(command)

            ' Poll buffer until Arduino responds or timeout (20 seconds)
            Dim startTime As DateTime = DateTime.Now
            Do While (DateTime.Now - startTime).TotalMilliseconds < 20000
                Threading.Thread.Sleep(200)

                Dim current As String = _responseBuffer.ToString().ToUpper()

                ' ── SUCCESS: +CMGS, SMS_OK, SG: (Arduino confirmation), or plain OK ──
                If current.Contains("+CMGS") OrElse
                   current.Contains("SMS_OK") OrElse
                   current.Contains("SG:") OrElse
                   current.Contains("OK") Then
                    rawResponse = _responseBuffer.ToString().Trim()
                    Return True
                End If

                ' ── FAILURE ──
                If current.Contains("ERROR") OrElse
                   current.Contains("SMS_FAIL") OrElse
                   current.Contains("FAIL") Then
                    rawResponse = _responseBuffer.ToString().Trim()
                    Return False
                End If
            Loop

            ' Timeout
            rawResponse = If(_responseBuffer.Length > 0,
                             "TIMEOUT: " & _responseBuffer.ToString().Trim(),
                             "TIMEOUT: No response from Arduino")
            Return False

        Catch ex As Exception
            rawResponse = "ERROR: " & ex.Message
            Return False
        End Try
    End Function

    Private Function NormalisePhone(phone As String) As String
        phone = phone.Trim().Replace(" ", "")
        If phone.StartsWith("+63") Then Return phone
        If phone.StartsWith("63") Then Return "+" & phone
        If phone.StartsWith("0") Then Return "+63" & phone.Substring(1)
        Return "+63" & phone
    End Function

    ' Feeds the buffer AND raises event for Form1 log
    Private Sub SerialPort1_DataReceived(sender As Object,
                                          e As SerialDataReceivedEventArgs) _
                                          Handles SerialPort1.DataReceived
        Try
            Dim data As String = SerialPort1.ReadExisting()
            If Not String.IsNullOrEmpty(data) Then
                _responseBuffer.Append(data)
            End If
            RaiseEvent DataReceived(data)
        Catch ex As Exception
            ' Ignore read errors
        End Try
    End Sub

End Module