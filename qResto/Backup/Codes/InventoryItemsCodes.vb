Imports System.Data.SqlClient
Imports CommonFunction
Imports GlobalVariables
Imports DBSettings

Public Class InventoryItemsCodes
    Dim com_func As New mCommonFunction
    Dim dbset As New mDBSettings
    Dim Audit As New AuditCodes

    Public Function mSelectInventoryItems(ByVal name As String) As DataTable
        Dim result As DataTable = Nothing
        Dim arrInputParameters(0) As SqlParameter
        Dim arrInputValues(0) As String

        arrInputParameters(0) = New SqlParameter("name", SqlDbType.VarChar)
        arrInputValues(0) = name

        result = dbset.mExecProcDt("qResto_spSelectInventoryItems", arrInputParameters, arrInputValues)

        Return result
    End Function

    Public Function mInsertUpdateInventoryItems(ByVal id As Integer, _
     ByVal supplier_id As Integer, _
     ByVal unit_id As Integer, _
     ByVal name As String, _
     ByVal cost As Decimal) As String

        Dim result As String
        Dim arrInputParameters(4) As SqlParameter
        Dim arrInputValues(4) As String

        arrInputParameters(0) = New SqlParameter("id", SqlDbType.VarChar)
        arrInputParameters(1) = New SqlParameter("supplier_id", SqlDbType.VarChar)
        arrInputParameters(2) = New SqlParameter("unit_id", SqlDbType.VarChar)
        arrInputParameters(3) = New SqlParameter("name", SqlDbType.VarChar)
        arrInputParameters(4) = New SqlParameter("cost", SqlDbType.VarChar)

        arrInputValues(0) = id
        arrInputValues(1) = supplier_id
        arrInputValues(2) = unit_id
        arrInputValues(3) = name
        arrInputValues(4) = cost

        If id > 0 Then
            Dim dt As DataTable = Audit.mSetOldValues(id, "qResto_InventoryItems")
            AuditCodes.dtOldValues = dt
        End If

        result = dbset.mExecProcReturnValue("qResto_spInsertUpdateInventoryItems", arrInputParameters, arrInputValues)
        If id > 0 Then
            Dim dt As DataTable = Audit.mSetOldValues(id, "qResto_InventoryItems")
            Audit.UpdateAudit("qResto_InventoryItems", id, mGlobalVariables.mUserID, dt)
        Else
            Audit.InsertDeleteAudit("INSERT", "qResto_InventoryItems", result, mGlobalVariables.mUserID)
        End If

        Return result
    End Function
    Public Function mDeleteInventoryItems(ByVal id As Integer) As String
        Dim result As String

        Dim arrInputParameters(0) As SqlParameter
        Dim arrInputValues(0) As String

        arrInputParameters(0) = New SqlParameter("id", SqlDbType.VarChar)
        arrInputValues(0) = id

        result = dbset.mExecProcStr("qResto_spDeleteInventoryItems", arrInputParameters, arrInputValues)
        Audit.InsertDeleteAudit("DELETE", "qResto_InventoryItems", id, mGlobalVariables.mUserID)
        Return result
    End Function
End Class