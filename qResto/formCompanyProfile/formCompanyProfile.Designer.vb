<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class formCompanyProfile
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(formCompanyProfile))
        Me.CloseButton1 = New CommonControls.CloseButton
        Me.Label1 = New System.Windows.Forms.Label
        Me.Label2 = New System.Windows.Forms.Label
        Me.txtname = New CommonControls.qTextBox
        Me.txtowner = New CommonControls.qTextBox
        Me.Label3 = New System.Windows.Forms.Label
        Me.txttin_no = New CommonControls.qTextBox
        Me.Label4 = New System.Windows.Forms.Label
        Me.txtaddress = New CommonControls.qTextBox
        Me.Label7 = New System.Windows.Forms.Label
        Me.txtcontact = New CommonControls.qTextBox
        Me.Label8 = New System.Windows.Forms.Label
        Me.btnSave = New CommonControls.qButton
        Me.rbtnOff = New System.Windows.Forms.RadioButton
        Me.rbtnOn = New System.Windows.Forms.RadioButton
        Me.Label11 = New System.Windows.Forms.Label
        Me.Label16 = New System.Windows.Forms.Label
        Me.Label17 = New System.Windows.Forms.Label
        Me.Panel2 = New System.Windows.Forms.Panel
        Me.rbtnDelivery_is_php = New System.Windows.Forms.RadioButton
        Me.rbtnDelivery_is_percent = New System.Windows.Forms.RadioButton
        Me.Label12 = New System.Windows.Forms.Label
        Me.txtDelivery_charge = New CommonControls.qTextBoxNumeric
        Me.Label13 = New System.Windows.Forms.Label
        Me.Label14 = New System.Windows.Forms.Label
        Me.txtBranch = New CommonControls.qTextBox
        Me.txtTerminal_Name = New CommonControls.qTextBox
        Me.Label15 = New System.Windows.Forms.Label
        Me.btnBrowse = New System.Windows.Forms.LinkLabel
        Me.pbxLogo = New System.Windows.Forms.PictureBox
        Me.OpenFileDialog1 = New System.Windows.Forms.OpenFileDialog
        Me.txtService_charge = New System.Windows.Forms.NumericUpDown
        Me.btnClearImage = New CommonControls.qButton
        Me.txtMerchant_name = New CommonControls.qTextBox
        Me.Label5 = New System.Windows.Forms.Label
        CType(Me.CloseButton1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel2.SuspendLayout()
        CType(Me.pbxLogo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtService_charge, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'CloseButton1
        '
        Me.CloseButton1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CloseButton1.BackgroundImage = CType(resources.GetObject("CloseButton1.BackgroundImage"), System.Drawing.Image)
        Me.CloseButton1.Cursor = System.Windows.Forms.Cursors.Hand
        Me.CloseButton1.Location = New System.Drawing.Point(714, -2)
        Me.CloseButton1.Name = "CloseButton1"
        Me.CloseButton1.Size = New System.Drawing.Size(50, 50)
        Me.CloseButton1.TabIndex = 0
        Me.CloseButton1.TabStop = False
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Segoe UI", 24.0!)
        Me.Label1.Location = New System.Drawing.Point(0, -2)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(255, 45)
        Me.Label1.TabIndex = 1
        Me.Label1.Text = "Company Profile"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(45, 78)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(55, 21)
        Me.Label2.TabIndex = 2
        Me.Label2.Text = "Name:"
        '
        'txtname
        '
        Me.txtname.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtname.Location = New System.Drawing.Point(174, 75)
        Me.txtname.Name = "txtname"
        Me.txtname.Size = New System.Drawing.Size(200, 29)
        Me.txtname.TabIndex = 1
        '
        'txtowner
        '
        Me.txtowner.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtowner.Location = New System.Drawing.Point(174, 110)
        Me.txtowner.Name = "txtowner"
        Me.txtowner.Size = New System.Drawing.Size(200, 29)
        Me.txtowner.TabIndex = 2
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(45, 113)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(60, 21)
        Me.Label3.TabIndex = 4
        Me.Label3.Text = "Owner:"
        '
        'txttin_no
        '
        Me.txttin_no.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txttin_no.Location = New System.Drawing.Point(174, 180)
        Me.txttin_no.Name = "txttin_no"
        Me.txttin_no.Size = New System.Drawing.Size(200, 29)
        Me.txttin_no.TabIndex = 4
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(45, 183)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(50, 21)
        Me.Label4.TabIndex = 6
        Me.Label4.Text = "TIN #:"
        '
        'txtaddress
        '
        Me.txtaddress.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtaddress.Location = New System.Drawing.Point(174, 215)
        Me.txtaddress.Name = "txtaddress"
        Me.txtaddress.Size = New System.Drawing.Size(200, 29)
        Me.txtaddress.TabIndex = 5
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(45, 218)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(69, 21)
        Me.Label7.TabIndex = 12
        Me.Label7.Text = "Address:"
        '
        'txtcontact
        '
        Me.txtcontact.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtcontact.Location = New System.Drawing.Point(174, 250)
        Me.txtcontact.Name = "txtcontact"
        Me.txtcontact.Size = New System.Drawing.Size(200, 29)
        Me.txtcontact.TabIndex = 6
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(45, 253)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(79, 21)
        Me.Label8.TabIndex = 14
        Me.Label8.Text = "Contact #:"
        '
        'btnSave
        '
        Me.btnSave.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSave.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSave.ForeColor = System.Drawing.Color.White
        Me.btnSave.Location = New System.Drawing.Point(355, 382)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(100, 40)
        Me.btnSave.TabIndex = 16
        Me.btnSave.Text = "Save"
        Me.btnSave.UseVisualStyleBackColor = True
        '
        'rbtnOff
        '
        Me.rbtnOff.AutoSize = True
        Me.rbtnOff.Location = New System.Drawing.Point(598, 162)
        Me.rbtnOff.Name = "rbtnOff"
        Me.rbtnOff.Size = New System.Drawing.Size(50, 25)
        Me.rbtnOff.TabIndex = 14
        Me.rbtnOff.Text = "Off"
        Me.rbtnOff.UseVisualStyleBackColor = True
        '
        'rbtnOn
        '
        Me.rbtnOn.AutoSize = True
        Me.rbtnOn.Checked = True
        Me.rbtnOn.Location = New System.Drawing.Point(543, 162)
        Me.rbtnOn.Name = "rbtnOn"
        Me.rbtnOn.Size = New System.Drawing.Size(49, 25)
        Me.rbtnOn.TabIndex = 13
        Me.rbtnOn.TabStop = True
        Me.rbtnOn.Text = "On"
        Me.rbtnOn.UseVisualStyleBackColor = True
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Location = New System.Drawing.Point(407, 145)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(131, 42)
        Me.Label11.TabIndex = 24
        Me.Label11.Text = "Menu Printing on" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "different location:"
        '
        'Label16
        '
        Me.Label16.AutoSize = True
        Me.Label16.Location = New System.Drawing.Point(45, 289)
        Me.Label16.Name = "Label16"
        Me.Label16.Size = New System.Drawing.Size(117, 21)
        Me.Label16.TabIndex = 31
        Me.Label16.Text = "Service Charge:"
        '
        'Label17
        '
        Me.Label17.AutoSize = True
        Me.Label17.Location = New System.Drawing.Point(45, 324)
        Me.Label17.Name = "Label17"
        Me.Label17.Size = New System.Drawing.Size(124, 21)
        Me.Label17.TabIndex = 32
        Me.Label17.Text = "Delivery Charge:"
        '
        'Panel2
        '
        Me.Panel2.Controls.Add(Me.rbtnDelivery_is_php)
        Me.Panel2.Controls.Add(Me.rbtnDelivery_is_percent)
        Me.Panel2.Location = New System.Drawing.Point(271, 313)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(112, 36)
        Me.Panel2.TabIndex = 34
        '
        'rbtnDelivery_is_php
        '
        Me.rbtnDelivery_is_php.AutoSize = True
        Me.rbtnDelivery_is_php.Location = New System.Drawing.Point(54, 5)
        Me.rbtnDelivery_is_php.Name = "rbtnDelivery_is_php"
        Me.rbtnDelivery_is_php.Size = New System.Drawing.Size(57, 25)
        Me.rbtnDelivery_is_php.TabIndex = 10
        Me.rbtnDelivery_is_php.Text = "PHP"
        Me.rbtnDelivery_is_php.UseVisualStyleBackColor = True
        '
        'rbtnDelivery_is_percent
        '
        Me.rbtnDelivery_is_percent.AutoSize = True
        Me.rbtnDelivery_is_percent.Checked = True
        Me.rbtnDelivery_is_percent.Location = New System.Drawing.Point(7, 5)
        Me.rbtnDelivery_is_percent.Name = "rbtnDelivery_is_percent"
        Me.rbtnDelivery_is_percent.Size = New System.Drawing.Size(41, 25)
        Me.rbtnDelivery_is_percent.TabIndex = 9
        Me.rbtnDelivery_is_percent.TabStop = True
        Me.rbtnDelivery_is_percent.Text = "%"
        Me.rbtnDelivery_is_percent.UseVisualStyleBackColor = True
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Location = New System.Drawing.Point(268, 289)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(23, 21)
        Me.Label12.TabIndex = 36
        Me.Label12.Text = "%"
        '
        'txtDelivery_charge
        '
        Me.txtDelivery_charge.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtDelivery_charge.Location = New System.Drawing.Point(174, 320)
        Me.txtDelivery_charge.Name = "txtDelivery_charge"
        Me.txtDelivery_charge.Size = New System.Drawing.Size(91, 29)
        Me.txtDelivery_charge.TabIndex = 8
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Location = New System.Drawing.Point(407, 78)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(61, 21)
        Me.Label13.TabIndex = 37
        Me.Label13.Text = "Branch:"
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.Location = New System.Drawing.Point(407, 114)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(118, 21)
        Me.Label14.TabIndex = 38
        Me.Label14.Text = "Terminal Name:"
        '
        'txtBranch
        '
        Me.txtBranch.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtBranch.Location = New System.Drawing.Point(536, 76)
        Me.txtBranch.Name = "txtBranch"
        Me.txtBranch.Size = New System.Drawing.Size(200, 29)
        Me.txtBranch.TabIndex = 11
        '
        'txtTerminal_Name
        '
        Me.txtTerminal_Name.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtTerminal_Name.Location = New System.Drawing.Point(536, 111)
        Me.txtTerminal_Name.Name = "txtTerminal_Name"
        Me.txtTerminal_Name.Size = New System.Drawing.Size(200, 29)
        Me.txtTerminal_Name.TabIndex = 12
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.Location = New System.Drawing.Point(407, 203)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(48, 21)
        Me.Label15.TabIndex = 39
        Me.Label15.Text = "Logo:"
        '
        'btnBrowse
        '
        Me.btnBrowse.AutoSize = True
        Me.btnBrowse.LinkColor = System.Drawing.Color.DodgerBlue
        Me.btnBrowse.Location = New System.Drawing.Point(461, 203)
        Me.btnBrowse.Name = "btnBrowse"
        Me.btnBrowse.Size = New System.Drawing.Size(108, 21)
        Me.btnBrowse.TabIndex = 15
        Me.btnBrowse.TabStop = True
        Me.btnBrowse.Text = "Browse image"
        '
        'pbxLogo
        '
        Me.pbxLogo.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
        Me.pbxLogo.Location = New System.Drawing.Point(465, 227)
        Me.pbxLogo.Name = "pbxLogo"
        Me.pbxLogo.Size = New System.Drawing.Size(150, 80)
        Me.pbxLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.pbxLogo.TabIndex = 41
        Me.pbxLogo.TabStop = False
        '
        'OpenFileDialog1
        '
        Me.OpenFileDialog1.FileName = "OpenFileDialog1"
        '
        'txtService_charge
        '
        Me.txtService_charge.Location = New System.Drawing.Point(174, 285)
        Me.txtService_charge.Name = "txtService_charge"
        Me.txtService_charge.Size = New System.Drawing.Size(91, 29)
        Me.txtService_charge.TabIndex = 7
        '
        'btnClearImage
        '
        Me.btnClearImage.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnClearImage.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnClearImage.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnClearImage.ForeColor = System.Drawing.Color.White
        Me.btnClearImage.Location = New System.Drawing.Point(478, 313)
        Me.btnClearImage.Name = "btnClearImage"
        Me.btnClearImage.Size = New System.Drawing.Size(120, 40)
        Me.btnClearImage.TabIndex = 43
        Me.btnClearImage.Text = "Clear Image"
        Me.btnClearImage.UseVisualStyleBackColor = True
        '
        'txtMerchant_name
        '
        Me.txtMerchant_name.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtMerchant_name.Location = New System.Drawing.Point(174, 145)
        Me.txtMerchant_name.Name = "txtMerchant_name"
        Me.txtMerchant_name.Size = New System.Drawing.Size(200, 29)
        Me.txtMerchant_name.TabIndex = 3
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(45, 148)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(125, 21)
        Me.Label5.TabIndex = 45
        Me.Label5.Text = "Merchant Name:"
        '
        'formCompanyProfile
        '
        Me.AcceptButton = Me.btnSave
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 21.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.DarkGreen
        Me.ClientSize = New System.Drawing.Size(764, 427)
        Me.Controls.Add(Me.txtMerchant_name)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.btnClearImage)
        Me.Controls.Add(Me.txtService_charge)
        Me.Controls.Add(Me.pbxLogo)
        Me.Controls.Add(Me.btnBrowse)
        Me.Controls.Add(Me.Label15)
        Me.Controls.Add(Me.txtTerminal_Name)
        Me.Controls.Add(Me.txtBranch)
        Me.Controls.Add(Me.Label14)
        Me.Controls.Add(Me.Label13)
        Me.Controls.Add(Me.txtDelivery_charge)
        Me.Controls.Add(Me.Label12)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.Label17)
        Me.Controls.Add(Me.Label16)
        Me.Controls.Add(Me.rbtnOff)
        Me.Controls.Add(Me.rbtnOn)
        Me.Controls.Add(Me.Label11)
        Me.Controls.Add(Me.btnSave)
        Me.Controls.Add(Me.txtcontact)
        Me.Controls.Add(Me.Label8)
        Me.Controls.Add(Me.txtaddress)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.txttin_no)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.txtowner)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.txtname)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.CloseButton1)
        Me.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ForeColor = System.Drawing.Color.White
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.Name = "formCompanyProfile"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "CompanyProfile"
        CType(Me.CloseButton1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        CType(Me.pbxLogo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtService_charge, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents CloseButton1 As CommonControls.CloseButton
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents txtname As CommonControls.qTextBox
    Friend WithEvents txtowner As CommonControls.qTextBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents txttin_no As CommonControls.qTextBox
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents txtaddress As CommonControls.qTextBox
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents txtcontact As CommonControls.qTextBox
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents btnSave As CommonControls.qButton
    Friend WithEvents rbtnOff As System.Windows.Forms.RadioButton
    Friend WithEvents rbtnOn As System.Windows.Forms.RadioButton
    Friend WithEvents Label11 As System.Windows.Forms.Label
    Friend WithEvents Label16 As System.Windows.Forms.Label
    Friend WithEvents Label17 As System.Windows.Forms.Label
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents rbtnDelivery_is_php As System.Windows.Forms.RadioButton
    Friend WithEvents rbtnDelivery_is_percent As System.Windows.Forms.RadioButton
    Friend WithEvents Label12 As System.Windows.Forms.Label
    Friend WithEvents txtDelivery_charge As CommonControls.qTextBoxNumeric
    Friend WithEvents Label13 As System.Windows.Forms.Label
    Friend WithEvents Label14 As System.Windows.Forms.Label
    Friend WithEvents txtBranch As CommonControls.qTextBox
    Friend WithEvents txtTerminal_Name As CommonControls.qTextBox
    Friend WithEvents Label15 As System.Windows.Forms.Label
    Friend WithEvents btnBrowse As System.Windows.Forms.LinkLabel
    Friend WithEvents pbxLogo As System.Windows.Forms.PictureBox
    Friend WithEvents OpenFileDialog1 As System.Windows.Forms.OpenFileDialog
    Friend WithEvents txtService_charge As System.Windows.Forms.NumericUpDown
    Friend WithEvents btnClearImage As CommonControls.qButton
    Friend WithEvents txtMerchant_name As CommonControls.qTextBox
    Friend WithEvents Label5 As System.Windows.Forms.Label
End Class
