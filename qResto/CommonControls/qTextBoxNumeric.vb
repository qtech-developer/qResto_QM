Imports System.Windows.Forms
Imports System.Drawing

Public Class qTextBoxNumeric
    Inherits TextBox
    Private alreadyFocused As Boolean

    Private Sub qTextBoxNumeric_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles Me.KeyPress
        If e.KeyChar <> ControlChars.Back Then

            If Not (Char.IsDigit(e.KeyChar) Or (e.KeyChar = ".")) = False Then
                If e.KeyChar = "." Then
                    If Me.Text.IndexOf(".") >= 0 Then
                        e.Handled = True
                    End If
                Else
                    e.Handled = False
                End If
            Else
                e.Handled = True
            End If
        End If
    End Sub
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
