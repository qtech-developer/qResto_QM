Imports Codes
Imports CommonFunction
Public Class FormSupplier
    Dim rules As New SupplierCodes
    Dim com_func As New mCommonFunction
    Dim id As Integer = 0
    Private Sub btnSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Dim result As String = rules.mInsertUpdateSupplier(id, txtcompany_name.Text, _
        txtname.Text, _
        txtaddress.Text, _
        txtphone.Text, _
        txtemail.Text)
        If IsNumeric(result) Then
            complete()
            MsgBox("Saved!", MsgBoxStyle.Information, "qResto")
        Else
            MsgBox(result, MsgBoxStyle.Critical, "qResto")
        End If
    End Sub
    Private Sub btnDelete_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDelete.Click
        If MsgBox("Are you sure you want to delete the selected record?", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
            Dim result As String = rules.mDeleteSupplier(id)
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
        com_func.FillGrid(rules.mSelectSupplier(txtSearch.Text), dgSupplier)
    End Sub
    Private Sub Supplier_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        fill_grid()
    End Sub
    Private Sub dgSupplier_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgSupplier.CellDoubleClick
        Dim i As Integer = dgSupplier.CurrentRow.Index
        id = dgSupplier.Item(0, i).Value
        txtcompany_name.Text = dgSupplier.Item(1, i).Value
        txtname.Text = dgSupplier.Item(2, i).Value
        txtaddress.Text = dgSupplier.Item(3, i).Value
        txtphone.Text = dgSupplier.Item(4, i).Value
        txtemail.Text = dgSupplier.Item(5, i).Value
    End Sub
    Private Sub txtSearch_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtSearch.TextChanged
        fill_grid()
    End Sub
End Class