Imports Codes
Imports CommonFunction
Public Class FormCustomer
    Dim rules As New CustomerCodes
    Dim com_func As New mCommonFunction
    Dim id As Integer = 0
    Private Function type_id() As Integer
        Dim result As Integer = 0
        If rbtnCompany.Checked Then
            result = 1
        ElseIf rbtnSeniorCitizen.Checked Then
            result = 2
        Else
            result = 3
        End If
        Return result
    End Function
    Private Function type_name() As String
        Dim result As String = 0
        If rbtnCompany.Checked Then
            result = "Company"
        ElseIf rbtnSeniorCitizen.Checked Then
            result = "SC"
        Else
            result = "PWD"
        End If
        Return result
    End Function
    Private Sub btnSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Dim result As String = rules.mInsertUpdateCustomer(id, txtName.Text, _
        txtAddress.Text, _
        txtsc_pwd_id.Text, _
        txtTin_id.Text, _
        txtBusiness_style.Text, _
        rbtnZeroYes.Checked, _
        txtZero_rated_id.Text, _
        type_id())
        If IsNumeric(result) Then
            If add_new = True Then
                customer_id = result
                customer_name = txtName.Text
                customer_type = type_name()
                customer_zero_rated = IIf(rbtnZeroYes.Checked, "Yes", "No")
                Me.DialogResult = System.Windows.Forms.DialogResult.OK
                Me.Close()
            Else
                MsgBox("Saved!", MsgBoxStyle.Information, "qResto")
            End If
            complete()
        Else
            MsgBox(result, MsgBoxStyle.Critical, "qResto")
        End If

    End Sub
    Private Sub btnDelete_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDelete.Click
        If MsgBox("Are you sure you want to delete the selected record?", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
            Dim result As String = rules.mDeleteCustomer(id)
            If IsNumeric(result) Then
                complete()
                MsgBox("Deleted successfully!", MsgBoxStyle.Information, "qResto")
            Else
                MsgBox(result, MsgBoxStyle.Critical, "qResto")
            End If
        End If
    End Sub
    Private Sub complete()
        fill_grid()
        id = 0
        com_func.cleartextBox(Me)
    End Sub
    Private Sub fill_grid()
        com_func.FillGrid(rules.mSelectCustomer(txtSearch.Text), dgCustomer)
    End Sub
    Private Sub Customer_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        dgCustomer.AutoGenerateColumns = False
        fill_grid()
    End Sub
    Private Sub dgCustomer_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgCustomer.CellDoubleClick
        Dim i As Integer = dgCustomer.CurrentRow.Index
        id = dgCustomer.Item(0, i).Value
        txtname.Text = dgCustomer.Item(1, i).Value
        txtaddress.Text = dgCustomer.Item(2, i).Value
        txtsc_pwd_id.Text = dgCustomer.Item(3, i).Value
        txttin_id.Text = dgCustomer.Item(4, i).Value
        txtbusiness_style.Text = dgCustomer.Item(5, i).Value
        If dgCustomer.Item(9, i).Value = True Then
            rbtnZeroYes.Checked = True
            rbtnZeroNo.Checked = False
        Else
            rbtnZeroYes.Checked = False
            rbtnZeroNo.Checked = True
        End If
        txtZero_rated_id.Text = dgCustomer.Item(7, i).Value
        If dgCustomer.Item(10, i).Value = 1 Then
            rbtnCompany.Checked = True
            rbtnSeniorCitizen.Checked = False
            rbtnPWD.Checked = False
        ElseIf dgCustomer.Item(10, i).Value = 2 Then
            rbtnCompany.Checked = False
            rbtnSeniorCitizen.Checked = True
            rbtnPWD.Checked = False
        ElseIf dgCustomer.Item(10, i).Value = 3 Then
            rbtnCompany.Checked = False
            rbtnSeniorCitizen.Checked = False
            rbtnPWD.Checked = True
        End If
    End Sub
    Private add_new As Boolean
    Public Property AddNew() As Boolean
        Get
            Return add_new
        End Get
        Set(ByVal value As Boolean)
            add_new = value
        End Set
    End Property
    Private customer_id As Integer
    Private customer_type As String
    Private customer_name As String
    Private customer_zero_rated As String
    Public Property CustomerID() As Integer
        Get
            Return customer_id
        End Get
        Set(ByVal value As Integer)
            customer_id = value
        End Set
    End Property
    Public Property CustomerType() As String
        Get
            Return customer_type
        End Get
        Set(ByVal value As String)
            customer_type = value
        End Set
    End Property
    Public Property CustomerName() As String
        Get
            Return customer_name
        End Get
        Set(ByVal value As String)
            customer_name = value
        End Set
    End Property
    Public Property CustomerZeroRated() As String
        Get
            Return customer_zero_rated
        End Get
        Set(ByVal value As String)
            customer_zero_rated = value
        End Set
    End Property
    Private Sub txtSearch_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtSearch.TextChanged
        fill_grid()
    End Sub
End Class