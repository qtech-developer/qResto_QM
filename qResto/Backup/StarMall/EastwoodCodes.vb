Imports Codes
Public Class EastwoodCodes
    Dim rules As New EastwoodTextFileCodes
    Dim rules_mallsettings As New StarMallSettingsCodes
    Dim rules_payment As New PaymentCodes
    Dim rules_zreport As New ZReadingCodes
    Public Function Dailysales(ByVal cutoff_date As DateTime) As String
        Dim result As String = ""
        Dim dt As DataTable = rules.mGetMegaworldDailySales(cutoff_date)
        If dt.Columns.Count > 0 Then
            For a As Integer = 0 To dt.Columns.Count - 1
                result &= dt.Rows(0)(a) & Environment.NewLine
            Next
        End If
        result = result.TrimEnd()
        Return result
    End Function
    Public Function Hourlysales(ByVal cutoff_date As DateTime) As String
        Dim result As String = ""
        Dim dt As DataTable = rules.mGetMegaworldHourlySales(cutoff_date)
        If dt.Rows.Count > 0 Then
            result &= dt.Rows(0)("tenant_code") & Environment.NewLine
            result &= dt.Rows(0)("pos_name") & Environment.NewLine
            result &= dt.Rows(0)("date") & Environment.NewLine
            For a As Integer = 0 To dt.Rows.Count - 1
                result &= dt.Rows(a)(3) & Environment.NewLine
                result &= dt.Rows(a)(4) & Environment.NewLine
                result &= dt.Rows(a)(5) & Environment.NewLine
                result &= dt.Rows(a)(6) & Environment.NewLine
            Next
            result &= dt.Rows(0)("total_net_sales") & Environment.NewLine
            result &= dt.Rows(0)("total_transaction_count") & Environment.NewLine
            result &= dt.Rows(0)("total_customer_count") & Environment.NewLine
        End If
        result = result.TrimEnd()
        Return result
    End Function
    Public Function Discounts(ByVal cutoff_date As DateTime) As String
        Dim result As String = ""
        Dim dt As DataTable = rules.mGetMegaworldDiscounts(cutoff_date)
        If dt.Rows.Count > 0 Then
            For a As Integer = 0 To dt.Rows.Count - 1
                result &= dt.Rows(a)(0) & Environment.NewLine
            Next
        End If
        result = result.TrimEnd()
        Return result
    End Function
    Public Function DailySales_File_Name(ByVal cutoff_date As DateTime) As String
        Dim result As String = ""
        Dim pos_number As String = ""
        Dim dt As DataTable = rules_payment.mGetTerminalName()
        If dt.Rows.Count > 0 Then
            pos_number = CInt(dt.Rows(0)(0)).ToString("D2")
        End If
        Dim tenant_code As String = rules.mGetfirstFourCharacterOfTenantCode
        Dim counter As Integer = rules.mGetUploadingOfSales(cutoff_date)
        Dim cc As String = counter
        result = "S" & tenant_code & pos_number & counter & "." & mGetMonthFileName(cutoff_date) & cutoff_date.Day.ToString("D2")
        Return result
    End Function
    Public Function HourlySales_File_Name(ByVal cutoff_date As DateTime) As String
        Dim result As String = ""
        Dim pos_number As String = ""
        Dim dt As DataTable = rules_payment.mGetTerminalName()
        If dt.Rows.Count > 0 Then
            pos_number = CInt(dt.Rows(0)(0)).ToString("D2")
        End If
        Dim tenant_code As String = rules.mGetFirstFourCharacterOfTenantCode
        Dim counter As Integer = rules.mGetUploadingOfHourlySales(cutoff_date)
        Dim cc As String = counter
        result = "H" & tenant_code & pos_number & counter & "." & mGetMonthFileName(cutoff_date) & cutoff_date.Day.ToString("D2")
        Return result
    End Function
    Public Function Discounts_File_Name(ByVal cutoff_date As DateTime) As String
        Dim result As String = ""
        Dim pos_number As String = ""
        Dim dt As DataTable = rules_payment.mGetTerminalName()
        If dt.Rows.Count > 0 Then
            pos_number = CInt(dt.Rows(0)(0)).ToString("D2")
        End If
        Dim tenant_code As String = rules.mGetfirstFourCharacterOfTenantCode
        Dim counter As Integer = rules.mGetUploadingOfDiscounts(cutoff_date)
        Dim cc As String = counter
        result = "D" & tenant_code & pos_number & counter & "." & mGetMonthFileName(cutoff_date) & cutoff_date.Day.ToString("D2")
        Return result
    End Function
    Public Function mGetMonthFileName(ByVal cutoff_date As DateTime) As String
        Dim result As String = ""

        If cutoff_date.Month = 10 Then
            result = "A"
        ElseIf cutoff_date.Month = 11 Then
            result = "B"
        ElseIf cutoff_date.Month = 12 Then
            result = "C"
        Else
            result = cutoff_date.Month
        End If

        Return result
    End Function
End Class
