Imports Codes
Imports CommonFunction
Public Class FormInventoryItemSearch
    Dim rules As New InventoryItemsCodes
    Dim com_func As New mCommonFunction
    Dim _menu_id As Integer = 0
    Dim _menu_name As String = ""
    Dim _menu_cost As Decimal = 0
    Public Property menu_id() As Integer
        Get
            Return _menu_id
        End Get
        Set(ByVal value As Integer)
            _menu_id = value
        End Set
    End Property
    Public Property menu_name() As String
        Get
            Return _menu_name
        End Get
        Set(ByVal value As String)
            _menu_name = value
        End Set
    End Property
    Public Property menu_cost() As Decimal
        Get
            Return _menu_cost
        End Get
        Set(ByVal value As Decimal)
            _menu_cost = value
        End Set
    End Property
    Private Sub FormMenuSearch_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        QDataGridView1.AutoGenerateColumns = False
        fill_grid()
    End Sub
    Private Sub fill_grid()
        com_func.FillGrid(rules.mSelectInventoryItems(txtSearch.Text), QDataGridView1)
    End Sub

    Private Sub txtSearch_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtSearch.TextChanged
        fill_grid()
    End Sub

    Private Sub QDataGridView1_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles QDataGridView1.CellDoubleClick
        Dim i As Integer = QDataGridView1.CurrentRow.Index
        _menu_id = QDataGridView1.Item(0, i).Value
        _menu_name = QDataGridView1.Item(1, i).Value
        _menu_cost = QDataGridView1.Item(2, i).Value
        Me.DialogResult = System.Windows.Forms.DialogResult.OK
        Me.Close()
    End Sub
End Class