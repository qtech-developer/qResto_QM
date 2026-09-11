Imports System.Security.Cryptography
Imports System.Text
Imports Codes
Imports CommonFunction
Public Class FormUser
    Dim rules As New UserCodes
    Dim com_func As New mCommonFunction
    Dim id As Integer = 0
    Private Sub btnSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSave.Click
        If id <= 0 Then
            MsgBox("Please select a record!", MsgBoxStyle.Critical, "qResto")
            Return
        End If

        Dim code_to_save As String = ""
        Dim my_usercode As New UserCodes()

        If rbtnOverrideYes.Checked Then

            If String.IsNullOrEmpty(txtOverrideCode.Text) Then
                ' TEXTBOX IS BLANK: Let's check if they already have a code in the database
                Dim existing_code As String = my_usercode.mGetOverrideCode(id)

                If existing_code = "" Then
                    ' They are turning Override ON for the first time, so they MUST type a code!
                    MsgBox("Please enter an override code!", MsgBoxStyle.Exclamation, "qResto")
                    txtOverrideCode.Focus()
                    Return
                Else
                    ' They already have a code, so we will preserve their existing hash
                    code_to_save = existing_code
                End If

            Else
                If txtOverrideCode.Text.Length <> 6 Then
                    MsgBox("The override code must be exactly 6 characters long!", MsgBoxStyle.Exclamation, "qResto")
                    txtOverrideCode.Focus()
                    Return
                End If

                code_to_save = HashOverrideCode(txtOverrideCode.Text)

                ' (Note: You should modify your UserOverrideCodeChecker to accept the 'id' 
                ' so it doesn't accidentally flag the user's own code as a duplicate!)
                If my_usercode.mCheckOverrideCode(code_to_save, id) = 1 Then
                    MsgBox("Override code is already taken. Please try a different one!", MsgBoxStyle.Exclamation, "qResto")
                    txtOverrideCode.Focus()
                    Return
                End If

                ' It passed validation! Hash it.

            End If

        Else
            ' RADIO BUTTON IS NO: Wipe the code out by saving a blank string.
            code_to_save = ""
        End If

        ' 3. Save the record
        Dim result As String = rules.mInsertUpdateUserManagement(
        id,
        txtfirstname.Text,
        txtmiddlename.Text,
        txtlastname.Text,
        rbtnOverrideYes.Checked,
        rbtnCashierYes.Checked,
        code_to_save
    )

        ' 4. Evaluate Result
        If IsNumeric(result) Then
            complete()
            MsgBox("Saved!", MsgBoxStyle.Information, "qResto")
        Else
            MsgBox(result, MsgBoxStyle.Critical, "qResto")
        End If
    End Sub
    Private Sub btnDelete_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDelete.Click
        If MsgBox("Are you sure you want to delete the selected record?", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
            Dim result As String = rules.mDeleteUser(id)
            If IsNumeric(result) Then
                complete()
                MsgBox("Deleted successfully!", MsgBoxStyle.Information, "qResto")
            Else
                MsgBox(result, MsgBoxStyle.Critical, "qResto")
            End If
        End If
    End Sub
    Private Sub complete()
        fill_grid()
        id = 0
        com_func.cleartextBox(Me)
    End Sub
    Private Sub fill_grid()
        com_func.FillGrid(rules.mSelectUser(txtSearch.Text), dgUser)
    End Sub
    Private Sub User_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        dgUser.AutoGenerateColumns = False
        fill_grid()
    End Sub
    Private Sub dgUser_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgUser.CellDoubleClick
        Dim i As Integer = dgUser.CurrentRow.Index
        id = dgUser.Item(0, i).Value
        txtfirstname.Text = dgUser.Item(1, i).Value
        txtmiddlename.Text = dgUser.Item(2, i).Value
        txtlastname.Text = dgUser.Item(3, i).Value
        If dgUser.Item(4, i).Value = True Then
            rbtnOverrideYes.Checked = True
            rbtnOverrideNo.Checked = False
        Else
            rbtnOverrideYes.Checked = False
            rbtnOverrideNo.Checked = True
        End If
        If dgUser.Item(6, i).Value = True Then
            rbtnCashierYes.Checked = True
            rbtnCashierNo.Checked = False
        Else
            rbtnCashierYes.Checked = False
            rbtnCashierNo.Checked = True
        End If
    End Sub
    Private Sub txtSearch_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtSearch.TextChanged
        fill_grid()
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
        Dim result As Integer = user_code.mCheckOverrideCode(hashed_code, id)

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