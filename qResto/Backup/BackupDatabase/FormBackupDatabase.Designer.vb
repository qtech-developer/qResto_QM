<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormBackupDatabase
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FormBackupDatabase))
        Me.CloseButton1 = New CommonControls.CloseButton
        Me.Label1 = New System.Windows.Forms.Label
        Me.Label2 = New System.Windows.Forms.Label
        Me.QTextBox1 = New CommonControls.qTextBox
        Me.btnBrowse = New System.Windows.Forms.PictureBox
        Me.QButton1 = New CommonControls.qButton
        Me.FolderBrowserDialog1 = New System.Windows.Forms.FolderBrowserDialog
        CType(Me.CloseButton1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.btnBrowse, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'CloseButton1
        '
        Me.CloseButton1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CloseButton1.BackgroundImage = CType(resources.GetObject("CloseButton1.BackgroundImage"), System.Drawing.Image)
        Me.CloseButton1.Cursor = System.Windows.Forms.Cursors.Hand
        Me.CloseButton1.Location = New System.Drawing.Point(376, 0)
        Me.CloseButton1.Name = "CloseButton1"
        Me.CloseButton1.Size = New System.Drawing.Size(50, 50)
        Me.CloseButton1.TabIndex = 0
        Me.CloseButton1.TabStop = False
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Segoe UI", 24.0!)
        Me.Label1.Location = New System.Drawing.Point(3, 3)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(275, 45)
        Me.Label1.TabIndex = 1
        Me.Label1.Text = "Back Up Database"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(47, 75)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(44, 21)
        Me.Label2.TabIndex = 2
        Me.Label2.Text = "Path:"
        '
        'QTextBox1
        '
        Me.QTextBox1.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.QTextBox1.Location = New System.Drawing.Point(97, 72)
        Me.QTextBox1.Name = "QTextBox1"
        Me.QTextBox1.ReadOnly = True
        Me.QTextBox1.Size = New System.Drawing.Size(263, 29)
        Me.QTextBox1.TabIndex = 3
        '
        'btnBrowse
        '
        Me.btnBrowse.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnBrowse.Image = Global.BackupDatabase.My.Resources.Resources.folder_explore
        Me.btnBrowse.Location = New System.Drawing.Point(366, 71)
        Me.btnBrowse.Name = "btnBrowse"
        Me.btnBrowse.Size = New System.Drawing.Size(30, 30)
        Me.btnBrowse.TabIndex = 6
        Me.btnBrowse.TabStop = False
        '
        'QButton1
        '
        Me.QButton1.Cursor = System.Windows.Forms.Cursors.Hand
        Me.QButton1.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.QButton1.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.QButton1.ForeColor = System.Drawing.Color.White
        Me.QButton1.Location = New System.Drawing.Point(161, 107)
        Me.QButton1.Name = "QButton1"
        Me.QButton1.Size = New System.Drawing.Size(100, 40)
        Me.QButton1.TabIndex = 7
        Me.QButton1.Text = "Ok"
        Me.QButton1.UseVisualStyleBackColor = True
        '
        'FormBackupDatabase
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 21.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.DarkGreen
        Me.ClientSize = New System.Drawing.Size(426, 157)
        Me.Controls.Add(Me.QButton1)
        Me.Controls.Add(Me.btnBrowse)
        Me.Controls.Add(Me.QTextBox1)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.CloseButton1)
        Me.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ForeColor = System.Drawing.Color.White
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.Name = "FormBackupDatabase"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "FormBackupDatabase"
        CType(Me.CloseButton1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.btnBrowse, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents CloseButton1 As CommonControls.CloseButton
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents QTextBox1 As CommonControls.qTextBox
    Friend WithEvents btnBrowse As System.Windows.Forms.PictureBox
    Friend WithEvents QButton1 As CommonControls.qButton
    Friend WithEvents FolderBrowserDialog1 As System.Windows.Forms.FolderBrowserDialog
End Class
