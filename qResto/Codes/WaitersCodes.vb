Imports System.Data.SqlClient
Imports CommonFunction
Imports GlobalVariables
Imports DBSettings

Public Class WaitersCodes
	Dim com_func As New mCommonFunction
	Dim dbset As New mDBSettings
	Dim Audit As New AuditCodes

	Public Function mSelectWaiters(Byval name as String) As DataTable
		Dim result As DataTable = Nothing
		Dim arrInputParameters(0) As SqlParameter
		Dim arrInputValues(0) As String

		arrInputParameters(0) = New SqlParameter("name", SqlDbType.VarChar)
		arrInputValues(0) = name

		
		result = dbset.mExecProcDt("qResto_spSelectWaiters", arrInputParameters, arrInputValues)

		Return result
	End Function

	Public Function mInsertUpdateWaiters(Byval id As Integer, _
		Byval name As String, _
		Byval code As String, _
		Byval supervisor As Boolean) As String

		Dim result As String
		Dim arrInputParameters(3) As SqlParameter
		Dim arrInputValues(3) As String
		
		arrInputParameters(0) = New SqlParameter("id", SqlDbType.VarChar) 
		arrInputParameters(1) = New SqlParameter("name", SqlDbType.VarChar) 
		arrInputParameters(2) = New SqlParameter("code", SqlDbType.VarChar) 
		arrInputParameters(3) = New SqlParameter("supervisor", SqlDbType.VarChar) 
		
		arrInputValues(0) = id
		arrInputValues(1) = name
        arrInputValues(2) = code
		arrInputValues(3) = supervisor
		
		If id > 0 Then
			Dim dt As DataTable = Audit.mSetOldValues(id, "qResto_Waiters")
			AuditCodes.dtOldValues = dt
		End If

		result = dbset.mExecProcReturnValue("qResto_spInsertUpdateWaiters", arrInputParameters, arrInputValues)
		If id > 0 Then
			 Dim dt As DataTable = Audit.mSetOldValues(id, "qResto_Waiters")
			Audit.UpdateAudit("qResto_Waiters", id, mGlobalVariables.mUserID, dt)
		Else
			 Audit.InsertDeleteAudit("INSERT", "qResto_Waiters", result, mGlobalVariables.mUserID)
		End If

		Return result
	End Function
	Public Function mDeleteWaiters(ByVal id As Integer) As String
		Dim result As String

		Dim arrInputParameters(0) As SqlParameter
		Dim arrInputValues(0) As String

		arrInputParameters(0) = New SqlParameter("id", SqlDbType.VarChar)
		arrInputValues(0) = id

		result = dbset.mExecProcStr("qResto_spDeleteWaiters", arrInputParameters, arrInputValues)
		Audit.InsertDeleteAudit("DELETE", "qResto_Waiters", id, mGlobalVariables.mUserID)
		Return result
    End Function
    Public Function mExistWaitersCode(ByVal id As Integer, ByVal code As String) As String
        Dim result As String = Nothing
        Dim arrInputParameters(1) As SqlParameter
        Dim arrInputValues(1) As String

        arrInputParameters(0) = New SqlParameter("id", SqlDbType.VarChar)
        arrInputParameters(1) = New SqlParameter("code", SqlDbType.VarChar)

        arrInputValues(0) = id
        arrInputValues(1) = code

        result = dbset.mExecProcReturnValue("qResto_spExistWaitersCode", arrInputParameters, arrInputValues)

        Return result
    End Function
    Public Function mCheckWaitersCode(ByVal code As String) As DataTable
        Dim result As DataTable = Nothing
        Dim arrInputParameters(0) As SqlParameter
        Dim arrInputValues(0) As String

        arrInputParameters(0) = New SqlParameter("code", SqlDbType.VarChar)

        arrInputValues(0) = code

        result = dbset.mExecProcDt("qResto_spCheckWaitersCode", arrInputParameters, arrInputValues)

        Return result
    End Function
End Class