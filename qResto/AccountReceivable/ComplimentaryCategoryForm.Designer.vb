<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ComplimentaryCategoryForm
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(ComplimentaryCategoryForm))
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.dgComplimentaryCategory = New CommonControls.qDataGridView()
        Me.clmnID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.clmnName = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.clmnDescription = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.txtSearch = New CommonControls.qTextBox()
        Me.btnDelete = New CommonControls.qButton()
        Me.btnSave = New CommonControls.qButton()
        Me.txtDescription = New CommonControls.qTextBox()
        Me.txtName = New CommonControls.qTextBox()
        Me.CloseButton1 = New CommonControls.CloseButton()
        CType(Me.dgComplimentaryCategory, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CloseButton1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.ForeColor = System.Drawing.Color.White
        Me.Label3.Location = New System.Drawing.Point(40, 113)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(63, 13)
        Me.Label3.TabIndex = 13
        Me.Label3.Text = "Description:"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.ForeColor = System.Drawing.Color.White
        Me.Label2.Location = New System.Drawing.Point(40, 76)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(38, 13)
        Me.Label2.TabIndex = 12
        Me.Label2.Text = "Name:"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Segoe UI", 20.0!)
        Me.Label1.ForeColor = System.Drawing.Color.White
        Me.Label1.Location = New System.Drawing.Point(12, 9)
        Me.Label1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(315, 37)
        Me.Label1.TabIndex = 11
        Me.Label1.Text = "Complimentary Category"
        '
        'dgComplimentaryCategory
        '
        Me.dgComplimentaryCategory.AllowUserToAddRows = False
        Me.dgComplimentaryCategory.AllowUserToDeleteRows = False
        Me.dgComplimentaryCategory.AllowUserToResizeRows = False
        Me.dgComplimentaryCategory.BackgroundColor = System.Drawing.Color.DarkGreen
        Me.dgComplimentaryCategory.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgComplimentaryCategory.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.clmnID, Me.clmnName, Me.clmnDescription})
        Me.dgComplimentaryCategory.Location = New System.Drawing.Point(1, 276)
        Me.dgComplimentaryCategory.Name = "dgComplimentaryCategory"
        Me.dgComplimentaryCategory.RowHeadersVisible = False
        Me.dgComplimentaryCategory.RowTemplate.DefaultCellStyle.ForeColor = System.Drawing.Color.Black
        Me.dgComplimentaryCategory.Size = New System.Drawing.Size(521, 237)
        Me.dgComplimentaryCategory.TabIndex = 19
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
        Me.clmnDescription.Width = 300
        '
        'txtSearch
        '
        Me.txtSearch.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSearch.Location = New System.Drawing.Point(11, 241)
        Me.txtSearch.Name = "txtSearch"
        Me.txtSearch.Size = New System.Drawing.Size(499, 29)
        Me.txtSearch.TabIndex = 18
        '
        'btnDelete
        '
        Me.btnDelete.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnDelete.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDelete.ForeColor = System.Drawing.Color.White
        Me.btnDelete.Location = New System.Drawing.Point(258, 195)
        Me.btnDelete.Name = "btnDelete"
        Me.btnDelete.Size = New System.Drawing.Size(100, 40)
        Me.btnDelete.TabIndex = 17
        Me.btnDelete.Text = "Delete"
        Me.btnDelete.UseVisualStyleBackColor = True
        '
        'btnSave
        '
        Me.btnSave.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSave.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSave.ForeColor = System.Drawing.Color.White
        Me.btnSave.Location = New System.Drawing.Point(152, 195)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(100, 40)
        Me.btnSave.TabIndex = 16
        Me.btnSave.Text = "Save"
        Me.btnSave.UseVisualStyleBackColor = True
        '
        'txtDescription
        '
        Me.txtDescription.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtDescription.Location = New System.Drawing.Point(152, 110)
        Me.txtDescription.Multiline = True
        Me.txtDescription.Name = "txtDescription"
        Me.txtDescription.Size = New System.Drawing.Size(200, 79)
        Me.txtDescription.TabIndex = 15
        '
        'txtName
        '
        Me.txtName.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtName.Location = New System.Drawing.Point(152, 73)
        Me.txtName.Name = "txtName"
        Me.txtName.Size = New System.Drawing.Size(200, 29)
        Me.txtName.TabIndex = 14
        '
        'CloseButton1
        '
        Me.CloseButton1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CloseButton1.BackgroundImage = CType(resources.GetObject("CloseButton1.BackgroundImage"), System.Drawing.Image)
        Me.CloseButton1.Cursor = System.Windows.Forms.Cursors.Hand
        Me.CloseButton1.Location = New System.Drawing.Point(472, -1)
        Me.CloseButton1.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.CloseButton1.Name = "CloseButton1"
        Me.CloseButton1.Size = New System.Drawing.Size(50, 50)
        Me.CloseButton1.TabIndex = 10
        Me.CloseButton1.TabStop = False
        '
        'ComplimentaryCategoryForm
        '
        Me.AcceptButton = Me.btnSave
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.DarkGreen
        Me.ClientSize = New System.Drawing.Size(523, 513)
        Me.Controls.Add(Me.dgComplimentaryCategory)
        Me.Controls.Add(Me.txtSearch)
        Me.Controls.Add(Me.btnDelete)
        Me.Controls.Add(Me.btnSave)
        Me.Controls.Add(Me.txtDescription)
        Me.Controls.Add(Me.txtName)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.CloseButton1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "ComplimentaryCategoryForm"
        Me.Text = "ComplimentaryCategoryForm"
        CType(Me.dgComplimentaryCategory, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CloseButton1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents dgComplimentaryCategory As CommonControls.qDataGridView
    Friend WithEvents clmnID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents clmnName As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents clmnDescription As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents txtSearch As CommonControls.qTextBox
    Friend WithEvents btnDelete As CommonControls.qButton
    Friend WithEvents btnSave As CommonControls.qButton
    Friend WithEvents txtDescription As CommonControls.qTextBox
    Friend WithEvents txtName As CommonControls.qTextBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents CloseButton1 As CommonControls.CloseButton
End Class
