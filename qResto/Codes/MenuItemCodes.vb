Imports System.Data.SqlClient
Imports CommonFunction
Imports GlobalVariables
Imports DBSettings
Imports System.Drawing

Public Class MenuItemCodes
    Dim com_func As New mCommonFunction
    Dim dbset As New mDBSettings
    Dim Audit As New AuditCodes
    Public Function mSelectMenuItemFoodOrdering(ByVal category_id As Integer, ByVal name As String) As DataTable
        Dim result As DataTable = Nothing
        Dim arrInputParameters(1) As SqlParameter
        Dim arrInputValues(1) As String

        arrInputParameters(0) = New SqlParameter("category_id", SqlDbType.VarChar)
        arrInputParameters(1) = New SqlParameter("name", SqlDbType.VarChar)

        arrInputValues(0) = category_id
        arrInputValues(1) = name

        result = dbset.mExecProcDt("qResto_spSelectMenuItemFoodOrdering", arrInputParameters, arrInputValues)

        Return result
    End Function
    Public Function mSelectMenuItem(ByVal name As String) As DataTable
        Dim result As DataTable = Nothing
        Dim arrInputParameters(0) As SqlParameter
        Dim arrInputValues(0) As String

        arrInputParameters(0) = New SqlParameter("name", SqlDbType.VarChar)
        arrInputValues(0) = name


        result = dbset.mExecProcDt("qResto_spSelectMenuItem", arrInputParameters, arrInputValues)

        Return result
    End Function
    Public Function mGetMenuItemImage(ByVal id As Integer) As Image
        Dim dt As DataTable = Nothing
        Dim result As Image = Nothing

        Dim arrInputParameters(0) As SqlParameter
        Dim arrInputValues(0) As String

        arrInputParameters(0) = New SqlParameter("id", SqlDbType.VarChar)

        arrInputValues(0) = id

        dt = dbset.mExecProcDt("qResto_spGetMenuItemImage", arrInputParameters, arrInputValues)
        If dt.Rows.Count > 0 Then
            result = com_func.retrieve_image(dt.Rows(0)(0))
        End If
        Return result
    End Function
    Public Function mInsertUpdateMenuItem(ByVal id As Integer, _
     ByVal category_id As Integer, _
     ByVal unit_id As Integer, _
     ByVal location_id As Integer, _
     ByVal name As String, _
     ByVal price As Decimal, _
     ByVal cost As Decimal, _
     ByVal description As String, _
     ByVal font_color As String, _
     ByVal image() As Byte) As String

        Dim result As String
        Dim arrInputParameters(8) As SqlParameter
        Dim arrInputValues(8) As String

        arrInputParameters(0) = New SqlParameter("id", SqlDbType.VarChar)
        arrInputParameters(1) = New SqlParameter("category_id", SqlDbType.VarChar)
        arrInputParameters(2) = New SqlParameter("unit_id", SqlDbType.VarChar)
        arrInputParameters(3) = New SqlParameter("location_id", SqlDbType.VarChar)
        arrInputParameters(4) = New SqlParameter("name", SqlDbType.VarChar)
        arrInputParameters(5) = New SqlParameter("price", SqlDbType.VarChar)
        arrInputParameters(6) = New SqlParameter("cost", SqlDbType.VarChar)
        arrInputParameters(7) = New SqlParameter("description", SqlDbType.VarChar)
        arrInputParameters(8) = New SqlParameter("font_color", SqlDbType.VarChar)

        arrInputValues(0) = id
        arrInputValues(1) = category_id
        arrInputValues(2) = unit_id
        arrInputValues(3) = location_id
        arrInputValues(4) = name
        arrInputValues(5) = price
        arrInputValues(6) = cost
        arrInputValues(7) = description
        arrInputValues(8) = font_color

        If id > 0 Then
            Dim dt As DataTable = Audit.mSetOldValues(id, "qResto_MenuItem")
            AuditCodes.dtOldValues = dt
        End If

        result = dbset.mExecProcImage("qResto_spInsertUpdateMenuItem", image, arrInputParameters, arrInputValues)
        If id > 0 Then
            Dim dt As DataTable = Audit.mSetOldValues(id, "qResto_MenuItem")
            Audit.UpdateAudit("qResto_MenuItem", id, mGlobalVariables.mUserID, dt)
        Else
            Audit.InsertDeleteAudit("INSERT", "qResto_MenuItem", result, mGlobalVariables.mUserID)
        End If

        Return result
    End Function
    Public Function mDeleteMenuItem(ByVal id As Integer) As String
        Dim result As String

        Dim arrInputParameters(0) As SqlParameter
        Dim arrInputValues(0) As String

        arrInputParameters(0) = New SqlParameter("id", SqlDbType.VarChar)
        arrInputValues(0) = id

        result = dbset.mExecProcStr("qResto_spDeleteMenuItem", arrInputParameters, arrInputValues)
        Audit.InsertDeleteAudit("DELETE", "qResto_MenuItem", id, mGlobalVariables.mUserID)
        Return result
    End Function
End Class