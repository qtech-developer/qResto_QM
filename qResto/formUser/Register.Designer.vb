<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Register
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Register))
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.txtfirstname = New CommonControls.qTextBox()
        Me.txtmiddlename = New CommonControls.qTextBox()
        Me.txtlastname = New CommonControls.qTextBox()
        Me.txtusername = New CommonControls.qTextBox()
        Me.txtpassword = New CommonControls.qTextBox()
        Me.txtrepassword = New CommonControls.qTextBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.btnSave = New CommonControls.qButton()
        Me.CloseButton1 = New CommonControls.CloseButton()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.rbtnOverrideNo = New System.Windows.Forms.RadioButton()
        Me.rbtnOverrideYes = New System.Windows.Forms.RadioButton()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.rbtnCashierNo = New System.Windows.Forms.RadioButton()
        Me.rbtnCashierYes = New System.Windows.Forms.RadioButton()
        Me.txtOverrideCode = New CommonControls.qTextBox()
        Me.Label10 = New System.Windows.Forms.Label()
        CType(Me.CloseButton1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        Me.Panel2.SuspendLayout()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Segoe UI", 24.0!)
        Me.Label1.Location = New System.Drawing.Point(-1, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(135, 45)
        Me.Label1.TabIndex = 1
        Me.Label1.Text = "Register"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(55, 81)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(82, 21)
        Me.Label2.TabIndex = 2
        Me.Label2.Text = "Firstname:"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(55, 116)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(100, 21)
        Me.Label3.TabIndex = 3
        Me.Label3.Text = "Middlename:"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(55, 150)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(80, 21)
        Me.Label4.TabIndex = 4
        Me.Label4.Text = "Lastname:"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(55, 186)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(84, 21)
        Me.Label5.TabIndex = 5
        Me.Label5.Text = "Username:"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(55, 222)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(79, 21)
        Me.Label6.TabIndex = 6
        Me.Label6.Text = "Password:"
        '
        'txtfirstname
        '
        Me.txtfirstname.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtfirstname.Location = New System.Drawing.Point(200, 78)
        Me.txtfirstname.Name = "txtfirstname"
        Me.txtfirstname.Size = New System.Drawing.Size(200, 29)
        Me.txtfirstname.TabIndex = 1
        '
        'txtmiddlename
        '
        Me.txtmiddlename.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtmiddlename.Location = New System.Drawing.Point(200, 113)
        Me.txtmiddlename.Name = "txtmiddlename"
        Me.txtmiddlename.Size = New System.Drawing.Size(200, 29)
        Me.txtmiddlename.TabIndex = 2
        '
        'txtlastname
        '
        Me.txtlastname.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtlastname.Location = New System.Drawing.Point(200, 147)
        Me.txtlastname.Name = "txtlastname"
        Me.txtlastname.Size = New System.Drawing.Size(200, 29)
        Me.txtlastname.TabIndex = 3
        '
        'txtusername
        '
        Me.txtusername.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtusername.Location = New System.Drawing.Point(200, 183)
        Me.txtusername.Name = "txtusername"
        Me.txtusername.Size = New System.Drawing.Size(200, 29)
        Me.txtusername.TabIndex = 4
        '
        'txtpassword
        '
        Me.txtpassword.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtpassword.Location = New System.Drawing.Point(200, 219)
        Me.txtpassword.Name = "txtpassword"
        Me.txtpassword.PasswordChar = Global.Microsoft.VisualBasic.ChrW(9679)
        Me.txtpassword.Size = New System.Drawing.Size(200, 29)
        Me.txtpassword.TabIndex = 5
        '
        'txtrepassword
        '
        Me.txtrepassword.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtrepassword.Location = New System.Drawing.Point(200, 254)
        Me.txtrepassword.Name = "txtrepassword"
        Me.txtrepassword.PasswordChar = Global.Microsoft.VisualBasic.ChrW(9679)
        Me.txtrepassword.Size = New System.Drawing.Size(200, 29)
        Me.txtrepassword.TabIndex = 6
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(55, 257)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(139, 21)
        Me.Label7.TabIndex = 12
        Me.Label7.Text = "Re-Type Password:"
        '
        'btnSave
        '
        Me.btnSave.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnSave.Enabled = False
        Me.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSave.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSave.ForeColor = System.Drawing.Color.White
        Me.btnSave.Location = New System.Drawing.Point(168, 412)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(100, 40)
        Me.btnSave.TabIndex = 14
        Me.btnSave.Text = "Register"
        Me.btnSave.UseVisualStyleBackColor = True
        '
        'CloseButton1
        '
        Me.CloseButton1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CloseButton1.BackgroundImage = CType(resources.GetObject("CloseButton1.BackgroundImage"), System.Drawing.Image)
        Me.CloseButton1.Cursor = System.Windows.Forms.Cursors.Hand
        Me.CloseButton1.Location = New System.Drawing.Point(399, 0)
        Me.CloseButton1.Name = "CloseButton1"
        Me.CloseButton1.Size = New System.Drawing.Size(50, 50)
        Me.CloseButton1.TabIndex = 0
        Me.CloseButton1.TabStop = False
        '
        'PictureBox1
        '
        Me.PictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.PictureBox1.Location = New System.Drawing.Point(403, 183)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(25, 25)
        Me.PictureBox1.TabIndex = 15
        Me.PictureBox1.TabStop = False
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(55, 291)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(114, 21)
        Me.Label8.TabIndex = 18
        Me.Label8.Text = "Allow Override"
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Location = New System.Drawing.Point(55, 365)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(65, 21)
        Me.Label9.TabIndex = 19
        Me.Label9.Text = "Cashier:"
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.rbtnOverrideNo)
        Me.Panel1.Controls.Add(Me.rbtnOverrideYes)
        Me.Panel1.Location = New System.Drawing.Point(200, 284)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(200, 35)
        Me.Panel1.TabIndex = 20
        '
        'rbtnOverrideNo
        '
        Me.rbtnOverrideNo.AutoSize = True
        Me.rbtnOverrideNo.Checked = True
        Me.rbtnOverrideNo.Location = New System.Drawing.Point(61, 5)
        Me.rbtnOverrideNo.Name = "rbtnOverrideNo"
        Me.rbtnOverrideNo.Size = New System.Drawing.Size(49, 25)
        Me.rbtnOverrideNo.TabIndex = 8
        Me.rbtnOverrideNo.TabStop = True
        Me.rbtnOverrideNo.Text = "No"
        Me.rbtnOverrideNo.UseVisualStyleBackColor = True
        '
        'rbtnOverrideYes
        '
        Me.rbtnOverrideYes.AutoSize = True
        Me.rbtnOverrideYes.Location = New System.Drawing.Point(3, 5)
        Me.rbtnOverrideYes.Name = "rbtnOverrideYes"
        Me.rbtnOverrideYes.Size = New System.Drawing.Size(51, 25)
        Me.rbtnOverrideYes.TabIndex = 7
        Me.rbtnOverrideYes.Text = "Yes"
        Me.rbtnOverrideYes.UseVisualStyleBackColor = True
        '
        'Panel2
        '
        Me.Panel2.Controls.Add(Me.rbtnCashierNo)
        Me.Panel2.Controls.Add(Me.rbtnCashierYes)
        Me.Panel2.Location = New System.Drawing.Point(200, 358)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(200, 35)
        Me.Panel2.TabIndex = 21
        '
        'rbtnCashierNo
        '
        Me.rbtnCashierNo.AutoSize = True
        Me.rbtnCashierNo.Checked = True
        Me.rbtnCashierNo.Location = New System.Drawing.Point(61, 5)
        Me.rbtnCashierNo.Name = "rbtnCashierNo"
        Me.rbtnCashierNo.Size = New System.Drawing.Size(49, 25)
        Me.rbtnCashierNo.TabIndex = 10
        Me.rbtnCashierNo.TabStop = True
        Me.rbtnCashierNo.Text = "No"
        Me.rbtnCashierNo.UseVisualStyleBackColor = True
        '
        'rbtnCashierYes
        '
        Me.rbtnCashierYes.AutoSize = True
        Me.rbtnCashierYes.Location = New System.Drawing.Point(3, 5)
        Me.rbtnCashierYes.Name = "rbtnCashierYes"
        Me.rbtnCashierYes.Size = New System.Drawing.Size(51, 25)
        Me.rbtnCashierYes.TabIndex = 9
        Me.rbtnCashierYes.Text = "Yes"
        Me.rbtnCashierYes.UseVisualStyleBackColor = True
        '
        'txtOverrideCode
        '
        Me.txtOverrideCode.Enabled = False
        Me.txtOverrideCode.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtOverrideCode.Location = New System.Drawing.Point(200, 325)
        Me.txtOverrideCode.Name = "txtOverrideCode"
        Me.txtOverrideCode.PasswordChar = Global.Microsoft.VisualBasic.ChrW(9679)
        Me.txtOverrideCode.Size = New System.Drawing.Size(200, 29)
        Me.txtOverrideCode.TabIndex = 22
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Location = New System.Drawing.Point(55, 328)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(114, 21)
        Me.Label10.TabIndex = 23
        Me.Label10.Text = "Override Code:"
        '
        'Register
        '
        Me.AcceptButton = Me.btnSave
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 21.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.DarkGreen
        Me.ClientSize = New System.Drawing.Size(449, 484)
        Me.Controls.Add(Me.txtOverrideCode)
        Me.Controls.Add(Me.Label10)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.Label9)
        Me.Controls.Add(Me.Label8)
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(Me.btnSave)
        Me.Controls.Add(Me.txtrepassword)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.txtpassword)
        Me.Controls.Add(Me.txtusername)
        Me.Controls.Add(Me.txtlastname)
        Me.Controls.Add(Me.txtmiddlename)
        Me.Controls.Add(Me.txtfirstname)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.CloseButton1)
        Me.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ForeColor = System.Drawing.Color.White
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.Name = "Register"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Register"
        CType(Me.CloseButton1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents CloseButton1 As CommonControls.CloseButton
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents txtfirstname As CommonControls.qTextBox
    Friend WithEvents txtmiddlename As CommonControls.qTextBox
    Friend WithEvents txtlastname As CommonControls.qTextBox
    Friend WithEvents txtusername As CommonControls.qTextBox
    Friend WithEvents txtpassword As CommonControls.qTextBox
    Friend WithEvents txtrepassword As CommonControls.qTextBox
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents btnSave As CommonControls.qButton
    Friend WithEvents PictureBox1 As System.Windows.Forms.PictureBox
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents rbtnOverrideNo As System.Windows.Forms.RadioButton
    Friend WithEvents rbtnOverrideYes As System.Windows.Forms.RadioButton
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents rbtnCashierNo As System.Windows.Forms.RadioButton
    Friend WithEvents rbtnCashierYes As System.Windows.Forms.RadioButton
    Friend WithEvents txtOverrideCode As CommonControls.qTextBox
    Friend WithEvents Label10 As System.Windows.Forms.Label
End Class
