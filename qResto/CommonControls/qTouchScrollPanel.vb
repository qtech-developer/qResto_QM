Imports System.Drawing
Imports System.Windows.Forms

''' <summary>
''' Wrapping, scrolling button panel for touch and mouse.
''' - Buttons wrap to the panel width and overflow onto new rows (vertical scroll).
''' - Drag with a finger or the mouse anywhere (also on a button) to scroll.
'''   A drag never counts as a click; a short tap does.
''' - Subscribe to ItemClick instead of each button's Click event.
''' Add the buttons ONCE (AddRange inside SuspendLayout/ResumeLayout) and
''' filter with .Visible; never clear and rebuild on every search or category click.
''' </summary>
Public Class qTouchScrollPanel
    Inherits FlowLayoutPanel

    ''' <summary>Raised when a child is tapped/clicked (not when it was dragged).</summary>
    Public Event ItemClick(ByVal sender As Object, ByVal item As Control)

    ''' <summary>Pixels the pointer must move before a press becomes a scroll.</summary>
    Public Property DragThreshold As Integer = 10

    Private pressed As Boolean
    Private dragging As Boolean
    Private downScreen As Point
    Private downScroll As Point

    Public Sub New()
        Me.DoubleBuffered = True
        Me.AutoScroll = True
        Me.WrapContents = True
        Me.FlowDirection = FlowDirection.LeftToRight
    End Sub

    Protected Overrides Sub OnControlAdded(ByVal e As ControlEventArgs)
        MyBase.OnControlAdded(e)
        AddHandler e.Control.MouseDown, AddressOf Pointer_Down
        AddHandler e.Control.MouseMove, AddressOf Pointer_Move
        AddHandler e.Control.MouseUp, AddressOf Pointer_Up
        AddHandler e.Control.Click, AddressOf Child_Click
    End Sub

    Protected Overrides Sub OnControlRemoved(ByVal e As ControlEventArgs)
        RemoveHandler e.Control.MouseDown, AddressOf Pointer_Down
        RemoveHandler e.Control.MouseMove, AddressOf Pointer_Move
        RemoveHandler e.Control.MouseUp, AddressOf Pointer_Up
        RemoveHandler e.Control.Click, AddressOf Child_Click
        MyBase.OnControlRemoved(e)
    End Sub

    ' The empty area between buttons drags too
    Protected Overrides Sub OnMouseDown(ByVal e As MouseEventArgs)
        MyBase.OnMouseDown(e)
        Pointer_Down(Me, e)
    End Sub
    Protected Overrides Sub OnMouseMove(ByVal e As MouseEventArgs)
        MyBase.OnMouseMove(e)
        Pointer_Move(Me, e)
    End Sub
    Protected Overrides Sub OnMouseUp(ByVal e As MouseEventArgs)
        MyBase.OnMouseUp(e)
        Pointer_Up(Me, e)
    End Sub

    Private Sub Pointer_Down(ByVal sender As Object, ByVal e As MouseEventArgs)
        If e.Button <> MouseButtons.Left Then Return
        pressed = True
        dragging = False
        downScreen = Control.MousePosition
        ' AutoScrollPosition reads negative; store it positive
        downScroll = New Point(-Me.AutoScrollPosition.X, -Me.AutoScrollPosition.Y)
    End Sub

    Private Sub Pointer_Move(ByVal sender As Object, ByVal e As MouseEventArgs)
        If Not pressed Then Return
        Dim dy As Integer = Control.MousePosition.Y - downScreen.Y
        If Not dragging AndAlso Math.Abs(dy) > DragThreshold Then dragging = True
        If dragging Then
            Me.AutoScrollPosition = New Point(downScroll.X, Math.Max(0, downScroll.Y - dy))
        End If
    End Sub

    Private Sub Pointer_Up(ByVal sender As Object, ByVal e As MouseEventArgs)
        pressed = False
        ' Click (if any) is handled first; reset afterwards in either event order
        If dragging Then Me.BeginInvoke(New MethodInvoker(Sub() dragging = False))
    End Sub

    Private Sub Child_Click(ByVal sender As Object, ByVal e As EventArgs)
        If dragging Then Return          ' it was a scroll, not a tap
        RaiseEvent ItemClick(Me, DirectCast(sender, Control))
    End Sub

End Class
