<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormUser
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FormUser))
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.txtSearch = New CommonControls.qTextBox()
        Me.btnDelete = New CommonControls.qButton()
        Me.btnSave = New CommonControls.qButton()
        Me.txtlastname = New CommonControls.qTextBox()
        Me.txtmiddlename = New CommonControls.qTextBox()
        Me.txtfirstname = New CommonControls.qTextBox()
        Me.CloseButton1 = New CommonControls.CloseButton()
        Me.dgUser = New CommonControls.qDataGridView()
        Me.clmnID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.clmnName = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.clmnMiddlename = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.clmnLastname = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.clmnOverrideid = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.clmnOverride = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.clmnCashier = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.clmnCashierName = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.rbtnCashierNo = New System.Windows.Forms.RadioButton()
        Me.rbtnCashierYes = New System.Windows.Forms.RadioButton()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.rbtnOverrideNo = New System.Windows.Forms.RadioButton()
        Me.rbtnOverrideYes = New System.Windows.Forms.RadioButton()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.lblCodeHint = New System.Windows.Forms.Label()
        Me.txtOverrideCode = New CommonControls.qTextBoxNumeric()
        CType(Me.CloseButton1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgUser, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel2.SuspendLayout()
        Me.Panel1.SuspendLayout()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Segoe UI", 24.0!)
        Me.Label1.Location = New System.Drawing.Point(-1, -2)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(84, 45)
        Me.Label1.TabIndex = 1
        Me.Label1.Text = "User"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(138, 127)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(80, 21)
        Me.Label4.TabIndex = 13
        Me.Label4.Text = "Lastname:"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(138, 93)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(100, 21)
        Me.Label3.TabIndex = 12
        Me.Label3.Text = "Middlename:"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(138, 58)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(82, 21)
        Me.Label2.TabIndex = 11
        Me.Label2.Text = "Firstname:"
        '
        'txtSearch
        '
        Me.txtSearch.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSearch.Location = New System.Drawing.Point(7, 347)
        Me.txtSearch.Name = "txtSearch"
        Me.txtSearch.Size = New System.Drawing.Size(765, 29)
        Me.txtSearch.TabIndex = 22
        '
        'btnDelete
        '
        Me.btnDelete.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnDelete.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDelete.ForeColor = System.Drawing.Color.White
        Me.btnDelete.Location = New System.Drawing.Point(358, 301)
        Me.btnDelete.Name = "btnDelete"
        Me.btnDelete.Size = New System.Drawing.Size(100, 40)
        Me.btnDelete.TabIndex = 21
        Me.btnDelete.Text = "Delete"
        Me.btnDelete.UseVisualStyleBackColor = True
        '
        'btnSave
        '
        Me.btnSave.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSave.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSave.ForeColor = System.Drawing.Color.White
        Me.btnSave.Location = New System.Drawing.Point(252, 301)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(100, 40)
        Me.btnSave.TabIndex = 20
        Me.btnSave.Text = "Save"
        Me.btnSave.UseVisualStyleBackColor = True
        '
        'txtlastname
        '
        Me.txtlastname.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtlastname.Location = New System.Drawing.Point(258, 125)
        Me.txtlastname.Name = "txtlastname"
        Me.txtlastname.Size = New System.Drawing.Size(246, 29)
        Me.txtlastname.TabIndex = 17
        '
        'txtmiddlename
        '
        Me.txtmiddlename.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtmiddlename.Location = New System.Drawing.Point(258, 90)
        Me.txtmiddlename.Name = "txtmiddlename"
        Me.txtmiddlename.Size = New System.Drawing.Size(246, 29)
        Me.txtmiddlename.TabIndex = 16
        '
        'txtfirstname
        '
        Me.txtfirstname.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtfirstname.Location = New System.Drawing.Point(258, 55)
        Me.txtfirstname.Name = "txtfirstname"
        Me.txtfirstname.Size = New System.Drawing.Size(246, 29)
        Me.txtfirstname.TabIndex = 15
        '
        'CloseButton1
        '
        Me.CloseButton1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CloseButton1.BackgroundImage = CType(resources.GetObject("CloseButton1.BackgroundImage"), System.Drawing.Image)
        Me.CloseButton1.Cursor = System.Windows.Forms.Cursors.Hand
        Me.CloseButton1.Location = New System.Drawing.Point(736, -2)
        Me.CloseButton1.Name = "CloseButton1"
        Me.CloseButton1.Size = New System.Drawing.Size(50, 50)
        Me.CloseButton1.TabIndex = 0
        Me.CloseButton1.TabStop = False
        '
        'dgUser
        '
        Me.dgUser.AllowUserToAddRows = False
        Me.dgUser.AllowUserToDeleteRows = False
        Me.dgUser.AllowUserToResizeRows = False
        Me.dgUser.BackgroundColor = System.Drawing.Color.DarkGreen
        Me.dgUser.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgUser.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.clmnID, Me.clmnName, Me.clmnMiddlename, Me.clmnLastname, Me.clmnOverrideid, Me.clmnOverride, Me.clmnCashier, Me.clmnCashierName})
        Me.dgUser.Location = New System.Drawing.Point(0, 382)
        Me.dgUser.Name = "dgUser"
        Me.dgUser.RowHeadersVisible = False
        Me.dgUser.RowTemplate.DefaultCellStyle.ForeColor = System.Drawing.Color.Black
        Me.dgUser.Size = New System.Drawing.Size(786, 226)
        Me.dgUser.TabIndex = 24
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
        Me.clmnName.DataPropertyName = "firstname"
        Me.clmnName.HeaderText = "Firstname"
        Me.clmnName.Name = "clmnName"
        Me.clmnName.ReadOnly = True
        '
        'clmnMiddlename
        '
        Me.clmnMiddlename.DataPropertyName = "middlename"
        Me.clmnMiddlename.HeaderText = "Middlename"
        Me.clmnMiddlename.Name = "clmnMiddlename"
        Me.clmnMiddlename.ReadOnly = True
        Me.clmnMiddlename.Width = 200
        '
        'clmnLastname
        '
        Me.clmnLastname.DataPropertyName = "lastname"
        Me.clmnLastname.HeaderText = "Lastname"
        Me.clmnLastname.Name = "clmnLastname"
        Me.clmnLastname.ReadOnly = True
        Me.clmnLastname.Width = 200
        '
        'clmnOverrideid
        '
        Me.clmnOverrideid.DataPropertyName = "override_id"
        Me.clmnOverrideid.HeaderText = "override_id"
        Me.clmnOverrideid.Name = "clmnOverrideid"
        Me.clmnOverrideid.ReadOnly = True
        Me.clmnOverrideid.Visible = False
        '
        'clmnOverride
        '
        Me.clmnOverride.DataPropertyName = "override"
        Me.clmnOverride.HeaderText = "Override"
        Me.clmnOverride.Name = "clmnOverride"
        Me.clmnOverride.ReadOnly = True
        '
        'clmnCashier
        '
        Me.clmnCashier.DataPropertyName = "cashier"
        Me.clmnCashier.HeaderText = "Cashier_id"
        Me.clmnCashier.Name = "clmnCashier"
        Me.clmnCashier.ReadOnly = True
        Me.clmnCashier.Visible = False
        '
        'clmnCashierName
        '
        Me.clmnCashierName.DataPropertyName = "cashier_txt"
        Me.clmnCashierName.HeaderText = "Cashier"
        Me.clmnCashierName.Name = "clmnCashierName"
        Me.clmnCashierName.ReadOnly = True
        '
        'Panel2
        '
        Me.Panel2.Controls.Add(Me.rbtnCashierNo)
        Me.Panel2.Controls.Add(Me.rbtnCashierYes)
        Me.Panel2.Location = New System.Drawing.Point(258, 231)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(200, 35)
        Me.Panel2.TabIndex = 28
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
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.rbtnOverrideNo)
        Me.Panel1.Controls.Add(Me.rbtnOverrideYes)
        Me.Panel1.Location = New System.Drawing.Point(258, 160)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(200, 35)
        Me.Panel1.TabIndex = 27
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
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Location = New System.Drawing.Point(138, 238)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(65, 21)
        Me.Label9.TabIndex = 26
        Me.Label9.Text = "Cashier:"
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(138, 170)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(114, 21)
        Me.Label8.TabIndex = 25
        Me.Label8.Text = "Allow Override"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(138, 203)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(114, 21)
        Me.Label5.TabIndex = 29
        Me.Label5.Text = "Override Code:"
        '
        'lblCodeHint
        '
        Me.lblCodeHint.AutoSize = True
        Me.lblCodeHint.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCodeHint.Location = New System.Drawing.Point(510, 204)
        Me.lblCodeHint.Name = "lblCodeHint"
        Me.lblCodeHint.Size = New System.Drawing.Size(218, 19)
        Me.lblCodeHint.TabIndex = 31
        Me.lblCodeHint.Text = "Leave blank to keep current code!"
        '
        'txtOverrideCode
        '
        Me.txtOverrideCode.Enabled = False
        Me.txtOverrideCode.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtOverrideCode.Location = New System.Drawing.Point(258, 198)
        Me.txtOverrideCode.MaxLength = 6
        Me.txtOverrideCode.Name = "txtOverrideCode"
        Me.txtOverrideCode.PasswordChar = Global.Microsoft.VisualBasic.ChrW(9679)
        Me.txtOverrideCode.Size = New System.Drawing.Size(246, 29)
        Me.txtOverrideCode.TabIndex = 32
        '
        'FormUser
        '
        Me.AcceptButton = Me.btnSave
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 21.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.DarkGreen
        Me.ClientSize = New System.Drawing.Size(784, 608)
        Me.Controls.Add(Me.txtOverrideCode)
        Me.Controls.Add(Me.lblCodeHint)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.Label9)
        Me.Controls.Add(Me.Label8)
        Me.Controls.Add(Me.dgUser)
        Me.Controls.Add(Me.txtSearch)
        Me.Controls.Add(Me.btnDelete)
        Me.Controls.Add(Me.btnSave)
        Me.Controls.Add(Me.txtlastname)
        Me.Controls.Add(Me.txtmiddlename)
        Me.Controls.Add(Me.txtfirstname)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.CloseButton1)
        Me.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ForeColor = System.Drawing.Color.White
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.Name = "FormUser"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "User"
        CType(Me.CloseButton1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgUser, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents CloseButton1 As CommonControls.CloseButton
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents txtlastname As CommonControls.qTextBox
    Friend WithEvents txtmiddlename As CommonControls.qTextBox
    Friend WithEvents txtfirstname As CommonControls.qTextBox
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents btnSave As CommonControls.qButton
    Friend WithEvents btnDelete As CommonControls.qButton
    Friend WithEvents txtSearch As CommonControls.qTextBox
    Friend WithEvents dgUser As CommonControls.qDataGridView
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents rbtnCashierNo As System.Windows.Forms.RadioButton
    Friend WithEvents rbtnCashierYes As System.Windows.Forms.RadioButton
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents rbtnOverrideNo As System.Windows.Forms.RadioButton
    Friend WithEvents rbtnOverrideYes As System.Windows.Forms.RadioButton
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents lblCodeHint As System.Windows.Forms.Label
    Friend WithEvents clmnID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents clmnName As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents clmnMiddlename As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents clmnLastname As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents clmnOverrideid As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents clmnOverride As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents clmnCashier As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents clmnCashierName As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents txtOverrideCode As CommonControls.qTextBoxNumeric
End Class
