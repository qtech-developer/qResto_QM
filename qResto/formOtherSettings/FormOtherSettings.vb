Imports Codes
Imports CommonFunction
Public Class FormOtherSettings
    Dim rules As New OtherSettingsCodes
    Dim com_func As New mCommonFunction
    Dim id As Integer = 0
    Private Sub btnSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Dim result As String = rules.mInsertUpdateOtherSettings(id, txtAlarm.Text, _
        txtExtend.Text, chkPlay_Sound.Checked, _
        chkAutoExtend.Checked)
        If IsNumeric(result) Then

            MsgBox("Saved!", MsgBoxStyle.Information, "qHars")
        Else
            MsgBox(result, MsgBoxStyle.Critical, "qHars")
        End If
    End Sub
    Private Function fill_textbox() As DataTable
        Dim dt As DataTable = rules.mSelectOtherSettings("")
        If dt.Rows.Count > 0 Then
            id = dt.Rows(0)("id").ToString
            txtAlarm.Text = dt.Rows(0)("alarm").ToString
            txtExtend.Text = dt.Rows(0)("extend").ToString
            chkPlay_Sound.Checked = dt.Rows(0)("play_sound").ToString
            chkAutoExtend.Checked = dt.Rows(0)("auto_extend").ToString
        End If
        Return dt
    End Function
    Private Sub OtherSettings_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        fill_textbox()
    End Sub

    Private Sub chkAutoExtend_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkAutoExtend.CheckedChanged
        lblminutes.Visible = chkAutoExtend.Checked
        txtExtend.Visible = chkAutoExtend.Checked
    End Sub
End Class