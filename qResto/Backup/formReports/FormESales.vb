Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Shared
Imports System.Configuration
Imports CommonFunction
Imports Codes

Public Class FormESales
    Dim com_func As New mCommonFunction
    Dim rules As New ReportCodes
    Private Sub btnView_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnView.Click
        viewReport()
    End Sub
    Private Sub viewReport()
        Try

            Dim report As New CrystalDecisions.CrystalReports.Engine.ReportDocument

            report = New crptESales

            Dim myConnectionInfo As New ConnectionInfo
            Dim myArrayList As ArrayList = New ArrayList()
            With myConnectionInfo
                .ServerName = ConfigurationManager.AppSettings("crLogonServername")
                .UserID = ConfigurationManager.AppSettings("crLogonUserID")
                .Password = ConfigurationManager.AppSettings("crLogonPassword")
                .DatabaseName = ConfigurationManager.AppSettings("crLogonDb")
            End With
            Printing.SetDBLogonForReport(myConnectionInfo, report)
            report.SetParameterValue("@month", ddlMonth.SelectedIndex + 1)
            report.SetParameterValue("@year", ddlYear.SelectedValue)

            CrystalReportViewer1.ReportSource = report
        Catch ex As Exception
            MsgBox(ex, MsgBoxStyle.Exclamation)
        End Try
    End Sub
   
    Private Sub FormESales_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        com_func.FillDropDownList("Please Select", rules.mSelectYear(), "year_value", "year", ddlYear)
        ddlMonth.SelectedIndex = 0
    End Sub
End Class