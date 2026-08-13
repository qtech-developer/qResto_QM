Imports Codes
Imports CommonFunction
Public Class FormFTP
    Dim rules As New FTPCodes
    Dim com_func As New mCommonFunction
    Dim id As Integer = 0
    Private Sub btnSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Dim result As String = rules.mInsertUpdateFTP(id, txtHost.Text, _
        txtUsername.Text, _
        txtPassword.Text, "")
        If IsNumeric(result) Then
            MsgBox("Saved!", MsgBoxStyle.Information, "qResto")
        Else
            MsgBox(result, MsgBoxStyle.Critical, "qResto")
        End If
    End Sub
    Private Sub fill_grid()
        Dim dt As DataTable = rules.mSelectFTP("")
        If dt.Rows.Count() > 0 Then
            id = dt.Rows(0)("id")
            txtHost.Text = dt.Rows(0)("host")
            txtUsername.Text = dt.Rows(0)("username")
            txtPassword.Text = dt.Rows(0)("password")
        End If
    End Sub
    Private Sub FTP_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        fill_grid()
    End Sub
End Class