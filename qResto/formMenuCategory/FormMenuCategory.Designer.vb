<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormMenuCategory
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FormMenuCategory))
        Me.Label1 = New System.Windows.Forms.Label
        Me.Label2 = New System.Windows.Forms.Label
        Me.Label3 = New System.Windows.Forms.Label
        Me.dgMenuCategory = New System.Windows.Forms.DataGridView
        Me.clmnID = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.clmnName = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.clmnDescription = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.clmnFontColor = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.clmnBackColor = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.btnDelete = New CommonControls.qButton
        Me.btnSave = New CommonControls.qButton
        Me.txtSearch = New CommonControls.qTextBox
        Me.txtDescription = New CommonControls.qTextBox
        Me.txtname = New CommonControls.qTextBox
        Me.CloseButton1 = New CommonControls.CloseButton
        Me.pboxFontColor = New System.Windows.Forms.PictureBox
        Me.Label9 = New System.Windows.Forms.Label
        Me.pboxBackColor = New System.Windows.Forms.PictureBox
        Me.Label4 = New System.Windows.Forms.Label
        Me.pBoxImage = New System.Windows.Forms.PictureBox
        Me.btnBrowseImage = New System.Windows.Forms.Label
        Me.btnClearImage = New CommonControls.qButton
        CType(Me.dgMenuCategory, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CloseButton1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pboxFontColor, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pboxBackColor, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pBoxImage, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Segoe UI", 24.0!)
        Me.Label1.Location = New System.Drawing.Point(12, 9)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(239, 45)
        Me.Label1.TabIndex = 1
        Me.Label1.Text = "Menu Category"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(41, 82)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(55, 21)
        Me.Label2.TabIndex = 2
        Me.Label2.Text = "Name:"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(41, 118)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(92, 21)
        Me.Label3.TabIndex = 3
        Me.Label3.Text = "Description:"
        '
        'dgMenuCategory
        '
        Me.dgMenuCategory.AllowUserToAddRows = False
        Me.dgMenuCategory.AllowUserToDeleteRows = False
        Me.dgMenuCategory.AllowUserToResizeRows = False
        Me.dgMenuCategory.BackgroundColor = System.Drawing.Color.DarkGreen
        Me.dgMenuCategory.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgMenuCategory.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.clmnID, Me.clmnName, Me.clmnDescription, Me.clmnFontColor, Me.clmnBackColor})
        Me.dgMenuCategory.Location = New System.Drawing.Point(0, 308)
        Me.dgMenuCategory.Name = "dgMenuCategory"
        Me.dgMenuCategory.RowHeadersVisible = False
        Me.dgMenuCategory.RowTemplate.DefaultCellStyle.ForeColor = System.Drawing.Color.Black
        Me.dgMenuCategory.Size = New System.Drawing.Size(619, 238)
        Me.dgMenuCategory.TabIndex = 9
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
        'clmnDescription
        '
        Me.clmnDescription.DataPropertyName = "description"
        Me.clmnDescription.HeaderText = "Description"
        Me.clmnDescription.Name = "clmnDescription"
        Me.clmnDescription.ReadOnly = True
        Me.clmnDescription.Width = 200
        '
        'clmnFontColor
        '
        Me.clmnFontColor.DataPropertyName = "font_color"
        Me.clmnFontColor.HeaderText = "Font Color"
        Me.clmnFontColor.Name = "clmnFontColor"
        Me.clmnFontColor.ReadOnly = True
        '
        'clmnBackColor
        '
        Me.clmnBackColor.DataPropertyName = "back_color"
        Me.clmnBackColor.HeaderText = "Back Color"
        Me.clmnBackColor.Name = "clmnBackColor"
        Me.clmnBackColor.ReadOnly = True
        '
        'btnDelete
        '
        Me.btnDelete.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnDelete.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDelete.ForeColor = System.Drawing.Color.White
        Me.btnDelete.Location = New System.Drawing.Point(334, 227)
        Me.btnDelete.Name = "btnDelete"
        Me.btnDelete.Size = New System.Drawing.Size(100, 40)
        Me.btnDelete.TabIndex = 8
        Me.btnDelete.Text = "Delete"
        Me.btnDelete.UseVisualStyleBackColor = True
        '
        'btnSave
        '
        Me.btnSave.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSave.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSave.ForeColor = System.Drawing.Color.White
        Me.btnSave.Location = New System.Drawing.Point(217, 227)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(100, 40)
        Me.btnSave.TabIndex = 7
        Me.btnSave.Text = "Save"
        Me.btnSave.UseVisualStyleBackColor = True
        '
        'txtSearch
        '
        Me.txtSearch.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSearch.Location = New System.Drawing.Point(12, 273)
        Me.txtSearch.Name = "txtSearch"
        Me.txtSearch.Size = New System.Drawing.Size(595, 29)
        Me.txtSearch.TabIndex = 6
        '
        'txtDescription
        '
        Me.txtDescription.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtDescription.Location = New System.Drawing.Point(141, 115)
        Me.txtDescription.Name = "txtDescription"
        Me.txtDescription.Size = New System.Drawing.Size(200, 29)
        Me.txtDescription.TabIndex = 5
        '
        'txtname
        '
        Me.txtname.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtname.Location = New System.Drawing.Point(141, 79)
        Me.txtname.Name = "txtname"
        Me.txtname.Size = New System.Drawing.Size(200, 29)
        Me.txtname.TabIndex = 4
        '
        'CloseButton1
        '
        Me.CloseButton1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CloseButton1.BackgroundImage = CType(resources.GetObject("CloseButton1.BackgroundImage"), System.Drawing.Image)
        Me.CloseButton1.Cursor = System.Windows.Forms.Cursors.Hand
        Me.CloseButton1.Location = New System.Drawing.Point(569, 0)
        Me.CloseButton1.Name = "CloseButton1"
        Me.CloseButton1.Size = New System.Drawing.Size(50, 50)
        Me.CloseButton1.TabIndex = 0
        Me.CloseButton1.TabStop = False
        '
        'pboxFontColor
        '
        Me.pboxFontColor.Cursor = System.Windows.Forms.Cursors.Hand
        Me.pboxFontColor.Image = Global.MenuCategory.My.Resources.Resources.dropDown
        Me.pboxFontColor.Location = New System.Drawing.Point(141, 154)
        Me.pboxFontColor.Name = "pboxFontColor"
        Me.pboxFontColor.Size = New System.Drawing.Size(47, 43)
        Me.pboxFontColor.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.pboxFontColor.TabIndex = 22
        Me.pboxFontColor.TabStop = False
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Location = New System.Drawing.Point(41, 154)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(86, 21)
        Me.Label9.TabIndex = 21
        Me.Label9.Text = "Font Color:"
        '
        'pboxBackColor
        '
        Me.pboxBackColor.Cursor = System.Windows.Forms.Cursors.Hand
        Me.pboxBackColor.Image = Global.MenuCategory.My.Resources.Resources.dropDown
        Me.pboxBackColor.Location = New System.Drawing.Point(141, 203)
        Me.pboxBackColor.Name = "pboxBackColor"
        Me.pboxBackColor.Size = New System.Drawing.Size(47, 43)
        Me.pboxBackColor.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.pboxBackColor.TabIndex = 24
        Me.pboxBackColor.TabStop = False
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(41, 213)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(87, 21)
        Me.Label4.TabIndex = 23
        Me.Label4.Text = "Back Color:"
        '
        'pBoxImage
        '
        Me.pBoxImage.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.pBoxImage.Location = New System.Drawing.Point(369, 79)
        Me.pBoxImage.Name = "pBoxImage"
        Me.pBoxImage.Size = New System.Drawing.Size(120, 80)
        Me.pBoxImage.TabIndex = 26
        Me.pBoxImage.TabStop = False
        '
        'btnBrowseImage
        '
        Me.btnBrowseImage.AutoSize = True
        Me.btnBrowseImage.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnBrowseImage.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnBrowseImage.ForeColor = System.Drawing.Color.DodgerBlue
        Me.btnBrowseImage.Location = New System.Drawing.Point(365, 55)
        Me.btnBrowseImage.Name = "btnBrowseImage"
        Me.btnBrowseImage.Size = New System.Drawing.Size(108, 21)
        Me.btnBrowseImage.TabIndex = 25
        Me.btnBrowseImage.Text = "Browse Image"
        '
        'btnClearImage
        '
        Me.btnClearImage.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnClearImage.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnClearImage.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnClearImage.ForeColor = System.Drawing.Color.White
        Me.btnClearImage.Location = New System.Drawing.Point(369, 165)
        Me.btnClearImage.Name = "btnClearImage"
        Me.btnClearImage.Size = New System.Drawing.Size(120, 40)
        Me.btnClearImage.TabIndex = 43
        Me.btnClearImage.Text = "Clear Image"
        Me.btnClearImage.UseVisualStyleBackColor = True
        '
        'FormMenuCategory
        '
        Me.AcceptButton = Me.btnSave
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 21.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.DarkGreen
        Me.ClientSize = New System.Drawing.Size(619, 546)
        Me.Controls.Add(Me.btnClearImage)
        Me.Controls.Add(Me.pBoxImage)
        Me.Controls.Add(Me.btnBrowseImage)
        Me.Controls.Add(Me.pboxBackColor)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.pboxFontColor)
        Me.Controls.Add(Me.Label9)
        Me.Controls.Add(Me.dgMenuCategory)
        Me.Controls.Add(Me.btnDelete)
        Me.Controls.Add(Me.btnSave)
        Me.Controls.Add(Me.txtSearch)
        Me.Controls.Add(Me.txtDescription)
        Me.Controls.Add(Me.txtname)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.CloseButton1)
        Me.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ForeColor = System.Drawing.Color.White
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.Name = "FormMenuCategory"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "MenuCategory"
        CType(Me.dgMenuCategory, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CloseButton1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pboxFontColor, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pboxBackColor, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pBoxImage, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents CloseButton1 As CommonControls.CloseButton
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents txtname As CommonControls.qTextBox
    Friend WithEvents txtDescription As CommonControls.qTextBox
    Friend WithEvents txtSearch As CommonControls.qTextBox
    Friend WithEvents btnSave As CommonControls.qButton
    Friend WithEvents btnDelete As CommonControls.qButton
    Friend WithEvents dgMenuCategory As System.Windows.Forms.DataGridView
    Friend WithEvents pboxFontColor As System.Windows.Forms.PictureBox
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents pboxBackColor As System.Windows.Forms.PictureBox
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents pBoxImage As System.Windows.Forms.PictureBox
    Friend WithEvents btnBrowseImage As System.Windows.Forms.Label
    Friend WithEvents clmnID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents clmnName As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents clmnDescription As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents clmnFontColor As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents clmnBackColor As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents btnClearImage As CommonControls.qButton
End Class
