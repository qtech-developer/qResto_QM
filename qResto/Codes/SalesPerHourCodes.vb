Imports System.Data.SqlClient
Imports CommonFunction
Imports DBSettings
Imports GlobalVariables
Public Class SalesPerHourCodes
    Dim com_func As New mCommonFunction
    Dim dbset As New mDBSettings
    Dim audit As New AuditCodes
    Dim rules_payment As New PaymentCodes
    Public Function mInsertSalesPerHour() As String

        Dim result As String
        Dim arrInputParameters(2) As SqlParameter
        Dim arrInputValues(2) As String

        arrInputParameters(0) = New SqlParameter("cashier", SqlDbType.VarChar)
        arrInputParameters(1) = New SqlParameter("cutoff_date", SqlDbType.VarChar)
        arrInputParameters(2) = New SqlParameter("terminal_id", SqlDbType.VarChar)

        arrInputValues(0) = mGlobalVariables.mUserName
        arrInputValues(1) = mGlobalVariables.mCutOffDate
        arrInputValues(2) = getTerminalID()

        result = dbset.mExecProcReturnValue("qResto_spInsertSalesPerHourHistory", arrInputParameters, arrInputValues)
        Return result
    End Function
    Private Function getTerminalID() As String
        Dim result As String = ""

        Dim dt As DataTable = rules_payment.mGetTerminalID
        If dt.Rows.Count > 0 Then
            result = dt.Rows(0)(0)
        End If

        Return result

    End Function
End Class
