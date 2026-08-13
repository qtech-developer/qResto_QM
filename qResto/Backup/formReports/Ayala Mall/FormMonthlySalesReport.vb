Imports Codes
Imports CommonFunction
Public Class FormMonthlySalesReport
    Dim rules As New reportcodes
    Dim com_func As New mCommonFunction
    Dim print As New Printing
    Private Sub FormMonthlySalesReport_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        ddlMonth.SelectedIndex = 0
        com_func.FillDropDownList("Please Select", rules.mSelectYear(), "year_value", "year", ddlYear)
    End Sub
    Private Function mGetMonth() As Integer
        Dim result As Integer = ddlMonth.SelectedIndex + 1
        Return result
    End Function

    Private Sub btnDailySales_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDailySales.Click
        If ddlYear.SelectedValue = 0 Then
            MsgBox("Please Select Year", MsgBoxStyle.Exclamation, "qResto")
            Exit Sub
        End If
        print.PrintAyalaMonthlyDailySales(mGetMonth, ddlYear.SelectedValue, ddlMonth.Text)
    End Sub

    Private Sub btnGrossSales_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnGrossSales.Click
        If ddlYear.SelectedValue = 0 Then
            MsgBox("Please Select Year", MsgBoxStyle.Exclamation, "qResto")
            Exit Sub
        End If
        print.PrintAyalaMonthlyGrossSales(mGetMonth, ddlYear.SelectedValue, ddlMonth.Text)
    End Sub
End Class