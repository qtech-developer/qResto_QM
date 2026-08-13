Imports Codes
Imports CommonFunction
Imports System.Windows.Forms
Imports GlobalVariables
Imports System.Net
Imports System.IO

Public Class FormUploadSales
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
    Dim rules_StarMall As New StarMallCodes
    Dim rules_Robinsons As New RobinsonsCodes
    Dim rules_Eastwood As New EastwoodCodes
    Dim rules_EastwoodTextFileCodes As New EastwoodTextFileCodes
    Dim rules_Ayala As New AyalaCodes
#Region "Background Worker"
    Private Sub bWorker_DoWork(ByVal sender As Object, ByVal e As System.ComponentModel.DoWorkEventArgs) Handles bWorker.DoWork
        Try
            Dim path As String = local_path()
            'Send Via FTP
            'Malls
            '0 = None
            '1 = StarMall
            '2 = Robinsons
            '3 = Eastwood
            '4 = Ayala
            If mGlobalVariables.mMall > 0 Then
                For a As Integer = 0 To mDT.Rows.Count - 1
                    Dim cutoff_date As DateTime = mDT.Rows(a)(0)
                    If rules_zreport.mCheckDateIfWithSales(cutoff_date) = 0 Then
                        rules_zreport.mInsertZReadingWithoutSales(cutoff_date)
                    End If
                    If mGlobalVariables.mMall = 1 Then
                        'STARMALL
                        Dim file_name As String = rules_StarMall.file_name(cutoff_date)
                        If mGlobalVariables.mSendViaFTP = True Then
                            'Send Via FTP
                            SendViaFTP(file_name, rules_StarMall.StarMallTextFileResult(cutoff_date))
                        Else
                            'SaveLocaly
                            SaveLocaly(local_path() & "\" & file_name, rules_StarMall.StarMallTextFileResult(cutoff_date))
                        End If
                        Dim result_insert As String = rules.mInsertUploadingOfSales(cutoff_date, file_name)
                    ElseIf mGlobalVariables.mMall = 2 Then
                        'ROBINSONS
                        Dim file_name As String = rules_Robinsons.file_name(cutoff_date)
                        If mGlobalVariables.mSendViaFTP = True Then
                            'Send Via FTP
                            SendViaFTP(file_name, rules_Robinsons.RobinsonsTextFileResult(cutoff_date))
                        Else
                            'SaveLocaly
                            SaveLocaly(local_path() & "\" & file_name, rules_Robinsons.RobinsonsTextFileResult(cutoff_date))
                        End If
                        Dim result_insert As String = rules.mInsertUploadingOfSales(cutoff_date, file_name)
                    ElseIf mGlobalVariables.mMall = 3 Then
                        'Eastwood
                        'Daily Sales File
                        Dim file_name As String = rules_Eastwood.DailySales_File_Name(cutoff_date)
                        If mGlobalVariables.mSendViaFTP = True Then
                            'Send Via FTP
                            SendViaFTP(file_name, rules_Eastwood.Dailysales(cutoff_date))
                        Else
                            'SaveLocaly
                            SaveLocaly(local_path() & "\" & file_name, rules_Eastwood.Dailysales(cutoff_date))
                        End If
                        Dim result_insert As String = rules.mInsertUploadingOfSales(cutoff_date, file_name)

                        'Hourly Sales
                        file_name = rules_Eastwood.HourlySales_File_Name(cutoff_date)
                        If mGlobalVariables.mSendViaFTP = True Then
                            'Send Via FTP
                            SendViaFTP(file_name, rules_Eastwood.Hourlysales(cutoff_date))
                        Else
                            'Save Localy
                            SaveLocaly(local_path() & "\" & file_name, rules_Eastwood.Hourlysales(cutoff_date))
                        End If

                        result_insert = rules_EastwoodTextFileCodes.mInsertUploadingOfHourlySales(cutoff_date, file_name)

                        'Discounts
                        file_name = rules_Eastwood.Discounts_File_Name(cutoff_date)
                        If mGlobalVariables.mSendViaFTP = True Then
                            'Send Via FTP
                            SendViaFTP(file_name, rules_Eastwood.Discounts(cutoff_date))
                        Else
                            SaveLocaly(local_path() & "\" & file_name, rules_Eastwood.Discounts(cutoff_date))
                        End If

                        result_insert = rules_EastwoodTextFileCodes.mInsertUploadingOfDiscounts(cutoff_date, file_name)
                    ElseIf mGlobalVariables.mMall = 4 Then
                        Dim ayala_path As String = local_path()
                        ayala_path = ayala_path & "\" & CStr(cutoff_date.Year)
                        If Not Directory.Exists(ayala_path) Then
                            Directory.CreateDirectory(ayala_path)
                        End If
                        'Ayala Mall
                        'Daily Sales File
                        Dim file_name As String = rules_Ayala.DailySales_File_Name(cutoff_date)
                        If mGlobalVariables.mSendViaFTP = True Then
                            'Send Via FTP
                            SendViaFTP(file_name, rules_Ayala.Dailysales(cutoff_date))
                        Else
                            'SaveLocaly
                            SaveLocaly(ayala_path & "\" & file_name, rules_Ayala.Dailysales(cutoff_date))
                        End If
                        Dim result_insert As String = rules.mInsertUploadingOfSales(cutoff_date, file_name)
                        If Not IsNumeric(result_insert) Then
                            MsgBox(result_insert, MsgBoxStyle.Critical, "Error")
                        End If
                        'Hourly Sales
                        file_name = rules_Ayala.HourlySales_File_Name(cutoff_date)
                        If mGlobalVariables.mSendViaFTP = True Then
                            'Send Via FTP
                            SendViaFTP(file_name, rules_Ayala.Hourlysales(cutoff_date))
                        Else
                            'Save Localy
                            SaveLocaly(ayala_path & "\" & file_name, rules_Ayala.Hourlysales(cutoff_date))
                        End If

                        result_insert = rules_EastwoodTextFileCodes.mInsertUploadingOfHourlySales(cutoff_date, file_name)
                    End If

                Next

            End If


        Catch ex As Exception
            e.Cancel = True
        End Try
    End Sub
    Private Function local_path() As String
        Dim result As String = ""
        Dim dt As DataTable = rules_ftp.mSelectFTP("")
        If dt.Rows.Count() > 0 Then
            result = dt.Rows(0)("host_ping")
        End If
        Return result
    End Function
    Private Sub bWorker_RunWorkerCompleted(ByVal sender As Object, ByVal e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bWorker.RunWorkerCompleted
        If e.Cancelled = False Then
            If mGlobalVariables.mSendViaFTP = True Then
                MsgBox("Sales file successfully sent to RLC server", MsgBoxStyle.Information, "qResto")
            Else
                MsgBox("Successfuly Saved!", MsgBoxStyle.Information)
            End If

            Me.DialogResult = System.Windows.Forms.DialogResult.OK
        Else
            If mGlobalVariables.mSendViaFTP = True Then
                MsgBox("Sales file is not sent to RLC server. Please contact your POS vendor", MsgBoxStyle.Exclamation, "qResto")
            Else
                MsgBox("An error occured while trying to save text file in local machine. Please contact your POS vendor", MsgBoxStyle.Exclamation, "qResto")
            End If

        End If
        PictureBox1.Visible = False
        btnClose.Visible = True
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
    Private Sub SendViaFTP(ByVal file_name As String, ByVal result_string As String)
        Label1.Text = "Uploading " & file_name & " file to RLC server please wait..."
        ftpFilePath = host & file_name
        Dim request As FtpWebRequest = DirectCast(WebRequest.Create(ftpFilePath), FtpWebRequest)
        request.Credentials = New NetworkCredential(username, password)
        request.Method = System.Net.WebRequestMethods.Ftp.UploadFile
        request.UseBinary = True
        request.UsePassive = True
        Dim fileStream() As Byte = System.Text.Encoding.UTF8.GetBytes(result_string)
        Dim requestStream As System.IO.Stream = request.GetRequestStream()
        For offset As Integer = 0 To fileStream.Length Step 1024
            ' bWorker.ReportProgress(CType(offset / fileStream.Length * pBar.Maximum, Integer))
            Dim chSize As Integer = fileStream.Length - offset
            If chSize > 1024 Then chSize = 1024
            requestStream.Write(fileStream, offset, chSize)
        Next
        requestStream.Close()
        requestStream.Dispose()

    End Sub
    Private Sub SaveLocaly(ByVal path_n_filename As String, ByVal result_str As String)
        Label1.Text = "Saving " & path_n_filename
        RichTextBox1.Text = result_str
        RichTextBox1.SaveFile(path_n_filename, RichTextBoxStreamType.PlainText)
    End Sub
    Private Sub FormUploadSales_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Control.CheckForIllegalCrossThreadCalls = False
        fill_grid_ftp()
        bWorker.RunWorkerAsync()
    End Sub

    Private Sub btnClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub
End Class