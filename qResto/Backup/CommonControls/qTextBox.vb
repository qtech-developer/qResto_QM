Imports System.Windows.Forms
Imports System.Drawing

Public Class qTextBox
    Inherits TextBox
    Private alreadyFocused As Boolean
    Public Sub control_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.LostFocus
        Me.BackColor = Color.FromKnownColor(KnownColor.Window)
    End Sub

    Public Sub control_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.GotFocus
        Me.BackColor = Color.Yellow
    End Sub

    Public Sub New()
        Me.SuspendLayout()
        Me.Size = New System.Drawing.Size(200, 20)
        Me.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ResumeLayout(False)
    End Sub
End Class
