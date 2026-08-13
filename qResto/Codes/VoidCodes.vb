Imports System.Data.SqlClient
Imports CommonFunction
Imports GlobalVariables
Imports DBSettings
Public Class VoidCodes
    Dim com_func As New mCommonFunction
    Dim dbset As New mDBSettings
    Dim Audit As New AuditCodes
    Public Function mInsertVoidOR(ByVal or_no As String) As String

        Dim result As String
        Dim arrInputParameters(4) As SqlParameter
        Dim arrInputValues(4) As String

        arrInputParameters(0) = New SqlParameter("or_no", SqlDbType.VarChar)
        arrInputParameters(1) = New SqlParameter("user_id", SqlDbType.VarChar)
        arrInputParameters(2) = New SqlParameter("user_name", SqlDbType.VarChar)
        arrInputParameters(3) = New SqlParameter("shift_id", SqlDbType.VarChar)
        arrInputParameters(4) = New SqlParameter("cutoff_date", SqlDbType.VarChar)

        arrInputValues(0) = or_no
        arrInputValues(1) = mGlobalVariables.mUserID
        arrInputValues(2) = mGlobalVariables.mUserName
        arrInputValues(3) = mGlobalVariables.mShiftID
        arrInputValues(4) = mGlobalVariables.mCutOffDate


        result = dbset.mExecProcStr("qResto_spInsertVoidOR", arrInputParameters, arrInputValues)



        Return result
    End Function
    Public Function mCheckVoidedOR(ByVal or_no As String) As String
        Dim result As String
        Dim arrInputParameters(0) As SqlParameter
        Dim arrInputValues(0) As String

        arrInputParameters(0) = New SqlParameter("or_no", SqlDbType.VarChar)

        arrInputValues(0) = or_no


        result = dbset.mExecProcReturnValue("qResto_spCheckVoidedOR", arrInputParameters, arrInputValues)

        Return result
    End Function
    Public Function mCheckOR(ByVal or_no As String) As String
        Dim result As String
        Dim arrInputParameters(0) As SqlParameter
        Dim arrInputValues(0) As String

        arrInputParameters(0) = New SqlParameter("or_no", SqlDbType.VarChar)

        arrInputValues(0) = or_no


        result = dbset.mExecProcReturnValue("qResto_spCheckOR", arrInputParameters, arrInputValues)

        Return result
    End Function
End Class
