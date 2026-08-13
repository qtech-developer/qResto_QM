Imports Codes
Imports CommonFunction
Public Class FormIngredients
    Dim menu_cost As Decimal
    Dim inventory_item_id As Decimal
    Dim rules As New MenuIngredientsCodes
    Dim com_func As New mCommonFunction
    Dim id As Integer = 0
    Dim menu_id As Integer
    Dim menu_name As String
    Public Property MenuId() As Integer
        Get
            Return menu_id
        End Get
        Set(ByVal value As Integer)
            menu_id = value
        End Set
    End Property
    Public Property MenuName() As String
        Get
            Return menu_name
        End Get
        Set(ByVal value As String)
            menu_name = value
        End Set
    End Property
    Private Sub btnSearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Dim frm As New FormInventoryItemSearch
        If frm.ShowDialog(Me) = System.Windows.Forms.DialogResult.OK Then
            txtName.Text = frm.menu_name
            menu_cost = frm.menu_cost
            inventory_item_id = frm.menu_id
        End If
    End Sub
    Private Sub btnSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Dim result As String = rules.mInsertUpdateMenuIngredients(id, menu_id, _
        inventory_item_id, _
        txtQTY.Text, _
        menu_cost * txtQTY.Text)
        If IsNumeric(result) Then
            complete()
            MsgBox("Saved!", MsgBoxStyle.Information, "qResto")
        Else
            MsgBox(result, MsgBoxStyle.Critical, "qResto")
        End If
    End Sub
    Private Sub btnDelete_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDelete.Click
        If MsgBox("Are you sure you want to delete the selected record?", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
            Dim result As String = rules.mDeleteMenuIngredients(id)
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
        com_func.FillGrid(rules.mSelectMenuIngredients(txtSearch.Text, menu_id), dgMenuIngredients)
    End Sub
    Private Sub MenuIngredients_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        dgMenuIngredients.AutoGenerateColumns = False
        lblMenuName.Text = menu_name
        fill_grid()
    End Sub
    Private Sub dgMenuIngredients_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgMenuIngredients.CellDoubleClick
        Dim i As Integer = dgMenuIngredients.CurrentRow.Index
        id = dgMenuIngredients.Item(0, i).Value
        inventory_item_id = dgMenuIngredients.Item(1, i).Value
        txtName.Text = dgMenuIngredients.Item(2, i).Value
        txtQTY.Text = dgMenuIngredients.Item(3, i).Value
        menu_cost = dgMenuIngredients.Item(4, i).Value
    End Sub
    Private Sub txtSearch_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtSearch.TextChanged
        fill_grid()
    End Sub
End Class