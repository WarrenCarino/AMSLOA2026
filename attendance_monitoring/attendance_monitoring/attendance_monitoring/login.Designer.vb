<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class login
    Inherits System.Windows.Forms.Form

    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(login))
        BigTextBox1 = New ReaLTaiizor.Controls.BigTextBox()
        BigTextBox2 = New ReaLTaiizor.Controls.BigTextBox()
        btnlogin = New ReaLTaiizor.Controls.Button()
        SuspendLayout()
        ' 
        ' BigTextBox1
        ' 
        BigTextBox1.BackColor = Color.Transparent
        BigTextBox1.Font = New Font("Tahoma", 11F)
        BigTextBox1.ForeColor = Color.DimGray
        BigTextBox1.Image = Nothing
        BigTextBox1.Location = New Point(518, 211)
        BigTextBox1.MaxLength = 32767
        BigTextBox1.Multiline = False
        BigTextBox1.Name = "BigTextBox1"
        BigTextBox1.ReadOnly = False
        BigTextBox1.Size = New Size(315, 41)
        BigTextBox1.TabIndex = 1
        BigTextBox1.TextAlignment = HorizontalAlignment.Left
        BigTextBox1.UseSystemPasswordChar = False
        ' 
        ' BigTextBox2
        ' 
        BigTextBox2.BackColor = Color.Transparent
        BigTextBox2.Font = New Font("Tahoma", 11F)
        BigTextBox2.ForeColor = Color.DimGray
        BigTextBox2.Image = Nothing
        BigTextBox2.Location = New Point(518, 311)
        BigTextBox2.MaxLength = 32767
        BigTextBox2.Multiline = False
        BigTextBox2.Name = "BigTextBox2"
        BigTextBox2.ReadOnly = False
        BigTextBox2.Size = New Size(315, 41)
        BigTextBox2.TabIndex = 2
        BigTextBox2.TextAlignment = HorizontalAlignment.Left
        BigTextBox2.UseSystemPasswordChar = True
        ' 
        ' btnlogin
        ' 
        btnlogin.BackColor = Color.Transparent
        btnlogin.BackgroundImageLayout = ImageLayout.None
        btnlogin.BorderColor = Color.White
        btnlogin.EnteredBorderColor = Color.White
        btnlogin.EnteredColor = Color.FromArgb(CByte(244), CByte(194), CByte(26))
        btnlogin.Font = New Font("Century Gothic", 11F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnlogin.Image = Nothing
        btnlogin.ImageAlign = ContentAlignment.MiddleLeft
        btnlogin.InactiveColor = Color.FromArgb(CByte(0), CByte(123), CByte(255))
        btnlogin.Location = New Point(596, 395)
        btnlogin.Name = "btnlogin"
        btnlogin.PressedBorderColor = Color.White
        btnlogin.PressedColor = Color.Blue
        btnlogin.Size = New Size(158, 37)
        btnlogin.TabIndex = 3
        btnlogin.Text = "Login"
        btnlogin.TextAlignment = StringAlignment.Center
        ' 
        ' login
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackgroundImage = CType(resources.GetObject("$this.BackgroundImage"), Image)
        BackgroundImageLayout = ImageLayout.Stretch
        ClientSize = New Size(900, 527)
        Controls.Add(btnlogin)
        Controls.Add(BigTextBox2)
        Controls.Add(BigTextBox1)
        DoubleBuffered = True
        MinimumSize = New Size(898, 527)
        Name = "login"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Login"
        ResumeLayout(False)
    End Sub

    Friend WithEvents BigTextBox1 As ReaLTaiizor.Controls.BigTextBox
    Friend WithEvents BigTextBox2 As ReaLTaiizor.Controls.BigTextBox
    Friend WithEvents btnlogin As ReaLTaiizor.Controls.Button

End Class