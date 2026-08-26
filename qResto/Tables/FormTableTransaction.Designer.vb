<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormTableTransaction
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
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FormTableTransaction))
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.lblTransactionCount = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.btnCancel = New CommonControls.qButton()
        Me.btnSave = New CommonControls.qButton()
        Me.lblTotal = New System.Windows.Forms.Label()
        Me.txtCustomerCount = New System.Windows.Forms.NumericUpDown()
        Me.ddlTables = New System.Windows.Forms.ComboBox()
        Me.lblTransactionID = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.btnDelete = New CommonControls.qButton()
        Me.QDataGridView1 = New CommonControls.qDataGridView()
        Me.clmnID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.clmnName = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.clmnQTY = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.clmnAmount = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.btnNewOrder = New CommonControls.qButton()
        Me.btnBillOut = New CommonControls.qButton()
        Me.CloseButton1 = New CommonControls.CloseButton()
        Me.GroupBox1.SuspendLayout()
        CType(Me.txtCustomerCount, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox2.SuspendLayout()
        CType(Me.QDataGridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CloseButton1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.lblTransactionCount)
        Me.GroupBox1.Controls.Add(Me.Label5)
        Me.GroupBox1.Controls.Add(Me.btnCancel)
        Me.GroupBox1.Controls.Add(Me.btnSave)
        Me.GroupBox1.Controls.Add(Me.lblTotal)
        Me.GroupBox1.Controls.Add(Me.txtCustomerCount)
        Me.GroupBox1.Controls.Add(Me.ddlTables)
        Me.GroupBox1.Controls.Add(Me.lblTransactionID)
        Me.GroupBox1.Controls.Add(Me.Label6)
        Me.GroupBox1.Controls.Add(Me.Label4)
        Me.GroupBox1.Controls.Add(Me.Label3)
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.ForeColor = System.Drawing.Color.White
        Me.GroupBox1.Location = New System.Drawing.Point(12, 56)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(383, 359)
        Me.GroupBox1.TabIndex = 1
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Table Information"
        '
        'lblTransactionCount
        '
        Me.lblTransactionCount.BackColor = System.Drawing.Color.Gray
        Me.lblTransactionCount.Location = New System.Drawing.Point(196, 65)
        Me.lblTransactionCount.Name = "lblTransactionCount"
        Me.lblTransactionCount.Size = New System.Drawing.Size(176, 21)
        Me.lblTransactionCount.TabIndex = 13
        Me.lblTransactionCount.Text = "0"
        Me.lblTransactionCount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(21, 65)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(138, 21)
        Me.Label5.TabIndex = 12
        Me.Label5.Text = "Transaction Count:"
        '
        'btnCancel
        '
        Me.btnCancel.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnCancel.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCancel.ForeColor = System.Drawing.Color.White
        Me.btnCancel.Location = New System.Drawing.Point(292, 198)
        Me.btnCancel.Name = "btnCancel"
        Me.btnCancel.Size = New System.Drawing.Size(80, 40)
        Me.btnCancel.TabIndex = 11
        Me.btnCancel.Text = "Cancel"
        Me.btnCancel.UseVisualStyleBackColor = True
        Me.btnCancel.Visible = False
        '
        'btnSave
        '
        Me.btnSave.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSave.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSave.ForeColor = System.Drawing.Color.White
        Me.btnSave.Location = New System.Drawing.Point(196, 198)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(80, 40)
        Me.btnSave.TabIndex = 10
        Me.btnSave.Text = "Edit"
        Me.btnSave.UseVisualStyleBackColor = True
        Me.btnSave.Visible = False
        '
        'lblTotal
        '
        Me.lblTotal.BackColor = System.Drawing.Color.Black
        Me.lblTotal.Font = New System.Drawing.Font("Segoe UI", 18.0!)
        Me.lblTotal.ForeColor = System.Drawing.Color.LimeGreen
        Me.lblTotal.Location = New System.Drawing.Point(196, 162)
        Me.lblTotal.Name = "lblTotal"
        Me.lblTotal.Size = New System.Drawing.Size(176, 33)
        Me.lblTotal.TabIndex = 9
        Me.lblTotal.Text = "0.00"
        Me.lblTotal.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'txtCustomerCount
        '
        Me.txtCustomerCount.Enabled = False
        Me.txtCustomerCount.Location = New System.Drawing.Point(196, 130)
        Me.txtCustomerCount.Maximum = New Decimal(New Integer() {1000, 0, 0, 0})
        Me.txtCustomerCount.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        Me.txtCustomerCount.Name = "txtCustomerCount"
        Me.txtCustomerCount.Size = New System.Drawing.Size(176, 29)
        Me.txtCustomerCount.TabIndex = 7
        Me.txtCustomerCount.Value = New Decimal(New Integer() {1, 0, 0, 0})
        '
        'ddlTables
        '
        Me.ddlTables.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ddlTables.Enabled = False
        Me.ddlTables.FormattingEnabled = True
        Me.ddlTables.Location = New System.Drawing.Point(196, 95)
        Me.ddlTables.Name = "ddlTables"
        Me.ddlTables.Size = New System.Drawing.Size(176, 29)
        Me.ddlTables.TabIndex = 6
        '
        'lblTransactionID
        '
        Me.lblTransactionID.BackColor = System.Drawing.Color.Gray
        Me.lblTransactionID.Location = New System.Drawing.Point(196, 35)
        Me.lblTransactionID.Name = "lblTransactionID"
        Me.lblTransactionID.Size = New System.Drawing.Size(176, 21)
        Me.lblTransactionID.TabIndex = 5
        Me.lblTransactionID.Text = "0"
        Me.lblTransactionID.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(21, 171)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(167, 21)
        Me.Label6.TabIndex = 4
        Me.Label6.Text = "Total Amount Ordered:"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(21, 101)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(48, 21)
        Me.Label4.TabIndex = 2
        Me.Label4.Text = "Table:"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(21, 135)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(127, 21)
        Me.Label3.TabIndex = 1
        Me.Label3.Text = "Customer Count:"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(21, 38)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(111, 21)
        Me.Label2.TabIndex = 0
        Me.Label2.Text = "Transaction ID:"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Segoe UI", 20.0!)
        Me.Label1.Location = New System.Drawing.Point(12, 9)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(151, 37)
        Me.Label1.TabIndex = 2
        Me.Label1.Text = "Transaction"
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.btnDelete)
        Me.GroupBox2.Controls.Add(Me.QDataGridView1)
        Me.GroupBox2.Controls.Add(Me.btnNewOrder)
        Me.GroupBox2.ForeColor = System.Drawing.Color.White
        Me.GroupBox2.Location = New System.Drawing.Point(401, 56)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(399, 359)
        Me.GroupBox2.TabIndex = 3
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Order"
        '
        'btnDelete
        '
        Me.btnDelete.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnDelete.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDelete.ForeColor = System.Drawing.Color.White
        Me.btnDelete.Location = New System.Drawing.Point(6, 312)
        Me.btnDelete.Name = "btnDelete"
        Me.btnDelete.Size = New System.Drawing.Size(387, 40)
        Me.btnDelete.TabIndex = 2
        Me.btnDelete.Text = "Delete"
        Me.btnDelete.UseVisualStyleBackColor = True
        '
        'QDataGridView1
        '
        Me.QDataGridView1.AllowUserToAddRows = False
        Me.QDataGridView1.AllowUserToDeleteRows = False
        Me.QDataGridView1.AllowUserToResizeRows = False
        Me.QDataGridView1.BackgroundColor = System.Drawing.Color.DarkGreen
        Me.QDataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.QDataGridView1.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.clmnID, Me.clmnName, Me.clmnQTY, Me.clmnAmount})
        Me.QDataGridView1.Location = New System.Drawing.Point(6, 74)
        Me.QDataGridView1.MultiSelect = False
        Me.QDataGridView1.Name = "QDataGridView1"
        Me.QDataGridView1.RowHeadersVisible = False
        Me.QDataGridView1.RowTemplate.DefaultCellStyle.ForeColor = System.Drawing.Color.Black
        Me.QDataGridView1.Size = New System.Drawing.Size(387, 232)
        Me.QDataGridView1.TabIndex = 1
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
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle1.Format = "n2"
        Me.clmnQTY.DefaultCellStyle = DataGridViewCellStyle1
        Me.clmnQTY.HeaderText = "QTY"
        Me.clmnQTY.Name = "clmnQTY"
        Me.clmnQTY.ReadOnly = True
        '
        'clmnAmount
        '
        Me.clmnAmount.DataPropertyName = "total"
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle2.Format = "n2"
        Me.clmnAmount.DefaultCellStyle = DataGridViewCellStyle2
        Me.clmnAmount.HeaderText = "Amount"
        Me.clmnAmount.Name = "clmnAmount"
        Me.clmnAmount.ReadOnly = True
        '
        'btnNewOrder
        '
        Me.btnNewOrder.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnNewOrder.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnNewOrder.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnNewOrder.ForeColor = System.Drawing.Color.White
        Me.btnNewOrder.Location = New System.Drawing.Point(6, 28)
        Me.btnNewOrder.Name = "btnNewOrder"
        Me.btnNewOrder.Size = New System.Drawing.Size(387, 40)
        Me.btnNewOrder.TabIndex = 0
        Me.btnNewOrder.Text = "New Order"
        Me.btnNewOrder.UseVisualStyleBackColor = True
        '
        'btnBillOut
        '
        Me.btnBillOut.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnBillOut.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnBillOut.Font = New System.Drawing.Font("Segoe UI", 20.0!)
        Me.btnBillOut.ForeColor = System.Drawing.Color.White
        Me.btnBillOut.Location = New System.Drawing.Point(12, 421)
        Me.btnBillOut.Name = "btnBillOut"
        Me.btnBillOut.Size = New System.Drawing.Size(788, 61)
        Me.btnBillOut.TabIndex = 4
        Me.btnBillOut.Text = "BILL OUT"
        Me.btnBillOut.UseVisualStyleBackColor = True
        '
        'CloseButton1
        '
        Me.CloseButton1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CloseButton1.BackgroundImage = CType(resources.GetObject("CloseButton1.BackgroundImage"), System.Drawing.Image)
        Me.CloseButton1.Cursor = System.Windows.Forms.Cursors.Hand
        Me.CloseButton1.Location = New System.Drawing.Point(762, -1)
        Me.CloseButton1.Name = "CloseButton1"
        Me.CloseButton1.Size = New System.Drawing.Size(50, 50)
        Me.CloseButton1.TabIndex = 0
        Me.CloseButton1.TabStop = False
        '
        'FormTableTransaction
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 21.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.DarkGreen
        Me.ClientSize = New System.Drawing.Size(812, 494)
        Me.Controls.Add(Me.btnBillOut)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.CloseButton1)
        Me.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ForeColor = System.Drawing.Color.White
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.Name = "FormTableTransaction"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "FormTableTransaction"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        CType(Me.txtCustomerCount, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox2.ResumeLayout(False)
        CType(Me.QDataGridView1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CloseButton1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents CloseButton1 As CommonControls.CloseButton
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents lblTotal As System.Windows.Forms.Label
    Friend WithEvents txtCustomerCount As System.Windows.Forms.NumericUpDown
    Friend WithEvents ddlTables As System.Windows.Forms.ComboBox
    Friend WithEvents lblTransactionID As System.Windows.Forms.Label
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents btnCancel As CommonControls.qButton
    Friend WithEvents btnSave As CommonControls.qButton
    Friend WithEvents QDataGridView1 As CommonControls.qDataGridView
    Friend WithEvents btnNewOrder As CommonControls.qButton
    Friend WithEvents btnBillOut As CommonControls.qButton
    Friend WithEvents clmnID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents clmnName As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents clmnQTY As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents clmnAmount As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents btnDelete As CommonControls.qButton
    Friend WithEvents lblTransactionCount As System.Windows.Forms.Label
    Friend WithEvents Label5 As System.Windows.Forms.Label
End Class
