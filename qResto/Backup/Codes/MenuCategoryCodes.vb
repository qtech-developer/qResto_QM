Imports System.Data.SqlClient
Imports CommonFunction
Imports GlobalVariables
Imports DBSettings
Imports System.Drawing

Public Class MenuCategoryCodes
    Dim com_func As New mCommonFunction
    Dim dbset As New mDBSettings
    Dim Audit As New AuditCodes

    Public Function mSelectMenuCategory(ByVal name As String) As DataTable
        Dim result As DataTable = Nothing

        Dim arrInputParameters(0) As SqlParameter
        Dim arrInputValues(0) As String

        arrInputParameters(0) = New SqlParameter("name", SqlDbType.VarChar)

        arrInputValues(0) = name

        result = dbset.mExecProcDt("qResto_spSelectMenuCategory", arrInputParameters, arrInputValues)

        Return result
    End Function
    Public Function mGetMenuCategoryImage(ByVal id As Integer) As Image
        Dim dt As DataTable = Nothing
        Dim result As Image = Nothing

        Dim arrInputParameters(0) As SqlParameter
        Dim arrInputValues(0) As String

        arrInputParameters(0) = New SqlParameter("id", SqlDbType.VarChar)

        arrInputValues(0) = id

        dt = dbset.mExecProcDt("qResto_spGetMenuCategoryImage", arrInputParameters, arrInputValues)
        If dt.Rows.Count > 0 Then
            result = com_func.retrieve_image(dt.Rows(0)(0))
        End If
        Return result
    End Function
    Public Function mInsertUpdateMenuCategory(ByVal id As Integer, _
     ByVal name As String, _
     ByVal description As String, _
     ByVal font_color As String, _
     ByVal back_color As String, _
     ByVal image As Byte()) As String

        Dim result As String
        Dim arrInputParameters(4) As SqlParameter
        Dim arrInputValues(4) As String

        arrInputParameters(0) = New SqlParameter("id", SqlDbType.VarChar)
        arrInputParameters(1) = New SqlParameter("name", SqlDbType.VarChar)
        arrInputParameters(2) = New SqlParameter("description", SqlDbType.VarChar)
        arrInputParameters(3) = New SqlParameter("font_color", SqlDbType.VarChar)
        arrInputParameters(4) = New SqlParameter("back_color", SqlDbType.VarChar)

        arrInputValues(0) = id
        arrInputValues(1) = name
        arrInputValues(2) = description
        arrInputValues(3) = font_color
        arrInputValues(4) = back_color

        If id > 0 Then
            Dim dt As DataTable = Audit.mSetOldValues(id, "qResto_MenuCategory")
            AuditCodes.dtOldValues = dt
        End If

        result = dbset.mExecProcImage("qResto_spInsertUpdateMenuCategory", image, arrInputParameters, arrInputValues)
        If id > 0 Then
            Dim dt As DataTable = Audit.mSetOldValues(id, "qResto_MenuCategory")
            Audit.UpdateAudit("qResto_MenuCategory", id, mGlobalVariables.mUserID, dt)
        Else
            Audit.InsertDeleteAudit("INSERT", "qResto_MenuCategory", result, mGlobalVariables.mUserID)
        End If

        Return result
    End Function
    Public Function mDeleteMenuCategory(ByVal id As Integer) As String
        Dim result As String

        Dim arrInputParameters(0) As SqlParameter
        Dim arrInputValues(0) As String

        arrInputParameters(0) = New SqlParameter("id", SqlDbType.VarChar)
        arrInputValues(0) = id

        result = dbset.mExecProcStr("qResto_spDeleteMenuCategory", arrInputParameters, arrInputValues)
        Audit.InsertDeleteAudit("DELETE", "qResto_MenuCategory", id, mGlobalVariables.mUserID)
        Return result
    End Function
End Class