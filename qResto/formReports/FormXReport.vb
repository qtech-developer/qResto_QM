Imports CommonControls
Imports CommonFunction
Imports GlobalVariables
Imports Codes
Imports CrystalDecisions.Shared
Imports System.Configuration
Public Class FormXReport
    Dim rules_user As New UserCodes
    Dim com_func As New mCommonFunction
    Dim rules As New XReadingCodes
    Dim printing As New Printing
    Private report As New CrystalDecisions.CrystalReports.Engine.ReportDocument
    Private Sub ViewReading(ByVal id As Integer)
        Try

            'Dim reportPath As String
            report = New crptXReading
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
            report.SetParameterValue("@id", id)
            CrystalReportViewer1.ReportSource = report
            report.PrintOptions.ApplyPageMargins(printing.mGetPrinterMargin())

            report.PrintToPrinter(1, False, 0, 0)
        Catch ex As Exception
            MsgBox(ex.ToString, MsgBoxStyle.Exclamation)

        End Try
    End Sub
    Dim mShiftID As Integer
    Public Property ShiftID() As Integer
        Get
            Return ShiftID
        End Get
        Set(ByVal value As Integer)
            mShiftID = value
        End Set
    End Property
    Private Sub FormXReport_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Dim result As Integer = rules.mInsertXReading(mShiftID)
        ViewReading(result)
    End Sub

    Private Sub ReleaseReport()
        CrystalReportViewer1.ReportSource = Nothing
        If report IsNot Nothing Then
            report.Close()
            report.Dispose()
            report = Nothing
        End If
    End Sub

    Private Sub FormXReport_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
        ReleaseReport()
    End Sub
End Class