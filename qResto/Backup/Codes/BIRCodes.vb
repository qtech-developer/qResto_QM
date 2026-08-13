Imports System.Data.SqlClient
Imports CommonFunction
Imports GlobalVariables
Imports DBSettings

Public Class BIRCodes
    Dim com_func As New mCommonFunction
    Dim dbset As New mDBSettings
    Dim Audit As New AuditCodes

    Public Function mSelectBIR(ByVal name As String) As DataTable
        Dim result As DataTable = Nothing
        Dim arrInputParameters(0) As SqlParameter
        Dim arrInputValues(0) As String

        arrInputParameters(0) = New SqlParameter("name", SqlDbType.VarChar)
        arrInputValues(0) = name


        result = dbset.mExecProcDt("qResto_spSelectBIR", arrInputParameters, arrInputValues)

        Return result
    End Function

    Public Function mInsertUpdateBIR(ByVal id As Integer, _
     ByVal is_vat_reg As Boolean, _
     ByVal or_prefix As Integer, _
     ByVal accreditation_no As String, _
     ByVal acc_date_issued As String, _
     ByVal acc_valid_until As String, _
     ByVal ptu_no As String, _
     ByVal ptu_date_issued As String, _
     ByVal ptu_valid_until As String, _
     ByVal released_date As String, _
     ByVal release_no As String, _
     ByVal SN As String, _
     ByVal min As String) As String

        Dim result As String
        Dim arrInputParameters(12) As SqlParameter
        Dim arrInputValues(12) As String

        arrInputParameters(0) = New SqlParameter("id", SqlDbType.VarChar)
        arrInputParameters(1) = New SqlParameter("is_vat_reg", SqlDbType.VarChar)
        arrInputParameters(2) = New SqlParameter("or_prefix", SqlDbType.VarChar)
        arrInputParameters(3) = New SqlParameter("accreditation_no", SqlDbType.VarChar)
        arrInputParameters(4) = New SqlParameter("acc_date_issued", SqlDbType.VarChar)
        arrInputParameters(5) = New SqlParameter("acc_valid_until", SqlDbType.VarChar)
        arrInputParameters(6) = New SqlParameter("ptu_no", SqlDbType.VarChar)
        arrInputParameters(7) = New SqlParameter("ptu_date_issued", SqlDbType.VarChar)
        arrInputParameters(8) = New SqlParameter("ptu_valid_until", SqlDbType.VarChar)
        arrInputParameters(9) = New SqlParameter("released_date", SqlDbType.VarChar)
        arrInputParameters(10) = New SqlParameter("release_no", SqlDbType.VarChar)
        arrInputParameters(11) = New SqlParameter("sn", SqlDbType.VarChar)
        arrInputParameters(12) = New SqlParameter("min", SqlDbType.VarChar)

        arrInputValues(0) = id
        arrInputValues(1) = is_vat_reg
        arrInputValues(2) = or_prefix
        arrInputValues(3) = accreditation_no
        arrInputValues(4) = acc_date_issued
        arrInputValues(5) = acc_valid_until
        arrInputValues(6) = ptu_no
        arrInputValues(7) = ptu_date_issued
        arrInputValues(8) = ptu_valid_until
        arrInputValues(9) = released_date
        arrInputValues(10) = release_no
        arrInputValues(11) = SN
        arrInputValues(12) = min

        If id > 0 Then
            Dim dt As DataTable = Audit.mSetOldValues(id, "qResto_BIR")
            AuditCodes.dtOldValues = dt
        End If

        result = dbset.mExecProcReturnValue("qResto_spInsertUpdateBIR", arrInputParameters, arrInputValues)
        If id > 0 Then
            Dim dt As DataTable = Audit.mSetOldValues(id, "qResto_BIR")
            Audit.UpdateAudit("qResto_BIR", id, mGlobalVariables.mUserID, dt)
        Else
            Audit.InsertDeleteAudit("INSERT", "qResto_BIR", result, mGlobalVariables.mUserID)
        End If

        Return result
    End Function
    Public Function mDeleteBIR(ByVal id As Integer) As String
        Dim result As String

        Dim arrInputParameters(0) As SqlParameter
        Dim arrInputValues(0) As String

        arrInputParameters(0) = New SqlParameter("id", SqlDbType.VarChar)
        arrInputValues(0) = id

        result = dbset.mExecProcStr("qResto_spDeleteBIR", arrInputParameters, arrInputValues)
        Audit.InsertDeleteAudit("DELETE", "qResto_BIR", id, mGlobalVariables.mUserID)
        Return result
    End Function
    Public Function mGetisVatReg() As String

        Dim result As String

        result = dbset.mExecProcReturnValue("qResto_spGetVatReg")

        Return result
    End Function
End Class