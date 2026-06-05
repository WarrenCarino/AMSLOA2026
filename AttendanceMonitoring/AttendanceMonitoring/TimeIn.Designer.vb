<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class TimeIn
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(TimeIn))
        PictureBox1 = New PictureBox()
        Label9 = New Label()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' PictureBox1
        ' 
        PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), Image)
        PictureBox1.Location = New Point(56, 4)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(25, 25)
        PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox1.TabIndex = 55
        PictureBox1.TabStop = False
        ' 
        ' Label9
        ' 
        Label9.BackColor = Color.Transparent
        Label9.Font = New Font("Segoe UI", 11.0F, FontStyle.Bold)
        Label9.ForeColor = Color.White
        Label9.Location = New Point(79, 1)
        Label9.Name = "Label9"
        Label9.Size = New Size(95, 30)
        Label9.TabIndex = 54
        Label9.Text = "TIMED IN"
        Label9.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' TimeIn
        ' 
        AutoScaleDimensions = New SizeF(84.0F, 161.0F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(26), CByte(122), CByte(69))
        ClientSize = New Size(235, 33)
        Controls.Add(PictureBox1)
        Controls.Add(Label9)
        Font = New Font("Microsoft Sans Serif", 107.0F)
        ForeColor = Color.FromArgb(CByte(26), CByte(122), CByte(69))
        FormBorderStyle = FormBorderStyle.None
        Margin = New Padding(36, 32, 36, 32)
        Name = "TimeIn"
        Text = "TimeIn"
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents Label9 As Label
End Class
