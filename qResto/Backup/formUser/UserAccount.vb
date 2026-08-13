Imports Codes
Imports CommonFunction
Imports Login
Public Class UserAccount
    Dim rules As New UserCodes
    Dim com_func As New mCommonFunction
    Dim id As Integer = 0
    Private Sub txtOldPassword_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtOldPassword.TextChanged
        Dim result As Integer = rules.mGetUserPassword(txtOldPassword.Text, LoginVariables.mUserID)
        If result = 0 Then
            PictureBox1.BackgroundImage = My.Resources.Resources.cross
            btnPasswordSave.Enabled = False
        Else
            PictureBox1.BackgroundImage = My.Resources.Resources.Icon_check
            btnPasswordSave.Enabled = True
        End If
    End Sub

    Private Sub UserAccount_Shown(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Shown
        Dim dt As DataTable = rules.mGetUserAccount(LoginVariables.mUserID)
        If dt.Rows.Count > 0 Then
            txtFirstname.Text = dt.Rows(0)("firstname")
            txtMiddlename.Text = dt.Rows(0)("middlename")
            txtLastname.Text = dt.Rows(0)("lastname")
            chkboxOverride.Checked = dt.Rows(0)("override")
            chkBoxCashierYes.Checked = dt.Rows(0)("cashier")
        End If
    End Sub

    Private Sub btnUserSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnUserSave.Click
        Dim result As String = rules.mInsertUpdateUserManagement(LoginVariables.mUserID, txtFirstname.Text, txtMiddlename.Text, txtLastname.Text, chkboxOverride.Checked, chkboxcashieryes.checked)
        If IsNumeric(result) Then
            MsgBox("Saved!", MsgBoxStyle.Information, "qHars")
        Else
            MsgBox(result, MsgBoxStyle.Critical, "qHars")
        End If
    End Sub

    Private Sub btnPasswordSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnPasswordSave.Click
        If txtNewPassword.Text = txtConfirmPassword.Text Then
            Dim result As String = rules.mUpdateUserPassword(txtConfirmPassword.Text, LoginVariables.mUserID)
            If IsNumeric(result) Then
                MsgBox("Saved!", MsgBoxStyle.Information, "qHars")
            Else
                MsgBox(result, MsgBoxStyle.Critical, "qHars")
            End If
        End If
    End Sub
End Class