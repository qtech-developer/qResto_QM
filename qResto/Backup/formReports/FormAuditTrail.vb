Imports CrystalDecisions.Shared
Imports System.Configuration
Imports Codes
Imports CommonFunction
Public Class FormAuditTrail
    Dim rules As New ReportCodes
    Dim com_func As New mCommonFunction
    Private Sub btnView_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnView.Click
        viewReport()
    End Sub
    Private Sub viewReport()
        Try
            Dim report As New CrystalDecisions.CrystalReports.Engine.ReportDocument
            Dim reportPath As String
            report = New crptAuditTrail
            reportPath = Application.StartupPath & "\" & "crptPersonalCredit2.rpt"
            report.Load(reportPath)
            Dim myConnectionInfo As New ConnectionInfo
            Dim myArrayList As ArrayList = New ArrayList()
            With myConnectionInfo
                .ServerName = ConfigurationManager.AppSettings("crLogonServername")
                .UserID = ConfigurationManager.AppSettings("crLogonUserID")
                .Password = ConfigurationManager.AppSettings("crLogonPassword")
                .DatabaseName = ConfigurationManager.AppSettings("crLogonDb")
            End With
            Printing.SetDBLogonForReport(myConnectionInfo, report)
            report.SetParameterValue("@type", ddlType.Text)
            report.SetParameterValue("@table_name", ddltable_name.Text)
            report.SetParameterValue("@start_date", txtStartDate.Text)
            report.SetParameterValue("@end_date", txtEndDate.Text)
            CrystalReportViewer1.ReportSource = report
        Catch ex As Exception
            MsgBox(ex, MsgBoxStyle.Exclamation)
        End Try
    End Sub

    Private Sub FormAuditTrail_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        com_func.FillDropDownList("All", rules.mGetAuditTable, "table_name", "table_name", ddltable_name)
        ddlType.SelectedIndex = 0
    End Sub
End Class