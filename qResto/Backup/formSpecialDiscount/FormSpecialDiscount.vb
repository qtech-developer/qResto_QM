Imports Codes
Imports CommonFunction
Public Class FormSpecialDiscount
    Dim rules As New SpecialDiscountCodes
    Dim com_func As New mCommonFunction
    Dim id As Integer = 0
    Private Sub btnSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Dim result As String = rules.mInsertUpdateSpecialDiscount(id, txtName.Text, txtDiscountCode.Text)
        If IsNumeric(result) Then
            complete()
            MsgBox("Saved!", MsgBoxStyle.Information, "qHars")
        Else
            MsgBox(result, MsgBoxStyle.Critical, "qHars")
        End If
    End Sub
    Private Sub btnDelete_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDelete.Click
        If MsgBox("Are you sure you want to delete the selected record?", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
            Dim result As String = rules.mDeleteSpecialDiscount(id)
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
        com_func.FillGrid(rules.mSelectSpecialDiscount(txtSearch.Text), dgSpecialDiscount)
    End Sub
    Private Sub SpecialDiscount_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        fill_grid()
    End Sub
    Private Sub dgSpecialDiscount_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgSpecialDiscount.CellDoubleClick
        Dim i As Integer = dgSpecialDiscount.CurrentRow.Index
        id = dgSpecialDiscount.Item(0, i).Value
        txtName.Text = dgSpecialDiscount.Item(1, i).Value
        txtDiscountCode.Text = dgSpecialDiscount.Item(2, i).Value
    End Sub
    Private Sub txtSearch_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtSearch.TextChanged
        fill_grid()
    End Sub
End Class