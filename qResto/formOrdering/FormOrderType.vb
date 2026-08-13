Public Class FormOrderType
    Private order_type_id As Integer
    Private driver_name As String
    Private plate_number As String
    Private customer_name As String
    Private customer_address As String
    Private customer_number As String
    Public Property OrderType() As Integer
        Get
            Return order_type_id
        End Get
        Set(ByVal value As Integer)
            order_type_id = value
        End Set
    End Property
    Public Property Driver() As String
        Get
            Return driver_name
        End Get
        Set(ByVal value As String)
            driver_name = value
        End Set
    End Property
    Public Property PlateNumber() As String
        Get
            Return plate_number
        End Get
        Set(ByVal value As String)
            plate_number = value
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
    Public Property CustomerAddress() As String
        Get
            Return customer_address
        End Get
        Set(ByVal value As String)
            customer_address = value
        End Set
    End Property
    Public Property CustomerNumber() As String
        Get
            Return customer_number
        End Get
        Set(ByVal value As String)
            customer_number = value
        End Set
    End Property
    Private Sub btnOK_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnOK.Click
        If rbtnDINEIN.Checked Then
            order_type_id = 1
        ElseIf rbtnTakeOut.Checked Then
            order_type_id = 2
        Else
            order_type_id = 3
            driver_name = DriverNameQTextBox.Text
            plate_number = PlateNumberQTextBox.Text
            customer_name = CustomerNameQTextBox.Text
            customer_address = CustomerAddressQTextBox.Text
            customer_number = CustomerNumberQTextBox.Text
        End If
        Me.Close()
    End Sub

    Private Sub FormOrderType_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class