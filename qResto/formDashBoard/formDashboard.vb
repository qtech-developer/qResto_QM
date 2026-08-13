Imports Codes
Imports CommonFunction
Imports System.Windows.Forms
Imports System.Drawing
Imports GlobalVariables
Imports System.IO.Ports
Imports CommonControls
Imports Ordering
Imports WaitersCode
Imports Tables
Imports PoleDisplay
Imports System.Net.NetworkInformation
Imports Payment

Public Class formDashboard
    Dim category_id As Integer = 0
    Dim status_id As Integer = 0
    Dim rules_Table As New TablesCodes
    Dim rules_TableCategory As New TableCategoryCodes
    Dim rules_computerSettings As New ComputerSettingsCodes
    Dim rules_dashboard As New DashboardCodes
    Dim pole_display As New PoleDisplayCodes
    Private Sub load_TableCategory()
        tblCategory.Controls.Clear()
        tblCategory.ColumnStyles.Clear()
        tblCategory.ColumnCount = tblcolumn()
        tblCategory.RowCount = 1
        Dim dt As DataTable = rules_TableCategory.mSelectTableCategory("")
        For a As Integer = 0 To tblcolumn()
            tblCategory.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        Next
        For a As Integer = 0 To dt.Rows.Count - 1
            Dim myButton = New Button()
            myButton.Name = dt.Rows(a)("id").ToString
            myButton.Text = dt.Rows(a)("name")
            myButton.Width = 120
            myButton.Height = 80
            myButton.ForeColor = Color.White
            myButton.FlatStyle = FlatStyle.Flat
            myButton.TextAlign = ContentAlignment.MiddleCenter
            myButton.BackColor = Color.DarkGreen
            myButton.Cursor = Cursors.Hand
            myButton.Font = New Font(myButton.Font.FontFamily(), 10, myButton.Font.Style)
            myButton.Location = New System.Drawing.Point(15, 15)
            AddHandler myButton.Click, AddressOf buttonTableCategory_click
            tblCategory.Controls.Add(myButton)
        Next
    End Sub
    Private Sub buttonTableCategory_click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Dim button As Button = DirectCast(sender, Button)
        category_id = button.Name
        status_id = 0
        load_Table(button.Name, status_id)
    End Sub
    Private Sub load_Table(ByVal category_id As Integer, ByVal status_id As Integer)
        tblTables.Controls.Clear()
        tblTables.ColumnStyles.Clear()
        tblTables.ColumnCount = tblcolumn()
        tblTables.RowCount = 1

        Dim dt As DataTable = rules_dashboard.mSelectTableDashboard(category_id, status_id)
        For a As Integer = 0 To tblcolumn()
            tblTables.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        Next
        For a As Integer = 0 To dt.Rows.Count - 1
            Dim myButton = New qButtonTables()
            myButton.Name = dt.Rows(a)("id").ToString
            myButton.Text = dt.Rows(a)("name")
            myButton.Tag = dt.Rows(a)("status")
            myButton.TableName = dt.Rows(a)("name")
            myButton.Width = 120
            myButton.Height = 80
            myButton.ForeColor = Color.White
            myButton.FlatStyle = FlatStyle.Flat
            myButton.TextAlign = ContentAlignment.MiddleCenter
            myButton.TransactionID = dt.Rows(a)("transaction_id").ToString
            If dt.Rows(a)("status") = 0 Then
                myButton.BackColor = Color.DarkGreen
            ElseIf dt.Rows(a)("status") = 1 Then
                myButton.BackColor = Color.Red
                myButton.Text = dt.Rows(a)("name") & vbNewLine & "Trans. #: " & dt.Rows(a)("transaction_id") & vbNewLine & IIf(dt.Rows(a)("time_in_hour") = 0, "", dt.Rows(a)("time_in_hour") & " h ") & dt.Rows(a)("time_in_minutes") & " m"
            ElseIf dt.Rows(a)("status") = 2 Then
                myButton.BackColor = Color.Orange
                myButton.Text = dt.Rows(a)("name") & vbNewLine & "Trans. #: " & dt.Rows(a)("transaction_id") & vbNewLine & IIf(dt.Rows(a)("time_in_hour") = 0, "", dt.Rows(a)("time_in_hour") & " h ") & dt.Rows(a)("time_in_minutes") & " m"
            ElseIf dt.Rows(a)("status") = 3 Then
                myButton.BackColor = Color.Blue
                myButton.Text = dt.Rows(a)("name")
            ElseIf dt.Rows(a)("status") = 4 Then
                myButton.BackColor = Color.WhiteSmoke
                myButton.Text = dt.Rows(a)("name")
            End If
            myButton.Cursor = Cursors.Hand
            myButton.Font = New Font(myButton.Font.FontFamily(), 10, myButton.Font.Style)
            myButton.Location = New System.Drawing.Point(15, 15)
            AddHandler myButton.Click, AddressOf buttonTable_click
            tblTables.Controls.Add(myButton)
        Next
    End Sub
    Private Sub buttonTable_click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        timerRefresh.Enabled = False
        Dim button As qButtonTables = DirectCast(sender, Button)
        mGlobalVariables.mTableID = button.Name
        mGlobalVariables.mTableName = button.TableName
        mGlobalVariables.mTransactionID = button.TransactionID
        If button.Tag = 0 Then
            Dim tempDT As DataTable = rules_computerSettings.mSelectComputerSettings("")
            If tempDT.Rows(0)("waiters_kiosk") = True Then
                Dim frm As New FormWaitersCode
                If frm.ShowDialog(Me) = System.Windows.Forms.DialogResult.OK Then
                    Dim frmOrdering As New FoodOrdering
                    frmOrdering.ShowDialog()
                End If
            Else
                mGlobalVariables.mWaiterID = 1
                mGlobalVariables.mWaiterName = "Admin"
                mGlobalVariables.mWaiterIsSupervisor = True
                mGlobalVariables.mCustomerCount = 1
                Dim frmOrdering As New FoodOrdering
                frmOrdering.ShowDialog()
            End If

        ElseIf button.Tag = 1 Then
            Dim frm As New FormTableTransaction
            frm.ShowDialog()
        ElseIf button.Tag = 2 Then
            Dim frm As New FormTableTransaction
            frm.ShowDialog()
        End If
        load_Table(category_id, status_id)
        timerRefresh.Enabled = True
    End Sub

    Private Sub formDashboard_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing
        pole_display.PoleDisplayMessage("**Close Counter**", "Next Counter Please")
    End Sub

    Private Sub Dashboard_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        pole_display.PoleDisplayMessage("**Next Customer**", "")
        load_TableCategory()
        load_Table(0, 0)
        mGlobalVariables.mPrintORHeaderFirst = rules_computerSettings.mGetPrintORHeaderFirst
        BackgroundWorker1.RunWorkerAsync()
    End Sub
    Private Function tblcolumn() As Integer
        Dim col As Integer = 1
        Dim dt As DataTable = rules_computerSettings.mSelectComputerSettings("")
        If dt.Rows.Count > 0 Then
            col = dt.Rows(0)("col")
        End If
        Return col
    End Function
    Private Sub timerRefresh_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles timerRefresh.Tick
        load_Table(category_id, status_id)
    End Sub
