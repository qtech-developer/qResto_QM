<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormComparativeSales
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FormComparativeSales))
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle5 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle6 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Me.CloseButton1 = New CommonControls.CloseButton
        Me.Label1 = New System.Windows.Forms.Label
        Me.Label2 = New System.Windows.Forms.Label
        Me.Label3 = New System.Windows.Forms.Label
        Me.ddlPreviousYear = New System.Windows.Forms.ComboBox
        Me.ddlYear = New System.Windows.Forms.ComboBox
        Me.btnCreate = New CommonControls.qButton
        Me.btnView = New CommonControls.qButton
        Me.DataGridView1 = New System.Windows.Forms.DataGridView
        Me.month = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.current_year = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.target = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.prev_year = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.clmncurrentvstarget = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.clmnCurrentVSPrevYear = New System.Windows.Forms.DataGridViewTextBoxColumn
        CType(Me.CloseButton1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'CloseButton1
        '
        Me.CloseButton1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CloseButton1.BackgroundImage = CType(resources.GetObject("CloseButton1.BackgroundImage"), System.Drawing.Image)
        Me.CloseButton1.Cursor = System.Windows.Forms.Cursors.Hand
        Me.CloseButton1.Location = New System.Drawing.Point(891, 0)
        Me.CloseButton1.Name = "CloseButton1"
        Me.CloseButton1.Size = New System.Drawing.Size(50, 50)
        Me.CloseButton1.TabIndex = 0
        Me.CloseButton1.TabStop = False
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Segoe UI", 24.0!)
        Me.Label1.Location = New System.Drawing.Point(3, 4)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(281, 45)
        Me.Label1.TabIndex = 1
        Me.Label1.Text = "Comparative Sales"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(44, 78)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(108, 21)
        Me.Label2.TabIndex = 2
        Me.Label2.Text = "Previous Year:"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(44, 115)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(44, 21)
        Me.Label3.TabIndex = 3
        Me.Label3.Text = "Year:"
        '
        'ddlPreviousYear
        '
        Me.ddlPreviousYear.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ddlPreviousYear.FormattingEnabled = True
        Me.ddlPreviousYear.Location = New System.Drawing.Point(158, 75)
        Me.ddlPreviousYear.Name = "ddlPreviousYear"
        Me.ddlPreviousYear.Size = New System.Drawing.Size(137, 29)
        Me.ddlPreviousYear.TabIndex = 4
        '
        'ddlYear
        '
        Me.ddlYear.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ddlYear.FormattingEnabled = True
        Me.ddlYear.Location = New System.Drawing.Point(158, 110)
        Me.ddlYear.Name = "ddlYear"
        Me.ddlYear.Size = New System.Drawing.Size(137, 29)
        Me.ddlYear.TabIndex = 5
        '
        'btnCreate
        '
        Me.btnCreate.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnCreate.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnCreate.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCreate.ForeColor = System.Drawing.Color.White
        Me.btnCreate.Location = New System.Drawing.Point(158, 145)
        Me.btnCreate.Name = "btnCreate"
        Me.btnCreate.Size = New System.Drawing.Size(126, 40)
        Me.btnCreate.TabIndex = 6
        Me.btnCreate.Text = "Create Report"
        Me.btnCreate.UseVisualStyleBackColor = True
        '
        'btnView
        '
        Me.btnView.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnView.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnView.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnView.ForeColor = System.Drawing.Color.White
        Me.btnView.Location = New System.Drawing.Point(290, 145)
        Me.btnView.Name = "btnView"
        Me.btnView.Size = New System.Drawing.Size(126, 40)
        Me.btnView.TabIndex = 7
        Me.btnView.Text = "View Report"
        Me.btnView.UseVisualStyleBackColor = True
        '
        'DataGridView1
        '
        Me.DataGridView1.AllowUserToAddRows = False
        Me.DataGridView1.AllowUserToDeleteRows = False
        Me.DataGridView1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.DataGridView1.BackgroundColor = System.Drawing.Color.DarkGreen
        Me.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridView1.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.month, Me.current_year, Me.target, Me.prev_year, Me.clmncurrentvstarget, Me.clmnCurrentVSPrevYear})
        Me.DataGridView1.Location = New System.Drawing.Point(-3, 200)
        Me.DataGridView1.MultiSelect = False
        Me.DataGridView1.Name = "DataGridView1"
        Me.DataGridView1.RowHeadersVisible = False
        Me.DataGridView1.RowHeadersWidth = 100
        Me.DataGridView1.RowTemplate.Height = 30
        Me.DataGridView1.Size = New System.Drawing.Size(944, 335)
        Me.DataGridView1.TabIndex = 8
        '
        'month
        '
        Me.month.DataPropertyName = "month"
        DataGridViewCellStyle1.ForeColor = System.Drawing.Color.Black
        Me.month.DefaultCellStyle = DataGridViewCellStyle1
        Me.month.HeaderText = "Month"
        Me.month.Name = "month"
        Me.month.ReadOnly = True
        '
        'current_year
        '
        Me.current_year.DataPropertyName = "current_year"
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle2.ForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle2.Format = "N2"
        DataGridViewCellStyle2.NullValue = "0"
        Me.current_year.DefaultCellStyle = DataGridViewCellStyle2
        Me.current_year.HeaderText = "Current Year"
        Me.current_year.Name = "current_year"
        Me.current_year.ReadOnly = True
        '
        'target
        '
        Me.target.DataPropertyName = "target"
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle3.ForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle3.Format = "n2"
        DataGridViewCellStyle3.NullValue = "0"
        Me.target.DefaultCellStyle = DataGridViewCellStyle3
        Me.target.HeaderText = "Target"
        Me.target.Name = "target"
        '
        'prev_year
        '
        Me.prev_year.DataPropertyName = "prev_year"
        DataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle4.ForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle4.Format = "n2"
        DataGridViewCellStyle4.NullValue = "0"
        Me.prev_year.DefaultCellStyle = DataGridViewCellStyle4
        Me.prev_year.HeaderText = "Previous Year"
        Me.prev_year.Name = "prev_year"
        Me.prev_year.ReadOnly = True
        '
        'clmncurrentvstarget
        '
        Me.clmncurrentvstarget.DataPropertyName = "Current Sales VS Target Sales"
        DataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle5.ForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle5.Format = "n2"
        DataGridViewCellStyle5.NullValue = "0"
        Me.clmncurrentvstarget.DefaultCellStyle = DataGridViewCellStyle5
        Me.clmncurrentvstarget.HeaderText = "Current Sales VS Target Sales"
        Me.clmncurrentvstarget.Name = "clmncurrentvstarget"
        Me.clmncurrentvstarget.ReadOnly = True
        '
        'clmnCurrentVSPrevYear
        '
        Me.clmnCurrentVSPrevYear.DataPropertyName = "Current Sales VS Previous Sales"
        DataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle6.ForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle6.Format = "n2"
        DataGridViewCellStyle6.NullValue = "0"
        Me.clmnCurrentVSPrevYear.DefaultCellStyle = DataGridViewCellStyle6
        Me.clmnCurrentVSPrevYear.HeaderText = "Current Sales VS Previous Sales"
        Me.clmnCurrentVSPrevYear.Name = "clmnCurrentVSPrevYear"
        Me.clmnCurrentVSPrevYear.ReadOnly = True
        '
        'FormComparativeSales
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 21.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.DarkGreen
        Me.ClientSize = New System.Drawing.Size(940, 531)
        Me.Controls.Add(Me.DataGridView1)
        Me.Controls.Add(Me.btnView)
        Me.Controls.Add(Me.btnCreate)
        Me.Controls.Add(Me.ddlYear)
        Me.Controls.Add(Me.ddlPreviousYear)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.CloseButton1)
        Me.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ForeColor = System.Drawing.Color.White
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.Name = "FormComparativeSales"
        Me.Text = "FormComparativeSales"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        CType(Me.CloseButton1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents CloseButton1 As CommonControls.CloseButton
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents ddlPreviousYear As System.Windows.Forms.ComboBox
    Friend WithEvents ddlYear As System.Windows.Forms.ComboBox
    Friend WithEvents btnCreate As CommonControls.qButton
    Friend WithEvents btnView As CommonControls.qButton
    Friend WithEvents DataGridView1 As System.Windows.Forms.DataGridView
    Friend WithEvents month As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents current_year As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents target As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents prev_year As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents clmncurrentvstarget As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents clmnCurrentVSPrevYear As System.Windows.Forms.DataGridViewTextBoxColumn
End Class
