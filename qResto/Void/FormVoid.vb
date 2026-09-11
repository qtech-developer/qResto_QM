Imports Override
Imports GlobalVariables
Imports Codes
Imports Reports
Public Class FormVoid
    Dim rules As New VoidCodes
    Dim printing As New Printing
    Private Sub btnVoid_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnVoid.Click
        If rules.mCheckOR(QTextBox1.Text) = 0 Then
            MsgBox("OR No. does not exist", MsgBoxStyle.Exclamation, "Void")
            Exit Sub
        End If
        If rules.mCheckVoidedOR(QTextBox1.Text) = 0 Then
            Dim a As Integer = MsgBox("Are you sure you want to void this or number?", MsgBoxStyle.YesNo, "Void")
            If a = vbYes Then
                If mGlobalVariables.mOverride = True Then
                    Dim frm As New Reason
                    frm.ShowDialog()
                    void()
                Else
                    Dim frm As New FormOverrideByCode
                    frm.ShowDialog()
                    If frm.status = True Then
                        void()
                    End If
                End If
            End If
           
        Else
            MsgBox("OR No. is already voided", MsgBoxStyle.Information, "Void")
        End If

    End Sub
    Private Sub void()
        insertVoidOR()
        PrintVoidOR()
        MsgBox("OR No. " & QTextBox1.Text & " has been voided.", MsgBoxStyle.Information, "Void")
    End Sub
    Private Sub insertVoidOR()
        Dim result As String = rules.mInsertVoidOR(QTextBox1.Text)
    End Sub
    Private Sub PrintVoidOR()
        Printing.PrintVoidOR(QTextBox1.Text)
    End Sub
End Class