Imports System.Windows.Forms
Imports Codes
Imports GlobalVariables
Imports CommonFunction

Public Class FormPaymentCustomer
    Dim rules_payment As New PaymentCodes
    Dim com_func As New mCommonFunction
    Private Sub btnSearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Dim frm As New FormSearchCustomer
        If frm.ShowDialog(Me) = System.Windows.Forms.DialogResult.OK Then
            For Each row As DataGridViewRow In QDataGridView1.Rows
                If row.Cells(0).Value = frm.CustomerID Then
                    MsgBox("Customer is already on the list.", MsgBoxStyle.Exclamation, "Customer")
                    Exit Sub
                End If
            Next
            With QDataGridView1
                Dim n As Integer = .Rows.Add()
                .Rows.Item(n).Cells(0).Value = frm.CustomerID
                .Rows.Item(n).Cells(1).Value = frm.CustomerType
                .Rows.Item(n).Cells(2).Value = frm.CustomerName
                .Rows.Item(n).Cells(3).Value = frm.CustomerZeroRated
            End With
        End If
    End Sub


    Private Sub btnOk_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnOk.Click
        For Each row As DataGridViewRow In QDataGridView1.Rows
            Dim result As String = rules_payment.mInsertCustomerTransaction(mGlobalVariables.mTransactionID, row.Cells(0).Value)
        Next
        'MsgBox("Saved!", MsgBoxStyle.Information, "Customer")
        Me.Close()
    End Sub

    Private Sub FormPaymentCustomer_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        QDataGridView1.AutoGenerateColumns = False
        fill_grid()
    End Sub
    Private Sub fill_grid()
        QDataGridView1.Rows.Clear()
        Dim dt As DataTable = rules_payment.mSelectCustomerTransaction(mGlobalVariables.mTransactionID)
        If dt.Rows.Count > 0 Then
            For a As Integer = 0 To dt.Rows.Count - 1
                With QDataGridView1
                    Dim n As Integer = .Rows.Add()
                    .Rows.Item(n).Cells(0).Value = dt.Rows(a)("id")
                    .Rows.Item(n).Cells(1).Value = dt.Rows(a)("type")
                    .Rows.Item(n).Cells(2).Value = dt.Rows(a)("name")
                    .Rows.Item(n).Cells(3).Value = dt.Rows(a)("zero_rated")
                End With
            Next
        End If
    End Sub

    Private Sub QDataGridView1_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles QDataGridView1.KeyDown
        If e.KeyCode = Keys.Delete Then
            If MsgBox("Are you sure you want to delete selected record?", MsgBoxStyle.YesNo) = vbYes Then
                deleteOrder(mGlobalVariables.mUserID)
            End If
        End If
    End Sub
    Private Sub deleteOrder(ByVal voidUserID As Integer)
        Dim i As Integer = QDataGridView1.CurrentRow.Index
        Dim id = QDataGridView1.Item(0, i).Value
        Dim rules_override As New OverrideCode

        Dim resultoverride As String = rules_override.mInsertOverride(id, mGlobalVariables.mReason, voidUserID)
        Dim result As String = rules_payment.mDeleteCustomerTransaction(mGlobalVariables.mTransactionID, id)
        If IsNumeric(result) Then
            fill_grid()
            MsgBox("Successfully Deleted!", MsgBoxStyle.Information, "Room Transaction")
        Else
            MsgBox(result, MsgBoxStyle.Critical, "Room Transaction")
        End If
    End Sub
End Class