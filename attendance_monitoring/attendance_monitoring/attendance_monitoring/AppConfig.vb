Imports System.IO

''' <summary>
''' Shared application configuration — holds the student picture folder path
''' so both Settings and studentlistform always read from the same source.
''' </summary>
Public Module AppConfig

    Private ReadOnly ConfigFile As String =
        Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "picturepath.config")

    ''' <summary>
    ''' Returns the saved picture folder path from config file.
    ''' Returns "" if not set or folder no longer exists.
    ''' </summary>
    Public Function GetPictureFolder() As String
        Try
            If File.Exists(ConfigFile) Then
                Dim saved As String = File.ReadAllText(ConfigFile).Trim()
                If Directory.Exists(saved) Then Return saved
            End If
        Catch
        End Try
        Return ""
    End Function

    ''' <summary>
    ''' Saves the given folder path to the config file.
    ''' Returns True on success.
    ''' </summary>
    Public Function SavePictureFolder(folderPath As String, ByRef errMsg As String) As Boolean
        errMsg = ""
        Try
            File.WriteAllText(ConfigFile, folderPath)
            Return True
        Catch ex As Exception
            errMsg = ex.Message
            Return False
        End Try
    End Function

    ''' <summary>
    ''' Searches ONLY the configured folder for a photo matching the given LRN.
    ''' Returns the full file path if found, "" otherwise.
    ''' </summary>
    Public Function FindStudentPhoto(lrn As String) As String
        If String.IsNullOrWhiteSpace(lrn) OrElse lrn = "—" Then Return ""
        Dim folder As String = GetPictureFolder()
        If String.IsNullOrWhiteSpace(folder) OrElse Not Directory.Exists(folder) Then Return ""

        Dim extensions() As String = {".png", ".jpg", ".jpeg", ".bmp"}
        For Each ext As String In extensions
            Dim filePath As String = Path.Combine(folder, lrn & ext)
            If File.Exists(filePath) Then Return filePath
        Next
        Return ""
    End Function

    ''' <summary>
    ''' Saves a new image to the configured folder under the student's LRN.
    ''' Deletes any old photo for that LRN first.
    ''' Returns the saved path on success, "" on failure.
    ''' </summary>
    Public Function SaveStudentPhoto(lrn As String, sourcePath As String,
                                     ByRef errMsg As String) As String
        errMsg = ""
        Try
            Dim folder As String = GetPictureFolder()
            If String.IsNullOrWhiteSpace(folder) Then
                errMsg = "No picture folder is configured. Please set it in Settings first."
                Return ""
            End If
            If Not Directory.Exists(folder) Then
                errMsg = "The configured picture folder no longer exists: " & folder
                Return ""
            End If

            ' Delete existing photos for this LRN
            Dim extensions() As String = {".png", ".jpg", ".jpeg", ".bmp"}
            For Each ext As String In extensions
                Dim old As String = Path.Combine(folder, lrn & ext)
                If File.Exists(old) Then
                    Try : File.Delete(old) : Catch : End Try
                End If
            Next

            Dim destExt As String = Path.GetExtension(sourcePath).ToLower()
            If destExt = "" Then destExt = ".jpg"
            Dim destPath As String = Path.Combine(folder, lrn & destExt)
            File.Copy(sourcePath, destPath, True)
            Return destPath
        Catch ex As Exception
            errMsg = ex.Message
            Return ""
        End Try
    End Function

End Module