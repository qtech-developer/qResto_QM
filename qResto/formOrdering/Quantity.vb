Imports GlobalVariables
Public Class Quantity
    Private Sub btnOK_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnOK.Click
        OrderingVariables.mQuantity = txtQuantity.Text
        Me.Close()
    End Sub
    Private Sub QButton1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles QButton1.Click
        If txtQuantity.SelectionLength > 0 Then
            txtQuantity.Text = 1
        Else
            txtQuantity.Text = txtQuantity.Text & 1
        End If
        txtQuantity.SelectionStart = txtQuantity.ToString.Length()
    End Sub

    Private Sub QButton2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles QButton2.Click
        If txtQuantity.SelectionLength > 0 Then
            txtQuantity.Text = 2
        Else
            txtQuantity.Text = txtQuantity.Text & 2
        End If
        txtQuantity.SelectionStart = txtQuantity.ToString.Length()
    End Sub

    Private Sub QButton3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles QButton3.Click
        If txtQuantity.SelectionLength > 0 = False Then
            txtQuantity.Text = txtQuantity.Text & 3
        Else
            txtQuantity.Text = 3
        End If
        txtQuantity.SelectionStart = txtQuantity.ToString.Length()
    End Sub

    Private Sub QButton6_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles QButton6.Click
        If txtQuantity.SelectionLength > 0 = False Then
            txtQuantity.Text = txtQuantity.Text & 4
        Else
            txtQuantity.Text = 4
        End If
        txtQuantity.SelectionStart = txtQuantity.ToString.Length()
    End Sub

    Private Sub QButton5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles QButton5.Click
        If txtQuantity.SelectionLength > 0 = False Then
            txtQuantity.Text = txtQuantity.Text & 5
        Else
            txtQuantity.Text = 5
        End If
        txtQuantity.SelectionStart = txtQuantity.ToString.Length()
    End Sub

    Private Sub QButton4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles QButton4.Click
        If txtQuantity.SelectionLength > 0 = False Then
            txtQuantity.Text = txtQuantity.Text & 6
        Else
            txtQuantity.Text = 6
        End If
        txtQuantity.SelectionStart = txtQuantity.ToString.Length()
    End Sub

    Private Sub QButton9_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles QButton9.Click
        If txtQuantity.SelectionLength > 0 = False Then
            txtQuantity.Text = txtQuantity.Text & 7
        Else
            txtQuantity.Text = 7
        End If
        txtQuantity.SelectionStart = txtQuantity.ToString.Length()
    End Sub

    Private Sub QButton8_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles QButton8.Click
        If txtQuantity.SelectionLength > 0 = False Then
            txtQuantity.Text = txtQuantity.Text & 8
        Else
            txtQuantity.Text = 8
        End If
        txtQuantity.SelectionStart = txtQuantity.ToString.Length()
    End Sub
    Private Sub QButton7_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles QButton7.Click
        If txtQuantity.SelectionLength > 0 = False Then
            txtQuantity.Text = txtQuantity.Text & 9
        Else
            txtQuantity.Text = 9
        End If
        txtQuantity.SelectionStart = txtQuantity.ToString.Length()
    End Sub
    Private Sub QButton10_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles QButton10.Click
        If txtQuantity.SelectionLength > 0 = False Then
            txtQuantity.Text = txtQuantity.Text & 0
        Else
            txtQuantity.Text = 0
        End If
        txtQuantity.SelectionStart = txtQuantity.ToString.Length()
    End Sub
    Private Sub QButton11_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles QButton11.Click
        txtQuantity.Text = txtQuantity.Text.Substring(0, txtQuantity.Text.Length - 1)
    End Sub
    Private Sub QButton12_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles QButton12.Click
        If txtQuantity.SelectionLength > 0 = False Then
            txtQuantity.Text = txtQuantity.Text & "."
        Else
            txtQuantity.Text = "."
        End If
        txtQuantity.SelectionStart = txtQuantity.ToString.Length()
    End Sub

    Private Sub Quantity_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        OrderingVariables.mQuantity = 0
        txtQuantity.Text = 1
    End Sub

    Private Sub txtQuantity_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtQuantity.TextChanged
        Dim str As String = txtQuantity.Text 
        If str.Contains(".") Then
            QButton12.Enabled = False
        Else
            QButton12.Enabled = True
        End If
    End Sub
End Class