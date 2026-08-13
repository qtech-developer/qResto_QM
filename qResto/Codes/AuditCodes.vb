Imports System.Data.SqlClient
Imports CommonFunction
Imports DBSettings

Public Class AuditCodes
    Dim com_func As New mCommonFunction
    Dim dbset As New mDBSettings
    Public Shared dtOldValues As DataTable
    Public Shared dtNewValues As DataTable
    Public Function mInsertUpdateAuditTrail(ByVal type As String, _
                                           ByVal table_name As String, _
                                           ByVal pk As String, _
                                           ByVal field_name As String, _
                                           ByVal old_value As String, _
                                           ByVal new_value As String, _
                                           ByVal user_id As String) As String

        Dim result As String
        Dim arrInputParameters(6) As SqlParameter
        Dim arrInputValues(6) As String

        arrInputParameters(0) = New SqlParameter("type", SqlDbType.VarChar)
        arrInputParameters(1) = New SqlParameter("table_name", SqlDbType.VarChar)
        arrInputParameters(2) = New SqlParameter("pk", SqlDbType.VarChar)
        arrInputParameters(3) = New SqlParameter("field_name", SqlDbType.VarChar)
        arrInputParameters(4) = New SqlParameter("old_value", SqlDbType.VarChar)
        arrInputParameters(5) = New SqlParameter("new_value", SqlDbType.VarChar)
        arrInputParameters(6) = New SqlParameter("user_id", SqlDbType.VarChar)

        arrInputValues(0) = type
        arrInputValues(1) = table_name
        arrInputValues(2) = pk
        arrInputValues(3) = field_name
        arrInputValues(4) = old_value
        arrInputValues(5) = new_value
        arrInputValues(6) = user_id

        result = dbset.mExecProcStr("qResto_spInsertAuditTrail", arrInputParameters, arrInputValues)

        Return result
    End Function
    Public Sub InsertDeleteAudit(ByVal type As String, ByVal table_name As String, ByVal PK As String, ByVal user_id As Integer)
        Dim result As String = mInsertUpdateAuditTrail(type, table_name, PK, "", "", "", user_id)
    End Sub
    Public Sub UpdateAudit(ByVal table_name As String, ByVal PK As String, ByVal user_id As Integer, ByVal dtNewValues As DataTable)
        On Error Resume Next
        Dim name(dtOldValues.Columns.Count) As String
        Dim i As Integer = 0
        For Each column As DataColumn In dtOldValues.Columns
            name(i) = column.ColumnName
            i += 1
        Next
        For a As Integer = 0 To dtOldValues.Columns.Count - 1
            
            If TypeOf dtOldValues.Rows(0)(a) Is Byte() Then
                Dim old_value_byte As Byte() = IIf(IsDBNull(dtOldValues.Rows(0)(a)), "", dtOldValues.Rows(0)(a))
                Dim new_value_byte As Byte() = IIf(IsDBNull(dtNewValues.Rows(0)(a)), "", dtNewValues.Rows(0)(a))
                If old_value_byte.SequenceEqual(new_value_byte) = False Then
                    Dim result As String = mInsertUpdateAuditTrail("UPDATE", table_name, PK, name(a), "old value", "has been changed", user_id)
                End If
            Else
                Dim new_value As String = IIf(IsDBNull(dtNewValues.Rows(0)(a)), "", dtNewValues.Rows(0)(a))
                Dim old_value As String = IIf(IsDBNull(dtOldValues.Rows(0)(a)), "", dtOldValues.Rows(0)(a))
                If old_value <> new_value Then
                    Dim result As String = mInsertUpdateAuditTrail("UPDATE", table_name, PK, name(a), old_value, new_value, user_id)
                End If
            End If

        Next
    End Sub
    Public Function mSetOldValues(ByVal id As String, ByVal table_name As String) As DataTable

        Dim result As DataTable = Nothing
        Dim arrInputParameters(1) As SqlParameter
        Dim arrInputValues(1) As String

        arrInputParameters(0) = New SqlParameter("id", SqlDbType.VarChar)
        arrInputParameters(1) = New SqlParameter("table_name", SqlDbType.VarChar)


        arrInputValues(0) = id
        arrInputValues(1) = table_name

        result = dbset.mExecProcDt("qResto_spGetValuesAuditTrail", arrInputParameters, arrInputValues)
        Return result
    End Function

End Class
