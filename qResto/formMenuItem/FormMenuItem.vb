Imports Codes
Imports CommonFunction
Imports System.Drawing
Imports System.Windows.Forms

Public Class FormMenuItem
    Dim rules As New MenuItemCodes
    Dim rules_category As New MenuCategoryCodes
    Dim rules_location As New MenuLocationCodes
    Dim rules_menuunit As New MenuUnitCodes
    Dim com_func As New mCommonFunction
    Dim id As Integer = 0
    Private Sub btnSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Dim result As String = rules.mInsertUpdateMenuItem(id, ddlCategory_id.SelectedValue, _
        ddlUnit_id.SelectedValue, _
        ddlLocation_id.SelectedValue, _
        txtName.Text, _
        com_func.toNumber(txtPrice.Text), _
        com_func.toNumber(txtCost.Text), _
        txtDescription.Text, _
        System.Drawing.ColorTranslator.ToHtml(pboxFontColor.BackColor), _
        com_func.getImage(pBoxImage.BackgroundImage))
        If IsNumeric(result) Then
            complete()
            MsgBox("Saved!", MsgBoxStyle.Information, "qHars")
        Else
            MsgBox(result, MsgBoxStyle.Critical, "qHars")
        End If
    End Sub
    Private Sub btnDelete_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDelete.Click
        If MsgBox("Are you sure you want to delete the selected record?", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
            Dim result As String = rules.mDeleteMenuItem(id)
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
        pboxFontColor.BackColor = Color.Transparent
        pBoxImage.BackgroundImage = Nothing
        com_func.cleartextBox(Me)
    End Sub
    Private Sub fill_grid()
        com_func.FillGrid(rules.mSelectMenuItem(txtSearch.Text), dgMenuItem)
    End Sub
    Private Sub MenuItem_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        dgMenuItem.AutoGenerateColumns = False
        com_func.FillDropDownList("Please Select", rules_category.mSelectMenuCategory(""), "name", "id", ddlCategory_id)
        com_func.FillDropDownList("Please Select", rules_location.mSelectMenuLocation(""), "name", "id", ddlLocation_id)
        com_func.FillDropDownList("Please Select", rules_menuunit.mSelectMenuUnit(""), "name", "id", ddlUnit_id)
        fill_grid()
    End Sub
    Private Sub dgMenuItem_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgMenuItem.CellDoubleClick
        Dim i As Integer = dgMenuItem.CurrentRow.Index
        id = dgMenuItem.Item(0, i).Value
        ddlCategory_id.SelectedValue = dgMenuItem.Item(8, i).Value
        ddlUnit_id.SelectedValue = dgMenuItem.Item(10, i).Value
        ddlLocation_id.SelectedValue = dgMenuItem.Item(9, i).Value
        txtName.Text = dgMenuItem.Item(4, i).Value
        txtPrice.Text = dgMenuItem.Item(6, i).Value
        txtCost.Text = dgMenuItem.Item(5, i).Value
        txtDescription.Text = dgMenuItem.Item(7, i).Value
        pboxFontColor.BackColor = System.Drawing.ColorTranslator.FromHtml(dgMenuItem.Item(11, i).Value)
        pBoxImage.BackgroundImage = rules.mGetMenuItemImage(id)
        pBoxImage.BackgroundImageLayout = ImageLayout.Stretch
    End Sub
    Private Sub txtSearch_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtSearch.TextChanged
        fill_grid()
    End Sub

    Private Sub btnBrowseImage_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnBrowseImage.Click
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

    Private Sub btnClearImage_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClearImage.Click
        pBoxImage.BackgroundImage = Nothing
    End Sub
End Class