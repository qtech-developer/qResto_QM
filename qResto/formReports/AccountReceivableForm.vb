Imports CommonControls
Imports CommonFunction
Imports GlobalVariables
Imports Codes
Imports CrystalDecisions.Shared
Imports System.Configuration
Public Class AccountReceivableForm
    Dim rules_ccomplimentary_code As New ComplimentaryCodeCodes
    Dim com_func As New mCommonFunction

    Private Sub AccountReceivableForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        com_func.FillDropDownList("All", rules_ccomplimentary_code.mSelectComplimentaryCode(""), "name", "id", ddlComplimentaryCode)
    End Sub

    Private Sub btnView_Click(sender As Object, e As EventArgs) Handles btnView.Click
        ViewReading()
    End Sub
    Private Sub ViewReading()
        Try
            Dim report As New CrystalDecisions.CrystalReports.Engine.ReportDocument
            'Dim reportPath As String
            report = New crptComplimentaryCode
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
            report.SetParameterValue("@complimentary_code_id", ddlComplimentaryCode.SelectedValue)
            report.SetParameterValue("complimentary_name", IIf(ddlComplimentaryCode.SelectedValue = 0, "ALL", ddlComplimentaryCode.SelectedText))

            CrystalReportViewer1.ReportSource = report

        Catch ex As Exception
            MsgBox(ex, MsgBoxStyle.Exclamation)
        End Try
    End Sub
End Class