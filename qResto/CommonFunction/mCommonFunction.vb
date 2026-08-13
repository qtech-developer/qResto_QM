Imports System.Security.Cryptography
Imports System.Windows.Forms
Imports CommonControls
Imports System.IO
Imports System.Drawing
Imports System.Net
Public Class mCommonFunction
    Public Sub cleartextBox(ByVal current_form As Form)
        For Each Control In current_form.Controls
            If TypeOf Control Is TextBox Then
                Control.Text = ""     'Clear all text
            End If
        Next Control
    End Sub
    Public Sub clearPaneltextBox(ByVal current_form As Panel)
        For Each Control In current_form.Controls
            If TypeOf Control Is TextBox Then
                Control.Text = ""     'Clear all text
            End If
        Next Control
    End Sub
    Public Sub FillGrid(ByVal dt As DataTable, ByRef grd As DataGridView)
        grd.DataSource = dt
    End Sub
    Public Sub FillGrid(ByVal dt As DataTable, ByRef grd As DataGridView, ByVal Index As Integer)
        grd.DataSource = dt
    End Sub
    Public Sub FillListBox(ByVal dt As DataTable, ByVal DataDisplay As String, ByVal DataValue As String, ByRef lstBox As ListBox)
        lstBox.DataSource = dt
        lstBox.DisplayMember = "name"
        lstBox.ValueMember = "id"
    End Sub

    Public Sub FillDropDownList(ByVal Text0 As String, ByVal dt As DataTable, ByVal DataDisplay As String, ByVal DataValue As String, ByRef ddl As ComboBox)
        Dim row As DataRow


        row = dt.NewRow
        row(DataValue) = "0"
        row(DataDisplay) = Text0
        dt.Rows.InsertAt(row, 0)

        ddl.DataSource = dt
        ddl.ValueMember = DataValue
        ddl.DisplayMember = DataDisplay

    End Sub
    Public Sub FillqHarsmboBox(ByVal Text0 As String, ByVal dt As DataTable, ByVal DataDisplay As String, ByVal DataValue As String, ByRef ddl As qComboBox)
        Dim row As DataRow

        If dt.Rows.Count <= 0 Then
            ddl.Items.Clear()
            ddl.Items.Insert(0, " ")
            ddl.Items.Item(0).Value = "0"
            ddl.Items.Item(0).Text = Text0
            Exit Sub
        Else
            row = dt.NewRow
            row(DataValue) = "0"
            row(DataDisplay) = Text0
            dt.Rows.InsertAt(row, 0)

            ddl.DataSource = dt
            ddl.ValueMember = DataValue
            ddl.DisplayMember = DataDisplay
        End If
    End Sub
    Function getSHA1Hash(ByVal strToHash As String) As String
        Dim sha1Obj As New SHA1CryptoServiceProvider
        Dim bytesToHash() As Byte = System.Text.Encoding.ASCII.GetBytes(strToHash)

        bytesToHash = sha1Obj.ComputeHash(bytesToHash)

        Dim strResult As String = ""

        For Each b As Byte In bytesToHash
            strResult += b.ToString("x2")
        Next

        Return strResult
    End Function
    Public Function toNumber(ByVal text As String) As Decimal
        Dim result As Decimal = 0
        If IsNumeric(text) Then
            result = text
        End If
        Return result
    End Function
    Public Function getImage(ByVal image As Image) As Byte()

        Dim result As Byte() = Nothing
        If image IsNot Nothing Then
            Dim ms As New MemoryStream()
            Dim bm As New Bitmap(image)
            bm.Save(ms, image.RawFormat)
            result = ms.GetBuffer()
            Return result
        End If
        Return result
    End Function
    Public Function retrieve_image(ByVal imageData As Byte()) As Image

        Dim result As Image = Nothing
        If Not imageData Is Nothing Then
            Using ms As New MemoryStream(imageData, 0, imageData.Length)
                ms.Write(imageData, 0, imageData.Length)
                result = Image.FromStream(ms, True)
            End Using
        End If
        Return result
    End Function
    Private Function ResizeImage(ByVal scale_factor As Integer, ByVal picture As Image) As Bitmap
        ' Get the source bitmap.
        Dim bm_source As New Bitmap(picture)

        ' Make a bitmap for the result.
        Dim bm_dest As New Bitmap( _
            CInt(bm_source.Width * scale_factor), _
            CInt(bm_source.Height * scale_factor))

        ' Make a Graphics object for the result Bitmap.
        Dim gr_dest As Graphics = Graphics.FromImage(bm_dest)

        ' Copy the source image into the destination bitmap.
        gr_dest.DrawImage(bm_source, 0, 0, _
            bm_dest.Width + 1, _
            bm_dest.Height + 1)

        ' Display the result.
        Return bm_dest
    End Function
    Public Function IsValidAddress(ByVal URL As String) As Boolean
        Try
            Dim request As WebRequest = WebRequest.Create(URL)
            Dim response As WebResponse = request.GetResponse()
        Catch ex As Exception
            Return False
        End Try
        Return True
    End Function
End Class