Imports System.Data.SqlClient
Imports CommonFunction
Imports GlobalVariables
Imports DBSettings
Public Class AyalaTextFileCodes
    Dim com_func As New mCommonFunction
    Dim dbset As New mDBSettings
    Dim Audit As New AuditCodes
    Public Function mGetAyalaDailySales(ByVal cutoff_date As Date) As DataTable

        Dim dtList As DataTable
        Dim arrInputParameters(0) As SqlParameter
        Dim arrInputValues(0) As String

        arrInputParameters(0) = New SqlParameter("cutoff_date", SqlDbType.VarChar)

        arrInputValues(0) = cutoff_date

        dtList = dbset.mExecProcDt("qResto_spReportAyalaDailySales", arrInputParameters, arrInputValues)
        Return dtList
    End Function
    Public Function mGetAyalaHourlySales(ByVal cutoff_date As Date) As DataTable

        Dim dtList As DataTable
        Dim arrInputParameters(0) As SqlParameter
        Dim arrInputValues(0) As String

        arrInputParameters(0) = New SqlParameter("cutoff_date", SqlDbType.VarChar)

        arrInputValues(0) = cutoff_date

        dtList = dbset.mExecProcDt("qResto_spReportAyalaHourlySales", arrInputParameters, arrInputValues)
        Return dtList
    End Function
End Class
