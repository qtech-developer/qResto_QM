Imports System.Data.SqlClient
Imports CommonFunction
Imports GlobalVariables
Imports DBSettings

Public Class MenuIngredientsCodes
	Dim com_func As New mCommonFunction
	Dim dbset As New mDBSettings
	Dim Audit As New AuditCodes
    Public Function mSelectMenuInventory(ByVal name As String) As DataTable
        Dim result As DataTable = Nothing
        Dim arrInputParameters(0) As SqlParameter
        Dim arrInputValues(0) As String

        arrInputParameters(0) = New SqlParameter("name", SqlDbType.VarChar)
        arrInputValues(0) = name


        result = dbset.mExecProcDt("qResto_spSelectMenuInventory", arrInputParameters, arrInputValues)

        Return result
    End Function
    Public Function mSelectMenuIngredients(ByVal name As String, ByVal menu_id As Integer) As DataTable
        Dim result As DataTable = Nothing
        Dim arrInputParameters(1) As SqlParameter
        Dim arrInputValues(1) As String

        arrInputParameters(0) = New SqlParameter("name", SqlDbType.VarChar)
        arrInputParameters(1) = New SqlParameter("menu_id", SqlDbType.VarChar)
        arrInputValues(0) = name
        arrInputValues(1) = menu_id


        result = dbset.mExecProcDt("qResto_spSelectMenuIngredients", arrInputParameters, arrInputValues)

        Return result
    End Function

	Public Function mInsertUpdateMenuIngredients(Byval id As Integer, _
		Byval menu_id As Integer, _
		Byval inventory_item_id As Integer, _
		Byval qty As DECIMAL, _
		Byval cost As DECIMAL) As String

		Dim result As String
		Dim arrInputParameters(4) As SqlParameter
		Dim arrInputValues(4) As String
		
		arrInputParameters(0) = New SqlParameter("id", SqlDbType.VarChar) 
		arrInputParameters(1) = New SqlParameter("menu_id", SqlDbType.VarChar) 
		arrInputParameters(2) = New SqlParameter("inventory_item_id", SqlDbType.VarChar) 
		arrInputParameters(3) = New SqlParameter("qty", SqlDbType.VarChar) 
		arrInputParameters(4) = New SqlParameter("cost", SqlDbType.VarChar) 
		
		arrInputValues(0) = id
		arrInputValues(1) = menu_id
		arrInputValues(2) = inventory_item_id
		arrInputValues(3) = qty
		arrInputValues(4) = cost
		
		If id > 0 Then
			Dim dt As DataTable = Audit.mSetOldValues(id, "qResto_MenuIngredients")
			AuditCodes.dtOldValues = dt
		End If

		result = dbset.mExecProcReturnValue("qResto_spInsertUpdateMenuIngredients", arrInputParameters, arrInputValues)
		If id > 0 Then
			 Dim dt As DataTable = Audit.mSetOldValues(id, "qResto_MenuIngredients")
			Audit.UpdateAudit("qResto_MenuIngredients", id, mGlobalVariables.mUserID, dt)
		Else
			 Audit.InsertDeleteAudit("INSERT", "qResto_MenuIngredients", result, mGlobalVariables.mUserID)
		End If

		Return result
	End Function
	Public Function mDeleteMenuIngredients(ByVal id As Integer) As String
		Dim result As String

		Dim arrInputParameters(0) As SqlParameter
		Dim arrInputValues(0) As String

		arrInputParameters(0) = New SqlParameter("id", SqlDbType.VarChar)
		arrInputValues(0) = id

		result = dbset.mExecProcStr("qResto_spDeleteMenuIngredients", arrInputParameters, arrInputValues)
		Audit.InsertDeleteAudit("DELETE", "qResto_MenuIngredients", id, mGlobalVariables.mUserID)
		Return result
	End Function
End Class