Imports CrystalDecisions.Shared
Imports System.Configuration
Imports Codes
Public Class FormReceipt
    Dim rules As New ReportCodes
    Private Sub btnView_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnView.Click
        ViewReport()
    End Sub
    Private Sub ViewReport()
        Try
            Dim report As New CrystalDecisions.CrystalReports.Engine.ReportDocument
            report = New crptReprintOR
            Dim myConnectionInfo As New ConnectionInfo
            Dim myArrayList As ArrayList = New ArrayList()
            With myConnectionInfo
                .ServerName = ConfigurationManager.AppSettings("crLogonServername")
                .UserID = ConfigurationManager.AppSettings("crLogonUserID")
                .Password = ConfigurationManager.AppSettings("crLogonPassword")
                .DatabaseName = ConfigurationManager.AppSettings("crLogonDb")
            End With
            Printing.SetDBLogonForReport(myConnectionInfo, report)
            report.SetParameterValue("@or_no", txtORNo.Text)
            report.SetParameterValue("copy", "")
            report.SetParameterValue("is_reprint", True)
            rptReceipt.ReportSource = report
        Catch ex As Exception
            MsgBox(ex.ToString, MsgBoxStyle.Exclamation)
        End Try
    End Sub

    Private Sub btnPrint_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnPrint.Click
        If rules.mVerifyORIfExist(txtORNo.Text) > 0 Then
            Dim report As New CrystalDecisions.CrystalReports.Engine.ReportDocument
            report = New crptReprintOR
            Dim myConnectionInfo As New ConnectionInfo
            Dim myArrayList As ArrayList = New ArrayList()
            With myConnectionInfo
                .ServerName = ConfigurationManager.AppSettings("crLogonServername")
                .UserID = ConfigurationManager.AppSettings("crLogonUserID")
                .Password = ConfigurationManager.AppSettings("crLogonPassword")
                .DatabaseName = ConfigurationManager.AppSettings("crLogonDb")
            End With
            Printing.SetDBLogonForReport(myConnectionInfo, report)
            report.SetParameterValue("@or_no", txtORNo.Text)
            report.SetParameterValue("copy", "")
            report.SetParameterValue("is_reprint", True)
            report.PrintToPrinter(1, False, 0, 0)
            Dim result As String = rules.mInsertReprintedOR(txtORNo.Text)
            If Not IsNumeric(result) Then
                MsgBox(result, MsgBoxStyle.Critical, "Error!")
            End If
        Else
            MsgBox("OR Number does not exist", MsgBoxStyle.Exclamation, "Reprint")
        End If
    End Sub
End Class