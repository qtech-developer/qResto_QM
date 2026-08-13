Imports Codes
Imports CommonFunction
Imports System.IO.Ports
Imports PoleDisplayC
Public Class PoleDisplayCodes
    Dim rules As New ComputerSettingsCodes
    Dim pole_display As New PoleDisplayCCodes
    Public Sub PoleDisplayMessage(ByVal message1 As String, ByVal message2 As String)
      
        Dim dt As DataTable = rules.mSelectComputerSettings("")
        If dt.Rows.Count > 0 Then
            Dim isON As Boolean = dt.Rows(0)("pole_display")
            Dim port As String = dt.Rows(0)("pole_display_com_port")
            If isON = True Then
                Dim a As Integer = 0
                For Each s As String In SerialPort.GetPortNames()
                    a += 1
                Next
                If a = 0 Then
                    Exit Sub
                End If
                pole_display.PoleDisplayCMessage(message1, message2, port)
            End If
        End If

    End Sub
End Class
