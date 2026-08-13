Imports Codes
Imports CommonFunction
Public Class MenuLocation
    Dim rules As New MenuLocationCodes
    Dim com_func As New mCommonFunction
    Dim id As Integer = 0
    Private Sub btnSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Dim result As String = rules.mInsertUpdateMenuLocation(id, txtname.Text, _
        txtprinter_name.Text)
        If IsNumeric(result) Then
            complete()
            MsgBox("Saved!", MsgBoxStyle.Information, "qHars")
        Else
            MsgBox(result, MsgBoxStyle.Critical, "qHars")
        End If
    End Sub
    Private Sub btnDelete_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDelete.Click
        Dim result As String = rules.mDeleteMenuLocation(id)
        If IsNumeric(result) Then
            complete()
            MsgBox("Deleted successfully!", MsgBoxStyle.Information, "qHars")
        Else
            MsgBox(result, MsgBoxStyle.Critical, "qHars")
        End If
    End Sub
    Private Sub complete()
        fill_grid()
        id = 0
        com_func.cleartextBox(Me)
    End Sub
    Private Sub fill_grid()
        com_func.FillGrid(rules.mSelectMenuLocation(txtSearch.Text), dgMenuLocation)
    End Sub
    Private Sub MenuLocation_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        fill_grid()
    End Sub
    Private Sub DataGridView1_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgMenuLocation.CellDoubleClick
        Dim i As Integer = dgMenuLocation.CurrentRow.Index
        id = dgMenuLocation.Item(0, i).Value
        txtname.Text = dgMenuLocation.Item(1, i).Value
        txtprinter_name.Text = dgMenuLocation.Item(2, i).Value
    End Sub
    Private Sub txtSearch_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtSearch.TextChanged
        fill_grid()
    End Sub
End Class