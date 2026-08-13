Imports System.Data.SqlClient
Imports GlobalVariables
Imports CommonFunction
Imports DBSettings

Public Class YReadingCodes
    Dim com_func As New mCommonFunction
    Dim dbset As New mDBSettings
    Dim audit As New AuditCodes
    Public Function mInsertYReading() As String

        Dim result As String
        Dim arrInputParameters(1) As SqlParameter
        Dim arrInputValues(1) As String

        arrInputParameters(0) = New SqlParameter("cutoff_date", SqlDbType.VarChar)
        arrInputParameters(1) = New SqlParameter("user_id", SqlDbType.VarChar)

        arrInputValues(0) = mGlobalVariables.mCutOffDate
        arrInputValues(1) = mGlobalVariables.mUserID

        result = dbset.mExecProcReturnValue("qResto_spInsertYReading", arrInputParameters, arrInputValues)

        Return result
    End Function
    Public Function mCheckYReading() As String

        Dim result As String
        Dim arrInputParameters(0) As SqlParameter
        Dim arrInputValues(0) As String

        arrInputParameters(0) = New SqlParameter("user_id", SqlDbType.VarChar)

        arrInputValues(0) = mGlobalVariables.mUserID

        result = dbset.mExecProcReturnValue("qResto_spCheckYReading", arrInputParameters, arrInputValues)

        Return result
    End Function
    Public Function mCheckYReadingPrint(ByVal shift_id As Integer) As String

        Dim result As String
        Dim arrInputParameters(0) As SqlParameter
        Dim arrInputValues(0) As String

        arrInputParameters(0) = New SqlParameter("shift_id", SqlDbType.VarChar)

        arrInputValues(0) = shift_id

        result = dbset.mExecProcReturnValue("qResto_spCheckYReadingPrint", arrInputParameters, arrInputValues)

        Return result
    End Function
End Class
