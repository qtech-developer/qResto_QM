Imports System.Data.SqlClient
Imports CommonFunction
Imports GlobalVariables
Imports DBSettings
Imports System.Net.NetworkInformation
Imports System.Net
Public Class FTPCodes
    Dim com_func As New mCommonFunction
    Dim dbset As New mDBSettings
    Dim Audit As New AuditCodes

    Public Function mSelectFTP(ByVal name As String) As DataTable
        Dim result As DataTable = Nothing
        Dim arrInputParameters(0) As SqlParameter
        Dim arrInputValues(0) As String

        arrInputParameters(0) = New SqlParameter("name", SqlDbType.VarChar)
        arrInputValues(0) = name

        result = dbset.mExecProcDt("qResto_spSelectFTP", arrInputParameters, arrInputValues)

        Return result
    End Function

    Public Function mInsertUpdateFTP(ByVal id As Integer, _
     ByVal host As String, _
     ByVal username As String, _
     ByVal password As String, _
     ByVal host_ping As String) As String

        Dim result As String
        Dim arrInputParameters(4) As SqlParameter
        Dim arrInputValues(4) As String

        arrInputParameters(0) = New SqlParameter("id", SqlDbType.VarChar)
        arrInputParameters(1) = New SqlParameter("host", SqlDbType.VarChar)
        arrInputParameters(2) = New SqlParameter("username", SqlDbType.VarChar)
        arrInputParameters(3) = New SqlParameter("password", SqlDbType.VarChar)
        arrInputParameters(4) = New SqlParameter("host_ping", SqlDbType.VarChar)

        arrInputValues(0) = id
        arrInputValues(1) = host
        arrInputValues(2) = username
        arrInputValues(3) = password
        arrInputValues(4) = host_ping

        If id > 0 Then
            Dim dt As DataTable = Audit.mSetOldValues(id, "qResto_FTP")
            AuditCodes.dtOldValues = dt
        End If

        result = dbset.mExecProcReturnValue("qResto_spInsertUpdateFTP", arrInputParameters, arrInputValues)
        If id > 0 Then
            Dim dt As DataTable = Audit.mSetOldValues(id, "qResto_FTP")
            Audit.UpdateAudit("qResto_FTP", id, mGlobalVariables.mUserID, dt)
        Else
            Audit.InsertDeleteAudit("INSERT", "qResto_FTP", result, mGlobalVariables.mUserID)
        End If

        Return result
    End Function
    Public Function mDeleteFTP(ByVal id As Integer) As String
        Dim result As String

        Dim arrInputParameters(0) As SqlParameter
        Dim arrInputValues(0) As String

        arrInputParameters(0) = New SqlParameter("id", SqlDbType.VarChar)
        arrInputValues(0) = id

        result = dbset.mExecProcStr("qResto_spDeleteFTP", arrInputParameters, arrInputValues)
        Audit.InsertDeleteAudit("DELETE", "qResto_FTP", id, mGlobalVariables.mUserID)
        Return result
    End Function
    Public Function mGetHostPingAddress() As String
        Dim result As String = ""
        Dim dt As DataTable = mSelectFTP("")
        If dt.Rows.Count > 0 Then
            result = dt.Rows(0)("host_ping")
        End If
        Return result
    End Function
    Public Function IsHostOnline() As Boolean
        Dim result As Boolean = False

        Dim dt As DataTable = mSelectFTP("")
        Dim host As String = ""
        Dim username As String = ""
        Dim password As String = ""
        If dt.Rows.Count > 0 Then
            host = dt.Rows(0)("host")
            username = dt.Rows(0)("username")
            password = dt.Rows(0)("password")
        End If
        If host <> "" Then
            Dim request = DirectCast(WebRequest.Create(host), FtpWebRequest)

            request.Credentials = New NetworkCredential(username, password)

            request.Method = WebRequestMethods.Ftp.ListDirectory
            Try
                Using response As FtpWebResponse = _
                DirectCast(request.GetResponse(), FtpWebResponse)
                    ' Folder exists here
                    result = True
                End Using

            Catch ex As WebException
                Dim response As FtpWebResponse = _
                DirectCast(ex.Response, FtpWebResponse)
                'Does not exist
                If response.StatusCode = _
                FtpStatusCode.ActionNotTakenFileUnavailable Then
                    result = False
                End If
            End Try
        Else
            result = False
        End If
       
        
        Return result
    End Function
   
End Class