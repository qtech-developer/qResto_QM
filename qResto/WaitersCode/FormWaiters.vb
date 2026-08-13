Imports Codes
Imports CommonFunction
Public Class FormWaiters
    Dim rules As New WaitersCodes
    Dim com_func As New mCommonFunction
    Dim id As Integer = 0
    Private Sub btnSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSave.Click

        Dim existing_code As Integer = rules.mExistWaitersCode(id, txtCode.Text)
        If existing_code = 0 Then
            Dim result As String = rules.mInsertUpdateWaiters(id, txtName.Text, _
       txtCode.Text, _
       rbtnYes.Checked)
            If IsNumeric(result) Then
                complete()
                MsgBox("Saved!", MsgBoxStyle.Information, "qResto")
            Else
                MsgBox(result, MsgBoxStyle.Critical, "qResto")
            End If
        Else
            MsgBox("Code is already in used.", MsgBoxStyle.Exclamation, "Waiters")
        End If
       
    End Sub
    Private Sub btnDelete_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDelete.Click
        If MsgBox("Are you sure you want to delete the selected record?", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
            Dim result As String = rules.mDeleteWaiters(id)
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
        com_func.FillGrid(rules.mSelectWaiters(txtSearch.Text), dgWaiters)
    End Sub
    Private Sub Waiters_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        fill_grid()
    End Sub
    Private Sub dgWaiters_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgWaiters.CellDoubleClick
        Dim i As Integer = dgWaiters.CurrentRow.Index
        id = dgWaiters.Item(0, i).Value
        txtname.Text = dgWaiters.Item(1, i).Value
        txtCode.Text = dgWaiters.Item(2, i).Value
        rbtnYes.Checked = dgWaiters.Item(3, i).Value
    End Sub
    Private Sub txtSearch_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtSearch.TextChanged
        fill_grid()
    End Sub
End Class