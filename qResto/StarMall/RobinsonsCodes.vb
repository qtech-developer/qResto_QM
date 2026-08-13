Imports Codes
Public Class RobinsonsCodes
    Dim rules As New RobinsonsTextFileCodes
    Dim rules_mallsettings As New StarMallSettingsCodes
    Dim rules_payment As New PaymentCodes
    Dim rules_zreport As New ZReadingCodes
    Public Function file_name(ByVal cutoff_date As DateTime) As String
        Dim result As String = ""
        Dim pos_number As String = ""
        Dim dt As DataTable = rules_payment.mGetTerminalName()
        If dt.Rows.Count > 0 Then
            pos_number = CInt(dt.Rows(0)(0)).ToString("D2")
        End If
        Dim tenant_code As String = rules_mallsettings.mGetLastFourCharacterOfTenantCode
        Dim counter As Integer = rules.mGetUploadingOfSales(cutoff_date)
        Dim cc As String = counter
        result = tenant_code & CDate(cutoff_date).Month.ToString("D2") & CDate(cutoff_date).Day.ToString("D2") & "." & pos_number & cc
        Return result
    End Function
    Public Function RobinsonsTextFileResult(ByVal cutoff_date As DateTime) As String
        Dim result As String = ""
        Dim dt As DataTable = rules.mGetRobinsonsReportByDate(cutoff_date)
        If dt.Columns.Count > 0 Then
            For a As Integer = 0 To dt.Columns.Count - 1
                result &= dt.Rows(0)(a) & Environment.NewLine
            Next
        End If
        result = result.TrimEnd()
        Return result
    End Function
End Class
