Imports Codes
Imports CommonFunction
Imports System.Windows.Forms
Imports GlobalVariables
Imports System.Net

Public Class FormUploadSalesZReading
    Dim mDT As DataTable
    Public Property DT() As DataTable
        Get
            Return mDT
        End Get
        Set(ByVal value As DataTable)
            mDT = value
        End Set
    End Property
    Dim rules As New StarMallSettingsCodes
    Dim rules_mallsettings As New StarMallSettingsCodes
    Dim rules_payment As New PaymentCodes
    Dim rules_zreport As New ZReadingCodes
    Private Function sales(ByVal cutoff_date As DateTime) As String
        Dim result As String = ""
        Dim dt As DataTable = rules.mGetRobinsonsReportByDate(cutoff_date)
        If dt.Columns.Count > 0 Then
            For a As Integer = 0 To dt.Columns.Count - 1
                result &= dt.Rows(0)(a) & Environment.NewLine
            Next
        End If
        result = result.TrimEnd()
        Return result
    End Function
#Region "Background Worker"
    Private Sub bWorker_DoWork(ByVal sender As Object, ByVal e As System.ComponentModel.DoWorkEventArgs) Handles bWorker.DoWork
        Try
            For a As Integer = 0 To mDT.Rows.Count - 1
                Dim cutoff_date As DateTime = mDT.Rows(a)(0)
                Dim file_name_str As String = file_name(cutoff_date)
                Label1.Text = "Uploading " & file_name_str & " file to RLC server please wait..."
                ftpFilePath = host & file_name_str
                Dim request As FtpWebRequest = DirectCast(WebRequest.Create(ftpFilePath), FtpWebRequest)
                request.Credentials = New NetworkCredential(username, password)
                request.Method = System.Net.WebRequestMethods.Ftp.UploadFile
                request.UseBinary = True
                request.UsePassive = True
                Dim fileStream() As Byte = System.Text.Encoding.UTF8.GetBytes(sales(cutoff_date))
                Dim requestStream As System.IO.Stream = request.GetRequestStream()
                For offset As Integer = 0 To fileStream.Length Step 1024
                    ' bWorker.ReportProgress(CType(offset / fileStream.Length * pBar.Maximum, Integer))
                    Dim chSize As Integer = fileStream.Length - offset
                    If chSize > 1024 Then chSize = 1024
                    requestStream.Write(fileStream, offset, chSize)
                Next
                requestStream.Close()
                requestStream.Dispose()
                ' Dim result_insert As String = rules.mInsertUploadingOfSales(cutoff_date)
            Next
        Catch ex As Exception
            e.Cancel = True
        End Try
    End Sub
    Private Sub bWorker_RunWorkerCompleted(ByVal sender As Object, ByVal e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bWorker.RunWorkerCompleted
        If e.Cancelled = False Then
            MsgBox("Sales file successfully sent to RLC server", MsgBoxStyle.Information, "qResto")
            Me.Close()

        Else
            MsgBox("Sales file is not sent to RLC server. Please contact your POS vendor", MsgBoxStyle.Exclamation, "qResto")
            PictureBox1.Visible = False
            btnTryAgain.Visible = True
        End If

    End Sub
#End Region
    Dim rules_ftp As New FTPCodes
    Dim host As String
    Dim username As String
    Dim password As String
    Dim ftpFilePath As String
    'Dim file_name As String
    Private Sub fill_grid_ftp()
        Dim dt As DataTable = rules_ftp.mSelectFTP("")
        If dt.Rows.Count() > 0 Then
            host = dt.Rows(0)("host")
            username = dt.Rows(0)("username")
            password = dt.Rows(0)("password")
        End If
    End Sub
    Private Function file_name(ByVal cutoff_date As DateTime) As String
        Dim result As String = ""
        Dim pos_number As String = ""
        Dim dt As DataTable = rules_payment.mGetTerminalName()
        If dt.Rows.Count > 0 Then
            pos_number = CInt(dt.Rows(0)(0)).ToString("D2")
        End If
        Dim tenant_code As String = rules_mallsettings.mGetLastFourCharacterOfTenantCode
        Dim counter As Integer = rules.mGetUploadingOfSales(cutoff_date)
        Dim cc As String = counter
        result = tenant_code & CDate(cutoff_date).Month.ToString("D2") & CDate(cutoff_date).Day.ToString("D2") & "." & pos_number & cc
        Return result
    End Function
    Private Sub FormUploadSales_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Control.CheckForIllegalCrossThreadCalls = False
        fill_grid_ftp()
        bWorker.RunWorkerAsync()
    End Sub

    Private Sub btnTryAgain_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnTryAgain.Click
        bWorker.RunWorkerAsync()
    End Sub

    Private Sub btnClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub
End Class