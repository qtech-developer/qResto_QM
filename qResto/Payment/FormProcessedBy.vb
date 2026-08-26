Imports CommonFunction
Imports Codes

Public Class FormProcessedBy
    Dim rules_user As New UserCodes
    Dim com_func As New mCommonFunction
    Public processed_by_user As String

    Private Sub FormProcessedBy_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        com_func.FillDropDownList("Please Select", rules_user.mSelectUser(""), "name", "id", processorComboBox)
    End Sub

    Private Sub btnOK_Click(sender As Object, e As EventArgs) Handles btnOK.Click
        If (processorComboBox.SelectedIndex <= 0) Then
            MsgBox("Please select a user first!", MsgBoxStyle.Exclamation, "qResto")
            Return
        End If

        If MsgBox("This user processed this transaction?", MsgBoxStyle.YesNo Or MsgBoxStyle.Question, "qResto") = MsgBoxResult.Yes Then
            processed_by_user = processorComboBox.Text
            Me.Close()
        End If
    End Sub

    Private Sub CloseButton1_Click(sender As Object, e As EventArgs) Handles CloseButton1.Click

    End Sub
End Class