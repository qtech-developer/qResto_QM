<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ComplimentaryCodesForm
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(ComplimentaryCodesForm))
        Me.CloseButton1 = New CommonControls.CloseButton()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.CodeQTextBox = New CommonControls.qTextBox()
        Me.QTextBox2 = New CommonControls.qTextBox()
        Me.QTextBox3 = New CommonControls.qTextBox()
        Me.QTextBox4 = New CommonControls.qTextBox()
        Me.txtSearch = New CommonControls.qTextBox()
        Me.btnDelete = New CommonControls.qButton()
        Me.btnSave = New CommonControls.qButton()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.ComboBox1 = New System.Windows.Forms.ComboBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.Panel4 = New System.Windows.Forms.Panel()
        Me.dgComplimentaryCode = New CommonControls.qDataGridView()
        Me.clmnID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.clmnCategory = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.clmnCode = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.clmnName = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.clmnCompany = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.clmnRemarks = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.clmnCategoryId = New System.Windows.Forms.DataGridViewTextBoxColumn()
        CType(Me.CloseButton1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        Me.Panel2.SuspendLayout()
        Me.Panel3.SuspendLayout()
        Me.Panel4.SuspendLayout()
        CType(Me.dgComplimentaryCode, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'CloseButton1
        '
        Me.CloseButton1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CloseButton1.BackgroundImage = CType(resources.GetObject("CloseButton1.BackgroundImage"), System.Drawing.Image)
        Me.CloseButton1.Cursor = System.Windows.Forms.Cursors.Hand
        Me.CloseButton1.Location = New System.Drawing.Point(603, 3)
        Me.CloseButton1.Name = "CloseButton1"
        Me.CloseButton1.Size = New System.Drawing.Size(50, 50)
        Me.CloseButton1.TabIndex = 0
        Me.CloseButton1.TabStop = False
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Verdana", 18.0!)
        Me.Label1.Location = New System.Drawing.Point(3, 3)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(276, 29)
        Me.Label1.TabIndex = 1
        Me.Label1.Text = "Complimentary Codes"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(15, 51)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(42, 13)
        Me.Label2.TabIndex = 2
        Me.Label2.Text = "Code:"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(15, 80)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(45, 13)
        Me.Label3.TabIndex = 3
        Me.Label3.Text = "Name:"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(15, 121)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(67, 13)
        Me.Label4.TabIndex = 4
        Me.Label4.Text = "Company:"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(15, 156)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(63, 13)
        Me.Label5.TabIndex = 5
        Me.Label5.Text = "Remarks:"
        '
        'CodeQTextBox
        '
        Me.CodeQTextBox.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CodeQTextBox.Location = New System.Drawing.Point(96, 42)
        Me.CodeQTextBox.Name = "CodeQTextBox"
        Me.CodeQTextBox.Size = New System.Drawing.Size(241, 29)
        Me.CodeQTextBox.TabIndex = 6
        '
        'QTextBox2
        '
        Me.QTextBox2.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.QTextBox2.Location = New System.Drawing.Point(96, 77)
        Me.QTextBox2.Name = "QTextBox2"
        Me.QTextBox2.Size = New System.Drawing.Size(241, 29)
        Me.QTextBox2.TabIndex = 7
        '
        'QTextBox3
        '
        Me.QTextBox3.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.QTextBox3.Location = New System.Drawing.Point(96, 112)
        Me.QTextBox3.Name = "QTextBox3"
        Me.QTextBox3.Size = New System.Drawing.Size(241, 29)
        Me.QTextBox3.TabIndex = 8
        '
        'QTextBox4
        '
        Me.QTextBox4.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.QTextBox4.Location = New System.Drawing.Point(96, 147)
        Me.QTextBox4.Name = "QTextBox4"
        Me.QTextBox4.Size = New System.Drawing.Size(241, 29)
        Me.QTextBox4.TabIndex = 9
        '
        'txtSearch
        '
        Me.txtSearch.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSearch.Location = New System.Drawing.Point(12, 6)
        Me.txtSearch.Name = "txtSearch"
        Me.txtSearch.Size = New System.Drawing.Size(632, 29)
        Me.txtSearch.TabIndex = 22
        '
        'btnDelete
        '
        Me.btnDelete.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnDelete.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDelete.ForeColor = System.Drawing.Color.White
        Me.btnDelete.Location = New System.Drawing.Point(203, 183)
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
        Me.btnSave.Location = New System.Drawing.Point(96, 182)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(100, 40)
        Me.btnSave.TabIndex = 20
        Me.btnSave.Text = "Save"
        Me.btnSave.UseVisualStyleBackColor = True
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.CloseButton1)
        Me.Panel1.Controls.Add(Me.Label1)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(656, 58)
        Me.Panel1.TabIndex = 23
        '
        'Panel2
        '
        Me.Panel2.Controls.Add(Me.ComboBox1)
        Me.Panel2.Controls.Add(Me.Label6)
        Me.Panel2.Controls.Add(Me.Label2)
        Me.Panel2.Controls.Add(Me.Label3)
        Me.Panel2.Controls.Add(Me.Label4)
        Me.Panel2.Controls.Add(Me.btnDelete)
        Me.Panel2.Controls.Add(Me.Label5)
        Me.Panel2.Controls.Add(Me.btnSave)
        Me.Panel2.Controls.Add(Me.CodeQTextBox)
        Me.Panel2.Controls.Add(Me.QTextBox4)
        Me.Panel2.Controls.Add(Me.QTextBox2)
        Me.Panel2.Controls.Add(Me.QTextBox3)
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel2.Location = New System.Drawing.Point(0, 58)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(656, 238)
        Me.Panel2.TabIndex = 24
        '
        'ComboBox1
        '
        Me.ComboBox1.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ComboBox1.FormattingEnabled = True
        Me.ComboBox1.Items.AddRange(New Object() {"BOSS", "FUNCTION CHARGE", "ROOM CHARGE"})
        Me.ComboBox1.Location = New System.Drawing.Point(96, 8)
        Me.ComboBox1.Name = "ComboBox1"
        Me.ComboBox1.Size = New System.Drawing.Size(241, 29)
        Me.ComboBox1.TabIndex = 23
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(15, 17)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(65, 13)
        Me.Label6.TabIndex = 22
        Me.Label6.Text = "Category:"
        '
        'Panel3
        '
        Me.Panel3.Controls.Add(Me.txtSearch)
        Me.Panel3.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel3.Location = New System.Drawing.Point(0, 296)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(656, 44)
        Me.Panel3.TabIndex = 25
        '
        'Panel4
        '
        Me.Panel4.Controls.Add(Me.dgComplimentaryCode)
        Me.Panel4.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel4.Location = New System.Drawing.Point(0, 340)
        Me.Panel4.Name = "Panel4"
        Me.Panel4.Size = New System.Drawing.Size(656, 322)
        Me.Panel4.TabIndex = 26
        '
        'dgComplimentaryCode
        '
        Me.dgComplimentaryCode.AllowUserToAddRows = False
        Me.dgComplimentaryCode.AllowUserToDeleteRows = False
        Me.dgComplimentaryCode.AllowUserToResizeRows = False
        Me.dgComplimentaryCode.BackgroundColor = System.Drawing.Color.DarkGreen
        Me.dgComplimentaryCode.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgComplimentaryCode.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.clmnID, Me.clmnCategory, Me.clmnCode, Me.clmnName, Me.clmnCompany, Me.clmnRemarks, Me.clmnCategoryId})
        Me.dgComplimentaryCode.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgComplimentaryCode.Location = New System.Drawing.Point(0, 0)
        Me.dgComplimentaryCode.Name = "dgComplimentaryCode"
        Me.dgComplimentaryCode.RowHeadersVisible = False
        Me.dgComplimentaryCode.RowTemplate.DefaultCellStyle.ForeColor = System.Drawing.Color.Black
        Me.dgComplimentaryCode.Size = New System.Drawing.Size(656, 322)
        Me.dgComplimentaryCode.TabIndex = 21
        '
        'clmnID
        '
        Me.clmnID.DataPropertyName = "id"
        Me.clmnID.HeaderText = "ID"
        Me.clmnID.Name = "clmnID"
        Me.clmnID.ReadOnly = True
        Me.clmnID.Visible = False
        '
        'clmnCategory
        '
        Me.clmnCategory.DataPropertyName = "category_name"
        Me.clmnCategory.HeaderText = "Category"
        Me.clmnCategory.Name = "clmnCategory"
        Me.clmnCategory.ReadOnly = True
        '
        'clmnCode
        '
        Me.clmnCode.DataPropertyName = "code"
        Me.clmnCode.HeaderText = "Code"
        Me.clmnCode.Name = "clmnCode"
        Me.clmnCode.ReadOnly = True
        '
        'clmnName
        '
        Me.clmnName.DataPropertyName = "name"
        Me.clmnName.HeaderText = "Name"
        Me.clmnName.Name = "clmnName"
        Me.clmnName.ReadOnly = True
        Me.clmnName.Width = 200
        '
        'clmnCompany
        '
        Me.clmnCompany.DataPropertyName = "company"
        Me.clmnCompany.HeaderText = "Company"
        Me.clmnCompany.Name = "clmnCompany"
        Me.clmnCompany.ReadOnly = True
        Me.clmnCompany.Width = 200
        '
        'clmnRemarks
        '
        Me.clmnRemarks.DataPropertyName = "remarks"
        Me.clmnRemarks.HeaderText = "Remarks"
        Me.clmnRemarks.Name = "clmnRemarks"
        Me.clmnRemarks.ReadOnly = True
        Me.clmnRemarks.Width = 200
        '
        'clmnCategoryId
        '
        Me.clmnCategoryId.DataPropertyName = "category_id"
        Me.clmnCategoryId.HeaderText = "CategoryId"
        Me.clmnCategoryId.Name = "clmnCategoryId"
        Me.clmnCategoryId.ReadOnly = True
        Me.clmnCategoryId.Visible = False
        '
        'ComplimentaryCodesForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.DarkGreen
        Me.ClientSize = New System.Drawing.Size(656, 662)
        Me.Controls.Add(Me.Panel4)
        Me.Controls.Add(Me.Panel3)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.Panel1)
        Me.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ForeColor = System.Drawing.Color.White
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "ComplimentaryCodesForm"
        Me.Text = "ComplimentaryCodesForm"
        CType(Me.CloseButton1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        Me.Panel3.ResumeLayout(False)
        Me.Panel3.PerformLayout()
        Me.Panel4.ResumeLayout(False)
        CType(Me.dgComplimentaryCode, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents CloseButton1 As CommonControls.CloseButton
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents CodeQTextBox As CommonControls.qTextBox
    Friend WithEvents QTextBox2 As CommonControls.qTextBox
    Friend WithEvents QTextBox3 As CommonControls.qTextBox
    Friend WithEvents QTextBox4 As CommonControls.qTextBox
    Friend WithEvents txtSearch As CommonControls.qTextBox
    Friend WithEvents btnDelete As CommonControls.qButton
    Friend WithEvents btnSave As CommonControls.qButton
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents Panel3 As System.Windows.Forms.Panel
    Friend WithEvents Panel4 As System.Windows.Forms.Panel
    Friend WithEvents dgComplimentaryCode As CommonControls.qDataGridView
    Friend WithEvents ComboBox1 As System.Windows.Forms.ComboBox
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents clmnCategoryId As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents clmnRemarks As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents clmnCompany As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents clmnName As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents clmnCode As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents clmnCategory As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents clmnID As System.Windows.Forms.DataGridViewTextBoxColumn
End Class
