Imports Codes
Imports CommonFunction
Public Class UserAccess

    Private Sub UserAccess_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        QDataGridView1.AutoGenerateColumns = False
        fill_grid()
    End Sub
    Dim rules As New UserCodes
    Dim com_func As New mCommonFunction
    Private Sub fill_grid()
        com_func.FillGrid(rules.mSelectUser(""), QDataGridView1)
    End Sub

    Private Sub fill_listbox()
        Dim i As Integer = QDataGridView1.CurrentRow.Index

        Dim selected_user As Integer = QDataGridView1.Item(0, i).Value
        Dim dt As DataTable = rules.mGetUserAccessModule(selected_user)
        com_func.FillListBox(dt, "name", "id", ListBox1)


        For a As Integer = 0 To dt.Rows.Count - 1
            ListBox1.SetSelected(a, dt.Rows(a)("is_used"))
        Next
    End Sub

    Private Sub QDataGridView1_CellContentClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles QDataGridView1.CellContentClick
        fill_listbox()
    End Sub

    Private Sub btnSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Dim result As String = ""
        Dim a As Integer = 0
        For Each drv As System.Data.DataRowView In Me.ListBox1.Items
            result = rules.mUpdateUserAccess(drv.Item(0).ToString, ListBox1.GetSelected(a))
            a += 1
        Next
        If IsNumeric(result) Then
            MsgBox("Saved!", MsgBoxStyle.Information, "Access")
        Else
            MsgBox(result, MsgBoxStyle.Critical, "Error")
        End If
    End Sub
End Class