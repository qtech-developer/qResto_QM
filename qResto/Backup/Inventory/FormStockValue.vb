Imports Codes
Imports CommonFunction
Public Class FormStockValue
    Dim rules As New StockValueCodes
    Dim com_func As New mCommonFunction

    Private Sub FormCurrentStock_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        fill_grid()
    End Sub
    Private Sub fill_grid()
        com_func.FillGrid(rules.mSelectStockValue(txtSearch.Text), QDataGridView1)
    End Sub

    Private Sub QTextBox1_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtSearch.TextChanged
        fill_grid()
    End Sub
End Class