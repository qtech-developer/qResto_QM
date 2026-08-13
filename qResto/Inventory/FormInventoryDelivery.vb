Imports System.Windows.Forms
Imports Codes
Public Class FormInventoryDelivery
    Dim rules As New InventoryDeliveryCodes
    Dim menu_cost As Decimal
    Dim menu_id As Integer
    Private Sub btnSearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Dim frm As New FormInventoryItemSearch
        If frm.ShowDialog(Me) = System.Windows.Forms.DialogResult.OK Then
            txtName.Text = frm.menu_name
            menu_cost = frm.menu_cost
            menu_id = frm.menu_id
        End If
    End Sub

    Private Sub btnAdd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAdd.Click
        If menu_id = 0 Or IsNumeric(txtQuantity.Text) = False Then
            MsgBox("Please complete the fields", MsgBoxStyle.Exclamation, "Delivery")
            Exit Sub
        End If
        With dgDelivery
            Dim n As Integer = .Rows.Add()
            .Rows.Item(n).Cells(0).Value = menu_id
            .Rows.Item(n).Cells(1).Value = txtName.Text
            .Rows.Item(n).Cells(2).Value = menu_cost
            .Rows.Item(n).Cells(3).Value = txtQuantity.Text
        End With
    End Sub

    Private Sub btnSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSave.Click
        If txtDate.Text = "" Or txtDelivery_No.Text = "" Or dgDelivery.RowCount = 0 Then
            MsgBox("Please complete all the fields", MsgBoxStyle.Exclamation, "Delivery")
            Exit Sub
        End If
        Dim result As String = ""
        For Each row As DataGridViewRow In dgDelivery.Rows
            result = rules.mInsertUpdateInventoryDelivery(0, txtDate.Text, txtDelivery_No.Text, row.Cells(0).Value, row.Cells(1).Value, row.Cells(2).Value, row.Cells(3).Value)
        Next
        If IsNumeric(result) Then
            MsgBox("Saved!", MsgBoxStyle.Information, "Delivery")
            dgDelivery.Rows.Clear()
            txtDelivery_No.Text = ""
            txtName.Text = ""
            txtQuantity.Text = ""
            menu_cost = 0
            menu_id = 0
        End If
    End Sub

    Private Sub dgDelivery_KeyDown(sender As Object, e As KeyEventArgs) Handles dgDelivery.KeyDown
        If e.KeyCode = Keys.Delete Then
            If MsgBox("Are you sure you want to delete selected records?", MsgBoxStyle.YesNo) = vbYes Then
                For Each cell As DataGridViewCell In dgDelivery.SelectedCells
                    dgDelivery.Rows.Remove(dgDelivery.Rows(cell.RowIndex))
                Next

            End If
        End If
    End Sub
End Class