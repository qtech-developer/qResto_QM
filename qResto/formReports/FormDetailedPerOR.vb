Imports CommonControls
Imports CommonFunction
Imports GlobalVariables
Imports Codes
Imports CrystalDecisions.Shared
Imports System.Configuration
Public Class FormDetailedPerOR
    Dim rules_user As New UserCodes
    Dim com_func As New mCommonFunction
    Private Sub FormDetailedPerOR_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        com_func.FillDropDownList("All User", rules_user.mSelectUser(""), "name", "id", ddlUser)
    End Sub

    Private Sub btnView_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnView.Click
        ViewReport()
    End Sub
    Private Sub ViewReport()
        Try
            Dim report As New CrystalDecisions.CrystalReports.Engine.ReportDocument
            'Dim reportPath As String
            report = New crptDetailedPerOR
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
            report.SetParameterValue("@end_date", txtEnddate.Text)
            report.SetParameterValue("@user_id", ddlUser.SelectedValue)
            report.SetParameterValue("user_name", mGlobalVariables.mUserName)
            CrystalReportViewer1.ReportSource = report
        Catch ex As Exception
            MsgBox(ex, MsgBoxStyle.Exclamation)
        End Try
    End Sub

  
End Class