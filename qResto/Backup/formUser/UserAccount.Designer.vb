<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class UserAccount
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(UserAccount))
        Me.CloseButton1 = New CommonControls.CloseButton
        Me.Label1 = New System.Windows.Forms.Label
        Me.Label2 = New System.Windows.Forms.Label
        Me.Label3 = New System.Windows.Forms.Label
        Me.Label4 = New System.Windows.Forms.Label
        Me.txtFirstname = New CommonControls.qTextBox
        Me.txtMiddlename = New CommonControls.qTextBox
        Me.txtLastname = New CommonControls.qTextBox
        Me.btnUserSave = New CommonControls.qButton
        Me.Label5 = New System.Windows.Forms.Label
        Me.Label6 = New System.Windows.Forms.Label
        Me.Label7 = New System.Windows.Forms.Label
        Me.Label8 = New System.Windows.Forms.Label
        Me.txtOldPassword = New CommonControls.qTextBox
        Me.txtNewPassword = New CommonControls.qTextBox
        Me.txtConfirmPassword = New CommonControls.qTextBox
        Me.btnPasswordSave = New CommonControls.qButton
        Me.PictureBox1 = New System.Windows.Forms.PictureBox
        Me.chkboxOverride = New System.Windows.Forms.CheckBox
        Me.chkBoxCashierYes = New System.Windows.Forms.CheckBox
        CType(Me.CloseButton1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'CloseButton1
        '
        Me.CloseButton1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CloseButton1.BackgroundImage = CType(resources.GetObject("CloseButton1.BackgroundImage"), System.Drawing.Image)
        Me.CloseButton1.Cursor = System.Windows.Forms.Cursors.Hand
        Me.CloseButton1.Location = New System.Drawing.Point(571, -2)
        Me.CloseButton1.Name = "CloseButton1"
        Me.CloseButton1.Size = New System.Drawing.Size(50, 50)
        Me.CloseButton1.TabIndex = 0
        Me.CloseButton1.TabStop = False
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Segoe UI", 24.0!)
        Me.Label1.Location = New System.Drawing.Point(-2, -2)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(210, 45)
        Me.Label1.TabIndex = 1
        Me.Label1.Text = "User Account"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(41, 61)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(82, 21)
        Me.Label2.TabIndex = 2
        Me.Label2.Text = "Firstname:"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(41, 94)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(100, 21)
        Me.Label3.TabIndex = 3
        Me.Label3.Text = "Middlename:"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(41, 129)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(80, 21)
        Me.Label4.TabIndex = 4
        Me.Label4.Text = "Lastname:"
        '
        'txtFirstname
        '
        Me.txtFirstname.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtFirstname.Location = New System.Drawing.Point(188, 53)
        Me.txtFirstname.Name = "txtFirstname"
        Me.txtFirstname.Size = New System.Drawing.Size(372, 29)
        Me.txtFirstname.TabIndex = 5
        '
        'txtMiddlename
        '
        Me.txtMiddlename.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtMiddlename.Location = New System.Drawing.Point(188, 88)
        Me.txtMiddlename.Name = "txtMiddlename"
        Me.txtMiddlename.Size = New System.Drawing.Size(372, 29)
        Me.txtMiddlename.TabIndex = 6
        '
        'txtLastname
        '
        Me.txtLastname.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtLastname.Location = New System.Drawing.Point(188, 123)
        Me.txtLastname.Name = "txtLastname"
        Me.txtLastname.Size = New System.Drawing.Size(372, 29)
        Me.txtLastname.TabIndex = 7
        '
        'btnUserSave
        '
        Me.btnUserSave.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnUserSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnUserSave.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnUserSave.ForeColor = System.Drawing.Color.White
        Me.btnUserSave.Location = New System.Drawing.Point(188, 187)
        Me.btnUserSave.Name = "btnUserSave"
        Me.btnUserSave.Size = New System.Drawing.Size(100, 40)
        Me.btnUserSave.TabIndex = 9
        Me.btnUserSave.Text = "Save"
        Me.btnUserSave.UseVisualStyleBackColor = True
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Segoe UI", 24.0!)
        Me.Label5.Location = New System.Drawing.Point(-2, 227)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(271, 45)
        Me.Label5.TabIndex = 9
        Me.Label5.Text = "Change Password"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(41, 370)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(141, 21)
        Me.Label6.TabIndex = 12
        Me.Label6.Text = "Confirm Password:"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(41, 335)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(116, 21)
        Me.Label7.TabIndex = 11
        Me.Label7.Text = "New Password:"
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(41, 300)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(109, 21)
        Me.Label8.TabIndex = 10
        Me.Label8.Text = "Old password:"
        '
        'txtOldPassword
        '
        Me.txtOldPassword.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtOldPassword.Location = New System.Drawing.Point(188, 297)
        Me.txtOldPassword.Name = "txtOldPassword"
        Me.txtOldPassword.Size = New System.Drawing.Size(372, 29)
        Me.txtOldPassword.TabIndex = 13
        Me.txtOldPassword.UseSystemPasswordChar = True
        '
        'txtNewPassword
        '
        Me.txtNewPassword.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtNewPassword.Location = New System.Drawing.Point(188, 332)
        Me.txtNewPassword.Name = "txtNewPassword"
        Me.txtNewPassword.Size = New System.Drawing.Size(372, 29)
        Me.txtNewPassword.TabIndex = 14
        Me.txtNewPassword.UseSystemPasswordChar = True
        '
        'txtConfirmPassword
        '
        Me.txtConfirmPassword.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtConfirmPassword.Location = New System.Drawing.Point(188, 367)
        Me.txtConfirmPassword.Name = "txtConfirmPassword"
        Me.txtConfirmPassword.Size = New System.Drawing.Size(372, 29)
        Me.txtConfirmPassword.TabIndex = 15
        Me.txtConfirmPassword.UseSystemPasswordChar = True
        '
        'btnPasswordSave
        '
        Me.btnPasswordSave.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnPasswordSave.Enabled = False
        Me.btnPasswordSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnPasswordSave.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnPasswordSave.ForeColor = System.Drawing.Color.White
        Me.btnPasswordSave.Location = New System.Drawing.Point(188, 405)
        Me.btnPasswordSave.Name = "btnPasswordSave"
        Me.btnPasswordSave.Size = New System.Drawing.Size(100, 40)
        Me.btnPasswordSave.TabIndex = 16
        Me.btnPasswordSave.Text = "Save"
        Me.btnPasswordSave.UseVisualStyleBackColor = True
        '
        'PictureBox1
        '
        Me.PictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.PictureBox1.Location = New System.Drawing.Point(566, 300)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(25, 25)
        Me.PictureBox1.TabIndex = 17
        Me.PictureBox1.TabStop = False
        '
        'chkboxOverride
        '
        Me.chkboxOverride.AutoSize = True
        Me.chkboxOverride.Enabled = False
        Me.chkboxOverride.Location = New System.Drawing.Point(188, 158)
        Me.chkboxOverride.Name = "chkboxOverride"
        Me.chkboxOverride.Size = New System.Drawing.Size(90, 25)
        Me.chkboxOverride.TabIndex = 18
        Me.chkboxOverride.Text = "Override"
        Me.chkboxOverride.UseVisualStyleBackColor = True
        '
        'chkBoxCashierYes
        '
        Me.chkBoxCashierYes.AutoSize = True
        Me.chkBoxCashierYes.Enabled = False
        Me.chkBoxCashierYes.Location = New System.Drawing.Point(284, 158)
        Me.chkBoxCashierYes.Name = "chkBoxCashierYes"
        Me.chkBoxCashierYes.Size = New System.Drawing.Size(81, 25)
        Me.chkBoxCashierYes.TabIndex = 19
        Me.chkBoxCashierYes.Text = "Cashier"
        Me.chkBoxCashierYes.UseVisualStyleBackColor = True
        '
        'UserAccount
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 21.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.DarkGreen
        Me.ClientSize = New System.Drawing.Size(620, 462)
        Me.Controls.Add(Me.chkBoxCashierYes)
        Me.Controls.Add(Me.chkboxOverride)
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(Me.btnPasswordSave)
        Me.Controls.Add(Me.txtConfirmPassword)
        Me.Controls.Add(Me.txtNewPassword)
        Me.Controls.Add(Me.txtOldPassword)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.Label8)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.btnUserSave)
        Me.Controls.Add(Me.txtLastname)
        Me.Controls.Add(Me.txtMiddlename)
        Me.Controls.Add(Me.txtFirstname)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.CloseButton1)
        Me.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ForeColor = System.Drawing.Color.White
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.Name = "UserAccount"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        CType(Me.CloseButton1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents CloseButton1 As CommonControls.CloseButton
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents txtFirstname As CommonControls.qTextBox
    Friend WithEvents txtMiddlename As CommonControls.qTextBox
    Friend WithEvents txtLastname As CommonControls.qTextBox
    Friend WithEvents btnUserSave As CommonControls.qButton
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents txtOldPassword As CommonControls.qTextBox
    Friend WithEvents txtNewPassword As CommonControls.qTextBox
    Friend WithEvents txtConfirmPassword As CommonControls.qTextBox
    Friend WithEvents btnPasswordSave As CommonControls.qButton
    Friend WithEvents PictureBox1 As System.Windows.Forms.PictureBox
    Friend WithEvents chkboxOverride As System.Windows.Forms.CheckBox
    Friend WithEvents chkBoxCashierYes As System.Windows.Forms.CheckBox
End Class
