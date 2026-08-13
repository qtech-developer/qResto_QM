Imports Codes
Imports CommonFunction
Imports System.Windows.Forms
Imports System.Drawing

Public Class FormMenuCategory
    Dim rules As New MenuCategoryCodes
    Dim com_func As New mCommonFunction
    Dim id As Integer = 0
    Private Sub btnSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Dim result As String = rules.mInsertUpdateMenuCategory(id, txtname.Text, txtDescription.Text, System.Drawing.ColorTranslator.ToHtml(pboxFontColor.BackColor), System.Drawing.ColorTranslator.ToHtml(pboxBackColor.BackColor), com_func.getImage(pBoxImage.BackgroundImage))
        If IsNumeric(result) Then
            complete()
            MsgBox("Saved!", MsgBoxStyle.Information, "qHars")
        Else
            MsgBox(result, MsgBoxStyle.Critical, "qHars")
        End If
    End Sub
    Private Sub btnDelete_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDelete.Click
        Dim result As String = rules.mDeleteMenuCategory(id)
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
        pboxFontColor.BackColor = Color.Transparent
        pboxBackColor.BackColor = Color.Transparent
        pBoxImage.BackgroundImage = Nothing
        com_func.cleartextBox(Me)
    End Sub
    Private Sub fill_grid()
        com_func.FillGrid(rules.mSelectMenuCategory(txtSearch.Text), dgMenuCategory)
    End Sub
    Private Sub MenuCategory_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        fill_grid()
    End Sub
    Private Sub DataGridView1_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgMenuCategory.CellDoubleClick
        Dim i As Integer = dgMenuCategory.CurrentRow.Index
        id = dgMenuCategory.Item(0, i).Value
        txtname.Text = dgMenuCategory.Item(1, i).Value
        txtDescription.Text = dgMenuCategory.Item(2, i).Value
        pboxFontColor.BackColor = System.Drawing.ColorTranslator.FromHtml(dgMenuCategory.Item(3, i).Value)
        pboxBackColor.BackColor = System.Drawing.ColorTranslator.FromHtml(dgMenuCategory.Item(4, i).Value)
        pBoxImage.BackgroundImage = rules.mGetMenuCategoryImage(id)
        pBoxImage.BackgroundImageLayout = ImageLayout.Stretch
    End Sub
    Private Sub QTextBox3_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtSearch.TextChanged
        fill_grid()
    End Sub

    Private Sub btnBrowseImage_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnBrowseImage.Click
        Dim OpenFileDialog1 As New OpenFileDialog
        Dim Filterstr As String = "Image Files (JPG,JPEG,PNG)|*.JPG;*.PNG;*.JPEG"
        OpenFileDialog1.Filter = Filterstr
        If OpenFileDialog1.ShowDialog() = System.Windows.Forms.DialogResult.OK Then
            pBoxImage.BackgroundImage = Image.FromFile(OpenFileDialog1.FileName)
            pBoxImage.BackgroundImageLayout = ImageLayout.Stretch
        End If
    End Sub

    Private Sub pboxFontColor_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles pboxFontColor.Click
        Dim ColorDialog1 As New ColorDialog
        If ColorDialog1.ShowDialog <> System.Windows.Forms.DialogResult.Cancel Then
            pboxFontColor.BackColor = ColorDialog1.Color
        End If
    End Sub

    Private Sub pboxBackColor_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles pboxBackColor.Click
        Dim ColorDialog1 As New ColorDialog
        If ColorDialog1.ShowDialog <> System.Windows.Forms.DialogResult.Cancel Then
            pboxBackColor.BackColor = ColorDialog1.Color
        End If
    End Sub

    Private Sub btnClearImage_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClearImage.Click
        pBoxImage.BackgroundImage = Nothing
    End Sub
End Class