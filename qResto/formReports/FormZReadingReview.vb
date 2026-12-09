Imports CommonControls
Imports CommonFunction
Imports GlobalVariables
Imports Codes
Imports CrystalDecisions.Shared
Imports System.Configuration
Public Class FormZReadingReview
    Dim rules_user As New UserCodes
    Dim com_func As New mCommonFunction
    Dim rules As New ZReadingCodes
    Private report As New CrystalDecisions.CrystalReports.Engine.ReportDocument
    Private Sub ViewReading(ByVal cutoff_date As DateTime)
        Try
            ReleaseReport()
            'Dim reportPath As String
            report = New crptZReadingReview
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
            report.SetParameterValue("@cutoff_date", cutoff_date)
            CrystalReportViewer1.ReportSource = report
        Catch ex As Exception
            MsgBox(ex, MsgBoxStyle.Exclamation)

        End Try
    End Sub

    Private Sub btnView_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnView.Click
        Dim result As String = rules.mInsertReprint(txtDate.Text)
        If result = 0 Then
            ViewReading(txtDate.Text)
        Else
            MsgBox("Z Reading has already been reprinted!", MsgBoxStyle.Exclamation, "qResto")
        End If

    End Sub

    Private Sub ReleaseReport()
        CrystalReportViewer1.ReportSource = Nothing
        If report IsNot Nothing Then
            report.Close()
            report.Dispose()
            report = Nothing
        End If
    End Sub

    Private Sub FormZReadingReview_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
        ReleaseReport()
    End Sub
End Class