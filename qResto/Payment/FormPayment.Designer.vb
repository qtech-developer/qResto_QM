<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormPayment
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
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.lblTotal = New System.Windows.Forms.Label()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.txtCustomerCount = New System.Windows.Forms.NumericUpDown()
        Me.lblTable = New System.Windows.Forms.Label()
        Me.lblTransactionID = New System.Windows.Forms.Label()
        Me.btnAddCustomer = New CommonControls.qButton()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.QDataGridView1 = New CommonControls.qDataGridView()
        Me.clmnID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.clmnName = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.clmnQTY = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.clmnAmount = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.clmnSplit = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.clmnPrice = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.clmncost = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.clmnremarks = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.clmndate = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.clmnorder_type_id = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.clmnTable = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.clmnMenuID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.GroupBox3 = New System.Windows.Forms.GroupBox()
        Me.ModeOfPaymentComboBox = New System.Windows.Forms.ComboBox()
        Me.btnOK = New CommonControls.qButton()
        Me.grpBoxGC = New System.Windows.Forms.GroupBox()
        Me.Label15 = New System.Windows.Forms.Label()
        Me.txtGCAmount = New CommonControls.qTextBoxNumeric()
        Me.txtGCCode = New CommonControls.qTextBox()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.txtGCCardNo = New CommonControls.qTextBox()
        Me.grpBoxCheque = New System.Windows.Forms.GroupBox()
        Me.txtChequeDate = New System.Windows.Forms.DateTimePicker()
        Me.txtChequeBankName = New CommonControls.qTextBox()
        Me.Label22 = New System.Windows.Forms.Label()
        Me.Label25 = New System.Windows.Forms.Label()
        Me.txtChequeAmount = New CommonControls.qTextBoxNumeric()
        Me.txtChequeNo = New CommonControls.qTextBox()
        Me.Label26 = New System.Windows.Forms.Label()
        Me.Label27 = New System.Windows.Forms.Label()
        Me.CreditGroupBox = New System.Windows.Forms.GroupBox()
        Me.CreditRemarksQTextBox = New CommonControls.qTextBox()
        Me.Label40 = New System.Windows.Forms.Label()
        Me.CreditCompanyLabel = New System.Windows.Forms.Label()
        Me.CreditNameLabel = New System.Windows.Forms.Label()
        Me.CreditAmountQTextBoxNumeric = New CommonControls.qTextBoxNumeric()
        Me.CreditCodeQTextBox = New CommonControls.qTextBox()
        Me.Label36 = New System.Windows.Forms.Label()
        Me.Label37 = New System.Windows.Forms.Label()
        Me.Label38 = New System.Windows.Forms.Label()
        Me.Label39 = New System.Windows.Forms.Label()
        Me.FoodPandaGroupBox = New System.Windows.Forms.GroupBox()
        Me.FPAmountQTextBoxNumeric = New CommonControls.qTextBoxNumeric()
        Me.FPOrderNoQTextBox2 = New CommonControls.qTextBox()
        Me.FPDetailsQTextBox = New CommonControls.qTextBox()
        Me.Label41 = New System.Windows.Forms.Label()
        Me.Label43 = New System.Windows.Forms.Label()
        Me.Label44 = New System.Windows.Forms.Label()
        Me.PaymayaGroupBox = New System.Windows.Forms.GroupBox()
        Me.PaymayaAmountQTextBoxNumeric = New CommonControls.qTextBoxNumeric()
        Me.PaymayaRefNumberQTextBox = New CommonControls.qTextBox()
        Me.PaymayaAccountQTextBox = New CommonControls.qTextBox()
        Me.PaymayaNameQTextBox = New CommonControls.qTextBox()
        Me.Label32 = New System.Windows.Forms.Label()
        Me.Label33 = New System.Windows.Forms.Label()
        Me.Label34 = New System.Windows.Forms.Label()
        Me.Label35 = New System.Windows.Forms.Label()
        Me.GcashGroupBox = New System.Windows.Forms.GroupBox()
        Me.GcashAmountQTextBoxNumeric = New CommonControls.qTextBoxNumeric()
        Me.GCashRefrenceQTextBox = New CommonControls.qTextBox()
        Me.GcashNumberQTextBox = New CommonControls.qTextBox()
        Me.GcashNameQTextBox = New CommonControls.qTextBox()
        Me.Label31 = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.grpBoxCash = New System.Windows.Forms.GroupBox()
        Me.GroupBox4 = New System.Windows.Forms.GroupBox()
        Me.btn20 = New CommonControls.qButton()
        Me.btn1000 = New CommonControls.qButton()
        Me.btn10 = New CommonControls.qButton()
        Me.btn500 = New CommonControls.qButton()
        Me.btn5 = New CommonControls.qButton()
        Me.btn200 = New CommonControls.qButton()
        Me.btn1 = New CommonControls.qButton()
        Me.btn100 = New CommonControls.qButton()
        Me.btn50 = New CommonControls.qButton()
        Me.btnClear = New CommonControls.qButton()
        Me.btnExactAmount = New CommonControls.qButton()
        Me.btnCash0 = New CommonControls.qButton()
        Me.btnCash9 = New CommonControls.qButton()
        Me.btnCash8 = New CommonControls.qButton()
        Me.btnCash7 = New CommonControls.qButton()
        Me.btnCash6 = New CommonControls.qButton()
        Me.btnCash5 = New CommonControls.qButton()
        Me.btnCash4 = New CommonControls.qButton()
        Me.btnCash3 = New CommonControls.qButton()
        Me.btnCash2 = New CommonControls.qButton()
        Me.btnCash1 = New CommonControls.qButton()
        Me.txtCash = New CommonControls.qTextBoxNumeric()
        Me.grpBoxPersonalCredit = New System.Windows.Forms.GroupBox()
        Me.txtPCContactNo = New CommonControls.qTextBox()
        Me.txtPCTerms = New CommonControls.qTextBox()
        Me.Label30 = New System.Windows.Forms.Label()
        Me.txtPCAddress = New CommonControls.qTextBox()
        Me.Label23 = New System.Windows.Forms.Label()
        Me.Label24 = New System.Windows.Forms.Label()
        Me.txtPCAmount = New CommonControls.qTextBoxNumeric()
        Me.txtPCName = New CommonControls.qTextBox()
        Me.Label28 = New System.Windows.Forms.Label()
        Me.Label29 = New System.Windows.Forms.Label()
        Me.grpBoxCreditCard = New System.Windows.Forms.GroupBox()
        Me.txtCCExpiryDate = New System.Windows.Forms.DateTimePicker()
        Me.txtCCCardNumber = New CommonControls.qTextBox()
        Me.txtCCCode = New CommonControls.qTextBox()
        Me.txtCCCardProvider = New CommonControls.qTextBox()
        Me.Label21 = New System.Windows.Forms.Label()
        Me.Label20 = New System.Windows.Forms.Label()
        Me.Label19 = New System.Windows.Forms.Label()
        Me.Label16 = New System.Windows.Forms.Label()
        Me.txtCCAmount = New CommonControls.qTextBoxNumeric()
        Me.txtCCName = New CommonControls.qTextBox()
        Me.Label17 = New System.Windows.Forms.Label()
        Me.Label18 = New System.Windows.Forms.Label()
        Me.GroupBox5 = New System.Windows.Forms.GroupBox()
        Me.GroupBox7 = New System.Windows.Forms.GroupBox()
        Me.lblCustomDiscount = New System.Windows.Forms.Label()
        Me.lblHolderName = New System.Windows.Forms.Label()
        Me.txtControlNo = New CommonControls.qTextBox()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.GroupBox6 = New System.Windows.Forms.GroupBox()
        Me.rbtnSPLPHP = New System.Windows.Forms.RadioButton()
        Me.rbtnSPLPercent = New System.Windows.Forms.RadioButton()
        Me.txtSPLDiscount = New CommonControls.qTextBoxNumeric()
        Me.ddlSpecialDiscount = New System.Windows.Forms.ComboBox()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.btnBliilingStatement = New CommonControls.qButton()
        Me.btnClose = New CommonControls.qButton()
        Me.lblNetworkStatus = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.lblCompanyName = New System.Windows.Forms.Label()
        Me.BackgroundWorker1 = New System.ComponentModel.BackgroundWorker()
        Me.TimerPingServer = New System.Windows.Forms.Timer(Me.components)
        Me.GrabFoodGroupBox = New System.Windows.Forms.GroupBox()
        Me.GFAmountQTextBoxNumeric = New CommonControls.qTextBoxNumeric()
        Me.GFOrderNoQTextBox = New CommonControls.qTextBox()
        Me.GFDetailsQTextBox = New CommonControls.qTextBox()
        Me.Label42 = New System.Windows.Forms.Label()
        Me.Label45 = New System.Windows.Forms.Label()
        Me.Label46 = New System.Windows.Forms.Label()
        Me.GroupBox1.SuspendLayout()
        CType(Me.txtCustomerCount, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox2.SuspendLayout()
        CType(Me.QDataGridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox3.SuspendLayout()
        Me.grpBoxGC.SuspendLayout()
        Me.grpBoxCheque.SuspendLayout()
        Me.CreditGroupBox.SuspendLayout()
        Me.FoodPandaGroupBox.SuspendLayout()
        Me.PaymayaGroupBox.SuspendLayout()
        Me.GcashGroupBox.SuspendLayout()
        Me.grpBoxCash.SuspendLayout()
        Me.GroupBox4.SuspendLayout()
        Me.grpBoxPersonalCredit.SuspendLayout()
        Me.grpBoxCreditCard.SuspendLayout()
        Me.GroupBox5.SuspendLayout()
        Me.GroupBox7.SuspendLayout()
        Me.GroupBox6.SuspendLayout()
        Me.GrabFoodGroupBox.SuspendLayout()
        Me.SuspendLayout()
        '
        'lblTotal
        '
        Me.lblTotal.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblTotal.BackColor = System.Drawing.Color.Black
        Me.lblTotal.Font = New System.Drawing.Font("Segoe UI", 40.0!)
        Me.lblTotal.ForeColor = System.Drawing.Color.Lime
        Me.lblTotal.Location = New System.Drawing.Point(0, 1)
        Me.lblTotal.Name = "lblTotal"
        Me.lblTotal.Size = New System.Drawing.Size(1253, 75)
        Me.lblTotal.TabIndex = 0
        Me.lblTotal.Text = "0.00"
        Me.lblTotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.txtCustomerCount)
        Me.GroupBox1.Controls.Add(Me.lblTable)
        Me.GroupBox1.Controls.Add(Me.lblTransactionID)
        Me.GroupBox1.Controls.Add(Me.btnAddCustomer)
        Me.GroupBox1.Controls.Add(Me.Label4)
        Me.GroupBox1.Controls.Add(Me.Label3)
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.ForeColor = System.Drawing.Color.White
        Me.GroupBox1.Location = New System.Drawing.Point(12, 79)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(265, 244)
        Me.GroupBox1.TabIndex = 1
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Information"
        '
        'txtCustomerCount
        '
        Me.txtCustomerCount.Location = New System.Drawing.Point(153, 86)
        Me.txtCustomerCount.Maximum = New Decimal(New Integer() {1000, 0, 0, 0})
        Me.txtCustomerCount.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        Me.txtCustomerCount.Name = "txtCustomerCount"
        Me.txtCustomerCount.Size = New System.Drawing.Size(64, 29)
        Me.txtCustomerCount.TabIndex = 8
        Me.txtCustomerCount.Value = New Decimal(New Integer() {1, 0, 0, 0})
        '
        'lblTable
        '
        Me.lblTable.AutoSize = True
        Me.lblTable.Location = New System.Drawing.Point(149, 55)
        Me.lblTable.Name = "lblTable"
        Me.lblTable.Size = New System.Drawing.Size(45, 21)
        Me.lblTable.TabIndex = 7
        Me.lblTable.Text = "Table"
        '
        'lblTransactionID
        '
        Me.lblTransactionID.AutoSize = True
        Me.lblTransactionID.Location = New System.Drawing.Point(149, 25)
        Me.lblTransactionID.Name = "lblTransactionID"
        Me.lblTransactionID.Size = New System.Drawing.Size(19, 21)
        Me.lblTransactionID.TabIndex = 6
        Me.lblTransactionID.Text = "0"
        '
        'btnAddCustomer
        '
        Me.btnAddCustomer.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnAddCustomer.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnAddCustomer.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAddCustomer.ForeColor = System.Drawing.Color.White
        Me.btnAddCustomer.Location = New System.Drawing.Point(12, 121)
        Me.btnAddCustomer.Name = "btnAddCustomer"
        Me.btnAddCustomer.Size = New System.Drawing.Size(245, 40)
        Me.btnAddCustomer.TabIndex = 5
        Me.btnAddCustomer.Text = "Add Customer"
        Me.btnAddCustomer.UseVisualStyleBackColor = True
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(20, 88)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(127, 21)
        Me.Label4.TabIndex = 2
        Me.Label4.Text = "Customer Count:"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(20, 55)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(48, 21)
        Me.Label3.TabIndex = 1
        Me.Label3.Text = "Table:"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(20, 25)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(111, 21)
        Me.Label2.TabIndex = 0
        Me.Label2.Text = "Transaction ID:"
        '
        'GroupBox2
        '
        Me.GroupBox2.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.GroupBox2.Controls.Add(Me.QDataGridView1)
        Me.GroupBox2.ForeColor = System.Drawing.Color.White
        Me.GroupBox2.Location = New System.Drawing.Point(283, 79)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(523, 521)
        Me.GroupBox2.TabIndex = 2
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Orders"
        '
        'QDataGridView1
        '
        Me.QDataGridView1.AllowUserToAddRows = False
        Me.QDataGridView1.AllowUserToDeleteRows = False
        Me.QDataGridView1.AllowUserToResizeRows = False
        Me.QDataGridView1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.QDataGridView1.BackgroundColor = System.Drawing.Color.DarkGreen
        Me.QDataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.QDataGridView1.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.clmnID, Me.clmnName, Me.clmnQTY, Me.clmnAmount, Me.clmnSplit, Me.clmnPrice, Me.clmncost, Me.clmnremarks, Me.clmndate, Me.clmnorder_type_id, Me.clmnTable, Me.clmnMenuID})
        Me.QDataGridView1.Location = New System.Drawing.Point(6, 28)
        Me.QDataGridView1.Name = "QDataGridView1"
        Me.QDataGridView1.RowHeadersVisible = False
        Me.QDataGridView1.RowTemplate.DefaultCellStyle.ForeColor = System.Drawing.Color.Black
        Me.QDataGridView1.Size = New System.Drawing.Size(511, 481)
        Me.QDataGridView1.TabIndex = 0
        '
        'clmnID
        '
        Me.clmnID.DataPropertyName = "id"
        Me.clmnID.HeaderText = "ID"
        Me.clmnID.Name = "clmnID"
        Me.clmnID.ReadOnly = True
        Me.clmnID.Visible = False
        '
        'clmnName
        '
        Me.clmnName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.clmnName.DataPropertyName = "name"
        Me.clmnName.HeaderText = "Name"
        Me.clmnName.Name = "clmnName"
        Me.clmnName.ReadOnly = True
        '
        'clmnQTY
        '
        Me.clmnQTY.DataPropertyName = "qty"
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle3.Format = "n2"
        Me.clmnQTY.DefaultCellStyle = DataGridViewCellStyle3
        Me.clmnQTY.HeaderText = "QTY"
        Me.clmnQTY.Name = "clmnQTY"
        Me.clmnQTY.ReadOnly = True
        Me.clmnQTY.Width = 60
        '
        'clmnAmount
        '
        Me.clmnAmount.DataPropertyName = "total"
        DataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle4.Format = "n2"
        Me.clmnAmount.DefaultCellStyle = DataGridViewCellStyle4
        Me.clmnAmount.HeaderText = "Amount"
        Me.clmnAmount.Name = "clmnAmount"
        Me.clmnAmount.ReadOnly = True
        Me.clmnAmount.Width = 80
        '
        'clmnSplit
        '
        Me.clmnSplit.HeaderText = "Split"
        Me.clmnSplit.Name = "clmnSplit"
        Me.clmnSplit.Width = 50
        '
        'clmnPrice
        '
        Me.clmnPrice.DataPropertyName = "price"
        Me.clmnPrice.HeaderText = "Price"
        Me.clmnPrice.Name = "clmnPrice"
        Me.clmnPrice.ReadOnly = True
        Me.clmnPrice.Visible = False
        '
        'clmncost
        '
        Me.clmncost.DataPropertyName = "cost"
        Me.clmncost.HeaderText = "cost"
        Me.clmncost.Name = "clmncost"
        Me.clmncost.ReadOnly = True
        Me.clmncost.Visible = False
        '
        'clmnremarks
        '
        Me.clmnremarks.DataPropertyName = "remarks"
        Me.clmnremarks.HeaderText = "remarks"
        Me.clmnremarks.Name = "clmnremarks"
        Me.clmnremarks.ReadOnly = True
        Me.clmnremarks.Visible = False
        '
        'clmndate
        '
        Me.clmndate.DataPropertyName = "date"
        Me.clmndate.HeaderText = "date"
        Me.clmndate.Name = "clmndate"
        Me.clmndate.ReadOnly = True
        Me.clmndate.Visible = False
        '
        'clmnorder_type_id
        '
        Me.clmnorder_type_id.DataPropertyName = "order_type_id"
        Me.clmnorder_type_id.HeaderText = "order_type_id"
        Me.clmnorder_type_id.Name = "clmnorder_type_id"
        Me.clmnorder_type_id.ReadOnly = True
        Me.clmnorder_type_id.Visible = False
        '
        'clmnTable
        '
        Me.clmnTable.DataPropertyName = "table_name"
        Me.clmnTable.HeaderText = "Table"
        Me.clmnTable.Name = "clmnTable"
        Me.clmnTable.ReadOnly = True
        Me.clmnTable.Visible = False
        '
        'clmnMenuID
        '
        Me.clmnMenuID.DataPropertyName = "menu_id"
        Me.clmnMenuID.HeaderText = "MenuID"
        Me.clmnMenuID.Name = "clmnMenuID"
        Me.clmnMenuID.ReadOnly = True
        Me.clmnMenuID.Visible = False
        '
        'GroupBox3
        '
        Me.GroupBox3.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.GroupBox3.Controls.Add(Me.ModeOfPaymentComboBox)
        Me.GroupBox3.Controls.Add(Me.btnOK)
        Me.GroupBox3.Controls.Add(Me.grpBoxGC)
        Me.GroupBox3.Controls.Add(Me.grpBoxCheque)
        Me.GroupBox3.Controls.Add(Me.CreditGroupBox)
        Me.GroupBox3.Controls.Add(Me.FoodPandaGroupBox)
        Me.GroupBox3.Controls.Add(Me.GrabFoodGroupBox)
        Me.GroupBox3.Controls.Add(Me.PaymayaGroupBox)
        Me.GroupBox3.Controls.Add(Me.GcashGroupBox)
        Me.GroupBox3.Controls.Add(Me.grpBoxCash)
        Me.GroupBox3.Controls.Add(Me.grpBoxPersonalCredit)
        Me.GroupBox3.Controls.Add(Me.grpBoxCreditCard)
        Me.GroupBox3.ForeColor = System.Drawing.Color.White
        Me.GroupBox3.Location = New System.Drawing.Point(812, 79)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(434, 521)
        Me.GroupBox3.TabIndex = 3
        Me.GroupBox3.TabStop = False
        Me.GroupBox3.Text = "Payment"
        '
        'ModeOfPaymentComboBox
        '
        Me.ModeOfPaymentComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ModeOfPaymentComboBox.FormattingEnabled = True
        Me.ModeOfPaymentComboBox.Items.AddRange(New Object() {"Cash", "Cheque", "Credit Card", "Personal Credit", "Gift Check", "Gcash", "Paymaya", "Credit", "Food Panda", "Grab Food"})
        Me.ModeOfPaymentComboBox.Location = New System.Drawing.Point(5, 28)
        Me.ModeOfPaymentComboBox.Name = "ModeOfPaymentComboBox"
        Me.ModeOfPaymentComboBox.Size = New System.Drawing.Size(419, 29)
        Me.ModeOfPaymentComboBox.TabIndex = 6
        '
        'btnOK
        '
        Me.btnOK.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnOK.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnOK.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnOK.Font = New System.Drawing.Font("Segoe UI", 20.0!)
        Me.btnOK.ForeColor = System.Drawing.Color.White
        Me.btnOK.Location = New System.Drawing.Point(5, 465)
        Me.btnOK.Name = "btnOK"
        Me.btnOK.Size = New System.Drawing.Size(423, 50)
        Me.btnOK.TabIndex = 15
        Me.btnOK.Text = "OK"
        Me.btnOK.UseVisualStyleBackColor = True
        '
        'grpBoxGC
        '
        Me.grpBoxGC.Controls.Add(Me.Label15)
        Me.grpBoxGC.Controls.Add(Me.txtGCAmount)
        Me.grpBoxGC.Controls.Add(Me.txtGCCode)
        Me.grpBoxGC.Controls.Add(Me.Label14)
        Me.grpBoxGC.Controls.Add(Me.Label13)
        Me.grpBoxGC.Controls.Add(Me.txtGCCardNo)
        Me.grpBoxGC.ForeColor = System.Drawing.Color.White
        Me.grpBoxGC.Location = New System.Drawing.Point(6, 122)
        Me.grpBoxGC.Name = "grpBoxGC"
        Me.grpBoxGC.Size = New System.Drawing.Size(291, 140)
        Me.grpBoxGC.TabIndex = 6
        Me.grpBoxGC.TabStop = False
        Me.grpBoxGC.Text = "GC"
        Me.grpBoxGC.Visible = False
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.Location = New System.Drawing.Point(6, 95)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(69, 21)
        Me.Label15.TabIndex = 5
        Me.Label15.Text = "Amount:"
        '
        'txtGCAmount
        '
        Me.txtGCAmount.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtGCAmount.Location = New System.Drawing.Point(82, 92)
        Me.txtGCAmount.Name = "txtGCAmount"
        Me.txtGCAmount.Size = New System.Drawing.Size(200, 29)
        Me.txtGCAmount.TabIndex = 4
        '
        'txtGCCode
        '
        Me.txtGCCode.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtGCCode.Location = New System.Drawing.Point(83, 57)
        Me.txtGCCode.Name = "txtGCCode"
        Me.txtGCCode.Size = New System.Drawing.Size(200, 29)
        Me.txtGCCode.TabIndex = 3
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.Location = New System.Drawing.Point(6, 60)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(49, 21)
        Me.Label14.TabIndex = 2
        Me.Label14.Text = "Code:"
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Location = New System.Drawing.Point(6, 25)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(71, 21)
        Me.Label13.TabIndex = 1
        Me.Label13.Text = "Card No:"
        '
        'txtGCCardNo
        '
        Me.txtGCCardNo.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtGCCardNo.Location = New System.Drawing.Point(83, 22)
        Me.txtGCCardNo.Name = "txtGCCardNo"
        Me.txtGCCardNo.Size = New System.Drawing.Size(200, 29)
        Me.txtGCCardNo.TabIndex = 0
        '
        'grpBoxCheque
        '
        Me.grpBoxCheque.Controls.Add(Me.txtChequeDate)
        Me.grpBoxCheque.Controls.Add(Me.txtChequeBankName)
        Me.grpBoxCheque.Controls.Add(Me.Label22)
        Me.grpBoxCheque.Controls.Add(Me.Label25)
        Me.grpBoxCheque.Controls.Add(Me.txtChequeAmount)
        Me.grpBoxCheque.Controls.Add(Me.txtChequeNo)
        Me.grpBoxCheque.Controls.Add(Me.Label26)
        Me.grpBoxCheque.Controls.Add(Me.Label27)
        Me.grpBoxCheque.ForeColor = System.Drawing.Color.White
        Me.grpBoxCheque.Location = New System.Drawing.Point(5, 122)
        Me.grpBoxCheque.Name = "grpBoxCheque"
        Me.grpBoxCheque.Size = New System.Drawing.Size(310, 167)
        Me.grpBoxCheque.TabIndex = 12
        Me.grpBoxCheque.TabStop = False
        Me.grpBoxCheque.Text = "Cheque"
        Me.grpBoxCheque.Visible = False
        '
        'txtChequeDate
        '
        Me.txtChequeDate.CustomFormat = "MMMM dd, yyyy"
        Me.txtChequeDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.txtChequeDate.Location = New System.Drawing.Point(101, 22)
        Me.txtChequeDate.Name = "txtChequeDate"
        Me.txtChequeDate.Size = New System.Drawing.Size(200, 29)
        Me.txtChequeDate.TabIndex = 13
        '
        'txtChequeBankName
        '
        Me.txtChequeBankName.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtChequeBankName.Location = New System.Drawing.Point(101, 92)
        Me.txtChequeBankName.Name = "txtChequeBankName"
        Me.txtChequeBankName.Size = New System.Drawing.Size(200, 29)
        Me.txtChequeBankName.TabIndex = 9
        '
        'Label22
        '
        Me.Label22.AutoSize = True
        Me.Label22.Location = New System.Drawing.Point(7, 130)
        Me.Label22.Name = "Label22"
        Me.Label22.Size = New System.Drawing.Size(69, 21)
        Me.Label22.TabIndex = 8
        Me.Label22.Text = "Amount:"
        '
        'Label25
        '
        Me.Label25.AutoSize = True
        Me.Label25.Location = New System.Drawing.Point(5, 95)
        Me.Label25.Name = "Label25"
        Me.Label25.Size = New System.Drawing.Size(93, 21)
        Me.Label25.TabIndex = 5
        Me.Label25.Text = "Bank Name:"
        '
        'txtChequeAmount
        '
        Me.txtChequeAmount.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtChequeAmount.Location = New System.Drawing.Point(101, 127)
        Me.txtChequeAmount.Name = "txtChequeAmount"
        Me.txtChequeAmount.Size = New System.Drawing.Size(200, 29)
        Me.txtChequeAmount.TabIndex = 4
        '
        'txtChequeNo
        '
        Me.txtChequeNo.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtChequeNo.Location = New System.Drawing.Point(101, 57)
        Me.txtChequeNo.Name = "txtChequeNo"
        Me.txtChequeNo.Size = New System.Drawing.Size(200, 29)
        Me.txtChequeNo.TabIndex = 3
        '
        'Label26
        '
        Me.Label26.AutoSize = True
        Me.Label26.Location = New System.Drawing.Point(5, 60)
        Me.Label26.Name = "Label26"
        Me.Label26.Size = New System.Drawing.Size(91, 21)
        Me.Label26.TabIndex = 2
        Me.Label26.Text = "Cheque No:"
        '
        'Label27
        '
        Me.Label27.AutoSize = True
        Me.Label27.Location = New System.Drawing.Point(5, 25)
        Me.Label27.Name = "Label27"
        Me.Label27.Size = New System.Drawing.Size(45, 21)
        Me.Label27.TabIndex = 1
        Me.Label27.Text = "Date:"
        '
        'CreditGroupBox
        '
        Me.CreditGroupBox.BackColor = System.Drawing.Color.DarkGreen
        Me.CreditGroupBox.Controls.Add(Me.CreditRemarksQTextBox)
        Me.CreditGroupBox.Controls.Add(Me.Label40)
        Me.CreditGroupBox.Controls.Add(Me.CreditCompanyLabel)
        Me.CreditGroupBox.Controls.Add(Me.CreditNameLabel)
        Me.CreditGroupBox.Controls.Add(Me.CreditAmountQTextBoxNumeric)
        Me.CreditGroupBox.Controls.Add(Me.CreditCodeQTextBox)
        Me.CreditGroupBox.Controls.Add(Me.Label36)
        Me.CreditGroupBox.Controls.Add(Me.Label37)
        Me.CreditGroupBox.Controls.Add(Me.Label38)
        Me.CreditGroupBox.Controls.Add(Me.Label39)
        Me.CreditGroupBox.ForeColor = System.Drawing.Color.White
        Me.CreditGroupBox.Location = New System.Drawing.Point(5, 70)
        Me.CreditGroupBox.Name = "CreditGroupBox"
        Me.CreditGroupBox.Size = New System.Drawing.Size(419, 388)
        Me.CreditGroupBox.TabIndex = 18
        Me.CreditGroupBox.TabStop = False
        Me.CreditGroupBox.Text = "Credit"
        Me.CreditGroupBox.Visible = False
        '
        'CreditRemarksQTextBox
        '
        Me.CreditRemarksQTextBox.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CreditRemarksQTextBox.Location = New System.Drawing.Point(125, 145)
        Me.CreditRemarksQTextBox.Multiline = True
        Me.CreditRemarksQTextBox.Name = "CreditRemarksQTextBox"
        Me.CreditRemarksQTextBox.Size = New System.Drawing.Size(277, 61)
        Me.CreditRemarksQTextBox.TabIndex = 7
        '
        'Label40
        '
        Me.Label40.AutoSize = True
        Me.Label40.Location = New System.Drawing.Point(19, 215)
        Me.Label40.Name = "Label40"
        Me.Label40.Size = New System.Drawing.Size(69, 21)
        Me.Label40.TabIndex = 12
        Me.Label40.Text = "Amount:"
        '
        'CreditCompanyLabel
        '
        Me.CreditCompanyLabel.AutoSize = True
        Me.CreditCompanyLabel.Location = New System.Drawing.Point(122, 110)
        Me.CreditCompanyLabel.Name = "CreditCompanyLabel"
        Me.CreditCompanyLabel.Size = New System.Drawing.Size(0, 21)
        Me.CreditCompanyLabel.TabIndex = 11
        '
        'CreditNameLabel
        '
        Me.CreditNameLabel.AutoSize = True
        Me.CreditNameLabel.Location = New System.Drawing.Point(122, 74)
        Me.CreditNameLabel.Name = "CreditNameLabel"
        Me.CreditNameLabel.Size = New System.Drawing.Size(0, 21)
        Me.CreditNameLabel.TabIndex = 10
        '
        'CreditAmountQTextBoxNumeric
        '
        Me.CreditAmountQTextBoxNumeric.Enabled = False
        Me.CreditAmountQTextBoxNumeric.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CreditAmountQTextBoxNumeric.Location = New System.Drawing.Point(125, 214)
        Me.CreditAmountQTextBoxNumeric.Name = "CreditAmountQTextBoxNumeric"
        Me.CreditAmountQTextBoxNumeric.Size = New System.Drawing.Size(277, 29)
        Me.CreditAmountQTextBoxNumeric.TabIndex = 8
        '
        'CreditCodeQTextBox
        '
        Me.CreditCodeQTextBox.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CreditCodeQTextBox.Location = New System.Drawing.Point(125, 34)
        Me.CreditCodeQTextBox.Name = "CreditCodeQTextBox"
        Me.CreditCodeQTextBox.Size = New System.Drawing.Size(276, 29)
        Me.CreditCodeQTextBox.TabIndex = 6
        '
        'Label36
        '
        Me.Label36.AutoSize = True
        Me.Label36.Location = New System.Drawing.Point(21, 144)
        Me.Label36.Name = "Label36"
        Me.Label36.Size = New System.Drawing.Size(74, 21)
        Me.Label36.TabIndex = 5
        Me.Label36.Text = "Remarks:"
        '
        'Label37
        '
        Me.Label37.AutoSize = True
        Me.Label37.Location = New System.Drawing.Point(19, 110)
        Me.Label37.Name = "Label37"
        Me.Label37.Size = New System.Drawing.Size(80, 21)
        Me.Label37.TabIndex = 4
        Me.Label37.Text = "Company:"
        '
        'Label38
        '
        Me.Label38.AutoSize = True
        Me.Label38.Location = New System.Drawing.Point(19, 75)
        Me.Label38.Name = "Label38"
        Me.Label38.Size = New System.Drawing.Size(55, 21)
        Me.Label38.TabIndex = 3
        Me.Label38.Text = "Name:"
        '
        'Label39
        '
        Me.Label39.AutoSize = True
        Me.Label39.Location = New System.Drawing.Point(19, 37)
        Me.Label39.Name = "Label39"
        Me.Label39.Size = New System.Drawing.Size(49, 21)
        Me.Label39.TabIndex = 2
        Me.Label39.Text = "Code:"
        '
        'FoodPandaGroupBox
        '
        Me.FoodPandaGroupBox.BackColor = System.Drawing.Color.DarkGreen
        Me.FoodPandaGroupBox.Controls.Add(Me.FPAmountQTextBoxNumeric)
        Me.FoodPandaGroupBox.Controls.Add(Me.FPOrderNoQTextBox2)
        Me.FoodPandaGroupBox.Controls.Add(Me.FPDetailsQTextBox)
        Me.FoodPandaGroupBox.Controls.Add(Me.Label41)
        Me.FoodPandaGroupBox.Controls.Add(Me.Label43)
        Me.FoodPandaGroupBox.Controls.Add(Me.Label44)
        Me.FoodPandaGroupBox.ForeColor = System.Drawing.Color.White
        Me.FoodPandaGroupBox.Location = New System.Drawing.Point(6, 65)
        Me.FoodPandaGroupBox.Name = "FoodPandaGroupBox"
        Me.FoodPandaGroupBox.Size = New System.Drawing.Size(419, 388)
        Me.FoodPandaGroupBox.TabIndex = 19
        Me.FoodPandaGroupBox.TabStop = False
        Me.FoodPandaGroupBox.Text = "Food Panda"
        Me.FoodPandaGroupBox.Visible = False
        '
        'FPAmountQTextBoxNumeric
        '
        Me.FPAmountQTextBoxNumeric.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FPAmountQTextBoxNumeric.Location = New System.Drawing.Point(124, 104)
        Me.FPAmountQTextBoxNumeric.Name = "FPAmountQTextBoxNumeric"
        Me.FPAmountQTextBoxNumeric.Size = New System.Drawing.Size(274, 29)
        Me.FPAmountQTextBoxNumeric.TabIndex = 9
        '
        'FPOrderNoQTextBox2
        '
        Me.FPOrderNoQTextBox2.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FPOrderNoQTextBox2.Location = New System.Drawing.Point(125, 69)
        Me.FPOrderNoQTextBox2.Name = "FPOrderNoQTextBox2"
        Me.FPOrderNoQTextBox2.Size = New System.Drawing.Size(276, 29)
        Me.FPOrderNoQTextBox2.TabIndex = 7
        '
        'FPDetailsQTextBox
        '
        Me.FPDetailsQTextBox.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FPDetailsQTextBox.Location = New System.Drawing.Point(125, 34)
        Me.FPDetailsQTextBox.Name = "FPDetailsQTextBox"
        Me.FPDetailsQTextBox.Size = New System.Drawing.Size(276, 29)
        Me.FPDetailsQTextBox.TabIndex = 6
        '
        'Label41
        '
        Me.Label41.AutoSize = True
        Me.Label41.Location = New System.Drawing.Point(25, 109)
        Me.Label41.Name = "Label41"
        Me.Label41.Size = New System.Drawing.Size(69, 21)
        Me.Label41.TabIndex = 5
        Me.Label41.Text = "Amount:"
        '
        'Label43
        '
        Me.Label43.AutoSize = True
        Me.Label43.Location = New System.Drawing.Point(26, 74)
        Me.Label43.Name = "Label43"
        Me.Label43.Size = New System.Drawing.Size(67, 21)
        Me.Label43.TabIndex = 3
        Me.Label43.Text = "Order #:"
        '
        'Label44
        '
        Me.Label44.AutoSize = True
        Me.Label44.Location = New System.Drawing.Point(26, 37)
        Me.Label44.Name = "Label44"
        Me.Label44.Size = New System.Drawing.Size(60, 21)
        Me.Label44.TabIndex = 2
        Me.Label44.Text = "Details:"
        '
        'PaymayaGroupBox
        '
        Me.PaymayaGroupBox.BackColor = System.Drawing.Color.DarkGreen
        Me.PaymayaGroupBox.Controls.Add(Me.PaymayaAmountQTextBoxNumeric)
        Me.PaymayaGroupBox.Controls.Add(Me.PaymayaRefNumberQTextBox)
        Me.PaymayaGroupBox.Controls.Add(Me.PaymayaAccountQTextBox)
        Me.PaymayaGroupBox.Controls.Add(Me.PaymayaNameQTextBox)
        Me.PaymayaGroupBox.Controls.Add(Me.Label32)
        Me.PaymayaGroupBox.Controls.Add(Me.Label33)
        Me.PaymayaGroupBox.Controls.Add(Me.Label34)
        Me.PaymayaGroupBox.Controls.Add(Me.Label35)
        Me.PaymayaGroupBox.ForeColor = System.Drawing.Color.White
        Me.PaymayaGroupBox.Location = New System.Drawing.Point(6, 66)
        Me.PaymayaGroupBox.Name = "PaymayaGroupBox"
        Me.PaymayaGroupBox.Size = New System.Drawing.Size(419, 388)
        Me.PaymayaGroupBox.TabIndex = 17
        Me.PaymayaGroupBox.TabStop = False
        Me.PaymayaGroupBox.Text = "Paymaya"
        Me.PaymayaGroupBox.Visible = False
        '
        'PaymayaAmountQTextBoxNumeric
        '
        Me.PaymayaAmountQTextBoxNumeric.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.PaymayaAmountQTextBoxNumeric.Location = New System.Drawing.Point(125, 139)
        Me.PaymayaAmountQTextBoxNumeric.Name = "PaymayaAmountQTextBoxNumeric"
        Me.PaymayaAmountQTextBoxNumeric.Size = New System.Drawing.Size(274, 29)
        Me.PaymayaAmountQTextBoxNumeric.TabIndex = 9
        '
        'PaymayaRefNumberQTextBox
        '
        Me.PaymayaRefNumberQTextBox.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.PaymayaRefNumberQTextBox.Location = New System.Drawing.Point(125, 104)
        Me.PaymayaRefNumberQTextBox.Name = "PaymayaRefNumberQTextBox"
        Me.PaymayaRefNumberQTextBox.Size = New System.Drawing.Size(276, 29)
        Me.PaymayaRefNumberQTextBox.TabIndex = 8
        '
        'PaymayaAccountQTextBox
        '
        Me.PaymayaAccountQTextBox.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.PaymayaAccountQTextBox.Location = New System.Drawing.Point(125, 69)
        Me.PaymayaAccountQTextBox.Name = "PaymayaAccountQTextBox"
        Me.PaymayaAccountQTextBox.Size = New System.Drawing.Size(276, 29)
        Me.PaymayaAccountQTextBox.TabIndex = 7
        '
        'PaymayaNameQTextBox
        '
        Me.PaymayaNameQTextBox.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.PaymayaNameQTextBox.Location = New System.Drawing.Point(125, 34)
        Me.PaymayaNameQTextBox.Name = "PaymayaNameQTextBox"
        Me.PaymayaNameQTextBox.Size = New System.Drawing.Size(276, 29)
        Me.PaymayaNameQTextBox.TabIndex = 6
        '
        'Label32
        '
        Me.Label32.AutoSize = True
        Me.Label32.Location = New System.Drawing.Point(26, 144)
        Me.Label32.Name = "Label32"
        Me.Label32.Size = New System.Drawing.Size(69, 21)
        Me.Label32.TabIndex = 5
        Me.Label32.Text = "Amount:"
        '
        'Label33
        '
        Me.Label33.AutoSize = True
        Me.Label33.Location = New System.Drawing.Point(26, 112)
        Me.Label33.Name = "Label33"
        Me.Label33.Size = New System.Drawing.Size(95, 21)
        Me.Label33.TabIndex = 4
        Me.Label33.Text = "Reference #:"
        '
        'Label34
        '
        Me.Label34.AutoSize = True
        Me.Label34.Location = New System.Drawing.Point(26, 74)
        Me.Label34.Name = "Label34"
        Me.Label34.Size = New System.Drawing.Size(82, 21)
        Me.Label34.TabIndex = 3
        Me.Label34.Text = "Account #:"
        '
        'Label35
        '
        Me.Label35.AutoSize = True
        Me.Label35.Location = New System.Drawing.Point(26, 37)
        Me.Label35.Name = "Label35"
        Me.Label35.Size = New System.Drawing.Size(55, 21)
        Me.Label35.TabIndex = 2
        Me.Label35.Text = "Name:"
        '
        'GcashGroupBox
        '
        Me.GcashGroupBox.BackColor = System.Drawing.Color.DarkGreen
        Me.GcashGroupBox.Controls.Add(Me.GcashAmountQTextBoxNumeric)
        Me.GcashGroupBox.Controls.Add(Me.GCashRefrenceQTextBox)
        Me.GcashGroupBox.Controls.Add(Me.GcashNumberQTextBox)
        Me.GcashGroupBox.Controls.Add(Me.GcashNameQTextBox)
        Me.GcashGroupBox.Controls.Add(Me.Label31)
        Me.GcashGroupBox.Controls.Add(Me.Label7)
        Me.GcashGroupBox.Controls.Add(Me.Label6)
        Me.GcashGroupBox.Controls.Add(Me.Label5)
        Me.GcashGroupBox.ForeColor = System.Drawing.Color.White
        Me.GcashGroupBox.Location = New System.Drawing.Point(6, 63)
        Me.GcashGroupBox.Name = "GcashGroupBox"
        Me.GcashGroupBox.Size = New System.Drawing.Size(419, 392)
        Me.GcashGroupBox.TabIndex = 16
        Me.GcashGroupBox.TabStop = False
        Me.GcashGroupBox.Text = "Gcash"
        Me.GcashGroupBox.Visible = False
        '
        'GcashAmountQTextBoxNumeric
        '
        Me.GcashAmountQTextBoxNumeric.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GcashAmountQTextBoxNumeric.Location = New System.Drawing.Point(125, 139)
        Me.GcashAmountQTextBoxNumeric.Name = "GcashAmountQTextBoxNumeric"
        Me.GcashAmountQTextBoxNumeric.Size = New System.Drawing.Size(274, 29)
        Me.GcashAmountQTextBoxNumeric.TabIndex = 9
        '
        'GCashRefrenceQTextBox
        '
        Me.GCashRefrenceQTextBox.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GCashRefrenceQTextBox.Location = New System.Drawing.Point(125, 104)
        Me.GCashRefrenceQTextBox.Name = "GCashRefrenceQTextBox"
        Me.GCashRefrenceQTextBox.Size = New System.Drawing.Size(276, 29)
        Me.GCashRefrenceQTextBox.TabIndex = 8
        '
        'GcashNumberQTextBox
        '
        Me.GcashNumberQTextBox.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GcashNumberQTextBox.Location = New System.Drawing.Point(125, 69)
        Me.GcashNumberQTextBox.Name = "GcashNumberQTextBox"
        Me.GcashNumberQTextBox.Size = New System.Drawing.Size(276, 29)
        Me.GcashNumberQTextBox.TabIndex = 7
        '
        'GcashNameQTextBox
        '
        Me.GcashNameQTextBox.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GcashNameQTextBox.Location = New System.Drawing.Point(125, 34)
        Me.GcashNameQTextBox.Name = "GcashNameQTextBox"
        Me.GcashNameQTextBox.Size = New System.Drawing.Size(276, 29)
        Me.GcashNameQTextBox.TabIndex = 6
        '
        'Label31
        '
        Me.Label31.AutoSize = True
        Me.Label31.Location = New System.Drawing.Point(26, 144)
        Me.Label31.Name = "Label31"
        Me.Label31.Size = New System.Drawing.Size(69, 21)
        Me.Label31.TabIndex = 5
        Me.Label31.Text = "Amount:"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(26, 112)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(95, 21)
        Me.Label7.TabIndex = 4
        Me.Label7.Text = "Reference #:"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(26, 74)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(71, 21)
        Me.Label6.TabIndex = 3
        Me.Label6.Text = "GCash #:"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(26, 37)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(55, 21)
        Me.Label5.TabIndex = 2
        Me.Label5.Text = "Name:"
        '
        'grpBoxCash
        '
        Me.grpBoxCash.Controls.Add(Me.GroupBox4)
        Me.grpBoxCash.Controls.Add(Me.btnClear)
        Me.grpBoxCash.Controls.Add(Me.btnExactAmount)
        Me.grpBoxCash.Controls.Add(Me.btnCash0)
        Me.grpBoxCash.Controls.Add(Me.btnCash9)
        Me.grpBoxCash.Controls.Add(Me.btnCash8)
        Me.grpBoxCash.Controls.Add(Me.btnCash7)
        Me.grpBoxCash.Controls.Add(Me.btnCash6)
        Me.grpBoxCash.Controls.Add(Me.btnCash5)
        Me.grpBoxCash.Controls.Add(Me.btnCash4)
        Me.grpBoxCash.Controls.Add(Me.btnCash3)
        Me.grpBoxCash.Controls.Add(Me.btnCash2)
        Me.grpBoxCash.Controls.Add(Me.btnCash1)
        Me.grpBoxCash.Controls.Add(Me.txtCash)
        Me.grpBoxCash.ForeColor = System.Drawing.Color.White
        Me.grpBoxCash.Location = New System.Drawing.Point(6, 59)
        Me.grpBoxCash.Name = "grpBoxCash"
        Me.grpBoxCash.Size = New System.Drawing.Size(419, 409)
        Me.grpBoxCash.TabIndex = 5
        Me.grpBoxCash.TabStop = False
        Me.grpBoxCash.Text = "Cash"
        '
        'GroupBox4
        '
        Me.GroupBox4.Controls.Add(Me.btn20)
        Me.GroupBox4.Controls.Add(Me.btn1000)
        Me.GroupBox4.Controls.Add(Me.btn10)
        Me.GroupBox4.Controls.Add(Me.btn500)
        Me.GroupBox4.Controls.Add(Me.btn5)
        Me.GroupBox4.Controls.Add(Me.btn200)
        Me.GroupBox4.Controls.Add(Me.btn1)
        Me.GroupBox4.Controls.Add(Me.btn100)
        Me.GroupBox4.Controls.Add(Me.btn50)
        Me.GroupBox4.ForeColor = System.Drawing.Color.White
        Me.GroupBox4.Location = New System.Drawing.Point(244, 56)
        Me.GroupBox4.Name = "GroupBox4"
        Me.GroupBox4.Size = New System.Drawing.Size(157, 341)
        Me.GroupBox4.TabIndex = 18
        Me.GroupBox4.TabStop = False
        Me.GroupBox4.Text = "Bills"
        '
        'btn20
        '
        Me.btn20.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btn20.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btn20.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn20.ForeColor = System.Drawing.Color.White
        Me.btn20.Location = New System.Drawing.Point(12, 172)
        Me.btn20.Name = "btn20"
        Me.btn20.Size = New System.Drawing.Size(70, 86)
        Me.btn20.TabIndex = 22
        Me.btn20.Text = "20"
        Me.btn20.UseVisualStyleBackColor = True
        '
        'btn1000
        '
        Me.btn1000.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btn1000.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btn1000.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn1000.ForeColor = System.Drawing.Color.White
        Me.btn1000.Location = New System.Drawing.Point(82, 257)
        Me.btn1000.Name = "btn1000"
        Me.btn1000.Size = New System.Drawing.Size(70, 83)
        Me.btn1000.TabIndex = 17
        Me.btn1000.Text = "1000"
        Me.btn1000.UseVisualStyleBackColor = True
        '
        'btn10
        '
        Me.btn10.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btn10.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btn10.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn10.ForeColor = System.Drawing.Color.White
        Me.btn10.Location = New System.Drawing.Point(12, 104)
        Me.btn10.Name = "btn10"
        Me.btn10.Size = New System.Drawing.Size(70, 71)
        Me.btn10.TabIndex = 21
        Me.btn10.Text = "10"
        Me.btn10.UseVisualStyleBackColor = True
        '
        'btn500
        '
        Me.btn500.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btn500.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btn500.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn500.ForeColor = System.Drawing.Color.White
        Me.btn500.Location = New System.Drawing.Point(82, 172)
        Me.btn500.Name = "btn500"
        Me.btn500.Size = New System.Drawing.Size(70, 86)
        Me.btn500.TabIndex = 16
        Me.btn500.Text = "500"
        Me.btn500.UseVisualStyleBackColor = True
        '
        'btn5
        '
        Me.btn5.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btn5.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btn5.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn5.ForeColor = System.Drawing.Color.White
        Me.btn5.Location = New System.Drawing.Point(12, 63)
        Me.btn5.Name = "btn5"
        Me.btn5.Size = New System.Drawing.Size(70, 42)
        Me.btn5.TabIndex = 20
        Me.btn5.Text = "5"
        Me.btn5.UseVisualStyleBackColor = True
        '
        'btn200
        '
        Me.btn200.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btn200.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btn200.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn200.ForeColor = System.Drawing.Color.White
        Me.btn200.Location = New System.Drawing.Point(82, 104)
        Me.btn200.Name = "btn200"
        Me.btn200.Size = New System.Drawing.Size(70, 71)
        Me.btn200.TabIndex = 15
        Me.btn200.Text = "200"
        Me.btn200.UseVisualStyleBackColor = True
        '
        'btn1
        '
        Me.btn1.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btn1.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btn1.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn1.ForeColor = System.Drawing.Color.White
        Me.btn1.Location = New System.Drawing.Point(12, 22)
        Me.btn1.Name = "btn1"
        Me.btn1.Size = New System.Drawing.Size(70, 43)
        Me.btn1.TabIndex = 19
        Me.btn1.Text = "1"
        Me.btn1.UseVisualStyleBackColor = True
        '
        'btn100
        '
        Me.btn100.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btn100.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btn100.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn100.ForeColor = System.Drawing.Color.White
        Me.btn100.Location = New System.Drawing.Point(82, 22)
        Me.btn100.Name = "btn100"
        Me.btn100.Size = New System.Drawing.Size(70, 83)
        Me.btn100.TabIndex = 14
        Me.btn100.Text = "100"
        Me.btn100.UseVisualStyleBackColor = True
        '
        'btn50
        '
        Me.btn50.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btn50.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btn50.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn50.ForeColor = System.Drawing.Color.White
        Me.btn50.Location = New System.Drawing.Point(12, 257)
        Me.btn50.Name = "btn50"
        Me.btn50.Size = New System.Drawing.Size(70, 83)
        Me.btn50.TabIndex = 13
        Me.btn50.Text = "50"
        Me.btn50.UseVisualStyleBackColor = True
        '
        'btnClear
        '
        Me.btnClear.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnClear.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnClear.ForeColor = System.Drawing.Color.White
        Me.btnClear.Location = New System.Drawing.Point(22, 314)
        Me.btnClear.Name = "btnClear"
        Me.btnClear.Size = New System.Drawing.Size(70, 83)
        Me.btnClear.TabIndex = 12
        Me.btnClear.Text = "Clear"
        Me.btnClear.UseVisualStyleBackColor = True
        '
        'btnExactAmount
        '
        Me.btnExactAmount.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnExactAmount.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnExactAmount.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.btnExactAmount.ForeColor = System.Drawing.Color.White
        Me.btnExactAmount.Location = New System.Drawing.Point(162, 314)
        Me.btnExactAmount.Name = "btnExactAmount"
        Me.btnExactAmount.Size = New System.Drawing.Size(70, 83)
        Me.btnExactAmount.TabIndex = 11
        Me.btnExactAmount.Text = "Exact Amount"
        Me.btnExactAmount.UseVisualStyleBackColor = True
        '
        'btnCash0
        '
        Me.btnCash0.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnCash0.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnCash0.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCash0.ForeColor = System.Drawing.Color.White
        Me.btnCash0.Location = New System.Drawing.Point(92, 314)
        Me.btnCash0.Name = "btnCash0"
        Me.btnCash0.Size = New System.Drawing.Size(70, 83)
        Me.btnCash0.TabIndex = 10
        Me.btnCash0.Text = "0"
        Me.btnCash0.UseVisualStyleBackColor = True
        '
        'btnCash9
        '
        Me.btnCash9.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnCash9.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnCash9.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCash9.ForeColor = System.Drawing.Color.White
        Me.btnCash9.Location = New System.Drawing.Point(162, 65)
        Me.btnCash9.Name = "btnCash9"
        Me.btnCash9.Size = New System.Drawing.Size(70, 83)
        Me.btnCash9.TabIndex = 9
        Me.btnCash9.Text = "9"
        Me.btnCash9.UseVisualStyleBackColor = True
        '
        'btnCash8
        '
        Me.btnCash8.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnCash8.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnCash8.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCash8.ForeColor = System.Drawing.Color.White
        Me.btnCash8.Location = New System.Drawing.Point(92, 65)
        Me.btnCash8.Name = "btnCash8"
        Me.btnCash8.Size = New System.Drawing.Size(70, 83)
        Me.btnCash8.TabIndex = 8
        Me.btnCash8.Text = "8"
        Me.btnCash8.UseVisualStyleBackColor = True
        '
        'btnCash7
        '
        Me.btnCash7.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnCash7.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnCash7.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCash7.ForeColor = System.Drawing.Color.White
        Me.btnCash7.Location = New System.Drawing.Point(22, 65)
        Me.btnCash7.Name = "btnCash7"
        Me.btnCash7.Size = New System.Drawing.Size(70, 83)
        Me.btnCash7.TabIndex = 7
        Me.btnCash7.Text = "7"
        Me.btnCash7.UseVisualStyleBackColor = True
        '
        'btnCash6
        '
        Me.btnCash6.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnCash6.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnCash6.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCash6.ForeColor = System.Drawing.Color.White
        Me.btnCash6.Location = New System.Drawing.Point(162, 148)
        Me.btnCash6.Name = "btnCash6"
        Me.btnCash6.Size = New System.Drawing.Size(70, 83)
        Me.btnCash6.TabIndex = 6
        Me.btnCash6.Text = "6"
        Me.btnCash6.UseVisualStyleBackColor = True
        '
        'btnCash5
        '
        Me.btnCash5.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnCash5.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnCash5.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCash5.ForeColor = System.Drawing.Color.White
        Me.btnCash5.Location = New System.Drawing.Point(92, 148)
        Me.btnCash5.Name = "btnCash5"
        Me.btnCash5.Size = New System.Drawing.Size(70, 83)
        Me.btnCash5.TabIndex = 5
        Me.btnCash5.Text = "5"
        Me.btnCash5.UseVisualStyleBackColor = True
        '
        'btnCash4
        '
        Me.btnCash4.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnCash4.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnCash4.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCash4.ForeColor = System.Drawing.Color.White
        Me.btnCash4.Location = New System.Drawing.Point(22, 148)
        Me.btnCash4.Name = "btnCash4"
        Me.btnCash4.Size = New System.Drawing.Size(70, 83)
        Me.btnCash4.TabIndex = 4
        Me.btnCash4.Text = "4"
        Me.btnCash4.UseVisualStyleBackColor = True
        '
        'btnCash3
        '
        Me.btnCash3.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnCash3.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnCash3.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCash3.ForeColor = System.Drawing.Color.White
        Me.btnCash3.Location = New System.Drawing.Point(162, 231)
        Me.btnCash3.Name = "btnCash3"
        Me.btnCash3.Size = New System.Drawing.Size(70, 83)
        Me.btnCash3.TabIndex = 3
        Me.btnCash3.Text = "3"
        Me.btnCash3.UseVisualStyleBackColor = True
        '
        'btnCash2
        '
        Me.btnCash2.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnCash2.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnCash2.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCash2.ForeColor = System.Drawing.Color.White
        Me.btnCash2.Location = New System.Drawing.Point(92, 231)
        Me.btnCash2.Name = "btnCash2"
        Me.btnCash2.Size = New System.Drawing.Size(70, 83)
        Me.btnCash2.TabIndex = 2
        Me.btnCash2.Text = "2"
        Me.btnCash2.UseVisualStyleBackColor = True
        '
        'btnCash1
        '
        Me.btnCash1.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnCash1.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnCash1.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCash1.ForeColor = System.Drawing.Color.White
        Me.btnCash1.Location = New System.Drawing.Point(22, 231)
        Me.btnCash1.Name = "btnCash1"
        Me.btnCash1.Size = New System.Drawing.Size(70, 83)
        Me.btnCash1.TabIndex = 1
        Me.btnCash1.Text = "1"
        Me.btnCash1.UseVisualStyleBackColor = True
        '
        'txtCash
        '
        Me.txtCash.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCash.Location = New System.Drawing.Point(21, 24)
        Me.txtCash.Name = "txtCash"
        Me.txtCash.Size = New System.Drawing.Size(380, 29)
        Me.txtCash.TabIndex = 0
        '
        'grpBoxPersonalCredit
        '
        Me.grpBoxPersonalCredit.Controls.Add(Me.txtPCContactNo)
        Me.grpBoxPersonalCredit.Controls.Add(Me.txtPCTerms)
        Me.grpBoxPersonalCredit.Controls.Add(Me.Label30)
        Me.grpBoxPersonalCredit.Controls.Add(Me.txtPCAddress)
        Me.grpBoxPersonalCredit.Controls.Add(Me.Label23)
        Me.grpBoxPersonalCredit.Controls.Add(Me.Label24)
        Me.grpBoxPersonalCredit.Controls.Add(Me.txtPCAmount)
        Me.grpBoxPersonalCredit.Controls.Add(Me.txtPCName)
        Me.grpBoxPersonalCredit.Controls.Add(Me.Label28)
        Me.grpBoxPersonalCredit.Controls.Add(Me.Label29)
        Me.grpBoxPersonalCredit.ForeColor = System.Drawing.Color.White
        Me.grpBoxPersonalCredit.Location = New System.Drawing.Point(5, 122)
        Me.grpBoxPersonalCredit.Name = "grpBoxPersonalCredit"
        Me.grpBoxPersonalCredit.Size = New System.Drawing.Size(306, 216)
        Me.grpBoxPersonalCredit.TabIndex = 14
        Me.grpBoxPersonalCredit.TabStop = False
        Me.grpBoxPersonalCredit.Text = "Personal Credit"
        Me.grpBoxPersonalCredit.Visible = False
        '
        'txtPCContactNo
        '
        Me.txtPCContactNo.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPCContactNo.Location = New System.Drawing.Point(97, 55)
        Me.txtPCContactNo.Name = "txtPCContactNo"
        Me.txtPCContactNo.Size = New System.Drawing.Size(200, 29)
        Me.txtPCContactNo.TabIndex = 12
        '
        'txtPCTerms
        '
        Me.txtPCTerms.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPCTerms.Location = New System.Drawing.Point(97, 125)
        Me.txtPCTerms.Name = "txtPCTerms"
        Me.txtPCTerms.Size = New System.Drawing.Size(200, 29)
        Me.txtPCTerms.TabIndex = 11
        '
        'Label30
        '
        Me.Label30.AutoSize = True
        Me.Label30.Location = New System.Drawing.Point(8, 128)
        Me.Label30.Name = "Label30"
        Me.Label30.Size = New System.Drawing.Size(54, 21)
        Me.Label30.TabIndex = 10
        Me.Label30.Text = "Terms:"
        '
        'txtPCAddress
        '
        Me.txtPCAddress.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPCAddress.Location = New System.Drawing.Point(97, 90)
        Me.txtPCAddress.Name = "txtPCAddress"
        Me.txtPCAddress.Size = New System.Drawing.Size(200, 29)
        Me.txtPCAddress.TabIndex = 9
        '
        'Label23
        '
        Me.Label23.AutoSize = True
        Me.Label23.Location = New System.Drawing.Point(8, 163)
        Me.Label23.Name = "Label23"
        Me.Label23.Size = New System.Drawing.Size(69, 21)
        Me.Label23.TabIndex = 8
        Me.Label23.Text = "Amount:"
        '
        'Label24
        '
        Me.Label24.AutoSize = True
        Me.Label24.Location = New System.Drawing.Point(6, 93)
        Me.Label24.Name = "Label24"
        Me.Label24.Size = New System.Drawing.Size(69, 21)
        Me.Label24.TabIndex = 5
        Me.Label24.Text = "Address:"
        '
        'txtPCAmount
        '
        Me.txtPCAmount.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPCAmount.Location = New System.Drawing.Point(97, 160)
        Me.txtPCAmount.Name = "txtPCAmount"
        Me.txtPCAmount.Size = New System.Drawing.Size(200, 29)
        Me.txtPCAmount.TabIndex = 4
        '
        'txtPCName
        '
        Me.txtPCName.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPCName.Location = New System.Drawing.Point(97, 20)
        Me.txtPCName.Name = "txtPCName"
        Me.txtPCName.Size = New System.Drawing.Size(200, 29)
        Me.txtPCName.TabIndex = 3
        '
        'Label28
        '
        Me.Label28.AutoSize = True
        Me.Label28.Location = New System.Drawing.Point(6, 58)
        Me.Label28.Name = "Label28"
        Me.Label28.Size = New System.Drawing.Size(91, 21)
        Me.Label28.TabIndex = 2
        Me.Label28.Text = "Contact No:"
        '
        'Label29
        '
        Me.Label29.AutoSize = True
        Me.Label29.Location = New System.Drawing.Point(6, 25)
        Me.Label29.Name = "Label29"
        Me.Label29.Size = New System.Drawing.Size(55, 21)
        Me.Label29.TabIndex = 1
        Me.Label29.Text = "Name:"
        '
        'grpBoxCreditCard
        '
        Me.grpBoxCreditCard.Controls.Add(Me.txtCCExpiryDate)
        Me.grpBoxCreditCard.Controls.Add(Me.txtCCCardNumber)
        Me.grpBoxCreditCard.Controls.Add(Me.txtCCCode)
        Me.grpBoxCreditCard.Controls.Add(Me.txtCCCardProvider)
        Me.grpBoxCreditCard.Controls.Add(Me.Label21)
        Me.grpBoxCreditCard.Controls.Add(Me.Label20)
        Me.grpBoxCreditCard.Controls.Add(Me.Label19)
        Me.grpBoxCreditCard.Controls.Add(Me.Label16)
        Me.grpBoxCreditCard.Controls.Add(Me.txtCCAmount)
        Me.grpBoxCreditCard.Controls.Add(Me.txtCCName)
        Me.grpBoxCreditCard.Controls.Add(Me.Label17)
        Me.grpBoxCreditCard.Controls.Add(Me.Label18)
        Me.grpBoxCreditCard.ForeColor = System.Drawing.Color.White
        Me.grpBoxCreditCard.Location = New System.Drawing.Point(5, 122)
        Me.grpBoxCreditCard.Name = "grpBoxCreditCard"
        Me.grpBoxCreditCard.Size = New System.Drawing.Size(304, 244)
        Me.grpBoxCreditCard.TabIndex = 7
        Me.grpBoxCreditCard.TabStop = False
        Me.grpBoxCreditCard.Text = "Credit Card"
        Me.grpBoxCreditCard.Visible = False
        '
        'txtCCExpiryDate
        '
        Me.txtCCExpiryDate.CustomFormat = "MMMM dd, yyyy"
        Me.txtCCExpiryDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.txtCCExpiryDate.Location = New System.Drawing.Point(116, 22)
        Me.txtCCExpiryDate.Name = "txtCCExpiryDate"
        Me.txtCCExpiryDate.Size = New System.Drawing.Size(183, 29)
        Me.txtCCExpiryDate.TabIndex = 12
        '
        'txtCCCardNumber
        '
        Me.txtCCCardNumber.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCCCardNumber.Location = New System.Drawing.Point(116, 162)
        Me.txtCCCardNumber.Name = "txtCCCardNumber"
        Me.txtCCCardNumber.Size = New System.Drawing.Size(183, 29)
        Me.txtCCCardNumber.TabIndex = 11
        '
        'txtCCCode
        '
        Me.txtCCCode.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCCCode.Location = New System.Drawing.Point(116, 127)
        Me.txtCCCode.Name = "txtCCCode"
        Me.txtCCCode.Size = New System.Drawing.Size(183, 29)
        Me.txtCCCode.TabIndex = 10
        '
        'txtCCCardProvider
        '
        Me.txtCCCardProvider.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCCCardProvider.Location = New System.Drawing.Point(116, 92)
        Me.txtCCCardProvider.Name = "txtCCCardProvider"
        Me.txtCCCardProvider.Size = New System.Drawing.Size(183, 29)
        Me.txtCCCardProvider.TabIndex = 9
        '
        'Label21
        '
        Me.Label21.AutoSize = True
        Me.Label21.Location = New System.Drawing.Point(8, 200)
        Me.Label21.Name = "Label21"
        Me.Label21.Size = New System.Drawing.Size(69, 21)
        Me.Label21.TabIndex = 8
        Me.Label21.Text = "Amount:"
        '
        'Label20
        '
        Me.Label20.AutoSize = True
        Me.Label20.Location = New System.Drawing.Point(6, 165)
        Me.Label20.Name = "Label20"
        Me.Label20.Size = New System.Drawing.Size(108, 21)
        Me.Label20.TabIndex = 7
        Me.Label20.Text = "Card Number:"
        '
        'Label19
        '
        Me.Label19.AutoSize = True
        Me.Label19.Location = New System.Drawing.Point(6, 130)
        Me.Label19.Name = "Label19"
        Me.Label19.Size = New System.Drawing.Size(49, 21)
        Me.Label19.TabIndex = 6
        Me.Label19.Text = "Code:"
        '
        'Label16
        '
        Me.Label16.AutoSize = True
        Me.Label16.Location = New System.Drawing.Point(6, 95)
        Me.Label16.Name = "Label16"
        Me.Label16.Size = New System.Drawing.Size(109, 21)
        Me.Label16.TabIndex = 5
        Me.Label16.Text = "Card Provider:"
        '
        'txtCCAmount
        '
        Me.txtCCAmount.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCCAmount.Location = New System.Drawing.Point(116, 197)
        Me.txtCCAmount.Name = "txtCCAmount"
        Me.txtCCAmount.Size = New System.Drawing.Size(183, 29)
        Me.txtCCAmount.TabIndex = 4
        '
        'txtCCName
        '
        Me.txtCCName.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCCName.Location = New System.Drawing.Point(116, 57)
        Me.txtCCName.Name = "txtCCName"
        Me.txtCCName.Size = New System.Drawing.Size(183, 29)
        Me.txtCCName.TabIndex = 3
        '
        'Label17
        '
        Me.Label17.AutoSize = True
        Me.Label17.Location = New System.Drawing.Point(6, 60)
        Me.Label17.Name = "Label17"
        Me.Label17.Size = New System.Drawing.Size(55, 21)
        Me.Label17.TabIndex = 2
        Me.Label17.Text = "Name:"
        '
        'Label18
        '
        Me.Label18.AutoSize = True
        Me.Label18.Location = New System.Drawing.Point(6, 25)
        Me.Label18.Name = "Label18"
        Me.Label18.Size = New System.Drawing.Size(91, 21)
        Me.Label18.TabIndex = 1
        Me.Label18.Text = "Expiry Date:"
        '
        'GroupBox5
        '
        Me.GroupBox5.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.GroupBox5.Controls.Add(Me.GroupBox7)
        Me.GroupBox5.Controls.Add(Me.GroupBox6)
        Me.GroupBox5.ForeColor = System.Drawing.Color.White
        Me.GroupBox5.Location = New System.Drawing.Point(12, 329)
        Me.GroupBox5.Name = "GroupBox5"
        Me.GroupBox5.Size = New System.Drawing.Size(265, 271)
        Me.GroupBox5.TabIndex = 5
        Me.GroupBox5.TabStop = False
        Me.GroupBox5.Text = "Discounts:"
        '
        'GroupBox7
        '
        Me.GroupBox7.Controls.Add(Me.lblCustomDiscount)
        Me.GroupBox7.Controls.Add(Me.lblHolderName)
        Me.GroupBox7.Controls.Add(Me.txtControlNo)
        Me.GroupBox7.Controls.Add(Me.Label12)
        Me.GroupBox7.Controls.Add(Me.Label11)
        Me.GroupBox7.Controls.Add(Me.Label10)
        Me.GroupBox7.ForeColor = System.Drawing.Color.White
        Me.GroupBox7.Location = New System.Drawing.Point(6, 139)
        Me.GroupBox7.Name = "GroupBox7"
        Me.GroupBox7.Size = New System.Drawing.Size(253, 124)
        Me.GroupBox7.TabIndex = 1
        Me.GroupBox7.TabStop = False
        Me.GroupBox7.Text = "Custom"
        '
        'lblCustomDiscount
        '
        Me.lblCustomDiscount.AutoSize = True
        Me.lblCustomDiscount.Location = New System.Drawing.Point(107, 88)
        Me.lblCustomDiscount.Name = "lblCustomDiscount"
        Me.lblCustomDiscount.Size = New System.Drawing.Size(0, 21)
        Me.lblCustomDiscount.TabIndex = 5
        '
        'lblHolderName
        '
        Me.lblHolderName.AutoSize = True
        Me.lblHolderName.Location = New System.Drawing.Point(107, 58)
        Me.lblHolderName.Name = "lblHolderName"
        Me.lblHolderName.Size = New System.Drawing.Size(0, 21)
        Me.lblHolderName.TabIndex = 4
        '
        'txtControlNo
        '
        Me.txtControlNo.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtControlNo.Location = New System.Drawing.Point(106, 22)
        Me.txtControlNo.Name = "txtControlNo"
        Me.txtControlNo.Size = New System.Drawing.Size(131, 29)
        Me.txtControlNo.TabIndex = 3
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Location = New System.Drawing.Point(19, 88)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(74, 21)
        Me.Label12.TabIndex = 2
        Me.Label12.Text = "Discount:"
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Location = New System.Drawing.Point(19, 58)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(60, 21)
        Me.Label11.TabIndex = 1
        Me.Label11.Text = "Holder:"
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Location = New System.Drawing.Point(19, 25)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(78, 21)
        Me.Label10.TabIndex = 0
        Me.Label10.Text = "Control #:"
        '
        'GroupBox6
        '
        Me.GroupBox6.Controls.Add(Me.rbtnSPLPHP)
        Me.GroupBox6.Controls.Add(Me.rbtnSPLPercent)
        Me.GroupBox6.Controls.Add(Me.txtSPLDiscount)
        Me.GroupBox6.Controls.Add(Me.ddlSpecialDiscount)
        Me.GroupBox6.Controls.Add(Me.Label9)
        Me.GroupBox6.Controls.Add(Me.Label8)
        Me.GroupBox6.ForeColor = System.Drawing.Color.White
        Me.GroupBox6.Location = New System.Drawing.Point(6, 22)
        Me.GroupBox6.Name = "GroupBox6"
        Me.GroupBox6.Size = New System.Drawing.Size(253, 114)
        Me.GroupBox6.TabIndex = 0
        Me.GroupBox6.TabStop = False
        Me.GroupBox6.Text = "Special Discount"
        '
        'rbtnSPLPHP
        '
        Me.rbtnSPLPHP.AutoSize = True
        Me.rbtnSPLPHP.Location = New System.Drawing.Point(194, 69)
        Me.rbtnSPLPHP.Name = "rbtnSPLPHP"
        Me.rbtnSPLPHP.Size = New System.Drawing.Size(57, 25)
        Me.rbtnSPLPHP.TabIndex = 5
        Me.rbtnSPLPHP.Text = "PHP"
        Me.rbtnSPLPHP.UseVisualStyleBackColor = True
        '
        'rbtnSPLPercent
        '
        Me.rbtnSPLPercent.AutoSize = True
        Me.rbtnSPLPercent.Checked = True
        Me.rbtnSPLPercent.Location = New System.Drawing.Point(153, 69)
        Me.rbtnSPLPercent.Name = "rbtnSPLPercent"
        Me.rbtnSPLPercent.Size = New System.Drawing.Size(41, 25)
        Me.rbtnSPLPercent.TabIndex = 4
        Me.rbtnSPLPercent.TabStop = True
        Me.rbtnSPLPercent.Text = "%"
        Me.rbtnSPLPercent.UseVisualStyleBackColor = True
        '
        'txtSPLDiscount
        '
        Me.txtSPLDiscount.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSPLDiscount.Location = New System.Drawing.Point(94, 68)
        Me.txtSPLDiscount.Name = "txtSPLDiscount"
        Me.txtSPLDiscount.Size = New System.Drawing.Size(56, 29)
        Me.txtSPLDiscount.TabIndex = 3
        '
        'ddlSpecialDiscount
        '
        Me.ddlSpecialDiscount.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ddlSpecialDiscount.FormattingEnabled = True
        Me.ddlSpecialDiscount.Location = New System.Drawing.Point(94, 33)
        Me.ddlSpecialDiscount.Name = "ddlSpecialDiscount"
        Me.ddlSpecialDiscount.Size = New System.Drawing.Size(143, 29)
        Me.ddlSpecialDiscount.TabIndex = 2
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Location = New System.Drawing.Point(7, 71)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(74, 21)
        Me.Label9.TabIndex = 1
        Me.Label9.Text = "Discount:"
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(7, 36)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(45, 21)
        Me.Label8.TabIndex = 0
        Me.Label8.Text = "Type:"
        '
        'btnBliilingStatement
        '
        Me.btnBliilingStatement.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnBliilingStatement.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnBliilingStatement.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnBliilingStatement.Font = New System.Drawing.Font("Segoe UI", 24.0!)
        Me.btnBliilingStatement.ForeColor = System.Drawing.Color.White
        Me.btnBliilingStatement.Location = New System.Drawing.Point(576, 602)
        Me.btnBliilingStatement.Name = "btnBliilingStatement"
        Me.btnBliilingStatement.Size = New System.Drawing.Size(670, 64)
        Me.btnBliilingStatement.TabIndex = 6
        Me.btnBliilingStatement.Text = "BILLING STATEMENT"
        Me.btnBliilingStatement.UseVisualStyleBackColor = True
        '
        'btnClose
        '
        Me.btnClose.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnClose.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnClose.Font = New System.Drawing.Font("Segoe UI", 24.0!)
        Me.btnClose.ForeColor = System.Drawing.Color.White
        Me.btnClose.Location = New System.Drawing.Point(14, 603)
        Me.btnClose.Name = "btnClose"
        Me.btnClose.Size = New System.Drawing.Size(556, 64)
        Me.btnClose.TabIndex = 7
        Me.btnClose.Text = "Back"
        Me.btnClose.UseVisualStyleBackColor = True
        '
        'lblNetworkStatus
        '
        Me.lblNetworkStatus.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblNetworkStatus.AutoSize = True
        Me.lblNetworkStatus.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblNetworkStatus.ForeColor = System.Drawing.Color.White
        Me.lblNetworkStatus.Location = New System.Drawing.Point(535, 669)
        Me.lblNetworkStatus.Name = "lblNetworkStatus"
        Me.lblNetworkStatus.Size = New System.Drawing.Size(70, 21)
        Me.lblNetworkStatus.TabIndex = 15
        Me.lblNetworkStatus.Text = "OFFLINE"
        '
        'Label1
        '
        Me.Label1.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.White
        Me.Label1.Location = New System.Drawing.Point(1095, 669)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(149, 21)
        Me.Label1.TabIndex = 16
        Me.Label1.Text = "QRESTO Version 1.0"
        '
        'lblCompanyName
        '
        Me.lblCompanyName.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.lblCompanyName.AutoSize = True
        Me.lblCompanyName.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCompanyName.ForeColor = System.Drawing.Color.White
        Me.lblCompanyName.Location = New System.Drawing.Point(14, 670)
        Me.lblCompanyName.Name = "lblCompanyName"
        Me.lblCompanyName.Size = New System.Drawing.Size(119, 21)
        Me.lblCompanyName.TabIndex = 17
        Me.lblCompanyName.Text = "CompanyName"
        '
        'BackgroundWorker1
        '
        '
        'TimerPingServer
        '
        Me.TimerPingServer.Enabled = True
        Me.TimerPingServer.Interval = 10000
        '
        'GrabFoodGroupBox
        '
        Me.GrabFoodGroupBox.BackColor = System.Drawing.Color.DarkGreen
        Me.GrabFoodGroupBox.Controls.Add(Me.GFAmountQTextBoxNumeric)
        Me.GrabFoodGroupBox.Controls.Add(Me.GFOrderNoQTextBox)
        Me.GrabFoodGroupBox.Controls.Add(Me.GFDetailsQTextBox)
        Me.GrabFoodGroupBox.Controls.Add(Me.Label42)
        Me.GrabFoodGroupBox.Controls.Add(Me.Label45)
        Me.GrabFoodGroupBox.Controls.Add(Me.Label46)
        Me.GrabFoodGroupBox.ForeColor = System.Drawing.Color.White
        Me.GrabFoodGroupBox.Location = New System.Drawing.Point(5, 70)
        Me.GrabFoodGroupBox.Name = "GrabFoodGroupBox"
        Me.GrabFoodGroupBox.Size = New System.Drawing.Size(419, 388)
        Me.GrabFoodGroupBox.TabIndex = 20
        Me.GrabFoodGroupBox.TabStop = False
        Me.GrabFoodGroupBox.Text = "Grab Food"
        Me.GrabFoodGroupBox.Visible = False
        '
        'GFAmountQTextBoxNumeric
        '
        Me.GFAmountQTextBoxNumeric.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GFAmountQTextBoxNumeric.Location = New System.Drawing.Point(124, 104)
        Me.GFAmountQTextBoxNumeric.Name = "GFAmountQTextBoxNumeric"
        Me.GFAmountQTextBoxNumeric.Size = New System.Drawing.Size(274, 29)
        Me.GFAmountQTextBoxNumeric.TabIndex = 9
        '
        'GFOrderNoQTextBox
        '
        Me.GFOrderNoQTextBox.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GFOrderNoQTextBox.Location = New System.Drawing.Point(125, 69)
        Me.GFOrderNoQTextBox.Name = "GFOrderNoQTextBox"
        Me.GFOrderNoQTextBox.Size = New System.Drawing.Size(276, 29)
        Me.GFOrderNoQTextBox.TabIndex = 7
        '
        'GFDetailsQTextBox
        '
        Me.GFDetailsQTextBox.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GFDetailsQTextBox.Location = New System.Drawing.Point(125, 34)
        Me.GFDetailsQTextBox.Name = "GFDetailsQTextBox"
        Me.GFDetailsQTextBox.Size = New System.Drawing.Size(276, 29)
        Me.GFDetailsQTextBox.TabIndex = 6
        '
        'Label42
        '
        Me.Label42.AutoSize = True
        Me.Label42.Location = New System.Drawing.Point(25, 109)
        Me.Label42.Name = "Label42"
        Me.Label42.Size = New System.Drawing.Size(69, 21)
        Me.Label42.TabIndex = 5
        Me.Label42.Text = "Amount:"
        '
        'Label45
        '
        Me.Label45.AutoSize = True
        Me.Label45.Location = New System.Drawing.Point(26, 74)
        Me.Label45.Name = "Label45"
        Me.Label45.Size = New System.Drawing.Size(67, 21)
        Me.Label45.TabIndex = 3
        Me.Label45.Text = "Order #:"
        '
        'Label46
        '
        Me.Label46.AutoSize = True
        Me.Label46.Location = New System.Drawing.Point(26, 37)
        Me.Label46.Name = "Label46"
        Me.Label46.Size = New System.Drawing.Size(60, 21)
        Me.Label46.TabIndex = 2
        Me.Label46.Text = "Details:"
        '
        'FormPayment
        '
        Me.AcceptButton = Me.btnOK
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 21.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.DarkGreen
        Me.ClientSize = New System.Drawing.Size(1254, 693)
        Me.Controls.Add(Me.lblCompanyName)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.lblNetworkStatus)
        Me.Controls.Add(Me.btnClose)
        Me.Controls.Add(Me.btnBliilingStatement)
        Me.Controls.Add(Me.GroupBox5)
        Me.Controls.Add(Me.GroupBox3)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.lblTotal)
        Me.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ForeColor = System.Drawing.Color.White
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.Name = "FormPayment"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "FormPayment"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        CType(Me.txtCustomerCount, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox2.ResumeLayout(False)
        CType(Me.QDataGridView1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox3.ResumeLayout(False)
        Me.grpBoxGC.ResumeLayout(False)
        Me.grpBoxGC.PerformLayout()
        Me.grpBoxCheque.ResumeLayout(False)
        Me.grpBoxCheque.PerformLayout()
        Me.CreditGroupBox.ResumeLayout(False)
        Me.CreditGroupBox.PerformLayout()
        Me.FoodPandaGroupBox.ResumeLayout(False)
        Me.FoodPandaGroupBox.PerformLayout()
        Me.PaymayaGroupBox.ResumeLayout(False)
        Me.PaymayaGroupBox.PerformLayout()
        Me.GcashGroupBox.ResumeLayout(False)
        Me.GcashGroupBox.PerformLayout()
        Me.grpBoxCash.ResumeLayout(False)
        Me.grpBoxCash.PerformLayout()
        Me.GroupBox4.ResumeLayout(False)
        Me.grpBoxPersonalCredit.ResumeLayout(False)
        Me.grpBoxPersonalCredit.PerformLayout()
        Me.grpBoxCreditCard.ResumeLayout(False)
        Me.grpBoxCreditCard.PerformLayout()
        Me.GroupBox5.ResumeLayout(False)
        Me.GroupBox7.ResumeLayout(False)
        Me.GroupBox7.PerformLayout()
        Me.GroupBox6.ResumeLayout(False)
        Me.GroupBox6.PerformLayout()
        Me.GrabFoodGroupBox.ResumeLayout(False)
        Me.GrabFoodGroupBox.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents lblTotal As System.Windows.Forms.Label
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
    Friend WithEvents txtCustomerCount As System.Windows.Forms.NumericUpDown
    Friend WithEvents lblTable As System.Windows.Forms.Label
    Friend WithEvents lblTransactionID As System.Windows.Forms.Label
    Friend WithEvents btnAddCustomer As CommonControls.qButton
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents GroupBox5 As System.Windows.Forms.GroupBox
    Friend WithEvents GroupBox6 As System.Windows.Forms.GroupBox
    Friend WithEvents rbtnSPLPHP As System.Windows.Forms.RadioButton
    Friend WithEvents rbtnSPLPercent As System.Windows.Forms.RadioButton
    Friend WithEvents txtSPLDiscount As CommonControls.qTextBoxNumeric
    Friend WithEvents ddlSpecialDiscount As System.Windows.Forms.ComboBox
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents GroupBox7 As System.Windows.Forms.GroupBox
    Friend WithEvents lblCustomDiscount As System.Windows.Forms.Label
    Friend WithEvents lblHolderName As System.Windows.Forms.Label
    Friend WithEvents txtControlNo As CommonControls.qTextBox
    Friend WithEvents Label12 As System.Windows.Forms.Label
    Friend WithEvents Label11 As System.Windows.Forms.Label
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents QDataGridView1 As CommonControls.qDataGridView
    Friend WithEvents grpBoxGC As System.Windows.Forms.GroupBox
    Friend WithEvents Label15 As System.Windows.Forms.Label
    Friend WithEvents txtGCAmount As CommonControls.qTextBoxNumeric
    Friend WithEvents txtGCCode As CommonControls.qTextBox
    Friend WithEvents Label14 As System.Windows.Forms.Label
    Friend WithEvents Label13 As System.Windows.Forms.Label
    Friend WithEvents txtGCCardNo As CommonControls.qTextBox
    Friend WithEvents grpBoxCash As System.Windows.Forms.GroupBox
    Friend WithEvents txtCash As CommonControls.qTextBoxNumeric
    Friend WithEvents grpBoxCreditCard As System.Windows.Forms.GroupBox
    Friend WithEvents Label16 As System.Windows.Forms.Label
    Friend WithEvents txtCCAmount As CommonControls.qTextBoxNumeric
    Friend WithEvents txtCCName As CommonControls.qTextBox
    Friend WithEvents Label17 As System.Windows.Forms.Label
    Friend WithEvents Label18 As System.Windows.Forms.Label
    Friend WithEvents txtCCCardNumber As CommonControls.qTextBox
    Friend WithEvents txtCCCode As CommonControls.qTextBox
    Friend WithEvents txtCCCardProvider As CommonControls.qTextBox
    Friend WithEvents Label21 As System.Windows.Forms.Label
    Friend WithEvents Label20 As System.Windows.Forms.Label
    Friend WithEvents Label19 As System.Windows.Forms.Label
    Friend WithEvents grpBoxCheque As System.Windows.Forms.GroupBox
    Friend WithEvents txtChequeDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents txtChequeBankName As CommonControls.qTextBox
    Friend WithEvents Label22 As System.Windows.Forms.Label
    Friend WithEvents Label25 As System.Windows.Forms.Label
    Friend WithEvents txtChequeAmount As CommonControls.qTextBoxNumeric
    Friend WithEvents txtChequeNo As CommonControls.qTextBox
    Friend WithEvents Label26 As System.Windows.Forms.Label
    Friend WithEvents Label27 As System.Windows.Forms.Label
    Friend WithEvents txtCCExpiryDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents grpBoxPersonalCredit As System.Windows.Forms.GroupBox
    Friend WithEvents txtPCContactNo As CommonControls.qTextBox
    Friend WithEvents txtPCTerms As CommonControls.qTextBox
    Friend WithEvents Label30 As System.Windows.Forms.Label
    Friend WithEvents txtPCAddress As CommonControls.qTextBox
    Friend WithEvents Label23 As System.Windows.Forms.Label
    Friend WithEvents Label24 As System.Windows.Forms.Label
    Friend WithEvents txtPCAmount As CommonControls.qTextBoxNumeric
    Friend WithEvents txtPCName As CommonControls.qTextBox
    Friend WithEvents Label28 As System.Windows.Forms.Label
    Friend WithEvents Label29 As System.Windows.Forms.Label
    Friend WithEvents btnOK As CommonControls.qButton
    Friend WithEvents btnBliilingStatement As CommonControls.qButton
    Friend WithEvents btnClose As CommonControls.qButton
    Friend WithEvents lblNetworkStatus As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents lblCompanyName As System.Windows.Forms.Label
    Friend WithEvents BackgroundWorker1 As System.ComponentModel.BackgroundWorker
    Friend WithEvents TimerPingServer As System.Windows.Forms.Timer
    Friend WithEvents btnCash0 As CommonControls.qButton
    Friend WithEvents btnCash9 As CommonControls.qButton
    Friend WithEvents btnCash8 As CommonControls.qButton
    Friend WithEvents btnCash7 As CommonControls.qButton
    Friend WithEvents btnCash6 As CommonControls.qButton
    Friend WithEvents btnCash5 As CommonControls.qButton
    Friend WithEvents btnCash4 As CommonControls.qButton
    Friend WithEvents btnCash3 As CommonControls.qButton
    Friend WithEvents btnCash2 As CommonControls.qButton
    Friend WithEvents btnCash1 As CommonControls.qButton
    Friend WithEvents btnExactAmount As CommonControls.qButton
    Friend WithEvents btnClear As CommonControls.qButton
    Friend WithEvents btn500 As CommonControls.qButton
    Friend WithEvents btn200 As CommonControls.qButton
    Friend WithEvents btn100 As CommonControls.qButton
    Friend WithEvents btn50 As CommonControls.qButton
    Friend WithEvents btn1000 As CommonControls.qButton
    Friend WithEvents GroupBox4 As System.Windows.Forms.GroupBox
    Friend WithEvents btn20 As CommonControls.qButton
    Friend WithEvents btn10 As CommonControls.qButton
    Friend WithEvents btn5 As CommonControls.qButton
    Friend WithEvents btn1 As CommonControls.qButton
    Friend WithEvents clmnID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents clmnName As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents clmnQTY As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents clmnAmount As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents clmnSplit As System.Windows.Forms.DataGridViewCheckBoxColumn
    Friend WithEvents clmnPrice As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents clmncost As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents clmnremarks As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents clmndate As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents clmnorder_type_id As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents clmnTable As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents clmnMenuID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ModeOfPaymentComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents GcashGroupBox As System.Windows.Forms.GroupBox
    Friend WithEvents Label31 As System.Windows.Forms.Label
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents GcashAmountQTextBoxNumeric As CommonControls.qTextBoxNumeric
    Friend WithEvents GCashRefrenceQTextBox As CommonControls.qTextBox
    Friend WithEvents GcashNumberQTextBox As CommonControls.qTextBox
    Friend WithEvents GcashNameQTextBox As CommonControls.qTextBox
    Friend WithEvents PaymayaGroupBox As System.Windows.Forms.GroupBox
    Friend WithEvents PaymayaAmountQTextBoxNumeric As CommonControls.qTextBoxNumeric
    Friend WithEvents PaymayaRefNumberQTextBox As CommonControls.qTextBox
    Friend WithEvents PaymayaAccountQTextBox As CommonControls.qTextBox
    Friend WithEvents PaymayaNameQTextBox As CommonControls.qTextBox
    Friend WithEvents Label32 As System.Windows.Forms.Label
    Friend WithEvents Label33 As System.Windows.Forms.Label
    Friend WithEvents Label34 As System.Windows.Forms.Label
    Friend WithEvents Label35 As System.Windows.Forms.Label
    Friend WithEvents CreditGroupBox As System.Windows.Forms.GroupBox
    Friend WithEvents CreditCompanyLabel As System.Windows.Forms.Label
    Friend WithEvents CreditNameLabel As System.Windows.Forms.Label
    Friend WithEvents CreditAmountQTextBoxNumeric As CommonControls.qTextBoxNumeric
    Friend WithEvents CreditCodeQTextBox As CommonControls.qTextBox
    Friend WithEvents Label36 As System.Windows.Forms.Label
    Friend WithEvents Label37 As System.Windows.Forms.Label
    Friend WithEvents Label38 As System.Windows.Forms.Label
    Friend WithEvents Label39 As System.Windows.Forms.Label
    Friend WithEvents CreditRemarksQTextBox As CommonControls.qTextBox
    Friend WithEvents Label40 As System.Windows.Forms.Label
    Friend WithEvents FoodPandaGroupBox As System.Windows.Forms.GroupBox
    Friend WithEvents FPAmountQTextBoxNumeric As CommonControls.qTextBoxNumeric
    Friend WithEvents FPOrderNoQTextBox2 As CommonControls.qTextBox
    Friend WithEvents FPDetailsQTextBox As CommonControls.qTextBox
    Friend WithEvents Label41 As System.Windows.Forms.Label
    Friend WithEvents Label43 As System.Windows.Forms.Label
    Friend WithEvents Label44 As System.Windows.Forms.Label
    Friend WithEvents GrabFoodGroupBox As System.Windows.Forms.GroupBox
    Friend WithEvents GFAmountQTextBoxNumeric As CommonControls.qTextBoxNumeric
    Friend WithEvents GFOrderNoQTextBox As CommonControls.qTextBox
    Friend WithEvents GFDetailsQTextBox As CommonControls.qTextBox
    Friend WithEvents Label42 As System.Windows.Forms.Label
    Friend WithEvents Label45 As System.Windows.Forms.Label
    Friend WithEvents Label46 As System.Windows.Forms.Label
End Class
