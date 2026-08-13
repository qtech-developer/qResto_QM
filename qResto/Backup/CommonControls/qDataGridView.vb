Imports System.Windows.Forms
Public Class qDataGridView
    Inherits DataGridView
    Public Sub New()
        Me.AllowUserToAddRows = False
        Me.AllowUserToDeleteRows = False
        Me.AllowUserToResizeRows = False
        Me.BackgroundColor = System.Drawing.Color.DarkGreen
        Me.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.Location = New System.Drawing.Point(0, 288)
        Me.RowHeadersVisible = False
        Me.RowTemplate.DefaultCellStyle.ForeColor = System.Drawing.Color.Black
        Me.Size = New System.Drawing.Size(560, 198)
    End Sub
End Class
