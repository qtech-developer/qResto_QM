Imports System.Data.SqlClient
Imports CommonFunction
Imports GlobalVariables
Imports DBSettings
Imports System.Drawing
Public Class CompanyProfileCodes
    Dim com_func As New mCommonFunction
    Dim dbset As New mDBSettings
    Dim Audit As New AuditCodes
    Public Function mGetCompanyName() As String
        Dim result As String = ""
        Dim dt As DataTable

        dt = dbset.mExecProcDt("qResto_spGetCompanyName")
        If dt.Rows.Count > 0 Then
            result = dt.Rows(0)(0)
        End If

        Return result
    End Function
    Public Function mSelectCompanyProfile(ByVal name As String) As DataTable
        Dim result As DataTable = Nothing
        Dim arrInputParameters(0) As SqlParameter
        Dim arrInputValues(0) As String

        arrInputParameters(0) = New SqlParameter("name", SqlDbType.VarChar)
        arrInputValues(0) = name


        result = dbset.mExecProcDt("qResto_spSelectCompanyProfile", arrInputParameters, arrInputValues)

        Return result
    End Function

    Public Function mInsertUpdateCompanyProfile(ByVal id As Integer, _
     ByVal name As String, _
     ByVal owner As String, _
     ByVal tin_no As String, _
     ByVal address As String, _
     ByVal contact As String, _
     ByVal print_on_locations As Boolean, _
     ByVal service_charge As Integer, _
     ByVal delivery_charge As Decimal, _
     ByVal delivery_is_percent As Boolean, _
     ByVal branch As String, _
     ByVal terminal_name As String, _
     ByVal image As Byte(), ByVal merchant_name As String) As String

        Dim result As String
        Dim arrInputParameters(12) As SqlParameter
        Dim arrInputValues(12) As String

        arrInputParameters(0) = New SqlParameter("id", SqlDbType.VarChar)
        arrInputParameters(1) = New SqlParameter("name", SqlDbType.VarChar)
        arrInputParameters(2) = New SqlParameter("owner", SqlDbType.VarChar)
        arrInputParameters(3) = New SqlParameter("tin_no", SqlDbType.VarChar)
        arrInputParameters(4) = New SqlParameter("address", SqlDbType.VarChar)
        arrInputParameters(5) = New SqlParameter("contact", SqlDbType.VarChar)
        arrInputParameters(6) = New SqlParameter("print_on_locations", SqlDbType.VarChar)
        arrInputParameters(7) = New SqlParameter("service_charge", SqlDbType.VarChar)
        arrInputParameters(8) = New SqlParameter("delivery_charge", SqlDbType.VarChar)
        arrInputParameters(9) = New SqlParameter("delivery_is_percent", SqlDbType.VarChar)
        arrInputParameters(10) = New SqlParameter("branch", SqlDbType.VarChar)
        arrInputParameters(11) = New SqlParameter("terminal_name", SqlDbType.VarChar)
        arrInputParameters(12) = New SqlParameter("merchant_name", SqlDbType.VarChar)

        arrInputValues(0) = id
        arrInputValues(1) = name
        arrInputValues(2) = owner
        arrInputValues(3) = tin_no
        arrInputValues(4) = address
        arrInputValues(5) = contact
        arrInputValues(6) = print_on_locations
        arrInputValues(7) = service_charge
        arrInputValues(8) = delivery_charge
        arrInputValues(9) = delivery_is_percent
        arrInputValues(10) = branch
        arrInputValues(11) = terminal_name
        arrInputValues(12) = merchant_name

        If id > 0 Then
            Dim dt As DataTable = Audit.mSetOldValues(id, "qResto_CompanyProfile")
            AuditCodes.dtOldValues = dt
        End If

        result = dbset.mExecProcImage("qResto_spInsertUpdateCompanyProfile", image, arrInputParameters, arrInputValues)
        If id > 0 Then
            Dim dt As DataTable = Audit.mSetOldValues(id, "qResto_CompanyProfile")
            Audit.UpdateAudit("qResto_CompanyProfile", id, mGlobalVariables.mUserID, dt)
        Else
            Audit.InsertDeleteAudit("INSERT", "qResto_CompanyProfile", result, mGlobalVariables.mUserID)
        End If

        Return result
    End Function
    Public Function mDeleteCompanyProfile(ByVal id As Integer) As String
        Dim result As String

        Dim arrInputParameters(0) As SqlParameter
        Dim arrInputValues(0) As String

        arrInputParameters(0) = New SqlParameter("id", SqlDbType.VarChar)
        arrInputValues(0) = id

        result = dbset.mExecProcStr("qResto_spDeleteCompanyProfile", arrInputParameters, arrInputValues)
        Audit.InsertDeleteAudit("DELETE", "qResto_CompanyProfile", id, mGlobalVariables.mUserID)
        Return result
    End Function
    Public Function mInsertUpdateCompanyLogo(ByVal id As Integer, ByVal image As Byte()) As String
        Dim result As String

        Dim arrInputParameters(0) As SqlParameter
        Dim arrInputValues(0) As String

        arrInputParameters(0) = New SqlParameter("id", SqlDbType.VarChar)
        arrInputValues(0) = id

        result = dbset.mExecProcImage("qResto_spInsertUpdateLogo", image, arrInputParameters, arrInputValues)
        Return result
    End Function
    Public Function mSelectCompanyLogo() As DataTable
        Dim result As DataTable = Nothing


        result = dbset.mExecProcDt("qResto_spSelectCompanyLogo")

        Return result
    End Function
End Class