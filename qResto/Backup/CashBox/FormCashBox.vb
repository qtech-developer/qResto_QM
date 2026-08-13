Imports Codes
Public Class FormCashBox
    Dim rules As New CashBoxCodes

    Private Sub FormCashBox_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Dim dt As DataTable = rules.mSelectCashBox
        If dt.Rows.Count > 0 Then
            lblNetSales.Text = CDec(dt.Rows(0)("net_sales")).ToString("#,##0.00")
            lblOpeningCash.Text = CDec(dt.Rows(0)("opening")).ToString("#,##0.00")
            lblTotal.Text = CDec(dt.Rows(0)("total")).ToString("#,##0.00")
        End If
    End Sub
    Private Sub btnOK_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnOK.Click
        Me.Close()
    End Sub
End Class