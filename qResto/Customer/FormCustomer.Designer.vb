<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormCustomer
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FormCustomer))
        Me.Label1 = New System.Windows.Forms.Label
        Me.CloseButton1 = New CommonControls.CloseButton
        Me.Label2 = New System.Windows.Forms.Label
        Me.Label3 = New System.Windows.Forms.Label
        Me.Label4 = New System.Windows.Forms.Label
        Me.Label5 = New System.Windows.Forms.Label
        Me.Label6 = New System.Windows.Forms.Label
        Me.Label7 = New System.Windows.Forms.Label
        Me.Label8 = New System.Windows.Forms.Label
        Me.Label9 = New System.Windows.Forms.Label
        Me.rbtnCompany = New System.Windows.Forms.RadioButton
        Me.rbtnSeniorCitizen = New System.Windows.Forms.RadioButton
        Me.rbtnPWD = New System.Windows.Forms.RadioButton
        Me.txtName = New CommonControls.qTextBox
        Me.txtAddress = New CommonControls.qTextBox
        Me.txtsc_pwd_id = New CommonControls.qTextBox
        Me.txtTin_id = New CommonControls.qTextBox
        Me.txtBusiness_style = New CommonControls.qTextBox
        Me.Panel1 = New System.Windows.Forms.Panel
        Me.Panel2 = New System.Windows.Forms.Panel
        Me.rbtnZeroNo = New System.Windows.Forms.RadioButton
        Me.rbtnZeroYes = New System.Windows.Forms.RadioButton
        Me.txtZero_rated_id = New CommonControls.qTextBox
        Me.btnSave = New CommonControls.qButton
        Me.btnDelete = New CommonControls.qButton
        Me.txtSearch = New CommonControls.qTextBox
        Me.dgCustomer = New CommonControls.qDataGridView
        Me.clmnID = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.clmnType = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.clmnName = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.clmnAddress = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.clmnOscaPWDID = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.clmnTINID = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.clmnBusinessStyle = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.clmnZeroRated = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.clmnZeroRatedID = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.clmnISZeroRated = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.clmntype_id = New System.Windows.Forms.DataGridViewTextBoxColumn
        CType(Me.CloseButton1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        Me.Panel2.SuspendLayout()
        CType(Me.dgCustomer, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Segoe UI", 24.0!)
        Me.Label1.Location = New System.Drawing.Point(12, 9)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(158, 45)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Customer"
        '
        'CloseButton1
        '
        Me.CloseButton1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CloseButton1.BackgroundImage = CType(resources.GetObject("CloseButton1.BackgroundImage"), System.Drawing.Image)
        Me.CloseButton1.Cursor = System.Windows.Forms.Cursors.Hand
        Me.CloseButton1.Location = New System.Drawing.Point(755, 0)
        Me.CloseButton1.Name = "CloseButton1"
        Me.CloseButton1.Size = New System.Drawing.Size(50, 50)
        Me.CloseButton1.TabIndex = 1
        Me.CloseButton1.TabStop = False
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(40, 129)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(55, 21)
        Me.Label2.TabIndex = 2
        Me.Label2.Text = "Name:"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(40, 167)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(69, 21)
        Me.Label3.TabIndex = 3
        Me.Label3.Text = "Address:"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(40, 204)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(114, 21)
        Me.Label4.TabIndex = 4
        Me.Label4.Text = "OSCA/PWD ID:"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(40, 238)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(56, 21)
        Me.Label5.TabIndex = 5
        Me.Label5.Text = "TIN ID:"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(368, 129)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(111, 21)
        Me.Label6.TabIndex = 6
        Me.Label6.Text = "Business Style:"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(368, 165)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(89, 21)
        Me.Label7.TabIndex = 7
        Me.Label7.Text = "Zero Rated:"
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(368, 198)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(108, 21)
        Me.Label8.TabIndex = 8
        Me.Label8.Text = "Zero Rated ID:"
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Location = New System.Drawing.Point(40, 80)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(46, 21)
        Me.Label9.TabIndex = 9
        Me.Label9.Text = "Type:"
        '
        'rbtnCompany
        '
        Me.rbtnCompany.AutoSize = True
        Me.rbtnCompany.Checked = True
        Me.rbtnCompany.Location = New System.Drawing.Point(10, 7)
        Me.rbtnCompany.Name = "rbtnCompany"
        Me.rbtnCompany.Size = New System.Drawing.Size(95, 25)
        Me.rbtnCompany.TabIndex = 10
        Me.rbtnCompany.TabStop = True
        Me.rbtnCompany.Text = "Company"
        Me.rbtnCompany.UseVisualStyleBackColor = True
        '
        'rbtnSeniorCitizen
        '
        Me.rbtnSeniorCitizen.AutoSize = True
        Me.rbtnSeniorCitizen.Location = New System.Drawing.Point(111, 7)
        Me.rbtnSeniorCitizen.Name = "rbtnSeniorCitizen"
        Me.rbtnSeniorCitizen.Size = New System.Drawing.Size(124, 25)
        Me.rbtnSeniorCitizen.TabIndex = 11
        Me.rbtnSeniorCitizen.Text = "Senior Citizen"
        Me.rbtnSeniorCitizen.UseVisualStyleBackColor = True
        '
        'rbtnPWD
        '
        Me.rbtnPWD.AutoSize = True
        Me.rbtnPWD.Location = New System.Drawing.Point(238, 9)
        Me.rbtnPWD.Name = "rbtnPWD"
        Me.rbtnPWD.Size = New System.Drawing.Size(63, 25)
        Me.rbtnPWD.TabIndex = 12
        Me.rbtnPWD.Text = "PWD"
        Me.rbtnPWD.UseVisualStyleBackColor = True
        '
        'txtName
        '
        Me.txtName.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtName.Location = New System.Drawing.Point(162, 126)
        Me.txtName.Name = "txtName"
        Me.txtName.Size = New System.Drawing.Size(200, 29)
        Me.txtName.TabIndex = 13
        '
        'txtAddress
        '
        Me.txtAddress.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtAddress.Location = New System.Drawing.Point(162, 161)
        Me.txtAddress.Name = "txtAddress"
        Me.txtAddress.Size = New System.Drawing.Size(200, 29)
        Me.txtAddress.TabIndex = 14
        '
        'txtsc_pwd_id
        '
        Me.txtsc_pwd_id.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtsc_pwd_id.Location = New System.Drawing.Point(162, 196)
        Me.txtsc_pwd_id.Name = "txtsc_pwd_id"
        Me.txtsc_pwd_id.Size = New System.Drawing.Size(200, 29)
        Me.txtsc_pwd_id.TabIndex = 15
        '
        'txtTin_id
        '
        Me.txtTin_id.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtTin_id.Location = New System.Drawing.Point(162, 231)
        Me.txtTin_id.Name = "txtTin_id"
        Me.txtTin_id.Size = New System.Drawing.Size(200, 29)
        Me.txtTin_id.TabIndex = 16
        '
        'txtBusiness_style
        '
        Me.txtBusiness_style.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtBusiness_style.Location = New System.Drawing.Point(485, 126)
        Me.txtBusiness_style.Name = "txtBusiness_style"
        Me.txtBusiness_style.Size = New System.Drawing.Size(200, 29)
        Me.txtBusiness_style.TabIndex = 17
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.rbtnPWD)
        Me.Panel1.Controls.Add(Me.rbtnSeniorCitizen)
        Me.Panel1.Controls.Add(Me.rbtnCompany)
        Me.Panel1.Location = New System.Drawing.Point(109, 71)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(318, 42)
        Me.Panel1.TabIndex = 18
        '
        'Panel2
        '
        Me.Panel2.Controls.Add(Me.rbtnZeroNo)
        Me.Panel2.Controls.Add(Me.rbtnZeroYes)
        Me.Panel2.Location = New System.Drawing.Point(484, 161)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(204, 29)
        Me.Panel2.TabIndex = 19
        '
        'rbtnZeroNo
        '
        Me.rbtnZeroNo.AutoSize = True
        Me.rbtnZeroNo.Checked = True
        Me.rbtnZeroNo.Location = New System.Drawing.Point(76, 3)
        Me.rbtnZeroNo.Name = "rbtnZeroNo"
        Me.rbtnZeroNo.Size = New System.Drawing.Size(49, 25)
        Me.rbtnZeroNo.TabIndex = 1
        Me.rbtnZeroNo.TabStop = True
        Me.rbtnZeroNo.Text = "No"
        Me.rbtnZeroNo.UseVisualStyleBackColor = True
        '
        'rbtnZeroYes
        '
        Me.rbtnZeroYes.AutoSize = True
        Me.rbtnZeroYes.Location = New System.Drawing.Point(5, 3)
        Me.rbtnZeroYes.Name = "rbtnZeroYes"
        Me.rbtnZeroYes.Size = New System.Drawing.Size(52, 25)
        Me.rbtnZeroYes.TabIndex = 0
        Me.rbtnZeroYes.Text = "Yes"
        Me.rbtnZeroYes.UseVisualStyleBackColor = True
        '
        'txtZero_rated_id
        '
        Me.txtZero_rated_id.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtZero_rated_id.Location = New System.Drawing.Point(485, 195)
        Me.txtZero_rated_id.Name = "txtZero_rated_id"
        Me.txtZero_rated_id.Size = New System.Drawing.Size(200, 29)
        Me.txtZero_rated_id.TabIndex = 20
        '
        'btnSave
        '
        Me.btnSave.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSave.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSave.ForeColor = System.Drawing.Color.White
        Me.btnSave.Location = New System.Drawing.Point(288, 266)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(100, 40)
        Me.btnSave.TabIndex = 21
        Me.btnSave.Text = "Save"
        Me.btnSave.UseVisualStyleBackColor = True
        '
        'btnDelete
        '
        Me.btnDelete.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnDelete.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDelete.ForeColor = System.Drawing.Color.White
        Me.btnDelete.Location = New System.Drawing.Point(394, 266)
        Me.btnDelete.Name = "btnDelete"
        Me.btnDelete.Size = New System.Drawing.Size(100, 40)
        Me.btnDelete.TabIndex = 22
        Me.btnDelete.Text = "Delete"
        Me.btnDelete.UseVisualStyleBackColor = True
        '
        'txtSearch
        '
        Me.txtSearch.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSearch.Location = New System.Drawing.Point(12, 313)
        Me.txtSearch.Name = "txtSearch"
        Me.txtSearch.Size = New System.Drawing.Size(781, 29)
        Me.txtSearch.TabIndex = 23
        '
        'dgCustomer
        '
        Me.dgCustomer.AllowUserToAddRows = False
        Me.dgCustomer.AllowUserToDeleteRows = False
        Me.dgCustomer.AllowUserToResizeRows = False
        Me.dgCustomer.BackgroundColor = System.Drawing.Color.DarkGreen
        Me.dgCustomer.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgCustomer.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.clmnID, Me.clmnType, Me.clmnName, Me.clmnAddress, Me.clmnOscaPWDID, Me.clmnTINID, Me.clmnBusinessStyle, Me.clmnZeroRated, Me.clmnZeroRatedID, Me.clmnISZeroRated, Me.clmntype_id})
        Me.dgCustomer.Location = New System.Drawing.Point(0, 348)
        Me.dgCustomer.Name = "dgCustomer"
        Me.dgCustomer.RowHeadersVisible = False
        Me.dgCustomer.RowTemplate.DefaultCellStyle.ForeColor = System.Drawing.Color.Black
        Me.dgCustomer.Size = New System.Drawing.Size(805, 205)
        Me.dgCustomer.TabIndex = 24
        '
        'clmnID
        '
        Me.clmnID.DataPropertyName = "id"
        Me.clmnID.HeaderText = "ID"
        Me.clmnID.Name = "clmnID"
        Me.clmnID.ReadOnly = True
        Me.clmnID.Visible = False
        '
        'clmnType
        '
        Me.clmnType.DataPropertyName = "type"
        Me.clmnType.HeaderText = "Type"
        Me.clmnType.Name = "clmnType"
        Me.clmnType.ReadOnly = True
        '
        'clmnName
        '
        Me.clmnName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.clmnName.DataPropertyName = "name"
        Me.clmnName.HeaderText = "Name"
        Me.clmnName.Name = "clmnName"
        Me.clmnName.ReadOnly = True
        '
        'clmnAddress
        '
        Me.clmnAddress.DataPropertyName = "address"
        Me.clmnAddress.HeaderText = "Address"
        Me.clmnAddress.Name = "clmnAddress"
        Me.clmnAddress.ReadOnly = True
        '
        'clmnOscaPWDID
        '
        Me.clmnOscaPWDID.DataPropertyName = "sc_pwd_id"
        Me.clmnOscaPWDID.HeaderText = "OSCA/PWD ID"
        Me.clmnOscaPWDID.Name = "clmnOscaPWDID"
        Me.clmnOscaPWDID.ReadOnly = True
        '
        'clmnTINID
        '
        Me.clmnTINID.DataPropertyName = "tin_id"
        Me.clmnTINID.HeaderText = "TIN ID"
        Me.clmnTINID.Name = "clmnTINID"
        Me.clmnTINID.ReadOnly = True
        '
        'clmnBusinessStyle
        '
        Me.clmnBusinessStyle.DataPropertyName = "business_style"
        Me.clmnBusinessStyle.HeaderText = "Business Style"
        Me.clmnBusinessStyle.Name = "clmnBusinessStyle"
        Me.clmnBusinessStyle.ReadOnly = True
        '
        'clmnZeroRated
        '
        Me.clmnZeroRated.DataPropertyName = "zero_rated"
        Me.clmnZeroRated.HeaderText = "Zero Rated"
        Me.clmnZeroRated.Name = "clmnZeroRated"
        Me.clmnZeroRated.ReadOnly = True
        '
        'clmnZeroRatedID
        '
        Me.clmnZeroRatedID.DataPropertyName = "zero_rated_id"
        Me.clmnZeroRatedID.HeaderText = "Zero Rated ID"
        Me.clmnZeroRatedID.Name = "clmnZeroRatedID"
        Me.clmnZeroRatedID.ReadOnly = True
        '
        'clmnISZeroRated
        '
        Me.clmnISZeroRated.DataPropertyName = "is_zero_rated"
        Me.clmnISZeroRated.HeaderText = "is_zero_rated"
        Me.clmnISZeroRated.Name = "clmnISZeroRated"
        Me.clmnISZeroRated.ReadOnly = True
        Me.clmnISZeroRated.Visible = False
        '
        'clmntype_id
        '
        Me.clmntype_id.DataPropertyName = "type_id"
        Me.clmntype_id.HeaderText = "type_id"
        Me.clmntype_id.Name = "clmntype_id"
        Me.clmntype_id.ReadOnly = True
        Me.clmntype_id.Visible = False
        '
        'FormCustomer
        '
        Me.AcceptButton = Me.btnSave
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 21.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.DarkGreen
        Me.ClientSize = New System.Drawing.Size(805, 552)
        Me.Controls.Add(Me.dgCustomer)
        Me.Controls.Add(Me.txtSearch)
        Me.Controls.Add(Me.btnDelete)
        Me.Controls.Add(Me.btnSave)
        Me.Controls.Add(Me.txtZero_rated_id)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.txtBusiness_style)
        Me.Controls.Add(Me.txtTin_id)
        Me.Controls.Add(Me.txtsc_pwd_id)
        Me.Controls.Add(Me.txtAddress)
        Me.Controls.Add(Me.txtName)
        Me.Controls.Add(Me.Label9)
        Me.Controls.Add(Me.Label8)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.CloseButton1)
        Me.Controls.Add(Me.Label1)
        Me.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ForeColor = System.Drawing.Color.White
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.Name = "FormCustomer"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "FormCustomer"
        CType(Me.CloseButton1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        CType(Me.dgCustomer, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents CloseButton1 As CommonControls.CloseButton
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents rbtnCompany As System.Windows.Forms.RadioButton
    Friend WithEvents rbtnSeniorCitizen As System.Windows.Forms.RadioButton
    Friend WithEvents rbtnPWD As System.Windows.Forms.RadioButton
    Friend WithEvents txtName As CommonControls.qTextBox
    Friend WithEvents txtAddress As CommonControls.qTextBox
    Friend WithEvents txtsc_pwd_id As CommonControls.qTextBox
    Friend WithEvents txtTin_id As CommonControls.qTextBox
    Friend WithEvents txtBusiness_style As CommonControls.qTextBox
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents rbtnZeroNo As System.Windows.Forms.RadioButton
    Friend WithEvents rbtnZeroYes As System.Windows.Forms.RadioButton
    Friend WithEvents txtZero_rated_id As CommonControls.qTextBox
    Friend WithEvents btnSave As CommonControls.qButton
    Friend WithEvents btnDelete As CommonControls.qButton
    Friend WithEvents txtSearch As CommonControls.qTextBox
    Friend WithEvents dgCustomer As CommonControls.qDataGridView
    Friend WithEvents clmnID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents clmnType As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents clmnName As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents clmnAddress As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents clmnOscaPWDID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents clmnTINID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents clmnBusinessStyle As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents clmnZeroRated As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents clmnZeroRatedID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents clmnISZeroRated As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents clmntype_id As System.Windows.Forms.DataGridViewTextBoxColumn
End Class
