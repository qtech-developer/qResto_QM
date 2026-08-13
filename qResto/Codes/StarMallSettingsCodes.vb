Imports System.Data.SqlClient
Imports CommonFunction
Imports GlobalVariables
Imports DBSettings

Public Class StarMallSettingsCodes
    Dim com_func As New mCommonFunction
    Dim dbset As New mDBSettings
    Dim Audit As New AuditCodes
    Dim rules_payment As New PaymentCodes

    Public Function mSelectStarMallSettings(ByVal name As String) As DataTable
        Dim result As DataTable = Nothing
        Dim arrInputParameters(0) As SqlParameter
        Dim arrInputValues(0) As String

        arrInputParameters(0) = New SqlParameter("name", SqlDbType.VarChar)
        arrInputValues(0) = name


        result = dbset.mExecProcDt("qResto_spSelectStarMallSettingsForm", arrInputParameters, arrInputValues)

        Return result
    End Function
    Public Function mSelectStarMallSettingsGrid(ByVal name As String) As DataTable
        Dim result As DataTable = Nothing
        Dim arrInputParameters(0) As SqlParameter
        Dim arrInputValues(0) As String

        arrInputParameters(0) = New SqlParameter("name", SqlDbType.VarChar)
        arrInputValues(0) = name


        result = dbset.mExecProcDt("qResto_spSelectStarMallSettings", arrInputParameters, arrInputValues)

        Return result
    End Function

    Public Function mGetLastFourCharacterOfTenantCode() As String
        Dim result As String = ""
        Dim dt As DataTable = Nothing


        dt = dbset.mExecProcDt("qResto_spGetLastFourCharacterOfTenantCode")
        If dt.Rows.Count > 0 Then
            result = dt.Rows(0)(0)
        End If
        Return result
    End Function


    Public Function mInsertUpdateStarMallSettings(ByVal id As Integer, _
     ByVal sales_dept_code As String, _
     ByVal stall_code As String, _
     ByVal contract_number As String) As String

        Dim result As String
        Dim arrInputParameters(3) As SqlParameter
        Dim arrInputValues(3) As String

        arrInputParameters(0) = New SqlParameter("id", SqlDbType.VarChar)
        arrInputParameters(1) = New SqlParameter("sales_dept_code", SqlDbType.VarChar)
        arrInputParameters(2) = New SqlParameter("stall_code", SqlDbType.VarChar)
        arrInputParameters(3) = New SqlParameter("contract_number", SqlDbType.VarChar)

        arrInputValues(0) = id
        arrInputValues(1) = sales_dept_code
        arrInputValues(2) = stall_code
        arrInputValues(3) = contract_number

        If id > 0 Then
            Dim dt As DataTable = Audit.mSetOldValues(id, "qResto_StarMallSettings")
            AuditCodes.dtOldValues = dt
        End If

        result = dbset.mExecProcReturnValue("qResto_spInsertUpdateStarMallSettings", arrInputParameters, arrInputValues)
        If id > 0 Then
            Dim dt As DataTable = Audit.mSetOldValues(id, "qResto_StarMallSettings")
            Audit.UpdateAudit("qResto_StarMallSettings", id, mGlobalVariables.mUserID, dt)
        Else
            Audit.InsertDeleteAudit("INSERT", "qResto_StarMallSettings", result, mGlobalVariables.mUserID)
        End If

        Return result
    End Function
    Public Function mDeleteStarMallSettings(ByVal id As Integer) As String
        Dim result As String

        Dim arrInputParameters(0) As SqlParameter
        Dim arrInputValues(0) As String

        arrInputParameters(0) = New SqlParameter("id", SqlDbType.VarChar)
        arrInputValues(0) = id

        result = dbset.mExecProcStr("qResto_spDeleteStarMallSettings", arrInputParameters, arrInputValues)
        Audit.InsertDeleteAudit("DELETE", "qResto_StarMallSettings", id, mGlobalVariables.mUserID)
        Return result
    End Function
    Public Function mGetRobinsonsReportByDate(ByVal cutoff_date As String) As DataTable

        Dim dtList As DataTable = Nothing
        Dim arrInputParameters(0) As SqlParameter
        Dim arrInputValues(0) As String

        arrInputParameters(0) = New SqlParameter("cutoff_date", SqlDbType.VarChar)

        arrInputValues(0) = cutoff_date

        dtList = dbset.mExecProcDt("qResto_spReportRobinsonByDate", arrInputParameters, arrInputValues)
        Return dtList
    End Function
    Public Function mGetRobinsonsReportZeroSales(ByVal cutoff_date As DateTime) As DataTable
        Dim pos_name As String = ""
        Dim dt As DataTable = rules_payment.mGetTerminalName
        If dt.Rows.Count > 0 Then
            pos_name = dt.Rows(0)(0)
        End If
        Dim dtList As DataTable = Nothing
        Dim arrInputParameters(1) As SqlParameter
        Dim arrInputValues(1) As String

        arrInputParameters(0) = New SqlParameter("cutoff_date", SqlDbType.VarChar)
        arrInputParameters(1) = New SqlParameter("pos_name", SqlDbType.VarChar)

        arrInputValues(0) = cutoff_date
        arrInputValues(1) = pos_name

        dtList = dbset.mExecProcDt("qResto_spReportZeroSalesRobinson", arrInputParameters, arrInputValues)
        Return dtList
    End Function
    Public Function mGetSales01(ByVal _date As String) As DataTable

        Dim dtList As DataTable = Nothing
        Dim arrInputParameters(0) As SqlParameter
        Dim arrInputValues(0) As String

        arrInputParameters(0) = New SqlParameter("date", SqlDbType.VarChar)

        arrInputValues(0) = _date

        dtList = dbset.mExecProcDt("qResto_spSelectStarMallSales01", arrInputParameters, arrInputValues)
        Return dtList
    End Function
    Public Function mGetSales99(ByVal _date As String) As DataTable

        Dim dtList As DataTable = Nothing
        Dim arrInputParameters(0) As SqlParameter
        Dim arrInputValues(0) As String

        arrInputParameters(0) = New SqlParameter("date", SqlDbType.VarChar)

        arrInputValues(0) = _date

        dtList = dbset.mExecProcDt("qResto_spSelectStarMallSales99", arrInputParameters, arrInputValues)
        Return dtList
    End Function
    Public Function mGetSales95(ByVal _date As String) As DataTable

        Dim dtList As DataTable = Nothing
        Dim arrInputParameters(0) As SqlParameter
        Dim arrInputValues(0) As String

        arrInputParameters(0) = New SqlParameter("date", SqlDbType.VarChar)

        arrInputValues(0) = _date

        dtList = dbset.mExecProcDt("qResto_spSelectStarMallSales95", arrInputParameters, arrInputValues)
        Return dtList
    End Function
    Public Function mInsertUploadingOfSales(ByVal _date As Date, ByVal file_name As String) As String

        Dim dtList As String
        Dim arrInputParameters(2) As SqlParameter
        Dim arrInputValues(2) As String

        arrInputParameters(0) = New SqlParameter("cutoff_date", SqlDbType.VarChar)
        arrInputParameters(1) = New SqlParameter("user_id", SqlDbType.VarChar)
        arrInputParameters(2) = New SqlParameter("file_name", SqlDbType.VarChar)

        arrInputValues(0) = _date
        arrInputValues(1) = mGlobalVariables.mUserID
        arrInputValues(2) = file_name

        dtList = dbset.mExecProcStr("qResto_spInsertUploadingOfSales", arrInputParameters, arrInputValues)
        Return dtList
    End Function
    Public Function mGetUploadingOfSales(ByVal _date As Date) As String

        Dim dtList As String
        Dim arrInputParameters(0) As SqlParameter
        Dim arrInputValues(0) As String

        arrInputParameters(0) = New SqlParameter("cutoff_date", SqlDbType.VarChar)

        arrInputValues(0) = _date

        dtList = dbset.mExecProcReturnValue("qResto_spGETUploadingOfSales", arrInputParameters, arrInputValues)
        Return dtList
    End Function
    Public Function mGetDateWithoutSales() As DataTable

        Dim dtList As DataTable

        Dim arrInputParameters(0) As SqlParameter
        Dim arrInputValues(0) As String

        arrInputParameters(0) = New SqlParameter("cutoff_date", SqlDbType.VarChar)

        arrInputValues(0) = mGlobalVariables.mCutOffDate

        dtList = dbset.mExecProcDt("qResto_spGetDatesWithoutSales", arrInputParameters, arrInputValues)
        Return dtList
    End Function
    Public Function mCheckCutoffWithSale(ByVal _date As Date) As String

        Dim dtList As String
        Dim arrInputParameters(0) As SqlParameter
        Dim arrInputValues(0) As String

        arrInputParameters(0) = New SqlParameter("cutoff_date", SqlDbType.VarChar)

        arrInputValues(0) = _date

        dtList = dbset.mExecProcReturnValue("qResto_spCheckCutoffWithSale", arrInputParameters, arrInputValues)
        Return dtList
    End Function
End Class