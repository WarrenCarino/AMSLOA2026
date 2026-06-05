<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class dashboardform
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
        SuspendLayout()
        '
        ' dashboardform — resizable, supports full screen (Maximize)
        '
        AutoScaleDimensions = New SizeF(7.0F, 15.0F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(900, 527)
        MinimumSize = New Size(900, 527)
        FormBorderStyle = FormBorderStyle.Sizable
        MaximizeBox = True
        Name = "dashboardform"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Attendance Monitoring — Dashboard"
        ResumeLayout(False)
    End Sub

End Class