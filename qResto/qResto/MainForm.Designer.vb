<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class MainForm
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(MainForm))
        Me.lblCompanyName = New System.Windows.Forms.Label()
        Me.lblUser = New System.Windows.Forms.Label()
        Me.lblDate = New System.Windows.Forms.Label()
        Me.lblTime = New System.Windows.Forms.Label()
        Me.timerDateTime = New System.Windows.Forms.Timer(Me.components)
        Me.Label4 = New System.Windows.Forms.Label()
        Me.lblLogout = New System.Windows.Forms.LinkLabel()
        Me.TimerAlarm = New System.Windows.Forms.Timer(Me.components)
        Me.TimerCutoff = New System.Windows.Forms.Timer(Me.components)
        Me.TimerUploadingOfSales = New System.Windows.Forms.Timer(Me.components)
        Me.BackgroundWorker1 = New System.ComponentModel.BackgroundWorker()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.QTableLayoutPanel1 = New CommonControls.qTableLayoutPanel()
        Me.btnUserAccount = New CommonControls.qButton()
        Me.btnTableCategory = New CommonControls.qButton()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.btnTables = New CommonControls.qButton()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.btnMenuCategory = New CommonControls.qButton()
        Me.btnLocation = New CommonControls.qButton()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.btnSystemUser = New CommonControls.qButton()
        Me.btnRegister = New CommonControls.qButton()
        Me.btnUserAccess = New CommonControls.qButton()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.btnUnit = New CommonControls.qButton()
        Me.btnMenu = New CommonControls.qButton()
        Me.btnDelivery = New CommonControls.qButton()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.btnStock = New CommonControls.qButton()
        Me.btnSpecialDiscount = New CommonControls.qButton()
        Me.btnCustomDiscount = New CommonControls.qButton()
        Me.btnCustomer = New CommonControls.qButton()
        Me.btnWaiters = New CommonControls.qButton()
        Me.btnSupplier = New CommonControls.qButton()
        Me.btnStockValue = New CommonControls.qButton()
        Me.btnInventoryItems = New CommonControls.qButton()
        Me.btnMenuIngredients = New CommonControls.qButton()
        Me.btnRestoreDatabase = New CommonControls.qButton()
        Me.btnBackUpDatabase = New CommonControls.qButton()
        Me.btnComputerSettings = New CommonControls.qButton()
        Me.btnCompanyProfile = New CommonControls.qButton()
        Me.btnTopNMenus = New CommonControls.qButton()
        Me.btnDailyGrossSales = New CommonControls.qButton()
        Me.btnDailySales = New CommonControls.qButton()
        Me.btnVoidTransaction = New CommonControls.qButton()
        Me.btnEJournal = New CommonControls.qButton()
        Me.btnSeniorCitizen = New CommonControls.qButton()
        Me.btnCreditCard = New CommonControls.qButton()
        Me.btnMenuSales = New CommonControls.qButton()
        Me.btnSalesSummary = New CommonControls.qButton()
        Me.btnPersonalCredit = New CommonControls.qButton()
        Me.btnDetailedPerOR = New CommonControls.qButton()
        Me.btnAuditTrail = New CommonControls.qButton()
        Me.btnESales = New CommonControls.qButton()
        Me.btnVoid = New CommonControls.qButton()
        Me.btnReceipt = New CommonControls.qButton()
        Me.btnProfit = New CommonControls.qButton()
        Me.btnComparativeSales = New CommonControls.qButton()
        Me.btnPWD = New CommonControls.qButton()
        Me.btnBIRSalesSummary = New CommonControls.qButton()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.btnInventoryDetailedReport = New CommonControls.qButton()
        Me.btnInventoryCurrentStockReport = New CommonControls.qButton()
        Me.btnInventoryStockValueReport = New CommonControls.qButton()
        Me.btnInventoryDeliveryReport = New CommonControls.qButton()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.btnDailyTransactionCount = New CommonControls.qButton()
        Me.btnStarMallSettings = New CommonControls.qButton()
        Me.btnMallReport = New CommonControls.qButton()
        Me.btnMain = New CommonControls.qButton()
        Me.btnVoidOR = New CommonControls.qButton()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.btnCashBox = New CommonControls.qButton()
        Me.btnPerItemReport = New CommonControls.qButton()
        Me.btnAyalaZReading = New CommonControls.qButton()
        Me.btnAyalaMonthlySales = New CommonControls.qButton()
        Me.ComplimentaryCodeArQButton = New CommonControls.qButton()
        Me.btnBIR = New CommonControls.qButton()
        Me.ComplimentaryCodesQButton = New CommonControls.qButton()
        Me.ComplimentaryCategoryQButton = New CommonControls.qButton()
        Me.CloseButton1 = New CommonControls.CloseButton()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.QTableLayoutPanel1.SuspendLayout()
        CType(Me.CloseButton1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lblCompanyName
        '
        Me.lblCompanyName.AutoSize = True
        Me.lblCompanyName.Font = New System.Drawing.Font("Segoe UI", 28.0!)
        Me.lblCompanyName.Location = New System.Drawing.Point(41, 2)
        Me.lblCompanyName.Name = "lblCompanyName"
        Me.lblCompanyName.Size = New System.Drawing.Size(292, 51)
        Me.lblCompanyName.TabIndex = 0
        Me.lblCompanyName.Text = "Company Name"
        '
        'lblUser
        '
        Me.lblUser.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.lblUser.AutoSize = True
        Me.lblUser.Location = New System.Drawing.Point(5, 685)
        Me.lblUser.Name = "lblUser"
        Me.lblUser.Size = New System.Drawing.Size(45, 21)
        Me.lblUser.TabIndex = 2
        Me.lblUser.Text = "User:"
        '
        'lblDate
        '
        Me.lblDate.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.lblDate.AutoSize = True
        Me.lblDate.Font = New System.Drawing.Font("Segoe UI", 18.0!)
        Me.lblDate.Location = New System.Drawing.Point(3, 653)
        Me.lblDate.Name = "lblDate"
        Me.lblDate.Size = New System.Drawing.Size(65, 32)
        Me.lblDate.TabIndex = 9
        Me.lblDate.Text = "Date"
        '
        'lblTime
        '
        Me.lblTime.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.lblTime.AutoSize = True
        Me.lblTime.Font = New System.Drawing.Font("Segoe UI", 24.0!)
        Me.lblTime.Location = New System.Drawing.Point(3, 608)
        Me.lblTime.Name = "lblTime"
        Me.lblTime.Size = New System.Drawing.Size(90, 45)
        Me.lblTime.TabIndex = 10
        Me.lblTime.Text = "Time"
        '
        'timerDateTime
        '
        Me.timerDateTime.Enabled = True
        Me.timerDateTime.Interval = 1000
        '
        'Label4
        '
        Me.Label4.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Label4.Location = New System.Drawing.Point(953, 710)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(130, 19)
        Me.Label4.TabIndex = 12
        Me.Label4.Text = "Powered by: QTECH"
        '
        'lblLogout
        '
        Me.lblLogout.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.lblLogout.AutoSize = True
        Me.lblLogout.LinkColor = System.Drawing.Color.White
        Me.lblLogout.Location = New System.Drawing.Point(5, 707)
        Me.lblLogout.Name = "lblLogout"
        Me.lblLogout.Size = New System.Drawing.Size(59, 21)
        Me.lblLogout.TabIndex = 13
        Me.lblLogout.TabStop = True
        Me.lblLogout.Text = "Logout"
        '
        'TimerAlarm
        '
        Me.TimerAlarm.Interval = 31000
        '
        'TimerCutoff
        '
        Me.TimerCutoff.Interval = 30000
        '
        'TimerUploadingOfSales
        '
        Me.TimerUploadingOfSales.Interval = 30000
        '
        'BackgroundWorker1
        '
        '
        'PictureBox1
        '
        Me.PictureBox1.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.PictureBox1.BackColor = System.Drawing.Color.Transparent
        Me.PictureBox1.BackgroundImage = Global.qResto.My.Resources.Resources.Qtech_icon
        Me.PictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.PictureBox1.Location = New System.Drawing.Point(972, 622)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(100, 100)
        Me.PictureBox1.TabIndex = 11
        Me.PictureBox1.TabStop = False
        '
        'QTableLayoutPanel1
        '
        Me.QTableLayoutPanel1.ColumnCount = 40
        Me.QTableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 30.0!))
        Me.QTableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 111.0!))
        Me.QTableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 105.0!))
        Me.QTableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 8.0!))
        Me.QTableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 8.0!))
        Me.QTableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 106.0!))
        Me.QTableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 107.0!))
        Me.QTableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 8.0!))
        Me.QTableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 8.0!))
        Me.QTableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 107.0!))
        Me.QTableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 107.0!))
        Me.QTableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 8.0!))
        Me.QTableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 8.0!))
        Me.QTableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 108.0!))
        Me.QTableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 100.0!))
        Me.QTableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 9.0!))
        Me.QTableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 8.0!))
        Me.QTableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 106.0!))
        Me.QTableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 107.0!))
        Me.QTableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 8.0!))
        Me.QTableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 9.0!))
        Me.QTableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 106.0!))
        Me.QTableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 107.0!))
        Me.QTableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 8.0!))
        Me.QTableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 8.0!))
        Me.QTableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 107.0!))
        Me.QTableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 106.0!))
        Me.QTableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 8.0!))
        Me.QTableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 8.0!))
        Me.QTableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 107.0!))
        Me.QTableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 107.0!))
        Me.QTableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 108.0!))
        Me.QTableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 106.0!))
        Me.QTableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 106.0!))
        Me.QTableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 8.0!))
        Me.QTableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 8.0!))
        Me.QTableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 106.0!))
        Me.QTableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 166.0!))
        Me.QTableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.QTableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.QTableLayoutPanel1.Controls.Add(Me.btnUserAccount, 21, 3)
        Me.QTableLayoutPanel1.Controls.Add(Me.btnTableCategory, 5, 1)
        Me.QTableLayoutPanel1.Controls.Add(Me.Label5, 5, 0)
        Me.QTableLayoutPanel1.Controls.Add(Me.btnTables, 6, 1)
        Me.QTableLayoutPanel1.Controls.Add(Me.Label8, 4, 0)
        Me.QTableLayoutPanel1.Controls.Add(Me.btnMenuCategory, 9, 1)
        Me.QTableLayoutPanel1.Controls.Add(Me.btnLocation, 9, 2)
        Me.QTableLayoutPanel1.Controls.Add(Me.Label2, 21, 0)
        Me.QTableLayoutPanel1.Controls.Add(Me.btnSystemUser, 21, 1)
        Me.QTableLayoutPanel1.Controls.Add(Me.btnRegister, 21, 2)
        Me.QTableLayoutPanel1.Controls.Add(Me.btnUserAccess, 22, 2)
        Me.QTableLayoutPanel1.Controls.Add(Me.Label6, 17, 0)
        Me.QTableLayoutPanel1.Controls.Add(Me.btnUnit, 10, 1)
        Me.QTableLayoutPanel1.Controls.Add(Me.btnMenu, 10, 2)
        Me.QTableLayoutPanel1.Controls.Add(Me.btnDelivery, 13, 1)
        Me.QTableLayoutPanel1.Controls.Add(Me.Label3, 13, 0)
        Me.QTableLayoutPanel1.Controls.Add(Me.btnStock, 13, 2)
        Me.QTableLayoutPanel1.Controls.Add(Me.btnSpecialDiscount, 5, 2)
        Me.QTableLayoutPanel1.Controls.Add(Me.btnCustomDiscount, 6, 2)
        Me.QTableLayoutPanel1.Controls.Add(Me.btnCustomer, 6, 3)
        Me.QTableLayoutPanel1.Controls.Add(Me.btnWaiters, 5, 3)
        Me.QTableLayoutPanel1.Controls.Add(Me.btnSupplier, 14, 2)
        Me.QTableLayoutPanel1.Controls.Add(Me.btnStockValue, 13, 3)
        Me.QTableLayoutPanel1.Controls.Add(Me.btnInventoryItems, 14, 3)
        Me.QTableLayoutPanel1.Controls.Add(Me.btnMenuIngredients, 13, 4)
        Me.QTableLayoutPanel1.Controls.Add(Me.btnRestoreDatabase, 18, 3)
        Me.QTableLayoutPanel1.Controls.Add(Me.btnBackUpDatabase, 17, 3)
        Me.QTableLayoutPanel1.Controls.Add(Me.btnComputerSettings, 17, 2)
        Me.QTableLayoutPanel1.Controls.Add(Me.btnCompanyProfile, 17, 1)
        Me.QTableLayoutPanel1.Controls.Add(Me.btnTopNMenus, 33, 1)
        Me.QTableLayoutPanel1.Controls.Add(Me.btnDailyGrossSales, 33, 2)
        Me.QTableLayoutPanel1.Controls.Add(Me.btnDailySales, 33, 3)
        Me.QTableLayoutPanel1.Controls.Add(Me.btnVoidTransaction, 33, 4)
        Me.QTableLayoutPanel1.Controls.Add(Me.btnEJournal, 32, 4)
        Me.QTableLayoutPanel1.Controls.Add(Me.btnSeniorCitizen, 32, 3)
        Me.QTableLayoutPanel1.Controls.Add(Me.btnCreditCard, 32, 2)
        Me.QTableLayoutPanel1.Controls.Add(Me.btnMenuSales, 32, 1)
        Me.QTableLayoutPanel1.Controls.Add(Me.btnSalesSummary, 29, 1)
        Me.QTableLayoutPanel1.Controls.Add(Me.btnPersonalCredit, 31, 2)
        Me.QTableLayoutPanel1.Controls.Add(Me.btnDetailedPerOR, 31, 3)
        Me.QTableLayoutPanel1.Controls.Add(Me.btnAuditTrail, 31, 4)
        Me.QTableLayoutPanel1.Controls.Add(Me.btnESales, 30, 4)
        Me.QTableLayoutPanel1.Controls.Add(Me.btnVoid, 30, 3)
        Me.QTableLayoutPanel1.Controls.Add(Me.btnReceipt, 30, 2)
        Me.QTableLayoutPanel1.Controls.Add(Me.btnProfit, 29, 2)
        Me.QTableLayoutPanel1.Controls.Add(Me.btnComparativeSales, 29, 3)
        Me.QTableLayoutPanel1.Controls.Add(Me.btnPWD, 29, 4)
        Me.QTableLayoutPanel1.Controls.Add(Me.btnBIRSalesSummary, 29, 5)
        Me.QTableLayoutPanel1.Controls.Add(Me.Label7, 29, 0)
        Me.QTableLayoutPanel1.Controls.Add(Me.Label9, 25, 0)
        Me.QTableLayoutPanel1.Controls.Add(Me.btnInventoryDetailedReport, 25, 1)
        Me.QTableLayoutPanel1.Controls.Add(Me.btnInventoryCurrentStockReport, 25, 2)
        Me.QTableLayoutPanel1.Controls.Add(Me.btnInventoryStockValueReport, 26, 2)
        Me.QTableLayoutPanel1.Controls.Add(Me.btnInventoryDeliveryReport, 25, 3)
        Me.QTableLayoutPanel1.Controls.Add(Me.Label10, 36, 0)
        Me.QTableLayoutPanel1.Controls.Add(Me.btnDailyTransactionCount, 36, 1)
        Me.QTableLayoutPanel1.Controls.Add(Me.btnStarMallSettings, 17, 4)
        Me.QTableLayoutPanel1.Controls.Add(Me.btnMallReport, 36, 2)
        Me.QTableLayoutPanel1.Controls.Add(Me.btnMain, 1, 1)
        Me.QTableLayoutPanel1.Controls.Add(Me.btnVoidOR, 1, 3)
        Me.QTableLayoutPanel1.Controls.Add(Me.Label1, 1, 0)
        Me.QTableLayoutPanel1.Controls.Add(Me.btnCashBox, 2, 3)
        Me.QTableLayoutPanel1.Controls.Add(Me.btnPerItemReport, 37, 2)
        Me.QTableLayoutPanel1.Controls.Add(Me.btnAyalaZReading, 36, 3)
        Me.QTableLayoutPanel1.Controls.Add(Me.btnAyalaMonthlySales, 37, 3)
        Me.QTableLayoutPanel1.Controls.Add(Me.ComplimentaryCodeArQButton, 30, 5)
        Me.QTableLayoutPanel1.Controls.Add(Me.btnBIR, 6, 5)
        Me.QTableLayoutPanel1.Controls.Add(Me.ComplimentaryCodesQButton, 6, 4)
        Me.QTableLayoutPanel1.Controls.Add(Me.ComplimentaryCategoryQButton, 5, 4)
        Me.QTableLayoutPanel1.Cursor = System.Windows.Forms.Cursors.Hand
        Me.QTableLayoutPanel1.Location = New System.Drawing.Point(1, 64)
        Me.QTableLayoutPanel1.Name = "QTableLayoutPanel1"
        Me.QTableLayoutPanel1.RowCount = 6
        Me.QTableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.QTableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 106.0!))
        Me.QTableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 107.0!))
        Me.QTableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 106.0!))
        Me.QTableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 107.0!))
        Me.QTableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26.0!))
        Me.QTableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.QTableLayoutPanel1.Size = New System.Drawing.Size(2432, 552)
        Me.QTableLayoutPanel1.TabIndex = 14
        '
        'btnUserAccount
        '
        Me.btnUserAccount.BackColor = System.Drawing.Color.DarkMagenta
        Me.btnUserAccount.BackgroundImage = Global.qResto.My.Resources.Resources.USER_MAINTENANCE_User_Account
        Me.btnUserAccount.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnUserAccount.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnUserAccount.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnUserAccount.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.btnUserAccount.ForeColor = System.Drawing.Color.White
        Me.btnUserAccount.Location = New System.Drawing.Point(1179, 236)
        Me.btnUserAccount.Name = "btnUserAccount"
        Me.btnUserAccount.Size = New System.Drawing.Size(100, 100)
        Me.btnUserAccount.TabIndex = 21
        Me.btnUserAccount.Text = "User Account"
        Me.btnUserAccount.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        Me.btnUserAccount.UseVisualStyleBackColor = False
        '
        'btnTableCategory
        '
        Me.btnTableCategory.BackColor = System.Drawing.Color.MediumVioletRed
        Me.btnTableCategory.BackgroundImage = Global.qResto.My.Resources.Resources.MAINTENANCE_Table_Category1
        Me.btnTableCategory.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnTableCategory.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnTableCategory.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnTableCategory.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.btnTableCategory.ForeColor = System.Drawing.Color.White
        Me.btnTableCategory.Location = New System.Drawing.Point(265, 23)
        Me.btnTableCategory.Name = "btnTableCategory"
        Me.btnTableCategory.Size = New System.Drawing.Size(100, 100)
        Me.btnTableCategory.TabIndex = 22
        Me.btnTableCategory.Text = "Table Category"
        Me.btnTableCategory.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        Me.btnTableCategory.UseVisualStyleBackColor = False
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.QTableLayoutPanel1.SetColumnSpan(Me.Label5, 2)
        Me.Label5.Location = New System.Drawing.Point(494, 0)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(143, 20)
        Me.Label5.TabIndex = 30
        Me.Label5.Text = "Menu Maintenance"
        '
        'btnTables
        '
        Me.btnTables.BackgroundImage = Global.qResto.My.Resources.Resources.MAINTENANCE_Tables2
        Me.btnTables.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnTables.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnTables.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnTables.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.btnTables.ForeColor = System.Drawing.Color.White
        Me.btnTables.Location = New System.Drawing.Point(371, 23)
        Me.btnTables.Name = "btnTables"
        Me.btnTables.Size = New System.Drawing.Size(100, 100)
        Me.btnTables.TabIndex = 23
        Me.btnTables.Text = "Tables"
        Me.btnTables.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        Me.btnTables.UseVisualStyleBackColor = True
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.QTableLayoutPanel1.SetColumnSpan(Me.Label8, 5)
        Me.Label8.Location = New System.Drawing.Point(257, 0)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(99, 20)
        Me.Label8.TabIndex = 38
        Me.Label8.Text = "Maintenance"
        '
        'btnMenuCategory
        '
        Me.btnMenuCategory.BackgroundImage = Global.qResto.My.Resources.Resources.ROOM_MAINTENANCE_Category
        Me.btnMenuCategory.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnMenuCategory.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnMenuCategory.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnMenuCategory.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.btnMenuCategory.ForeColor = System.Drawing.Color.White
        Me.btnMenuCategory.Location = New System.Drawing.Point(494, 23)
        Me.btnMenuCategory.Name = "btnMenuCategory"
        Me.btnMenuCategory.Size = New System.Drawing.Size(100, 100)
        Me.btnMenuCategory.TabIndex = 26
        Me.btnMenuCategory.Text = "Menu Category"
        Me.btnMenuCategory.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        Me.btnMenuCategory.UseVisualStyleBackColor = True
        '
        'btnLocation
        '
        Me.btnLocation.BackgroundImage = Global.qResto.My.Resources.Resources.ROOM_MAINTENANCE_Location
        Me.btnLocation.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnLocation.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnLocation.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnLocation.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.btnLocation.ForeColor = System.Drawing.Color.White
        Me.btnLocation.Location = New System.Drawing.Point(494, 129)
        Me.btnLocation.Name = "btnLocation"
        Me.btnLocation.Size = New System.Drawing.Size(100, 100)
        Me.btnLocation.TabIndex = 28
        Me.btnLocation.Text = "Location"
        Me.btnLocation.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        Me.btnLocation.UseVisualStyleBackColor = True
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.QTableLayoutPanel1.SetColumnSpan(Me.Label2, 2)
        Me.Label2.Location = New System.Drawing.Point(1179, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(138, 20)
        Me.Label2.TabIndex = 11
        Me.Label2.Text = "User Management"
        '
        'btnSystemUser
        '
        Me.btnSystemUser.BackgroundImage = Global.qResto.My.Resources.Resources.USER_MAINTENANCE_System_User
        Me.btnSystemUser.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.QTableLayoutPanel1.SetColumnSpan(Me.btnSystemUser, 2)
        Me.btnSystemUser.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnSystemUser.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSystemUser.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.btnSystemUser.ForeColor = System.Drawing.Color.White
        Me.btnSystemUser.Location = New System.Drawing.Point(1179, 23)
        Me.btnSystemUser.Name = "btnSystemUser"
        Me.btnSystemUser.Size = New System.Drawing.Size(206, 100)
        Me.btnSystemUser.TabIndex = 9
        Me.btnSystemUser.Text = "System User"
        Me.btnSystemUser.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        Me.btnSystemUser.UseVisualStyleBackColor = True
        '
        'btnRegister
        '
        Me.btnRegister.BackgroundImage = Global.qResto.My.Resources.Resources.USER_MAINTENANCE_Register
        Me.btnRegister.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnRegister.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnRegister.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnRegister.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.btnRegister.ForeColor = System.Drawing.Color.White
        Me.btnRegister.Location = New System.Drawing.Point(1179, 129)
        Me.btnRegister.Name = "btnRegister"
        Me.btnRegister.Size = New System.Drawing.Size(100, 100)
        Me.btnRegister.TabIndex = 12
        Me.btnRegister.Text = "Register"
        Me.btnRegister.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        Me.btnRegister.UseVisualStyleBackColor = True
        '
        'btnUserAccess
        '
        Me.btnUserAccess.BackgroundImage = Global.qResto.My.Resources.Resources.USER_MAINTENANCE_User_Access
        Me.btnUserAccess.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnUserAccess.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnUserAccess.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnUserAccess.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.btnUserAccess.ForeColor = System.Drawing.Color.White
        Me.btnUserAccess.Location = New System.Drawing.Point(1285, 129)
        Me.btnUserAccess.Name = "btnUserAccess"
        Me.btnUserAccess.Size = New System.Drawing.Size(100, 100)
        Me.btnUserAccess.TabIndex = 13
        Me.btnUserAccess.Text = "User Access"
        Me.btnUserAccess.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        Me.btnUserAccess.UseVisualStyleBackColor = True
        '
        'Label6
        '
        Me.Label6.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.Label6.AutoSize = True
        Me.QTableLayoutPanel1.SetColumnSpan(Me.Label6, 2)
        Me.Label6.Location = New System.Drawing.Point(949, 0)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(110, 20)
        Me.Label6.TabIndex = 38
        Me.Label6.Text = "Other Settings"
        Me.Label6.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'btnUnit
        '
        Me.btnUnit.BackgroundImage = Global.qResto.My.Resources.Resources.ROOM_MAINTENANCE_Unit_of_Measurement
        Me.btnUnit.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnUnit.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnUnit.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnUnit.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.btnUnit.ForeColor = System.Drawing.Color.White
        Me.btnUnit.Location = New System.Drawing.Point(601, 23)
        Me.btnUnit.Name = "btnUnit"
        Me.btnUnit.Size = New System.Drawing.Size(100, 100)
        Me.btnUnit.TabIndex = 27
        Me.btnUnit.Text = "Unit"
        Me.btnUnit.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        Me.btnUnit.UseVisualStyleBackColor = True
        '
        'btnMenu
        '
        Me.btnMenu.BackgroundImage = Global.qResto.My.Resources.Resources.ROOM_MAINTENANCE_Menu
        Me.btnMenu.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnMenu.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnMenu.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnMenu.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.btnMenu.ForeColor = System.Drawing.Color.White
        Me.btnMenu.Location = New System.Drawing.Point(601, 129)
        Me.btnMenu.Name = "btnMenu"
        Me.btnMenu.Size = New System.Drawing.Size(100, 100)
        Me.btnMenu.TabIndex = 29
        Me.btnMenu.Text = "Menu"
        Me.btnMenu.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        Me.btnMenu.UseVisualStyleBackColor = True
        '
        'btnDelivery
        '
        Me.btnDelivery.BackgroundImage = Global.qResto.My.Resources.Resources.Delivery
        Me.btnDelivery.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
        Me.QTableLayoutPanel1.SetColumnSpan(Me.btnDelivery, 2)
        Me.btnDelivery.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnDelivery.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnDelivery.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.btnDelivery.ForeColor = System.Drawing.Color.White
        Me.btnDelivery.Location = New System.Drawing.Point(724, 23)
        Me.btnDelivery.Name = "btnDelivery"
        Me.btnDelivery.Size = New System.Drawing.Size(202, 100)
        Me.btnDelivery.TabIndex = 51
        Me.btnDelivery.Text = "Delivery"
        Me.btnDelivery.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        Me.btnDelivery.UseVisualStyleBackColor = True
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.QTableLayoutPanel1.SetColumnSpan(Me.Label3, 2)
        Me.Label3.Location = New System.Drawing.Point(724, 0)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(76, 20)
        Me.Label3.TabIndex = 52
        Me.Label3.Text = "Inventory"
        '
        'btnStock
        '
        Me.btnStock.BackgroundImage = Global.qResto.My.Resources.Resources.INVENTORY_Current_Stock1
        Me.btnStock.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnStock.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnStock.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnStock.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.btnStock.ForeColor = System.Drawing.Color.White
        Me.btnStock.Location = New System.Drawing.Point(724, 129)
        Me.btnStock.Name = "btnStock"
        Me.btnStock.Size = New System.Drawing.Size(102, 101)
        Me.btnStock.TabIndex = 53
        Me.btnStock.Text = "Current Stock"
        Me.btnStock.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        Me.btnStock.UseVisualStyleBackColor = True
        '
        'btnSpecialDiscount
        '
        Me.btnSpecialDiscount.BackgroundImage = Global.qResto.My.Resources.Resources.MAINTENANCE_Special_Discount1
        Me.btnSpecialDiscount.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnSpecialDiscount.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnSpecialDiscount.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSpecialDiscount.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.btnSpecialDiscount.ForeColor = System.Drawing.Color.White
        Me.btnSpecialDiscount.Location = New System.Drawing.Point(265, 129)
        Me.btnSpecialDiscount.Name = "btnSpecialDiscount"
        Me.btnSpecialDiscount.Size = New System.Drawing.Size(100, 100)
        Me.btnSpecialDiscount.TabIndex = 36
        Me.btnSpecialDiscount.Text = "Discount"
        Me.btnSpecialDiscount.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        Me.btnSpecialDiscount.UseVisualStyleBackColor = True
        '
        'btnCustomDiscount
        '
        Me.btnCustomDiscount.BackgroundImage = Global.qResto.My.Resources.Resources.MAINTENANCE_VIP_Card2
        Me.btnCustomDiscount.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnCustomDiscount.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnCustomDiscount.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnCustomDiscount.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.btnCustomDiscount.ForeColor = System.Drawing.Color.White
        Me.btnCustomDiscount.Location = New System.Drawing.Point(371, 129)
        Me.btnCustomDiscount.Name = "btnCustomDiscount"
        Me.btnCustomDiscount.Size = New System.Drawing.Size(100, 100)
        Me.btnCustomDiscount.TabIndex = 34
        Me.btnCustomDiscount.Text = "Discount"
        Me.btnCustomDiscount.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        Me.btnCustomDiscount.UseVisualStyleBackColor = True
        '
        'btnCustomer
        '
        Me.btnCustomer.BackgroundImage = Global.qResto.My.Resources.Resources.Customer
        Me.btnCustomer.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnCustomer.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnCustomer.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.btnCustomer.ForeColor = System.Drawing.Color.White
        Me.btnCustomer.Location = New System.Drawing.Point(371, 236)
        Me.btnCustomer.Name = "btnCustomer"
        Me.btnCustomer.Size = New System.Drawing.Size(100, 100)
        Me.btnCustomer.TabIndex = 54
        Me.btnCustomer.Text = "Customer"
        Me.btnCustomer.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        Me.btnCustomer.UseVisualStyleBackColor = True
        '
        'btnWaiters
        '
        Me.btnWaiters.BackgroundImage = Global.qResto.My.Resources.Resources.USER_MAINTENANCE_Waiters2
        Me.btnWaiters.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnWaiters.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnWaiters.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnWaiters.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnWaiters.ForeColor = System.Drawing.Color.White
        Me.btnWaiters.Location = New System.Drawing.Point(265, 236)
        Me.btnWaiters.Name = "btnWaiters"
        Me.btnWaiters.Size = New System.Drawing.Size(100, 100)
        Me.btnWaiters.TabIndex = 24
        Me.btnWaiters.Text = "Waiters"
        Me.btnWaiters.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        Me.btnWaiters.UseVisualStyleBackColor = True
        '
        'btnSupplier
        '
        Me.btnSupplier.BackgroundImage = Global.qResto.My.Resources.Resources.MAINTENANCE_Suppliers1
        Me.btnSupplier.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnSupplier.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnSupplier.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSupplier.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.btnSupplier.ForeColor = System.Drawing.Color.White
        Me.btnSupplier.ImageAlign = System.Drawing.ContentAlignment.BottomLeft
        Me.btnSupplier.Location = New System.Drawing.Point(832, 129)
        Me.btnSupplier.Name = "btnSupplier"
        Me.btnSupplier.Size = New System.Drawing.Size(94, 101)
        Me.btnSupplier.TabIndex = 70
        Me.btnSupplier.Text = "Supplier"
        Me.btnSupplier.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        Me.btnSupplier.UseVisualStyleBackColor = True
        '
        'btnStockValue
        '
        Me.btnStockValue.BackgroundImage = Global.qResto.My.Resources.Resources.INVENTORY_Stock_Value
        Me.btnStockValue.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
        Me.btnStockValue.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnStockValue.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnStockValue.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.btnStockValue.ForeColor = System.Drawing.Color.White
        Me.btnStockValue.Location = New System.Drawing.Point(724, 236)
        Me.btnStockValue.Name = "btnStockValue"
        Me.btnStockValue.Size = New System.Drawing.Size(102, 100)
        Me.btnStockValue.TabIndex = 73
        Me.btnStockValue.Text = "Stock Value"
        Me.btnStockValue.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        Me.btnStockValue.UseVisualStyleBackColor = True
        '
        'btnInventoryItems
        '
        Me.btnInventoryItems.BackgroundImage = Global.qResto.My.Resources.Resources.INVENTORY_Items1
        Me.btnInventoryItems.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnInventoryItems.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnInventoryItems.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnInventoryItems.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnInventoryItems.ForeColor = System.Drawing.Color.White
        Me.btnInventoryItems.Location = New System.Drawing.Point(832, 236)
        Me.btnInventoryItems.Name = "btnInventoryItems"
        Me.btnInventoryItems.Size = New System.Drawing.Size(94, 100)
        Me.btnInventoryItems.TabIndex = 74
        Me.btnInventoryItems.Text = "Items"
        Me.btnInventoryItems.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        Me.btnInventoryItems.UseVisualStyleBackColor = True
        '
        'btnMenuIngredients
        '
        Me.btnMenuIngredients.BackgroundImage = Global.qResto.My.Resources.Resources.INVENTORY_Menu_Ingredients1
        Me.btnMenuIngredients.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnMenuIngredients.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnMenuIngredients.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnMenuIngredients.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.btnMenuIngredients.ForeColor = System.Drawing.Color.White
        Me.btnMenuIngredients.Location = New System.Drawing.Point(724, 342)
        Me.btnMenuIngredients.Name = "btnMenuIngredients"
        Me.btnMenuIngredients.Size = New System.Drawing.Size(102, 101)
        Me.btnMenuIngredients.TabIndex = 75
        Me.btnMenuIngredients.Text = "Menu Ingredients"
        Me.btnMenuIngredients.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        Me.btnMenuIngredients.UseVisualStyleBackColor = True
        '
        'btnRestoreDatabase
        '
        Me.btnRestoreDatabase.BackColor = System.Drawing.Color.DarkOrange
        Me.btnRestoreDatabase.BackgroundImage = Global.qResto.My.Resources.Resources.restore_database
        Me.btnRestoreDatabase.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center
        Me.btnRestoreDatabase.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnRestoreDatabase.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnRestoreDatabase.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.btnRestoreDatabase.ForeColor = System.Drawing.Color.White
        Me.btnRestoreDatabase.Location = New System.Drawing.Point(1055, 236)
        Me.btnRestoreDatabase.Name = "btnRestoreDatabase"
        Me.btnRestoreDatabase.Size = New System.Drawing.Size(101, 100)
        Me.btnRestoreDatabase.TabIndex = 72
        Me.btnRestoreDatabase.Text = "Restore Database"
        Me.btnRestoreDatabase.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        Me.btnRestoreDatabase.UseVisualStyleBackColor = False
        '
        'btnBackUpDatabase
        '
        Me.btnBackUpDatabase.BackColor = System.Drawing.Color.DarkViolet
        Me.btnBackUpDatabase.BackgroundImage = Global.qResto.My.Resources.Resources.database
        Me.btnBackUpDatabase.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center
        Me.btnBackUpDatabase.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnBackUpDatabase.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnBackUpDatabase.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.btnBackUpDatabase.ForeColor = System.Drawing.Color.White
        Me.btnBackUpDatabase.Location = New System.Drawing.Point(949, 236)
        Me.btnBackUpDatabase.Name = "btnBackUpDatabase"
        Me.btnBackUpDatabase.Size = New System.Drawing.Size(100, 100)
        Me.btnBackUpDatabase.TabIndex = 71
        Me.btnBackUpDatabase.Text = "Backup Database"
        Me.btnBackUpDatabase.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        Me.btnBackUpDatabase.UseVisualStyleBackColor = False
        '
        'btnComputerSettings
        '
        Me.btnComputerSettings.BackgroundImage = Global.qResto.My.Resources.Resources.OTHER_SETTINGS_Computer_Settings
        Me.btnComputerSettings.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.QTableLayoutPanel1.SetColumnSpan(Me.btnComputerSettings, 2)
        Me.btnComputerSettings.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnComputerSettings.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnComputerSettings.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.btnComputerSettings.ForeColor = System.Drawing.Color.White
        Me.btnComputerSettings.Location = New System.Drawing.Point(949, 129)
        Me.btnComputerSettings.Name = "btnComputerSettings"
        Me.btnComputerSettings.Size = New System.Drawing.Size(206, 100)
        Me.btnComputerSettings.TabIndex = 33
        Me.btnComputerSettings.Text = "Computer Settings"
        Me.btnComputerSettings.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        Me.btnComputerSettings.UseVisualStyleBackColor = True
        '
        'btnCompanyProfile
        '
        Me.btnCompanyProfile.BackgroundImage = Global.qResto.My.Resources.Resources.OTHER_SETTINGS_Company_Profile
        Me.btnCompanyProfile.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.QTableLayoutPanel1.SetColumnSpan(Me.btnCompanyProfile, 2)
        Me.btnCompanyProfile.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnCompanyProfile.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnCompanyProfile.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.btnCompanyProfile.ForeColor = System.Drawing.Color.White
        Me.btnCompanyProfile.Location = New System.Drawing.Point(949, 23)
        Me.btnCompanyProfile.Name = "btnCompanyProfile"
        Me.btnCompanyProfile.Size = New System.Drawing.Size(206, 100)
        Me.btnCompanyProfile.TabIndex = 7
        Me.btnCompanyProfile.Text = "Company Profile"
        Me.btnCompanyProfile.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        Me.btnCompanyProfile.UseVisualStyleBackColor = True
        '
        'btnTopNMenus
        '
        Me.btnTopNMenus.BackgroundImage = Global.qResto.My.Resources.Resources.RESTAURANT_REPORTS_Top_N_Products1
        Me.btnTopNMenus.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnTopNMenus.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnTopNMenus.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnTopNMenus.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.btnTopNMenus.ForeColor = System.Drawing.Color.White
        Me.btnTopNMenus.ImageAlign = System.Drawing.ContentAlignment.BottomLeft
        Me.btnTopNMenus.Location = New System.Drawing.Point(2065, 23)
        Me.btnTopNMenus.Name = "btnTopNMenus"
        Me.btnTopNMenus.Size = New System.Drawing.Size(100, 100)
        Me.btnTopNMenus.TabIndex = 43
        Me.btnTopNMenus.Text = "Top N Menus"
        Me.btnTopNMenus.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        Me.btnTopNMenus.UseVisualStyleBackColor = True
        '
        'btnDailyGrossSales
        '
        Me.btnDailyGrossSales.BackgroundImage = Global.qResto.My.Resources.Resources.REPORTS_Top_N_Menus
        Me.btnDailyGrossSales.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnDailyGrossSales.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnDailyGrossSales.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.btnDailyGrossSales.ForeColor = System.Drawing.Color.White
        Me.btnDailyGrossSales.Location = New System.Drawing.Point(2065, 129)
        Me.btnDailyGrossSales.Name = "btnDailyGrossSales"
        Me.btnDailyGrossSales.Size = New System.Drawing.Size(100, 100)
        Me.btnDailyGrossSales.TabIndex = 58
        Me.btnDailyGrossSales.Text = "Daily Gross Sales"
        Me.btnDailyGrossSales.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        Me.btnDailyGrossSales.UseVisualStyleBackColor = True
        '
        'btnDailySales
        '
        Me.btnDailySales.BackgroundImage = Global.qResto.My.Resources.Resources.dailysales
        Me.btnDailySales.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnDailySales.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnDailySales.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnDailySales.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.btnDailySales.ForeColor = System.Drawing.Color.White
        Me.btnDailySales.Location = New System.Drawing.Point(2065, 236)
        Me.btnDailySales.Name = "btnDailySales"
        Me.btnDailySales.Size = New System.Drawing.Size(100, 100)
        Me.btnDailySales.TabIndex = 62
        Me.btnDailySales.Text = "Daily Sales"
        Me.btnDailySales.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        Me.btnDailySales.UseVisualStyleBackColor = True
        '
        'btnVoidTransaction
        '
        Me.btnVoidTransaction.BackgroundImage = Global.qResto.My.Resources.Resources.Void_Transaction1
        Me.btnVoidTransaction.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
        Me.btnVoidTransaction.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnVoidTransaction.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnVoidTransaction.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.btnVoidTransaction.ForeColor = System.Drawing.Color.White
        Me.btnVoidTransaction.Location = New System.Drawing.Point(2065, 342)
        Me.btnVoidTransaction.Name = "btnVoidTransaction"
        Me.btnVoidTransaction.Size = New System.Drawing.Size(100, 100)
        Me.btnVoidTransaction.TabIndex = 68
        Me.btnVoidTransaction.Text = "Void Transaction"
        Me.btnVoidTransaction.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        Me.btnVoidTransaction.UseVisualStyleBackColor = True
        '
        'btnEJournal
        '
        Me.btnEJournal.BackgroundImage = Global.qResto.My.Resources.Resources.E_Journal1
        Me.btnEJournal.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
        Me.btnEJournal.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnEJournal.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnEJournal.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.btnEJournal.ForeColor = System.Drawing.Color.White
        Me.btnEJournal.Location = New System.Drawing.Point(1959, 342)
        Me.btnEJournal.Name = "btnEJournal"
        Me.btnEJournal.Size = New System.Drawing.Size(100, 101)
        Me.btnEJournal.TabIndex = 67
        Me.btnEJournal.Text = "E-Journal"
        Me.btnEJournal.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        Me.btnEJournal.UseVisualStyleBackColor = True
        '
        'btnSeniorCitizen
        '
        Me.btnSeniorCitizen.BackgroundImage = Global.qResto.My.Resources.Resources.sc
        Me.btnSeniorCitizen.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnSeniorCitizen.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnSeniorCitizen.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSeniorCitizen.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.btnSeniorCitizen.ForeColor = System.Drawing.Color.White
        Me.btnSeniorCitizen.Location = New System.Drawing.Point(1959, 236)
        Me.btnSeniorCitizen.Name = "btnSeniorCitizen"
        Me.btnSeniorCitizen.Size = New System.Drawing.Size(100, 100)
        Me.btnSeniorCitizen.TabIndex = 61
        Me.btnSeniorCitizen.Text = "Senior Citizen"
        Me.btnSeniorCitizen.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        Me.btnSeniorCitizen.UseVisualStyleBackColor = True
        '
        'btnCreditCard
        '
        Me.btnCreditCard.BackgroundImage = Global.qResto.My.Resources.Resources.REPORTS_Credit_Card
        Me.btnCreditCard.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnCreditCard.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnCreditCard.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnCreditCard.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.btnCreditCard.ForeColor = System.Drawing.Color.White
        Me.btnCreditCard.ImageAlign = System.Drawing.ContentAlignment.BottomLeft
        Me.btnCreditCard.Location = New System.Drawing.Point(1959, 129)
        Me.btnCreditCard.Name = "btnCreditCard"
        Me.btnCreditCard.Size = New System.Drawing.Size(100, 100)
        Me.btnCreditCard.TabIndex = 45
        Me.btnCreditCard.Text = "Credit Card"
        Me.btnCreditCard.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        Me.btnCreditCard.UseVisualStyleBackColor = True
        '
        'btnMenuSales
        '
        Me.btnMenuSales.BackgroundImage = Global.qResto.My.Resources.Resources.RESTAURANT_REPORTS_Orders1
        Me.btnMenuSales.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnMenuSales.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnMenuSales.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnMenuSales.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.btnMenuSales.ForeColor = System.Drawing.Color.White
        Me.btnMenuSales.ImageAlign = System.Drawing.ContentAlignment.BottomLeft
        Me.btnMenuSales.Location = New System.Drawing.Point(1959, 23)
        Me.btnMenuSales.Name = "btnMenuSales"
        Me.btnMenuSales.Size = New System.Drawing.Size(100, 100)
        Me.btnMenuSales.TabIndex = 41
        Me.btnMenuSales.Text = "Menu Sales"
        Me.btnMenuSales.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        Me.btnMenuSales.UseVisualStyleBackColor = True
        '
        'btnSalesSummary
        '
        Me.btnSalesSummary.BackgroundImage = Global.qResto.My.Resources.Resources.REPORTS_Sales_Summary
        Me.btnSalesSummary.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.QTableLayoutPanel1.SetColumnSpan(Me.btnSalesSummary, 3)
        Me.btnSalesSummary.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnSalesSummary.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSalesSummary.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.btnSalesSummary.ForeColor = System.Drawing.Color.White
        Me.btnSalesSummary.ImageAlign = System.Drawing.ContentAlignment.BottomLeft
        Me.btnSalesSummary.Location = New System.Drawing.Point(1637, 23)
        Me.btnSalesSummary.Name = "btnSalesSummary"
        Me.btnSalesSummary.Size = New System.Drawing.Size(313, 100)
        Me.btnSalesSummary.TabIndex = 40
        Me.btnSalesSummary.Text = "Sales Summary"
        Me.btnSalesSummary.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        Me.btnSalesSummary.UseVisualStyleBackColor = True
        '
        'btnPersonalCredit
        '
        Me.btnPersonalCredit.BackgroundImage = Global.qResto.My.Resources.Resources.REPORTS_Personal_Credit
        Me.btnPersonalCredit.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnPersonalCredit.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnPersonalCredit.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnPersonalCredit.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.btnPersonalCredit.ForeColor = System.Drawing.Color.White
        Me.btnPersonalCredit.ImageAlign = System.Drawing.ContentAlignment.BottomLeft
        Me.btnPersonalCredit.Location = New System.Drawing.Point(1851, 129)
        Me.btnPersonalCredit.Name = "btnPersonalCredit"
        Me.btnPersonalCredit.Size = New System.Drawing.Size(100, 100)
        Me.btnPersonalCredit.TabIndex = 47
        Me.btnPersonalCredit.Text = "Personal Credit"
        Me.btnPersonalCredit.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        Me.btnPersonalCredit.UseVisualStyleBackColor = True
        '
        'btnDetailedPerOR
        '
        Me.btnDetailedPerOR.BackgroundImage = Global.qResto.My.Resources.Resources.receipt
        Me.btnDetailedPerOR.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnDetailedPerOR.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnDetailedPerOR.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnDetailedPerOR.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.btnDetailedPerOR.ForeColor = System.Drawing.Color.White
        Me.btnDetailedPerOR.Location = New System.Drawing.Point(1851, 236)
        Me.btnDetailedPerOR.Name = "btnDetailedPerOR"
        Me.btnDetailedPerOR.Size = New System.Drawing.Size(100, 100)
        Me.btnDetailedPerOR.TabIndex = 60
        Me.btnDetailedPerOR.Text = "Detailed Per OR"
        Me.btnDetailedPerOR.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        Me.btnDetailedPerOR.UseVisualStyleBackColor = True
        '
        'btnAuditTrail
        '
        Me.btnAuditTrail.BackgroundImage = Global.qResto.My.Resources.Resources.Audit
        Me.btnAuditTrail.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnAuditTrail.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnAuditTrail.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnAuditTrail.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.btnAuditTrail.ForeColor = System.Drawing.Color.White
        Me.btnAuditTrail.Location = New System.Drawing.Point(1851, 342)
        Me.btnAuditTrail.Name = "btnAuditTrail"
        Me.btnAuditTrail.Size = New System.Drawing.Size(100, 101)
        Me.btnAuditTrail.TabIndex = 66
        Me.btnAuditTrail.Text = "Audit Trail"
        Me.btnAuditTrail.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        Me.btnAuditTrail.UseVisualStyleBackColor = True
        '
        'btnESales
        '
        Me.btnESales.BackgroundImage = Global.qResto.My.Resources.Resources.esales2
        Me.btnESales.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnESales.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnESales.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.btnESales.ForeColor = System.Drawing.Color.White
        Me.btnESales.Location = New System.Drawing.Point(1744, 342)
        Me.btnESales.Name = "btnESales"
        Me.btnESales.Size = New System.Drawing.Size(100, 101)
        Me.btnESales.TabIndex = 64
        Me.btnESales.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        Me.btnESales.UseVisualStyleBackColor = True
        '
        'btnVoid
        '
        Me.btnVoid.BackgroundImage = Global.qResto.My.Resources.Resources.REPORTS_Void
        Me.btnVoid.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnVoid.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnVoid.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnVoid.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.btnVoid.ForeColor = System.Drawing.Color.White
        Me.btnVoid.ImageAlign = System.Drawing.ContentAlignment.BottomLeft
        Me.btnVoid.Location = New System.Drawing.Point(1744, 236)
        Me.btnVoid.Name = "btnVoid"
        Me.btnVoid.Size = New System.Drawing.Size(100, 100)
        Me.btnVoid.TabIndex = 44
        Me.btnVoid.Text = "Void"
        Me.btnVoid.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        Me.btnVoid.UseVisualStyleBackColor = True
        '
        'btnReceipt
        '
        Me.btnReceipt.BackgroundImage = Global.qResto.My.Resources.Resources.RESTAURANT_REPORTS_Receipt1
        Me.btnReceipt.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnReceipt.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnReceipt.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnReceipt.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.btnReceipt.ForeColor = System.Drawing.Color.White
        Me.btnReceipt.Location = New System.Drawing.Point(1744, 129)
        Me.btnReceipt.Name = "btnReceipt"
        Me.btnReceipt.Size = New System.Drawing.Size(100, 101)
        Me.btnReceipt.TabIndex = 57
        Me.btnReceipt.Text = "Receipt"
        Me.btnReceipt.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        Me.btnReceipt.UseVisualStyleBackColor = True
        '
        'btnProfit
        '
        Me.btnProfit.BackgroundImage = Global.qResto.My.Resources.Resources.RESTAURANT_REPORTS_Profit1
        Me.btnProfit.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
        Me.btnProfit.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnProfit.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnProfit.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.btnProfit.ForeColor = System.Drawing.Color.White
        Me.btnProfit.Location = New System.Drawing.Point(1637, 129)
        Me.btnProfit.Name = "btnProfit"
        Me.btnProfit.Size = New System.Drawing.Size(101, 101)
        Me.btnProfit.TabIndex = 56
        Me.btnProfit.Text = "Profit"
        Me.btnProfit.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        Me.btnProfit.UseVisualStyleBackColor = True
        '
        'btnComparativeSales
        '
        Me.btnComparativeSales.BackgroundImage = Global.qResto.My.Resources.Resources.REPORTS_Menu_Sales1
        Me.btnComparativeSales.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnComparativeSales.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnComparativeSales.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.btnComparativeSales.ForeColor = System.Drawing.Color.White
        Me.btnComparativeSales.Location = New System.Drawing.Point(1637, 236)
        Me.btnComparativeSales.Name = "btnComparativeSales"
        Me.btnComparativeSales.Size = New System.Drawing.Size(101, 100)
        Me.btnComparativeSales.TabIndex = 59
        Me.btnComparativeSales.Text = "Comparative Sales"
        Me.btnComparativeSales.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        Me.btnComparativeSales.UseVisualStyleBackColor = True
        '
        'btnPWD
        '
        Me.btnPWD.BackgroundImage = Global.qResto.My.Resources.Resources.pwd
        Me.btnPWD.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnPWD.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnPWD.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnPWD.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.btnPWD.ForeColor = System.Drawing.Color.White
        Me.btnPWD.Location = New System.Drawing.Point(1637, 342)
        Me.btnPWD.Name = "btnPWD"
        Me.btnPWD.Size = New System.Drawing.Size(100, 100)
        Me.btnPWD.TabIndex = 63
        Me.btnPWD.Text = "PWD"
        Me.btnPWD.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        Me.btnPWD.UseVisualStyleBackColor = True
        '
        'btnBIRSalesSummary
        '
        Me.btnBIRSalesSummary.BackgroundImage = Global.qResto.My.Resources.Resources.BIR_Sales_Summary
        Me.btnBIRSalesSummary.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnBIRSalesSummary.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnBIRSalesSummary.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnBIRSalesSummary.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.btnBIRSalesSummary.ForeColor = System.Drawing.Color.White
        Me.btnBIRSalesSummary.Location = New System.Drawing.Point(1637, 449)
        Me.btnBIRSalesSummary.Name = "btnBIRSalesSummary"
        Me.btnBIRSalesSummary.Size = New System.Drawing.Size(100, 100)
        Me.btnBIRSalesSummary.TabIndex = 69
        Me.btnBIRSalesSummary.Text = "BIR Sales Summary"
        Me.btnBIRSalesSummary.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        Me.btnBIRSalesSummary.UseVisualStyleBackColor = True
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(1637, 0)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(64, 20)
        Me.Label7.TabIndex = 39
        Me.Label7.Text = "Reports"
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.QTableLayoutPanel1.SetColumnSpan(Me.Label9, 2)
        Me.Label9.Location = New System.Drawing.Point(1408, 0)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(134, 20)
        Me.Label9.TabIndex = 76
        Me.Label9.Text = "Inventory Reports"
        '
        'btnInventoryDetailedReport
        '
        Me.btnInventoryDetailedReport.BackgroundImage = Global.qResto.My.Resources.Resources.Parcel1
        Me.btnInventoryDetailedReport.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.QTableLayoutPanel1.SetColumnSpan(Me.btnInventoryDetailedReport, 2)
        Me.btnInventoryDetailedReport.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnInventoryDetailedReport.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnInventoryDetailedReport.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnInventoryDetailedReport.ForeColor = System.Drawing.Color.White
        Me.btnInventoryDetailedReport.Location = New System.Drawing.Point(1408, 23)
        Me.btnInventoryDetailedReport.Name = "btnInventoryDetailedReport"
        Me.btnInventoryDetailedReport.Size = New System.Drawing.Size(207, 100)
        Me.btnInventoryDetailedReport.TabIndex = 77
        Me.btnInventoryDetailedReport.Text = "Detailed Report"
        Me.btnInventoryDetailedReport.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        Me.btnInventoryDetailedReport.UseVisualStyleBackColor = True
        '
        'btnInventoryCurrentStockReport
        '
        Me.btnInventoryCurrentStockReport.BackgroundImage = Global.qResto.My.Resources.Resources.INVENTORY_REPORTS_Current_Stock2
        Me.btnInventoryCurrentStockReport.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
        Me.btnInventoryCurrentStockReport.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnInventoryCurrentStockReport.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnInventoryCurrentStockReport.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.btnInventoryCurrentStockReport.ForeColor = System.Drawing.Color.White
        Me.btnInventoryCurrentStockReport.Location = New System.Drawing.Point(1408, 129)
        Me.btnInventoryCurrentStockReport.Name = "btnInventoryCurrentStockReport"
        Me.btnInventoryCurrentStockReport.Size = New System.Drawing.Size(101, 101)
        Me.btnInventoryCurrentStockReport.TabIndex = 78
        Me.btnInventoryCurrentStockReport.Text = "Current Stock"
        Me.btnInventoryCurrentStockReport.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        Me.btnInventoryCurrentStockReport.UseVisualStyleBackColor = True
        '
        'btnInventoryStockValueReport
        '
        Me.btnInventoryStockValueReport.BackgroundImage = Global.qResto.My.Resources.Resources.INVENTORY_REPORTS_Stock_Value
        Me.btnInventoryStockValueReport.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
        Me.btnInventoryStockValueReport.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnInventoryStockValueReport.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnInventoryStockValueReport.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.btnInventoryStockValueReport.ForeColor = System.Drawing.Color.White
        Me.btnInventoryStockValueReport.Location = New System.Drawing.Point(1515, 129)
        Me.btnInventoryStockValueReport.Name = "btnInventoryStockValueReport"
        Me.btnInventoryStockValueReport.Size = New System.Drawing.Size(100, 101)
        Me.btnInventoryStockValueReport.TabIndex = 79
        Me.btnInventoryStockValueReport.Text = "Stock Value"
        Me.btnInventoryStockValueReport.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        Me.btnInventoryStockValueReport.UseVisualStyleBackColor = True
        '
        'btnInventoryDeliveryReport
        '
        Me.btnInventoryDeliveryReport.BackgroundImage = Global.qResto.My.Resources.Resources.INVENTORY_REPORTS_Delivery
        Me.btnInventoryDeliveryReport.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnInventoryDeliveryReport.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnInventoryDeliveryReport.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnInventoryDeliveryReport.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.btnInventoryDeliveryReport.ForeColor = System.Drawing.Color.White
        Me.btnInventoryDeliveryReport.Location = New System.Drawing.Point(1408, 236)
        Me.btnInventoryDeliveryReport.Name = "btnInventoryDeliveryReport"
        Me.btnInventoryDeliveryReport.Size = New System.Drawing.Size(101, 100)
        Me.btnInventoryDeliveryReport.TabIndex = 80
        Me.btnInventoryDeliveryReport.Text = "Delivery"
        Me.btnInventoryDeliveryReport.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        Me.btnInventoryDeliveryReport.UseVisualStyleBackColor = True
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.QTableLayoutPanel1.SetColumnSpan(Me.Label10, 2)
        Me.Label10.Location = New System.Drawing.Point(2187, 0)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(108, 20)
        Me.Label10.TabIndex = 81
        Me.Label10.Text = "Other Reports"
        '
        'btnDailyTransactionCount
        '
        Me.btnDailyTransactionCount.BackColor = System.Drawing.Color.Indigo
        Me.btnDailyTransactionCount.BackgroundImage = Global.qResto.My.Resources.Resources.daily_report
        Me.btnDailyTransactionCount.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
        Me.QTableLayoutPanel1.SetColumnSpan(Me.btnDailyTransactionCount, 2)
        Me.btnDailyTransactionCount.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnDailyTransactionCount.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnDailyTransactionCount.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.btnDailyTransactionCount.ForeColor = System.Drawing.Color.White
        Me.btnDailyTransactionCount.Location = New System.Drawing.Point(2187, 23)
        Me.btnDailyTransactionCount.Name = "btnDailyTransactionCount"
        Me.btnDailyTransactionCount.Size = New System.Drawing.Size(206, 100)
        Me.btnDailyTransactionCount.TabIndex = 82
        Me.btnDailyTransactionCount.Text = "Daily Transaction Count"
        Me.btnDailyTransactionCount.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        Me.btnDailyTransactionCount.UseVisualStyleBackColor = False
        '
        'btnStarMallSettings
        '
        Me.btnStarMallSettings.BackColor = System.Drawing.Color.Brown
        Me.btnStarMallSettings.BackgroundImage = Global.qResto.My.Resources.Resources.mall_settings
        Me.btnStarMallSettings.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
        Me.btnStarMallSettings.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnStarMallSettings.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnStarMallSettings.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.btnStarMallSettings.ForeColor = System.Drawing.Color.White
        Me.btnStarMallSettings.Location = New System.Drawing.Point(949, 342)
        Me.btnStarMallSettings.Name = "btnStarMallSettings"
        Me.btnStarMallSettings.Size = New System.Drawing.Size(100, 100)
        Me.btnStarMallSettings.TabIndex = 84
        Me.btnStarMallSettings.Text = "Mall Settings"
        Me.btnStarMallSettings.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        Me.btnStarMallSettings.UseVisualStyleBackColor = False
        '
        'btnMallReport
        '
        Me.btnMallReport.BackColor = System.Drawing.Color.Navy
        Me.btnMallReport.BackgroundImage = Global.qResto.My.Resources.Resources.mall_report
        Me.btnMallReport.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
        Me.btnMallReport.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnMallReport.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnMallReport.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnMallReport.ForeColor = System.Drawing.Color.White
        Me.btnMallReport.Location = New System.Drawing.Point(2187, 129)
        Me.btnMallReport.Name = "btnMallReport"
        Me.btnMallReport.Size = New System.Drawing.Size(100, 101)
        Me.btnMallReport.TabIndex = 85
        Me.btnMallReport.Text = "Mall Report"
        Me.btnMallReport.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        Me.btnMallReport.UseVisualStyleBackColor = False
        '
        'btnMain
        '
        Me.btnMain.BackColor = System.Drawing.Color.RoyalBlue
        Me.btnMain.BackgroundImage = Global.qResto.My.Resources.Resources.MAIN_Restaurant_System2
        Me.btnMain.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.QTableLayoutPanel1.SetColumnSpan(Me.btnMain, 2)
        Me.btnMain.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnMain.Enabled = False
        Me.btnMain.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnMain.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnMain.ForeColor = System.Drawing.Color.White
        Me.btnMain.Location = New System.Drawing.Point(33, 23)
        Me.btnMain.Name = "btnMain"
        Me.QTableLayoutPanel1.SetRowSpan(Me.btnMain, 2)
        Me.btnMain.Size = New System.Drawing.Size(210, 207)
        Me.btnMain.TabIndex = 8
        Me.btnMain.Text = "Restaurant System"
        Me.btnMain.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        Me.btnMain.UseVisualStyleBackColor = False
        '
        'btnVoidOR
        '
        Me.btnVoidOR.BackgroundImage = Global.qResto.My.Resources.Resources.Void3
        Me.btnVoidOR.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
        Me.btnVoidOR.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnVoidOR.Enabled = False
        Me.btnVoidOR.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnVoidOR.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.btnVoidOR.ForeColor = System.Drawing.Color.White
        Me.btnVoidOR.Location = New System.Drawing.Point(33, 236)
        Me.btnVoidOR.Name = "btnVoidOR"
        Me.btnVoidOR.Size = New System.Drawing.Size(105, 100)
        Me.btnVoidOR.TabIndex = 65
        Me.btnVoidOR.Text = "Void"
        Me.btnVoidOR.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        Me.btnVoidOR.UseVisualStyleBackColor = True
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(33, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(45, 20)
        Me.Label1.TabIndex = 10
        Me.Label1.Text = "Main"
        '
        'btnCashBox
        '
        Me.btnCashBox.BackColor = System.Drawing.Color.DarkOrange
        Me.btnCashBox.BackgroundImage = Global.qResto.My.Resources.Resources.cash_box_48
        Me.btnCashBox.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center
        Me.btnCashBox.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnCashBox.Enabled = False
        Me.btnCashBox.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnCashBox.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.btnCashBox.ForeColor = System.Drawing.Color.White
        Me.btnCashBox.ImageAlign = System.Drawing.ContentAlignment.BottomLeft
        Me.btnCashBox.Location = New System.Drawing.Point(144, 236)
        Me.btnCashBox.Name = "btnCashBox"
        Me.btnCashBox.Size = New System.Drawing.Size(99, 100)
        Me.btnCashBox.TabIndex = 86
        Me.btnCashBox.Text = "Cash Box"
        Me.btnCashBox.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        Me.btnCashBox.UseVisualStyleBackColor = False
        '
        'btnPerItemReport
        '
        Me.btnPerItemReport.BackColor = System.Drawing.Color.DarkGoldenrod
        Me.btnPerItemReport.BackgroundImage = Global.qResto.My.Resources.Resources.per_iem_report
        Me.btnPerItemReport.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
        Me.btnPerItemReport.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnPerItemReport.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnPerItemReport.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.btnPerItemReport.ForeColor = System.Drawing.Color.White
        Me.btnPerItemReport.Location = New System.Drawing.Point(2293, 129)
        Me.btnPerItemReport.Name = "btnPerItemReport"
        Me.btnPerItemReport.Size = New System.Drawing.Size(100, 100)
        Me.btnPerItemReport.TabIndex = 83
        Me.btnPerItemReport.Text = "Per Item Report"
        Me.btnPerItemReport.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        Me.btnPerItemReport.UseVisualStyleBackColor = False
        '
        'btnAyalaZReading
        '
        Me.btnAyalaZReading.BackColor = System.Drawing.Color.LightSeaGreen
        Me.btnAyalaZReading.BackgroundImage = Global.qResto.My.Resources.Resources.z_reading_reports_48_png
        Me.btnAyalaZReading.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center
        Me.btnAyalaZReading.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnAyalaZReading.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnAyalaZReading.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.btnAyalaZReading.ForeColor = System.Drawing.Color.White
        Me.btnAyalaZReading.Location = New System.Drawing.Point(2187, 236)
        Me.btnAyalaZReading.Name = "btnAyalaZReading"
        Me.btnAyalaZReading.Size = New System.Drawing.Size(100, 100)
        Me.btnAyalaZReading.TabIndex = 87
        Me.btnAyalaZReading.Text = "Z-Reading"
        Me.btnAyalaZReading.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        Me.btnAyalaZReading.UseVisualStyleBackColor = False
        '
        'btnAyalaMonthlySales
        '
        Me.btnAyalaMonthlySales.BackColor = System.Drawing.Color.DarkOrchid
        Me.btnAyalaMonthlySales.BackgroundImage = Global.qResto.My.Resources.Resources.monthly_sales_report_48
        Me.btnAyalaMonthlySales.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center
        Me.btnAyalaMonthlySales.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnAyalaMonthlySales.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnAyalaMonthlySales.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.btnAyalaMonthlySales.ForeColor = System.Drawing.Color.White
        Me.btnAyalaMonthlySales.Location = New System.Drawing.Point(2293, 236)
        Me.btnAyalaMonthlySales.Name = "btnAyalaMonthlySales"
        Me.btnAyalaMonthlySales.Size = New System.Drawing.Size(100, 100)
        Me.btnAyalaMonthlySales.TabIndex = 88
        Me.btnAyalaMonthlySales.Text = "Monthly Sales"
        Me.btnAyalaMonthlySales.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        Me.btnAyalaMonthlySales.UseVisualStyleBackColor = False
        '
        'ComplimentaryCodeArQButton
        '
        Me.ComplimentaryCodeArQButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.ComplimentaryCodeArQButton.Cursor = System.Windows.Forms.Cursors.Hand
        Me.ComplimentaryCodeArQButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.ComplimentaryCodeArQButton.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.ComplimentaryCodeArQButton.ForeColor = System.Drawing.Color.White
        Me.ComplimentaryCodeArQButton.Location = New System.Drawing.Point(1744, 449)
        Me.ComplimentaryCodeArQButton.Name = "ComplimentaryCodeArQButton"
        Me.ComplimentaryCodeArQButton.Size = New System.Drawing.Size(101, 100)
        Me.ComplimentaryCodeArQButton.TabIndex = 91
        Me.ComplimentaryCodeArQButton.Text = "Complimentary Code AR"
        Me.ComplimentaryCodeArQButton.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        Me.ComplimentaryCodeArQButton.UseVisualStyleBackColor = True
        '
        'btnBIR
        '
        Me.btnBIR.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnBIR.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnBIR.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.btnBIR.ForeColor = System.Drawing.Color.White
        Me.btnBIR.Location = New System.Drawing.Point(371, 449)
        Me.btnBIR.Name = "btnBIR"
        Me.btnBIR.Size = New System.Drawing.Size(100, 100)
        Me.btnBIR.TabIndex = 55
        Me.btnBIR.Text = "BIR"
        Me.btnBIR.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        Me.btnBIR.UseVisualStyleBackColor = True
        Me.btnBIR.Visible = False
        '
        'ComplimentaryCodesQButton
        '
        Me.ComplimentaryCodesQButton.Cursor = System.Windows.Forms.Cursors.Hand
        Me.ComplimentaryCodesQButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.ComplimentaryCodesQButton.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.ComplimentaryCodesQButton.ForeColor = System.Drawing.Color.White
        Me.ComplimentaryCodesQButton.Location = New System.Drawing.Point(371, 342)
        Me.ComplimentaryCodesQButton.Name = "ComplimentaryCodesQButton"
        Me.ComplimentaryCodesQButton.Size = New System.Drawing.Size(100, 100)
        Me.ComplimentaryCodesQButton.TabIndex = 89
        Me.ComplimentaryCodesQButton.Text = "Complimentary Codes"
        Me.ComplimentaryCodesQButton.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        Me.ComplimentaryCodesQButton.UseVisualStyleBackColor = True
        '
        'ComplimentaryCategoryQButton
        '
        Me.ComplimentaryCategoryQButton.Cursor = System.Windows.Forms.Cursors.Hand
        Me.ComplimentaryCategoryQButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.ComplimentaryCategoryQButton.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.ComplimentaryCategoryQButton.ForeColor = System.Drawing.Color.White
        Me.ComplimentaryCategoryQButton.Location = New System.Drawing.Point(265, 342)
        Me.ComplimentaryCategoryQButton.Name = "ComplimentaryCategoryQButton"
        Me.ComplimentaryCategoryQButton.Size = New System.Drawing.Size(100, 100)
        Me.ComplimentaryCategoryQButton.TabIndex = 92
        Me.ComplimentaryCategoryQButton.Text = "Complimentary Category"
        Me.ComplimentaryCategoryQButton.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        Me.ComplimentaryCategoryQButton.UseVisualStyleBackColor = True
        '
        'CloseButton1
        '
        Me.CloseButton1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CloseButton1.BackgroundImage = CType(resources.GetObject("CloseButton1.BackgroundImage"), System.Drawing.Image)
        Me.CloseButton1.Cursor = System.Windows.Forms.Cursors.Hand
        Me.CloseButton1.Location = New System.Drawing.Point(1035, -2)
        Me.CloseButton1.Name = "CloseButton1"
        Me.CloseButton1.Size = New System.Drawing.Size(50, 50)
        Me.CloseButton1.TabIndex = 1
        Me.CloseButton1.TabStop = False
        '
        'MainForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 21.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.Green
        Me.ClientSize = New System.Drawing.Size(1084, 729)
        Me.Controls.Add(Me.QTableLayoutPanel1)
        Me.Controls.Add(Me.lblLogout)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.lblTime)
        Me.Controls.Add(Me.lblDate)
        Me.Controls.Add(Me.lblUser)
        Me.Controls.Add(Me.CloseButton1)
        Me.Controls.Add(Me.lblCompanyName)
        Me.Controls.Add(Me.PictureBox1)
        Me.DoubleBuffered = True
        Me.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ForeColor = System.Drawing.Color.White
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.KeyPreview = True
        Me.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.Name = "MainForm"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Form1"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.QTableLayoutPanel1.ResumeLayout(False)
        Me.QTableLayoutPanel1.PerformLayout()
        CType(Me.CloseButton1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents lblCompanyName As System.Windows.Forms.Label
    Friend WithEvents CloseButton1 As CommonControls.CloseButton
    Friend WithEvents lblUser As System.Windows.Forms.Label
    Friend WithEvents btnRegister As CommonControls.qButton
    Friend WithEvents btnCompanyProfile As CommonControls.qButton
    Friend WithEvents btnMain As CommonControls.qButton
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents btnSystemUser As CommonControls.qButton
    Friend WithEvents btnUserAccess As CommonControls.qButton
    Friend WithEvents btnUserAccount As CommonControls.qButton
    Friend WithEvents lblDate As System.Windows.Forms.Label
    Friend WithEvents lblTime As System.Windows.Forms.Label
    Friend WithEvents timerDateTime As System.Windows.Forms.Timer
    Friend WithEvents PictureBox1 As System.Windows.Forms.PictureBox
    Friend WithEvents btnTableCategory As CommonControls.qButton
    Friend WithEvents btnTables As CommonControls.qButton
    Friend WithEvents btnWaiters As CommonControls.qButton
    Friend WithEvents btnMenuCategory As CommonControls.qButton
    Friend WithEvents btnUnit As CommonControls.qButton
    Friend WithEvents btnLocation As CommonControls.qButton
    Friend WithEvents btnMenu As CommonControls.qButton
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents btnComputerSettings As CommonControls.qButton
    Friend WithEvents btnCustomDiscount As CommonControls.qButton
    Friend WithEvents btnSpecialDiscount As CommonControls.qButton
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents lblLogout As System.Windows.Forms.LinkLabel
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents btnSalesSummary As CommonControls.qButton
    Friend WithEvents btnMenuSales As CommonControls.qButton
    Friend WithEvents btnTopNMenus As CommonControls.qButton
    Friend WithEvents btnVoid As CommonControls.qButton
    Friend WithEvents btnCreditCard As CommonControls.qButton
    Friend WithEvents btnPersonalCredit As CommonControls.qButton
    Friend WithEvents QTableLayoutPanel1 As CommonControls.qTableLayoutPanel
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents TimerAlarm As System.Windows.Forms.Timer
    Friend WithEvents btnDelivery As CommonControls.qButton
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents btnStock As CommonControls.qButton
    Friend WithEvents btnCustomer As CommonControls.qButton
    Friend WithEvents btnBIR As CommonControls.qButton
    Friend WithEvents btnProfit As CommonControls.qButton
    Friend WithEvents btnReceipt As CommonControls.qButton
    Friend WithEvents btnDailyGrossSales As CommonControls.qButton
    Friend WithEvents btnComparativeSales As CommonControls.qButton
    Friend WithEvents btnDetailedPerOR As CommonControls.qButton
    Friend WithEvents btnSeniorCitizen As CommonControls.qButton
    Friend WithEvents btnDailySales As CommonControls.qButton
    Friend WithEvents btnPWD As CommonControls.qButton
    Friend WithEvents btnESales As CommonControls.qButton
    Friend WithEvents btnVoidOR As CommonControls.qButton
    Friend WithEvents btnAuditTrail As CommonControls.qButton
    Friend WithEvents btnEJournal As CommonControls.qButton
    Friend WithEvents btnVoidTransaction As CommonControls.qButton
    Friend WithEvents btnBIRSalesSummary As CommonControls.qButton
    Friend WithEvents btnSupplier As CommonControls.qButton
    Friend WithEvents btnBackUpDatabase As CommonControls.qButton
    Friend WithEvents btnRestoreDatabase As CommonControls.qButton
    Friend WithEvents btnStockValue As CommonControls.qButton
    Friend WithEvents btnInventoryItems As CommonControls.qButton
    Friend WithEvents btnMenuIngredients As CommonControls.qButton
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents btnInventoryDetailedReport As CommonControls.qButton
    Friend WithEvents btnInventoryCurrentStockReport As CommonControls.qButton
    Friend WithEvents btnInventoryStockValueReport As CommonControls.qButton
    Friend WithEvents btnInventoryDeliveryReport As CommonControls.qButton
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents btnDailyTransactionCount As CommonControls.qButton
    Friend WithEvents btnPerItemReport As CommonControls.qButton
    Friend WithEvents btnStarMallSettings As CommonControls.qButton
    Friend WithEvents btnMallReport As CommonControls.qButton
    Friend WithEvents btnCashBox As CommonControls.qButton
    Friend WithEvents TimerCutoff As System.Windows.Forms.Timer
    Friend WithEvents TimerUploadingOfSales As System.Windows.Forms.Timer
    Friend WithEvents BackgroundWorker1 As System.ComponentModel.BackgroundWorker
    Friend WithEvents btnAyalaZReading As CommonControls.qButton
    Friend WithEvents btnAyalaMonthlySales As CommonControls.qButton
    Friend WithEvents ComplimentaryCodesQButton As CommonControls.qButton
    Friend WithEvents ComplimentaryCodeArQButton As CommonControls.qButton
    Friend WithEvents ComplimentaryCategoryQButton As CommonControls.qButton
End Class
