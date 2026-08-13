Imports System.Data.SqlClient
Imports CommonFunction
Imports GlobalVariables
Imports DBSettings

Public Class TablesCodes
    Dim com_func As New mCommonFunction
    Dim dbset As New mDBSettings
    Dim Audit As New AuditCodes

    Public Function mSelectTables(ByVal name As String) As DataTable
        Dim result As DataTable = Nothing
        Dim arrInputParameters(0) As SqlParameter
        Dim arrInputValues(0) As String

        arrInputParameters(0) = New SqlParameter("name", SqlDbType.VarChar)
        arrInputValues(0) = name


        result = dbset.mExecProcDt("qResto_spSelectTables", arrInputParameters, arrInputValues)

        Return result
    End Function

    Public Function mInsertUpdateTables(ByVal id As Integer, _
     ByVal category_id As Integer, _
     ByVal name As String, _
     ByVal description As String) As String

        Dim result As String
        Dim arrInputParameters(3) As SqlParameter
        Dim arrInputValues(3) As String

        arrInputParameters(0) = New SqlParameter("id", SqlDbType.VarChar)
        arrInputParameters(1) = New SqlParameter("category_id", SqlDbType.VarChar)
        arrInputParameters(2) = New SqlParameter("name", SqlDbType.VarChar)
        arrInputParameters(3) = New SqlParameter("description", SqlDbType.VarChar)

        arrInputValues(0) = id
        arrInputValues(1) = category_id
        arrInputValues(2) = name
        arrInputValues(3) = description

        If id > 0 Then
            Dim dt As DataTable = Audit.mSetOldValues(id, "qResto_Tables")
            AuditCodes.dtOldValues = dt
        End If

        result = dbset.mExecProcReturnValue("qResto_spInsertUpdateTables", arrInputParameters, arrInputValues)
        If id > 0 Then
            Dim dt As DataTable = Audit.mSetOldValues(id, "qResto_Tables")
            Audit.UpdateAudit("qResto_Tables", id, mGlobalVariables.mUserID, dt)
        Else
            Audit.InsertDeleteAudit("INSERT", "qResto_Tables", result, mGlobalVariables.mUserID)
        End If

        Return result
    End Function
    Public Function mDeleteTables(ByVal id As Integer) As String
        Dim result As String

        Dim arrInputParameters(0) As SqlParameter
        Dim arrInputValues(0) As String

        arrInputParameters(0) = New SqlParameter("id", SqlDbType.VarChar)
        arrInputValues(0) = id

        result = dbset.mExecProcStr("qResto_spDeleteTables", arrInputParameters, arrInputValues)
        Audit.InsertDeleteAudit("DELETE", "qResto_Tables", id, mGlobalVariables.mUserID)
        Return result
    End Function
    Public Function mSelectAvailableTables(ByVal id As Integer) As DataTable
        Dim result As DataTable = Nothing
        Dim arrInputParameters(0) As SqlParameter
        Dim arrInputValues(0) As String

        arrInputParameters(0) = New SqlParameter("id", SqlDbType.VarChar)
        arrInputValues(0) = id


        result = dbset.mExecProcDt("qResto_spSelectAvailableTables", arrInputParameters, arrInputValues)

        Return result
    End Function
    Public Function mGetTableTransaction(ByVal id As Integer) As DataTable
        Dim result As DataTable = Nothing
        Dim arrInputParameters(0) As SqlParameter
        Dim arrInputValues(0) As String

        arrInputParameters(0) = New SqlParameter("id", SqlDbType.VarChar)
        arrInputValues(0) = id


        result = dbset.mExecProcDt("qResto_spGetTableTransaction", arrInputParameters, arrInputValues)

        Return result
    End Function
    Public Function mGetTableOrders(ByVal transaction_id As Integer) As DataTable
        Dim result As DataTable = Nothing
        Dim arrInputParameters(0) As SqlParameter
        Dim arrInputValues(0) As String

        arrInputParameters(0) = New SqlParameter("transaction_id", SqlDbType.VarChar)
        arrInputValues(0) = transaction_id


        result = dbset.mExecProcDt("qResto_spGetTableOrders", arrInputParameters, arrInputValues)

        Return result
    End Function
    Public Function mUpdateTableTransaction(ByVal id As Integer, _
    ByVal table_id As Integer, _
    ByVal customer_count As Integer) As String

        Dim result As String
        Dim arrInputParameters(2) As SqlParameter
        Dim arrInputValues(2) As String

        arrInputParameters(0) = New SqlParameter("id", SqlDbType.VarChar)
        arrInputParameters(1) = New SqlParameter("table_id", SqlDbType.VarChar)
        arrInputParameters(2) = New SqlParameter("customer_count", SqlDbType.VarChar)

        arrInputValues(0) = id
        arrInputValues(1) = table_id
        arrInputValues(2) = customer_count

        If id > 0 Then
            Dim dt As DataTable = Audit.mSetOldValues(id, "qResto_TableTransaction")
            AuditCodes.dtOldValues = dt
        End If

        result = dbset.mExecProcStr("qResto_spUpdateTableTransaction", arrInputParameters, arrInputValues)
        If id > 0 Then
            Dim dt As DataTable = Audit.mSetOldValues(id, "qResto_TableTransaction")
            Audit.UpdateAudit("qResto_TableTransaction", id, mGlobalVariables.mUserID, dt)
        Else
            Audit.InsertDeleteAudit("INSERT", "qResto_TableTransaction", result, mGlobalVariables.mUserID)
        End If

        Return result
    End Function
    Public Function mDeleteMenuItemsTableTransaction(ByVal id As Integer) As String

        Dim result As String

        Dim arrInputParameters(0) As SqlParameter
        Dim arrInputValues(0) As String

        arrInputParameters(0) = New SqlParameter("id", SqlDbType.VarChar)
        arrInputValues(0) = id

        result = dbset.mExecProcStr("qResto_spDeleteMenuItemsTableTransaction", arrInputParameters, arrInputValues)
        Audit.InsertDeleteAudit("DELETE", "qResto_MenuOrdering", id, mGlobalVariables.mUserID)
        Return result
    End Function
    Public Function mGetTransactionCount() As String
        Dim result As String
        Dim arrInputParameters(0) As SqlParameter
        Dim arrInputValues(0) As String

        arrInputParameters(0) = New SqlParameter("transaction_id", SqlDbType.VarChar)
        arrInputValues(0) = mGlobalVariables.mTransactionID


        result = dbset.mExecProcReturnValue("qResto_spGetTransactionCount", arrInputParameters, arrInputValues)

        Return result
    End Function
End Class