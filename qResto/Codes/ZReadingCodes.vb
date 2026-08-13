Imports System.Data.SqlClient
Imports GlobalVariables
Imports CommonFunction
Imports DBSettings

Public Class ZReadingCodes
    Dim com_func As New mCommonFunction
    Dim dbset As New mDBSettings
    Dim audit As New AuditCodes
    Public Function mInsertZReading(ByVal cutoff_date As DateTime) As String

        Dim result As String
        Dim arrInputParameters(1) As SqlParameter
        Dim arrInputValues(1) As String

        arrInputParameters(0) = New SqlParameter("cutoff_date", SqlDbType.VarChar)
        arrInputParameters(1) = New SqlParameter("user_name", SqlDbType.VarChar)

        arrInputValues(0) = cutoff_date
        arrInputValues(1) = mGlobalVariables.mUserName

        result = dbset.mExecProcReturnValue("qResto_spInsertZReading", arrInputParameters, arrInputValues)

        Return result
    End Function
    Public Function mInsertZReadingWithoutSales(ByVal cutoff_date As DateTime) As String

        Dim result As String
        Dim arrInputParameters(1) As SqlParameter
        Dim arrInputValues(1) As String

        arrInputParameters(0) = New SqlParameter("cutoff_date", SqlDbType.VarChar)
        arrInputParameters(1) = New SqlParameter("user_name", SqlDbType.VarChar)

        arrInputValues(0) = cutoff_date
        arrInputValues(1) = mGlobalVariables.mUserName

        result = dbset.mExecProcReturnValue("qResto_spInsertZReadingWithoutSales", arrInputParameters, arrInputValues)

        Return result
    End Function
    Public Function mInsertReprint(ByVal _date As Date) As String

        Dim dtList As String
        Dim arrInputParameters(0) As SqlParameter
        Dim arrInputValues(0) As String

        arrInputParameters(0) = New SqlParameter("date", SqlDbType.VarChar)

        arrInputValues(0) = _date

        dtList = dbset.mExecProcReturnValue("qResto_spInsertReprintZ", arrInputParameters, arrInputValues)
        Return dtList
    End Function
    Public Function mGetUserWithTrasaction() As DataTable
        Dim result As DataTable

        result = dbset.mExecProcDt("qResto_spGetUserWithTransaction")
        Return result
    End Function
    Public Function mGetZReadingCutoffDateByID(ByVal id As Integer) As DataTable
        Dim dt As DataTable
        Dim arrInputParameters(0) As SqlParameter
        Dim arrInputValues(0) As String

        arrInputParameters(0) = New SqlParameter("id", SqlDbType.VarChar)

        arrInputValues(0) = id
        dt = dbset.mExecProcDt("qResto_spGetZReadingCutoffDateByID", arrInputParameters, arrInputValues)
        Return dt
    End Function
    Public Function mGetZReadingCutoffDateByDate(ByVal start_date As DateTime, ByVal end_date As DateTime) As DataTable
        Dim dt As DataTable
        Dim arrInputParameters(1) As SqlParameter
        Dim arrInputValues(1) As String

        arrInputParameters(0) = New SqlParameter("start_date", SqlDbType.VarChar)
        arrInputParameters(1) = New SqlParameter("end_date", SqlDbType.VarChar)

        arrInputValues(0) = start_date
        arrInputValues(1) = end_date
        dt = dbset.mExecProcDt("qResto_spGetZReadingCutoffDateByDate", arrInputParameters, arrInputValues)
        Return dt
    End Function
    Public Function mCheckDateIfWithSales(ByVal _date As Date) As String

        Dim dtList As String
        Dim arrInputParameters(0) As SqlParameter
        Dim arrInputValues(0) As String

        arrInputParameters(0) = New SqlParameter("cutoff_date", SqlDbType.VarChar)

        arrInputValues(0) = _date

        dtList = dbset.mExecProcReturnValue("qResto_spCheckIfWithSales", arrInputParameters, arrInputValues)
        Return dtList
    End Function
End Class
