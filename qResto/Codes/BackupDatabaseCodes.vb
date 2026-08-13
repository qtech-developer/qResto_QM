Imports System.Data.SqlClient
Imports CommonFunction
Imports GlobalVariables
Imports DBSettings
Public Class BackupDatabaseCodes
    Dim com_func As New mCommonFunction
    Dim dbset As New mDBSettings
    Dim Audit As New AuditCodes
    Public Function mBackupDatabase(ByVal path As String) As String

        Dim result As String
        Dim arrInputParameters(1) As SqlParameter
        Dim arrInputValues(1) As String

        Dim getdate As String = ((CStr(Date.Now).Replace("/", "")).Replace(" ", "")).Replace(":", "")

        arrInputParameters(0) = New SqlParameter("path", SqlDbType.VarChar)
        arrInputParameters(1) = New SqlParameter("path_log", SqlDbType.VarChar)

        arrInputValues(0) = path & "/qResto_db" & getdate & ".bak"
        arrInputValues(1) = path & "/qRestoLog_db" & getdate & ".bak"

        result = dbset.mExecProcStr("qResto_spDatabaseBackUp", arrInputParameters, arrInputValues)
        Audit.InsertDeleteAudit("INSERT", "Backup", path, mGlobalVariables.mUserID)
        Return result
    End Function
End Class
