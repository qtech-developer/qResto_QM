Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Windows.Forms

''' <summary>
''' A scrolling grid of coloured tiles, drawn by one control.
'''
''' WHY THIS EXISTS
'''
''' The ordering screen used a TableLayoutPanel holding one Button per menu item.
''' Every WinForms Button is a native window, so opening the screen created 185
''' window handles, laid them out and painted them: measured at ~450 ms, and the
''' single largest cost of opening the ordering screen. The database work behind
''' the same screen is 8 ms.
'''
''' Painting the same 185 tiles onto one control measured 61 ms - roughly 7x
''' faster - because there is one window handle instead of 185. That is the same
''' advantage a WPF rewrite would have given, without rewriting the POS.
'''
''' Tiles outside the visible area are skipped during paint, so the cost is set
''' by what is on screen rather than by how many items the category holds.
''' </summary>
' qResto version (2026-12-07): flat square tiles and database colours as-is by
' default (CornerRadius 0, FlatTiles True, AutoContrast False), lime border on the
' selected tile, drag-to-scroll for touch and mouse, and a tap must start and end
' on the same tile.
Public Class qTilePanel
    Inherits Panel
    Implements IMessageFilter

    ''' <summary>One tile. Deliberately plain data - the panel owns all drawing.</summary>
    Public Class Tile
        Public Property Id As Integer
        Public Property Text As String = String.Empty
        Public Property Back As Color = Color.DarkGreen
        Public Property Fore As Color = Color.White
        ''' <summary>Optional. The panel does NOT dispose it - the caller's cache owns it.</summary>
        Public Property Image As Image

        ''' <summary>
        ''' Whatever the caller needs back when this tile is tapped.
        '''
        ''' The dashboard needs a table's name, transaction id and status, and
        ''' the old code carried those on a Button subclass - which meant one
        ''' control per table just to hold three fields. They ride here instead.
        ''' </summary>
        Public Property Tag As Object
    End Class

    Public Class TileClickedEventArgs
        Inherits EventArgs
        Public Sub New(ByVal tile As Tile)
            Me.Tile = tile
        End Sub

        ''' <summary>The tile that was tapped, including its Tag.</summary>
        Public ReadOnly Property Tile As Tile

        ''' <summary>Convenience for callers that only need the id.</summary>
        Public ReadOnly Property Id As Integer
            Get
                If Tile Is Nothing Then Return -1
                Return Tile.Id
            End Get
        End Property
    End Class

    Public Event TileClicked As EventHandler(Of TileClickedEventArgs)

    Private _tiles As New List(Of Tile)
    Private _hotIndex As Integer = -1

    ''' <summary>
    ''' The tile currently held down, or -1. On a touch till this is the only
    ''' feedback that a tap registered, so it matters more here than the hover
    ''' state does - a waiter with a finger on the glass cannot see a hover.
    ''' </summary>
    Private _pressedIndex As Integer = -1

    Public Property TileWidth As Integer = 120
    Public Property TileHeight As Integer = 80
    Public Property TileSpacing As Integer = 6

    ''' <summary>Tiles per row. Zero or less fits as many as the width allows.</summary>
    Public Property Columns As Integer = 0

    Public Sub New()
        ' UserPaint + AllPaintingInWmPaint + OptimizedDoubleBuffer is the trio
        ' that stops flicker on a control that draws its own content. Without
        ' them the background is cleared separately from the tiles and the grid
        ' strobes on every scroll.
        Me.SetStyle(ControlStyles.UserPaint Or
                    ControlStyles.AllPaintingInWmPaint Or
                    ControlStyles.OptimizedDoubleBuffer Or
                    ControlStyles.ResizeRedraw, True)
        Me.AutoScroll = True

        ' No BackColor of its own, so it inherits the form's. The old
        ' SystemColors.Control left a light grey slab everywhere the tiles did
        ' not reach - most visibly to the right of the last column, which is
        ' exactly where the grid is narrower than the panel.
    End Sub

    ''' <summary>Replaces the contents. One repaint, whatever the count.</summary>
    Public Sub SetTiles(ByVal tiles As IEnumerable(Of Tile))
        _tiles.Clear()
        If tiles IsNot Nothing Then _tiles.AddRange(tiles)
        _hotIndex = -1
        RecalculateExtent()
        Me.Invalidate()
    End Sub

    Public ReadOnly Property TileCount As Integer
        Get
            Return _tiles.Count
        End Get
    End Property

    ''' <summary>
    ''' How many tiles actually go on a row.
    '''
    ''' Columns is a maximum, not a promise. Honouring it past the panel width
    ''' would push the right-hand tiles outside the panel, and RecalculateExtent
    ''' deliberately never scrolls horizontally - so those tiles would be
    ''' invisible AND unreachable, not merely off to one side.
    '''
    ''' That is not hypothetical. FoodOrdering takes its column count from
    ''' qResto_ComputerSettings, which is 12 here, so it asks for 9 columns:
    ''' 6 + 9 * (120 + 6) = 1140px of tiles. The category panel is 1491px wide on
    ''' the 1920 till and 851px on the 1280 one, where the last two categories in
    ''' every row used to vanish. Clamping reflows them onto the next row
    ''' instead, which is also the right answer on a touch screen - a POS should
    ''' not ask a waiter to scroll sideways to find a category.
    ''' </summary>
    Private Function EffectiveColumns() As Integer
        Dim step_ As Integer = TileWidth + TileSpacing
        If step_ <= 0 Then Return 1

        ' Leave room for the vertical scrollbar so the last column is never
        ' clipped behind it.
        Dim usable As Integer = Me.ClientSize.Width - SystemInformation.VerticalScrollBarWidth
        Dim fits As Integer = Math.Max(1, usable \ step_)

        If Columns > 0 Then Return Math.Min(Columns, fits)
        Return fits
    End Function

    Private Sub RecalculateExtent()
        Dim cols As Integer = EffectiveColumns()
        Dim rows As Integer = CInt(Math.Ceiling(_tiles.Count / CDbl(Math.Max(1, cols))))
        Dim height As Integer = rows * (TileHeight + TileSpacing) + TileSpacing

        ' Width is left at 0 so the panel never scrolls horizontally - the column
        ' count already fits the width.
        Me.AutoScrollMinSize = New Size(0, height)
    End Sub

    Protected Overrides Sub OnClientSizeChanged(ByVal e As EventArgs)
        MyBase.OnClientSizeChanged(e)
        RecalculateExtent()
        Me.Invalidate()
    End Sub

    ''' <summary>The tile rectangle in content coordinates, before scrolling.</summary>
    Private Function TileBounds(ByVal index As Integer) As Rectangle
        Dim cols As Integer = EffectiveColumns()
        Dim col As Integer = index Mod cols
        Dim row As Integer = index \ cols
        Return New Rectangle(TileSpacing + col * (TileWidth + TileSpacing),
                             TileSpacing + row * (TileHeight + TileSpacing),
                             TileWidth, TileHeight)
    End Function

    Private Function IndexAt(ByVal p As Point) As Integer
        ' Undo the scroll offset before testing, or every hit is wrong as soon as
        ' the panel has been scrolled.
        Dim content As New Point(p.X - Me.AutoScrollPosition.X, p.Y - Me.AutoScrollPosition.Y)
        For i As Integer = 0 To _tiles.Count - 1
            If TileBounds(i).Contains(content) Then Return i
        Next
        Return -1
    End Function

    ''' <summary>Corner radius. 0 gives the old square tiles (qResto default).</summary>
    Public Property CornerRadius As Integer = 0

    ''' <summary>
    ''' True (qResto default) = the old flat button look: no drop shadow.
    ''' </summary>
    Public Property FlatTiles As Boolean = True

    ''' <summary>
    ''' False (qResto default) = the text colour from the database is used as is,
    ''' exactly like the old buttons. True = swap to black/white when it is hard to read.
    ''' </summary>
    Public Property AutoContrast As Boolean = False

    ''' <summary>
    ''' Text colour used when the database gives none, or gives Transparent
    ''' (alpha 0), which would otherwise draw invisible text.
    ''' </summary>
    Public Property SafeTextColor As Color = Color.White

    ''' <summary>Border of the selected tile (the open category).</summary>
    Public Property SelectedBorderColor As Color = Color.LimeGreen

    ''' <summary>
    ''' The id of the tile drawn as chosen, or -1 for none.
    '''
    ''' The category grid had no way of showing which category was open, so the
    ''' only way to know what the menu list below was showing was to remember
    ''' what you last tapped.
    ''' </summary>
    Public Property SelectedId As Integer = -1

    ''' <summary>A rounded rectangle, or the plain one when the radius is 0.</summary>
    Private Function RoundedPath(ByVal r As Rectangle, ByVal radius As Integer) As GraphicsPath
        Dim p As New GraphicsPath()
        If radius <= 0 Then
            p.AddRectangle(r)
            Return p
        End If

        Dim d As Integer = radius * 2
        p.AddArc(r.X, r.Y, d, d, 180, 90)
        p.AddArc(r.Right - d, r.Y, d, d, 270, 90)
        p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90)
        p.AddArc(r.X, r.Bottom - d, d, d, 90, 90)
        p.CloseFigure()
        Return p
    End Function

    ''' <summary>
    ''' Black or white, whichever can actually be read on this background.
    '''
    ''' The colours come from the database, where font_color and back_color are
    ''' set independently and nothing checks them against each other - there are
    ''' rows here reading "WHITE" on "GREEN" and white on #004000. The configured
    ''' colour is used when it carries enough contrast and quietly replaced when
    ''' it does not, so a badly configured row is legible rather than faithful.
    ''' </summary>
    Private Function ReadableText(ByVal back As Color, ByVal preferred As Color) As Color
        If Contrast(back, preferred) >= 3.0R Then Return preferred
        If Luminance(back) > 0.45R Then Return Color.FromArgb(20, 24, 20)
        Return Color.White
    End Function

    ''' <summary>Relative luminance, 0 (black) to 1 (white), sRGB weighted.</summary>
    Private Function Luminance(ByVal c As Color) As Double
        Return (0.2126R * Linear(c.R) + 0.7152R * Linear(c.G) + 0.0722R * Linear(c.B))
    End Function

    Private Function Linear(ByVal channel As Byte) As Double
        Dim v As Double = channel / 255.0R
        If v <= 0.03928R Then Return v / 12.92R
        Return Math.Pow((v + 0.055R) / 1.055R, 2.4R)
    End Function

    ''' <summary>WCAG contrast ratio, 1 (identical) to 21 (black on white).</summary>
    Private Function Contrast(ByVal a As Color, ByVal b As Color) As Double
        Dim la As Double = Luminance(a)
        Dim lb As Double = Luminance(b)
        If la < lb Then
            Dim swap As Double = la : la = lb : lb = swap
        End If
        Return (la + 0.05R) / (lb + 0.05R)
    End Function

    ''' <summary>Shifts a colour towards white or black by a fraction.</summary>
    Private Function Shade(ByVal c As Color, ByVal amount As Double) As Color
        If amount >= 0 Then
            Return Color.FromArgb(c.A,
                CInt(c.R + (255 - c.R) * amount),
                CInt(c.G + (255 - c.G) * amount),
                CInt(c.B + (255 - c.B) * amount))
        End If
        Dim k As Double = 1.0R + amount
        Return Color.FromArgb(c.A, CInt(c.R * k), CInt(c.G * k), CInt(c.B * k))
    End Function

    Protected Overrides Sub OnPaint(ByVal e As PaintEventArgs)
        Dim g As Graphics = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias
        g.TextRenderingHint = Drawing.Text.TextRenderingHint.ClearTypeGridFit

        Dim offset As Point = Me.AutoScrollPosition

        Using fmt As New StringFormat()
            fmt.Alignment = StringAlignment.Center
            fmt.LineAlignment = StringAlignment.Center
            fmt.Trimming = StringTrimming.EllipsisWord
            fmt.HotkeyPrefix = Drawing.Text.HotkeyPrefix.None

            For i As Integer = 0 To _tiles.Count - 1
                Dim r As Rectangle = TileBounds(i)
                r.Offset(offset.X, offset.Y)

                ' The virtualisation: anything off screen is never drawn, so a
                ' 500-item category costs the same as a 20-item one.
                If Not r.IntersectsWith(e.ClipRectangle) Then Continue For

                Dim t As Tile = _tiles(i)
                ' A blank or Transparent background shows the panel's colour,
                ' which is what the old buttons did (Color.Empty = ambient).
                Dim back As Color = If(t.Back.A = 0, Me.BackColor, t.Back)
                ' Blank or Transparent text would be invisible: use SafeTextColor.
                Dim fore As Color = If(t.Fore.A = 0, SafeTextColor, t.Fore)
                Dim selected As Boolean = (SelectedId >= 0 AndAlso t.Id = SelectedId)
                Dim pressed As Boolean = (i = _pressedIndex)

                ' Three states, each a shift of the row's own colour rather than
                ' a fixed palette - the tile stays recognisably the colour the
                ' menu was configured with.
                Dim fill As Color = back
                If pressed Then
                    fill = Shade(back, -0.18R)
                ElseIf i = _hotIndex Then
                    fill = Shade(back, 0.12R)
                End If
                Dim ink As Color = If(AutoContrast, ReadableText(fill, fore), fore)

                Using path As GraphicsPath = RoundedPath(r, CornerRadius)
                    ' A soft drop shadow lifts the tile off the background. Drawn
                    ' first and offset down so it reads as depth, not as a border.
                    If Not pressed AndAlso Not FlatTiles Then
                        Dim sr As Rectangle = r
                        sr.Offset(0, 2)
                        Using sp As GraphicsPath = RoundedPath(sr, CornerRadius)
                            Using sb As New SolidBrush(Color.FromArgb(38, 0, 0, 0))
                                g.FillPath(sb, sp)
                            End Using
                        End Using
                    End If

                    Using b As New SolidBrush(fill)
                        g.FillPath(b, path)
                    End Using

                    If t.Image IsNot Nothing Then
                        ' Clipped to the rounded outline, or the picture would
                        ' square the corners off again.
                        Dim clip As Region = g.Clip
                        g.SetClip(path, Drawing2D.CombineMode.Intersect)
                        g.DrawImage(t.Image, r)
                        g.Clip = clip
                    End If

                    ' The chosen tile gets a ring in its own text colour, which
                    ' reads on both the dark and the light rows.
                    If selected Then
                        Using pen As New Pen(SelectedBorderColor, 3.0F)
                            pen.Alignment = Drawing2D.PenAlignment.Inset
                            g.DrawPath(pen, path)
                        End Using
                    Else
                        Using pen As New Pen(Shade(fill, -0.22R), 1.0F)
                            g.DrawPath(pen, path)
                        End Using
                    End If
                End Using

                If Not String.IsNullOrEmpty(t.Text) Then
                    Using tb As New SolidBrush(ink)
                        Dim textArea As New RectangleF(r.X + 6, r.Y + 5, r.Width - 12, r.Height - 10)
                        g.DrawString(t.Text, Me.Font, tb, textArea, fmt)
                    End Using
                End If
            Next
        End Using
    End Sub

    ''' <summary>How far the pointer may travel before a press becomes a scroll.</summary>
    Private Const DragSlop As Integer = 8

    Private _dragging As Boolean
    Private _pressPoint As Point
    Private _pressScrollY As Integer

    Protected Overrides Sub OnMouseDown(ByVal e As MouseEventArgs)
        MyBase.OnMouseDown(e)
        If e.Button <> MouseButtons.Left Then Return

        _dragging = False
        _pressPoint = e.Location
        _pressScrollY = -Me.AutoScrollPosition.Y      ' reads negative, stored positive
        _pressedIndex = IndexAt(e.Location)
        InvalidateTile(_pressedIndex)
    End Sub

    Protected Overrides Sub OnMouseMove(ByVal e As MouseEventArgs)
        MyBase.OnMouseMove(e)

        If e.Button = MouseButtons.Left Then
            Dim dy As Integer = e.Y - _pressPoint.Y

            ' Past the slop it is a scroll, not a tap: drop the pressed tile so
            ' releasing the finger does not add an item.
            If Not _dragging AndAlso Math.Abs(dy) > DragSlop AndAlso Me.VerticalScroll.Visible Then
                _dragging = True
                InvalidateTile(_pressedIndex)
                _pressedIndex = -1
                Me.Cursor = Cursors.SizeNS
            End If

            If _dragging Then
                ' Finger moves down -> content follows it down -> scroll towards the top.
                Me.AutoScrollPosition = New Point(0, _pressScrollY - dy)
                Return
            End If
        End If

        Dim hit As Integer = IndexAt(e.Location)
        If hit = _hotIndex Then Return
        InvalidateTile(_hotIndex)
        _hotIndex = hit
        InvalidateTile(_hotIndex)
        Me.Cursor = If(hit >= 0, Cursors.Hand, Cursors.Default)
    End Sub

    Protected Overrides Sub OnMouseUp(ByVal e As MouseEventArgs)
        MyBase.OnMouseUp(e)
        If e.Button <> MouseButtons.Left Then Return

        Dim was As Integer = _pressedIndex
        Dim dragged As Boolean = _dragging
        _pressedIndex = -1
        _dragging = False
        InvalidateTile(was)
        Me.Cursor = Cursors.Default

        If dragged OrElse was < 0 OrElse was >= _tiles.Count Then Return

        ' Only a tap that ends on the tile it started on. Before, OnMouseClick
        ' used the release point, so pressing BEER and sliding onto COKE added COKE.
        If IndexAt(e.Location) = was Then
            RaiseEvent TileClicked(Me, New TileClickedEventArgs(_tiles(was)))
        End If
    End Sub

    Protected Overrides Sub OnMouseLeave(ByVal e As EventArgs)
        MyBase.OnMouseLeave(e)
        InvalidateTile(_hotIndex)
        _hotIndex = -1
        Me.Cursor = Cursors.Default
    End Sub

    Private Sub InvalidateTile(ByVal index As Integer)
        If index < 0 OrElse index >= _tiles.Count Then Return
        Dim r As Rectangle = TileBounds(index)
        r.Offset(Me.AutoScrollPosition.X, Me.AutoScrollPosition.Y)
        r.Inflate(2, 2)
        Me.Invalidate(r)
    End Sub

    ' ---- wheel without focus ------------------------------------------------
    '
    ' This used to be an OnMouseEnter override that called Me.Focus(), so that
    ' the wheel would scroll the grid the pointer was already over. It worked,
    ' but it took the keyboard with it: moving the mouse across a tile panel
    ' pulled focus out of txtSearch mid-word, and the rest of what was typed
    ' went nowhere.
    '
    ' Windows delivers WM_MOUSEWHEEL to the focused control, not the one under
    ' the pointer, which is why focus looked like the price of wheel support. A
    ' message filter sidesteps that: it sees the wheel message before anyone
    ' handles it, and this panel claims it when the pointer is inside. Focus
    ' stays wherever the waiter put it.

    Private Const WM_MOUSEWHEEL As Integer = &H20A

    Protected Overrides Sub OnHandleCreated(ByVal e As EventArgs)
        MyBase.OnHandleCreated(e)
        Application.AddMessageFilter(Me)
    End Sub

    Protected Overrides Sub OnHandleDestroyed(ByVal e As EventArgs)
        ' Filters are application-wide and held by a static list, so a panel that
        ' forgot to unhook here would be kept alive by it for the life of the
        ' process - and would go on answering wheel messages for a dead form.
        Application.RemoveMessageFilter(Me)
        MyBase.OnHandleDestroyed(e)
    End Sub

    ''' <summary>
    ''' One wheel notch moves one row of tiles.
    '''
    ''' The system setting is in lines, three by default, so a line is taken to
    ''' be a third of a row - that way the default notch is exactly one row, and
    ''' someone who has turned the setting up or down still gets what they asked
    ''' for.
    ''' </summary>
    Private Function WheelStep() As Integer
        Dim row As Integer = TileHeight + TileSpacing
        Dim lines As Integer = SystemInformation.MouseWheelScrollLines

        ' -1 is the system's way of saying "one screenful per notch".
        If lines < 0 Then Return Math.Max(1, Me.ClientSize.Height - row)

        Return Math.Max(1, lines * Math.Max(1, row \ 3))
    End Function

    Public Function PreFilterMessage(ByRef m As Message) As Boolean Implements IMessageFilter.PreFilterMessage
        If m.Msg <> WM_MOUSEWHEEL Then Return False
        If Not Me.IsHandleCreated OrElse Not Me.Visible OrElse Not Me.Enabled Then Return False

        ' Nothing to scroll: let the message go wherever it would have gone.
        If Not Me.VerticalScroll.Visible Then Return False

        ' Only for the form actually in front, or a panel on a form behind this
        ' one would answer wheel messages aimed at the active window.
        Dim owner As Form = Me.FindForm()
        If owner Is Nothing OrElse Not owner.ContainsFocus Then Return False

        ' The whole point: decide by where the pointer is, not by who has focus.
        If Not Me.RectangleToScreen(Me.ClientRectangle).Contains(Cursor.Position) Then Return False

        ' Wheel delta is the signed high word of WParam. Read it as an unsigned
        ' 16-bit value first and fold it back, because CShort on a scroll-down
        ' notch (0xFF88...) would overflow rather than come out negative.
        Dim raw As Integer = CInt((m.WParam.ToInt64() >> 16) And &HFFFFL)
        If raw > &H7FFF Then raw -= &H10000
        If raw = 0 Then Return False

        ' AutoScrollPosition reads back negative and is assigned positive - a
        ' WinForms quirk, not a sign error. Wheel up is a positive delta and
        ' means scroll towards the top, so it subtracts. The panel clamps the
        ' result to its own range, so there is nothing to bound here.
        Dim scrolled As Integer = -Me.AutoScrollPosition.Y
        Dim target As Integer = scrolled - CInt(raw / 120.0R * WheelStep())

        Me.AutoScrollPosition = New Point(-Me.AutoScrollPosition.X, target)
        Return True
    End Function

End Class