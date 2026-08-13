Imports Codes
Imports CommonFunction
Public Class FormStarMallSettings
    Dim rules As New StarMallSettingsCodes
    Dim com_func As New mCommonFunction
    Dim id As Integer = 0
    Dim rules_ftp As New FTPCodes
    Dim id_ftp As Integer = 0
    Private Sub btnSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Dim result As String = rules.mInsertUpdateStarMallSettings(id, txtSales_dept_code.Text, _
        txtstall_code.Text, txtContract_number.Text)
        If IsNumeric(result) Then
            MsgBox("Saved!", MsgBoxStyle.Information, "qResto")
        Else
            MsgBox(result, MsgBoxStyle.Critical, "qResto")
        End If
    End Sub
    Private Sub fill_grid()
        Dim dt As DataTable = rules.mSelectStarMallSettings("")
        If dt.Rows.Count() > 0 Then
            id = dt.Rows(0)("id")
            txtSales_dept_code.Text = dt.Rows(0)("sales_dept_code")
            txtstall_code.Text = dt.Rows(0)("stall_code")
            txtContract_number.Text = dt.Rows(0)("contract_number")
        End If
    End Sub
    Private Sub StarMallSettings_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        fill_grid()
        fill_grid_ftp()
    End Sub
    Private Sub btnSaveFtp_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSaveFtp.Click
        Dim result As String = rules_ftp.mInsertUpdateFTP(id_ftp, txtHost.Text, _
      txtUsername.Text, _
      txtPassword.Text, txtHostPing.Text)
        If IsNumeric(result) Then
            MsgBox("Saved!", MsgBoxStyle.Information, "qResto")
        Else
            MsgBox(result, MsgBoxStyle.Critical, "qResto")
        End If
    End Sub
    Private Sub fill_grid_ftp()
        Dim dt As DataTable = rules_ftp.mSelectFTP("")
        If dt.Rows.Count() > 0 Then
            id_ftp = dt.Rows(0)("id")
            txtHost.Text = dt.Rows(0)("host")
            txtUsername.Text = dt.Rows(0)("username")
            txtPassword.Text = dt.Rows(0)("password")
            txtHostPing.Text = dt.Rows(0)("host_ping")
        End If
    End Sub

    Private Sub PictureBox1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PictureBox1.Click
        If FolderBrowserDialog1.ShowDialog = System.Windows.Forms.DialogResult.OK Then
            txtHostPing.Text = FolderBrowserDialog1.SelectedPath.ToString
        End If
    End Sub
End Class