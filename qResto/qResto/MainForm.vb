Imports CommonFunction
Imports DBSettings
Imports Login
Imports CompanyProfile
Imports Codes
Imports User
Imports SoftwareLocker
Imports MenuCategory
Imports Location
Imports MenuItem
Imports MenuUnit
Imports DashBoard
Imports ComputerSettings
Imports CustomDiscount
Imports SpecialDiscount
Imports Inventory
Imports Tables
Imports WaitersCode
Imports Customer
Imports BIR
Imports GlobalVariables
Imports Reports
Imports Void
Imports PoleDisplay
Imports BackupDatabase
Imports StarMall
Imports CashBox
Imports WindowsKey
Imports System.Net.NetworkInformation
Imports AccountReceivable
Imports System.Drawing.Printing

Public Class MainForm
    Dim rules As New UserCodes

    Dim loginVariables As New LoginVariables
    Dim companyProfile As New CompanyProfileCodes
    Dim CompanyProfile_codes As New CompanyProfileCodes
    Dim rules_user As New UserCodes
    Dim rules_dashboard As New DashboardCodes
    Dim rules_BIR As New BIRCodes
    Dim rules_login As New LoginCodes
    Dim rules_zreading As New ZReadingCodes
    Dim pole_display As New PoleDisplayCodes
    Dim rules_yreading As New YReadingCodes
    Dim rules_POSReset As New POSResetCodes
    Dim rules_computer_settings As New ComputerSettingsCodes
    Dim rules_uploadingofsales As New StarMallSettingsCodes
    Dim rules_ftp As New FTPCodes

    Public Const eClear As String = Chr(27) + "@"
    Public Const eCentre As String = Chr(27) + Chr(97) + "1"
    Public Const eLeft As String = Chr(27) + Chr(97) + "0"
    Public Const eRight As String = Chr(27) + Chr(97) + "2"
    Public Const eDrawer As String = eClear + Chr(27) + "p" + Chr(0) + ".}"
    Public Const eCut As String = Chr(27) + "i" + vbCrLf
    Public Const eSmlText As String = Chr(27) + "!" + Chr(1)
    Public Const eNmlText As String = Chr(27) + "!" + Chr(0)
    Public Const eInit As String = eNmlText + Chr(13) + Chr(27) + "c6" + Chr(1) + Chr(27) + "R3" + vbCrLf
    Public Const eBigCharOn As String = Chr(27) + "!" + Chr(56)
    Public Const eBigCharOff As String = Chr(27) + "!" + Chr(0)

    Private prn As New RawPrinterHelper
    Private Sub getTime()
        Dim time As DateTime = Now
        lblTime.Text = time.ToLongTimeString
        Dim dater As DateTime = Now
        lblDate.Text = dater.ToLongDateString
    End Sub

    Private Sub MainForm_FormClosed(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosedEventArgs) Handles Me.FormClosed
        End
    End Sub

    Private Sub MainForm_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles Me.KeyDown
        If e.Shift AndAlso e.Alt AndAlso e.KeyCode = Keys.Z Then
            Dim temp_dt As DataTable = rules_login.mGetOpenCutoff
            If temp_dt.Rows.Count > 0 Then
                Dim employee_name As String = ""
                Dim dt_user_withtransaction As DataTable = rules_zreading.mGetUserWithTrasaction
                If dt_user_withtransaction.Rows.Count > 0 Then
                    For a As Integer = 0 To dt_user_withtransaction.Rows.Count - 1
                        employee_name = employee_name & dt_user_withtransaction.Rows(a)("name") & Environment.NewLine
                    Next
                    MsgBox("Transaction for this day cannot be close. Some users are not yet log out in the system" & Environment.NewLine & employee_name, MsgBoxStyle.Exclamation, "Resto")
                Else
                    Dim a As Integer = MsgBox("Do you want to close the transaction for this cutoff?", MsgBoxStyle.YesNoCancel)
                    If a = vbYes Then
                        PrintZReading()
                    Else
                        Dim frm As New FormZReadingReview
                        frm.ShowDialog()
                    End If
                End If
            Else
                Dim frm As New FormZReadingReview
                frm.ShowDialog()
            End If


        ElseIf e.Shift AndAlso e.Alt AndAlso e.KeyCode = Keys.Y Then
            If mGlobalVariables.mShiftID = 0 Then
                If rules_yreading.mCheckYReading() = 0 Then
                    Dim frm As New FormYReading
                    frm.ShowDialog()
                Else
                    MsgBox("Your Y Reading is already been printed.", MsgBoxStyle.Information, "qResto")
                End If
            Else
                MsgBox("You are currently on a shift please log out first", MsgBoxStyle.Exclamation, "YReading")
            End If
        ElseIf e.Shift AndAlso e.Alt AndAlso e.KeyCode = Keys.B Then
            Dim frmBIR As New FormBIRLogin
            frmBIR.ShowDialog()
            If frmBIR.DialogResult = System.Windows.Forms.DialogResult.OK Then
                Dim frm As New FormBIR
                frm.ShowDialog()
            End If
        ElseIf e.Shift AndAlso e.Alt AndAlso e.KeyCode = Keys.R Then
            If MsgBox("Are you sure you want to reset the OR?", MsgBoxStyle.YesNo, "Reset") = MsgBoxResult.Yes Then
                Dim frmBIR As New FormBIRLogin
                frmBIR.ShowDialog()
                If frmBIR.DialogResult = System.Windows.Forms.DialogResult.OK Then
                    Dim reset_result As String = rules_POSReset.mInsertPOSReset
                End If
            End If
        ElseIf e.Alt AndAlso e.KeyCode = Keys.Tab Then

        End If
    End Sub
    Private Sub PrintZReading()
        Dim frm As New FormZReport
        frm.ShowDialog()
        check_dates_without_sales()
        login()
    End Sub
    Private Sub Form1_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        mGlobalVariables.mIsVat = rules_BIR.mGetisVatReg
        'InitializingForm.ShowDialog()
        getTime()
        ' WindowsKey.Enable()
    End Sub
    Private Sub Form1_Shown(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Shown
        lblCompanyName.Text = CompanyProfile_codes.mGetCompanyName
        login()
        'Dim dt As DataTable = rules_uploadingofsales.mGetDateWithoutSales
        'If dt.Rows.Count > 0 Then
        '    'btnMain.Enabled = False
        '    'btnVoidOR.Enabled = False
        '    'btnCashBox.Enabled = False
        '    'btnReceipt.Enabled = False
        '    'lblLogout.Visible = False
        'Else
        If mGlobalVariables.mShiftID = 0 Then
            btnMain.Enabled = False
            btnVoidOR.Enabled = False
            btnCashBox.Enabled = False
            btnReceipt.Enabled = False
            lblLogout.Visible = False
        Else
            btnMain.Enabled = True
            btnVoidOR.Enabled = True
            btnCashBox.Enabled = True
            btnReceipt.Enabled = True
            lblLogout.Visible = True
        End If
        'End If
        TimerCutoff.Enabled = True
    End Sub

    Private Sub btnCompanyProfile_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCompanyProfile.Click
        Dim frm As New formCompanyProfile
        frm.ShowDialog()
    End Sub
    Private dragging As Boolean
    Private beginX, beginY As Integer
    Private Sub QTableLayoutPanel1_MouseDown(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles QTableLayoutPanel1.MouseDown
        dragging = True
        beginX = e.X
        beginY = e.Y
    End Sub

    Private Sub QTableLayoutPanel1_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles QTableLayoutPanel1.MouseMove
        If dragging = True Then
            QTableLayoutPanel1.Location = New Point(QTableLayoutPanel1.Location.X + e.X - beginX, 64)
            Me.Refresh()
        End If
    End Sub

    Private Sub QTableLayoutPanel1_MouseUp(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles QTableLayoutPanel1.MouseUp
        dragging = False
    End Sub
    Public Sub load_access()
        Dim dt As DataTable = rules.mGetUserAccessModule(LoginVariables.mUserID)
        For a As Integer = 0 To dt.Rows.Count - 1
            Me.QTableLayoutPanel1.Controls(dt.Rows(a)("control_name").ToString).Enabled = dt.Rows(a)("is_used")
        Next
    End Sub
    Private Sub btnSystemUser_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSystemUser.Click
        Dim frm As New FormUser
        frm.ShowDialog()
    End Sub
    Private Sub btnRegister_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnRegister.Click
        Dim frm As New Register
        frm.ShowDialog()
    End Sub
    Private Sub btnUserAccess_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnUserAccess.Click
        Dim frm As New UserAccess
        frm.ShowDialog()
    End Sub
    Private Sub btnUserAccount_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnUserAccount.Click
        Dim frm As New UserAccount
        frm.ShowDialog()
    End Sub
    Private Sub timerDateTime_Tick(ByVal sender As Object, ByVal e As System.EventArgs) Handles timerDateTime.Tick
        getTime()
        'Application.DoEvents()
    End Sub
    Private Sub btnMenuCategory_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnMenuCategory.Click
        Dim frm As New FormMenuCategory
        frm.ShowDialog()
    End Sub
    Private Sub btnLocation_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnLocation.Click
        Dim frm As New MenuLocation
        frm.ShowDialog()
    End Sub
    Private Sub btnItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnMenu.Click
        Dim frm As New FormMenuItem
        frm.ShowDialog()
    End Sub

    Private Sub btnUnit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnUnit.Click
        Dim frm As New FormMenuUnit
        frm.ShowDialog()
    End Sub
    Private Sub btnMain_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnMain.Click
        TimerUploadingOfSales.Enabled = False
        Dim frm As New formDashboard
        frm.ShowDialog()
        TimerUploadingOfSales.Enabled = True
        TimerAlarm.Enabled = True
    End Sub

    Private Sub btnComputerSettings_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnComputerSettings.Click
        Dim frm As New formComputerSettings
        frm.ShowDialog()
    End Sub

    Private Sub btnCustomDiscount_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCustomDiscount.Click
        Dim frm As New formCustomDiscount
        frm.ShowDialog()
    End Sub
    Private Sub btnSpecialDiscount_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSpecialDiscount.Click
        Dim frm As New FormSpecialDiscount
        frm.ShowDialog()
    End Sub

    Private Sub lblLogout_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles lblLogout.LinkClicked
        If MsgBox("Are you sure you want to logout?", MsgBoxStyle.YesNo, "Logout") = MsgBoxResult.Yes Then
            Dim frmInventoryCutoff As New FormInventoryCutoff
            frmInventoryCutoff.ShowDialog()
            Dim frmXReading As New FormXReport
            frmXReading.ShiftID = mGlobalVariables.mShiftID
            frmXReading.ShowDialog()
            'Printing.PrintYReading()
            Dim result As String = rules_user.mLogout(mGlobalVariables.mShiftID)
            If result > 0 Then
                login()
            Else
                MsgBox(result, MsgBoxStyle.Critical, "qHars")
            End If
        End If

    End Sub
    Private Sub login()
        TimerUploadingOfSales.Enabled = False
        Dim frm As New FormLogin
        frm.ShowDialog()
        lblUser.Text = "User: " & mGlobalVariables.mUserName
        load_access()
        If mGlobalVariables.mShiftID = 0 Then
            lblLogout.Visible = False
            btnMain.Enabled = False
            btnVoidOR.Enabled = False
            btnCashBox.Enabled = False
            btnReceipt.Enabled = False
        Else
            lblLogout.Visible = True
            btnMain.Enabled = True
            btnVoidOR.Enabled = True
            btnCashBox.Enabled = True
            btnReceipt.Enabled = True
        End If
        TimerUploadingOfSales.Enabled = True
    End Sub

    Private Sub btnDelivery_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDelivery.Click
        Dim frm As New FormInventoryDelivery
        frm.ShowDialog()
    End Sub


    Private Sub btnRoomCategory_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnTableCategory.Click
        Dim frm As New FormTableCategory
        frm.ShowDialog()
    End Sub

    Private Sub btnRoom_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnTables.Click
        Dim frm As New FormTables
        frm.ShowDialog()
    End Sub

    Private Sub btnRoomAccommodation_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnWaiters.Click
        Dim frm As New FormWaiters
        frm.ShowDialog()
    End Sub
    Private Sub btnCustomer_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCustomer.Click
        Dim frm As New FormCustomer
        frm.AddNew = False
        frm.ShowDialog()
    End Sub

    Private Sub btnBIR_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnBIR.Click
        Dim frm As New FormBIR
        frm.ShowDialog()
    End Sub

    Private Sub btnSalesSUmmary_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSalesSummary.Click
        Dim frm As New SalesSummary
        frm.ShowDialog()
    End Sub

    Private Sub btnMenuSales_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnMenuSales.Click
        Dim frm As New MenuOrdering
        frm.ShowDialog()
    End Sub

    Private Sub btnTopNMenus_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnTopNMenus.Click
        Dim frm As New TopNMenu
        frm.ShowDialog()
    End Sub

    Private Sub btnProfit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnProfit.Click
        Dim frm As New FormProfit
        frm.ShowDialog()
    End Sub

    Private Sub btnReceipt_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnReceipt.Click
        Dim frm As New FormReceipt
        frm.ShowDialog()
    End Sub

    Private Sub btnCreditCard_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCreditCard.Click
        Dim frm As New CreditCard
        frm.ShowDialog()
    End Sub

    Private Sub btnCheque_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Dim frm As New Cheque
        frm.ShowDialog()
    End Sub

    Private Sub btnPersonalCredit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnPersonalCredit.Click
        Dim frm As New PersonalCredit
        frm.ShowDialog()
    End Sub

    Private Sub btnVoid_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnVoid.Click
        Dim frm As New VoidedOrder
        frm.ShowDialog()
    End Sub

    Private Sub btnDetailedPerOR_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDetailedPerOR.Click
        Dim frm As New FormDetailedPerOR
        frm.ShowDialog()
    End Sub

    Private Sub btnSeniorCitizen_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSeniorCitizen.Click
        Dim frm As New FormSCReport
        frm.ShowDialog()
    End Sub

    Private Sub btnDailySales_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDailySales.Click
        Dim frm As New FormDailySales
        frm.ShowDialog()
    End Sub

    Private Sub btnPWD_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnPWD.Click
        Dim frm As New FormPWDDiscount
        frm.ShowDialog()
    End Sub

    Private Sub btnESales_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnESales.Click
        Dim frm As New FormESales
        frm.ShowDialog()
    End Sub

    Private Sub btnVoidOR_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnVoidOR.Click
        Dim frm As New FormVoid
        frm.ShowDialog()
    End Sub

    Private Sub btnVoidTransaction_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnVoidTransaction.Click
        Dim frm As New FormVoidTransactions
        frm.ShowDialog()
    End Sub


    Private Sub btnBIRSalesSummary_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnBIRSalesSummary.Click
        Dim frm As New FormDailySalesSummaryBIR
        frm.ShowDialog()
    End Sub

    Private Sub btnSupplier_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSupplier.Click
        Dim frm As New FormSupplier
        frm.ShowDialog()
    End Sub

    Private Sub btnStockValue_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnStockValue.Click
        Dim frm As New FormStockValue
        frm.ShowDialog()
    End Sub

    Private Sub btnEJournal_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnEJournal.Click
        Dim frm As New FormEJournal
        frm.ShowDialog()
    End Sub

    Private Sub btnStock_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnStock.Click
        Dim frm As New FormCurrentStock
        frm.ShowDialog()
    End Sub

    Private Sub btnInventoryItems_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnInventoryItems.Click
        Dim frm As New FormInventoryItems
        frm.ShowDialog()
    End Sub

    Private Sub btnMenuIngredients_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnMenuIngredients.Click
        Dim frm As New FormMenuIngredients
        frm.ShowDialog()
    End Sub

    Private Sub btnInventoryDetailedReport_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnInventoryDetailedReport.Click
        Dim frm As New FormInventoryDetailedReport
        frm.ShowDialog()
    End Sub

    Private Sub btnInventoryCurrentStockReport_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnInventoryCurrentStockReport.Click
        Dim frm As New FormInventoryCurrentStock
        frm.ShowDialog()
    End Sub

    Private Sub btnInventoryStockValueReport_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnInventoryStockValueReport.Click
        Dim frm As New FormInventoryStockValue
        frm.ShowDialog()
    End Sub

    Private Sub btnInventoryDeliveryReport_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnInventoryDeliveryReport.Click
        Dim frm As New FormInventoryDeliveryReport
        frm.ShowDialog()
    End Sub

    Private Sub btnDailyGrossSales_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDailyGrossSales.Click
        Dim frm As New FormDailyGrossSales
        frm.ShowDialog()
    End Sub

    Private Sub btnComparativeSales_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnComparativeSales.Click
        Dim frm As New FormComparativeSales
        frm.ShowDialog()
    End Sub

    Private Sub btnAuditTrail_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAuditTrail.Click
        Dim frm As New FormAuditTrail
        frm.ShowDialog()
    End Sub

    Private Sub btnRestoreDatabase_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnRestoreDatabase.Click
        MsgBox("Please contact system administrator", MsgBoxStyle.Exclamation, "Restore database")
    End Sub

    Private Sub btnBackUpDatabase_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnBackUpDatabase.Click
        Dim frm As New FormBackupDatabase
        frm.ShowDialog()
    End Sub

    Private Sub btnDailyTransactionCount_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDailyTransactionCount.Click
        Dim frm As New FormDailyTransactionCountReport
        frm.ShowDialog()
    End Sub

    Private Sub btnPerItemReport_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnPerItemReport.Click
        Dim frm As New FormPerItemReport
        frm.ShowDialog()
    End Sub

    Private Sub btnStarMallSettings_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnStarMallSettings.Click
        Dim frm As New FormStarMallSettings
        frm.ShowDialog()
    End Sub

    Private Sub btnMallReport_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnMallReport.Click
        Dim frm As New FormStarMallSalesReport
        frm.ShowDialog()
    End Sub

    Private Sub btnCashBox_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCashBox.Click
        'StartPrint()

        'Print(eInit + eCentre + "Shop")
        'Print("Telephone")
        'Print("Web Address")
        'Print("Email Address")
        'Print("VAT Reg No:123 4567 89" + eLeft)
        'PrintDashes()
        'Print(eSmlText + "Tea                                          T1   6.00")
        'PrintDashes()
        'Print(eSmlText + "                                         Total:   6.00")
        'Print("                                     Paid Cash:   6.00")
        'Print(eCentre + "Thank You For Your Support!" + eLeft)
        'Print(vbLf + vbLf + vbLf + vbLf + vbLf + eCut + eDrawer)

        'EndPrint()

        StartPrint()
        'Print(eCentre + "Thank You For Your Support!" + eLeft)
        Print(eDrawer)
        EndPrint()
        Dim frm As New FormCashBox
        frm.ShowDialog()
    End Sub
    Private PrintBuffer As String
    Public Sub StartPrint()
        PrintBuffer = ""
        Dim settings As New PrinterSettings()
        prn.OpenPrint(settings.PrinterName)
    End Sub
    Public Sub Print(Line As String)
        Dim settings As New PrinterSettings()
        prn.SendStringToPrinter(settings.PrinterName, Line + vbLf)
    End Sub
    Public Sub PrintDashes()
        Print(eLeft + eNmlText + "-".PadRight(42, "-"))
    End Sub
    Public Sub EndPrint()
        prn.ClosePrint()
    End Sub
    Private Sub TimerCutoff_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TimerCutoff.Tick
        If mGlobalVariables.mCutoffHour = True Then
            If Not mGlobalVariables.mCutOffDate = Nothing Then
                If Date.Now > mGlobalVariables.mExpectedCutoffEnd Then
                    TimerCutoff.Enabled = False
                    'Check users that did not logout with sales
                    Dim dt As DataTable = rules_zreading.mGetUserWithTrasaction
                    If dt.Rows.Count > 0 Then
                        For a As Integer = 0 To dt.Rows.Count - 1
                            'Print XReadings
                            Dim frmXReading As New FormXReport
                            frmXReading.ShiftID = dt.Rows(a)("shift_id")
                            frmXReading.ShowDialog()
                            Dim result As String = rules_user.mLogout(dt.Rows(a)("shift_id"))
                        Next
                    End If
                    'Print Z Reading
                    PrintZReading()
                    TimerCutoff.Enabled = True
                End If
            End If
        End If

    End Sub
#Region "Ping Host"
    Private Sub TimerUploadingOfSales_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TimerUploadingOfSales.Tick
        If mGlobalVariables.mMall > 0 Then
            If Not BackgroundWorker1.IsBusy Then
                BackgroundWorker1.RunWorkerAsync()
            End If
        End If
    End Sub
    Private Sub BackgroundWorker1_DoWork(ByVal sender As System.Object, ByVal e As System.ComponentModel.DoWorkEventArgs) Handles BackgroundWorker1.DoWork
        TimerUploadingOfSales.Enabled = False
        If mGlobalVariables.mSendViaFTP = True Then
            If rules_ftp.IsHostOnline = True Then
                mGlobalVariables.mIsHostOnline = True
            Else
                mGlobalVariables.mIsHostOnline = False
            End If
        Else
            mGlobalVariables.mIsHostOnline = True
        End If

    End Sub

    Private Sub BackgroundWorker1_RunWorkerCompleted(ByVal sender As Object, ByVal e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles BackgroundWorker1.RunWorkerCompleted
        If mGlobalVariables.mIsHostOnline = True Then

            check_dates_without_sales()
            If mGlobalVariables.mCheckUploadingOfSales = False Then
                If mGlobalVariables.mShiftID > 0 Then
                    lblLogout.Visible = True
                    btnMain.Enabled = True
                    btnVoidOR.Enabled = True
                    btnCashBox.Enabled = True
                    btnReceipt.Enabled = True
                Else
                    'lblLogout.Visible = False
                    'btnMain.Enabled = False
                    'btnVoidOR.Enabled = False
                    'btnCashBox.Enabled = False
                    'btnReceipt.Enabled = False
                End If
            Else
                TimerUploadingOfSales.Enabled = False
                If MsgBox("Retry uploading of sales?", MsgBoxStyle.YesNo, "qResto") = MsgBoxResult.Yes Then
                    TimerUploadingOfSales.Enabled = True
                Else
                    TimerUploadingOfSales.Enabled = False
                End If
            End If

        End If

    End Sub
    Private Sub check_dates_without_sales()
        TimerUploadingOfSales.Enabled = False
        If mGlobalVariables.mCutOffDate <> Nothing Then
            Dim dt As DataTable = rules_uploadingofsales.mGetDateWithoutSales
            If dt.Rows.Count > 0 Then
                Dim frm As New FormUploadSales
                frm.DT = dt
                If frm.ShowDialog() = System.Windows.Forms.DialogResult.OK Then
                    mGlobalVariables.mCheckUploadingOfSales = False
                Else
                    mGlobalVariables.mCheckUploadingOfSales = True
                End If
            Else
                mGlobalVariables.mCheckUploadingOfSales = False
            End If
        End If

        TimerUploadingOfSales.Enabled = True
    End Sub
    Public Sub NetworkStatus()
        AddHandler NetworkChange.NetworkAvailabilityChanged, AddressOf AddressChangedCallback
    End Sub 'Main
    Private Sub AddressChangedCallback(ByVal sender As Object, ByVal e As NetworkAvailabilityEventArgs)
        BackgroundWorker1.RunWorkerAsync()
    End Sub
#End Region

    Private Sub btnAyalaZReading_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAyalaZReading.Click
        Dim frm As New FormAyalaZReading
        frm.ShowDialog()
    End Sub

    Private Sub ComplimentaryCodesQButton_Click(sender As Object, e As EventArgs) Handles ComplimentaryCodesQButton.Click
        Dim frm As New ComplimentaryCodesForm
        frm.StartPosition = FormStartPosition.CenterScreen
        frm.ShowDialog()
    End Sub

    Private Sub ComplimentaryCodeArQButton_Click(sender As Object, e As EventArgs) Handles ComplimentaryCodeArQButton.Click
        Dim frm As New AccountReceivableForm
        frm.StartPosition = FormStartPosition.CenterScreen
        frm.ShowDialog()
    End Sub

    Private Sub ComplimentaryCategoryQButton_Click(sender As Object, e As EventArgs) Handles ComplimentaryCategoryQButton.Click
        Dim frm As New ComplimentaryCategoryForm
        frm.StartPosition = FormStartPosition.CenterScreen
        frm.ShowDialog()
    End Sub

    Private Sub btnAyalaMonthlySales_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAyalaMonthlySales.Click
        Dim frm As New FormMonthlySalesReport
        frm.ShowDialog()
    End Sub
End Class
