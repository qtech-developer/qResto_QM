Imports System.Windows.Forms
Public Class CloseButton
    Inherits PictureBox

    Private Sub CloseButton_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles Me.MouseClick
        FindForm.Close()
    End Sub
    Public Sub PictureBox1_MouseHover(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.MouseHover
        Me.BackgroundImage = My.Resources.close_xxl__1_
    End Sub
    Public Sub PictureBox1_MouseLeave(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.MouseLeave
        Me.BackgroundImage = My.Resources.close_xxl
    End Sub

    Public Sub New()
        CType(Me, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'CloseButton
        '
        Me.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BackgroundImage = My.Resources.Resources.close_xxl
        Me.Cursor = System.Windows.Forms.Cursors.Hand
        Me.Size = New System.Drawing.Size(50, 50)
        CType(Me, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
End Class
