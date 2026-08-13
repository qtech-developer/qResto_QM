Imports System.Data.SqlClient
Imports CommonFunction
Imports GlobalVariables
Imports DBSettings
Public Class CashBoxCodes
    Dim com_func As New mCommonFunction
    Dim dbset As New mDBSettings
    Dim Audit As New AuditCodes
    Public Function mSelectCashBox() As DataTable
        Dim result As DataTable = Nothing
        Dim arrInputParameters(0) As SqlParameter
        Dim arrInputValues(0) As String

        arrInputParameters(0) = New SqlParameter("shift_id", SqlDbType.VarChar)
        arrInputValues(0) = mGlobalVariables.mShiftID


        result = dbset.mExecProcDt("qResto_spGetCashBox", arrInputParameters, arrInputValues)

        Return result
    End Function
End Class
