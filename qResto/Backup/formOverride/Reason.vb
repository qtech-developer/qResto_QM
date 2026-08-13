Imports Codes
Imports GlobalVariables
Public Class Reason
    Dim rules As New OverrideCode
    Private Sub btnOK_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnOK.Click
        mGlobalVariables.mReason = txtreason.Text
        Me.Close()
    End Sub
End Class