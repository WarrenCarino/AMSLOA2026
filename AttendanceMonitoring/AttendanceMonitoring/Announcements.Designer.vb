<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Announcements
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Announcements))
        lblTitle = New Label()
        lblDate = New Label()
        lblDescription = New Label()
        PictureBox5 = New PictureBox()
        CType(PictureBox5, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' lblTitle
        ' 
        lblTitle.BackColor = Color.Transparent
        lblTitle.Font = New Font("Segoe UI", 12F, FontStyle.Bold)
        lblTitle.Location = New Point(41, 9)
        lblTitle.Name = "lblTitle"
        lblTitle.Size = New Size(347, 23)
        lblTitle.TabIndex = 43
        lblTitle.Text = "Welcome Back!"
        lblTitle.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblDate
        ' 
        lblDate.BackColor = Color.Transparent
        lblDate.Font = New Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblDate.ForeColor = Color.FromArgb(CByte(85), CByte(85), CByte(85))
        lblDate.Location = New Point(394, 10)
        lblDate.Name = "lblDate"
        lblDate.Size = New Size(138, 23)
        lblDate.TabIndex = 44
        lblDate.Text = "January 1, 2026"
        lblDate.TextAlign = ContentAlignment.MiddleRight
        ' 
        ' lblDescription
        ' 
        lblDescription.BackColor = Color.Transparent
        lblDescription.Font = New Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblDescription.ForeColor = Color.Transparent
        lblDescription.ImageAlign = ContentAlignment.TopLeft
        lblDescription.Location = New Point(12, 37)
        lblDescription.Name = "lblDescription"
        lblDescription.Size = New Size(520, 61)
        lblDescription.TabIndex = 53
        lblDescription.Text = "Classes resume on January 6, 2026. Please be on time."
        ' 
        ' PictureBox5
        ' 
        PictureBox5.BackColor = Color.White
        PictureBox5.BackgroundImage = CType(resources.GetObject("PictureBox5.BackgroundImage"), Image)
        PictureBox5.BackgroundImageLayout = ImageLayout.Stretch
        PictureBox5.InitialImage = Nothing
        PictureBox5.Location = New Point(12, 9)
        PictureBox5.Name = "PictureBox5"
        PictureBox5.Size = New Size(23, 23)
        PictureBox5.TabIndex = 52
        PictureBox5.TabStop = False
        ' 
        ' Announcements
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        ClientSize = New Size(544, 106)
        Controls.Add(lblDate)
        Controls.Add(lblDescription)
        Controls.Add(PictureBox5)
        Controls.Add(lblTitle)
        FormBorderStyle = FormBorderStyle.None
        Name = "Announcements"
        Text = "Announcements"
        CType(PictureBox5, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents lblTitle As Label
    Friend WithEvents lblDate As Label
    Friend WithEvents lblDescription As Label
    Friend WithEvents PictureBox5 As PictureBox
End Class
