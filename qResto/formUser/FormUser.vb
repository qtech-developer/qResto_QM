Imports Codes
Imports CommonFunction
Public Class FormUser
    Dim rules As New UserCodes
    Dim com_func As New mCommonFunction
    Dim id As Integer = 0
    Private Sub btnSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSave.Click
        If id > 0 Then
            Dim result As String = rules.mInsertUpdateUserManagement(id, txtfirstname.Text, _
            txtmiddlename.Text, _
            txtlastname.Text, _
            rbtnOverrideYes.Checked, _
            rbtnCashierYes.Checked)
            If IsNumeric(result) Then
                complete()
                MsgBox("Saved!", MsgBoxStyle.Information, "qHars")
            Else
                MsgBox(result, MsgBoxStyle.Critical, "qHars")
            End If
        Else
            MsgBox("Please select a record!", MsgBoxStyle.Critical, "qHars")
        End If
    End Sub
    Private Sub btnDelete_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDelete.Click
        If MsgBox("Are you sure you want to delete the selected record?", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
            Dim result As String = rules.mDeleteUser(id)
            If IsNumeric(result) Then
                complete()
                MsgBox("Deleted successfully!", MsgBoxStyle.Information, "qHars")
            Else
                MsgBox(result, MsgBoxStyle.Critical, "qHars")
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
End Class