Imports Codes
Public Class InitialMoney
    Dim rules As New LoginCodes
    Dim frmLogin As New FormLogin
    Dim param As New LoginVariables
    Private Sub btnOk_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnOk.Click
        Dim initial_money As Decimal = 0
        If Not IsNumeric(txtAmount.Text) Then
            initial_money = 0
        Else
            initial_money = txtAmount.Text
        End If
        Dim result As String = rules.mInsertInitialMoney(LoginVariables.mUserID, initial_money)
        If IsNumeric(result) Then
            Me.Close()
        Else
            MsgBox(result, MsgBoxStyle.Critical, "Error!")
        End If
    End Sub
    Private Sub InitialMoney_Shown(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Shown
        txtAmount.Focus()
    End Sub
End Class