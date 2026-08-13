Imports CrystalDecisions.Shared
Imports System.Configuration
Imports CrystalDecisions.CrystalReports.Engine
Imports GlobalVariables
Imports CrystalDecisions.Windows.Forms
Imports Codes
Public Class Printing
    Dim rules_computersettings As New ComputerSettingsCodes
    Public Sub PrintYReading()
        Try
            Dim report As New CrystalDecisions.CrystalReports.Engine.ReportDocument
            'Dim reportPath As String
            'report = New crptYReading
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
            report.SetParameterValue("@user_id", mGlobalVariables.mUserID)
            report.PrintOptions.ApplyPageMargins(mGetPrinterMargin())
            report.PrintToPrinter(0, False, 0, 0)
            report.Close()
            report.Dispose()
        Catch ex As Exception
            MsgBox(ex, MsgBoxStyle.Exclamation)
        End Try
    End Sub
    Public Sub PrintOR(ByVal id As String, ByVal copy As String, ByVal reprint As Boolean)
        Try
            Dim report As New CrystalDecisions.CrystalReports.Engine.ReportDocument
            report = New crptOR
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
            report.SetParameterValue("copy", copy)
            report.SetParameterValue("is_reprint", reprint)
            report.SetParameterValue("print_or_header_first", mGlobalVariables.mPrintORHeaderFirst)
            If mGlobalVariables.mIsCashier = False Then
                report.PrintOptions.PrinterName = rules_computersettings.mGetProcessSummaryPrinter
            End If
            report.PrintOptions.ApplyPageMargins(mGetPrinterMargin())
            report.PrintToPrinter(1, False, 0, 0)
            report.Close()
            report.Dispose()
        Catch ex As Exception
            MsgBox(ex.ToString, MsgBoxStyle.Exclamation)
        End Try
    End Sub
    Public Sub PrintBillingStatement(ByVal id As String)
        Try
            Dim report As New CrystalDecisions.CrystalReports.Engine.ReportDocument
            report = New crptBillingStatement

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
            report.PrintOptions.PrinterName = rules_computersettings.mGetProcessSummaryPrinter
            report.PrintOptions.ApplyPageMargins(mGetPrinterMargin())
            report.PrintToPrinter(1, False, 0, 0)
            report.Close()
            report.Dispose()
        Catch ex As Exception
            MsgBox(ex.ToString, MsgBoxStyle.Exclamation)
        End Try
    End Sub
    Public Sub PrintVoidOR(ByVal or_no As String)
        Try
            Dim report As New CrystalDecisions.CrystalReports.Engine.ReportDocument
            report = New crptORVoid
            Dim myConnectionInfo As New ConnectionInfo
            Dim myArrayList As ArrayList = New ArrayList()
            With myConnectionInfo
                .ServerName = ConfigurationManager.AppSettings("crLogonServername")
                .UserID = ConfigurationManager.AppSettings("crLogonUserID")
                .Password = ConfigurationManager.AppSettings("crLogonPassword")
                .DatabaseName = ConfigurationManager.AppSettings("crLogonDb")
            End With
            Printing.SetDBLogonForReport(myConnectionInfo, report)
            report.SetParameterValue("@or_no", or_no)
            report.SetParameterValue("copy", "")
            report.SetParameterValue("is_reprint", False)
            report.PrintOptions.PrinterName = rules_computersettings.mGetProcessSummaryPrinter
            report.PrintOptions.ApplyPageMargins(mGetPrinterMargin())
            report.PrintToPrinter(1, False, 0, 0)
            report.Close()
            report.Dispose()
        Catch ex As Exception
            MsgBox(ex.ToString, MsgBoxStyle.Exclamation)
        End Try
    End Sub
    Public Sub PrintSalesPerHour(ByVal id As Integer)
        Try
            Dim report As New CrystalDecisions.CrystalReports.Engine.ReportDocument
            report = New crptPerHourReport
            Dim myConnectionInfo As New ConnectionInfo
            Dim myArrayList As ArrayList = New ArrayList()
            With myConnectionInfo
                .ServerName = ConfigurationManager.AppSettings("crLogonServername")
                .UserID = ConfigurationManager.AppSettings("crLogonUserID")
                .Password = ConfigurationManager.AppSettings("crLogonPassword")
                .DatabaseName = ConfigurationManager.AppSettings("crLogonDb")
            End With
            Printing.SetDBLogonForReport(myConnectionInfo, report)
            report.SetParameterValue("@id", id)
            report.PrintOptions.PrinterName = rules_computersettings.mGetORHeaderPrinter
            report.PrintOptions.ApplyPageMargins(mGetPrinterMargin())
            report.PrintToPrinter(1, False, 0, 0)
            report.Close()
            report.Dispose()
        Catch ex As Exception
            MsgBox(ex.ToString, MsgBoxStyle.Exclamation)
        End Try
    End Sub
    Public Sub PrintPerItemReport(ByVal start_date As DateTime, ByVal end_date As DateTime)
        Try
            Dim report As New CrystalDecisions.CrystalReports.Engine.ReportDocument
            report = New crptPerItemReport
            Dim myConnectionInfo As New ConnectionInfo
            Dim myArrayList As ArrayList = New ArrayList()
            With myConnectionInfo
                .ServerName = ConfigurationManager.AppSettings("crLogonServername")
                .UserID = ConfigurationManager.AppSettings("crLogonUserID")
                .Password = ConfigurationManager.AppSettings("crLogonPassword")
                .DatabaseName = ConfigurationManager.AppSettings("crLogonDb")
            End With
            Printing.SetDBLogonForReport(myConnectionInfo, report)
            report.SetParameterValue("@start_date", start_date)
            report.SetParameterValue("@end_date", end_date)
            report.PrintOptions.PrinterName = rules_computersettings.mGetORHeaderPrinter
            report.PrintOptions.ApplyPageMargins(mGetPrinterMargin())
            report.PrintToPrinter(1, False, 0, 0)
            report.Close()
            report.Dispose()
        Catch ex As Exception
            MsgBox(ex.ToString, MsgBoxStyle.Exclamation)
        End Try
    End Sub
    Public Sub PrintORHeader(ByVal table_no As String, ByVal cashier As String)
        Try
            Dim report As New CrystalDecisions.CrystalReports.Engine.ReportDocument
            report = New crptORHeader
            Dim myConnectionInfo As New ConnectionInfo
            Dim myArrayList As ArrayList = New ArrayList()
            With myConnectionInfo
                .ServerName = ConfigurationManager.AppSettings("crLogonServername")
                .UserID = ConfigurationManager.AppSettings("crLogonUserID")
                .Password = ConfigurationManager.AppSettings("crLogonPassword")
                .DatabaseName = ConfigurationManager.AppSettings("crLogonDb")
            End With
            SetDBLogonForReport(myConnectionInfo, report)
            report.SetParameterValue("table_no", table_no)
            report.SetParameterValue("cashier", cashier)
            report.PrintOptions.PrinterName = rules_computersettings.mGetORHeaderPrinter
            report.PrintOptions.ApplyPageMargins(mGetPrinterMargin())
            report.PrintToPrinter(1, False, 0, 0)
            report.Close()
            report.Dispose()
        Catch ex As Exception
            MsgBox(ex.ToString, MsgBoxStyle.Exclamation)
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
            MsgBox(ex.ToString, MsgBoxStyle.Exclamation)
        End Try
    End Sub

    Public Function mGetPrinterMargin() As PageMargins
        Dim result As PageMargins
        If mGlobalVariables.mPrinter = False Then
            'CodeSoft
            result.topMargin = 0.84
            result.leftMargin = 0.02
            result.bottomMargin = 0.63
            result.rightMargin = 0.02

        Else
            'EPSON
            result.topMargin = 0.63
            result.leftMargin = 400
            result.bottomMargin = 350
            result.rightMargin = 0
        End If
        Return result
    End Function
    Public Sub PrintAyalaMallZReading(ByVal start_date As DateTime, ByVal end_date As DateTime)
        Try
            Dim report As New CrystalDecisions.CrystalReports.Engine.ReportDocument
            'Dim reportPath As String
            report = New crptAyalaZReading1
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
            report.SetParameterValue("@start_date", start_date)
            report.SetParameterValue("@end_date", end_date)
            report.PrintOptions.ApplyPageMargins(mGetPrinterMargin())
            report.PrintToPrinter(1, False, 0, 0)
            report.Close()
            report.Dispose()
        Catch ex As Exception
            MsgBox(ex, MsgBoxStyle.Exclamation)
        End Try
    End Sub
    Public Sub PrintAyalaMonthlyDailySales(ByVal month As Integer, ByVal year As Integer, ByVal month_txt As String)
        Try
            Dim report As New CrystalDecisions.CrystalReports.Engine.ReportDocument
            'Dim reportPath As String
            report = New crptAyalaMonthlyDailySales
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
            report.SetParameterValue("@month", month)
            report.SetParameterValue("@year", year)
            report.SetParameterValue("month_txt", month_txt)
            report.PrintOptions.ApplyPageMargins(mGetPrinterMargin())
            report.PrintToPrinter(1, False, 0, 0)
            report.Close()
            report.Dispose()
        Catch ex As Exception
            MsgBox(ex, MsgBoxStyle.Exclamation)
        End Try
    End Sub
    Public Sub PrintAyalaMonthlyGrossSales(ByVal month As Integer, ByVal year As Integer, ByVal month_txt As String)
        Try
            Dim report As New CrystalDecisions.CrystalReports.Engine.ReportDocument
            'Dim reportPath As String
            report = New crptAyalaMonthlyGrossSales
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
            report.SetParameterValue("@month", month)
            report.SetParameterValue("@year", year)
            report.SetParameterValue("month_txt", month_txt)
            report.PrintOptions.ApplyPageMargins(mGetPrinterMargin())
            report.PrintToPrinter(1, False, 0, 0)
            report.Close()
            report.Dispose()
        Catch ex As Exception
            MsgBox(ex, MsgBoxStyle.Exclamation)
        End Try
    End Sub
End Class
