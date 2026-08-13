Imports Codes
Public Class AyalaCodes
    Dim rules As New AyalaTextFileCodes
    Dim rules_mallsettings As New StarMallSettingsCodes
    Dim rules_payment As New PaymentCodes
    Dim rules_zreport As New ZReadingCodes
    Public Function Dailysales(ByVal cutoff_date As DateTime) As String
        Dim result As String = "TRANDATE,OLDGT,NEWGT,DLYSALE,TOTDISC,TOTREF,TOTCAN,VAT,TENTNAME,BEGINV,ENDINV,BEGOR,ENDOR,TRANCNT,LOCALTX,SERVCHARGE,NOTAXSALE,RAWGROSS,DLYLOCTAX,OTHERS,TERMNUM"
        result &= Environment.NewLine()
        Dim dt As DataTable = rules.mGetAyalaDailySales(cutoff_date)
        If dt.Rows.Count > 0 Then
            result &= dt.Rows(0)("cutoff_date") & ","
            result &= dt.Rows(0)("old_grand_total") & ","
            result &= dt.Rows(0)("new_grand_total") & ","
            result &= dt.Rows(0)("daily_sales") & ","
            result &= dt.Rows(0)("total_discount") & ","
            result &= dt.Rows(0)("refund_amount") & ","
            result &= dt.Rows(0)("void_returns_amount") & ","
            result &= dt.Rows(0)("vat") & ","
            result &= dt.Rows(0)("tenant_name") & ","
            result &= "0,"
            result &= "0,"
            result &= dt.Rows(0)("start_or") & ","
            result &= dt.Rows(0)("end_or") & ","
            result &= dt.Rows(0)("transaction_count") & ","
            result &= dt.Rows(0)("local_tax") & ","
            result &= dt.Rows(0)("service_charge") & ","
            result &= dt.Rows(0)("non_tax") & ","
            result &= dt.Rows(0)("gross_sales") & ","
            result &= dt.Rows(0)("daily_sales_exclusive_of_local_tax") & ","
            result &= dt.Rows(0)("other") & ","
            result &= dt.Rows(0)("pos_name")
        End If
        result = result.TrimEnd()
        Return result
    End Function
    Public Function Hourlysales(ByVal cutoff_date As DateTime) As String
        Dim result As String = "TRANDATE,HOUR,SALES,TRANCNT,TENTNAME,TERMNUM"
        result &= Environment.NewLine()
        Dim dt As DataTable = rules.mGetAyalaHourlySales(cutoff_date)
        If dt.Rows.Count > 0 Then
            For a As Integer = 0 To dt.Rows.Count - 1
                result &= dt.Rows(a)("date") & "," & _
                          dt.Rows(a)("time") & "," & _
                          dt.Rows(a)("amount_due") & "," & _
                          dt.Rows(a)("transaction_count") & "," & _
                          dt.Rows(a)("tenant_name") & "," & _
                          dt.Rows(a)("terminal_number") & Environment.NewLine
            Next

        End If
        result = result.TrimEnd()
        Return result
    End Function
    Public Function DailySales_File_Name(ByVal cutoff_date As DateTime) As String
        Dim result As String = ""
        Dim contract_number As String = ""
        Dim dt As DataTable = rules_mallsettings.mSelectStarMallSettings("")
        If dt.Rows.Count > 0 Then
            contract_number = dt.Rows(0)("contract_number")
        End If
        Dim mm As String = cutoff_date.Month.ToString("D2")
        Dim dd As String = cutoff_date.Day.ToString("D2")
        result = contract_number & mm & dd & ".TXT"
        Return result
    End Function
    Public Function HourlySales_File_Name(ByVal cutoff_date As DateTime) As String
        Dim result As String = ""
        Dim contract_number As String = ""
        Dim dt As DataTable = rules_mallsettings.mSelectStarMallSettings("")
        If dt.Rows.Count > 0 Then
            contract_number = dt.Rows(0)("contract_number")
        End If
        Dim mm As String = cutoff_date.Month.ToString("D2")
        Dim dd As String = cutoff_date.Day.ToString("D2")
        result = contract_number & mm & dd & "H.TXT"
        Return result
    End Function
End Class
