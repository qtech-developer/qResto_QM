Imports System.Threading
Imports CrystalDecisions.Shared
Imports CrystalDecisions.CrystalReports.Engine
Imports Reports
Imports System.Configuration
Imports System.Windows.Forms
Public NotInheritable Class InitializingForm
    Dim printing As New Printing
    Private Sub Form2_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        'splash = New BMSSplash
        'splash.Show()
        fade_in()
        Control.CheckForIllegalCrossThreadCalls = False
        BackgroundWorker1.WorkerReportsProgress = True
        BackgroundWorker1.RunWorkerAsync()
    End Sub
    Private Sub BackgroundWorker1_DoWork(ByVal sender As System.Object, ByVal e As System.ComponentModel.DoWorkEventArgs) Handles BackgroundWorker1.DoWork
        Dim percentageCompleted As Integer

        BackgroundWorker1.ReportProgress(percentageCompleted, "Initializing components...")

        lblStatus.Text = "Starting Crystal Reports Thread"
        'LoadCrystal()
        lblStatus.Text = "Thread started"
        'replace the sleeps with the longer-running init task
        System.Threading.Thread.Sleep(3000)

        BackgroundWorker1.ReportProgress(percentageCompleted, "Starting...")

        System.Threading.Thread.Sleep(500)

    End Sub
    Public Sub LoadCrystal()

        Try
            Dim report As New CrystalDecisions.CrystalReports.Engine.ReportDocument
            report = New crptOR
            Dim myConnectionInfo As New ConnectionInfo
            Dim myArrayList As ArrayList = New ArrayList()
            With myConnectionInfo
                .ServerName = ConfigurationManager.AppSettings("crLogonServername")
                .UserID = ConfigurationManager.AppSettings("crLogonUserID")
                .Password = ConfigurationManager.AppSettings("crLogonPassword")
                .DatabaseName = ConfigurationManager.AppSettings("crLogonDb")
            End With
            printing.SetDBLogonForReport(myConnectionInfo, report)
            report.SetParameterValue("@id", 0)
            report.SetParameterValue("copy", "")
            report.SetParameterValue("is_reprint", False)
            report.SetParameterValue("print_or_header_first", False)
            CrystalReportViewer1.ReportSource = report
        Catch ex As Exception
            MsgBox(ex.ToString, MsgBoxStyle.Exclamation)
        End Try
    End Sub
    Private Sub BackgroundWorker1_ProgressChanged(ByVal sender As System.Object, ByVal e As System.ComponentModel.ProgressChangedEventArgs) Handles BackgroundWorker1.ProgressChanged
        Dim message As String = e.UserState
        lblStatus.Text = message
    End Sub
    Private Sub BackgroundWorker1_RunWorkerCompleted(ByVal sender As System.Object, ByVal e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles BackgroundWorker1.RunWorkerCompleted
        fade_out()
        Me.Hide()
        MainForm.Show()
    End Sub
    'Fade in
    Public Sub fade_in()
        For FadeIn = 0.0 To 1.1 Step 0.1
            Me.Opacity = FadeIn
            Me.Refresh()
            Threading.Thread.Sleep(100)
        Next
    End Sub
    'Fade out:
    Public Sub fade_out()
        For FadeOut = 90 To 10 Step -10
            Me.Opacity = FadeOut / 100
            Me.Refresh()
            Threading.Thread.Sleep(50)
        Next
    End Sub
End Class
