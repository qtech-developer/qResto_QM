Imports Codes
Imports CommonFunction
Public Class formCustomDiscount
    Dim rules As New CustomDiscountCodes
    Dim com_func As New mCommonFunction
    Dim id As Integer = 0
    Private Sub btnSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Dim result As String = rules.mInsertUpdateCustomDiscount(id, txtControl_no.Text, _
        txtfirstname.Text, _
        txtmiddlename.Text, _
        txtlastname.Text, _
        rbtnPercent.Checked, _
        txtAmount.Text)
        If IsNumeric(result) Then
            complete()
            MsgBox("Saved!", MsgBoxStyle.Information, "qHars")
        Else
            MsgBox(result, MsgBoxStyle.Critical, "qHars")
        End If
    End Sub
    Private Sub btnDelete_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDelete.Click
        If MsgBox("Are you sure you want to delete the selected record?", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
            Dim result As String = rules.mDeleteCustomDiscount(id)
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
        com_func.FillGrid(rules.mSelectCustomDiscount(txtSearch.Text), dgCustomDiscount)
    End Sub
    Private Sub CustomDiscount_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        fill_grid()
    End Sub
    Private Sub dgCustomDiscount_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgCustomDiscount.CellDoubleClick
        Dim i As Integer = dgCustomDiscount.CurrentRow.Index
        id = dgCustomDiscount.Item(0, i).Value
        txtcontrol_no.Text = dgCustomDiscount.Item(1, i).Value
        txtfirstname.Text = dgCustomDiscount.Item(2, i).Value
        txtmiddlename.Text = dgCustomDiscount.Item(3, i).Value
        txtlastname.Text = dgCustomDiscount.Item(4, i).Value
        check(dgCustomDiscount.Item(5, i).Value)
        txtAmount.Text = dgCustomDiscount.Item(6, i).Value
    End Sub
    Private Sub txtSearch_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtSearch.TextChanged
        fill_grid()
    End Sub
    Private Sub check(ByVal status As Boolean)
        If status = False Then
            rbtnPHP.Checked = True
            rbtnPercent.Checked = False
        Else
            rbtnPercent.Checked = True
            rbtnPHP.Checked = False
        End If
    End Sub
End Class