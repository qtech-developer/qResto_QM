Imports CommonControls
Imports CommonFunction
Imports GlobalVariables
Imports Codes
Imports CrystalDecisions.Shared
Imports System.Configuration
Imports Reports
Imports StarMall

Public Class FormZReport
    Dim rules_user As New UserCodes
    Dim com_func As New mCommonFunction
    Dim rules As New ZReadingCodes
    Dim rules_sales_per_hour As New SalesPerHourCodes
    Dim printing As New Printing
    Private Sub ViewReading(ByVal id As Integer)
        Try
            Dim report As New CrystalDecisions.CrystalReports.Engine.ReportDocument
            'Dim reportPath As String
            report = New crptZReading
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
            printing.SetDBLogonForReport(myConnectionInfo, report)
            report.SetParameterValue("@id", id)
            CrystalReportViewer1.ReportSource = report
            report.PrintOptions.ApplyPageMargins(printing.mGetPrinterMargin())
            report.PrintToPrinter(1, False, 0, 0)
            printing.PrintSalesPerHour(rules_sales_per_hour.mInsertSalesPerHour)
            printing.PrintPerItemReport(mGlobalVariables.mCutOffDate, mGlobalVariables.mCutOffDate)

        Catch ex As Exception
            MsgBox(ex, MsgBoxStyle.Exclamation)

        End Try
    End Sub

    Private Sub FormZReport_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Dim result As Integer = rules.mInsertZReading(mGlobalVariables.mCutOffDate)
        ViewReading(result)
        'Dim frm As New FormUploadSalesZReading
        'frm.DT = rules.mGetZReadingCutoffDateByID(result)
        'frm.ShowDialog()
    End Sub
End Class