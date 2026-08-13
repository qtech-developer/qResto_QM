<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class formCustomDiscount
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(formCustomDiscount))
        Me.CloseButton1 = New CommonControls.CloseButton
        Me.Label1 = New System.Windows.Forms.Label
        Me.Label2 = New System.Windows.Forms.Label
        Me.Label3 = New System.Windows.Forms.Label
        Me.Label4 = New System.Windows.Forms.Label
        Me.Label5 = New System.Windows.Forms.Label
        Me.Label6 = New System.Windows.Forms.Label
        Me.Label7 = New System.Windows.Forms.Label
        Me.txtControl_no = New CommonControls.qTextBox
        Me.txtfirstname = New CommonControls.qTextBox
        Me.txtmiddlename = New CommonControls.qTextBox
        Me.txtlastname = New CommonControls.qTextBox
        Me.rbtnPHP = New System.Windows.Forms.RadioButton
        Me.rbtnPercent = New System.Windows.Forms.RadioButton
        Me.txtAmount = New CommonControls.qTextBoxNumeric
        Me.btnSave = New CommonControls.qButton
        Me.btnDelete = New CommonControls.qButton
        Me.txtSearch = New CommonControls.qTextBox
        Me.dgCustomDiscount = New CommonControls.qDataGridView
        Me.clmnID = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.clmnControlNo = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.clmnFullName = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.clmnFirstName = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.clmnMiddlename = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.clmnLastname = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.clmnPercent = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.clmnAmount = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.clmnispercent = New System.Windows.Forms.DataGridViewTextBoxColumn
        CType(Me.CloseButton1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgCustomDiscount, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'CloseButton1
        '
        Me.CloseButton1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CloseButton1.BackgroundImage = CType(resources.GetObject("CloseButton1.BackgroundImage"), System.Drawing.Image)
        Me.CloseButton1.Cursor = System.Windows.Forms.Cursors.Hand
        Me.CloseButton1.Location = New System.Drawing.Point(557, -1)
        Me.CloseButton1.Name = "CloseButton1"
        Me.CloseButton1.Size = New System.Drawing.Size(50, 50)
        Me.CloseButton1.TabIndex = 0
        Me.CloseButton1.TabStop = False
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Segoe UI", 24.0!)
        Me.Label1.Location = New System.Drawing.Point(-3, -1)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(264, 45)
        Me.Label1.TabIndex = 1
        Me.Label1.Text = "Custom Discount"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(53, 68)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(87, 21)
        Me.Label2.TabIndex = 2
        Me.Label2.Text = "Control no:"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(53, 103)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(82, 21)
        Me.Label3.TabIndex = 3
        Me.Label3.Text = "Firstname:"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(53, 138)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(100, 21)
        Me.Label4.TabIndex = 4
        Me.Label4.Text = "Middlename:"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(53, 173)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(80, 21)
        Me.Label5.TabIndex = 5
        Me.Label5.Text = "Lastname:"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(53, 215)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(53, 21)
        Me.Label6.TabIndex = 6
        Me.Label6.Text = "Mode:"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(53, 247)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(69, 21)
        Me.Label7.TabIndex = 9
        Me.Label7.Text = "Amount:"
        '
        'txtControl_no
        '
        Me.txtControl_no.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtControl_no.Location = New System.Drawing.Point(167, 65)
        Me.txtControl_no.Name = "txtControl_no"
        Me.txtControl_no.Size = New System.Drawing.Size(233, 29)
        Me.txtControl_no.TabIndex = 10
        '
        'txtfirstname
        '
        Me.txtfirstname.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtfirstname.Location = New System.Drawing.Point(167, 100)
        Me.txtfirstname.Name = "txtfirstname"
        Me.txtfirstname.Size = New System.Drawing.Size(233, 29)
        Me.txtfirstname.TabIndex = 11
        '
        'txtmiddlename
        '
        Me.txtmiddlename.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtmiddlename.Location = New System.Drawing.Point(167, 135)
        Me.txtmiddlename.Name = "txtmiddlename"
        Me.txtmiddlename.Size = New System.Drawing.Size(233, 29)
        Me.txtmiddlename.TabIndex = 12
        '
        'txtlastname
        '
        Me.txtlastname.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtlastname.Location = New System.Drawing.Point(167, 170)
        Me.txtlastname.Name = "txtlastname"
        Me.txtlastname.Size = New System.Drawing.Size(233, 29)
        Me.txtlastname.TabIndex = 13
        '
        'rbtnPHP
        '
        Me.rbtnPHP.AutoSize = True
        Me.rbtnPHP.Checked = True
        Me.rbtnPHP.Location = New System.Drawing.Point(167, 213)
        Me.rbtnPHP.Name = "rbtnPHP"
        Me.rbtnPHP.Size = New System.Drawing.Size(57, 25)
        Me.rbtnPHP.TabIndex = 14
        Me.rbtnPHP.TabStop = True
        Me.rbtnPHP.Text = "PHP"
        Me.rbtnPHP.UseVisualStyleBackColor = True
        '
        'rbtnPercent
        '
        Me.rbtnPercent.AutoSize = True
        Me.rbtnPercent.Location = New System.Drawing.Point(257, 213)
        Me.rbtnPercent.Name = "rbtnPercent"
        Me.rbtnPercent.Size = New System.Drawing.Size(41, 25)
        Me.rbtnPercent.TabIndex = 15
        Me.rbtnPercent.TabStop = True
        Me.rbtnPercent.Text = "%"
        Me.rbtnPercent.UseVisualStyleBackColor = True
        '
        'txtAmount
        '
        Me.txtAmount.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtAmount.Location = New System.Drawing.Point(167, 244)
        Me.txtAmount.Name = "txtAmount"
        Me.txtAmount.Size = New System.Drawing.Size(233, 29)
        Me.txtAmount.TabIndex = 16
        '
        'btnSave
        '
        Me.btnSave.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSave.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSave.ForeColor = System.Drawing.Color.White
        Me.btnSave.Location = New System.Drawing.Point(105, 279)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(100, 40)
        Me.btnSave.TabIndex = 17
        Me.btnSave.Text = "Save"
        Me.btnSave.UseVisualStyleBackColor = True
        '
        'btnDelete
        '
        Me.btnDelete.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnDelete.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDelete.ForeColor = System.Drawing.Color.White
        Me.btnDelete.Location = New System.Drawing.Point(212, 280)
        Me.btnDelete.Name = "btnDelete"
        Me.btnDelete.Size = New System.Drawing.Size(100, 40)
        Me.btnDelete.TabIndex = 18
        Me.btnDelete.Text = "Delete"
        Me.btnDelete.UseVisualStyleBackColor = True
        '
        'txtSearch
        '
        Me.txtSearch.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSearch.Location = New System.Drawing.Point(5, 325)
        Me.txtSearch.Name = "txtSearch"
        Me.txtSearch.Size = New System.Drawing.Size(589, 29)
        Me.txtSearch.TabIndex = 19
        '
        'dgCustomDiscount
        '
        Me.dgCustomDiscount.AllowUserToAddRows = False
        Me.dgCustomDiscount.AllowUserToDeleteRows = False
        Me.dgCustomDiscount.AllowUserToResizeRows = False
        Me.dgCustomDiscount.BackgroundColor = System.Drawing.Color.DarkGreen
        Me.dgCustomDiscount.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgCustomDiscount.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.clmnID, Me.clmnControlNo, Me.clmnFullName, Me.clmnFirstName, Me.clmnMiddlename, Me.clmnLastname, Me.clmnPercent, Me.clmnAmount, Me.clmnispercent})
        Me.dgCustomDiscount.Location = New System.Drawing.Point(-4, 360)
        Me.dgCustomDiscount.Name = "dgCustomDiscount"
        Me.dgCustomDiscount.RowHeadersVisible = False
        Me.dgCustomDiscount.RowTemplate.DefaultCellStyle.ForeColor = System.Drawing.Color.Black
        Me.dgCustomDiscount.Size = New System.Drawing.Size(611, 189)
        Me.dgCustomDiscount.TabIndex = 20
        '
        'clmnID
        '
        Me.clmnID.DataPropertyName = "id"
        Me.clmnID.HeaderText = "ID"
        Me.clmnID.Name = "clmnID"
        Me.clmnID.ReadOnly = True
        Me.clmnID.Visible = False
        '
        'clmnControlNo
        '
        Me.clmnControlNo.DataPropertyName = "control_no"
        Me.clmnControlNo.HeaderText = "Control No"
        Me.clmnControlNo.Name = "clmnControlNo"
        Me.clmnControlNo.ReadOnly = True
        '
        'clmnFullName
        '
        Me.clmnFullName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.clmnFullName.DataPropertyName = "full_name"
        Me.clmnFullName.HeaderText = "Name"
        Me.clmnFullName.Name = "clmnFullName"
        Me.clmnFullName.ReadOnly = True
        '
        'clmnFirstName
        '
        Me.clmnFirstName.DataPropertyName = "firstname"
        Me.clmnFirstName.HeaderText = "Firstname"
        Me.clmnFirstName.Name = "clmnFirstName"
        Me.clmnFirstName.ReadOnly = True
        Me.clmnFirstName.Visible = False
        '
        'clmnMiddlename
        '
        Me.clmnMiddlename.DataPropertyName = "middlename"
        Me.clmnMiddlename.HeaderText = "Middlename"
        Me.clmnMiddlename.Name = "clmnMiddlename"
        Me.clmnMiddlename.ReadOnly = True
        Me.clmnMiddlename.Visible = False
        '
        'clmnLastname
        '
        Me.clmnLastname.DataPropertyName = "lastname"
        Me.clmnLastname.HeaderText = "Lastname"
        Me.clmnLastname.Name = "clmnLastname"
        Me.clmnLastname.ReadOnly = True
        Me.clmnLastname.Visible = False
        '
        'clmnPercent
        '
        Me.clmnPercent.DataPropertyName = "mode"
        Me.clmnPercent.HeaderText = "Mode"
        Me.clmnPercent.Name = "clmnPercent"
        Me.clmnPercent.ReadOnly = True
        '
        'clmnAmount
        '
        Me.clmnAmount.DataPropertyName = "amount"
        Me.clmnAmount.HeaderText = "Amount"
        Me.clmnAmount.Name = "clmnAmount"
        Me.clmnAmount.ReadOnly = True
        Me.clmnAmount.Width = 70
        '
        'clmnispercent
        '
        Me.clmnispercent.DataPropertyName = "is_percent"
        Me.clmnispercent.HeaderText = "is_percent"
        Me.clmnispercent.Name = "clmnispercent"
        Me.clmnispercent.ReadOnly = True
        Me.clmnispercent.Visible = False
        '
        'formCustomDiscount
        '
        Me.AcceptButton = Me.btnSave
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 21.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.DarkGreen
        Me.ClientSize = New System.Drawing.Size(606, 547)
        Me.Controls.Add(Me.dgCustomDiscount)
        Me.Controls.Add(Me.txtSearch)
        Me.Controls.Add(Me.btnDelete)
        Me.Controls.Add(Me.btnSave)
        Me.Controls.Add(Me.txtAmount)
        Me.Controls.Add(Me.rbtnPercent)
        Me.Controls.Add(Me.rbtnPHP)
        Me.Controls.Add(Me.txtlastname)
        Me.Controls.Add(Me.txtmiddlename)
        Me.Controls.Add(Me.txtfirstname)
        Me.Controls.Add(Me.txtControl_no)
        Me.Controls.Add(Me.Label7)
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
        Me.Name = "formCustomDiscount"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "CustomDiscount"
        CType(Me.CloseButton1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgCustomDiscount, System.ComponentModel.ISupportInitialize).EndInit()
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
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents txtControl_no As CommonControls.qTextBox
    Friend WithEvents txtfirstname As CommonControls.qTextBox
    Friend WithEvents txtmiddlename As CommonControls.qTextBox
    Friend WithEvents txtlastname As CommonControls.qTextBox
    Friend WithEvents rbtnPHP As System.Windows.Forms.RadioButton
    Friend WithEvents rbtnPercent As System.Windows.Forms.RadioButton
    Friend WithEvents txtAmount As CommonControls.qTextBoxNumeric
    Friend WithEvents btnSave As CommonControls.qButton
    Friend WithEvents btnDelete As CommonControls.qButton
    Friend WithEvents txtSearch As CommonControls.qTextBox
    Friend WithEvents dgCustomDiscount As CommonControls.qDataGridView
    Friend WithEvents clmnID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents clmnControlNo As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents clmnFullName As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents clmnFirstName As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents clmnMiddlename As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents clmnLastname As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents clmnPercent As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents clmnAmount As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents clmnispercent As System.Windows.Forms.DataGridViewTextBoxColumn
End Class
