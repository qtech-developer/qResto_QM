Imports CrystalDecisions.Shared
Imports System.Configuration
Imports CrystalDecisions.CrystalReports.Engine
Imports GlobalVariables
Public Class Billing
    Public Shared Sub PrintBillingStatement(ByVal id As Integer)
        Try
            Dim report As New CrystalDecisions.CrystalReports.Engine.ReportDocument
            'Dim reportPath As String
            report = New crptBillingStatement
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
            SetDBLogonForReport(myConnectionInfo, report)
            report.SetParameterValue("@id", id)
            report.PrintToPrinter(0, False, 0, 0)
        Catch ex As Exception
            MsgBox(ex, MsgBoxStyle.Exclamation)
        End Try
    End Sub
    Public Shared Sub SetDBLogonForReport(ByVal myConnectionInfo As ConnectionInfo, ByVal myReportDocument As ReportDocument)
        Try
            Dim myTables As Tables = myReportDocument.Database.Tables
            Dim myTable As CrystalDecisions.CrystalReports.Engine.Table
            For Each myTable In myTables
                Dim myTableLogonInfo As TableLogOnInfo = myTable.LogOnInfo
                myTableLogonInfo.ConnectionInfo = myConnectionInfo
                myTable.ApplyLogOnInfo(myTableLogonInfo)
            Next
        Catch ex As Exception
            MsgBox(ex, MsgBoxStyle.Exclamation)
        End Try
    End Sub
End Class
