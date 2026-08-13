Public Class FormOrderType
    Private order_type_id As Integer
    Public Property OrderType() As Integer
        Get
            Return order_type_id
        End Get
        Set(ByVal value As Integer)
            order_type_id = value
        End Set
    End Property
    Private Sub btnOK_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnOK.Click
        If rbtnDINEIN.Checked Then
            order_type_id = 1
        ElseIf rbtnTakeOut.Checked Then
            order_type_id = 2
        Else
            order_type_id = 3
        End If
        Me.Close()
    End Sub
End Class