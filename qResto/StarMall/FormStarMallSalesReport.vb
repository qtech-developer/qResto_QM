Imports Codes
Imports CommonFunction
Imports System.Windows.Forms
Imports GlobalVariables
Public Class FormStarMallSalesReport
    Dim rules As New StarMallSettingsCodes
    Dim rules_mallsettings As New StarMallSettingsCodes
    Dim rules_payment As New PaymentCodes
    Dim rules_zreading As New ZReadingCodes
    Dim com_func As New mCommonFunction
    Private Sub btnSaveFile_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSaveFile.Click
        ''Dim RichTextBox1 As New RichTextBox
        'RichTextBox1.Text = sales01()
        'Dim pos_number As String = ""
        'Dim dt As DataTable = rules_payment.mGetTerminalName()
        'If dt.Rows.Count > 0 Then
        '    pos_number = CInt(dt.Rows(0)(0)).ToString("D2")
        'End If
        'Dim tenant_code As String = rules_mallsettings.mGetLastFourCharacterOfTenantCode
        'Dim counter As Integer = rules.mGetUploadingOfSales(txtDate.Text)
        'Dim cc As String = counter
        'Dim saveFileDialog1 As New FolderBrowserDialog
        'saveFileDialog1.Description = "Upload Sales"
        'If saveFileDialog1.ShowDialog = Windows.Forms.DialogResult.OK Then
        '    Dim path As String = saveFileDialog1.SelectedPath.ToString + "\" + tenant_code & CDate(txtDate.Text).Month.ToString("D2") & CDate(txtDate.Text).Day.ToString("D2") & "." & pos_number & cc
        '    RichTextBox1.SaveFile(path, RichTextBoxStreamType.PlainText)
        '    Dim result_insert As String = rules.mInsertUploadingOfSales(txtDate.Text)
        '    MsgBox("Saved!", MsgBoxStyle.Information, "qResto")
        'End If
  
        Dim frm As New FormUploadSales()
        frm.DT = rules_zreading.mGetZReadingCutoffDateByDate(txtStartDate.Text, txtEndDate.Text)
        frm.ShowDialog()

    End Sub
    'Private Function sales01() As String
    '    Dim result As String = ""
    '    Dim dt As DataTable = rules.mGetRobinsonsReportByDate(txtDate.Text)
    '    If dt.Columns.Count > 0 Then
    '        For a As Integer = 0 To dt.Columns.Count - 1
    '            result &= dt.Rows(0)(a) & Environment.NewLine
    '        Next
    '    End If
    '    Return result
    'End Function

    Private Sub FormStarMallSalesReport_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        fill_grid()
        txtEndDate.MaxDate = DateAdd(DateInterval.Day, -1, DateTime.Now.Date)
    End Sub
    Private Sub fill_grid()
        com_func.FillGrid(rules.mSelectStarMallSettingsGrid(txtSearch.Text), QDataGridView1)
    End Sub

    Private Sub txtSearch_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtSearch.TextChanged
        fill_grid()
    End Sub
End Class