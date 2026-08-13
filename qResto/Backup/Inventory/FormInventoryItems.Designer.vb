<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormInventoryItems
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FormInventoryItems))
        Me.Label1 = New System.Windows.Forms.Label
        Me.Label2 = New System.Windows.Forms.Label
        Me.Label3 = New System.Windows.Forms.Label
        Me.Label4 = New System.Windows.Forms.Label
        Me.Label5 = New System.Windows.Forms.Label
        Me.ddlSupplier_id = New System.Windows.Forms.ComboBox
        Me.ddlUnit_id = New System.Windows.Forms.ComboBox
        Me.txtName = New CommonControls.qTextBox
        Me.txtCost = New CommonControls.qTextBoxNumeric
        Me.btnSave = New CommonControls.qButton
        Me.btnDelete = New CommonControls.qButton
        Me.txtSearch = New CommonControls.qTextBox
        Me.dgInventoryItems = New CommonControls.qDataGridView
        Me.clmnID = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.clmnSupplier_id = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.clmnUnit_id = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.clmnSupplier = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.clmnUnit = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.clmnName = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.clmnCost = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.CloseButton1 = New CommonControls.CloseButton
        CType(Me.dgInventoryItems, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CloseButton1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Segoe UI", 24.0!)
        Me.Label1.Location = New System.Drawing.Point(-1, -1)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(241, 45)
        Me.Label1.TabIndex = 1
        Me.Label1.Text = "Inventory Items"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(41, 70)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(71, 21)
        Me.Label2.TabIndex = 2
        Me.Label2.Text = "Supplier:"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(41, 105)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(42, 21)
        Me.Label3.TabIndex = 3
        Me.Label3.Text = "Unit:"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(324, 70)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(55, 21)
        Me.Label4.TabIndex = 4
        Me.Label4.Text = "Name:"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(324, 105)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(44, 21)
        Me.Label5.TabIndex = 5
        Me.Label5.Text = "Cost:"
        '
        'ddlSupplier_id
        '
        Me.ddlSupplier_id.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ddlSupplier_id.FormattingEnabled = True
        Me.ddlSupplier_id.Location = New System.Drawing.Point(118, 67)
        Me.ddlSupplier_id.Name = "ddlSupplier_id"
        Me.ddlSupplier_id.Size = New System.Drawing.Size(200, 29)
        Me.ddlSupplier_id.TabIndex = 6
        '
        'ddlUnit_id
        '
        Me.ddlUnit_id.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ddlUnit_id.FormattingEnabled = True
        Me.ddlUnit_id.Location = New System.Drawing.Point(118, 102)
        Me.ddlUnit_id.Name = "ddlUnit_id"
        Me.ddlUnit_id.Size = New System.Drawing.Size(200, 29)
        Me.ddlUnit_id.TabIndex = 7
        '
        'txtName
        '
        Me.txtName.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtName.Location = New System.Drawing.Point(401, 67)
        Me.txtName.Name = "txtName"
        Me.txtName.Size = New System.Drawing.Size(200, 29)
        Me.txtName.TabIndex = 8
        '
        'txtCost
        '
        Me.txtCost.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCost.Location = New System.Drawing.Point(401, 102)
        Me.txtCost.Name = "txtCost"
        Me.txtCost.Size = New System.Drawing.Size(200, 29)
        Me.txtCost.TabIndex = 9
        '
        'btnSave
        '
        Me.btnSave.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSave.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSave.ForeColor = System.Drawing.Color.White
        Me.btnSave.Location = New System.Drawing.Point(118, 137)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(100, 40)
        Me.btnSave.TabIndex = 10
        Me.btnSave.Text = "Save"
        Me.btnSave.UseVisualStyleBackColor = True
        '
        'btnDelete
        '
        Me.btnDelete.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnDelete.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDelete.ForeColor = System.Drawing.Color.White
        Me.btnDelete.Location = New System.Drawing.Point(224, 137)
        Me.btnDelete.Name = "btnDelete"
        Me.btnDelete.Size = New System.Drawing.Size(100, 40)
        Me.btnDelete.TabIndex = 11
        Me.btnDelete.Text = "Delete"
        Me.btnDelete.UseVisualStyleBackColor = True
        '
        'txtSearch
        '
        Me.txtSearch.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSearch.Location = New System.Drawing.Point(7, 183)
        Me.txtSearch.Name = "txtSearch"
        Me.txtSearch.Size = New System.Drawing.Size(594, 29)
        Me.txtSearch.TabIndex = 12
        '
        'dgInventoryItems
        '
        Me.dgInventoryItems.AllowUserToAddRows = False
        Me.dgInventoryItems.AllowUserToDeleteRows = False
        Me.dgInventoryItems.AllowUserToResizeRows = False
        Me.dgInventoryItems.BackgroundColor = System.Drawing.Color.DarkGreen
        Me.dgInventoryItems.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgInventoryItems.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.clmnID, Me.clmnSupplier_id, Me.clmnUnit_id, Me.clmnSupplier, Me.clmnUnit, Me.clmnName, Me.clmnCost})
        Me.dgInventoryItems.Location = New System.Drawing.Point(-2, 218)
        Me.dgInventoryItems.Name = "dgInventoryItems"
        Me.dgInventoryItems.RowHeadersVisible = False
        Me.dgInventoryItems.RowTemplate.DefaultCellStyle.ForeColor = System.Drawing.Color.Black
        Me.dgInventoryItems.Size = New System.Drawing.Size(610, 287)
        Me.dgInventoryItems.TabIndex = 13
        '
        'clmnID
        '
        Me.clmnID.DataPropertyName = "id"
        Me.clmnID.HeaderText = "ID"
        Me.clmnID.Name = "clmnID"
        Me.clmnID.ReadOnly = True
        Me.clmnID.Visible = False
        '
        'clmnSupplier_id
        '
        Me.clmnSupplier_id.DataPropertyName = "supplier_id"
        Me.clmnSupplier_id.HeaderText = "Supplier_id"
        Me.clmnSupplier_id.Name = "clmnSupplier_id"
        Me.clmnSupplier_id.ReadOnly = True
        Me.clmnSupplier_id.Visible = False
        '
        'clmnUnit_id
        '
        Me.clmnUnit_id.DataPropertyName = "unit_id"
        Me.clmnUnit_id.HeaderText = "Unit_id"
        Me.clmnUnit_id.Name = "clmnUnit_id"
        Me.clmnUnit_id.ReadOnly = True
        Me.clmnUnit_id.Visible = False
        '
        'clmnSupplier
        '
        Me.clmnSupplier.DataPropertyName = "supplier"
        Me.clmnSupplier.HeaderText = "Supplier"
        Me.clmnSupplier.Name = "clmnSupplier"
        Me.clmnSupplier.ReadOnly = True
        Me.clmnSupplier.Width = 150
        '
        'clmnUnit
        '
        Me.clmnUnit.DataPropertyName = "unit"
        Me.clmnUnit.HeaderText = "Unit"
        Me.clmnUnit.Name = "clmnUnit"
        Me.clmnUnit.ReadOnly = True
        Me.clmnUnit.Width = 150
        '
        'clmnName
        '
        Me.clmnName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.clmnName.DataPropertyName = "name"
        Me.clmnName.HeaderText = "Name"
        Me.clmnName.Name = "clmnName"
        Me.clmnName.ReadOnly = True
        '
        'clmnCost
        '
        Me.clmnCost.DataPropertyName = "cost"
        Me.clmnCost.HeaderText = "Cost"
        Me.clmnCost.Name = "clmnCost"
        Me.clmnCost.ReadOnly = True
        '
        'CloseButton1
        '
        Me.CloseButton1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CloseButton1.BackgroundImage = CType(resources.GetObject("CloseButton1.BackgroundImage"), System.Drawing.Image)
        Me.CloseButton1.Cursor = System.Windows.Forms.Cursors.Hand
        Me.CloseButton1.Location = New System.Drawing.Point(558, -1)
        Me.CloseButton1.Name = "CloseButton1"
        Me.CloseButton1.Size = New System.Drawing.Size(50, 50)
        Me.CloseButton1.TabIndex = 14
        Me.CloseButton1.TabStop = False
        '
        'FormInventoryItems
        '
        Me.AcceptButton = Me.btnSave
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 21.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.DarkGreen
        Me.ClientSize = New System.Drawing.Size(608, 506)
        Me.Controls.Add(Me.CloseButton1)
        Me.Controls.Add(Me.dgInventoryItems)
        Me.Controls.Add(Me.txtSearch)
        Me.Controls.Add(Me.btnDelete)
        Me.Controls.Add(Me.btnSave)
        Me.Controls.Add(Me.txtCost)
        Me.Controls.Add(Me.txtName)
        Me.Controls.Add(Me.ddlUnit_id)
        Me.Controls.Add(Me.ddlSupplier_id)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ForeColor = System.Drawing.Color.White
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.Name = "FormInventoryItems"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "FormInventoryItems"
        CType(Me.dgInventoryItems, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CloseButton1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents ddlSupplier_id As System.Windows.Forms.ComboBox
    Friend WithEvents ddlUnit_id As System.Windows.Forms.ComboBox
    Friend WithEvents txtName As CommonControls.qTextBox
    Friend WithEvents txtCost As CommonControls.qTextBoxNumeric
    Friend WithEvents btnSave As CommonControls.qButton
    Friend WithEvents btnDelete As CommonControls.qButton
    Friend WithEvents txtSearch As CommonControls.qTextBox
    Friend WithEvents dgInventoryItems As CommonControls.qDataGridView
    Friend WithEvents clmnID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents clmnSupplier_id As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents clmnUnit_id As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents clmnSupplier As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents clmnUnit As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents clmnName As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents clmnCost As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents CloseButton1 As CommonControls.CloseButton
End Class
