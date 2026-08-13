Imports CommonControls
Imports CommonFunction
Imports GlobalVariables
Imports Codes
Imports CrystalDecisions.Shared
Imports System.Configuration

Public Class SalesSummary
    Dim rules_user As New UserCodes
    Dim com_func As New mCommonFunction
    Dim rules As New ReportCodes
    Private Sub Form1_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        ddlReport.SelectedIndex = 0
        com_func.FillDropDownList("All Terminal", rules.mSelectTerminal(), "terminal_name", "terminal_id", ddlUser)
    End Sub
    Private Sub btnView_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnView.Click
        ViewReading()
    End Sub
    Private Sub ViewReading()
        Try
            Dim report As New CrystalDecisions.CrystalReports.Engine.ReportDocument
            'Dim reportPath As String
            If ddlReport.SelectedIndex = 0 Then
                report = New crptSalesSummaryBIR
            Else
                report = New crptDetailedSummaryBIR
            End If

            'reportPath = Application.StartupPath & "\" & "crptPersonalCredit2.rpt"
            'report.Load(reportPath)
            Dim myConnectionInfo As New ConnectionInfo
            Dim myArrayList As ArrayList = New ArrayList()
            With myConnectionInfo
                .ServerName = ConfigurationManager.AppSettings("crLogonServername")
                .UserID = ConfigurationManager.AppSettings("crLogonUserID")
                .Password = ConfigurationManager.AppSettings("crLogonPassword")
                .DatabaseName = ConfigurationManager.AppSettings("crLogonDb")
            End With
            Printing.SetDBLogonForReport(myConnectionInfo, report)
            report.SetParameterValue("@start_date", txtStartDate.Text)
            report.SetParameterValue("@end_date", txtEndDate.Text)
            report.SetParameterValue("@terminal_id", ddlUser.SelectedValue)
            report.SetParameterValue("user_name", mGlobalVariables.mUserName)
            CrystalReportViewer1.ReportSource = report
        Catch ex As Exception
            MsgBox(ex, MsgBoxStyle.Exclamation)
        End Try
    End Sub
End Class
