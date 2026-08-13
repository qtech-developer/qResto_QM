Imports Codes
Imports CommonFunction
Public Class ComplimentaryCodesForm
    Dim rules As New ComplimentaryCodeCodes
    Dim rules_category As New ComplimentaryCategoryCode
    Dim com_func As New mCommonFunction
    Dim id As Integer = 0
    Private Sub btnSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Dim result As String = rules.mInsertUpdateComplimentaryCode(id, CodeQTextBox.Text,
        QTextBox2.Text,
        QTextBox3.Text,
        QTextBox4.Text, ComboBox1.SelectedValue)
        If IsNumeric(result) Then
            complete()
            MsgBox("Saved!", MsgBoxStyle.Information, "qHars")
        Else
            MsgBox(result, MsgBoxStyle.Critical, "qHars")
        End If
    End Sub
    Private Sub btnDelete_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDelete.Click
        If MsgBox("Are you sure you want to delete the selected record?", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
            Dim result As String = rules.mDeleteComplimentaryCode(id)
            If IsNumeric(result) Then
                complete()
                MsgBox("Deleted successfully!", MsgBoxStyle.Information, "qHars")
            Else
                MsgBox(result, MsgBoxStyle.Critical, "qHars")
            End If
        End If
    End Sub
    Private Sub complete()
        fill_grid()
        id = 0
        com_func.clearPaneltextBox(Me.Panel2)
    End Sub
    Private Sub fill_grid()
        dgComplimentaryCode.AutoGenerateColumns = False
        com_func.FillGrid(rules.mSelectComplimentaryCode(txtSearch.Text), dgComplimentaryCode)
    End Sub
    Private Sub ComplimentaryCode_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        fill_grid()
        com_func.FillDropDownList("Please Select", rules_category.mSelectComplimentaryCategory(""), "name", "id", ComboBox1)
    End Sub
    Private Sub dgComplimentaryCode_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgComplimentaryCode.CellDoubleClick
        Dim i As Integer = dgComplimentaryCode.CurrentRow.Index
        id = dgComplimentaryCode.Item(0, i).Value
        ComboBox1.SelectedValue = dgComplimentaryCode.Item(6, i).Value
        CodeQTextBox.Text = dgComplimentaryCode.Item(2, i).Value
        QTextBox2.Text = dgComplimentaryCode.Item(3, i).Value
        QTextBox3.Text = dgComplimentaryCode.Item(4, i).Value
        QTextBox4.Text = dgComplimentaryCode.Item(5, i).Value

    End Sub
    Private Sub txtSearch_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtSearch.TextChanged
        fill_grid()
    End Sub
End Class