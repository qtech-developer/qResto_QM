Imports System.Data.SqlClient
Imports CommonFunction
Imports GlobalVariables
Imports DBSettings

Public Class UserCodes
	Dim com_func As New mCommonFunction
	Dim dbset As New mDBSettings
    Dim Audit As New AuditCodes
    Public Function mLogout(ByVal shift_id As Integer) As String
        Dim ret_val As Integer
        Dim arrInputParameters(0) As SqlParameter
        Dim arrInputValues(0) As String

        arrInputParameters(0) = New SqlParameter("shift_id", SqlDbType.VarChar)

        arrInputValues(0) = shift_id

        ret_val = dbset.mExecProcStr("qResto_spLogout", arrInputParameters, arrInputValues)
        Return ret_val
    End Function
    Public Function mUpdateUserPassword(ByVal password As String, ByVal user_id As Integer) As String
        Dim ret_val As Integer
        Dim arrInputParameters(1) As SqlParameter
        Dim arrInputValues(1) As String

        arrInputParameters(0) = New SqlParameter("password", SqlDbType.VarChar)
        arrInputParameters(1) = New SqlParameter("user_id", SqlDbType.VarChar)

        arrInputValues(0) = com_func.getSHA1Hash(password)
        arrInputValues(1) = user_id

        ret_val = dbset.mExecProcStr("qResto_spUpdateUserPassword", arrInputParameters, arrInputValues)
        Return ret_val
    End Function
    Public Function mGetUpdateUserAccount(ByVal password As String, ByVal user_id As Integer) As String
        Dim ret_val As Integer
        Dim arrInputParameters(1) As SqlParameter
        Dim arrInputValues(1) As String

        arrInputParameters(0) = New SqlParameter("password", SqlDbType.VarChar)
        arrInputParameters(1) = New SqlParameter("user_id", SqlDbType.VarChar)

        arrInputValues(0) = com_func.getSHA1Hash(password)
        arrInputValues(1) = user_id

        ret_val = dbset.mExecProcReturnValue("qResto_spGetUserPassword", arrInputParameters, arrInputValues)
        Return ret_val
    End Function
    Public Function mGetUserAccount(ByVal user_id As String) As DataTable
        Dim dtList As DataTable = Nothing
        Dim arrInputParameters(0) As SqlParameter
        Dim arrInputValues(0) As String

        arrInputParameters(0) = New SqlParameter("user_id", SqlDbType.VarChar)

        arrInputValues(0) = user_id

        dtList = dbset.mExecProcDt("qResto_spGetUserAccount", arrInputParameters, arrInputValues)
        Return dtList
    End Function
    Public Function mGetUserPassword(ByVal password As String, ByVal user_id As Integer) As String
        Dim ret_val As Integer
        Dim arrInputParameters(1) As SqlParameter
        Dim arrInputValues(1) As String

        arrInputParameters(0) = New SqlParameter("password", SqlDbType.VarChar)
        arrInputParameters(1) = New SqlParameter("user_id", SqlDbType.VarChar)

        arrInputValues(0) = com_func.getSHA1Hash(password)
        arrInputValues(1) = user_id

        ret_val = dbset.mExecProcReturnValue("qResto_spGetUserPassword", arrInputParameters, arrInputValues)
        Return ret_val
    End Function
    Public Function mGetUsername(ByVal username As String) As String
        Dim ret_val As Integer
        Dim arrInputParameters(0) As SqlParameter
        Dim arrInputValues(0) As String

        arrInputParameters(0) = New SqlParameter("username", SqlDbType.VarChar)

        arrInputValues(0) = username

        ret_val = dbset.mExecProcReturnValue("qResto_spGetUsername", arrInputParameters, arrInputValues)
        Return ret_val
    End Function
    Public Function mUpdateUserAccess(ByVal id As Integer, ByVal is_used As Integer) As String
        Dim ret_val As String
        Dim arrInputParameters(1) As SqlParameter
        Dim arrInputValues(1) As String

        arrInputParameters(0) = New SqlParameter("id", SqlDbType.Int)
        arrInputParameters(1) = New SqlParameter("is_used", SqlDbType.Int)

        arrInputValues(0) = id
        arrInputValues(1) = is_used

        ret_val = dbset.mExecProcStr("qResto_spUpdateUserAccess", arrInputParameters, arrInputValues)
        Return ret_val
    End Function
    Public Function mGetUserAccessModule(ByVal user_id As String) As DataTable
        Dim dtList As DataTable = Nothing
        Dim arrInputParameters(0) As SqlParameter
        Dim arrInputValues(0) As String

        arrInputParameters(0) = New SqlParameter("user_id", SqlDbType.VarChar)

        arrInputValues(0) = user_id

        dtList = dbset.mExecProcDt("qResto_spGetUserAccessModule", arrInputParameters, arrInputValues)
        Return dtList
    End Function
    Public Function mSelectUser(ByVal name As String) As DataTable
        Dim result As DataTable = Nothing
        Dim arrInputParameters(0) As SqlParameter
        Dim arrInputValues(0) As String

        arrInputParameters(0) = New SqlParameter("name", SqlDbType.VarChar)
        arrInputValues(0) = name


        result = dbset.mExecProcDt("qResto_spSelectUser", arrInputParameters, arrInputValues)

        Return result
    End Function

    Public Function mInsertUpdateUser(ByVal id As Integer, _
     ByVal firstname As String, _
     ByVal middlename As String, _
     ByVal lastname As String, _
     ByVal username As String, _
     ByVal password As String, _
     ByVal override As Boolean, _
     ByVal cashier As Boolean) As String

        Dim result As String
        Dim arrInputParameters(7) As SqlParameter
        Dim arrInputValues(7) As String

        arrInputParameters(0) = New SqlParameter("id", SqlDbType.VarChar)
        arrInputParameters(1) = New SqlParameter("firstname", SqlDbType.VarChar)
        arrInputParameters(2) = New SqlParameter("middlename", SqlDbType.VarChar)
        arrInputParameters(3) = New SqlParameter("lastname", SqlDbType.VarChar)
        arrInputParameters(4) = New SqlParameter("username", SqlDbType.VarChar)
        arrInputParameters(5) = New SqlParameter("password", SqlDbType.VarChar)
        arrInputParameters(6) = New SqlParameter("override", SqlDbType.VarChar)
        arrInputParameters(7) = New SqlParameter("cashier", SqlDbType.VarChar)

        arrInputValues(0) = id
        arrInputValues(1) = firstname
        arrInputValues(2) = middlename
        arrInputValues(3) = lastname
        arrInputValues(4) = username
        arrInputValues(5) = com_func.getSHA1Hash(password)
        arrInputValues(6) = override
        arrInputValues(7) = cashier

        If id > 0 Then
            Dim dt As DataTable = Audit.mSetOldValues(id, "qResto_User")
            AuditCodes.dtOldValues = dt
        End If

        result = dbset.mExecProcReturnValue("qResto_spInsertUpdateUser", arrInputParameters, arrInputValues)
        If id > 0 Then
            Dim dt As DataTable = Audit.mSetOldValues(id, "qResto_User")
            Audit.UpdateAudit("qResto_User", id, mGlobalVariables.mUserID, dt)
        Else
            Audit.InsertDeleteAudit("INSERT", "qResto_User", result, mGlobalVariables.mUserID)
        End If

        Return result
    End Function
    Public Function mInsertUpdateUserManagement(ByVal id As Integer, _
  ByVal firstname As String, _
  ByVal middlename As String, _
  ByVal lastname As String, _
  ByVal override As Boolean, _
  ByVal cashier As Boolean) As String

        Dim result As String
        Dim arrInputParameters(5) As SqlParameter
        Dim arrInputValues(5) As String

        arrInputParameters(0) = New SqlParameter("id", SqlDbType.VarChar)
        arrInputParameters(1) = New SqlParameter("firstname", SqlDbType.VarChar)
        arrInputParameters(2) = New SqlParameter("middlename", SqlDbType.VarChar)
        arrInputParameters(3) = New SqlParameter("lastname", SqlDbType.VarChar)
        arrInputParameters(4) = New SqlParameter("override", SqlDbType.VarChar)
        arrInputParameters(5) = New SqlParameter("cashier", SqlDbType.VarChar)


        arrInputValues(0) = id
        arrInputValues(1) = firstname
        arrInputValues(2) = middlename
        arrInputValues(3) = lastname
        arrInputValues(4) = override
        arrInputValues(5) = cashier


        If id > 0 Then
            Dim dt As DataTable = Audit.mSetOldValues(id, "qResto_User")
            AuditCodes.dtOldValues = dt
        End If

        result = dbset.mExecProcReturnValue("qResto_spInsertUpdateUserManagement", arrInputParameters, arrInputValues)
        If id > 0 Then
            Dim dt As DataTable = Audit.mSetOldValues(id, "qResto_User")
            Audit.UpdateAudit("qResto_User", id, mGlobalVariables.mUserID, dt)
        Else
            Audit.InsertDeleteAudit("INSERT", "qResto_User", result, mGlobalVariables.mUserID)
        End If

        Return result
    End Function
    Public Function mDeleteUser(ByVal id As Integer) As String
        Dim result As String

        Dim arrInputParameters(0) As SqlParameter
        Dim arrInputValues(0) As String

        arrInputParameters(0) = New SqlParameter("id", SqlDbType.VarChar)
        arrInputValues(0) = id

        result = dbset.mExecProcStr("qResto_spDeleteUser", arrInputParameters, arrInputValues)
        Audit.InsertDeleteAudit("DELETE", "qResto_User", id, mGlobalVariables.mUserID)
        Return result
    End Function
End Class