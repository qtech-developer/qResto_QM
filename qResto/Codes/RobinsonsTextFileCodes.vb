Imports System.Data.SqlClient
Imports CommonFunction
Imports GlobalVariables
Imports DBSettings
Public Class RobinsonsTextFileCodes
    Dim com_func As New mCommonFunction
    Dim dbset As New mDBSettings
    Dim Audit As New AuditCodes
    Public Function mGetUploadingOfSales(ByVal _date As Date) As String

        Dim dtList As String
        Dim arrInputParameters(0) As SqlParameter
        Dim arrInputValues(0) As String

        arrInputParameters(0) = New SqlParameter("cutoff_date", SqlDbType.VarChar)

        arrInputValues(0) = _date

        dtList = dbset.mExecProcReturnValue("qResto_spGETUploadingOfSales", arrInputParameters, arrInputValues)
        Return dtList
    End Function
    Public Function mGetRobinsonsReportByDate(ByVal cutoff_date As String) As DataTable

        Dim dtList As DataTable = Nothing
        Dim arrInputParameters(0) As SqlParameter
        Dim arrInputValues(0) As String

        arrInputParameters(0) = New SqlParameter("cutoff_date", SqlDbType.VarChar)

        arrInputValues(0) = cutoff_date

        dtList = dbset.mExecProcDt("qResto_spReportRobinsonByDate", arrInputParameters, arrInputValues)
        Return dtList
    End Function
End Class
