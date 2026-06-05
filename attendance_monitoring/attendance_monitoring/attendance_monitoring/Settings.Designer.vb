<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Settings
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
        lblSettings = New Label()
        lbldate = New Label()
        lbltime = New Label()
        pnlsettings = New Panel()
        btnbrowse = New Button()
        SuspendLayout()

        '
        ' lblSettings
        '
        lblSettings.AutoSize = True
        lblSettings.Font = New Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblSettings.ForeColor = Color.FromArgb(CByte(23), CByte(99), CByte(207))
        lblSettings.Location = New Point(194, 52)
        lblSettings.Name = "lblSettings"
        lblSettings.Size = New Size(122, 37)
        lblSettings.TabIndex = 2
        lblSettings.Text = "Settings"

        '
        ' lbldate
        '
        lbldate.AutoSize = True
        lbldate.Font = New Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lbldate.ForeColor = Color.FromArgb(CByte(23), CByte(99), CByte(207))
        lbldate.Location = New Point(194, 96)
        lbldate.Name = "lbldate"
        lbldate.Size = New Size(41, 20)
        lbldate.TabIndex = 3
        lbldate.Text = "Date"

        '
        ' lbltime
        '
        lbltime.AutoSize = True
        lbltime.Font = New Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lbltime.ForeColor = Color.FromArgb(CByte(23), CByte(99), CByte(207))
        lbltime.Location = New Point(850, 56)
        lbltime.Name = "lbltime"
        lbltime.Size = New Size(42, 20)
        lbltime.TabIndex = 9
        lbltime.Text = "Time"

        '
        ' pnlsettings  (kept for WithEvents compatibility, hidden off-screen)
        '
        pnlsettings.Location = New Point(-500, -500)
        pnlsettings.Name = "pnlsettings"
        pnlsettings.Size = New Size(10, 10)
        pnlsettings.TabIndex = 10
        pnlsettings.Visible = False

        '
        ' btnbrowse  (kept for WithEvents compatibility, hidden off-screen)
        '
        btnbrowse.Location = New Point(-500, -500)
        btnbrowse.Name = "btnbrowse"
        btnbrowse.Size = New Size(10, 10)
        btnbrowse.TabIndex = 11
        btnbrowse.Visible = False

        '
        ' Settings
        '
        AutoScaleDimensions = New SizeF(7.0F, 15.0F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(245), CByte(248), CByte(252))
        ClientSize = New Size(1025, 619)
        Controls.Add(lbltime)
        Controls.Add(lbldate)
        Controls.Add(lblSettings)
        Controls.Add(pnlsettings)
        Controls.Add(btnbrowse)
        FormBorderStyle = FormBorderStyle.None
        Name = "Settings"
        Text = "Settings"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    ' ── Designer-declared controls (WithEvents required for Handles clauses)
    Friend WithEvents lblSettings As Label
    Friend WithEvents lbldate As Label
    Friend WithEvents lbltime As Label
    Friend WithEvents pnlsettings As Panel
    Friend WithEvents btnbrowse As Button

    '
    ' NOTE: The five cards and their child controls (pnlFolderCard, pnlTemplateCard,
    ' pnlAttendanceCard, pnlStorageCard, pnlPasswordCard, and all TextBoxes / Buttons
    ' inside them) are created programmatically in BuildUI() / RepositionControls()
    ' inside Settings.vb, so they do NOT need to be declared here.
    '
End Class