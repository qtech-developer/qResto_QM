Imports Codes
Imports CommonFunction
Imports GlobalVariables
Imports System.Windows.Forms
Imports Ordering
Imports Payment
Imports Override
Imports PoleDisplay
Public Class FormTableTransaction
    Dim rules As New TablesCodes
    Dim com_func As New mCommonFunction
    Dim rules_waiters As New WaitersCodes
    Dim rules_computersettings As New ComputerSettingsCodes
    Dim pole_display As New PoleDisplayCodes
    Dim rules_table As New TablesCodes
    Private Sub FormTableTransaction_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing
        pole_display.PoleDisplayMessage("**Next Customer**", "")
    End Sub
    Private Sub FormTableTransaction_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        QDataGridView1.AutoGenerateColumns = False
        com_func.FillDropDownList("Please Select", rules.mSelectAvailableTables(mGlobalVariables.mTableID), "name", "id", ddlTables)
        'com_func.FillDropDownList("Please Select", rules_waiters.mSelectWaiters(""), "name", "id", ddlWaiters)
        lblTransactionID.Text = mGlobalVariables.mTransactionID
        lblTransactionCount.Text = rules_table.mGetTransactionCount
        table_info()
        fill_grid()

    End Sub
    Private Sub fill_grid()
        com_func.FillGrid(rules.mGetTableOrders(mGlobalVariables.mTransactionID), QDataGridView1)
        getTotals()
    End Sub
    Private Sub table_info()
        Dim dt As DataTable = rules.mGetTableTransaction(mGlobalVariables.mTransactionID)
        If dt.Rows.Count > 0 Then
            ddlTables.SelectedValue = dt.Rows(0)("table_id")
            'ddlWaiters.SelectedValue = dt.Rows(0)("waiter_id")
            txtCustomerCount.Value = dt.Rows(0)("customer_count")
        End If
    End Sub
    Private Sub btnSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSave.Click
        If btnSave.Text = "Edit" Then
            btnSave.Text = "Save"
            enable_button(True)
        Else
            Dim result As String = rules.mUpdateTableTransaction(mGlobalVariables.mTransactionID, ddlTables.SelectedValue, txtCustomerCount.Value)
            If IsNumeric(result) Then
                mGlobalVariables.mTableName = ddlTables.Text
                MsgBox("Saved!", MsgBoxStyle.Information, "Transaction")
            Else
                MsgBox(result, MsgBoxStyle.Critical, "Error")
            End If
            table_info()
            btnSave.Text = "Edit"
            enable_button(False)
        End If
    End Sub
    Private Sub enable_button(ByVal enable As Boolean)
        ddlTables.Enabled = enable
        'ddlWaiters.Enabled = enable
        txtCustomerCount.Enabled = enable
    End Sub

    Private Sub btnCancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCancel.Click
        btnSave.Text = "Edit"
        enable_button(False)
    End Sub
    Private Sub getTotals()
        Dim total As Decimal = 0.0
        For Each row As DataGridViewRow In QDataGridView1.Rows
            total += row.Cells(3).Value
        Next
        lblTotal.Text = total.ToString("#,##0.00")
    End Sub

    Private Sub btnNewOrder_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnNewOrder.Click
        Dim frm As New FoodOrdering
        frm.ShowDialog()
        Dim tempDT = rules_computersettings.mSelectComputerSettings("")
        If tempdt.Rows.Count > 0 Then
            If tempDT.Rows(0)("resto_type_sit_down") = False Then
                If frm.DialogResult = System.Windows.Forms.DialogResult.OK Then
                    Me.Close()
                End If
            End If
        End If
     
        

        fill_grid()
    End Sub

    Private Sub btnBillOut_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnBillOut.Click
        Dim frm As New FormPayment
        If frm.ShowDialog() = System.Windows.Forms.DialogResult.OK Then
            Me.Close()
        End If
    End Sub

    Private Sub QDataGridView1_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles QDataGridView1.KeyDown
        If e.KeyCode = Keys.Delete Then
            delete_selected()
        End If
    End Sub
    Private Sub delete_selected()
        If MsgBox("Are you sure you want to delete selected records?", MsgBoxStyle.YesNo) = vbYes Then
            If mGlobalVariables.mOverride = True Then
                Dim frm As New Reason
                frm.ShowDialog()

                deleteOrder(mGlobalVariables.mUserID)

            Else
                Dim frm As New FormOverrideByCode
                frm.ShowDialog()
                If frm.status = True Then

                    deleteOrder(mGlobalVariables.mVoidUserID)


                End If
            End If

        End If
    End Sub
    Private Sub deleteOrder(ByVal voidUserID As Integer)
        Dim i As Integer = QDataGridView1.CurrentRow.Index
        Dim id = QDataGridView1.Item(0, i).Value
        Dim rules_override As New OverrideCode

        Dim resultoverride As String = rules_override.mInsertOverride(id, mGlobalVariables.mReason, voidUserID)
        Dim result As String = rules.mDeleteMenuItemsTableTransaction(id)
        If IsNumeric(result) Then
            fill_grid()
            ' MsgBox("Successfully Deleted!", MsgBoxStyle.Information, "Room Transaction")
        Else
            MsgBox(result, MsgBoxStyle.Critical, "Room Transaction")
        End If
    End Sub

    Private Sub btnDelete_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDelete.Click
        delete_selected()
    End Sub
End Class