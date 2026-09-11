Imports System.Security.Cryptography
Imports System.Text
Imports Codes
Imports GlobalVariables
Public Class FormOverrideByCode
    Dim rules As New OverrideCode
    Dim mstatus As Boolean
    Dim mOverrideId As Integer
    Public Property status() As Boolean
        Get
            Return mstatus
        End Get
        Set(ByVal value As Boolean)
            mstatus = value
        End Set
    End Property

    Public Property override_id() As Integer
        Get
            Return mOverrideId
        End Get
        Set(ByVal value As Integer)
            mOverrideId = value
        End Set
    End Property

    Private Sub btnOk_Click(sender As Object, e As EventArgs) Handles btnOk.Click

        Dim override_code As String = txtPassword.Text

        If (String.IsNullOrEmpty(override_code)) Then
            MsgBox("Please enter an override code!", MsgBoxStyle.Critical, "qResto")
            Return
        End If


        Dim hashed_override_code As String = HashOverrideCode(override_code)

        Dim _override_code As New OverrideCode()

        Dim result As Integer = _override_code.mValidateOverrideCode(hashed_override_code)

        If (result = 0) Then
            MsgBox("Invalid override code!", MsgBoxStyle.Critical, "qResto")
            mstatus = False
            Return
        Else
            mGlobalVariables.mVoidUserID = result
            mstatus = True
            Dim frm As New Reason
            frm.ShowDialog()
            Me.Close()
        End If



    End Sub

    Public Function HashOverrideCode(ByVal rawCode As String) As String
        ' Create a SHA256 hash object
        Using sha256Hash As SHA256 = SHA256.Create()

            ' Convert the raw string code into bytes
            Dim bytes As Byte() = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(rawCode))

            ' Convert the hashed bytes back into a readable string for your database
            Dim builder As New StringBuilder()
            For i As Integer = 0 To bytes.Length - 1
                builder.Append(bytes(i).ToString("x2"))
            Next

            Return builder.ToString()
        End Using
    End Function

End Class