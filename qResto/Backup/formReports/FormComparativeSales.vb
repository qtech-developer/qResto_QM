Imports System.Configuration
Imports CommonFunction
Imports Codes
Public Class FormComparativeSales
    Dim com_func As New mCommonFunction
    Dim rules As New ReportCodes
    Private Sub FormComparativeSales_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        com_func.FillDropDownList("Please Select", rules.mSelectYear(), "year_value", "year", ddlYear)
        com_func.FillDropDownList("Please Select", rules.mSelectYear(), "year_value", "year", ddlPreviousYear)
    End Sub

    Private Sub btnView_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnView.Click
        Dim frm As New FormComparativeSalesReport
        frm.ReportPreviousYear = ddlPreviousYear.SelectedValue
        frm.ReportYear = ddlYear.SelectedValue
        frm.ShowDialog()

    End Sub

    Private Sub btnCreate_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCreate.Click
        Dim result As String = rules.mInsertComparativeReport(ddlYear.SelectedValue, ddlPreviousYear.SelectedValue)
        com_func.FillGrid(rules.mGetComparativeReport(), DataGridView1)
    End Sub
    Private Sub DataGridView1_CellEndEdit(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DataGridView1.CellEndEdit
        Dim i As Integer = DataGridView1.CurrentRow.Index

        Dim result As String = rules.mUpdateComparativeReport(DataGridView1.Item(0, i).Value, DataGridView1.Item(2, i).Value)
        com_func.FillGrid(rules.mGetComparativeReport(), DataGridView1)

    End Sub

End Class