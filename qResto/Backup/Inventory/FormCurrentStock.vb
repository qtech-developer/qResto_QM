Imports Codes
Imports CommonFunction
Public Class FormCurrentStock
    Dim rules As New CurrentStockCodes
    Dim com_func As New mCommonFunction

    Private Sub FormCurrentStock_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        fill_grid()
    End Sub
    Private Sub fill_grid()
        com_func.FillGrid(rules.mSelectCurrentStock(QTextBox1.Text), QDataGridView1)
    End Sub

    Private Sub QTextBox1_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles QTextBox1.TextChanged
        fill_grid()
    End Sub
End Class