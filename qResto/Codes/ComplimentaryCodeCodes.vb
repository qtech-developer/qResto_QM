Imports System.Data.SqlClient
Imports CommonFunction
Imports GlobalVariables
Imports DBSettings
Public Class ComplimentaryCodeCodes
    Dim com_func As New mCommonFunction
    Dim dbset As New mDBSettings
    Dim Audit As New AuditCodes

    Public Function mReportComplimentaryCode(ByVal start_date As DateTime, ByVal end_date As DateTime, ByVal cc_id As Integer) As DataTable
        Dim result As DataTable = Nothing
        Dim arrInputParameters(2) As SqlParameter
        Dim arrInputValues(2) As String

        arrInputParameters(0) = New SqlParameter("start_date", SqlDbType.VarChar)
        arrInputParameters(1) = New SqlParameter("end_date", SqlDbType.VarChar)
        arrInputParameters(2) = New SqlParameter("name", SqlDbType.VarChar)

        arrInputValues(0) = start_date
        arrInputValues(1) = end_date
        arrInputValues(2) = cc_id


        result = dbset.mExecProcDt("qResto_spReportComplimentaryCode", arrInputParameters, arrInputValues)

        Return result
    End Function
    Public Function mSelectComplimentaryCode(ByVal name As String) As DataTable
        Dim result As DataTable = Nothing
        Dim arrInputParameters(0) As SqlParameter
        Dim arrInputValues(0) As String

        arrInputParameters(0) = New SqlParameter("name", SqlDbType.VarChar)
        arrInputValues(0) = name


        result = dbset.mExecProcDt("qResto_spSelectComplimentaryCode", arrInputParameters, arrInputValues)

        Return result
    End Function


    Public Function mInsertUpdateComplimentaryCode(ByVal id As Integer,
        ByVal code As String,
        ByVal name As String,
        ByVal company As String,
        ByVal remarks As String, ByVal category_id As Integer) As String

        Dim result As String
        Dim arrInputParameters(5) As SqlParameter
        Dim arrInputValues(5) As String

        arrInputParameters(0) = New SqlParameter("id", SqlDbType.VarChar)
        arrInputParameters(1) = New SqlParameter("code", SqlDbType.VarChar)
        arrInputParameters(2) = New SqlParameter("name", SqlDbType.VarChar)
        arrInputParameters(3) = New SqlParameter("company", SqlDbType.VarChar)
        arrInputParameters(4) = New SqlParameter("remarks", SqlDbType.VarChar)
        arrInputParameters(5) = New SqlParameter("category_id", SqlDbType.VarChar)


        arrInputValues(0) = id
        arrInputValues(1) = code
        arrInputValues(2) = name
        arrInputValues(3) = company
        arrInputValues(4) = remarks
        arrInputValues(5) = category_id


        If id > 0 Then
            Dim dt As DataTable = Audit.mSetOldValues(id, "qResto_ComplimentaryCode")
            AuditCodes.dtOldValues = dt
        End If

        result = dbset.mExecProcReturnValue("qResto_spInsertUpdateComplimentaryCode", arrInputParameters, arrInputValues)
        If id > 0 Then
            Dim dt As DataTable = Audit.mSetOldValues(id, "qResto_ComplimentaryCode")
            Audit.UpdateAudit("qResto_ComplimentaryCode", id, mGlobalVariables.mUserID, dt)
        Else
            Audit.InsertDeleteAudit("INSERT", "qResto_ComplimentaryCode", result, mGlobalVariables.mUserID)
        End If

        Return result
    End Function
    Public Function mDeleteComplimentaryCode(ByVal id As Integer) As String
        Dim result As String

        Dim arrInputParameters(0) As SqlParameter
        Dim arrInputValues(0) As String

        arrInputParameters(0) = New SqlParameter("id", SqlDbType.VarChar)
        arrInputValues(0) = id

        result = dbset.mExecProcStr("qResto_spDeleteComplimentaryCode", arrInputParameters, arrInputValues)
        Audit.InsertDeleteAudit("DELETE", "qResto_ComplimentaryCode", id, mGlobalVariables.mUserID)
        Return result
    End Function
End Class