Imports System.Data.SqlClient
Imports CommonFunction
Imports GlobalVariables
Imports DBSettings

Public Class InventoryDeliveryCodes
	Dim com_func As New mCommonFunction
	Dim dbset As New mDBSettings
	Dim Audit As New AuditCodes

	Public Function mSelectInventoryDelivery(Byval name as String) As DataTable
		Dim result As DataTable = Nothing
		Dim arrInputParameters(0) As SqlParameter
		Dim arrInputValues(0) As String

		arrInputParameters(0) = New SqlParameter("name", SqlDbType.VarChar)
		arrInputValues(0) = name

		
        result = dbset.mExecProcDt("qResto_spSelectInventoryDelivery", arrInputParameters, arrInputValues)

        Return result
    End Function

    Public Function mInsertUpdateInventoryDelivery(ByVal id As Integer, _
     ByVal _date As DateTime, _
     ByVal delivery_no As String, _
     ByVal menu_id As Integer, _
     ByVal name As String, _
     ByVal cost As Decimal, _
     ByVal quantity As Decimal) As String

        Dim result As String
        Dim arrInputParameters(6) As SqlParameter
        Dim arrInputValues(6) As String

        arrInputParameters(0) = New SqlParameter("id", SqlDbType.VarChar)
        arrInputParameters(1) = New SqlParameter("date", SqlDbType.VarChar)
        arrInputParameters(2) = New SqlParameter("delivery_no", SqlDbType.VarChar)
        arrInputParameters(3) = New SqlParameter("menu_id", SqlDbType.VarChar)
        arrInputParameters(4) = New SqlParameter("name", SqlDbType.VarChar)
        arrInputParameters(5) = New SqlParameter("cost", SqlDbType.VarChar)
        arrInputParameters(6) = New SqlParameter("quantity", SqlDbType.VarChar)

        arrInputValues(0) = id
        arrInputValues(1) = _date
        arrInputValues(2) = delivery_no
        arrInputValues(3) = menu_id
        arrInputValues(4) = name
        arrInputValues(5) = cost
        arrInputValues(6) = quantity

        If id > 0 Then
            Dim dt As DataTable = Audit.mSetOldValues(id, "qResto_InventoryDelivery")
            AuditCodes.dtOldValues = dt
        End If

        result = dbset.mExecProcReturnValue("qResto_spInsertUpdateInventoryDelivery", arrInputParameters, arrInputValues)
        If id > 0 Then
            Dim dt As DataTable = Audit.mSetOldValues(id, "qResto_InventoryDelivery")
            Audit.UpdateAudit("qResto_InventoryDelivery", id, mGlobalVariables.mUserID, dt)
        Else
            Audit.InsertDeleteAudit("INSERT", "qResto_InventoryDelivery", result, mGlobalVariables.mUserID)
        End If

        Return result
    End Function
    Public Function mDeleteInventoryDelivery(ByVal id As Integer) As String
        Dim result As String

        Dim arrInputParameters(0) As SqlParameter
        Dim arrInputValues(0) As String

        arrInputParameters(0) = New SqlParameter("id", SqlDbType.VarChar)
        arrInputValues(0) = id

        result = dbset.mExecProcStr("qResto_spDeleteInventoryDelivery", arrInputParameters, arrInputValues)
        Audit.InsertDeleteAudit("DELETE", "qResto_InventoryDelivery", id, mGlobalVariables.mUserID)
        Return result
    End Function
End Class