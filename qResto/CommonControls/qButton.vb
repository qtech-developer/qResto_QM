Imports System.Windows.Forms

Public Class qButton
    Inherits Button

    Public Sub New()
        Me.DoubleBuffered = True
        Me.SuspendLayout()
        '
        'qButton
        '
        Me.Cursor = System.Windows.Forms.Cursors.Hand
        Me.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ForeColor = System.Drawing.Color.White
        Me.Size = New System.Drawing.Size(100, 40)
        Me.UseVisualStyleBackColor = False
        Me.ResumeLayout(False)

    End Sub
End Class
