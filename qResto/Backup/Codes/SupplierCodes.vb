Imports System.Data.SqlClient
Imports CommonFunction
Imports GlobalVariables
Imports DBSettings

Public Class SupplierCodes
	Dim com_func As New mCommonFunction
	Dim dbset As New mDBSettings
	Dim Audit As New AuditCodes

	Public Function mSelectSupplier(Byval name as String) As DataTable
		Dim result As DataTable = Nothing
		Dim arrInputParameters(0) As SqlParameter
		Dim arrInputValues(0) As String

		arrInputParameters(0) = New SqlParameter("name", SqlDbType.VarChar)
		arrInputValues(0) = name

		
		result = dbset.mExecProcDt("qResto_spSelectSupplier", arrInputParameters, arrInputValues)

		Return result
	End Function

	Public Function mInsertUpdateSupplier(Byval id As Integer, _
		Byval company_name As String, _
		Byval name As String, _
		Byval address As String, _
		Byval phone As String, _
		Byval email As String) As String

		Dim result As String
		Dim arrInputParameters(5) As SqlParameter
		Dim arrInputValues(5) As String
		
		arrInputParameters(0) = New SqlParameter("id", SqlDbType.VarChar) 
		arrInputParameters(1) = New SqlParameter("company_name", SqlDbType.VarChar) 
		arrInputParameters(2) = New SqlParameter("name", SqlDbType.VarChar) 
		arrInputParameters(3) = New SqlParameter("address", SqlDbType.VarChar) 
		arrInputParameters(4) = New SqlParameter("phone", SqlDbType.VarChar) 
		arrInputParameters(5) = New SqlParameter("email", SqlDbType.VarChar) 
		
		arrInputValues(0) = id
		arrInputValues(1) = company_name
		arrInputValues(2) = name
		arrInputValues(3) = address
		arrInputValues(4) = phone
		arrInputValues(5) = email
		
		If id > 0 Then
			Dim dt As DataTable = Audit.mSetOldValues(id, "qResto_Supplier")
			AuditCodes.dtOldValues = dt
		End If

		result = dbset.mExecProcReturnValue("qResto_spInsertUpdateSupplier", arrInputParameters, arrInputValues)
		If id > 0 Then
			 Dim dt As DataTable = Audit.mSetOldValues(id, "qResto_Supplier")
			Audit.UpdateAudit("qResto_Supplier", id, mGlobalVariables.mUserID, dt)
		Else
			 Audit.InsertDeleteAudit("INSERT", "qResto_Supplier", result, mGlobalVariables.mUserID)
		End If

		Return result
	End Function
	Public Function mDeleteSupplier(ByVal id As Integer) As String
		Dim result As String

		Dim arrInputParameters(0) As SqlParameter
		Dim arrInputValues(0) As String

		arrInputParameters(0) = New SqlParameter("id", SqlDbType.VarChar)
		arrInputValues(0) = id

		result = dbset.mExecProcStr("qResto_spDeleteSupplier", arrInputParameters, arrInputValues)
		Audit.InsertDeleteAudit("DELETE", "qResto_Supplier", id, mGlobalVariables.mUserID)
		Return result
	End Function
End Class