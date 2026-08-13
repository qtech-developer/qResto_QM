Imports System.Data.SqlClient
Imports CommonFunction
Imports DBSettings
Imports GlobalVariables
Public Class ReportCodes
    Dim com_func As New mCommonFunction
    Dim dbset As New mDBSettings
    Dim audit As New AuditCodes
    Public Function mSelectTerminal() As DataTable
        Dim result As DataTable = Nothing

        result = dbset.mExecProcDt("qResto_spSelectTerminal")

        Return result
    End Function
    Public Function mSelectYear() As DataTable
        Dim result As DataTable = Nothing

        result = dbset.mExecProcDt("qResto_spSelectYear")

        Return result
    End Function
    Public Function mInsertComparativeReport(ByVal year As Integer, ByVal prev_year As Integer) As String

        Dim result As String
        Dim arrInputParameters(1) As SqlParameter
        Dim arrInputValues(1) As String

        arrInputParameters(0) = New SqlParameter("year", SqlDbType.VarChar)
        arrInputParameters(1) = New SqlParameter("previous_year", SqlDbType.VarChar)

        arrInputValues(0) = year
        arrInputValues(1) = prev_year

        result = dbset.mExecProcStr("qResto_spInsertComparativeSales", arrInputParameters, arrInputValues)
        Return result
    End Function
    Public Function mGetComparativeReport() As DataTable

        Dim result As DataTable

        result = dbset.mExecProcDt("qResto_spReportComparativeSales")
        Return result
    End Function
    Public Function mUpdateComparativeReport(ByVal month As String, ByVal target As Decimal) As String

        Dim result As String
        Dim arrInputParameters(1) As SqlParameter
        Dim arrInputValues(1) As String

        arrInputParameters(0) = New SqlParameter("month", SqlDbType.VarChar)
        arrInputParameters(1) = New SqlParameter("target", SqlDbType.VarChar)

        arrInputValues(0) = month
        arrInputValues(1) = target

        result = dbset.mExecProcStr("qResto_spUpdateComparativeReport", arrInputParameters, arrInputValues)
        Return result
    End Function
    Public Function mGetAuditTable() As DataTable

        Dim result As DataTable

        result = dbset.mExecProcDt("qResto_spSelectAuditTable")
        Return result
    End Function
    Public Function mVerifyORIfExist(ByVal or_no As String) As String

        Dim result As String
        Dim arrInputParameters(0) As SqlParameter
        Dim arrInputValues(0) As String

        arrInputParameters(0) = New SqlParameter("or_no", SqlDbType.VarChar)

        arrInputValues(0) = or_no

        result = dbset.mExecProcReturnValue("qResto_spVerifyORIfExist", arrInputParameters, arrInputValues)
        Return result
    End Function
    Public Function mInsertReprintedOR(ByVal or_no As String) As String

        Dim result As String
        Dim arrInputParameters(2) As SqlParameter
        Dim arrInputValues(2) As String

        arrInputParameters(0) = New SqlParameter("or_no", SqlDbType.VarChar)
        arrInputParameters(1) = New SqlParameter("cutoff_date", SqlDbType.VarChar)
        arrInputParameters(2) = New SqlParameter("shift_id", SqlDbType.VarChar)

        arrInputValues(0) = or_no
        arrInputValues(1) = mGlobalVariables.mCutOffDate
        arrInputValues(2) = mGlobalVariables.mShiftID

        result = dbset.mExecProcReturnValue("qResto_spInsertReprintOR", arrInputParameters, arrInputValues)
        audit.InsertDeleteAudit("INSERT", "qResto_ReprintOR", result, mGlobalVariables.mUserID)
        Return result
    End Function
End Class
