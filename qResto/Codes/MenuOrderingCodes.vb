Imports System.Data.SqlClient
Imports CommonFunction
Imports DBSettings
Imports GlobalVariables
Public Class MenuOrderingCodes
    Dim com_func As New mCommonFunction
    Dim dbset As New mDBSettings
    Dim Audit As New AuditCodes
    Public Function mInsertMenuOrderingTransaction(ByVal id As Integer, ByVal menu_id As Integer, ByVal transaction_id As Integer,
                                                   ByVal name As String, ByVal price As Decimal, ByVal quantity As Decimal,
                                                   ByVal cost As Decimal, ByVal remarks As String, ByVal order_type_id As Integer, ByVal table_name As String,
                                                   ByVal driver As String, ByVal plate_number As String, ByVal customer_name As String, ByVal customer_address As String, ByVal customer_number As String) As String
        Dim result As String
        Dim arrInputParameters(15) As SqlParameter
        Dim arrInputValues(15) As String

        arrInputParameters(0) = New SqlParameter("id", SqlDbType.Int)
        arrInputParameters(1) = New SqlParameter("menu_id", SqlDbType.Int)
        arrInputParameters(2) = New SqlParameter("transaction_id", SqlDbType.Int)
        arrInputParameters(3) = New SqlParameter("name", SqlDbType.VarChar)
        arrInputParameters(4) = New SqlParameter("price", SqlDbType.Float)
        arrInputParameters(5) = New SqlParameter("quantity", SqlDbType.Float)
        arrInputParameters(6) = New SqlParameter("cost", SqlDbType.Float)
        arrInputParameters(7) = New SqlParameter("remarks", SqlDbType.VarChar)
        arrInputParameters(8) = New SqlParameter("user_id", SqlDbType.VarChar)
        arrInputParameters(9) = New SqlParameter("order_type_id", SqlDbType.VarChar)
        arrInputParameters(10) = New SqlParameter("table_name", SqlDbType.VarChar)
        arrInputParameters(11) = New SqlParameter("driver", SqlDbType.VarChar)
        arrInputParameters(12) = New SqlParameter("plate_number", SqlDbType.VarChar)
        arrInputParameters(13) = New SqlParameter("customer_name", SqlDbType.VarChar)
        arrInputParameters(14) = New SqlParameter("customer_address", SqlDbType.VarChar)
        arrInputParameters(15) = New SqlParameter("customer_number", SqlDbType.VarChar)

        arrInputValues(0) = id
        arrInputValues(1) = menu_id
        arrInputValues(2) = transaction_id
        arrInputValues(3) = name
        arrInputValues(4) = price
        arrInputValues(5) = quantity
        arrInputValues(6) = cost
        arrInputValues(7) = remarks
        arrInputValues(8) = mGlobalVariables.mUserID
        arrInputValues(9) = order_type_id
        arrInputValues(10) = table_name
        arrInputValues(11) = driver
        arrInputValues(12) = plate_number
        arrInputValues(13) = customer_name
        arrInputValues(14) = customer_address
        arrInputValues(15) = customer_number

        If id > 0 Then
            Dim dt As DataTable = Audit.mSetOldValues(id, "qResto_MenuOrdering")
            AuditCodes.dtOldValues = dt
        End If

        result = dbset.mExecProcReturnValue("qResto_spInsertMenuOrderingTransaction", arrInputParameters, arrInputValues)
        If id > 0 Then
            Dim dt As DataTable = Audit.mSetOldValues(id, "qResto_MenuOrdering")
            Audit.UpdateAudit("qResto_MenuOrdering", id, mGlobalVariables.mUserID, dt)
        Else
            Audit.InsertDeleteAudit("INSERT", "qResto_MenuOrdering", result, mGlobalVariables.mUserID)
        End If
        Return result
    End Function
    Public Function mGetMenuItem(ByVal id As Integer) As DataTable
        Dim result As DataTable = Nothing
        Dim arrInputParameters(0) As SqlParameter
        Dim arrInputValues(0) As String

        arrInputParameters(0) = New SqlParameter("id", SqlDbType.VarChar)
        arrInputValues(0) = id
        result = dbset.mExecProcDt("qResto_spGetMenuItem", arrInputParameters, arrInputValues)
        Return result
    End Function
    Public Function mInsertTableTransaction(ByVal table_id As Integer, ByVal waiter_id As Integer, ByVal customer_count As Integer) As String
        Dim result As String
        Dim arrInputParameters(3) As SqlParameter
        Dim arrInputValues(3) As String

        arrInputParameters(0) = New SqlParameter("table_id", SqlDbType.VarChar)
        arrInputParameters(1) = New SqlParameter("waiter_id", SqlDbType.VarChar)
        arrInputParameters(2) = New SqlParameter("customer_count", SqlDbType.VarChar)
        arrInputParameters(3) = New SqlParameter("cutoff_date", SqlDbType.VarChar)

        arrInputValues(0) = table_id
        arrInputValues(1) = waiter_id
        arrInputValues(2) = customer_count
        arrInputValues(3) = mGlobalVariables.mCutOffDate

        result = dbset.mExecProcReturnValue("qResto_spInsertTableTransaction", arrInputParameters, arrInputValues)
        Audit.InsertDeleteAudit("INSERT", "qResto_TableTransaction", result, mGlobalVariables.mUserID)
        Return result
    End Function
End Class
