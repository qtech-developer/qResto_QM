Imports System.Windows.Forms
Imports Codes

Public Class FormBackupDatabase
    Dim rules As New BackupDatabaseCodes
    Private Sub btnBrowse_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnBrowse.Click
        Dim folderDlg As New FolderBrowserDialog
        folderDlg.ShowNewFolderButton = True
        If (folderDlg.ShowDialog() = DialogResult.OK) Then
            QTextBox1.Text = folderDlg.SelectedPath
            Dim root As Environment.SpecialFolder = folderDlg.RootFolder
        End If
    End Sub
    Private Sub QButton1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles QButton1.Click
        If QTextBox1.Text = "" Then
            MsgBox("Please select destination folder.", MsgBoxStyle.Exclamation, "Database back up")
            Exit Sub
        End If
        Dim result As String = rules.mBackupDatabase(QTextBox1.Text)
        If IsNumeric(result) Then
            MsgBox("Database back up completed!", MsgBoxStyle.Information, "Database back up")
        Else
            MsgBox(result, MsgBoxStyle.Critical, "Error!")
        End If
    End Sub
End Class