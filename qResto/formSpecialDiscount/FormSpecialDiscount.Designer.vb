<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormSpecialDiscount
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FormSpecialDiscount))
        Me.CloseButton1 = New CommonControls.CloseButton
        Me.Label1 = New System.Windows.Forms.Label
        Me.Label2 = New System.Windows.Forms.Label
        Me.txtName = New CommonControls.qTextBox
        Me.btnSave = New CommonControls.qButton
        Me.btnDelete = New CommonControls.qButton
        Me.txtSearch = New CommonControls.qTextBox
        Me.dgSpecialDiscount = New CommonControls.qDataGridView
        Me.txtDiscountCode = New CommonControls.qTextBox
        Me.Label3 = New System.Windows.Forms.Label
        Me.clmnID = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.clmnName = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.clmnDiscountCode = New System.Windows.Forms.DataGridViewTextBoxColumn
        CType(Me.CloseButton1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgSpecialDiscount, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'CloseButton1
        '
        Me.CloseButton1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CloseButton1.BackgroundImage = CType(resources.GetObject("CloseButton1.BackgroundImage"), System.Drawing.Image)
        Me.CloseButton1.Cursor = System.Windows.Forms.Cursors.Hand
        Me.CloseButton1.Location = New System.Drawing.Point(393, -1)
        Me.CloseButton1.Name = "CloseButton1"
        Me.CloseButton1.Size = New System.Drawing.Size(50, 50)
        Me.CloseButton1.TabIndex = 0
        Me.CloseButton1.TabStop = False
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Segoe UI", 24.0!)
        Me.Label1.Location = New System.Drawing.Point(-2, -1)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(254, 45)
        Me.Label1.TabIndex = 1
        Me.Label1.Text = "Special Discount"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(45, 77)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(55, 21)
        Me.Label2.TabIndex = 2
        Me.Label2.Text = "Name:"
        '
        'txtName
        '
        Me.txtName.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtName.Location = New System.Drawing.Point(106, 74)
        Me.txtName.Name = "txtName"
        Me.txtName.Size = New System.Drawing.Size(270, 29)
        Me.txtName.TabIndex = 1
        '
        'btnSave
        '
        Me.btnSave.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSave.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSave.ForeColor = System.Drawing.Color.White
        Me.btnSave.Location = New System.Drawing.Point(122, 157)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(100, 40)
        Me.btnSave.TabIndex = 3
        Me.btnSave.Text = "Save"
        Me.btnSave.UseVisualStyleBackColor = True
        '
        'btnDelete
        '
        Me.btnDelete.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnDelete.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDelete.ForeColor = System.Drawing.Color.White
        Me.btnDelete.Location = New System.Drawing.Point(228, 157)
        Me.btnDelete.Name = "btnDelete"
        Me.btnDelete.Size = New System.Drawing.Size(100, 40)
        Me.btnDelete.TabIndex = 4
        Me.btnDelete.Text = "Delete"
        Me.btnDelete.UseVisualStyleBackColor = True
        '
        'txtSearch
        '
        Me.txtSearch.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSearch.Location = New System.Drawing.Point(6, 203)
        Me.txtSearch.Name = "txtSearch"
        Me.txtSearch.Size = New System.Drawing.Size(424, 29)
        Me.txtSearch.TabIndex = 5
        '
        'dgSpecialDiscount
        '
        Me.dgSpecialDiscount.AllowUserToAddRows = False
        Me.dgSpecialDiscount.AllowUserToDeleteRows = False
        Me.dgSpecialDiscount.AllowUserToResizeRows = False
        Me.dgSpecialDiscount.BackgroundColor = System.Drawing.Color.DarkGreen
        Me.dgSpecialDiscount.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgSpecialDiscount.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.clmnID, Me.clmnName, Me.clmnDiscountCode})
        Me.dgSpecialDiscount.Location = New System.Drawing.Point(0, 238)
        Me.dgSpecialDiscount.Name = "dgSpecialDiscount"
        Me.dgSpecialDiscount.RowHeadersVisible = False
        Me.dgSpecialDiscount.RowTemplate.DefaultCellStyle.ForeColor = System.Drawing.Color.Black
        Me.dgSpecialDiscount.Size = New System.Drawing.Size(443, 279)
        Me.dgSpecialDiscount.TabIndex = 7
        '
        'txtDiscountCode
        '
        Me.txtDiscountCode.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtDiscountCode.Location = New System.Drawing.Point(106, 109)
        Me.txtDiscountCode.Name = "txtDiscountCode"
        Me.txtDiscountCode.Size = New System.Drawing.Size(270, 29)
        Me.txtDiscountCode.TabIndex = 2
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(45, 112)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(49, 21)
        Me.Label3.TabIndex = 8
        Me.Label3.Text = "Code:"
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
        'clmnDiscountCode
        '
        Me.clmnDiscountCode.DataPropertyName = "discount_code"
        Me.clmnDiscountCode.HeaderText = "Discount Code"
        Me.clmnDiscountCode.Name = "clmnDiscountCode"
        Me.clmnDiscountCode.ReadOnly = True
        '
        'FormSpecialDiscount
        '
        Me.AcceptButton = Me.btnSave
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 21.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.DarkGreen
        Me.ClientSize = New System.Drawing.Size(442, 512)
        Me.Controls.Add(Me.txtDiscountCode)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.dgSpecialDiscount)
        Me.Controls.Add(Me.txtSearch)
        Me.Controls.Add(Me.btnDelete)
        Me.Controls.Add(Me.btnSave)
        Me.Controls.Add(Me.txtName)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.CloseButton1)
        Me.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ForeColor = System.Drawing.Color.White
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.Name = "FormSpecialDiscount"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "SpecialDiscount"
        CType(Me.CloseButton1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgSpecialDiscount, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents CloseButton1 As CommonControls.CloseButton
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents txtName As CommonControls.qTextBox
    Friend WithEvents btnSave As CommonControls.qButton
    Friend WithEvents btnDelete As CommonControls.qButton
    Friend WithEvents txtSearch As CommonControls.qTextBox
    Friend WithEvents dgSpecialDiscount As CommonControls.qDataGridView
    Friend WithEvents txtDiscountCode As CommonControls.qTextBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents clmnID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents clmnName As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents clmnDiscountCode As System.Windows.Forms.DataGridViewTextBoxColumn
End Class
