<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormMenuItem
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
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FormMenuItem))
        Me.Label1 = New System.Windows.Forms.Label
        Me.Label2 = New System.Windows.Forms.Label
        Me.Label3 = New System.Windows.Forms.Label
        Me.Label4 = New System.Windows.Forms.Label
        Me.Label5 = New System.Windows.Forms.Label
        Me.Label6 = New System.Windows.Forms.Label
        Me.Label7 = New System.Windows.Forms.Label
        Me.ddlCategory_id = New System.Windows.Forms.ComboBox
        Me.ddlLocation_id = New System.Windows.Forms.ComboBox
        Me.dgMenuItem = New System.Windows.Forms.DataGridView
        Me.clmnID = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.clmnCategoryName = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.clmnLocation = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.clmnUnitName = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.clmnName = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.clmnCost = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.clmnPrice = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.clmnDescription = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.clmncategory_id = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.clmnlocation_id = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.clmnunit_id = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.clmnFontColor = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.txtSearch = New CommonControls.qTextBox
        Me.btnDelete = New CommonControls.qButton
        Me.btnSave = New CommonControls.qButton
        Me.txtPrice = New CommonControls.qTextBoxNumeric
        Me.txtCost = New CommonControls.qTextBoxNumeric
        Me.txtDescription = New CommonControls.qTextBox
        Me.txtName = New CommonControls.qTextBox
        Me.CloseButton1 = New CommonControls.CloseButton
        Me.Label8 = New System.Windows.Forms.Label
        Me.ddlUnit_id = New System.Windows.Forms.ComboBox
        Me.Label9 = New System.Windows.Forms.Label
        Me.pboxFontColor = New System.Windows.Forms.PictureBox
        Me.btnBrowseImage = New System.Windows.Forms.Label
        Me.pBoxImage = New System.Windows.Forms.PictureBox
        Me.OpenFileDialog1 = New System.Windows.Forms.OpenFileDialog
        Me.btnClearImage = New CommonControls.qButton
        CType(Me.dgMenuItem, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CloseButton1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pboxFontColor, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pBoxImage, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Segoe UI", 24.0!)
        Me.Label1.Location = New System.Drawing.Point(-2, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(176, 45)
        Me.Label1.TabIndex = 1
        Me.Label1.Text = "Menu Item"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(39, 80)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(76, 21)
        Me.Label2.TabIndex = 2
        Me.Label2.Text = "Category:"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(39, 113)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(72, 21)
        Me.Label3.TabIndex = 3
        Me.Label3.Text = "Location:"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(39, 178)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(55, 21)
        Me.Label4.TabIndex = 4
        Me.Label4.Text = "Name:"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(354, 80)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(92, 21)
        Me.Label5.TabIndex = 5
        Me.Label5.Text = "Description:"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(354, 113)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(44, 21)
        Me.Label6.TabIndex = 6
        Me.Label6.Text = "Cost:"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(354, 148)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(47, 21)
        Me.Label7.TabIndex = 7
        Me.Label7.Text = "Price:"
        '
        'ddlCategory_id
        '
        Me.ddlCategory_id.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ddlCategory_id.FormattingEnabled = True
        Me.ddlCategory_id.Location = New System.Drawing.Point(121, 77)
        Me.ddlCategory_id.Name = "ddlCategory_id"
        Me.ddlCategory_id.Size = New System.Drawing.Size(227, 29)
        Me.ddlCategory_id.TabIndex = 8
        '
        'ddlLocation_id
        '
        Me.ddlLocation_id.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ddlLocation_id.FormattingEnabled = True
        Me.ddlLocation_id.Location = New System.Drawing.Point(121, 110)
        Me.ddlLocation_id.Name = "ddlLocation_id"
        Me.ddlLocation_id.Size = New System.Drawing.Size(227, 29)
        Me.ddlLocation_id.TabIndex = 9
        '
        'dgMenuItem
        '
        Me.dgMenuItem.AllowUserToAddRows = False
        Me.dgMenuItem.AllowUserToDeleteRows = False
        Me.dgMenuItem.AllowUserToResizeRows = False
        Me.dgMenuItem.BackgroundColor = System.Drawing.Color.DarkGreen
        Me.dgMenuItem.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgMenuItem.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.clmnID, Me.clmnCategoryName, Me.clmnLocation, Me.clmnUnitName, Me.clmnName, Me.clmnCost, Me.clmnPrice, Me.clmnDescription, Me.clmncategory_id, Me.clmnlocation_id, Me.clmnunit_id, Me.clmnFontColor})
        Me.dgMenuItem.Location = New System.Drawing.Point(-2, 321)
        Me.dgMenuItem.Name = "dgMenuItem"
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        DataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgMenuItem.RowHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.dgMenuItem.RowHeadersVisible = False
        Me.dgMenuItem.RowTemplate.DefaultCellStyle.ForeColor = System.Drawing.Color.Black
        Me.dgMenuItem.Size = New System.Drawing.Size(922, 268)
        Me.dgMenuItem.TabIndex = 17
        '
        'clmnID
        '
        Me.clmnID.DataPropertyName = "id"
        Me.clmnID.HeaderText = "ID"
        Me.clmnID.Name = "clmnID"
        Me.clmnID.ReadOnly = True
        Me.clmnID.Visible = False
        '
        'clmnCategoryName
        '
        Me.clmnCategoryName.DataPropertyName = "category_name"
        Me.clmnCategoryName.HeaderText = "Category"
        Me.clmnCategoryName.Name = "clmnCategoryName"
        Me.clmnCategoryName.ReadOnly = True
        '
        'clmnLocation
        '
        Me.clmnLocation.DataPropertyName = "location_name"
        Me.clmnLocation.HeaderText = "Location"
        Me.clmnLocation.Name = "clmnLocation"
        Me.clmnLocation.ReadOnly = True
        '
        'clmnUnitName
        '
        Me.clmnUnitName.DataPropertyName = "unit_name"
        Me.clmnUnitName.HeaderText = "Unit"
        Me.clmnUnitName.Name = "clmnUnitName"
        Me.clmnUnitName.ReadOnly = True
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
        Me.clmnCost.Width = 80
        '
        'clmnPrice
        '
        Me.clmnPrice.DataPropertyName = "price"
        Me.clmnPrice.HeaderText = "Price"
        Me.clmnPrice.Name = "clmnPrice"
        Me.clmnPrice.ReadOnly = True
        Me.clmnPrice.Width = 80
        '
        'clmnDescription
        '
        Me.clmnDescription.DataPropertyName = "description"
        Me.clmnDescription.HeaderText = "Description"
        Me.clmnDescription.Name = "clmnDescription"
        Me.clmnDescription.ReadOnly = True
        Me.clmnDescription.Width = 150
        '
        'clmncategory_id
        '
        Me.clmncategory_id.DataPropertyName = "category_id"
        Me.clmncategory_id.HeaderText = "category_id"
        Me.clmncategory_id.Name = "clmncategory_id"
        Me.clmncategory_id.ReadOnly = True
        Me.clmncategory_id.Visible = False
        '
        'clmnlocation_id
        '
        Me.clmnlocation_id.DataPropertyName = "location_id"
        Me.clmnlocation_id.HeaderText = "location_id"
        Me.clmnlocation_id.Name = "clmnlocation_id"
        Me.clmnlocation_id.ReadOnly = True
        Me.clmnlocation_id.Visible = False
        '
        'clmnunit_id
        '
        Me.clmnunit_id.DataPropertyName = "unit_id"
        Me.clmnunit_id.HeaderText = "unit_id"
        Me.clmnunit_id.Name = "clmnunit_id"
        Me.clmnunit_id.ReadOnly = True
        Me.clmnunit_id.Visible = False
        '
        'clmnFontColor
        '
        Me.clmnFontColor.DataPropertyName = "font_color"
        Me.clmnFontColor.HeaderText = "Font Color"
        Me.clmnFontColor.Name = "clmnFontColor"
        Me.clmnFontColor.ReadOnly = True
        '
        'txtSearch
        '
        Me.txtSearch.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSearch.Location = New System.Drawing.Point(12, 286)
        Me.txtSearch.Name = "txtSearch"
        Me.txtSearch.Size = New System.Drawing.Size(896, 29)
        Me.txtSearch.TabIndex = 17
        '
        'btnDelete
        '
        Me.btnDelete.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnDelete.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDelete.ForeColor = System.Drawing.Color.White
        Me.btnDelete.Location = New System.Drawing.Point(437, 240)
        Me.btnDelete.Name = "btnDelete"
        Me.btnDelete.Size = New System.Drawing.Size(100, 40)
        Me.btnDelete.TabIndex = 16
        Me.btnDelete.Text = "Delete"
        Me.btnDelete.UseVisualStyleBackColor = True
        '
        'btnSave
        '
        Me.btnSave.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSave.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSave.ForeColor = System.Drawing.Color.White
        Me.btnSave.Location = New System.Drawing.Point(319, 240)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(100, 40)
        Me.btnSave.TabIndex = 15
        Me.btnSave.Text = "Save"
        Me.btnSave.UseVisualStyleBackColor = True
        '
        'txtPrice
        '
        Me.txtPrice.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPrice.Location = New System.Drawing.Point(452, 145)
        Me.txtPrice.Name = "txtPrice"
        Me.txtPrice.Size = New System.Drawing.Size(211, 29)
        Me.txtPrice.TabIndex = 14
        '
        'txtCost
        '
        Me.txtCost.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCost.Location = New System.Drawing.Point(452, 110)
        Me.txtCost.Name = "txtCost"
        Me.txtCost.Size = New System.Drawing.Size(211, 29)
        Me.txtCost.TabIndex = 13
        '
        'txtDescription
        '
        Me.txtDescription.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtDescription.Location = New System.Drawing.Point(452, 77)
        Me.txtDescription.Name = "txtDescription"
        Me.txtDescription.Size = New System.Drawing.Size(211, 29)
        Me.txtDescription.TabIndex = 12
        '
        'txtName
        '
        Me.txtName.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtName.Location = New System.Drawing.Point(121, 175)
        Me.txtName.Name = "txtName"
        Me.txtName.Size = New System.Drawing.Size(227, 29)
        Me.txtName.TabIndex = 11
        '
        'CloseButton1
        '
        Me.CloseButton1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CloseButton1.BackgroundImage = CType(resources.GetObject("CloseButton1.BackgroundImage"), System.Drawing.Image)
        Me.CloseButton1.Cursor = System.Windows.Forms.Cursors.Hand
        Me.CloseButton1.Location = New System.Drawing.Point(870, 0)
        Me.CloseButton1.Name = "CloseButton1"
        Me.CloseButton1.Size = New System.Drawing.Size(50, 50)
        Me.CloseButton1.TabIndex = 0
        Me.CloseButton1.TabStop = False
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(39, 145)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(42, 21)
        Me.Label8.TabIndex = 18
        Me.Label8.Text = "Unit:"
        '
        'ddlUnit_id
        '
        Me.ddlUnit_id.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ddlUnit_id.FormattingEnabled = True
        Me.ddlUnit_id.Location = New System.Drawing.Point(121, 142)
        Me.ddlUnit_id.Name = "ddlUnit_id"
        Me.ddlUnit_id.Size = New System.Drawing.Size(227, 29)
        Me.ddlUnit_id.TabIndex = 10
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Location = New System.Drawing.Point(354, 183)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(86, 21)
        Me.Label9.TabIndex = 19
        Me.Label9.Text = "Font Color:"
        '
        'pboxFontColor
        '
        Me.pboxFontColor.Cursor = System.Windows.Forms.Cursors.Hand
        Me.pboxFontColor.Image = Global.MenuItem.My.Resources.Resources.dropDown
        Me.pboxFontColor.Location = New System.Drawing.Point(452, 180)
        Me.pboxFontColor.Name = "pboxFontColor"
        Me.pboxFontColor.Size = New System.Drawing.Size(47, 43)
        Me.pboxFontColor.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.pboxFontColor.TabIndex = 20
        Me.pboxFontColor.TabStop = False
        '
        'btnBrowseImage
        '
        Me.btnBrowseImage.AutoSize = True
        Me.btnBrowseImage.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnBrowseImage.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnBrowseImage.ForeColor = System.Drawing.Color.DodgerBlue
        Me.btnBrowseImage.Location = New System.Drawing.Point(671, 53)
        Me.btnBrowseImage.Name = "btnBrowseImage"
        Me.btnBrowseImage.Size = New System.Drawing.Size(108, 21)
        Me.btnBrowseImage.TabIndex = 21
        Me.btnBrowseImage.Text = "Browse Image"
        '
        'pBoxImage
        '
        Me.pBoxImage.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.pBoxImage.Location = New System.Drawing.Point(675, 77)
        Me.pBoxImage.Name = "pBoxImage"
        Me.pBoxImage.Size = New System.Drawing.Size(120, 80)
        Me.pBoxImage.TabIndex = 22
        Me.pBoxImage.TabStop = False
        '
        'OpenFileDialog1
        '
        Me.OpenFileDialog1.FileName = "OpenFileDialog1"
        '
        'btnClearImage
        '
        Me.btnClearImage.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnClearImage.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnClearImage.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnClearImage.ForeColor = System.Drawing.Color.White
        Me.btnClearImage.Location = New System.Drawing.Point(675, 163)
        Me.btnClearImage.Name = "btnClearImage"
        Me.btnClearImage.Size = New System.Drawing.Size(120, 40)
        Me.btnClearImage.TabIndex = 43
        Me.btnClearImage.Text = "Clear Image"
        Me.btnClearImage.UseVisualStyleBackColor = True
        '
        'FormMenuItem
        '
        Me.AcceptButton = Me.btnSave
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 21.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.DarkGreen
        Me.ClientSize = New System.Drawing.Size(920, 590)
        Me.Controls.Add(Me.btnClearImage)
        Me.Controls.Add(Me.pBoxImage)
        Me.Controls.Add(Me.btnBrowseImage)
        Me.Controls.Add(Me.pboxFontColor)
        Me.Controls.Add(Me.Label9)
        Me.Controls.Add(Me.ddlUnit_id)
        Me.Controls.Add(Me.Label8)
        Me.Controls.Add(Me.dgMenuItem)
        Me.Controls.Add(Me.txtSearch)
        Me.Controls.Add(Me.btnDelete)
        Me.Controls.Add(Me.btnSave)
        Me.Controls.Add(Me.txtPrice)
        Me.Controls.Add(Me.txtCost)
        Me.Controls.Add(Me.txtDescription)
        Me.Controls.Add(Me.txtName)
        Me.Controls.Add(Me.ddlLocation_id)
        Me.Controls.Add(Me.ddlCategory_id)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.CloseButton1)
        Me.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.ForeColor = System.Drawing.Color.White
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.Name = "FormMenuItem"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "MenuItem"
        CType(Me.dgMenuItem, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CloseButton1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pboxFontColor, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pBoxImage, System.ComponentModel.ISupportInitialize).EndInit()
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
    Friend WithEvents ddlCategory_id As System.Windows.Forms.ComboBox
    Friend WithEvents ddlLocation_id As System.Windows.Forms.ComboBox
    Friend WithEvents txtName As CommonControls.qTextBox
    Friend WithEvents txtDescription As CommonControls.qTextBox
    Friend WithEvents txtCost As CommonControls.qTextBoxNumeric
    Friend WithEvents txtPrice As CommonControls.qTextBoxNumeric
    Friend WithEvents btnSave As CommonControls.qButton
    Friend WithEvents btnDelete As CommonControls.qButton
    Friend WithEvents txtSearch As CommonControls.qTextBox
    Friend WithEvents dgMenuItem As System.Windows.Forms.DataGridView
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents ddlUnit_id As System.Windows.Forms.ComboBox
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents pboxFontColor As System.Windows.Forms.PictureBox
    Friend WithEvents btnBrowseImage As System.Windows.Forms.Label
    Friend WithEvents pBoxImage As System.Windows.Forms.PictureBox
    Friend WithEvents OpenFileDialog1 As System.Windows.Forms.OpenFileDialog
    Friend WithEvents btnClearImage As CommonControls.qButton
    Friend WithEvents clmnID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents clmnCategoryName As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents clmnLocation As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents clmnUnitName As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents clmnName As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents clmnCost As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents clmnPrice As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents clmnDescription As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents clmncategory_id As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents clmnlocation_id As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents clmnunit_id As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents clmnFontColor As System.Windows.Forms.DataGridViewTextBoxColumn
End Class
