Imports System.Data.SqlClient
Imports CommonFunction
Imports GlobalVariables
Imports DBSettings

Public Class InventoryCutoffCodes
    Dim com_func As New mCommonFunction
    Dim dbset As New mDBSettings
    Dim Audit As New AuditCodes

    Public Function mSelectInventoryCutoff() As DataTable
        Dim result As DataTable = Nothing
        
        result = dbset.mExecProcDt("qResto_spSelectInventoryCutoff")

        Return result
    End Function
    Public Function mInsertUpdateInventoryCutoff(ByVal id As Integer, _
  ByVal user_id As Integer, _
  ByVal shift_id As Integer, _
  ByVal inventory_item_id As Integer, _
  ByVal unit As String, _
  ByVal name As String, _
  ByVal cost As Decimal, _
  ByVal stock As Decimal, _
  ByVal physical_count As Decimal, _
  ByVal difference As Decimal) As String

        Dim result As String
        Dim arrInputParameters(9) As SqlParameter
        Dim arrInputValues(9) As String

        arrInputParameters(0) = New SqlParameter("id", SqlDbType.VarChar)
        arrInputParameters(1) = New SqlParameter("user_id", SqlDbType.VarChar)
        arrInputParameters(2) = New SqlParameter("shift_id", SqlDbType.VarChar)
        arrInputParameters(3) = New SqlParameter("inventory_item_id", SqlDbType.VarChar)
        arrInputParameters(4) = New SqlParameter("unit", SqlDbType.VarChar)
        arrInputParameters(5) = New SqlParameter("name", SqlDbType.VarChar)
        arrInputParameters(6) = New SqlParameter("cost", SqlDbType.VarChar)
        arrInputParameters(7) = New SqlParameter("stock", SqlDbType.VarChar)
        arrInputParameters(8) = New SqlParameter("physical_count", SqlDbType.VarChar)
        arrInputParameters(9) = New SqlParameter("difference", SqlDbType.VarChar)

        arrInputValues(0) = id
        arrInputValues(1) = user_id
        arrInputValues(2) = shift_id
        arrInputValues(3) = inventory_item_id
        arrInputValues(4) = unit
        arrInputValues(5) = name
        arrInputValues(6) = cost
        arrInputValues(7) = stock
        arrInputValues(8) = physical_count
        arrInputValues(9) = difference

        If id > 0 Then
            Dim dt As DataTable = Audit.mSetOldValues(id, "qResto_InventoryCutoff")
            AuditCodes.dtOldValues = dt
        End If

        result = dbset.mExecProcReturnValue("qResto_spInsertUpdateInventoryCutoff", arrInputParameters, arrInputValues)
        If id > 0 Then
            Dim dt As DataTable = Audit.mSetOldValues(id, "qResto_InventoryCutoff")
            Audit.UpdateAudit("qResto_InventoryCutoff", id, mGlobalVariables.mUserID, dt)
        Else
            Audit.InsertDeleteAudit("INSERT", "qResto_InventoryCutoff", result, mGlobalVariables.mUserID)
        End If

        Return result
    End Function
End Class
