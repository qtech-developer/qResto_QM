Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Shared
Imports System.Configuration
Imports CommonFunction
Imports Codes
Public Class FormComparativeSalesReport
    Dim previous_year As Integer
    Dim year As Integer
    Public Property ReportPreviousYear() As Integer
        Get
            Return previous_year
        End Get
        Set(ByVal value As Integer)
            previous_year = value
        End Set
    End Property
    Public Property ReportYear() As Integer
        Get
            Return year
        End Get
        Set(ByVal value As Integer)
            year = value
        End Set
    End Property
    Private Sub viewReport()
        Try

            Dim report As New CrystalDecisions.CrystalReports.Engine.ReportDocument

            report = New crptComparativeSalesReport

            Dim myConnectionInfo As New ConnectionInfo
            Dim myArrayList As ArrayList = New ArrayList()
            With myConnectionInfo
                .ServerName = ConfigurationManager.AppSettings("crLogonServername")
                .UserID = ConfigurationManager.AppSettings("crLogonUserID")
                .Password = ConfigurationManager.AppSettings("crLogonPassword")
                .DatabaseName = ConfigurationManager.AppSettings("crLogonDb")
            End With
            Printing.SetDBLogonForReport(myConnectionInfo, report)
            report.SetParameterValue("previous_year", previous_year)
            report.SetParameterValue("year", year)

            CrystalReportViewer1.ReportSource = report
        Catch ex As Exception
            MsgBox(ex, MsgBoxStyle.Exclamation)
        End Try
    End Sub

    Private Sub FormComparativeSalesReport_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        viewReport()
    End Sub
End Class