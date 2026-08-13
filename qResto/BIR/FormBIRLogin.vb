Public Class FormBIRLogin

    Private Sub btnLogin_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnLogin.Click
        If txtUsername.Text = "BIR" And txtPassword.Text = "BIRQTECHBSI" Then
            Me.DialogResult = System.Windows.Forms.DialogResult.OK
            Me.Close()
        Else
            MsgBox("Invalid username or password!", MsgBoxStyle.Exclamation, "Override")
        End If
    End Sub
End Class