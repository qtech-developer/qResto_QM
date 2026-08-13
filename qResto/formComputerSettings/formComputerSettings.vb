Imports Codes
Imports CommonFunction
Imports System.Net.NetworkInformation
Imports System.Windows.Forms
Imports CSharpFunction
Public Class formComputerSettings
    Dim rules As New ComputerSettingsCodes
    Dim com_func As New mCommonFunction
    Dim CSharp As New CSharpFunctions
    Dim id As Integer = 0

    Private Sub btnSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSave.Click
        'Malls
        '0 = None
        '1 = StarMall
        '2 = Robinsons
        '3 = Eastwood
        'Printer 0=Codesoft 1=EPSON
        Dim result As String = rules.mInsertUpdateComputerSettings(id, _
                                                                           txtCol.Text, _
                                                                           txtPole_display_com_port.Text, _
                                                                           rbtnOn.Checked, _
                                                                           txtProcess_summary_location.Text, _
                                                                           rbtnPrintORHeaderFirstON.Checked, _
                                                                           txtor_header_location.Text, _
                                                                           rbtnWaiterOn.Checked, _
                                                                           rbtnSitDown.Checked, _
                                                                           txtServer_IP_ADDRESS.Text, _
                                                                           rbtnCutoffHoursOn.Checked, _
                                                                           rbtnCutoffDay1.Checked, _
                                                                           Date.Today + " " + txtCutoffHoursStart.Text, _
                                                                           Date.Today + " " + txtCutoffHoursEnd.Text, _
                                                                           rbtnFTP.Checked, _
                                                                           ddlMall.SelectedIndex, _
                                                                           rbtnPrinterEpson.Checked, _
                                                                           chkbxPrintProcessSummary.Checked)
        If IsNumeric(result) Then
            MsgBox("Saved, system will restart automatically", MsgBoxStyle.Information, "Computer Settings")
            Process.Start(Application.ExecutablePath)
            Application.Exit()
        Else
            MsgBox(result, MsgBoxStyle.Critical, "Computer Settings")
        End If
    End Sub
    Private Function fill_textbox() As DataTable
        Dim dt As DataTable = rules.mSelectComputerSettings("")
        If dt.Rows.Count > 0 Then
            id = dt.Rows(0)("id").ToString
            txtCol.Text = dt.Rows(0)("col").ToString
            txtPole_display_com_port.Text = dt.Rows(0)("pole_display_com_port").ToString
            If dt.Rows(0)("pole_display") = True Then
                rbtnOn.Checked = True
                rbtnOff.Checked = False
            Else
                rbtnOn.Checked = False
                rbtnOff.Checked = True
            End If
            txtProcess_summary_location.Text = dt.Rows(0)("process_summary_location")
            If dt.Rows(0)("waiters_kiosk") = True Then
                rbtnWaiterOn.Checked = True
                rbtnWaiterOff.Checked = False
            Else
                rbtnWaiterOn.Checked = False
                rbtnWaiterOff.Checked = True
            End If
            If dt.Rows(0)("resto_type_sit_down") = True Then
                rbtnSitDown.Checked = True
                rbtnFastFood.Checked = False
            Else
                rbtnSitDown.Checked = False
                rbtnFastFood.Checked = True
            End If
            txtServer_IP_ADDRESS.Text = dt.Rows(0)("server_ip_address")
            If dt.Rows(0)("print_or_header_first") = True Then
                rbtnPrintORHeaderFirstON.Checked = True
                rbtnPrintORHeaderFirstOFF.Checked = False
            Else
                rbtnPrintORHeaderFirstON.Checked = False
                rbtnPrintORHeaderFirstOFF.Checked = True
            End If
            txtor_header_location.Text = dt.Rows(0)("or_header_location")

            If dt.Rows(0)("cutoff_hour") = True Then
                rbtnCutoffHoursOn.Checked = True
                rbtnCutoffHoursOff.Checked = False
            Else
                rbtnCutoffHoursOn.Checked = False
                rbtnCutoffHoursOff.Checked = True
            End If
            If dt.Rows(0)("cutoff_day") = True Then
                rbtnCutoffDay1.Checked = True
                rbtnCutoffDay2.Checked = False
            Else
                rbtnCutoffDay1.Checked = False
                rbtnCutoffDay2.Checked = True
            End If
            txtCutoffHoursStart.Text = dt.Rows(0)("cutoff_start")
            txtCutoffHoursEnd.Text = dt.Rows(0)("cutoff_end")
            If dt.Rows(0)("send_via_ftp") = True Then
                rbtnFTP.Checked = True
                rbtnLocal.Checked = False
            Else
                rbtnFTP.Checked = False
                rbtnLocal.Checked = True
            End If
            ddlMall.SelectedIndex = dt.Rows(0)("mall")
            If dt.Rows(0)("printer") = True Then
                rbtnPrinterEpson.Checked = True
                rbtnPrinterCodeSoft.Checked = False
            Else
                rbtnPrinterEpson.Checked = False
                rbtnPrinterCodeSoft.Checked = True
            End If
            chkbxPrintProcessSummary.Checked = dt.Rows(0)("print_process_summary")
        End If
        Return dt
    End Function
    Private Sub ComputerSettings_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        fill_textbox()
    End Sub

End Class