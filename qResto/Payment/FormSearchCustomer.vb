Imports CommonFunction
Imports Codes
Imports Customer

Public Class FormSearchCustomer
    Dim com_func As New mCommonFunction
    Dim rules As New CustomerCodes
    Private Sub FormSearchCustomer_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        dgSearch.AutoGenerateColumns = False
        fill_grid()
    End Sub
    Private Sub fill_grid()
        com_func.FillGrid(rules.mSelectCustomer(txtSearch.Text), dgSearch)
    End Sub

    Private Sub txtSearch_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtSearch.TextChanged
        fill_grid()
    End Sub
    Private Sub dgSearch_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgSearch.CellDoubleClick
        Dim i As Integer = dgSearch.CurrentRow.Index
        customer_id = dgSearch.Item(0, i).Value
        customer_type = dgSearch.Item(1, i).Value
        customer_name = dgSearch.Item(2, i).Value
        customer_zero_rated = dgSearch.Item(3, i).Value
        Me.DialogResult = System.Windows.Forms.DialogResult.OK
        Me.Close()
    End Sub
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

    Private Sub btnAdd_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles btnAdd.LinkClicked
        Dim frm As New FormCustomer
        frm.AddNew = True
        If frm.ShowDialog(Me) = System.Windows.Forms.DialogResult.OK Then
            customer_id = frm.CustomerID
            customer_name = frm.CustomerName
            customer_type = frm.CustomerType
            customer_zero_rated = frm.CustomerZeroRated
            Me.DialogResult = System.Windows.Forms.DialogResult.OK
            Me.Close()
        End If


    End Sub
End Class