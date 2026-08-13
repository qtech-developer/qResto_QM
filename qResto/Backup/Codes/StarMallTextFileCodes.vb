Imports System.Data.SqlClient
Imports CommonFunction
Imports GlobalVariables
Imports DBSettings
Public Class StarMallTextFileCodes
    Dim com_func As New mCommonFunction
    Dim dbset As New mDBSettings
    Dim Audit As New AuditCodes
    Public Function mGetSales01(ByVal _date As String) As DataTable

        Dim dtList As DataTable = Nothing
        Dim arrInputParameters(0) As SqlParameter
        Dim arrInputValues(0) As String

        arrInputParameters(0) = New SqlParameter("date", SqlDbType.VarChar)

        arrInputValues(0) = _date

        dtList = dbset.mExecProcDt("qResto_spSelectStarMallSales01", arrInputParameters, arrInputValues)
        Return dtList
    End Function
    Public Function mGetSales99(ByVal _date As String) As DataTable

        Dim dtList As DataTable = Nothing
        Dim arrInputParameters(0) As SqlParameter
        Dim arrInputValues(0) As String

        arrInputParameters(0) = New SqlParameter("date", SqlDbType.VarChar)

        arrInputValues(0) = _date

        dtList = dbset.mExecProcDt("qResto_spSelectStarMallSales99", arrInputParameters, arrInputValues)
        Return dtList
    End Function
    Public Function mGetSales95(ByVal _date As String) As DataTable

        Dim dtList As DataTable = Nothing
        Dim arrInputParameters(0) As SqlParameter
        Dim arrInputValues(0) As String

        arrInputParameters(0) = New SqlParameter("date", SqlDbType.VarChar)

        arrInputValues(0) = _date

        dtList = dbset.mExecProcDt("qResto_spSelectStarMallSales95", arrInputParameters, arrInputValues)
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
End Class
