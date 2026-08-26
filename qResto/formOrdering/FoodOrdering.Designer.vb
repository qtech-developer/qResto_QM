<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FoodOrdering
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
        Me.components = New System.ComponentModel.Container()
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FoodOrdering))
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.lblTotal = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.txtRemarks = New CommonControls.qTextBox()
        Me.tblMenuItem = New CommonControls.qTableLayoutPanel()
        Me.tblCategory = New CommonControls.qTableLayoutPanel()
        Me.btnCloseOrder = New CommonControls.qButton()
        Me.dgMenuOrdering = New CommonControls.qDataGridView()
        Me.clmnID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.clmnName = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.clmnQTY = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.clmnTotal = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.clmnLocation = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.clmnPrice = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.clmnCost = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.clmnRemarks = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.clmnPrinter_Name = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.txtSearch = New CommonControls.qTextBox()
        Me.CloseButton1 = New CommonControls.CloseButton()
        Me.btnDelete = New CommonControls.qButton()
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        CType(Me.dgMenuOrdering, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CloseButton1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Segoe UI", 24.0!)
        Me.Label1.Location = New System.Drawing.Point(-2, -1)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(147, 45)
        Me.Label1.TabIndex = 1
        Me.Label1.Text = "Ordering"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Segoe UI", 18.0!)
        Me.Label2.Location = New System.Drawing.Point(12, 135)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(111, 32)
        Me.Label2.TabIndex = 2
        Me.Label2.Text = "Category"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Segoe UI", 18.0!)
        Me.Label3.Location = New System.Drawing.Point(12, 401)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(78, 32)
        Me.Label3.TabIndex = 3
        Me.Label3.Text = "Menu"
        '
        'lblTotal
        '
        Me.lblTotal.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblTotal.BackColor = System.Drawing.Color.Black
        Me.lblTotal.Font = New System.Drawing.Font("Segoe UI", 48.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTotal.ForeColor = System.Drawing.Color.Lime
        Me.lblTotal.Location = New System.Drawing.Point(1, 52)
        Me.lblTotal.Name = "lblTotal"
        Me.lblTotal.Size = New System.Drawing.Size(1153, 83)
        Me.lblTotal.TabIndex = 8
        Me.lblTotal.Text = "0.00"
        Me.lblTotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label4
        '
        Me.Label4.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(766, 141)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(77, 20)
        Me.Label4.TabIndex = 13
        Me.Label4.Text = "Remarks:"
        '
        'txtRemarks
        '
        Me.txtRemarks.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtRemarks.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtRemarks.Location = New System.Drawing.Point(846, 138)
        Me.txtRemarks.Name = "txtRemarks"
        Me.txtRemarks.Size = New System.Drawing.Size(295, 29)
        Me.txtRemarks.TabIndex = 14
        '
        'tblMenuItem
        '
        Me.tblMenuItem.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.tblMenuItem.AutoScroll = True
        Me.tblMenuItem.ColumnCount = 1
        Me.tblMenuItem.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle())
        Me.tblMenuItem.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.tblMenuItem.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.tblMenuItem.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.tblMenuItem.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.tblMenuItem.Location = New System.Drawing.Point(40, 470)
        Me.tblMenuItem.Name = "tblMenuItem"
        Me.tblMenuItem.Padding = New System.Windows.Forms.Padding(0, 0, 20, 0)
        Me.tblMenuItem.RowCount = 1
        Me.tblMenuItem.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.tblMenuItem.Size = New System.Drawing.Size(724, 263)
        Me.tblMenuItem.TabIndex = 12
        '
        'tblCategory
        '
        Me.tblCategory.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.tblCategory.AutoScroll = True
        Me.tblCategory.ColumnCount = 1
        Me.tblCategory.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle())
        Me.tblCategory.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.tblCategory.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.tblCategory.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.tblCategory.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.tblCategory.Location = New System.Drawing.Point(40, 174)
        Me.tblCategory.Name = "tblCategory"
        Me.tblCategory.Padding = New System.Windows.Forms.Padding(0, 0, 20, 0)
        Me.tblCategory.RowCount = 1
        Me.tblCategory.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.tblCategory.Size = New System.Drawing.Size(724, 224)
        Me.tblCategory.TabIndex = 11
        '
        'btnCloseOrder
        '
        Me.btnCloseOrder.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnCloseOrder.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnCloseOrder.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnCloseOrder.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCloseOrder.ForeColor = System.Drawing.Color.White
        Me.btnCloseOrder.Location = New System.Drawing.Point(965, 667)
        Me.btnCloseOrder.Name = "btnCloseOrder"
        Me.btnCloseOrder.Size = New System.Drawing.Size(176, 66)
        Me.btnCloseOrder.TabIndex = 9
        Me.btnCloseOrder.Text = "Close Order"
        Me.btnCloseOrder.UseVisualStyleBackColor = True
        '
        'dgMenuOrdering
        '
        Me.dgMenuOrdering.AllowUserToAddRows = False
        Me.dgMenuOrdering.AllowUserToDeleteRows = False
        Me.dgMenuOrdering.AllowUserToResizeRows = False
        Me.dgMenuOrdering.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgMenuOrdering.BackgroundColor = System.Drawing.Color.Green
        Me.dgMenuOrdering.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgMenuOrdering.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.clmnID, Me.clmnName, Me.clmnQTY, Me.clmnTotal, Me.clmnLocation, Me.clmnPrice, Me.clmnCost, Me.clmnRemarks, Me.clmnPrinter_Name})
        Me.dgMenuOrdering.Location = New System.Drawing.Point(770, 174)
        Me.dgMenuOrdering.Name = "dgMenuOrdering"
        Me.dgMenuOrdering.RowHeadersVisible = False
        Me.dgMenuOrdering.RowTemplate.DefaultCellStyle.ForeColor = System.Drawing.Color.Black
        Me.dgMenuOrdering.Size = New System.Drawing.Size(371, 484)
        Me.dgMenuOrdering.TabIndex = 7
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
        DataGridViewCellStyle1.Format = "N2"
        Me.clmnQTY.DefaultCellStyle = DataGridViewCellStyle1
        Me.clmnQTY.HeaderText = "QTY"
        Me.clmnQTY.Name = "clmnQTY"
        Me.clmnQTY.Width = 50
        '
        'clmnTotal
        '
        Me.clmnTotal.DataPropertyName = "total"
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle2.Format = "n2"
        Me.clmnTotal.DefaultCellStyle = DataGridViewCellStyle2
        Me.clmnTotal.HeaderText = "Total"
        Me.clmnTotal.Name = "clmnTotal"
        Me.clmnTotal.ReadOnly = True
        Me.clmnTotal.Width = 80
        '
        'clmnLocation
        '
        Me.clmnLocation.DataPropertyName = "location_name"
        Me.clmnLocation.HeaderText = "Location"
        Me.clmnLocation.Name = "clmnLocation"
        Me.clmnLocation.ReadOnly = True
        Me.clmnLocation.Visible = False
        '
        'clmnPrice
        '
        Me.clmnPrice.DataPropertyName = "price"
        Me.clmnPrice.HeaderText = "Price"
        Me.clmnPrice.Name = "clmnPrice"
        Me.clmnPrice.ReadOnly = True
        Me.clmnPrice.Visible = False
        '
        'clmnCost
        '
        Me.clmnCost.DataPropertyName = "cost"
        Me.clmnCost.HeaderText = "Cost"
        Me.clmnCost.Name = "clmnCost"
        Me.clmnCost.ReadOnly = True
        Me.clmnCost.Visible = False
        '
        'clmnRemarks
        '
        Me.clmnRemarks.HeaderText = "Remarks"
        Me.clmnRemarks.Name = "clmnRemarks"
        Me.clmnRemarks.ReadOnly = True
        '
        'clmnPrinter_Name
        '
        Me.clmnPrinter_Name.DataPropertyName = "printer_name"
        Me.clmnPrinter_Name.HeaderText = "PrinterName"
        Me.clmnPrinter_Name.Name = "clmnPrinter_Name"
        Me.clmnPrinter_Name.ReadOnly = True
        Me.clmnPrinter_Name.Visible = False
        '
        'txtSearch
        '
        Me.txtSearch.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtSearch.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSearch.Location = New System.Drawing.Point(40, 436)
        Me.txtSearch.Name = "txtSearch"
        Me.txtSearch.Size = New System.Drawing.Size(724, 29)
        Me.txtSearch.TabIndex = 6
        '
        'CloseButton1
        '
        Me.CloseButton1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CloseButton1.BackgroundImage = CType(resources.GetObject("CloseButton1.BackgroundImage"), System.Drawing.Image)
        Me.CloseButton1.Cursor = System.Windows.Forms.Cursors.Hand
        Me.CloseButton1.Location = New System.Drawing.Point(1104, -1)
        Me.CloseButton1.Name = "CloseButton1"
        Me.CloseButton1.Size = New System.Drawing.Size(50, 50)
        Me.CloseButton1.TabIndex = 0
        Me.CloseButton1.TabStop = False
        '
        'btnDelete
        '
        Me.btnDelete.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnDelete.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnDelete.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDelete.ForeColor = System.Drawing.Color.White
        Me.btnDelete.Location = New System.Drawing.Point(770, 667)
        Me.btnDelete.Name = "btnDelete"
        Me.btnDelete.Size = New System.Drawing.Size(174, 66)
        Me.btnDelete.TabIndex = 15
        Me.btnDelete.Text = "Delete"
        Me.btnDelete.UseVisualStyleBackColor = True
        '
        'Timer1
        '
        Me.Timer1.Enabled = True
        Me.Timer1.Interval = 1000
        '
        'FoodOrdering
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.Green
        Me.ClientSize = New System.Drawing.Size(1153, 741)
        Me.Controls.Add(Me.btnDelete)
        Me.Controls.Add(Me.txtRemarks)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.tblMenuItem)
        Me.Controls.Add(Me.tblCategory)
        Me.Controls.Add(Me.btnCloseOrder)
        Me.Controls.Add(Me.lblTotal)
        Me.Controls.Add(Me.dgMenuOrdering)
        Me.Controls.Add(Me.txtSearch)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.CloseButton1)
        Me.DoubleBuffered = True
        Me.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ForeColor = System.Drawing.Color.White
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.Name = "FoodOrdering"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "FoodOrdering"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        CType(Me.dgMenuOrdering, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CloseButton1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents CloseButton1 As CommonControls.CloseButton
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents txtSearch As CommonControls.qTextBox
    Friend WithEvents dgMenuOrdering As CommonControls.qDataGridView
    Friend WithEvents lblTotal As System.Windows.Forms.Label
    Friend WithEvents btnCloseOrder As CommonControls.qButton
    Friend WithEvents tblCategory As CommonControls.qTableLayoutPanel
    Friend WithEvents tblMenuItem As CommonControls.qTableLayoutPanel
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents txtRemarks As CommonControls.qTextBox
    Friend WithEvents clmnID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents clmnName As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents clmnQTY As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents clmnTotal As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents clmnLocation As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents clmnPrice As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents clmnCost As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents clmnRemarks As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents clmnPrinter_Name As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents btnDelete As CommonControls.qButton
    Friend WithEvents Timer1 As System.Windows.Forms.Timer
End Class
