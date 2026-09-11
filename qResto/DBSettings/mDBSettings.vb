Imports Microsoft.VisualBasic
Imports System.Data.SqlClient
Imports System.Data
Imports System.Configuration
Public Class mDBSettings
    Private sql_conn As SqlConnection
    Public data_reader As SqlDataReader
    Dim sql_command As New SqlCommand
#Region "get property"

    Public ReadOnly Property mConnection() As SqlConnection
        Get
            Return sql_conn
        End Get
    End Property

    Public ReadOnly Property mSql_Reader() As SqlDataReader
        Get
            Return data_reader
        End Get
    End Property

    'Public ReadOnly Property mSql_Result() As DataSet
    '    Get
    '        Return data_set
    '    End Get
    'End Property

#End Region

    Public Sub mOpen_DB()
        If ConfigurationManager.ConnectionStrings("qResto.My.MySettings.DbConn").ConnectionString = "" Then
            Throw New Exception("Connection Not Found ")
        Else
            sql_conn = New SqlConnection(ConfigurationManager.ConnectionStrings("qResto.My.MySettings.DbConn").ToString)
            sql_conn.Open()
        End If
    End Sub

    Public Sub mClose_DB()
        If Not sql_conn Is Nothing Then
            If sql_conn.State = 1 Then
                sql_conn.Close()
                sql_conn.Dispose()
            End If
        End If
    End Sub

    Public Function mExecProcStr(ByVal sp_name As String, Optional ByVal prmArray() As SqlParameter = Nothing, Optional ByVal values() As String = Nothing) As String
        Dim ret_val As String = ""

        Try
            mOpen_DB()
            sql_command = New SqlCommand(sp_name, sql_conn)
            With sql_command
                .CommandType = CommandType.StoredProcedure

                If Not prmArray Is Nothing Then
                    Dim j As Integer
                    For j = 0 To prmArray.Length - 1
                        .Parameters.Add(prmArray(j)).Value = values(j)
                    Next j
                End If
            End With

            ret_val = sql_command.ExecuteNonQuery
            mClose_DB()
        Catch ex As Exception
            ret_val = ex.Message.ToString
            Me.mClose_DB()
        End Try

        Return ret_val
    End Function

    Public Function mExecProcScalarStr(ByVal sp_name As String, Optional ByVal prmArray() As SqlParameter = Nothing, Optional ByVal values() As String = Nothing) As String
        Dim ret_val As String = ""

        Try
            mOpen_DB()
            sql_command = New SqlCommand(sp_name, sql_conn)
            With sql_command
                .CommandType = CommandType.StoredProcedure

                If Not prmArray Is Nothing Then
                    Dim j As Integer
                    For j = 0 To prmArray.Length - 1
                        .Parameters.Add(prmArray(j)).Value = values(j)
                    Next j
                End If
            End With

            ' ExecuteScalar grabs the first column of the first row!
            Dim dbResult As Object = sql_command.ExecuteScalar()

            If dbResult IsNot Nothing AndAlso Not IsDBNull(dbResult) Then
                ret_val = dbResult.ToString()
            End If

            mClose_DB()
        Catch ex As Exception
            ret_val = "" ' Returning blank is usually safer than returning the error message string for scalar checks
            Me.mClose_DB()
        End Try

        Return ret_val
    End Function

    Public Function mExecProcDt(ByVal sp_name As String, Optional ByVal prmArray() As SqlParameter = Nothing, Optional ByVal values() As String = Nothing) As DataTable
        Dim ds As New DataSet

        mOpen_DB()

        sql_command = New SqlCommand(sp_name, sql_conn)
        With sql_command
            .CommandType = CommandType.StoredProcedure

            If Not prmArray Is Nothing Then
                Dim j As Integer
                For j = 0 To prmArray.Length - 1
                    .Parameters.Add(prmArray(j)).Value = values(j)
                Next j
            End If

            .ExecuteNonQuery()
        End With

        Dim myDataAdapter As New SqlDataAdapter(sql_command)
        myDataAdapter.Fill(ds)
        Me.mClose_DB()

        Return ds.Tables(0)
    End Function

    Public Function mExecProcDs(ByVal sp_name As String, Optional ByVal prmArray() As SqlParameter = Nothing, Optional ByVal values() As String = Nothing) As DataSet
        Dim ds As New DataSet

        mOpen_DB()

        sql_command = New SqlCommand(sp_name, sql_conn)
        With sql_command
            .CommandType = CommandType.StoredProcedure

            If Not prmArray Is Nothing Then
                Dim j As Integer
                For j = 0 To prmArray.Length - 1
                    .Parameters.Add(prmArray(j)).Value = values(j)
                Next j
            End If

            .ExecuteNonQuery()
        End With

        Dim myDataAdapter As New SqlDataAdapter(sql_command)
        myDataAdapter.Fill(ds)
        Me.mClose_DB()

        Return ds
    End Function

    Public Function mExecProcNoParam(ByVal sp_name As String) As String
        Dim ret_val As String = ""

        mOpen_DB()
        sql_command = New SqlCommand(sp_name, sql_conn)
        sql_command.CommandType = CommandType.StoredProcedure
        ret_val = sql_command.ExecuteNonQuery
        mClose_DB()
        Return ret_val
    End Function
    Public Function mExecProcNoParamReturn(ByVal sp_name As String) As String
        Dim ret_val As String = ""
        mClose_DB()
        mOpen_DB()
        sql_command = New SqlCommand(sp_name, sql_conn)
        sql_command.CommandType = CommandType.StoredProcedure
        Dim retValParam As New SqlParameter("@RETURN_VALUE", SqlDbType.Int)
        retValParam.Direction = ParameterDirection.ReturnValue
        sql_command.Parameters.Add(retValParam)
        Dim reader As SqlDataReader = sql_command.ExecuteReader()
        ret_val = retValParam.Value
        mClose_DB()
        Return ret_val
    End Function
    Public Function mExecProcReturnValue(ByVal sp_name As String, Optional ByVal prmArray() As SqlParameter = Nothing, Optional ByVal values() As String = Nothing) As String
        Dim ret_val As String = ""

        Try
            mOpen_DB()

            sql_command = New SqlCommand(sp_name, sql_conn)
            With sql_command
                .CommandType = CommandType.StoredProcedure

                If Not prmArray Is Nothing Then
                    Dim j As Integer
                    For j = 0 To prmArray.Length - 1
                        .Parameters.Add(prmArray(j)).Value = values(j)
                    Next j
                End If

                .Parameters.Add(New SqlParameter("preturn", SqlDbType.Int)).Direction = ParameterDirection.Output
                .ExecuteNonQuery()
            End With

            ret_val = sql_command.Parameters.Item("preturn").Value.ToString
            mClose_DB()
        Catch ex As Exception
            ret_val = ex.Message.ToString
            Me.mClose_DB()
        Finally
            Me.mClose_DB()
        End Try

        Return ret_val
    End Function
    Public Function mExecProcReturnValueBoolean(ByVal sp_name As String, Optional ByVal prmArray() As SqlParameter = Nothing, Optional ByVal values() As String = Nothing) As Boolean
        Dim ret_val As Boolean = False

        Try
            mOpen_DB()

            sql_command = New SqlCommand(sp_name, sql_conn)
            With sql_command
                .CommandType = CommandType.Text

                If Not prmArray Is Nothing Then
                    Dim j As Integer
                    For j = 0 To prmArray.Length - 1
                        .Parameters.Add(prmArray(j)).Value = values(j)
                    Next j
                End If
                ret_val = Convert.ToBoolean(.ExecuteScalar())
            End With


            mClose_DB()
        Catch ex As Exception
            ret_val = ex.Message.ToString
            Me.mClose_DB()
        Finally
            Me.mClose_DB()
        End Try

        Return ret_val
    End Function
    Public Function mExecProcImage(ByVal sp_name As String, ByVal data As Byte(), Optional ByVal prmArray() As SqlParameter = Nothing, Optional ByVal values() As String = Nothing) As String
        Dim ret_val As String = ""

        Try
            mOpen_DB()
            sql_command = New SqlCommand(sp_name, sql_conn)
            With sql_command
                .CommandType = CommandType.StoredProcedure

                If Not prmArray Is Nothing Then
                    Dim j As Integer
                    For j = 0 To prmArray.Length - 1
                        .Parameters.Add(prmArray(j)).Value = values(j)
                    Next j
                End If
                .Parameters.Add(New SqlParameter("preturn", SqlDbType.Int)).Direction = ParameterDirection.Output
                Dim p As New SqlParameter("@image", SqlDbType.Image)
                If data IsNot Nothing Then
                    p.Value = data
                Else
                    p.Value = System.DBNull.Value
                End If
                .Parameters.Add(p)
                .ExecuteNonQuery()
            End With

            ret_val = sql_command.Parameters.Item("preturn").Value.ToString
            mClose_DB()
        Catch ex As Exception
            ret_val = ex.Message.ToString
            Me.mClose_DB()
        End Try

        Return ret_val
    End Function
End Class