Imports Codes
Imports CommonFunction
Imports GlobalVariables
Imports System.Windows.Forms

Public Class FormBIR
    Dim rules As New BIRCodes
    Dim com_func As New mCommonFunction
    Dim id As Integer = 0
    Private Sub btnSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Dim result As String = rules.mInsertUpdateBIR(id, rbtnYes.Checked, _
        ddlOR_Prefix.SelectedIndex + 1, _
  txtAccreditation_no.Text, _
  txtacc_date_issued.Text, _
  txtacc_valid_until.Text, _
  txtptu_no.Text, _
  txtptu_date_issued.Text, _
  txtptu_valid_until.Text, _
  txtReleased_date.Text, _
  txtRelease_no.Text, _
  txtSN.Text, _
  txtMin.Text)
        If IsNumeric(result) Then
            MsgBox("Saved!, system will restart automatically", MsgBoxStyle.Information, "qResto")
            Process.Start(Application.ExecutablePath)
            Application.Exit()

        Else
            MsgBox(result, MsgBoxStyle.Critical, "qResto")
        End If
    End Sub
    Private Sub fill_grid()
        Dim dt As DataTable = rules.mSelectBIR("")
        If dt.Rows.Count() > 0 Then
            id = dt.Rows(0)("id")
            If dt.Rows(0)("is_vat_reg") = True Then
                rbtnYes.Checked = True
                rbtnNo.Checked = False
            Else
                rbtnYes.Checked = False
                rbtnNo.Checked = True
            End If
            ddlOR_Prefix.SelectedIndex = dt.Rows(0)("or_prefix") - 1
            txtAccreditation_no.Text = dt.Rows(0)("accreditation_no")
            txtacc_date_issued.Text = dt.Rows(0)("acc_date_issued")
            txtacc_valid_until.Text = dt.Rows(0)("acc_valid_until")
            txtptu_no.Text = dt.Rows(0)("ptu_no")
            txtptu_date_issued.Text = dt.Rows(0)("ptu_date_issued")
            txtptu_valid_until.Text = dt.Rows(0)("ptu_valid_until")
            txtReleased_date.Text = dt.Rows(0)("released_date")
            txtRelease_no.Text = dt.Rows(0)("release_no")
            txtSN.Text = dt.Rows(0)("sn")
            txtMin.Text = dt.Rows(0)("min")
        End If
    End Sub
    Private Sub BIR_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        ddlOR_Prefix.SelectedIndex = 0
        fill_grid()
    End Sub
End Class