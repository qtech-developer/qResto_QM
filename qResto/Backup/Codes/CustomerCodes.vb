Imports System.Data.SqlClient
Imports CommonFunction
Imports GlobalVariables
Imports DBSettings

Public Class CustomerCodes
	Dim com_func As New mCommonFunction
	Dim dbset As New mDBSettings
	Dim Audit As New AuditCodes

	Public Function mSelectCustomer(Byval name as String) As DataTable
		Dim result As DataTable = Nothing
		Dim arrInputParameters(0) As SqlParameter
		Dim arrInputValues(0) As String

		arrInputParameters(0) = New SqlParameter("name", SqlDbType.VarChar)
		arrInputValues(0) = name

		
		result = dbset.mExecProcDt("qResto_spSelectCustomer", arrInputParameters, arrInputValues)

		Return result
	End Function

	Public Function mInsertUpdateCustomer(Byval id As Integer, _
		Byval name As String, _
		Byval address As String, _
		Byval sc_pwd_id As String, _
		Byval tin_id As String, _
		Byval business_style As String, _
		Byval is_zero_rated As Boolean, _
		Byval zero_rated_id As String, _
		Byval type_id As Integer) As String

		Dim result As String
		Dim arrInputParameters(8) As SqlParameter
		Dim arrInputValues(8) As String
		
		arrInputParameters(0) = New SqlParameter("id", SqlDbType.VarChar) 
		arrInputParameters(1) = New SqlParameter("name", SqlDbType.VarChar) 
		arrInputParameters(2) = New SqlParameter("address", SqlDbType.VarChar) 
		arrInputParameters(3) = New SqlParameter("sc_pwd_id", SqlDbType.VarChar) 
		arrInputParameters(4) = New SqlParameter("tin_id", SqlDbType.VarChar) 
		arrInputParameters(5) = New SqlParameter("business_style", SqlDbType.VarChar) 
		arrInputParameters(6) = New SqlParameter("is_zero_rated", SqlDbType.VarChar) 
		arrInputParameters(7) = New SqlParameter("zero_rated_id", SqlDbType.VarChar) 
		arrInputParameters(8) = New SqlParameter("type_id", SqlDbType.VarChar) 
		
		arrInputValues(0) = id
		arrInputValues(1) = name
		arrInputValues(2) = address
		arrInputValues(3) = sc_pwd_id
		arrInputValues(4) = tin_id
		arrInputValues(5) = business_style
		arrInputValues(6) = is_zero_rated
		arrInputValues(7) = zero_rated_id
		arrInputValues(8) = type_id
		
		If id > 0 Then
			Dim dt As DataTable = Audit.mSetOldValues(id, "qResto_Customer")
			AuditCodes.dtOldValues = dt
		End If

		result = dbset.mExecProcReturnValue("qResto_spInsertUpdateCustomer", arrInputParameters, arrInputValues)
		If id > 0 Then
			 Dim dt As DataTable = Audit.mSetOldValues(id, "qResto_Customer")
			Audit.UpdateAudit("qResto_Customer", id, mGlobalVariables.mUserID, dt)
		Else
			 Audit.InsertDeleteAudit("INSERT", "qResto_Customer", result, mGlobalVariables.mUserID)
		End If

		Return result
	End Function
	Public Function mDeleteCustomer(ByVal id As Integer) As String
		Dim result As String

		Dim arrInputParameters(0) As SqlParameter
		Dim arrInputValues(0) As String

		arrInputParameters(0) = New SqlParameter("id", SqlDbType.VarChar)
		arrInputValues(0) = id

		result = dbset.mExecProcStr("qResto_spDeleteCustomer", arrInputParameters, arrInputValues)
		Audit.InsertDeleteAudit("DELETE", "qResto_Customer", id, mGlobalVariables.mUserID)
		Return result
	End Function
End Class