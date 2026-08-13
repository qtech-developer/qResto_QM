Imports Codes
Imports CommonFunction
Public Class FormMenuIngredients
    Dim rules As New MenuIngredientsCodes
    Dim com_func As New mCommonFunction
    Dim id As Integer = 0
    Private Sub FormMenuIngredients_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        dgMenuItem.AutoGenerateColumns = False
        fill_grid()
    End Sub
    Private Sub fill_grid()
        com_func.FillGrid(rules.mSelectMenuInventory(txtSearch.Text), dgMenuItem)
    End Sub
    Private Sub dgMenuItem_CellClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgMenuItem.CellClick
        If (e.ColumnIndex = 1) Then
            Dim i As Integer = dgMenuItem.CurrentRow.Index
            Dim frm As New FormIngredients
            frm.MenuId = dgMenuItem.Item(0, i).Value
            frm.MenuName = dgMenuItem.Item(2, i).Value
            frm.ShowDialog()
            fill_grid()
        End If
    End Sub

    Private Sub txtSearch_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtSearch.TextChanged
        fill_grid()
    End Sub
End Class