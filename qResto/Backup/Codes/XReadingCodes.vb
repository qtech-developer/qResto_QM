Imports System.Data.SqlClient
Imports GlobalVariables
Imports CommonFunction
Imports DBSettings

Public Class XReadingCodes
    Dim com_func As New mCommonFunction
    Dim dbset As New mDBSettings
    Dim audit As New AuditCodes
    Public Function mInsertXReading(ByVal shift_id As Integer) As String
        Dim result As String
        Dim arrInputParameters(0) As SqlParameter
        Dim arrInputValues(0) As String

        arrInputParameters(0) = New SqlParameter("shift_id", SqlDbType.VarChar)

        arrInputValues(0) = shift_id

        result = dbset.mExecProcReturnValue("qResto_spInsertXReading", arrInputParameters, arrInputValues)

        Return result
    End Function
End Class
