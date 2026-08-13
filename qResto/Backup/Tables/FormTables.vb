Imports Codes
Imports CommonFunction
Public Class FormTables
    Dim rules As New TablesCodes
    Dim rules_category As New TableCategoryCodes
    Dim com_func As New mCommonFunction
    Dim id As Integer = 0
    Private Sub btnSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Dim result As String = rules.mInsertUpdateTables(id, ddlcategory_id.SelectedValue, _
        txtname.Text, _
        txtdescription.Text)
        If IsNumeric(result) Then
            complete()
            MsgBox("Saved!", MsgBoxStyle.Information, "qResto")
        Else
            MsgBox(result, MsgBoxStyle.Critical, "qResto")
        End If
    End Sub
    Private Sub btnDelete_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDelete.Click
        If MsgBox("Are you sure you want to delete the selected record?", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
            Dim result As String = rules.mDeleteTables(id)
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
        com_func.FillGrid(rules.mSelectTables(txtSearch.Text), dgTables)
    End Sub
    Private Sub Tables_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        dgTables.AutoGenerateColumns = False
        com_func.FillDropDownList("Please Select", rules_category.mSelectTableCategory(""), "name", "id", ddlCategory_ID)
        fill_grid()
    End Sub
    Private Sub dgTables_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgTables.CellDoubleClick
        Dim i As Integer = dgTables.CurrentRow.Index
        id = dgTables.Item(0, i).Value
        ddlCategory_ID.SelectedValue = dgTables.Item(4, i).Value
        txtname.Text = dgTables.Item(2, i).Value
        txtdescription.Text = dgTables.Item(3, i).Value
    End Sub
    Private Sub txtSearch_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtSearch.TextChanged
        fill_grid()
    End Sub
End Class