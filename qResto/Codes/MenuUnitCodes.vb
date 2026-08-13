Imports System.Data.SqlClient
Imports CommonFunction
Imports GlobalVariables
Imports DBSettings

Public Class MenuUnitCodes
	Dim com_func As New mCommonFunction
	Dim dbset As New mDBSettings
	Dim Audit As New AuditCodes

	Public Function mSelectMenuUnit(Byval name as String) As DataTable
		Dim result As DataTable = Nothing
		Dim arrInputParameters(0) As SqlParameter
		Dim arrInputValues(0) As String

		arrInputParameters(0) = New SqlParameter("name", SqlDbType.VarChar)
		arrInputValues(0) = name

		
        result = dbset.mExecProcDt("qResto_spSelectMenuUnit", arrInputParameters, arrInputValues)

        Return result
    End Function

    Public Function mInsertUpdateMenuUnit(ByVal id As Integer, _
     ByVal name As String, _
     ByVal description As String) As String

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
            Dim dt As DataTable = Audit.mSetOldValues(id, "qResto_MenuUnit")
            AuditCodes.dtOldValues = dt
        End If

        result = dbset.mExecProcReturnValue("qResto_spInsertUpdateMenuUnit", arrInputParameters, arrInputValues)
        If id > 0 Then
            Dim dt As DataTable = Audit.mSetOldValues(id, "qResto_MenuUnit")
            Audit.UpdateAudit("qResto_MenuUnit", id, mGlobalVariables.mUserID, dt)
        Else
            Audit.InsertDeleteAudit("INSERT", "qResto_MenuUnit", result, mGlobalVariables.mUserID)
        End If

        Return result
    End Function
    Public Function mDeleteMenuUnit(ByVal id As Integer) As String
        Dim result As String

        Dim arrInputParameters(0) As SqlParameter
        Dim arrInputValues(0) As String

        arrInputParameters(0) = New SqlParameter("id", SqlDbType.VarChar)
        arrInputValues(0) = id

        result = dbset.mExecProcStr("qResto_spDeleteMenuUnit", arrInputParameters, arrInputValues)
        Audit.InsertDeleteAudit("DELETE", "qResto_MenuUnit", id, mGlobalVariables.mUserID)
        Return result
    End Function
End Class