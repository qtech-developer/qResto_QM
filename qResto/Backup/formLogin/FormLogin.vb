Imports Codes
Imports GlobalVariables
Public Class FormLogin
    Public user_id, user_full_name As String
    Dim rules As New LoginCodes
    Dim rules_computer_settings As New ComputerSettingsCodes
    Dim rules_ftp As New FTPCodes
    Private Sub btnLogin_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnLogin.Click
        mGlobalVariables.mCutOffDate = Nothing
        status = False
        Dim tempDT As DataTable = rules_computer_settings.mSelectComputerSettings("")
        If tempDT.Rows.Count > 0 Then
            mGlobalVariables.mCutoffHour = tempDT.Rows(0)("cutoff_hour")
            mGlobalVariables.mCutoffDay = tempDT.Rows(0)("cutoff_day")
            mGlobalVariables.mCutoffStart = CDate(tempDT.Rows(0)("cutoff_start")).TimeOfDay
            mGlobalVariables.mCutoffEnd = CDate(tempDT.Rows(0)("cutoff_end")).TimeOfDay
            mGlobalVariables.mSendViaFTP = tempDT.Rows(0)("send_via_ftp")
            mGlobalVariables.mMall = tempDT.Rows(0)("mall")
            mGlobalVariables.mPrinter = tempDT.Rows(0)("printer")
            mGlobalVariables.mPrintProcessSummary = tempDT.Rows(0)("print_process_summary")
        End If
        Dim dt As DataTable = rules.mCheckLogin(txtUsername.Text, txtPassword.Text)
        If dt.Rows.Count > 0 Then
            mGlobalVariables.mServerIPAddress = rules_computer_settings.mGetServerIPAddress()
            mGlobalVariables.mHostPing = rules_ftp.mGetHostPingAddress()
            LoginVariables.mUserID = dt.Rows(0)(0).ToString
            LoginVariables.mUserFullName = dt.Rows(0)(1).ToString
            mGlobalVariables.mOverride = dt.Rows(0)(2).ToString
            mGlobalVariables.mUserID = dt.Rows(0)(0).ToString
            mGlobalVariables.mUserName = dt.Rows(0)(1).ToString
            mGlobalVariables.mIsCashier = dt.Rows(0)("cashier").ToString
            Dim temp_dt As DataTable = rules.mGetOpenCutoff
            If temp_dt.Rows.Count > 0 Then
                mGlobalVariables.mCutOffDate = temp_dt.Rows(0)("date")
                mGlobalVariables.mExpectedCutoffEnd = IIf(mGlobalVariables.mCutoffStart >= mGlobalVariables.mCutoffEnd, DateAdd(DateInterval.Day, 1, mGlobalVariables.mCutOffDate) + mGlobalVariables.mCutoffEnd, mGlobalVariables.mCutOffDate + mGlobalVariables.mCutoffEnd)
                If mGlobalVariables.mCutoffHour = True Then
                    If Date.Now > mGlobalVariables.mExpectedCutoffEnd Then
                        MsgBox("Previous day's EOD was not performed", MsgBoxStyle.Information, "Login")
                        mGlobalVariables.mShiftID = 0
                    Else
                        insertUserLogin()
                        status = True
                    End If
                Else
                    insertUserLogin()
                    status = True
                End If
            Else
                If rules.mIsClosedCutoff = 0 Then
                    mGlobalVariables.mExpectedCutoffEnd = IIf(mGlobalVariables.mCutoffStart >= mGlobalVariables.mCutoffEnd, DateAdd(DateInterval.Day, 1, Date.Today) + mGlobalVariables.mCutoffEnd, Date.Today + mGlobalVariables.mCutoffEnd)
                    mGlobalVariables.mExpectedCutoffStart = Date.Today + mGlobalVariables.mCutoffStart
                    If mGlobalVariables.mCutoffHour = True Then
                        If Date.Now <= mGlobalVariables.mExpectedCutoffStart Then
                            MsgBox("Transaction for this day cannot be started wait until " & mGlobalVariables.mExpectedCutoffStart, MsgBoxStyle.Information, "qResto")
                            mGlobalVariables.mShiftID = 0
                        Else
                            Dim a As Integer = MsgBox("Do you want to start the transaction for this day?", MsgBoxStyle.YesNo)
                            If a = MsgBoxResult.Yes Then
                                Dim result_insert As String = rules.mInsertCutoff()
                                temp_dt = rules.mGetOpenCutoff
                                If temp_dt.Rows.Count > 0 Then
                                    mGlobalVariables.mCutOffDate = temp_dt.Rows(0)("date")
                                End If
                                insertUserLogin()
                                status = True
                            Else
                                status = False
                            End If
                        End If
                    Else
                        Dim a As Integer = MsgBox("Do you want to start the transaction for this day?", MsgBoxStyle.YesNo)
                        If a = MsgBoxResult.Yes Then
                            Dim result_insert As String = rules.mInsertCutoff()
                            temp_dt = rules.mGetOpenCutoff
                            If temp_dt.Rows.Count > 0 Then
                                mGlobalVariables.mCutOffDate = temp_dt.Rows(0)("date")
                            End If
                            insertUserLogin()
                            status = True
                        Else
                            status = False
                        End If

                    End If

                Else
                    MsgBox("Sales for this day is already closed.", MsgBoxStyle.Information, "Login")
                    mGlobalVariables.mShiftID = 0
                End If
            End If

            Me.Close()
        Else
            MsgBox("Invalid username or password", MsgBoxStyle.Critical, "Login")
        End If
    End Sub
    Private status As Boolean
    Public Property formstatus() As Boolean
        Get
            Return status
        End Get
        Set(ByVal value As Boolean)
            status = value
        End Set
    End Property
    Private Sub insertUserLogin()
        mGlobalVariables.mShiftID = rules.mGetShiftID(mGlobalVariables.mUserID)
        If mGlobalVariables.mShiftID = 0 Then
            If MsgBox("Do you want to start your shift?", MsgBoxStyle.YesNo, "Login") = MsgBoxResult.Yes Then
                Dim result As String = rules.mInsertLogin(mGlobalVariables.mUserID)
                If result = 0 Then
                    Dim formInitialMoney As New Login.InitialMoney
                    formInitialMoney.ShowDialog()
                End If
                mGlobalVariables.mShiftID = rules.mGetShiftID(mGlobalVariables.mUserID)
            End If
        End If
       

    End Sub
    Private Sub Login_Shown(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Shown
        txtUsername.Focus()
    End Sub

    Private Sub btnCancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCancel.Click
        Process.GetCurrentProcess.Kill()
    End Sub

    Private Sub btnCloseButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCloseButton.Click
        Process.GetCurrentProcess.Kill()
    End Sub
   
End Class