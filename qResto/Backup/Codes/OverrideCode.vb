Imports System.Data.SqlClient
Imports CommonFunction
Imports DBSettings
Imports GlobalVariables
Public Class OverrideCode
    Dim com_func As New mCommonFunction
    Dim dbset As New mDBSettings
    Public Function mCheckLoginOverride(ByVal username As String, ByVal password As String) As DataTable

        Dim dtList As DataTable = Nothing
        Dim arrInputParameters(1) As SqlParameter
        Dim arrInputValues(1) As String

        arrInputParameters(0) = New SqlParameter("username", SqlDbType.VarChar)
        arrInputParameters(1) = New SqlParameter("password", SqlDbType.VarChar)

        arrInputValues(0) = username
        arrInputValues(1) = com_func.getSHA1Hash(password)

        dtList = dbset.mExecProcDt("qResto_spCheckLoginOverride", arrInputParameters, arrInputValues)
        Return dtList
    End Function
    Public Function mInsertOverride(ByVal id As String, ByVal reason As String, ByVal user_id As Integer) As String

        Dim result As String = Nothing
        Dim arrInputParameters(2) As SqlParameter
        Dim arrInputValues(2) As String

        arrInputParameters(0) = New SqlParameter("id", SqlDbType.VarChar)
        arrInputParameters(1) = New SqlParameter("reason", SqlDbType.VarChar)
        arrInputParameters(2) = New SqlParameter("user_id", SqlDbType.VarChar)

        arrInputValues(0) = id
        arrInputValues(1) = reason
        arrInputValues(2) = user_id

        result = dbset.mExecProcStr("qResto_spInsertVoidOrder", arrInputParameters, arrInputValues)
        Return result
    End Function
End Class
