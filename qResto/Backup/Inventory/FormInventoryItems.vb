Imports Codes
Imports CommonFunction
Public Class FormInventoryItems
    Dim rules As New InventoryItemsCodes
    Dim com_func As New mCommonFunction
    Dim rules_supplier As New SupplierCodes
    Dim rules_unit As New MenuUnitCodes
    Dim id As Integer = 0
    Private Sub btnSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Dim result As String = rules.mInsertUpdateInventoryItems(id, ddlsupplier_id.SelectedValue, _
        ddlunit_id.SelectedValue, _
        txtname.Text, _
        txtcost.Text)
        If IsNumeric(result) Then
            complete()
            MsgBox("Saved!", MsgBoxStyle.Information, "qResto")
        Else
            MsgBox(result, MsgBoxStyle.Critical, "qResto")
        End If
    End Sub
    Private Sub btnDelete_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDelete.Click
        If MsgBox("Are you sure you want to delete the selected record?", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
            Dim result As String = rules.mDeleteInventoryItems(id)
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
        com_func.FillGrid(rules.mSelectInventoryItems(txtSearch.Text), dgInventoryItems)
    End Sub
    Private Sub InventoryItems_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        dgInventoryItems.AutoGenerateColumns = False
        com_func.FillDropDownList("Please Select", rules_supplier.mSelectSupplier(""), "name", "id", ddlSupplier_id)
        com_func.FillDropDownList("Please Select", rules_unit.mSelectMenuUnit(""), "name", "id", ddlUnit_id)
        fill_grid()
    End Sub
    Private Sub dgInventoryItems_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgInventoryItems.CellDoubleClick
        Dim i As Integer = dgInventoryItems.CurrentRow.Index
        id = dgInventoryItems.Item(0, i).Value
        ddlsupplier_id.SelectedValue = dgInventoryItems.Item(1, i).Value
        ddlunit_id.SelectedValue = dgInventoryItems.Item(2, i).Value
        txtName.Text = dgInventoryItems.Item(5, i).Value
        txtCost.Text = dgInventoryItems.Item(6, i).Value
    End Sub
    Private Sub txtSearch_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtSearch.TextChanged
        fill_grid()
    End Sub
End Class