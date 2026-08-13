Imports System.Data.SqlClient
Imports CommonFunction
Imports GlobalVariables
Imports DBSettings

Public Class TableCategoryCodes
	Dim com_func As New mCommonFunction
	Dim dbset As New mDBSettings
	Dim Audit As New AuditCodes

	Public Function mSelectTableCategory(Byval name as String) As DataTable
		Dim result As DataTable = Nothing
		Dim arrInputParameters(0) As SqlParameter
		Dim arrInputValues(0) As String

		arrInputParameters(0) = New SqlParameter("name", SqlDbType.VarChar)
		arrInputValues(0) = name

		
		result = dbset.mExecProcDt("qResto_spSelectTableCategory", arrInputParameters, arrInputValues)

		Return result
	End Function

	Public Function mInsertUpdateTableCategory(Byval id As Integer, _
		Byval name As String, _
		Byval description As String) As String

		Dim result As String
		Dim arrInputParameters(2) As SqlParameter
		Dim arrInputValues(2) As String
		
		arrInputParameters(0) = New SqlParameter("id", SqlDbType.VarChar) 
		arrInputParameters(1) = New SqlParameter("name", SqlDbType.VarChar) 
		arrInputParameters(2) = New SqlParameter("description", SqlDbType.VarChar) 
		
		arrInputValues(0) = id
		arrInputValues(1) = name
		arrInputValues(2) = description
		
		If id > 0 Then
			Dim dt As DataTable = Audit.mSetOldValues(id, "qResto_TableCategory")
			AuditCodes.dtOldValues = dt
		End If

		result = dbset.mExecProcReturnValue("qResto_spInsertUpdateTableCategory", arrInputParameters, arrInputValues)
		If id > 0 Then
			 Dim dt As DataTable = Audit.mSetOldValues(id, "qResto_TableCategory")
			Audit.UpdateAudit("qResto_TableCategory", id, mGlobalVariables.mUserID, dt)
		Else
			 Audit.InsertDeleteAudit("INSERT", "qResto_TableCategory", result, mGlobalVariables.mUserID)
		End If

		Return result
	End Function
	Public Function mDeleteTableCategory(ByVal id As Integer) As String
		Dim result As String

		Dim arrInputParameters(0) As SqlParameter
		Dim arrInputValues(0) As String

		arrInputParameters(0) = New SqlParameter("id", SqlDbType.VarChar)
		arrInputValues(0) = id

		result = dbset.mExecProcStr("qResto_spDeleteTableCategory", arrInputParameters, arrInputValues)
		Audit.InsertDeleteAudit("DELETE", "qResto_TableCategory", id, mGlobalVariables.mUserID)
		Return result
	End Function
End Class