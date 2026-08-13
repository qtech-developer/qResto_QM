Imports Codes
Imports GlobalVariables
Public Class FormOverride
    Dim rules As New OverrideCode
    Dim mstatus As Boolean
    Public Property status() As Boolean
        Get
            Return mstatus
        End Get
        Set(ByVal value As Boolean)
            mstatus = value
        End Set
    End Property
    Private Sub btnOk_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnOk.Click
        Dim dt As DataTable = rules.mCheckLoginOverride(txtUsername.Text, txtPassword.Text)
        If dt.Rows.Count > 0 Then
            mGlobalVariables.mVoidUserID = dt.Rows(0)(0)
            mstatus = True
            Dim frm As New Reason
            frm.ShowDialog()
            Me.Close()
        Else
            mstatus = False
            MsgBox("Invalid username or password", MsgBoxStyle.Critical, "Login")
        End If
    End Sub
    Private Sub Override_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        txtUsername.Focus()
        mstatus = False
    End Sub
End Class