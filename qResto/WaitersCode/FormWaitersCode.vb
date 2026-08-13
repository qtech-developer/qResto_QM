Imports Codes
Imports CommonFunction
Imports GlobalVariables
Public Class FormWaitersCode
    Dim rules As New WaitersCodes
    Dim com_func As New mCommonFunction
    Private Sub btnOK_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnOK.Click
        Dim dt As DataTable = rules.mCheckWaitersCode(txtCode.Text)
        If dt.Rows.Count > 0 Then
            mGlobalVariables.mWaiterID = dt.Rows(0)(0)
            mGlobalVariables.mWaiterName = dt.Rows(0)(1)
            mGlobalVariables.mWaiterIsSupervisor = dt.Rows(0)(2)
            mGlobalVariables.mCustomerCount = txtCustomerCount.Value
            Me.DialogResult = System.Windows.Forms.DialogResult.OK
            Me.Close()
        Else
            MsgBox("Wrong code", MsgBoxStyle.Exclamation, "Code")
            txtCode.Text = ""
            txtCode.Focus()
        End If

    End Sub
End Class