<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormMonthlySalesReport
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FormMonthlySalesReport))
        Me.Label1 = New System.Windows.Forms.Label
        Me.CloseButton1 = New CommonControls.CloseButton
        Me.Label2 = New System.Windows.Forms.Label
        Me.Label3 = New System.Windows.Forms.Label
        Me.btnDailySales = New CommonControls.qButton
        Me.btnGrossSales = New CommonControls.qButton
        Me.ddlMonth = New System.Windows.Forms.ComboBox
        Me.ddlYear = New System.Windows.Forms.ComboBox
        CType(Me.CloseButton1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Segoe UI", 20.0!)
        Me.Label1.Location = New System.Drawing.Point(1, 3)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(340, 37)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Ayala Monthly Sales Report"
        '
        'CloseButton1
        '
        Me.CloseButton1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CloseButton1.BackgroundImage = CType(resources.GetObject("CloseButton1.BackgroundImage"), System.Drawing.Image)
        Me.CloseButton1.Cursor = System.Windows.Forms.Cursors.Hand
        Me.CloseButton1.Location = New System.Drawing.Point(376, 0)
        Me.CloseButton1.Name = "CloseButton1"
        Me.CloseButton1.Size = New System.Drawing.Size(50, 50)
        Me.CloseButton1.TabIndex = 1
        Me.CloseButton1.TabStop = False
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(42, 73)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(59, 21)
        Me.Label2.TabIndex = 2
        Me.Label2.Text = "Month:"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(42, 109)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(43, 21)
        Me.Label3.TabIndex = 3
        Me.Label3.Text = "Year:"
        '
        'btnDailySales
        '
        Me.btnDailySales.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnDailySales.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnDailySales.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDailySales.ForeColor = System.Drawing.Color.White
        Me.btnDailySales.Location = New System.Drawing.Point(7, 152)
        Me.btnDailySales.Name = "btnDailySales"
        Me.btnDailySales.Size = New System.Drawing.Size(202, 40)
        Me.btnDailySales.TabIndex = 3
        Me.btnDailySales.Text = "Print Daily Sales Report"
        Me.btnDailySales.UseVisualStyleBackColor = True
        '
        'btnGrossSales
        '
        Me.btnGrossSales.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnGrossSales.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnGrossSales.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnGrossSales.ForeColor = System.Drawing.Color.White
        Me.btnGrossSales.Location = New System.Drawing.Point(215, 152)
        Me.btnGrossSales.Name = "btnGrossSales"
        Me.btnGrossSales.Size = New System.Drawing.Size(202, 40)
        Me.btnGrossSales.TabIndex = 4
        Me.btnGrossSales.Text = "Print Gross Sales Report"
        Me.btnGrossSales.UseVisualStyleBackColor = True
        '
        'ddlMonth
        '
        Me.ddlMonth.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ddlMonth.FormattingEnabled = True
        Me.ddlMonth.Items.AddRange(New Object() {"January", "February", "March", "April", "May", "June", "July", "August", "September", "October", "November", "December"})
        Me.ddlMonth.Location = New System.Drawing.Point(107, 70)
        Me.ddlMonth.Name = "ddlMonth"
        Me.ddlMonth.Size = New System.Drawing.Size(172, 29)
        Me.ddlMonth.TabIndex = 1
        '
        'ddlYear
        '
        Me.ddlYear.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ddlYear.FormattingEnabled = True
        Me.ddlYear.Location = New System.Drawing.Point(107, 106)
        Me.ddlYear.Name = "ddlYear"
        Me.ddlYear.Size = New System.Drawing.Size(172, 29)
        Me.ddlYear.TabIndex = 2
        '
        'FormMonthlySalesReport
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 21.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.DarkGreen
        Me.ClientSize = New System.Drawing.Size(426, 217)
        Me.Controls.Add(Me.ddlYear)
        Me.Controls.Add(Me.ddlMonth)
        Me.Controls.Add(Me.btnGrossSales)
        Me.Controls.Add(Me.btnDailySales)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.CloseButton1)
        Me.Controls.Add(Me.Label1)
        Me.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ForeColor = System.Drawing.Color.White
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.Name = "FormMonthlySalesReport"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "FormMonthlySalesReport"
        CType(Me.CloseButton1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents CloseButton1 As CommonControls.CloseButton
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents btnDailySales As CommonControls.qButton
    Friend WithEvents btnGrossSales As CommonControls.qButton
    Friend WithEvents ddlMonth As System.Windows.Forms.ComboBox
    Friend WithEvents ddlYear As System.Windows.Forms.ComboBox
End Class
