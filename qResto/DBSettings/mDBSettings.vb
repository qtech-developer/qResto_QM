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

    'Public Sub mClose_DB()
    '    If Not sql_conn Is Nothing Then
    '        If sql_conn.State = 1 Then
    '            sql_conn.Close()
    '            sql_conn.Dispose()
    '        End If
    '    End If
    'End Sub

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
    'Public Function mExecProcDt(ByVal sp_name As String, Optional ByVal prmArray() As SqlParameter = Nothing, Optional ByVal values() As String = Nothing) As DataTable
    '    Dim ds As New DataSet

    '    mOpen_DB()

    '    sql_command = New SqlCommand(sp_name, sql_conn)
    '    With sql_command
    '        .CommandType = CommandType.StoredProcedure

    '        If Not prmArray Is Nothing Then
    '            Dim j As Integer
    '            For j = 0 To prmArray.Length - 1
    '                .Parameters.Add(prmArray(j)).Value = values(j)
    '            Next j
    '        End If

    '        .ExecuteNonQuery()
    '    End With

    '    Dim myDataAdapter As New SqlDataAdapter(sql_command)
    '    myDataAdapter.Fill(ds)
    '    Me.mClose_DB()

    '    Return ds.Tables(0)
    'End Function

    'Public Function mExecProcDs(ByVal sp_name As String, Optional ByVal prmArray() As SqlParameter = Nothing, Optional ByVal values() As String = Nothing) As DataSet
    '    Dim ds As New DataSet

    '    mOpen_DB()

    '    sql_command = New SqlCommand(sp_name, sql_conn)
    '    With sql_command
    '        .CommandType = CommandType.StoredProcedure

    '        If Not prmArray Is Nothing Then
    '            Dim j As Integer
    '            For j = 0 To prmArray.Length - 1
    '                .Parameters.Add(prmArray(j)).Value = values(j)
    '            Next j
    '        End If

    '        .ExecuteNonQuery()
    '    End With

    '    Dim myDataAdapter As New SqlDataAdapter(sql_command)
    '    myDataAdapter.Fill(ds)
    '    Me.mClose_DB()

    '    Return ds
    'End Function

    'Public Function mExecProcNoParam(ByVal sp_name As String) As String
    '    Dim ret_val As String = ""

    '    mOpen_DB()
    '    sql_command = New SqlCommand(sp_name, sql_conn)
    '    sql_command.CommandType = CommandType.StoredProcedure
    '    ret_val = sql_command.ExecuteNonQuery
    '    mClose_DB()
    '    Return ret_val
    'End Function
    'Public Function mExecProcNoParamReturn(ByVal sp_name As String) As String
    '    Dim ret_val As String = ""
    '    mClose_DB()
    '    mOpen_DB()
    '    sql_command = New SqlCommand(sp_name, sql_conn)
    '    sql_command.CommandType = CommandType.StoredProcedure
    '    Dim retValParam As New SqlParameter("@RETURN_VALUE", SqlDbType.Int)
    '    retValParam.Direction = ParameterDirection.ReturnValue
    '    sql_command.Parameters.Add(retValParam)
    '    Dim reader As SqlDataReader = sql_command.ExecuteReader()
    '    ret_val = retValParam.Value
    '    mClose_DB()
    '    Return ret_val
    'End Function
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
    Public Function mExecProcReturnValueGuid(ByVal sp_name As String,
                                         Optional ByVal prmArray() As SqlParameter = Nothing,
                                         Optional ByVal values() As Object = Nothing) As Guid?
        Dim ret_val As Guid? = Nothing

        Try
            mOpen_DB()

            Using cmd As New SqlCommand(sp_name, sql_conn)
                cmd.CommandType = CommandType.StoredProcedure

                If prmArray IsNot Nothing Then
                    cmd.Parameters.AddRange(prmArray)

                    If values IsNot Nothing AndAlso values.Length = prmArray.Length Then
                        For i As Integer = 0 To prmArray.Length - 1
                            Dim p = cmd.Parameters(i)
                            If p.Direction = ParameterDirection.Input OrElse p.Direction = ParameterDirection.InputOutput Then
                                p.Value = If(values(i) Is Nothing, CType(DBNull.Value, Object), values(i))
                            End If
                        Next
                    End If
                End If

                ' UNIQUEIDENTIFIER OUTPUT named "preturn"
                Dim pOut As New SqlParameter("preturn", SqlDbType.UniqueIdentifier)
                pOut.Direction = ParameterDirection.Output
                cmd.Parameters.Add(pOut)

                cmd.ExecuteNonQuery()

                If Not (cmd.Parameters("preturn").Value Is DBNull.Value OrElse cmd.Parameters("preturn").Value Is Nothing) Then
                    ret_val = DirectCast(cmd.Parameters("preturn").Value, Guid)
                End If
            End Using

        Catch ex As Exception
            ' Optional: log ex.Message; returning Nothing keeps signature simple
            ret_val = Nothing
        Finally
            mClose_DB()
        End Try

        Return ret_val
    End Function
    Public Function mExecProcReturnValueString(ByVal sp_name As String,
                                           Optional ByVal prmArray() As SqlParameter = Nothing,
                                           Optional ByVal values() As String = Nothing) As String
        Dim ret_val As String = Nothing

        Try
            mOpen_DB()

            Using cmd As New SqlCommand(sp_name, sql_conn)
                cmd.CommandType = CommandType.StoredProcedure

                ' Add input parameters (do not touch output ones)
                If prmArray IsNot Nothing Then
                    cmd.Parameters.AddRange(prmArray)

                    ' If you pass a parallel values() array, only seed INPUT / INPUTOUTPUT params
                    If values IsNot Nothing AndAlso values.Length = prmArray.Length Then
                        For i As Integer = 0 To prmArray.Length - 1
                            Dim p = cmd.Parameters(i)
                            If p.Direction = ParameterDirection.Input OrElse p.Direction = ParameterDirection.InputOutput Then
                                p.Value = If(values(i), DBNull.Value)
                            End If
                        Next
                    End If
                End If

                ' Add the NVARCHAR(MAX) OUTPUT parameter (make sure name matches your SP!)
                Dim pOut As New SqlParameter("preturn", SqlDbType.NVarChar, -1) ' -1 = MAX
                pOut.Direction = ParameterDirection.Output
                cmd.Parameters.Add(pOut)

                cmd.ExecuteNonQuery()

                ret_val = If(cmd.Parameters("preturn").Value Is DBNull.Value,
                         Nothing,
                         CStr(cmd.Parameters("preturn").Value))
            End Using
        Catch ex As Exception
            ret_val = ex.Message
        Finally
            mClose_DB()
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

    Public Sub mClose_DB()
        ' Before: only closed when State = Open, so a broken connection was never disposed
        If sql_conn IsNot Nothing Then
            Try
                sql_conn.Close()
            Finally
                sql_conn.Dispose()
                sql_conn = Nothing
            End Try
        End If
    End Sub

    Public Function mExecProcDt(ByVal sp_name As String, Optional ByVal prmArray() As SqlParameter = Nothing, Optional ByVal values() As String = Nothing) As DataTable
        Dim ds As New DataSet
        Try
            mOpen_DB()
            sql_command = New SqlCommand(sp_name, sql_conn)
            With sql_command
                .CommandType = CommandType.StoredProcedure
                If Not prmArray Is Nothing Then
                    For j As Integer = 0 To prmArray.Length - 1
                        .Parameters.Add(prmArray(j)).Value = values(j)
                    Next j
                End If
                .ExecuteNonQuery()          ' unchanged (see FIX-double-query.md)
            End With
            Using myDataAdapter As New SqlDataAdapter(sql_command)
                myDataAdapter.Fill(ds)
            End Using
        Finally
            Me.mClose_DB()
        End Try
        Return ds.Tables(0)
    End Function

    Public Function mExecProcDs(ByVal sp_name As String, Optional ByVal prmArray() As SqlParameter = Nothing, Optional ByVal values() As String = Nothing) As DataSet
        Dim ds As New DataSet
        Try
            mOpen_DB()
            sql_command = New SqlCommand(sp_name, sql_conn)
            With sql_command
                .CommandType = CommandType.StoredProcedure
                If Not prmArray Is Nothing Then
                    For j As Integer = 0 To prmArray.Length - 1
                        .Parameters.Add(prmArray(j)).Value = values(j)
                    Next j
                End If
                .ExecuteNonQuery()          ' unchanged (see FIX-double-query.md)
            End With
            Using myDataAdapter As New SqlDataAdapter(sql_command)
                myDataAdapter.Fill(ds)
            End Using
        Finally
            Me.mClose_DB()
        End Try
        Return ds
    End Function

    Public Function mExecProcNoParam(ByVal sp_name As String) As String
        Dim ret_val As String = ""
        Try
            mOpen_DB()
            sql_command = New SqlCommand(sp_name, sql_conn)
            sql_command.CommandType = CommandType.StoredProcedure
            ret_val = sql_command.ExecuteNonQuery
        Finally
            mClose_DB()
        End Try
        Return ret_val
    End Function

    ' Not called anywhere today. Same behaviour as before, plus the Finally.
    ' (It reads the return value before the reader is closed, so it always
    '  returns "". Fix that only if something starts using it.)
    Public Function mExecProcNoParamReturn(ByVal sp_name As String) As String
        Dim ret_val As String = ""
        mClose_DB()
        Try
            mOpen_DB()
            sql_command = New SqlCommand(sp_name, sql_conn)
            sql_command.CommandType = CommandType.StoredProcedure
            Dim retValParam As New SqlParameter("@RETURN_VALUE", SqlDbType.Int)
            retValParam.Direction = ParameterDirection.ReturnValue
            sql_command.Parameters.Add(retValParam)
            Dim reader As SqlDataReader = sql_command.ExecuteReader()
            ret_val = Convert.ToString(retValParam.Value)
        Finally
            mClose_DB()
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
End Class