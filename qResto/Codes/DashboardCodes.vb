Imports System.Data.SqlClient
Imports CommonFunction
Imports GlobalVariables
Imports DBSettings
Public Class DashboardCodes
    Dim com_func As New mCommonFunction
    Dim dbset As New mDBSettings
    Dim Audit As New AuditCodes
    Public Function mSelectTableDashboard(ByVal category_id As String, ByVal status_id As String) As DataTable
        Dim result As DataTable = Nothing
        Dim arrInputParameters(1) As SqlParameter
        Dim arrInputValues(1) As String

        arrInputParameters(0) = New SqlParameter("category_id", SqlDbType.VarChar)
        arrInputParameters(1) = New SqlParameter("status_id", SqlDbType.VarChar)

        arrInputValues(0) = category_id
        arrInputValues(1) = status_id


        result = dbset.mExecProcDt("qResto_spSelectTableDashboard", arrInputParameters, arrInputValues)

        Return result
    End Function
End Class