<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormStarMallSalesReport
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FormStarMallSalesReport))
        Me.Label1 = New System.Windows.Forms.Label
        Me.CloseButton1 = New CommonControls.CloseButton
        Me.Label2 = New System.Windows.Forms.Label
        Me.txtStartDate = New System.Windows.Forms.DateTimePicker
        Me.btnSaveFile = New CommonControls.qButton
        Me.QDataGridView1 = New CommonControls.qDataGridView
        Me.clmnID = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.clmnCutoffDate = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.clmnDateUploaded = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.clmnUser = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.txtSearch = New CommonControls.qTextBox
        Me.txtEndDate = New System.Windows.Forms.DateTimePicker
        Me.Label3 = New System.Windows.Forms.Label
        CType(Me.CloseButton1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.QDataGridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Segoe UI", 24.0!)
        Me.Label1.Location = New System.Drawing.Point(3, 5)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(194, 45)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = " Mall Report"
        '
        'CloseButton1
        '
        Me.CloseButton1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CloseButton1.BackgroundImage = CType(resources.GetObject("CloseButton1.BackgroundImage"), System.Drawing.Image)
        Me.CloseButton1.Cursor = System.Windows.Forms.Cursors.Hand
        Me.CloseButton1.Location = New System.Drawing.Point(451, 0)
        Me.CloseButton1.Name = "CloseButton1"
        Me.CloseButton1.Size = New System.Drawing.Size(50, 50)
        Me.CloseButton1.TabIndex = 1
        Me.CloseButton1.TabStop = False
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(53, 68)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(81, 21)
        Me.Label2.TabIndex = 2
        Me.Label2.Text = "Start Date:"
        '
        'txtStartDate
        '
        Me.txtStartDate.CustomFormat = "MM/dd/yyyy"
        Me.txtStartDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.txtStartDate.Location = New System.Drawing.Point(140, 62)
        Me.txtStartDate.Name = "txtStartDate"
        Me.txtStartDate.Size = New System.Drawing.Size(141, 29)
        Me.txtStartDate.TabIndex = 3
        '
        'btnSaveFile
        '
        Me.btnSaveFile.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnSaveFile.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSaveFile.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSaveFile.ForeColor = System.Drawing.Color.White
        Me.btnSaveFile.Location = New System.Drawing.Point(140, 132)
        Me.btnSaveFile.Name = "btnSaveFile"
        Me.btnSaveFile.Size = New System.Drawing.Size(100, 40)
        Me.btnSaveFile.TabIndex = 4
        Me.btnSaveFile.Text = "Save File"
        Me.btnSaveFile.UseVisualStyleBackColor = True
        '
        'QDataGridView1
        '
        Me.QDataGridView1.AllowUserToAddRows = False
        Me.QDataGridView1.AllowUserToDeleteRows = False
        Me.QDataGridView1.AllowUserToResizeRows = False
        Me.QDataGridView1.BackgroundColor = System.Drawing.Color.DarkGreen
        Me.QDataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.QDataGridView1.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.clmnID, Me.clmnCutoffDate, Me.clmnDateUploaded, Me.clmnUser})
        Me.QDataGridView1.Location = New System.Drawing.Point(1, 224)
        Me.QDataGridView1.Name = "QDataGridView1"
        Me.QDataGridView1.RowHeadersVisible = False
        Me.QDataGridView1.RowTemplate.DefaultCellStyle.ForeColor = System.Drawing.Color.Black
        Me.QDataGridView1.Size = New System.Drawing.Size(500, 269)
        Me.QDataGridView1.TabIndex = 5
        '
        'clmnID
        '
        Me.clmnID.DataPropertyName = "id"
        Me.clmnID.HeaderText = "ID"
        Me.clmnID.Name = "clmnID"
        Me.clmnID.ReadOnly = True
        Me.clmnID.Visible = False
        '
        'clmnCutoffDate
        '
        Me.clmnCutoffDate.DataPropertyName = "cutoff_date"
        Me.clmnCutoffDate.HeaderText = "Cutoff Date"
        Me.clmnCutoffDate.Name = "clmnCutoffDate"
        Me.clmnCutoffDate.ReadOnly = True
        Me.clmnCutoffDate.Width = 120
        '
        'clmnDateUploaded
        '
        Me.clmnDateUploaded.DataPropertyName = "date_uploaded"
        Me.clmnDateUploaded.HeaderText = "Date Uploaded"
        Me.clmnDateUploaded.Name = "clmnDateUploaded"
        Me.clmnDateUploaded.ReadOnly = True
        Me.clmnDateUploaded.Width = 200
        '
        'clmnUser
        '
        Me.clmnUser.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.clmnUser.DataPropertyName = "user"
        Me.clmnUser.HeaderText = "User"
        Me.clmnUser.Name = "clmnUser"
        Me.clmnUser.ReadOnly = True
        '
        'txtSearch
        '
        Me.txtSearch.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSearch.Location = New System.Drawing.Point(11, 189)
        Me.txtSearch.Name = "txtSearch"
        Me.txtSearch.Size = New System.Drawing.Size(477, 29)
        Me.txtSearch.TabIndex = 6
        '
        'txtEndDate
        '
        Me.txtEndDate.CustomFormat = "MM/dd/yyyy"
        Me.txtEndDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.txtEndDate.Location = New System.Drawing.Point(140, 97)
        Me.txtEndDate.Name = "txtEndDate"
        Me.txtEndDate.Size = New System.Drawing.Size(141, 29)
        Me.txtEndDate.TabIndex = 8
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(53, 103)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(75, 21)
        Me.Label3.TabIndex = 7
        Me.Label3.Text = "End Date:"
        '
        'FormStarMallSalesReport
        '
        Me.AcceptButton = Me.btnSaveFile
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 21.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.DarkGreen
        Me.ClientSize = New System.Drawing.Size(501, 494)
        Me.Controls.Add(Me.txtEndDate)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.txtSearch)
        Me.Controls.Add(Me.QDataGridView1)
        Me.Controls.Add(Me.btnSaveFile)
        Me.Controls.Add(Me.txtStartDate)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.CloseButton1)
        Me.Controls.Add(Me.Label1)
        Me.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ForeColor = System.Drawing.Color.White
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.Name = "FormStarMallSalesReport"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "FormStarMallSalesReport"
        CType(Me.CloseButton1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.QDataGridView1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents CloseButton1 As CommonControls.CloseButton
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents txtStartDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents btnSaveFile As CommonControls.qButton
    Friend WithEvents QDataGridView1 As CommonControls.qDataGridView
    Friend WithEvents clmnID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents clmnCutoffDate As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents clmnDateUploaded As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents clmnUser As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents txtSearch As CommonControls.qTextBox
    Friend WithEvents txtEndDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents Label3 As System.Windows.Forms.Label
End Class
