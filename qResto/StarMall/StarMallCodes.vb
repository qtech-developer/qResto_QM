Imports Codes
Public Class StarMallCodes
    Dim rules As New StarMallTextFileCodes
    Public Function file_name(ByVal cutoff_date As DateTime) As String
        Dim result As String = ""
        Dim counter As Integer = rules.mGetUploadingOfSales(cutoff_date)
        Dim cc As String = counter.ToString("D2")
        result = CDate(cutoff_date).ToString("MMddyy") & cc + ".sal"
        Return result
    End Function
    Public Function StarMallTextFileResult(ByVal cutoff_date As DateTime) As String
        Dim result As String = ""
        result = sales01(cutoff_date) & sales99(cutoff_date) & sales95(cutoff_date)
        Return result
    End Function
    Private Function sales01(ByVal cutoff_date As DateTime) As String
        Dim result As String = ""
        Dim dt As DataTable = rules.mGetSales01(cutoff_date)
        If dt.Rows.Count > 0 Then
            For a As Integer = 0 To dt.Rows.Count - 1
                result &= dt.Rows(a)("record_id") & " "
                result &= dt.Rows(a)("stall_code") & " "
                result &= dt.Rows(a)("date") & " "
                result &= dt.Rows(a)("time") & " "
                result &= dt.Rows(a)("gross") & " "
                result &= dt.Rows(a)("vat") & " "
                result &= dt.Rows(a)("discount") & " "
                result &= dt.Rows(a)("service_charge") & " "
                result &= dt.Rows(a)("no_of_transaction") & " "
                result &= dt.Rows(a)("sales_dept_code") & " "
                result &= "0 "
                result &= "0.00 "
                result &= dt.Rows(a)("no_of_cancelled") & " "
                result &= dt.Rows(a)("cancelled") & " "
                result &= dt.Rows(a)("gross_nonvat") & Environment.NewLine

            Next
        End If
        Return result

    End Function
    Private Function sales99(ByVal cutoff_date As DateTime) As String
        Dim result As String = ""
        Dim dt As DataTable = rules.mGetSales99(cutoff_date)
        If dt.Rows.Count > 0 Then
            For a As Integer = 0 To dt.Rows.Count - 1
                result &= dt.Rows(a)("record_id") & " "
                result &= dt.Rows(a)("stall_code") & " "
                result &= dt.Rows(a)("date") & " "
                result &= dt.Rows(a)("gross") & " "
                result &= dt.Rows(a)("vat") & " "
                result &= dt.Rows(a)("discount") & " "
                result &= dt.Rows(a)("service_charge") & " "
                result &= dt.Rows(a)("no_of_transaction") & " "
                result &= dt.Rows(a)("sales_dept_code") & " "
                result &= "0 "
                result &= "0.00 "
                result &= dt.Rows(a)("no_of_cancelled") & " "
                result &= dt.Rows(a)("cancelled") & " "
                result &= dt.Rows(a)("gross_nonvat") & Environment.NewLine
            Next
        End If
        Return result
    End Function
    Private Function sales95(ByVal cutoff_date As DateTime) As String
        Dim result As String = ""
        Dim dt As DataTable = rules.mGetSales95(cutoff_date)
        If dt.Rows.Count > 0 Then
            For a As Integer = 0 To dt.Rows.Count - 1
                result &= dt.Rows(a)("record_id") & " "
                result &= dt.Rows(a)("stall_code") & " "
                result &= dt.Rows(a)("date") & " "
                result &= dt.Rows(a)("old_grand") & " "
                result &= dt.Rows(a)("new_grand") & " "
                result &= dt.Rows(a)("reset_counter") & Environment.NewLine
            Next
        End If
        Return result
    End Function
End Class
