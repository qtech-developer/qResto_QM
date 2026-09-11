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

    Public Function mInsertUpdateUser(ByVal id As Integer,
     ByVal firstname As String,
     ByVal middlename As String,
     ByVal lastname As String,
     ByVal username As String,
     ByVal password As String,
     ByVal override As Boolean,
     ByVal cashier As Boolean,
     ByVal override_code As String) As String

        Dim result As String
        Dim arrInputParameters(8) As SqlParameter
        Dim arrInputValues(8) As String

        arrInputParameters(0) = New SqlParameter("id", SqlDbType.VarChar)
        arrInputParameters(1) = New SqlParameter("firstname", SqlDbType.VarChar)
        arrInputParameters(2) = New SqlParameter("middlename", SqlDbType.VarChar)
        arrInputParameters(3) = New SqlParameter("lastname", SqlDbType.VarChar)
        arrInputParameters(4) = New SqlParameter("username", SqlDbType.VarChar)
        arrInputParameters(5) = New SqlParameter("password", SqlDbType.VarChar)
        arrInputParameters(6) = New SqlParameter("override", SqlDbType.VarChar)
        arrInputParameters(7) = New SqlParameter("cashier", SqlDbType.VarChar)
        arrInputParameters(8) = New SqlParameter("override_code", SqlDbType.VarChar)

        arrInputValues(0) = id
        arrInputValues(1) = firstname
        arrInputValues(2) = middlename
        arrInputValues(3) = lastname
        arrInputValues(4) = username
        arrInputValues(5) = com_func.getSHA1Hash(password)
        arrInputValues(6) = override
        arrInputValues(7) = cashier
        arrInputValues(8) = override_code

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
    Public Function mInsertUpdateUserManagement(ByVal id As Integer,
  ByVal firstname As String,
  ByVal middlename As String,
  ByVal lastname As String,
  ByVal override As Boolean,
  ByVal cashier As Boolean,
  ByVal override_code As String) As String

        Dim result As String
        Dim arrInputParameters(6) As SqlParameter
        Dim arrInputValues(6) As String

        arrInputParameters(0) = New SqlParameter("id", SqlDbType.VarChar)
        arrInputParameters(1) = New SqlParameter("firstname", SqlDbType.VarChar)
        arrInputParameters(2) = New SqlParameter("middlename", SqlDbType.VarChar)
        arrInputParameters(3) = New SqlParameter("lastname", SqlDbType.VarChar)
        arrInputParameters(4) = New SqlParameter("override", SqlDbType.VarChar)
        arrInputParameters(5) = New SqlParameter("cashier", SqlDbType.VarChar)
        arrInputParameters(6) = New SqlParameter("override_code", SqlDbType.VarChar)


        arrInputValues(0) = id
        arrInputValues(1) = firstname
        arrInputValues(2) = middlename
        arrInputValues(3) = lastname
        arrInputValues(4) = override
        arrInputValues(5) = cashier
        arrInputValues(6) = override_code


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

    Public Function mCheckOverrideCode(ByVal override_code As String, ByVal user_id As Integer) As Integer
        Dim result As String

        Dim arrInputParameters(1) As SqlParameter
        Dim arrInputValues(1) As String

        arrInputParameters(0) = New SqlParameter("current_user_id", SqlDbType.VarChar)
        arrInputValues(0) = user_id

        arrInputParameters(1) = New SqlParameter("override_code", SqlDbType.VarChar)
        arrInputValues(1) = override_code

        result = dbset.mExecProcScalarStr("qResto_spSelectUserOverrideCodeChecker", arrInputParameters, arrInputValues)

        If Not String.IsNullOrEmpty(result) Then
            Return Convert.ToInt32(result) ' Returns 1 if a match is found
        Else
            Return 0 ' Returns 0 if the query found nothing
        End If
    End Function

    Public Function mGetOverrideCode(ByVal user_id As Integer) As String
        Dim result As String

        Dim arrInputParameters(0) As SqlParameter
        Dim arrInputValues(0) As String

        arrInputParameters(0) = New SqlParameter("user_id", SqlDbType.VarChar)
        arrInputValues(0) = user_id

        result = dbset.mExecProcScalarStr("qResto_spGetUserOverrideCode", arrInputParameters, arrInputValues)

        If Not String.IsNullOrEmpty(result) Then
            Return result
        Else
            Return ""
        End If

    End Function
End Class