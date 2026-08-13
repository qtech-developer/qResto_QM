<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class formComputerSettings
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(formComputerSettings))
        Me.Label1 = New System.Windows.Forms.Label
        Me.Label2 = New System.Windows.Forms.Label
        Me.txtCol = New CommonControls.qTextBox
        Me.btnSave = New CommonControls.qButton
        Me.Label3 = New System.Windows.Forms.Label
        Me.rbtnOn = New System.Windows.Forms.RadioButton
        Me.rbtnOff = New System.Windows.Forms.RadioButton
        Me.Label4 = New System.Windows.Forms.Label
        Me.txtPole_display_com_port = New CommonControls.qTextBox
        Me.Label5 = New System.Windows.Forms.Label
        Me.txtProcess_summary_location = New CommonControls.qTextBox
        Me.Label6 = New System.Windows.Forms.Label
        Me.Panel1 = New System.Windows.Forms.Panel
        Me.rbtnWaiterOff = New System.Windows.Forms.RadioButton
        Me.rbtnWaiterOn = New System.Windows.Forms.RadioButton
        Me.Label7 = New System.Windows.Forms.Label
        Me.Panel2 = New System.Windows.Forms.Panel
        Me.rbtnFastFood = New System.Windows.Forms.RadioButton
        Me.rbtnSitDown = New System.Windows.Forms.RadioButton
        Me.Label8 = New System.Windows.Forms.Label
        Me.txtServer_IP_ADDRESS = New CommonControls.qTextBox
        Me.Label9 = New System.Windows.Forms.Label
        Me.txtor_header_location = New CommonControls.qTextBox
        Me.rbtnPrintORHeaderFirstOFF = New System.Windows.Forms.RadioButton
        Me.rbtnPrintORHeaderFirstON = New System.Windows.Forms.RadioButton
        Me.rbtnCutoffHoursOff = New System.Windows.Forms.RadioButton
        Me.rbtnCutoffHoursOn = New System.Windows.Forms.RadioButton
        Me.Label12 = New System.Windows.Forms.Label
        Me.Label13 = New System.Windows.Forms.Label
        Me.txtCutoffHoursStart = New System.Windows.Forms.DateTimePicker
        Me.txtCutoffHoursEnd = New System.Windows.Forms.DateTimePicker
        Me.GroupBox1 = New System.Windows.Forms.GroupBox
        Me.Panel3 = New System.Windows.Forms.Panel
        Me.rbtnCutoffDay1 = New System.Windows.Forms.RadioButton
        Me.rbtnCutoffDay2 = New System.Windows.Forms.RadioButton
        Me.Label10 = New System.Windows.Forms.Label
        Me.Panel4 = New System.Windows.Forms.Panel
        Me.Label11 = New System.Windows.Forms.Label
        Me.GroupBox2 = New System.Windows.Forms.GroupBox
        Me.rbtnFTP = New System.Windows.Forms.RadioButton
        Me.rbtnLocal = New System.Windows.Forms.RadioButton
        Me.CloseButton1 = New CommonControls.CloseButton
        Me.Label14 = New System.Windows.Forms.Label
        Me.ddlMall = New System.Windows.Forms.ComboBox
        Me.GroupBox3 = New System.Windows.Forms.GroupBox
        Me.rbtnPrinterCodeSoft = New System.Windows.Forms.RadioButton
        Me.rbtnPrinterEpson = New System.Windows.Forms.RadioButton
        Me.Label15 = New System.Windows.Forms.Label
        Me.chkbxPrintProcessSummary = New System.Windows.Forms.CheckBox
        Me.Panel1.SuspendLayout()
        Me.Panel2.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        Me.Panel3.SuspendLayout()
        Me.Panel4.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        CType(Me.CloseButton1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox3.SuspendLayout()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Segoe UI", 24.0!)
        Me.Label1.Location = New System.Drawing.Point(0, -1)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(287, 45)
        Me.Label1.TabIndex = 1
        Me.Label1.Text = "Computer Settings"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(38, 83)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(68, 21)
        Me.Label2.TabIndex = 2
        Me.Label2.Text = "Column:"
        '
        'txtCol
        '
        Me.txtCol.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCol.Location = New System.Drawing.Point(112, 80)
        Me.txtCol.Name = "txtCol"
        Me.txtCol.Size = New System.Drawing.Size(302, 29)
        Me.txtCol.TabIndex = 1
        '
        'btnSave
        '
        Me.btnSave.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSave.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSave.ForeColor = System.Drawing.Color.White
        Me.btnSave.Location = New System.Drawing.Point(430, 471)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(100, 40)
        Me.btnSave.TabIndex = 12
        Me.btnSave.Text = "Save"
        Me.btnSave.UseVisualStyleBackColor = True
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(38, 123)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(97, 21)
        Me.Label3.TabIndex = 5
        Me.Label3.Text = "Pole Display:"
        '
        'rbtnOn
        '
        Me.rbtnOn.AutoSize = True
        Me.rbtnOn.Location = New System.Drawing.Point(141, 121)
        Me.rbtnOn.Name = "rbtnOn"
        Me.rbtnOn.Size = New System.Drawing.Size(49, 25)
        Me.rbtnOn.TabIndex = 2
        Me.rbtnOn.Text = "On"
        Me.rbtnOn.UseVisualStyleBackColor = True
        '
        'rbtnOff
        '
        Me.rbtnOff.AutoSize = True
        Me.rbtnOff.Checked = True
        Me.rbtnOff.Location = New System.Drawing.Point(196, 121)
        Me.rbtnOff.Name = "rbtnOff"
        Me.rbtnOff.Size = New System.Drawing.Size(50, 25)
        Me.rbtnOff.TabIndex = 3
        Me.rbtnOff.TabStop = True
        Me.rbtnOff.Text = "Off"
        Me.rbtnOff.UseVisualStyleBackColor = True
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(38, 160)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(169, 21)
        Me.Label4.TabIndex = 8
        Me.Label4.Text = "Pole Display COM Port:"
        '
        'txtPole_display_com_port
        '
        Me.txtPole_display_com_port.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPole_display_com_port.Location = New System.Drawing.Point(213, 157)
        Me.txtPole_display_com_port.Name = "txtPole_display_com_port"
        Me.txtPole_display_com_port.Size = New System.Drawing.Size(201, 29)
        Me.txtPole_display_com_port.TabIndex = 4
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(38, 198)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(201, 21)
        Me.Label5.TabIndex = 10
        Me.Label5.Text = "Process Summary Location:"
        '
        'txtProcess_summary_location
        '
        Me.txtProcess_summary_location.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtProcess_summary_location.Location = New System.Drawing.Point(245, 192)
        Me.txtProcess_summary_location.Name = "txtProcess_summary_location"
        Me.txtProcess_summary_location.Size = New System.Drawing.Size(169, 29)
        Me.txtProcess_summary_location.TabIndex = 5
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(38, 234)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(106, 21)
        Me.Label6.TabIndex = 12
        Me.Label6.Text = "Waiters Kiosk:"
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.rbtnWaiterOff)
        Me.Panel1.Controls.Add(Me.rbtnWaiterOn)
        Me.Panel1.Location = New System.Drawing.Point(142, 227)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(169, 37)
        Me.Panel1.TabIndex = 13
        '
        'rbtnWaiterOff
        '
        Me.rbtnWaiterOff.AutoSize = True
        Me.rbtnWaiterOff.Checked = True
        Me.rbtnWaiterOff.Location = New System.Drawing.Point(55, 3)
        Me.rbtnWaiterOff.Name = "rbtnWaiterOff"
        Me.rbtnWaiterOff.Size = New System.Drawing.Size(50, 25)
        Me.rbtnWaiterOff.TabIndex = 8
        Me.rbtnWaiterOff.TabStop = True
        Me.rbtnWaiterOff.Text = "Off"
        Me.rbtnWaiterOff.UseVisualStyleBackColor = True
        '
        'rbtnWaiterOn
        '
        Me.rbtnWaiterOn.AutoSize = True
        Me.rbtnWaiterOn.Location = New System.Drawing.Point(3, 3)
        Me.rbtnWaiterOn.Name = "rbtnWaiterOn"
        Me.rbtnWaiterOn.Size = New System.Drawing.Size(49, 25)
        Me.rbtnWaiterOn.TabIndex = 7
        Me.rbtnWaiterOn.TabStop = True
        Me.rbtnWaiterOn.Text = "On"
        Me.rbtnWaiterOn.UseVisualStyleBackColor = True
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(38, 275)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(124, 21)
        Me.Label7.TabIndex = 14
        Me.Label7.Text = "Restaurant Type:"
        '
        'Panel2
        '
        Me.Panel2.Controls.Add(Me.rbtnFastFood)
        Me.Panel2.Controls.Add(Me.rbtnSitDown)
        Me.Panel2.Location = New System.Drawing.Point(161, 270)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(193, 37)
        Me.Panel2.TabIndex = 14
        '
        'rbtnFastFood
        '
        Me.rbtnFastFood.AutoSize = True
        Me.rbtnFastFood.Checked = True
        Me.rbtnFastFood.Location = New System.Drawing.Point(91, 3)
        Me.rbtnFastFood.Name = "rbtnFastFood"
        Me.rbtnFastFood.Size = New System.Drawing.Size(94, 25)
        Me.rbtnFastFood.TabIndex = 10
        Me.rbtnFastFood.TabStop = True
        Me.rbtnFastFood.Text = "Fast Food"
        Me.rbtnFastFood.UseVisualStyleBackColor = True
        '
        'rbtnSitDown
        '
        Me.rbtnSitDown.AutoSize = True
        Me.rbtnSitDown.Location = New System.Drawing.Point(3, 3)
        Me.rbtnSitDown.Name = "rbtnSitDown"
        Me.rbtnSitDown.Size = New System.Drawing.Size(91, 25)
        Me.rbtnSitDown.TabIndex = 9
        Me.rbtnSitDown.TabStop = True
        Me.rbtnSitDown.Text = "Sit Down"
        Me.rbtnSitDown.UseVisualStyleBackColor = True
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(38, 313)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(135, 21)
        Me.Label8.TabIndex = 15
        Me.Label8.Text = "Server IP Address:"
        '
        'txtServer_IP_ADDRESS
        '
        Me.txtServer_IP_ADDRESS.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtServer_IP_ADDRESS.Location = New System.Drawing.Point(179, 310)
        Me.txtServer_IP_ADDRESS.Name = "txtServer_IP_ADDRESS"
        Me.txtServer_IP_ADDRESS.Size = New System.Drawing.Size(235, 29)
        Me.txtServer_IP_ADDRESS.TabIndex = 11
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Location = New System.Drawing.Point(38, 392)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(123, 21)
        Me.Label9.TabIndex = 17
        Me.Label9.Text = "Printer Location:"
        '
        'txtor_header_location
        '
        Me.txtor_header_location.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtor_header_location.Location = New System.Drawing.Point(167, 392)
        Me.txtor_header_location.Name = "txtor_header_location"
        Me.txtor_header_location.Size = New System.Drawing.Size(246, 29)
        Me.txtor_header_location.TabIndex = 6
        '
        'rbtnPrintORHeaderFirstOFF
        '
        Me.rbtnPrintORHeaderFirstOFF.AutoSize = True
        Me.rbtnPrintORHeaderFirstOFF.Checked = True
        Me.rbtnPrintORHeaderFirstOFF.Location = New System.Drawing.Point(68, 3)
        Me.rbtnPrintORHeaderFirstOFF.Name = "rbtnPrintORHeaderFirstOFF"
        Me.rbtnPrintORHeaderFirstOFF.Size = New System.Drawing.Size(50, 25)
        Me.rbtnPrintORHeaderFirstOFF.TabIndex = 8
        Me.rbtnPrintORHeaderFirstOFF.TabStop = True
        Me.rbtnPrintORHeaderFirstOFF.Text = "Off"
        Me.rbtnPrintORHeaderFirstOFF.UseVisualStyleBackColor = True
        '
        'rbtnPrintORHeaderFirstON
        '
        Me.rbtnPrintORHeaderFirstON.AutoSize = True
        Me.rbtnPrintORHeaderFirstON.Location = New System.Drawing.Point(3, 3)
        Me.rbtnPrintORHeaderFirstON.Name = "rbtnPrintORHeaderFirstON"
        Me.rbtnPrintORHeaderFirstON.Size = New System.Drawing.Size(49, 25)
        Me.rbtnPrintORHeaderFirstON.TabIndex = 7
        Me.rbtnPrintORHeaderFirstON.TabStop = True
        Me.rbtnPrintORHeaderFirstON.Text = "On"
        Me.rbtnPrintORHeaderFirstON.UseVisualStyleBackColor = True
        '
        'rbtnCutoffHoursOff
        '
        Me.rbtnCutoffHoursOff.AutoSize = True
        Me.rbtnCutoffHoursOff.Checked = True
        Me.rbtnCutoffHoursOff.Location = New System.Drawing.Point(135, 28)
        Me.rbtnCutoffHoursOff.Name = "rbtnCutoffHoursOff"
        Me.rbtnCutoffHoursOff.Size = New System.Drawing.Size(50, 25)
        Me.rbtnCutoffHoursOff.TabIndex = 8
        Me.rbtnCutoffHoursOff.TabStop = True
        Me.rbtnCutoffHoursOff.Text = "Off"
        Me.rbtnCutoffHoursOff.UseVisualStyleBackColor = True
        '
        'rbtnCutoffHoursOn
        '
        Me.rbtnCutoffHoursOn.AutoSize = True
        Me.rbtnCutoffHoursOn.Location = New System.Drawing.Point(70, 28)
        Me.rbtnCutoffHoursOn.Name = "rbtnCutoffHoursOn"
        Me.rbtnCutoffHoursOn.Size = New System.Drawing.Size(49, 25)
        Me.rbtnCutoffHoursOn.TabIndex = 7
        Me.rbtnCutoffHoursOn.TabStop = True
        Me.rbtnCutoffHoursOn.Text = "On"
        Me.rbtnCutoffHoursOn.UseVisualStyleBackColor = True
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Location = New System.Drawing.Point(6, 67)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(45, 21)
        Me.Label12.TabIndex = 21
        Me.Label12.Text = "Start:"
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Location = New System.Drawing.Point(6, 100)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(39, 21)
        Me.Label13.TabIndex = 22
        Me.Label13.Text = "End:"
        '
        'txtCutoffHoursStart
        '
        Me.txtCutoffHoursStart.CustomFormat = "hh:mm tt"
        Me.txtCutoffHoursStart.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.txtCutoffHoursStart.Location = New System.Drawing.Point(84, 59)
        Me.txtCutoffHoursStart.Name = "txtCutoffHoursStart"
        Me.txtCutoffHoursStart.Size = New System.Drawing.Size(130, 29)
        Me.txtCutoffHoursStart.TabIndex = 23
        '
        'txtCutoffHoursEnd
        '
        Me.txtCutoffHoursEnd.CustomFormat = "hh:mm tt"
        Me.txtCutoffHoursEnd.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.txtCutoffHoursEnd.Location = New System.Drawing.Point(84, 94)
        Me.txtCutoffHoursEnd.Name = "txtCutoffHoursEnd"
        Me.txtCutoffHoursEnd.Size = New System.Drawing.Size(130, 29)
        Me.txtCutoffHoursEnd.TabIndex = 24
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.rbtnCutoffHoursOn)
        Me.GroupBox1.Controls.Add(Me.txtCutoffHoursEnd)
        Me.GroupBox1.Controls.Add(Me.rbtnCutoffHoursOff)
        Me.GroupBox1.Controls.Add(Me.txtCutoffHoursStart)
        Me.GroupBox1.Controls.Add(Me.Label12)
        Me.GroupBox1.Controls.Add(Me.Label13)
        Me.GroupBox1.ForeColor = System.Drawing.Color.White
        Me.GroupBox1.Location = New System.Drawing.Point(479, 65)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(242, 141)
        Me.GroupBox1.TabIndex = 25
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Cutoff hours"
        '
        'Panel3
        '
        Me.Panel3.Controls.Add(Me.rbtnCutoffDay1)
        Me.Panel3.Controls.Add(Me.rbtnCutoffDay2)
        Me.Panel3.Location = New System.Drawing.Point(479, 233)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(199, 74)
        Me.Panel3.TabIndex = 26
        '
        'rbtnCutoffDay1
        '
        Me.rbtnCutoffDay1.AutoSize = True
        Me.rbtnCutoffDay1.Location = New System.Drawing.Point(6, 6)
        Me.rbtnCutoffDay1.Name = "rbtnCutoffDay1"
        Me.rbtnCutoffDay1.Size = New System.Drawing.Size(157, 25)
        Me.rbtnCutoffDay1.TabIndex = 27
        Me.rbtnCutoffDay1.TabStop = True
        Me.rbtnCutoffDay1.Text = "The day after login"
        Me.rbtnCutoffDay1.UseVisualStyleBackColor = True
        '
        'rbtnCutoffDay2
        '
        Me.rbtnCutoffDay2.AutoSize = True
        Me.rbtnCutoffDay2.Checked = True
        Me.rbtnCutoffDay2.Location = New System.Drawing.Point(6, 37)
        Me.rbtnCutoffDay2.Name = "rbtnCutoffDay2"
        Me.rbtnCutoffDay2.Size = New System.Drawing.Size(190, 25)
        Me.rbtnCutoffDay2.TabIndex = 28
        Me.rbtnCutoffDay2.TabStop = True
        Me.rbtnCutoffDay2.Text = "The next day after login"
        Me.rbtnCutoffDay2.UseVisualStyleBackColor = True
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Location = New System.Drawing.Point(475, 209)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(92, 21)
        Me.Label10.TabIndex = 25
        Me.Label10.Text = "Cutoff Date:"
        '
        'Panel4
        '
        Me.Panel4.Controls.Add(Me.rbtnPrintORHeaderFirstOFF)
        Me.Panel4.Controls.Add(Me.rbtnPrintORHeaderFirstON)
        Me.Panel4.Location = New System.Drawing.Point(208, 349)
        Me.Panel4.Name = "Panel4"
        Me.Panel4.Size = New System.Drawing.Size(131, 36)
        Me.Panel4.TabIndex = 27
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Location = New System.Drawing.Point(38, 354)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(163, 21)
        Me.Label11.TabIndex = 28
        Me.Label11.Text = "Print O.R Header First:"
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.rbtnFTP)
        Me.GroupBox2.Controls.Add(Me.rbtnLocal)
        Me.GroupBox2.ForeColor = System.Drawing.Color.White
        Me.GroupBox2.Location = New System.Drawing.Point(479, 313)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(200, 100)
        Me.GroupBox2.TabIndex = 29
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Saving of Text File"
        '
        'rbtnFTP
        '
        Me.rbtnFTP.AutoSize = True
        Me.rbtnFTP.Checked = True
        Me.rbtnFTP.Location = New System.Drawing.Point(6, 28)
        Me.rbtnFTP.Name = "rbtnFTP"
        Me.rbtnFTP.Size = New System.Drawing.Size(116, 25)
        Me.rbtnFTP.TabIndex = 29
        Me.rbtnFTP.TabStop = True
        Me.rbtnFTP.Text = "Send via FTP"
        Me.rbtnFTP.UseVisualStyleBackColor = True
        '
        'rbtnLocal
        '
        Me.rbtnLocal.AutoSize = True
        Me.rbtnLocal.Location = New System.Drawing.Point(6, 59)
        Me.rbtnLocal.Name = "rbtnLocal"
        Me.rbtnLocal.Size = New System.Drawing.Size(105, 25)
        Me.rbtnLocal.TabIndex = 30
        Me.rbtnLocal.Text = "Save localy"
        Me.rbtnLocal.UseVisualStyleBackColor = True
        '
        'CloseButton1
        '
        Me.CloseButton1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CloseButton1.BackgroundImage = CType(resources.GetObject("CloseButton1.BackgroundImage"), System.Drawing.Image)
        Me.CloseButton1.Cursor = System.Windows.Forms.Cursors.Hand
        Me.CloseButton1.Location = New System.Drawing.Point(909, -1)
        Me.CloseButton1.Name = "CloseButton1"
        Me.CloseButton1.Size = New System.Drawing.Size(50, 50)
        Me.CloseButton1.TabIndex = 0
        Me.CloseButton1.TabStop = False
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.Location = New System.Drawing.Point(38, 430)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(43, 21)
        Me.Label14.TabIndex = 30
        Me.Label14.Text = "Mall:"
        '
        'ddlMall
        '
        Me.ddlMall.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ddlMall.FormattingEnabled = True
        Me.ddlMall.Items.AddRange(New Object() {"None", "Star Mall", "Robinsons Mall", "Eastwood Mall", "Ayala Mall"})
        Me.ddlMall.Location = New System.Drawing.Point(87, 427)
        Me.ddlMall.Name = "ddlMall"
        Me.ddlMall.Size = New System.Drawing.Size(327, 29)
        Me.ddlMall.TabIndex = 31
        '
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.rbtnPrinterCodeSoft)
        Me.GroupBox3.Controls.Add(Me.rbtnPrinterEpson)
        Me.GroupBox3.ForeColor = System.Drawing.Color.White
        Me.GroupBox3.Location = New System.Drawing.Point(727, 65)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(200, 100)
        Me.GroupBox3.TabIndex = 31
        Me.GroupBox3.TabStop = False
        Me.GroupBox3.Text = "Printer"
        '
        'rbtnPrinterCodeSoft
        '
        Me.rbtnPrinterCodeSoft.AutoSize = True
        Me.rbtnPrinterCodeSoft.Checked = True
        Me.rbtnPrinterCodeSoft.Location = New System.Drawing.Point(6, 28)
        Me.rbtnPrinterCodeSoft.Name = "rbtnPrinterCodeSoft"
        Me.rbtnPrinterCodeSoft.Size = New System.Drawing.Size(96, 25)
        Me.rbtnPrinterCodeSoft.TabIndex = 29
        Me.rbtnPrinterCodeSoft.TabStop = True
        Me.rbtnPrinterCodeSoft.Text = "Code Soft"
        Me.rbtnPrinterCodeSoft.UseVisualStyleBackColor = True
        '
        'rbtnPrinterEpson
        '
        Me.rbtnPrinterEpson.AutoSize = True
        Me.rbtnPrinterEpson.Location = New System.Drawing.Point(6, 59)
        Me.rbtnPrinterEpson.Name = "rbtnPrinterEpson"
        Me.rbtnPrinterEpson.Size = New System.Drawing.Size(78, 25)
        Me.rbtnPrinterEpson.TabIndex = 30
        Me.rbtnPrinterEpson.Text = "EPSON"
        Me.rbtnPrinterEpson.UseVisualStyleBackColor = True
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.Location = New System.Drawing.Point(475, 427)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(175, 21)
        Me.Label15.TabIndex = 32
        Me.Label15.Text = "Print Process Summary:"
        '
        'chkbxPrintProcessSummary
        '
        Me.chkbxPrintProcessSummary.AutoSize = True
        Me.chkbxPrintProcessSummary.Location = New System.Drawing.Point(656, 426)
        Me.chkbxPrintProcessSummary.Name = "chkbxPrintProcessSummary"
        Me.chkbxPrintProcessSummary.Size = New System.Drawing.Size(121, 25)
        Me.chkbxPrintProcessSummary.TabIndex = 33
        Me.chkbxPrintProcessSummary.Text = "(Check if yes)"
        Me.chkbxPrintProcessSummary.UseVisualStyleBackColor = True
        '
        'formComputerSettings
        '
        Me.AcceptButton = Me.btnSave
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 21.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.DarkGreen
        Me.ClientSize = New System.Drawing.Size(958, 523)
        Me.Controls.Add(Me.chkbxPrintProcessSummary)
        Me.Controls.Add(Me.Label15)
        Me.Controls.Add(Me.GroupBox3)
        Me.Controls.Add(Me.ddlMall)
        Me.Controls.Add(Me.Label14)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.Panel3)
        Me.Controls.Add(Me.Label11)
        Me.Controls.Add(Me.Label10)
        Me.Controls.Add(Me.txtor_header_location)
        Me.Controls.Add(Me.Panel4)
        Me.Controls.Add(Me.Label9)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.txtServer_IP_ADDRESS)
        Me.Controls.Add(Me.Label8)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.txtProcess_summary_location)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.txtPole_display_com_port)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.rbtnOff)
        Me.Controls.Add(Me.rbtnOn)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.btnSave)
        Me.Controls.Add(Me.txtCol)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.CloseButton1)
        Me.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ForeColor = System.Drawing.Color.White
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.Name = "formComputerSettings"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "ComputerSettings"
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.Panel3.ResumeLayout(False)
        Me.Panel3.PerformLayout()
        Me.Panel4.ResumeLayout(False)
        Me.Panel4.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        CType(Me.CloseButton1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox3.ResumeLayout(False)
        Me.GroupBox3.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents CloseButton1 As CommonControls.CloseButton
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents txtCol As CommonControls.qTextBox
    Friend WithEvents btnSave As CommonControls.qButton
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents rbtnOn As System.Windows.Forms.RadioButton
    Friend WithEvents rbtnOff As System.Windows.Forms.RadioButton
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents txtPole_display_com_port As CommonControls.qTextBox
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents txtProcess_summary_location As CommonControls.qTextBox
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents rbtnWaiterOff As System.Windows.Forms.RadioButton
    Friend WithEvents rbtnWaiterOn As System.Windows.Forms.RadioButton
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents rbtnFastFood As System.Windows.Forms.RadioButton
    Friend WithEvents rbtnSitDown As System.Windows.Forms.RadioButton
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents txtServer_IP_ADDRESS As CommonControls.qTextBox
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents txtor_header_location As CommonControls.qTextBox
    Friend WithEvents rbtnPrintORHeaderFirstOFF As System.Windows.Forms.RadioButton
    Friend WithEvents rbtnPrintORHeaderFirstON As System.Windows.Forms.RadioButton
    Friend WithEvents rbtnCutoffHoursOff As System.Windows.Forms.RadioButton
    Friend WithEvents rbtnCutoffHoursOn As System.Windows.Forms.RadioButton
    Friend WithEvents Label12 As System.Windows.Forms.Label
    Friend WithEvents Label13 As System.Windows.Forms.Label
    Friend WithEvents txtCutoffHoursStart As System.Windows.Forms.DateTimePicker
    Friend WithEvents txtCutoffHoursEnd As System.Windows.Forms.DateTimePicker
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents Panel3 As System.Windows.Forms.Panel
    Friend WithEvents rbtnCutoffDay1 As System.Windows.Forms.RadioButton
    Friend WithEvents rbtnCutoffDay2 As System.Windows.Forms.RadioButton
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents Panel4 As System.Windows.Forms.Panel
    Friend WithEvents Label11 As System.Windows.Forms.Label
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents rbtnFTP As System.Windows.Forms.RadioButton
    Friend WithEvents rbtnLocal As System.Windows.Forms.RadioButton
    Friend WithEvents Label14 As System.Windows.Forms.Label
    Friend WithEvents ddlMall As System.Windows.Forms.ComboBox
    Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
    Friend WithEvents rbtnPrinterCodeSoft As System.Windows.Forms.RadioButton
    Friend WithEvents rbtnPrinterEpson As System.Windows.Forms.RadioButton
    Friend WithEvents Label15 As System.Windows.Forms.Label
    Friend WithEvents chkbxPrintProcessSummary As System.Windows.Forms.CheckBox
End Class
