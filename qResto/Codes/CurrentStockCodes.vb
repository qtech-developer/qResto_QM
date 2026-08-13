Imports System.Data.SqlClient
Imports CommonFunction
Imports GlobalVariables
Imports DBSettings
Public Class CurrentStockCodes
    Dim com_func As New mCommonFunction
    Dim dbset As New mDBSettings
    Dim Audit As New AuditCodes
    Public Function mSelectCurrentStock(ByVal name As String) As DataTable
        Dim result As DataTable = Nothing
        Dim arrInputParameters(0) As SqlParameter
        Dim arrInputValues(0) As String

        arrInputParameters(0) = New SqlParameter("name", SqlDbType.VarChar)

        arrInputValues(0) = name

        result = dbset.mExecProcDt("qResto_spSelectCurrentStock", arrInputParameters, arrInputValues)

        Return result
    End Function
End Class
