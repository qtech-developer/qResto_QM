Imports System.Data.SqlClient
Imports CommonFunction
Imports GlobalVariables
Imports DBSettings
Imports System.Net.NetworkInformation
Imports System.Text.RegularExpressions
Imports CrystalDecisions.Shared
Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Windows.Forms

Public Class ComputerSettingsCodes
    Dim com_func As New mCommonFunction
    Dim dbset As New mDBSettings
    Dim Audit As New AuditCodes

    Public Function mSelectComputerSettings(ByVal name As String) As DataTable
        Dim result As DataTable = Nothing
        Dim arrInputParameters(0) As SqlParameter
        Dim arrInputValues(0) As String

        arrInputParameters(0) = New SqlParameter("name", SqlDbType.VarChar)
        arrInputValues(0) = name


        result = dbset.mExecProcDt("qResto_spSelectComputerSettings", arrInputParameters, arrInputValues)

        Return result
    End Function
    Public Function mGetProcessSummaryPrinter() As String
        Dim result As String = ""

        Dim dt As DataTable = mSelectComputerSettings("")
        If dt.Rows.Count > 0 Then
            result = dt.Rows(0)("process_summary_location")
        End If

        Return result
    End Function
    Public Function mGetPrintORHeaderFirst() As Boolean
        Dim result As Boolean = False
        Dim dt As DataTable = mSelectComputerSettings("")

        If dt.Rows.Count > 0 Then
            result = dt.Rows(0)("print_or_header_first")
        End If

        Return result
    End Function
    Public Function mGetORHeaderPrinter() As String
        Dim result As String = ""

        Dim dt As DataTable = mSelectComputerSettings("")
        If dt.Rows.Count > 0 Then
            result = dt.Rows(0)("or_header_location")
        End If

        Return result
    End Function
    Public Function mInsertUpdateComputerSettings(ByVal id As Integer, _
     ByVal col As Decimal, _
     ByVal pole_display_com_port As String, _
     ByVal pole_display As Boolean, _
     ByVal process_summary_location As String, _
     ByVal print_or_header_first As Boolean, _
     ByVal or_header_location As String, _
     ByVal waiters_kiosk As Boolean, _
     ByVal resto_type_sit_down As Boolean, _
     ByVal server_ip_address As String, _
     ByVal cutoff_hour As Boolean, _
     ByVal cutoff_day As Boolean, _
     ByVal cutoff_start As DateTime, _
     ByVal cutoff_end As DateTime, _
     ByVal send_via_ftp As Boolean, _
     ByVal mall As Integer, _
     ByVal printer As Boolean, _
     ByVal print_process_summary As Boolean) As String

        Dim result As String
        Dim arrInputParameters(17) As SqlParameter
        Dim arrInputValues(17) As String

        arrInputParameters(0) = New SqlParameter("id", SqlDbType.VarChar)
        arrInputParameters(1) = New SqlParameter("col", SqlDbType.VarChar)
        arrInputParameters(2) = New SqlParameter("pole_display_com_port", SqlDbType.VarChar)
        arrInputParameters(3) = New SqlParameter("pole_display", SqlDbType.VarChar)
        arrInputParameters(4) = New SqlParameter("process_summary_location", SqlDbType.VarChar)
        arrInputParameters(5) = New SqlParameter("waiters_kiosk", SqlDbType.VarChar)
        arrInputParameters(6) = New SqlParameter("resto_type_sit_down", SqlDbType.VarChar)
        arrInputParameters(7) = New SqlParameter("server_ip_address", SqlDbType.VarChar)
        arrInputParameters(8) = New SqlParameter("or_header_location", SqlDbType.VarChar)
        arrInputParameters(9) = New SqlParameter("print_or_header_first", SqlDbType.VarChar)
        arrInputParameters(10) = New SqlParameter("cutoff_hour", SqlDbType.VarChar)
        arrInputParameters(11) = New SqlParameter("cutoff_day", SqlDbType.VarChar)
        arrInputParameters(12) = New SqlParameter("cutoff_start", SqlDbType.VarChar)
        arrInputParameters(13) = New SqlParameter("cutoff_end", SqlDbType.VarChar)
        arrInputParameters(14) = New SqlParameter("send_via_ftp", SqlDbType.VarChar)
        arrInputParameters(15) = New SqlParameter("mall", SqlDbType.VarChar)
        arrInputParameters(16) = New SqlParameter("printer", SqlDbType.VarChar)
        arrInputParameters(17) = New SqlParameter("print_process_summary", SqlDbType.VarChar)

        arrInputValues(0) = id
        arrInputValues(1) = col
        arrInputValues(2) = pole_display_com_port
        arrInputValues(3) = pole_display
        arrInputValues(4) = process_summary_location
        arrInputValues(5) = waiters_kiosk
        arrInputValues(6) = resto_type_sit_down
        arrInputValues(7) = server_ip_address
        arrInputValues(8) = or_header_location
        arrInputValues(9) = print_or_header_first
        arrInputValues(10) = cutoff_hour
        arrInputValues(11) = cutoff_day
        arrInputValues(12) = cutoff_start
        arrInputValues(13) = cutoff_end
        arrInputValues(14) = send_via_ftp
        arrInputValues(15) = mall
        arrInputValues(16) = printer
        arrInputValues(17) = print_process_summary

        If id > 0 Then
            Dim dt As DataTable = Audit.mSetOldValues(id, "qResto_ComputerSettings")
            AuditCodes.dtOldValues = dt
        End If

        result = dbset.mExecProcReturnValue("qResto_spInsertUpdateComputerSettings", arrInputParameters, arrInputValues)

        If id > 0 Then
            Dim dt As DataTable = Audit.mSetOldValues(id, "qResto_ComputerSettings")
            Audit.UpdateAudit("qResto_ComputerSettings", id, mGlobalVariables.mUserID, dt)
        Else
            Audit.InsertDeleteAudit("INSERT", "qResto_ComputerSettings", result, mGlobalVariables.mUserID)
        End If

        Return result
    End Function
    Public Function mDeleteComputerSettings(ByVal id As Integer) As String
        Dim result As String

        Dim arrInputParameters(0) As SqlParameter
        Dim arrInputValues(0) As String

        arrInputParameters(0) = New SqlParameter("id", SqlDbType.VarChar)
        arrInputValues(0) = id

        result = dbset.mExecProcStr("qResto_spDeleteComputerSettings", arrInputParameters, arrInputValues)
        Audit.InsertDeleteAudit("DELETE", "qResto_ComputerSettings", id, mGlobalVariables.mUserID)
        Return result
    End Function

    Public Function IsIpValid(ByVal ipAddress As String)
        Dim expr As String = "^\d{1,3}\.\d{1,3}\.\d{1,3}\.\d{1,3}$"
        Dim reg As Regex = New Regex(expr)
        If (reg.IsMatch(ipAddress)) Then
            Dim parts() As String = ipAddress.Split(".")
            If Convert.ToInt32(parts(0)) = 0 Then
                Return False
            ElseIf Convert.ToInt32(parts(3)) = 0 Then
                Return False
            End If
            For i As Integer = 1 To 4
                If i > 255 Then
                    Return False
                End If
            Next
            Return True
        Else
            Return False
        End If
    End Function

    Public Function IsServerOnline() As Boolean
        Dim result As Boolean = False
        Dim server_ip_address As String = mGlobalVariables.mServerIPAddress

        If IsIpValid(server_ip_address) Then
            Dim ping As New Net.NetworkInformation.Ping()

            Dim reply = ping.Send(server_ip_address, 1000)
            If reply.Status = IPStatus.Success Then
                result = True
            Else
                result = False
            End If
        Else
            result = False
        End If
        Return result
    End Function
    Public Function mGetServerIPAddress() As String
        Dim result As String = ""
        Dim dt As DataTable = mSelectComputerSettings("")
        If dt.Rows.Count > 0 Then
            result = dt.Rows(0)("server_ip_address")
        End If
        Return result
    End Function
End Class