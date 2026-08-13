Imports System.Data.SqlClient
Imports CommonFunction
Imports GlobalVariables
Imports DBSettings
Public Class EJournalCodes
    Dim com_func As New mCommonFunction
    Dim dbset As New mDBSettings
    Dim Audit As New AuditCodes
    Public Function mGetEJUserLogins(ByVal _date As String) As DataTable

        Dim dtList As DataTable = Nothing
        Dim arrInputParameters(0) As SqlParameter
        Dim arrInputValues(0) As String

        arrInputParameters(0) = New SqlParameter("date", SqlDbType.VarChar)

        arrInputValues(0) = _date

        dtList = dbset.mExecProcDt("qResto_spGetEJUserLogins", arrInputParameters, arrInputValues)
        Return dtList
    End Function
    Public Function mGetLastShift(ByVal _date As Date) As String

        Dim dtList As String
        Dim arrInputParameters(0) As SqlParameter
        Dim arrInputValues(0) As String

        arrInputParameters(0) = New SqlParameter("date", SqlDbType.VarChar)

        arrInputValues(0) = _date

        dtList = dbset.mExecProcReturnValue("qResto_spGetLastShift", arrInputParameters, arrInputValues)
        Return dtList
    End Function
End Class
