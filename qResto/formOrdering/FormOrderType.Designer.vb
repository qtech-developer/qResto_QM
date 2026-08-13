<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormOrderType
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
        Me.Label1 = New System.Windows.Forms.Label()
        Me.rbtnDINEIN = New System.Windows.Forms.RadioButton()
        Me.rbtnTakeOut = New System.Windows.Forms.RadioButton()
        Me.rbtnDelivery = New System.Windows.Forms.RadioButton()
        Me.btnOK = New CommonControls.qButton()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.DriverNameQTextBox = New CommonControls.qTextBox()
        Me.PlateNumberQTextBox = New CommonControls.qTextBox()
        Me.CustomerNameQTextBox = New CommonControls.qTextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.CustomerAddressQTextBox = New CommonControls.qTextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.CustomerNumberQTextBox = New CommonControls.qTextBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.GroupBox1.SuspendLayout()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Segoe UI", 24.0!)
        Me.Label1.Location = New System.Drawing.Point(12, 9)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(177, 45)
        Me.Label1.TabIndex = 1
        Me.Label1.Text = "Order Type"
        '
        'rbtnDINEIN
        '
        Me.rbtnDINEIN.AutoSize = True
        Me.rbtnDINEIN.Checked = True
        Me.rbtnDINEIN.Location = New System.Drawing.Point(87, 72)
        Me.rbtnDINEIN.Name = "rbtnDINEIN"
        Me.rbtnDINEIN.Size = New System.Drawing.Size(85, 25)
        Me.rbtnDINEIN.TabIndex = 2
        Me.rbtnDINEIN.TabStop = True
        Me.rbtnDINEIN.Text = "DINE-IN"
        Me.rbtnDINEIN.UseVisualStyleBackColor = True
        '
        'rbtnTakeOut
        '
        Me.rbtnTakeOut.AutoSize = True
        Me.rbtnTakeOut.Location = New System.Drawing.Point(87, 114)
        Me.rbtnTakeOut.Name = "rbtnTakeOut"
        Me.rbtnTakeOut.Size = New System.Drawing.Size(97, 25)
        Me.rbtnTakeOut.TabIndex = 3
        Me.rbtnTakeOut.Text = "TAKE OUT"
        Me.rbtnTakeOut.UseVisualStyleBackColor = True
        '
        'rbtnDelivery
        '
        Me.rbtnDelivery.AutoSize = True
        Me.rbtnDelivery.Location = New System.Drawing.Point(88, 155)
        Me.rbtnDelivery.Name = "rbtnDelivery"
        Me.rbtnDelivery.Size = New System.Drawing.Size(96, 25)
        Me.rbtnDelivery.TabIndex = 4
        Me.rbtnDelivery.Text = "DELIVERY"
        Me.rbtnDelivery.UseVisualStyleBackColor = True
        '
        'btnOK
        '
        Me.btnOK.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnOK.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnOK.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnOK.ForeColor = System.Drawing.Color.White
        Me.btnOK.Location = New System.Drawing.Point(158, 433)
        Me.btnOK.Name = "btnOK"
        Me.btnOK.Size = New System.Drawing.Size(100, 40)
        Me.btnOK.TabIndex = 5
        Me.btnOK.Text = "OK"
        Me.btnOK.UseVisualStyleBackColor = True
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.CustomerNumberQTextBox)
        Me.GroupBox1.Controls.Add(Me.Label6)
        Me.GroupBox1.Controls.Add(Me.CustomerAddressQTextBox)
        Me.GroupBox1.Controls.Add(Me.Label5)
        Me.GroupBox1.Controls.Add(Me.CustomerNameQTextBox)
        Me.GroupBox1.Controls.Add(Me.Label4)
        Me.GroupBox1.Controls.Add(Me.PlateNumberQTextBox)
        Me.GroupBox1.Controls.Add(Me.DriverNameQTextBox)
        Me.GroupBox1.Controls.Add(Me.Label3)
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.ForeColor = System.Drawing.Color.White
        Me.GroupBox1.Location = New System.Drawing.Point(88, 186)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(274, 241)
        Me.GroupBox1.TabIndex = 6
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "For Delivery Info"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.Label2.Location = New System.Drawing.Point(19, 30)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(41, 15)
        Me.Label2.TabIndex = 0
        Me.Label2.Text = "Driver:"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.Label3.Location = New System.Drawing.Point(19, 54)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(55, 15)
        Me.Label3.TabIndex = 1
        Me.Label3.Text = "Plate No:"
        '
        'DriverNameQTextBox
        '
        Me.DriverNameQTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!)
        Me.DriverNameQTextBox.Location = New System.Drawing.Point(80, 28)
        Me.DriverNameQTextBox.Name = "DriverNameQTextBox"
        Me.DriverNameQTextBox.Size = New System.Drawing.Size(188, 20)
        Me.DriverNameQTextBox.TabIndex = 2
        '
        'PlateNumberQTextBox
        '
        Me.PlateNumberQTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!)
        Me.PlateNumberQTextBox.Location = New System.Drawing.Point(80, 54)
        Me.PlateNumberQTextBox.Name = "PlateNumberQTextBox"
        Me.PlateNumberQTextBox.Size = New System.Drawing.Size(188, 20)
        Me.PlateNumberQTextBox.TabIndex = 3
        '
        'CustomerNameQTextBox
        '
        Me.CustomerNameQTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!)
        Me.CustomerNameQTextBox.Location = New System.Drawing.Point(80, 80)
        Me.CustomerNameQTextBox.Name = "CustomerNameQTextBox"
        Me.CustomerNameQTextBox.Size = New System.Drawing.Size(188, 20)
        Me.CustomerNameQTextBox.TabIndex = 5
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.Label4.Location = New System.Drawing.Point(19, 82)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(42, 15)
        Me.Label4.TabIndex = 4
        Me.Label4.Text = "Name:"
        '
        'CustomerAddressQTextBox
        '
        Me.CustomerAddressQTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!)
        Me.CustomerAddressQTextBox.Location = New System.Drawing.Point(80, 106)
        Me.CustomerAddressQTextBox.Multiline = True
        Me.CustomerAddressQTextBox.Name = "CustomerAddressQTextBox"
        Me.CustomerAddressQTextBox.Size = New System.Drawing.Size(188, 72)
        Me.CustomerAddressQTextBox.TabIndex = 7
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.Label5.Location = New System.Drawing.Point(19, 108)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(52, 15)
        Me.Label5.TabIndex = 6
        Me.Label5.Text = "Address:"
        '
        'CustomerNumberQTextBox
        '
        Me.CustomerNumberQTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!)
        Me.CustomerNumberQTextBox.Location = New System.Drawing.Point(80, 184)
        Me.CustomerNumberQTextBox.Name = "CustomerNumberQTextBox"
        Me.CustomerNumberQTextBox.Size = New System.Drawing.Size(188, 20)
        Me.CustomerNumberQTextBox.TabIndex = 9
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.Label6.Location = New System.Drawing.Point(19, 186)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(57, 15)
        Me.Label6.TabIndex = 8
        Me.Label6.Text = "Mobile #:"
        '
        'FormOrderType
        '
        Me.AcceptButton = Me.btnOK
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 21.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.DarkGreen
        Me.ClientSize = New System.Drawing.Size(412, 485)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.btnOK)
        Me.Controls.Add(Me.rbtnDelivery)
        Me.Controls.Add(Me.rbtnTakeOut)
        Me.Controls.Add(Me.rbtnDINEIN)
        Me.Controls.Add(Me.Label1)
        Me.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ForeColor = System.Drawing.Color.White
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.Name = "FormOrderType"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "FormOrderType"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents rbtnDINEIN As System.Windows.Forms.RadioButton
    Friend WithEvents rbtnTakeOut As System.Windows.Forms.RadioButton
    Friend WithEvents rbtnDelivery As System.Windows.Forms.RadioButton
    Friend WithEvents btnOK As CommonControls.qButton
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents CustomerNumberQTextBox As CommonControls.qTextBox
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents CustomerAddressQTextBox As CommonControls.qTextBox
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents CustomerNameQTextBox As CommonControls.qTextBox
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents PlateNumberQTextBox As CommonControls.qTextBox
    Friend WithEvents DriverNameQTextBox As CommonControls.qTextBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
End Class