#Region "Server Network"
    Private Sub TimerPingServer_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TimerPingServer.Tick
        If Not BackgroundWorker1.IsBusy Then
            BackgroundWorker1.RunWorkerAsync()
        End If
    End Sub
    Private Sub BackgroundWorker1_DoWork(ByVal sender As System.Object, ByVal e As System.ComponentModel.DoWorkEventArgs) Handles BackgroundWorker1.DoWork
        If rules_computerSettings.IsServerOnline = True Then
            mGlobalVariables.mIsServerOnline = True
        Else
            mGlobalVariables.mIsServerOnline = False
        End If
    End Sub

    Private Sub BackgroundWorker1_RunWorkerCompleted(ByVal sender As Object, ByVal e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles BackgroundWorker1.RunWorkerCompleted
        If mGlobalVariables.mIsServerOnline = True Then
            lblNetworkStatus.Text = "ONLINE"
            'Dim result As String = rules.mInsertTransactionToServer
        Else
            lblNetworkStatus.Text = "OFFLINE"
        End If
    End Sub
    Public Sub NetworkStatus()
        AddHandler NetworkChange.NetworkAvailabilityChanged, AddressOf AddressChangedCallback
    End Sub 'Main
    Private Sub AddressChangedCallback(ByVal sender As Object, ByVal e As NetworkAvailabilityEventArgs)
        BackgroundWorker1.RunWorkerAsync()
    End Sub

    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click
        category_id = 0
        status_id = 0
        load_Table(0, status_id)
    End Sub

    Private Sub PictureBox2_Click(sender As Object, e As EventArgs) Handles PictureBox2.Click
        category_id = 0
        status_id = 1
        load_Table(category_id, status_id)
    End Sub

    Private Sub PictureBox3_Click(sender As Object, e As EventArgs) Handles PictureBox3.Click
        category_id = 0
        status_id = 2
        load_Table(category_id, status_id)
    End Sub
#End Region
End Class