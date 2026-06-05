Public Class InvalidID

    Private Const BASE_WIDTH As Integer = 235
    Private Const BASE_HEIGHT As Integer = 39

    Private Sub InvalidID_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.DoubleBuffered = True
        ApplyResponsiveLayout()
    End Sub

    Private Sub InvalidID_Resize(sender As Object, e As EventArgs) Handles MyBase.Resize
        ApplyResponsiveLayout()
    End Sub

    Private Sub ApplyResponsiveLayout()
        Dim W As Integer = Me.ClientSize.Width
        Dim H As Integer = Me.ClientSize.Height
        If W < 10 OrElse H < 10 Then Return

        Dim scaleX As Double = W / BASE_WIDTH
        Dim scaleY As Double = H / BASE_HEIGHT
        Dim fontScale As Double = Math.Max(0.4, Math.Min(Math.Min(scaleX, scaleY), 2.0))

        Dim sx As Func(Of Integer, Integer) = Function(v) Math.Max(1, CInt(v * scaleX))
        Dim sy As Func(Of Integer, Integer) = Function(v) Math.Max(1, CInt(v * scaleY))
        Dim fs As Func(Of Single, Single) = Function(v) Math.Max(6.0F, CSng(v * fontScale))

        ' PictureBox1 — icon, Designer: Location(65,7) Size(25,25)
        PictureBox1.SetBounds(sx(65), sy(7), sx(25), sy(25))

        ' Label9 — title, Designer: Location(92,4) Size(74,30)
        Label9.Font = New Font(Label9.Font.FontFamily, fs(11.0F), FontStyle.Bold)
        Label9.SetBounds(sx(92), sy(4), sx(74), sy(30))
    End Sub

End Class