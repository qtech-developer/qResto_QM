Imports System.Data.SqlClient
Imports CommonFunction
Imports DBSettings
Imports GlobalVariables

Public Class LoginCodes
    Dim com_func As New mCommonFunction
    Dim dbset As New mDBSettings
    Dim Audit As New AuditCodes
    Public Function mCheckLogin(ByVal username As String, ByVal password As String) As DataTable

        Dim dtList As DataTable = Nothing
        Dim arrInputParameters(1) As SqlParameter
        Dim arrInputValues(1) As String

        arrInputParameters(0) = New SqlParameter("username", SqlDbType.VarChar)
        arrInputParameters(1) = New SqlParameter("password", SqlDbType.VarChar)

        arrInputValues(0) = username
        arrInputValues(1) = com_func.getSHA1Hash(password)

        dtList = dbset.mExecProcDt("qResto_spCheckLogin", arrInputParameters, arrInputValues)
        Return dtList
    End Function
    Public Function mInsertLogin(ByVal user_id As String) As String

        Dim dtList As String
        Dim arrInputParameters(1) As SqlParameter
        Dim arrInputValues(1) As String

        arrInputParameters(0) = New SqlParameter("user_id", SqlDbType.VarChar)
        arrInputParameters(1) = New SqlParameter("cutoff_date", SqlDbType.VarChar)

        arrInputValues(0) = user_id
        arrInputValues(1) = mGlobalVariables.mCutOffDate

        dtList = dbset.mExecProcReturnValue("qResto_spInsertLogin", arrInputParameters, arrInputValues)
        Return dtList
    End Function
    Public Function mInsertInitialMoney(ByVal user_id As String, ByVal money As Decimal) As String

        Dim dtList As String
        Dim arrInputParameters(1) As SqlParameter
        Dim arrInputValues(1) As String

        arrInputParameters(0) = New SqlParameter("user_id", SqlDbType.VarChar)
        arrInputParameters(1) = New SqlParameter("initial_money", SqlDbType.VarChar)

        arrInputValues(0) = user_id
        arrInputValues(1) = money

        dtList = dbset.mExecProcStr("qResto_spInsertInitialMoney", arrInputParameters, arrInputValues)
        Return dtList
    End Function
    Public Function mGetShiftID(ByVal user_id As Integer) As String

        Dim dtList As String
        Dim arrInputParameters(0) As SqlParameter
        Dim arrInputValues(0) As String

        arrInputParameters(0) = New SqlParameter("user_id", SqlDbType.VarChar)

        arrInputValues(0) = user_id

        dtList = dbset.mExecProcReturnValue("qResto_spGetShiftID", arrInputParameters, arrInputValues)
        Return dtList
    End Function
    Public Function mGetOpenCutoff() As DataTable

        Dim dtList As DataTable


        dtList = dbset.mExecProcDt("qResto_spGetOpenCutoff")
        Return dtList
    End Function
    Public Function mInsertCutoff() As String
        Dim result As String = ""
        result = dbset.mExecProcReturnValue("qResto_spInsertCutoff")
        Audit.InsertDeleteAudit("INSERT", "qResto_Cutoff", result, mGlobalVariables.mUserID)

        Return result
    End Function
    Public Function mIsClosedCutoff() As String
        Dim result As String = ""
        result = dbset.mExecProcReturnValue("qResto_spGetClosedCutoff")
        'Audit.InsertDeleteAudit("INSERT", "qResto_Cutoff", result, mGlobalVariables.mUserID)

        Return result
    End Function
End Class
