Public Class FormAyalaZReading
    Dim printing As New Printing
    Private Sub btnPrint_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnPrint.Click
        printing.PrintAyalaMallZReading(txtStartDate.Text, txtEndDate.Text)
    End Sub
End Class