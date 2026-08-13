Imports Codes
Imports CommonFunction
Public Class ComplimentaryCategoryForm
    Dim rules As New ComplimentaryCategoryCode
    Dim com_func As New mCommonFunction
    Dim id As Integer = 0
    Private Sub btnSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Dim result As String = rules.mInsertUpdateComplimentaryCategory(id, txtName.Text,
        txtDescription.Text)
        If IsNumeric(result) Then
            complete()
            MsgBox("Saved!", MsgBoxStyle.Information, "qResto")
        Else
            MsgBox(result, MsgBoxStyle.Critical, "qResto")
        End If
    End Sub
    Private Sub btnDelete_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDelete.Click
        If MsgBox("Are you sure you want to delete the selected record?", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
            Dim result As String = rules.mDeleteComplimentaryCategory(id)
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
        com_func.FillGrid(rules.mSelectComplimentaryCategory(txtSearch.Text), dgComplimentaryCategory)
    End Sub
    Private Sub ComplimentaryCategory_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        fill_grid()
    End Sub
    Private Sub dgComplimentaryCategory_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgComplimentaryCategory.CellDoubleClick
        Dim i As Integer = dgComplimentaryCategory.CurrentRow.Index
        id = dgComplimentaryCategory.Item(0, i).Value
        txtName.Text = dgComplimentaryCategory.Item(1, i).Value
        txtDescription.Text = dgComplimentaryCategory.Item(2, i).Value
    End Sub
    Private Sub txtSearch_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtSearch.TextChanged
        fill_grid()
    End Sub
End Class