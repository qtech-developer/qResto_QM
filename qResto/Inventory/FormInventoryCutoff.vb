Imports System.Windows.Forms
Imports Codes
Imports CommonFunction
Imports GlobalVariables

Public Class FormInventoryCutoff
    Dim rules As New InventoryCutoffCodes
    Dim com_func As New mCommonFunction

    Private Sub FormInventoryCutoff_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles Me.KeyDown
        If e.KeyCode = Keys.Alt AndAlso e.KeyCode = Keys.F4 Then

        End If
    End Sub

    Private Sub FormInventoryCutoff_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        QDataGridView1.AutoGenerateColumns = False
        dt = rules.mSelectInventoryCutoff()
        fill_grid()
    End Sub
    Dim dt As DataTable
    Private Sub fill_grid()
        QDataGridView1.Rows.Clear()
        Dim temp_dt() As DataRow = dt.Select("name like  '%" & QTextBox1.Text & "%'")
      
        If temp_dt.Count > 0 Then
            For a As Integer = 0 To temp_dt.Count - 1
                With QDataGridView1
                    Dim n As Integer = .Rows.Add()
                    .Rows.Item(n).Cells(0).Value = temp_dt(a)("id")
                    .Rows.Item(n).Cells(1).Value = temp_dt(a)("unit")
                    .Rows.Item(n).Cells(2).Value = temp_dt(a)("name")
                    .Rows.Item(n).Cells(3).Value = temp_dt(a)("cost")
                    .Rows.Item(n).Cells(4).Value = temp_dt(a)("stock")
                    .Rows.Item(n).Cells(5).Value = temp_dt(a)("physical_count")
                    .Rows.Item(n).Cells(6).Value = temp_dt(a)("stock") - temp_dt(a)("physical_count")
                End With
            Next
        End If
    End Sub

    Private Sub QTextBox1_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles QTextBox1.TextChanged
        fill_grid()

    End Sub

    Private Sub QDataGridView1_CellEndEdit(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles QDataGridView1.CellEndEdit
        With QDataGridView1
            Dim customerRow() As Data.DataRow
            customerRow = dt.Select("id = " & .Rows.Item(e.RowIndex).Cells(0).Value)
            Dim physical_count As Decimal = .Rows.Item(e.RowIndex).Cells(5).Value
            Dim stock As Decimal = .Rows.Item(e.RowIndex).Cells(4).Value
            customerRow(0)("physical_count") = physical_count
            customerRow(0)("difference") = stock - physical_count
            .Rows.Item(e.RowIndex).Cells(6).Value = stock - physical_count
        End With
    End Sub

    Private Sub btnSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Dim result As String = 0
        If dt.Rows.Count > 0 Then
            For a As Integer = 0 To dt.Rows.Count - 1
                result = rules.mInsertUpdateInventoryCutoff(0, mGlobalVariables.mUserID, _
                                                                         mGlobalVariables.mShiftID, dt.Rows(a)("id"), _
                                                                         dt.Rows(a)("unit"), dt.Rows(a)("name"), _
                                                                          dt.Rows(a)("cost"), _
                                                                         dt.Rows(a)("stock"), _
                                                                         dt.Rows(a)("physical_count"), _
                                                                         dt.Rows(a)("difference"))
            Next
        End If
        If IsNumeric(result) Then
            Me.Close()
        Else
            MsgBox(result, MsgBoxStyle.Critical, "Error")
        End If
    End Sub
End Class