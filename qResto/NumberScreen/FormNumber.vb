Public Class FormNumber
    Dim mNumber As Decimal
    Public Property Number() As Decimal
        Get
            Return mNumber
        End Get
        Set(ByVal value As Decimal)
            mNumber = value
        End Set
    End Property
    Private Sub btnOK_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnOK.Click
        If IsNumeric(txtNumber.Text) Then
            mNumber = txtNumber.Text
        Else
            mNumber = 0
        End If

        Me.DialogResult = System.Windows.Forms.DialogResult.OK
        Me.Close()
    End Sub
    Private Sub btn1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn1.Click
        If txtNumber.SelectionLength > 0 Then
            txtNumber.Text = 1
        Else
            txtNumber.Text = txtNumber.Text & 1
        End If
        txtNumber.SelectionStart = txtNumber.ToString.Length()
    End Sub

    Private Sub btn2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn2.Click
        If txtNumber.SelectionLength > 0 Then
            txtNumber.Text = 2
        Else
            txtNumber.Text = txtNumber.Text & 2
        End If
        txtNumber.SelectionStart = txtNumber.ToString.Length()
    End Sub

    Private Sub btn3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn3.Click
        If txtNumber.SelectionLength > 0 = False Then
            txtNumber.Text = txtNumber.Text & 3
        Else
            txtNumber.Text = 3
        End If
        txtNumber.SelectionStart = txtNumber.ToString.Length()
    End Sub

    Private Sub btn6_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn4.Click
        If txtNumber.SelectionLength > 0 = False Then
            txtNumber.Text = txtNumber.Text & 4
        Else
            txtNumber.Text = 4
        End If
        txtNumber.SelectionStart = txtNumber.ToString.Length()
    End Sub

    Private Sub btn5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn5.Click
        If txtNumber.SelectionLength > 0 = False Then
            txtNumber.Text = txtNumber.Text & 5
        Else
            txtNumber.Text = 5
        End If
        txtNumber.SelectionStart = txtNumber.ToString.Length()
    End Sub

    Private Sub btn4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn6.Click
        If txtNumber.SelectionLength > 0 = False Then
            txtNumber.Text = txtNumber.Text & 6
        Else
            txtNumber.Text = 6
        End If
        txtNumber.SelectionStart = txtNumber.ToString.Length()
    End Sub

    Private Sub btn9_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn7.Click
        If txtNumber.SelectionLength > 0 = False Then
            txtNumber.Text = txtNumber.Text & 7
        Else
            txtNumber.Text = 7
        End If
        txtNumber.SelectionStart = txtNumber.ToString.Length()
    End Sub

    Private Sub btn8_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn8.Click
        If txtNumber.SelectionLength > 0 = False Then
            txtNumber.Text = txtNumber.Text & 8
        Else
            txtNumber.Text = 8
        End If
        txtNumber.SelectionStart = txtNumber.ToString.Length()
    End Sub
    Private Sub btn7_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn9.Click
        If txtNumber.SelectionLength > 0 = False Then
            txtNumber.Text = txtNumber.Text & 9
        Else
            txtNumber.Text = 9
        End If
        txtNumber.SelectionStart = txtNumber.ToString.Length()
    End Sub
    Private Sub btn10_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn0.Click
        If txtNumber.SelectionLength > 0 = False Then
            txtNumber.Text = txtNumber.Text & 0
        Else
            txtNumber.Text = 0
        End If
        txtNumber.SelectionStart = txtNumber.ToString.Length()
    End Sub
    Private Sub btn11_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btndel.Click
        If txtNumber.Text.Length > 0 Then
            txtNumber.Text = txtNumber.Text.Substring(0, txtNumber.Text.Length - 1)
        End If

    End Sub
    Private Sub btn12_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btndot.Click
        If txtNumber.SelectionLength > 0 = False Then
            txtNumber.Text = txtNumber.Text & "."
        Else
            txtNumber.Text = "."
        End If
        txtNumber.SelectionStart = txtNumber.ToString.Length()
    End Sub

    Private Sub FormNumber_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If mNumber = 0 Then
            txtNumber.Text = ""
        Else
            txtNumber.Text = mNumber
        End If
        txtNumber.SelectionStart = txtNumber.ToString.Length()

    End Sub

    Private Sub FormNumber_Shown(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Shown
        txtNumber.Focus()
    End Sub
End Class