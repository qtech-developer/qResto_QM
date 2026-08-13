Imports Codes
Imports CommonFunction
Imports System.Drawing
Imports System.IO
Public Class formCompanyProfile
    Dim rules As New CompanyProfileCodes
    Dim id As Integer = 0
    Dim com_func As New mCommonFunction
    Private Sub btnSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Dim result As String
        result = rules.mInsertUpdateCompanyProfile(id, txtname.Text, _
        txtowner.Text, _
        txttin_no.Text, _
        txtaddress.Text, _
        txtcontact.Text, _
        rbtnOn.Checked, _
        txtService_charge.Text, _
        txtDelivery_charge.Text, _
        rbtnDelivery_is_percent.Checked, _
        txtBranch.Text, _
        txtTerminal_Name.Text, _
        com_func.getImage(pbxLogo.BackgroundImage), txtMerchant_name.Text)

        If IsNumeric(result) Then
            MsgBox("Saved!", MsgBoxStyle.Information, "qResto")
        Else
            MsgBox(result, MsgBoxStyle.Critical, "qResto")
        End If
    End Sub
    Private Sub CompanyProfile_Shown(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Shown
        Dim dt As DataTable = rules.mSelectCompanyProfile("")
        If dt.Rows.Count > 0 Then
            id = dt.Rows(0)("id")
            txtname.Text = dt.Rows(0)("name")
            txtowner.Text = dt.Rows(0)("owner")
            txttin_no.Text = dt.Rows(0)("tin_no")
            txtaddress.Text = dt.Rows(0)("address")
            txtcontact.Text = dt.Rows(0)("contact")
            If dt.Rows(0)("print_on_locations") = True Then
                rbtnOn.Checked = True
                rbtnOff.Checked = False
            Else
                rbtnOn.Checked = False
                rbtnOff.Checked = True
            End If
            txtService_charge.Text = dt.Rows(0)("service_charge")
            txtDelivery_charge.Text = dt.Rows(0)("delivery_charge")
            If dt.Rows(0)("delivery_is_percent") = True Then
                rbtnDelivery_is_percent.Checked = True
                rbtnDelivery_is_php.Checked = False
            Else
                rbtnDelivery_is_percent.Checked = False
                rbtnDelivery_is_php.Checked = True
            End If
            txtBranch.Text = dt.Rows(0)("branch")
            txtMerchant_name.Text = dt.Rows(0)("merchant_name")
            txtTerminal_Name.Text = dt.Rows(0)("terminal_name")
            If Not IsDBNull(dt.Rows(0)("image")) Then
                pbxLogo.BackgroundImage = com_func.retrieve_image(dt.Rows(0)("image"))
            End If
        End If
    End Sub

    Private Sub btnBrowse_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles btnBrowse.LinkClicked
        Dim Filterstr As String = "Image Files (JPG,JPEG,PNG)|*.JPG;*.PNG;*.JPEG"
        OpenFileDialog1.Filter = Filterstr
        If OpenFileDialog1.ShowDialog() = System.Windows.Forms.DialogResult.OK Then
            pbxLogo.BackgroundImage = Image.FromFile(OpenFileDialog1.FileName)
        End If
    End Sub
   
    
    Private Sub btnClearImage_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClearImage.Click
        pbxLogo.BackgroundImage = Nothing
    End Sub
End Class