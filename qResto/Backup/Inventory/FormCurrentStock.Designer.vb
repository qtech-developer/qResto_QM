<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormCurrentStock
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FormCurrentStock))
        Me.CloseButton1 = New CommonControls.CloseButton
        Me.Label1 = New System.Windows.Forms.Label
        Me.QTextBox1 = New CommonControls.qTextBox
        Me.Label2 = New System.Windows.Forms.Label
        Me.QDataGridView1 = New CommonControls.qDataGridView
        Me.clmnName = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.clmnCost = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.clmnPhysicalCount = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.clmnStock = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.clmnDifference = New System.Windows.Forms.DataGridViewTextBoxColumn
        CType(Me.CloseButton1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.QDataGridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'CloseButton1
        '
        Me.CloseButton1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CloseButton1.BackgroundImage = CType(resources.GetObject("CloseButton1.BackgroundImage"), System.Drawing.Image)
        Me.CloseButton1.Cursor = System.Windows.Forms.Cursors.Hand
        Me.CloseButton1.Location = New System.Drawing.Point(694, 0)
        Me.CloseButton1.Name = "CloseButton1"
        Me.CloseButton1.Size = New System.Drawing.Size(50, 50)
        Me.CloseButton1.TabIndex = 0
        Me.CloseButton1.TabStop = False
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Segoe UI", 24.0!)
        Me.Label1.Location = New System.Drawing.Point(4, 4)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(213, 45)
        Me.Label1.TabIndex = 1
        Me.Label1.Text = "Current Stock"
        '
        'QTextBox1
        '
        Me.QTextBox1.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.QTextBox1.Location = New System.Drawing.Point(12, 85)
        Me.QTextBox1.Name = "QTextBox1"
        Me.QTextBox1.Size = New System.Drawing.Size(720, 29)
        Me.QTextBox1.TabIndex = 2
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(12, 49)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(57, 21)
        Me.Label2.TabIndex = 3
        Me.Label2.Text = "Search"
        '
        'QDataGridView1
        '
        Me.QDataGridView1.AllowUserToAddRows = False
        Me.QDataGridView1.AllowUserToDeleteRows = False
        Me.QDataGridView1.AllowUserToResizeRows = False
        Me.QDataGridView1.BackgroundColor = System.Drawing.Color.DarkGreen
        Me.QDataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.QDataGridView1.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.clmnName, Me.clmnCost, Me.clmnPhysicalCount, Me.clmnStock, Me.clmnDifference})
        Me.QDataGridView1.Location = New System.Drawing.Point(-1, 120)
        Me.QDataGridView1.Name = "QDataGridView1"
        Me.QDataGridView1.RowHeadersVisible = False
        Me.QDataGridView1.RowTemplate.DefaultCellStyle.ForeColor = System.Drawing.Color.Black
        Me.QDataGridView1.Size = New System.Drawing.Size(745, 387)
        Me.QDataGridView1.TabIndex = 4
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
        'clmnPhysicalCount
        '
        Me.clmnPhysicalCount.DataPropertyName = "physical_count"
        Me.clmnPhysicalCount.HeaderText = "Physical Count"
        Me.clmnPhysicalCount.Name = "clmnPhysicalCount"
        Me.clmnPhysicalCount.ReadOnly = True
        Me.clmnPhysicalCount.Width = 150
        '
        'clmnStock
        '
        Me.clmnStock.DataPropertyName = "stock"
        Me.clmnStock.HeaderText = "Stock"
        Me.clmnStock.Name = "clmnStock"
        Me.clmnStock.ReadOnly = True
        Me.clmnStock.Width = 120
        '
        'clmnDifference
        '
        Me.clmnDifference.DataPropertyName = "difference"
        Me.clmnDifference.HeaderText = "Difference"
        Me.clmnDifference.Name = "clmnDifference"
        Me.clmnDifference.ReadOnly = True
        Me.clmnDifference.Width = 120
        '
        'FormCurrentStock
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 21.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.DarkGreen
        Me.ClientSize = New System.Drawing.Size(744, 507)
        Me.Controls.Add(Me.QDataGridView1)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.QTextBox1)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.CloseButton1)
        Me.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ForeColor = System.Drawing.Color.White
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.Name = "FormCurrentStock"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "FormCurrentStock"
        CType(Me.CloseButton1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.QDataGridView1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents CloseButton1 As CommonControls.CloseButton
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents QTextBox1 As CommonControls.qTextBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents QDataGridView1 As CommonControls.qDataGridView
    Friend WithEvents clmnName As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents clmnCost As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents clmnPhysicalCount As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents clmnStock As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents clmnDifference As System.Windows.Forms.DataGridViewTextBoxColumn
End Class
