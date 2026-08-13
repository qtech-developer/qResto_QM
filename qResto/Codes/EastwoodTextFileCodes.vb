Imports System.Data.SqlClient
Imports CommonFunction
Imports GlobalVariables
Imports DBSettings
Public Class EastwoodTextFileCodes
    Dim com_func As New mCommonFunction
    Dim dbset As New mDBSettings
    Dim Audit As New AuditCodes
    Public Function mGetfirstFourCharacterOfTenantCode() As String
        Dim result As String = ""
        Dim dt As DataTable = Nothing


        dt = dbset.mExecProcDt("qResto_spGetFirstFourCharacterOfTenantCode")
        If dt.Rows.Count > 0 Then
            result = dt.Rows(0)(0)
        End If
        Return result
    End Function
    Public Function mGetMegaworldDailySales(ByVal _date As Date) As DataTable

        Dim dtList As DataTable
        Dim arrInputParameters(0) As SqlParameter
        Dim arrInputValues(0) As String

        arrInputParameters(0) = New SqlParameter("cutoff_date", SqlDbType.VarChar)

        arrInputValues(0) = _date

        dtList = dbset.mExecProcDt("qResto_spReportMegaworldDailySales", arrInputParameters, arrInputValues)
        Return dtList
    End Function
    Public Function mGetMegaworldHourlySales(ByVal _date As Date) As DataTable

        Dim dtList As DataTable
        Dim arrInputParameters(0) As SqlParameter
        Dim arrInputValues(0) As String

        arrInputParameters(0) = New SqlParameter("cutoff_date", SqlDbType.VarChar)

        arrInputValues(0) = _date

        dtList = dbset.mExecProcDt("qResto_spReportMegaworldHourlySales", arrInputParameters, arrInputValues)
        Return dtList
    End Function
    Public Function mGetMegaworldDiscounts(ByVal _date As Date) As DataTable

        Dim dtList As DataTable
        Dim arrInputParameters(0) As SqlParameter
        Dim arrInputValues(0) As String

        arrInputParameters(0) = New SqlParameter("cutoff_date", SqlDbType.VarChar)

        arrInputValues(0) = _date

        dtList = dbset.mExecProcDt("qResto_spReportMegaworldDiscounts", arrInputParameters, arrInputValues)
        Return dtList
    End Function
    Public Function mGetDatesWithoutDailySalesInRLC() As DataTable

        Dim dtList As DataTable


        dtList = dbset.mExecProcDt("qResto_spGetDatesWithoutDailySalesInRLC")
        Return dtList
    End Function
    Public Function mGetDatesWithoutHourlySalesInRLC() As DataTable

        Dim dtList As DataTable


        dtList = dbset.mExecProcDt("qResto_spGetDatesWithoutHourlySalesInRLC")
        Return dtList
    End Function
    Public Function mGetDatesWithoutDiscountsInRLC() As DataTable

        Dim dtList As DataTable


        dtList = dbset.mExecProcDt("qResto_spGetDatesWithoutDiscountsInRLC")
        Return dtList
    End Function
    Public Function mInsertUploadingOfDailySales(ByVal _date As Date, ByVal file_name As String) As String

        Dim dtList As String
        Dim arrInputParameters(2) As SqlParameter
        Dim arrInputValues(2) As String

        arrInputParameters(0) = New SqlParameter("cutoff_date", SqlDbType.VarChar)
        arrInputParameters(1) = New SqlParameter("user_id", SqlDbType.VarChar)
        arrInputParameters(2) = New SqlParameter("file_name", SqlDbType.VarChar)

        arrInputValues(0) = _date
        arrInputValues(1) = mGlobalVariables.mUserID
        arrInputValues(2) = file_name

        dtList = dbset.mExecProcStr("qResto_spInsertUploadingOfSales", arrInputParameters, arrInputValues)
        Return dtList
    End Function
    Public Function mInsertUploadingOfHourlySales(ByVal _date As Date, ByVal file_name As String) As String

        Dim dtList As String
        Dim arrInputParameters(2) As SqlParameter
        Dim arrInputValues(2) As String

        arrInputParameters(0) = New SqlParameter("cutoff_date", SqlDbType.VarChar)
        arrInputParameters(1) = New SqlParameter("user_id", SqlDbType.VarChar)
        arrInputParameters(2) = New SqlParameter("file_name", SqlDbType.VarChar)

        arrInputValues(0) = _date
        arrInputValues(1) = mGlobalVariables.mUserID
        arrInputValues(2) = file_name

        dtList = dbset.mExecProcStr("qResto_spInsertUploadingOfHourlySales", arrInputParameters, arrInputValues)
        Return dtList
    End Function
    Public Function mInsertUploadingOfDiscounts(ByVal _date As Date, ByVal file_name As String) As String

        Dim dtList As String
        Dim arrInputParameters(2) As SqlParameter
        Dim arrInputValues(2) As String

        arrInputParameters(0) = New SqlParameter("cutoff_date", SqlDbType.VarChar)
        arrInputParameters(1) = New SqlParameter("user_id", SqlDbType.VarChar)
        arrInputParameters(2) = New SqlParameter("file_name", SqlDbType.VarChar)

        arrInputValues(0) = _date
        arrInputValues(1) = mGlobalVariables.mUserID
        arrInputValues(2) = file_name

        dtList = dbset.mExecProcStr("qResto_spInsertUploadingOfDiscounts", arrInputParameters, arrInputValues)
        Return dtList
    End Function
    Public Function mGetUploadingOfSales(ByVal _date As Date) As String

        Dim dtList As String
        Dim arrInputParameters(0) As SqlParameter
        Dim arrInputValues(0) As String

        arrInputParameters(0) = New SqlParameter("cutoff_date", SqlDbType.VarChar)

        arrInputValues(0) = _date

        dtList = dbset.mExecProcReturnValue("qResto_spGETUploadingOfSales", arrInputParameters, arrInputValues)
        Return dtList
    End Function
    Public Function mGetUploadingOfHourlySales(ByVal _date As Date) As String

        Dim dtList As String
        Dim arrInputParameters(0) As SqlParameter
        Dim arrInputValues(0) As String

        arrInputParameters(0) = New SqlParameter("cutoff_date", SqlDbType.VarChar)

        arrInputValues(0) = _date

        dtList = dbset.mExecProcReturnValue("qResto_spGetUploadingOfHourlySales", arrInputParameters, arrInputValues)
        Return dtList
    End Function
    Public Function mGetUploadingOfDiscounts(ByVal _date As Date) As String

        Dim dtList As String
        Dim arrInputParameters(0) As SqlParameter
        Dim arrInputValues(0) As String

        arrInputParameters(0) = New SqlParameter("cutoff_date", SqlDbType.VarChar)

        arrInputValues(0) = _date

        dtList = dbset.mExecProcReturnValue("qResto_spGetUploadingOfDiscounts", arrInputParameters, arrInputValues)
        Return dtList
    End Function
End Class
