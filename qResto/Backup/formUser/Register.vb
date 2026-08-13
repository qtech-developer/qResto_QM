Imports Codes
Imports CommonFunction
Public Class Register
    Dim rules As New UserCodes
    Dim com_func As New mCommonFunction
    Dim id As Integer = 0
    Private Sub btnSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSave.Click
        If txtrepassword.Text = txtpassword.Text Then
            Dim result As String = rules.mInsertUpdateUser(id, txtfirstname.Text, _
            txtmiddlename.Text, _
            txtlastname.Text, _
            txtusername.Text, _
            txtpassword.Text, _
            rbtnOverrideYes.Checked, _
            rbtnCashierYes.Checked)
            If IsNumeric(result) Then
                complete()
                MsgBox("Saved!", MsgBoxStyle.Information, "qHars")
            Else
                MsgBox(result, MsgBoxStyle.Critical, "qHars")
            End If
        Else
            MsgBox("Password does not match!", MsgBoxStyle.Critical, "qHars")
        End If
    End Sub
    Private Sub complete()

        id = 0
        com_func.cleartextBox(Me)
    End Sub
    Dim valid_user As Boolean = False
    Private Sub txtusername_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtusername.TextChanged
        Dim result As Integer = rules.mGetUsername(txtusername.Text)
        If result > 0 Or txtusername.Text = "" Then
            PictureBox1.BackgroundImage = My.Resources.Resources.cross
            btnSave.Enabled = False
        Else
            PictureBox1.BackgroundImage = My.Resources.Resources.Icon_check
            btnSave.Enabled = True
        End If
    End Sub
End Class