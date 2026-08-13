Imports Codes
Imports CrystalDecisions.Shared
Imports System.Configuration
Imports System.Text

Public Class FormEJournal
    Dim rules As New EJournalCodes
    Dim printing As New Printing
    Dim rules_yreading As New YReadingCodes
    Private Sub btnSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSave.Click
        generate_ejournal(txtStartDate.Text, txtEndDate.Text)
        toNotepad()
    End Sub
    Private Sub toNotepad()
        Dim saveFileDialog1 As New SaveFileDialog()
        saveFileDialog1.Filter = "Text File|*.txt"
        saveFileDialog1.Title = "E-Journal"
        If saveFileDialog1.ShowDialog = System.Windows.Forms.DialogResult.OK Then
            RichTextBox1.SaveFile(saveFileDialog1.FileName, RichTextBoxStreamType.PlainText)
            MsgBox("Saved!", MsgBoxStyle.Information, "qResto")
        End If
    End Sub
    Private Sub generate_ejournal(ByVal start_date As Date, ByVal end_date As Date)
        RichTextBox1.Text = ""
        Dim temp_date As Date = start_date
        While temp_date <= end_date
            Dim dt As DataTable = rules.mGetEJUserLogins(temp_date)
            If dt.Rows.Count > 0 Then
                For a As Integer = 0 To dt.Rows.Count - 1
                    Dim login As DateTime = dt.Rows(a)("login")
                    Dim logout As DateTime = dt.Rows(a)("logout")
                    Dim shift_id As Integer = dt.Rows(a)("id")
                    'OR's
                    Dim report As CrystalDecisions.CrystalReports.Engine.ReportDocument
                    report = OR_report(login, logout)
                    export_to_pdf(report)
                    RichTextBox1.Text += Environment.NewLine & GetTextFromPDF(Application.StartupPath() & "\journal.pdf")
                    'XREADING
                    report = xReading(shift_id)
                    export_to_pdf(report)
                    RichTextBox1.Text += Environment.NewLine & GetTextFromPDF(Application.StartupPath() & "\journal.pdf")
                    'YREADING
                    If rules_yreading.mCheckYReadingPrint(shift_id) > 0 Then
                        report = yReading(shift_id)
                        export_to_pdf(report)
                        RichTextBox1.Text += Environment.NewLine & Environment.NewLine & GetTextFromPDF(Application.StartupPath() & "\journal.pdf")
                    End If
                    Dim last_shift As Integer = rules.mGetLastShift(temp_date)
                    If shift_id = last_shift Then
                        'ZREADING
                        report = ZReading(temp_date)
                        export_to_pdf(report)
                        RichTextBox1.Text += Environment.NewLine & Environment.NewLine & GetTextFromPDF(Application.StartupPath() & "\journal.pdf")
                    End If
                Next
            End If
            temp_date = temp_date.AddDays(1)
        End While
    End Sub
    Private Sub export_to_pdf(ByVal report As CrystalDecisions.CrystalReports.Engine.ReportDocument)
        Try
            Dim FileToDelete As String

            FileToDelete = Application.StartupPath() & "\journal.pdf"

            If System.IO.File.Exists(FileToDelete) = True Then

                System.IO.File.Delete(FileToDelete)

            End If


            Dim CrExportOptions As ExportOptions
            Dim CrDiskFileDestinationOptions As New DiskFileDestinationOptions()
            Dim CrFormatTypeOptions As New PdfRtfWordFormatOptions
            CrDiskFileDestinationOptions.DiskFileName = Application.StartupPath() & "\journal.pdf"
            CrExportOptions = report.ExportOptions
            With CrExportOptions
                .ExportDestinationType = ExportDestinationType.DiskFile
                .ExportFormatType = ExportFormatType.PortableDocFormat
                .DestinationOptions = CrDiskFileDestinationOptions
                .FormatOptions = CrFormatTypeOptions
            End With
            report.Export()
            'DocumentConverter.ToDocument("C:\\test.pdf", "C:\\test.txt", "")
        Catch ex As Exception
            MsgBox(ex.ToString)
        End Try
    End Sub
    Public Shared Function GetTextFromPDF(ByVal PdfFileName As String) As String
        Dim oReader As New iTextSharp.text.pdf.PdfReader(PdfFileName)
        Dim text As New StringBuilder()
        Dim sOut As String = ""

        For i As Integer = 1 To oReader.NumberOfPages
            Dim its As New iTextSharp.text.pdf.parser.SimpleTextExtractionStrategy
            sOut = iTextSharp.text.pdf.parser.PdfTextExtractor.GetTextFromPage(oReader, i, its)
            sOut = Encoding.UTF8.GetString(ASCIIEncoding.Convert(Encoding.Default, Encoding.UTF8, Encoding.Default.GetBytes(sOut)))
            text.Append(sOut)
        Next
        'sOut = sOut.Replace("/n", Environment.NewLine)
        oReader.Close()
        Return text.ToString

    End Function
    Private Function OR_report(ByVal start_date As Date, ByVal end_date As Date) As CrystalDecisions.CrystalReports.Engine.ReportDocument

        Dim report As New CrystalDecisions.CrystalReports.Engine.ReportDocument
        report = New crptEJournalOR
        'reportPath = Application.StartupPath & "\" & "crptDeliveryReport.rpt"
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
        report.SetParameterValue("@start_date", start_date)
        report.SetParameterValue("@end_date", end_date)
        report.SetParameterValue("is_reprint", False)
        report.SetParameterValue("copy", "")

        Return report
    End Function
    Private Function xReading(ByVal shift_id As Integer) As CrystalDecisions.CrystalReports.Engine.ReportDocument

        Dim report As New CrystalDecisions.CrystalReports.Engine.ReportDocument
        report = New crptEJournalXReading
        'reportPath = Application.StartupPath & "\" & "crptDeliveryReport.rpt"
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
        report.SetParameterValue("@shift_id", shift_id)

        Return report
    End Function
    Private Function yReading(ByVal shift_id As Integer) As CrystalDecisions.CrystalReports.Engine.ReportDocument

        Dim report As New CrystalDecisions.CrystalReports.Engine.ReportDocument
        report = New crptEJournalYReading
        'reportPath = Application.StartupPath & "\" & "crptDeliveryReport.rpt"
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
        report.SetParameterValue("@shift_id", shift_id)

        Return report
    End Function
    Private Function ZReading(ByVal _date As Date) As CrystalDecisions.CrystalReports.Engine.ReportDocument

        Dim report As New CrystalDecisions.CrystalReports.Engine.ReportDocument
        report = New crptEJournalZReading
        'reportPath = Application.StartupPath & "\" & "crptDeliveryReport.rpt"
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
        report.SetParameterValue("@date", _date)
        Return report
    End Function
End Class