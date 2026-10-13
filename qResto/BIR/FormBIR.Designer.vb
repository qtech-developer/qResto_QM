<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormBIR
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FormBIR))
        Me.CloseButton1 = New CommonControls.CloseButton()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.rbtnYes = New System.Windows.Forms.RadioButton()
        Me.rbtnNo = New System.Windows.Forms.RadioButton()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.ddlOR_Prefix = New System.Windows.Forms.ComboBox()
        Me.btnSave = New CommonControls.qButton()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.txtAccreditation_no = New CommonControls.qTextBox()
        Me.txtacc_date_issued = New CommonControls.qTextBox()
        Me.txtacc_valid_until = New CommonControls.qTextBox()
        Me.txtptu_no = New CommonControls.qTextBox()
        Me.txtptu_valid_until = New CommonControls.qTextBox()
        Me.txtptu_date_issued = New CommonControls.qTextBox()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.txtReleased_date = New CommonControls.qTextBox()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.txtRelease_no = New CommonControls.qTextBox()
        Me.txtSN = New CommonControls.qTextBox()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.txtMin = New CommonControls.qTextBox()
        Me.Label13 = New System.Windows.Forms.Label()
        CType(Me.CloseButton1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox1.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.SuspendLayout()
        '
        'CloseButton1
        '
        Me.CloseButton1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CloseButton1.BackgroundImage = CType(resources.GetObject("CloseButton1.BackgroundImage"), System.Drawing.Image)
        Me.CloseButton1.Cursor = System.Windows.Forms.Cursors.Hand
        Me.CloseButton1.Location = New System.Drawing.Point(729, 0)
        Me.CloseButton1.Name = "CloseButton1"
        Me.CloseButton1.Size = New System.Drawing.Size(50, 50)
        Me.CloseButton1.TabIndex = 0
        Me.CloseButton1.TabStop = False
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Segoe UI", 24.0!)
        Me.Label1.Location = New System.Drawing.Point(2, 2)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(66, 45)
        Me.Label1.TabIndex = 1
        Me.Label1.Text = "BIR"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(47, 77)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(100, 21)
        Me.Label2.TabIndex = 2
        Me.Label2.Text = "VAT Register:"
        '
        'rbtnYes
        '
        Me.rbtnYes.AutoSize = True
        Me.rbtnYes.Checked = True
        Me.rbtnYes.Location = New System.Drawing.Point(167, 75)
        Me.rbtnYes.Name = "rbtnYes"
        Me.rbtnYes.Size = New System.Drawing.Size(51, 25)
        Me.rbtnYes.TabIndex = 1
        Me.rbtnYes.TabStop = True
        Me.rbtnYes.Text = "Yes"
        Me.rbtnYes.UseVisualStyleBackColor = True
        '
        'rbtnNo
        '
        Me.rbtnNo.AutoSize = True
        Me.rbtnNo.Location = New System.Drawing.Point(225, 75)
        Me.rbtnNo.Name = "rbtnNo"
        Me.rbtnNo.Size = New System.Drawing.Size(49, 25)
        Me.rbtnNo.TabIndex = 2
        Me.rbtnNo.Text = "No"
        Me.rbtnNo.UseVisualStyleBackColor = True
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(49, 109)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(128, 21)
        Me.Label3.TabIndex = 5
        Me.Label3.Text = "Document Prefix:"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(8, 70)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(93, 21)
        Me.Label4.TabIndex = 6
        Me.Label4.Text = "Date Issued:"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(8, 101)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(84, 21)
        Me.Label5.TabIndex = 7
        Me.Label5.Text = "Valid Until:"
        '
        'ddlOR_Prefix
        '
        Me.ddlOR_Prefix.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ddlOR_Prefix.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ddlOR_Prefix.FormattingEnabled = True
        Me.ddlOR_Prefix.Items.AddRange(New Object() {"O - Official Receipt", "R - Charge Invoice", "S - Cash Invoice", "T - Transaction #"})
        Me.ddlOR_Prefix.Location = New System.Drawing.Point(178, 106)
        Me.ddlOR_Prefix.Name = "ddlOR_Prefix"
        Me.ddlOR_Prefix.Size = New System.Drawing.Size(200, 29)
        Me.ddlOR_Prefix.TabIndex = 3
        '
        'btnSave
        '
        Me.btnSave.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSave.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSave.ForeColor = System.Drawing.Color.White
        Me.btnSave.Location = New System.Drawing.Point(349, 389)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(100, 40)
        Me.btnSave.TabIndex = 14
        Me.btnSave.Text = "Save"
        Me.btnSave.UseVisualStyleBackColor = True
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(8, 36)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(129, 21)
        Me.Label6.TabIndex = 17
        Me.Label6.Text = "Accreditation No:"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(6, 31)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(66, 21)
        Me.Label7.TabIndex = 20
        Me.Label7.Text = "PTU No:"
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(6, 101)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(84, 21)
        Me.Label8.TabIndex = 19
        Me.Label8.Text = "Valid Until:"
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Location = New System.Drawing.Point(6, 66)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(93, 21)
        Me.Label9.TabIndex = 18
        Me.Label9.Text = "Date Issued:"
        '
        'txtAccreditation_no
        '
        Me.txtAccreditation_no.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtAccreditation_no.Location = New System.Drawing.Point(151, 28)
        Me.txtAccreditation_no.Name = "txtAccreditation_no"
        Me.txtAccreditation_no.Size = New System.Drawing.Size(200, 29)
        Me.txtAccreditation_no.TabIndex = 8
        '
        'txtacc_date_issued
        '
        Me.txtacc_date_issued.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtacc_date_issued.Location = New System.Drawing.Point(151, 63)
        Me.txtacc_date_issued.Name = "txtacc_date_issued"
        Me.txtacc_date_issued.Size = New System.Drawing.Size(200, 29)
        Me.txtacc_date_issued.TabIndex = 9
        '
        'txtacc_valid_until
        '
        Me.txtacc_valid_until.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtacc_valid_until.Location = New System.Drawing.Point(151, 98)
        Me.txtacc_valid_until.Name = "txtacc_valid_until"
        Me.txtacc_valid_until.Size = New System.Drawing.Size(200, 29)
        Me.txtacc_valid_until.TabIndex = 10
        '
        'txtptu_no
        '
        Me.txtptu_no.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtptu_no.Location = New System.Drawing.Point(123, 28)
        Me.txtptu_no.Name = "txtptu_no"
        Me.txtptu_no.Size = New System.Drawing.Size(200, 29)
        Me.txtptu_no.TabIndex = 11
        '
        'txtptu_valid_until
        '
        Me.txtptu_valid_until.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtptu_valid_until.Location = New System.Drawing.Point(123, 98)
        Me.txtptu_valid_until.Name = "txtptu_valid_until"
        Me.txtptu_valid_until.Size = New System.Drawing.Size(200, 29)
        Me.txtptu_valid_until.TabIndex = 13
        '
        'txtptu_date_issued
        '
        Me.txtptu_date_issued.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtptu_date_issued.Location = New System.Drawing.Point(123, 63)
        Me.txtptu_date_issued.Name = "txtptu_date_issued"
        Me.txtptu_date_issued.Size = New System.Drawing.Size(200, 29)
        Me.txtptu_date_issued.TabIndex = 12
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Location = New System.Drawing.Point(53, 185)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(111, 21)
        Me.Label10.TabIndex = 21
        Me.Label10.Text = "Released Date:"
        '
        'txtReleased_date
        '
        Me.txtReleased_date.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtReleased_date.Location = New System.Drawing.Point(178, 182)
        Me.txtReleased_date.Name = "txtReleased_date"
        Me.txtReleased_date.Size = New System.Drawing.Size(200, 29)
        Me.txtReleased_date.TabIndex = 5
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.Label6)
        Me.GroupBox1.Controls.Add(Me.Label4)
        Me.GroupBox1.Controls.Add(Me.Label5)
        Me.GroupBox1.Controls.Add(Me.txtAccreditation_no)
        Me.GroupBox1.Controls.Add(Me.txtacc_date_issued)
        Me.GroupBox1.Controls.Add(Me.txtacc_valid_until)
        Me.GroupBox1.ForeColor = System.Drawing.Color.White
        Me.GroupBox1.Location = New System.Drawing.Point(51, 222)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(370, 141)
        Me.GroupBox1.TabIndex = 23
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Accreditation Information"
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.Label7)
        Me.GroupBox2.Controls.Add(Me.Label9)
        Me.GroupBox2.Controls.Add(Me.Label8)
        Me.GroupBox2.Controls.Add(Me.txtptu_no)
        Me.GroupBox2.Controls.Add(Me.txtptu_date_issued)
        Me.GroupBox2.Controls.Add(Me.txtptu_valid_until)
        Me.GroupBox2.ForeColor = System.Drawing.Color.White
        Me.GroupBox2.Location = New System.Drawing.Point(427, 222)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(339, 141)
        Me.GroupBox2.TabIndex = 24
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Permit To Use Information"
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Location = New System.Drawing.Point(49, 147)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(91, 21)
        Me.Label11.TabIndex = 25
        Me.Label11.Text = "Release No:"
        '
        'txtRelease_no
        '
        Me.txtRelease_no.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtRelease_no.Location = New System.Drawing.Point(178, 144)
        Me.txtRelease_no.Name = "txtRelease_no"
        Me.txtRelease_no.Size = New System.Drawing.Size(200, 29)
        Me.txtRelease_no.TabIndex = 4
        '
        'txtSN
        '
        Me.txtSN.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSN.Location = New System.Drawing.Point(550, 147)
        Me.txtSN.Name = "txtSN"
        Me.txtSN.Size = New System.Drawing.Size(200, 29)
        Me.txtSN.TabIndex = 6
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Location = New System.Drawing.Point(433, 150)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(31, 21)
        Me.Label12.TabIndex = 29
        Me.Label12.Text = "SN"
        '
        'txtMin
        '
        Me.txtMin.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtMin.Location = New System.Drawing.Point(550, 185)
        Me.txtMin.Name = "txtMin"
        Me.txtMin.Size = New System.Drawing.Size(200, 29)
        Me.txtMin.TabIndex = 7
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Location = New System.Drawing.Point(433, 188)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(43, 21)
        Me.Label13.TabIndex = 28
        Me.Label13.Text = "MIN:"
        '
        'FormBIR
        '
        Me.AcceptButton = Me.btnSave
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 21.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.DarkGreen
        Me.ClientSize = New System.Drawing.Size(778, 437)
        Me.Controls.Add(Me.txtSN)
        Me.Controls.Add(Me.Label12)
        Me.Controls.Add(Me.txtMin)
        Me.Controls.Add(Me.Label13)
        Me.Controls.Add(Me.txtRelease_no)
        Me.Controls.Add(Me.Label11)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.txtReleased_date)
        Me.Controls.Add(Me.Label10)
        Me.Controls.Add(Me.btnSave)
        Me.Controls.Add(Me.ddlOR_Prefix)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.rbtnNo)
        Me.Controls.Add(Me.rbtnYes)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.CloseButton1)
        Me.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ForeColor = System.Drawing.Color.White
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.Name = "FormBIR"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "FormBIR"
        CType(Me.CloseButton1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents CloseButton1 As CommonControls.CloseButton
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents rbtnYes As System.Windows.Forms.RadioButton
    Friend WithEvents rbtnNo As System.Windows.Forms.RadioButton
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents ddlOR_Prefix As System.Windows.Forms.ComboBox
    Friend WithEvents btnSave As CommonControls.qButton
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents txtAccreditation_no As CommonControls.qTextBox
    Friend WithEvents txtacc_date_issued As CommonControls.qTextBox
    Friend WithEvents txtacc_valid_until As CommonControls.qTextBox
    Friend WithEvents txtptu_no As CommonControls.qTextBox
    Friend WithEvents txtptu_valid_until As CommonControls.qTextBox
    Friend WithEvents txtptu_date_issued As CommonControls.qTextBox
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents txtReleased_date As CommonControls.qTextBox
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents Label11 As System.Windows.Forms.Label
    Friend WithEvents txtRelease_no As CommonControls.qTextBox
    Friend WithEvents txtSN As CommonControls.qTextBox
    Friend WithEvents Label12 As System.Windows.Forms.Label
    Friend WithEvents txtMin As CommonControls.qTextBox
    Friend WithEvents Label13 As System.Windows.Forms.Label
End Class
