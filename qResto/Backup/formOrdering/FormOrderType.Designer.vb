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
        Me.Label1 = New System.Windows.Forms.Label
        Me.rbtnDINEIN = New System.Windows.Forms.RadioButton
        Me.rbtnTakeOut = New System.Windows.Forms.RadioButton
        Me.rbtnDelivery = New System.Windows.Forms.RadioButton
        Me.btnOK = New CommonControls.qButton
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Segoe UI", 24.0!)
        Me.Label1.Location = New System.Drawing.Point(12, 9)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(179, 45)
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
        Me.rbtnTakeOut.Size = New System.Drawing.Size(98, 25)
        Me.rbtnTakeOut.TabIndex = 3
        Me.rbtnTakeOut.Text = "TAKE OUT"
        Me.rbtnTakeOut.UseVisualStyleBackColor = True
        '
        'rbtnDelivery
        '
        Me.rbtnDelivery.AutoSize = True
        Me.rbtnDelivery.Location = New System.Drawing.Point(87, 158)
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
        Me.btnOK.Location = New System.Drawing.Point(83, 203)
        Me.btnOK.Name = "btnOK"
        Me.btnOK.Size = New System.Drawing.Size(100, 40)
        Me.btnOK.TabIndex = 5
        Me.btnOK.Text = "OK"
        Me.btnOK.UseVisualStyleBackColor = True
        '
        'FormOrderType
        '
        Me.AcceptButton = Me.btnOK
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 21.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.DarkGreen
        Me.ClientSize = New System.Drawing.Size(280, 257)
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
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents rbtnDINEIN As System.Windows.Forms.RadioButton
    Friend WithEvents rbtnTakeOut As System.Windows.Forms.RadioButton
    Friend WithEvents rbtnDelivery As System.Windows.Forms.RadioButton
    Friend WithEvents btnOK As CommonControls.qButton
End Class
