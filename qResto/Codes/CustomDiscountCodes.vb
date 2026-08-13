Imports System.Data.SqlClient
Imports CommonFunction
Imports GlobalVariables
Imports DBSettings

Public Class CustomDiscountCodes
	Dim com_func As New mCommonFunction
	Dim dbset As New mDBSettings
	Dim Audit As New AuditCodes

	Public Function mSelectCustomDiscount(Byval name as String) As DataTable
		Dim result As DataTable = Nothing
		Dim arrInputParameters(0) As SqlParameter
		Dim arrInputValues(0) As String

		arrInputParameters(0) = New SqlParameter("name", SqlDbType.VarChar)
		arrInputValues(0) = name

		
        result = dbset.mExecProcDt("qResto_spSelectCustomDiscount", arrInputParameters, arrInputValues)

        Return result
    End Function

    Public Function mInsertUpdateCustomDiscount(ByVal id As Integer, _
     ByVal control_no As String, _
     ByVal firstname As String, _
     ByVal middlename As String, _
     ByVal lastname As String, _
     ByVal is_percent As Boolean, _
     ByVal amount As Decimal) As String

        Dim result As String
        Dim arrInputParameters(6) As SqlParameter
        Dim arrInputValues(6) As String

        arrInputParameters(0) = New SqlParameter("id", SqlDbType.VarChar)
        arrInputParameters(1) = New SqlParameter("control_no", SqlDbType.VarChar)
        arrInputParameters(2) = New SqlParameter("firstname", SqlDbType.VarChar)
        arrInputParameters(3) = New SqlParameter("middlename", SqlDbType.VarChar)
        arrInputParameters(4) = New SqlParameter("lastname", SqlDbType.VarChar)
        arrInputParameters(5) = New SqlParameter("is_percent", SqlDbType.VarChar)
        arrInputParameters(6) = New SqlParameter("amount", SqlDbType.VarChar)

        arrInputValues(0) = id
        arrInputValues(1) = control_no
        arrInputValues(2) = firstname
        arrInputValues(3) = middlename
        arrInputValues(4) = lastname
        arrInputValues(5) = is_percent
        arrInputValues(6) = amount

        If id > 0 Then
            Dim dt As DataTable = Audit.mSetOldValues(id, "qResto_CustomDiscount")
            AuditCodes.dtOldValues = dt
        End If

        result = dbset.mExecProcReturnValue("qResto_spInsertUpdateCustomDiscount", arrInputParameters, arrInputValues)
        If id > 0 Then
            Dim dt As DataTable = Audit.mSetOldValues(id, "qResto_CustomDiscount")
            Audit.UpdateAudit("qResto_CustomDiscount", id, mGlobalVariables.mUserID, dt)
        Else
            Audit.InsertDeleteAudit("INSERT", "qResto_CustomDiscount", result, mGlobalVariables.mUserID)
        End If

        Return result
    End Function
    Public Function mDeleteCustomDiscount(ByVal id As Integer) As String
        Dim result As String

        Dim arrInputParameters(0) As SqlParameter
        Dim arrInputValues(0) As String

        arrInputParameters(0) = New SqlParameter("id", SqlDbType.VarChar)
        arrInputValues(0) = id

        result = dbset.mExecProcStr("qResto_spDeleteCustomDiscount", arrInputParameters, arrInputValues)
        Audit.InsertDeleteAudit("DELETE", "qResto_CustomDiscount", id, mGlobalVariables.mUserID)
        Return result
    End Function
End Class