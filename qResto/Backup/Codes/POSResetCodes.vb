Imports System.Data.SqlClient
Imports CommonFunction
Imports DBSettings
Imports GlobalVariables
Public Class POSResetCodes
    Dim com_func As New mCommonFunction
    Dim dbset As New mDBSettings
    Dim audit As New AuditCodes
    Dim rules_tables As New TablesCodes
    Public Function mInsertPOSReset() As String
        Dim result As String = ""
        result = dbset.mExecProcReturnValue("qResto_spResetOR")
        audit.InsertDeleteAudit("INSERT", "qResto_POSReset", result, mGlobalVariables.mUserID)
        Return result
    End Function
End Class
