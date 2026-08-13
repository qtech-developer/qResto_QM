
Public Class classOrdering
    Private names As String
    Private qty As Decimal
    Private remarks_string As String
    Public Property FoodNames() As String
        Get
            Return names
        End Get
        Set(ByVal value As String)
            names = value
        End Set
    End Property
    Public Property Remarks() As String
        Get
            Return remarks_string
        End Get
        Set(ByVal value As String)
            remarks_string = value
        End Set
    End Property
    Public Property Quantity() As Decimal
        Get
            Return qty
        End Get
        Set(ByVal value As Decimal)
            qty = value
        End Set
    End Property

    Public Shared Function kitchen(ByVal dtRow() As DataRow) As List(Of classOrdering)
        Dim list As New List(Of classOrdering)

        For a As Integer = 0 To dtRow.Count - 1
            Dim item As classOrdering = New classOrdering
            item.FoodNames = dtRow(a)("Name").ToString
            item.Quantity = dtRow(a)("QTY").ToString
            item.Remarks = dtRow(a)("Remarks").ToString
            list.Add(item)
        Next
        Return list
    End Function
End Class
