Imports System.Data.SqlClient
Imports CommonFunction
Imports GlobalVariables
Imports DBSettings

Public Class SpecialDiscountCodes
	Dim com_func As New mCommonFunction
	Dim dbset As New mDBSettings
	Dim Audit As New AuditCodes

	Public Function mSelectSpecialDiscount(Byval name as String) As DataTable
		Dim result As DataTable = Nothing
		Dim arrInputParameters(0) As SqlParameter
		Dim arrInputValues(0) As String

		arrInputParameters(0) = New SqlParameter("name", SqlDbType.VarChar)
		arrInputValues(0) = name

		
        result = dbset.mExecProcDt("qResto_spSelectSpecialDiscount", arrInputParameters, arrInputValues)

        Return result
    End Function

    Public Function mInsertUpdateSpecialDiscount(ByVal id As Integer, _
     ByVal name As String, _
     ByVal discount_code As String) As String

        Dim result As String
        Dim arrInputParameters(2) As SqlParameter
        Dim arrInputValues(2) As String

        arrInputParameters(0) = New SqlParameter("id", SqlDbType.VarChar)
        arrInputParameters(1) = New SqlParameter("name", SqlDbType.VarChar)
        arrInputParameters(2) = New SqlParameter("discount_code", SqlDbType.VarChar)

        arrInputValues(0) = id
        arrInputValues(1) = name
        arrInputValues(2) = discount_code

        If id > 0 Then
            Dim dt As DataTable = Audit.mSetOldValues(id, "qResto_SpecialDiscount")
            AuditCodes.dtOldValues = dt
        End If

        result = dbset.mExecProcReturnValue("qResto_spInsertUpdateSpecialDiscount", arrInputParameters, arrInputValues)
        If id > 0 Then
            Dim dt As DataTable = Audit.mSetOldValues(id, "qResto_SpecialDiscount")
            Audit.UpdateAudit("qResto_SpecialDiscount", id, mGlobalVariables.mUserID, dt)
        Else
            Audit.InsertDeleteAudit("INSERT", "qResto_SpecialDiscount", result, mGlobalVariables.mUserID)
        End If

        Return result
    End Function
    Public Function mDeleteSpecialDiscount(ByVal id As Integer) As String
        Dim result As String

        Dim arrInputParameters(0) As SqlParameter
        Dim arrInputValues(0) As String

        arrInputParameters(0) = New SqlParameter("id", SqlDbType.VarChar)
        arrInputValues(0) = id

        result = dbset.mExecProcStr("qResto_spDeleteSpecialDiscount", arrInputParameters, arrInputValues)
        Audit.InsertDeleteAudit("DELETE", "qResto_SpecialDiscount", id, mGlobalVariables.mUserID)
        Return result
    End Function
End Class