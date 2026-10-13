Imports Codes
Imports CommonFunction
Imports System.Security.Cryptography
Imports System.Text
Public Class Register
    Dim rules As New UserCodes
    Dim com_func As New mCommonFunction
    Dim id As Integer = 0
    Private Sub btnSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Dim is_override As Boolean
        is_override = rbtnOverrideYes.Checked

        If (rbtnOverrideYes.Checked AndAlso String.IsNullOrEmpty(txtOverrideCode.Text)) Then
            MsgBox("Please enter an override code!", MsgBoxStyle.Exclamation, "qResto")
            Return
        End If

        Dim code_to_save As Object

        If is_override Then
            code_to_save = HashOverrideCode(txtOverrideCode.Text)
        Else
            code_to_save = ""
        End If

        If txtOverrideCode.Text.Length <> 6 And is_override Then
            MsgBox("The override code must be exactly 6 characters long!", MsgBoxStyle.Exclamation, "qResto")
            txtOverrideCode.Focus()
            Return
        End If

        If UserOverrideCodeChecker(txtOverrideCode.Text) Then
            MsgBox("Override code is already taken. Please try a different one!", MsgBoxStyle.Exclamation, "qResto")
            Return
        End If

        If txtrepassword.Text = txtpassword.Text Then
            Dim result As String = rules.mInsertUpdateUser(id, txtfirstname.Text,
            txtmiddlename.Text,
            txtlastname.Text,
            txtusername.Text,
            txtpassword.Text,
            rbtnOverrideYes.Checked,
            rbtnCashierYes.Checked,
            code_to_save)
            If IsNumeric(result) Then
                complete()
                MsgBox("Saved!", MsgBoxStyle.Information, "qResto")
            Else
                MsgBox(result, MsgBoxStyle.Critical, "qResto")
            End If
        Else
            MsgBox("Password does not match!", MsgBoxStyle.Critical, "qResto")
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

    Private Sub rbtnOverrideYes_CheckedChanged(sender As Object, e As EventArgs) Handles rbtnOverrideYes.CheckedChanged
        txtOverrideCode.Enabled = rbtnOverrideYes.Checked
    End Sub

    Private Sub rbtnOverrideNo_CheckedChanged(sender As Object, e As EventArgs) Handles rbtnOverrideNo.CheckedChanged
        If rbtnOverrideNo.Checked Then
            txtOverrideCode.Text = ""
        End If
    End Sub

    Private Function UserOverrideCodeChecker(ByVal override_code As String) As Boolean
        Dim hashed_code As String = HashOverrideCode(override_code)

        Dim user_code As New UserCodes()
        Dim result As Integer = user_code.mCheckOverrideCode(hashed_code, 0)

        Return result > 0
    End Function

    Public Function HashOverrideCode(ByVal rawCode As String) As String
        ' Create a SHA256 hash object
        Using sha256Hash As SHA256 = SHA256.Create()

            ' Convert the raw string code into bytes
            Dim bytes As Byte() = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(rawCode))

            ' Convert the hashed bytes back into a readable string for your database
            Dim builder As New StringBuilder()
            For i As Integer = 0 To bytes.Length - 1
                builder.Append(bytes(i).ToString("x2"))
            Next

            Return builder.ToString()
        End Using
    End Function


End Class