Imports System.Drawing.Printing
Imports System.IO
Imports System.Text
Imports System.Threading
Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Shared
Imports Reports
Imports Codes

''' <summary>
''' Pays Crystal Reports' cold start once, during the splash screen, instead of
''' on the first bill, OR header or kitchen ticket of the day.
'''
''' What is slow the first time in a run:
'''   1. Loading the Crystal engine and its native DLLs.
'''   2. Formatting the first page (fonts, layout engine).
'''   3. Extracting each embedded .rpt to %TEMP%.
'''   4. Asking a printer driver for its settings.
'''
''' This does all four with no database query and nothing printed:
'''   - crptOrders (the kitchen ticket) is formatted in full from one dummy line
'''     and exported to memory, which loads the engine and the formatter.
'''   - crptOR, crptORHeader and crptBillingStatement are only loaded and
'''     disposed. Their stored procedures are NOT run, so nothing touches BIR data.
'''   - The configured printers are opened for their settings, so their drivers
'''     are loaded (and a misspelled printer name is logged).
'''
''' Never throws and never shows a message: a failed warm-up only means the
''' first real print is slow, as it is today.
''' </summary>
Public NotInheritable Class CrystalWarmUp

    Private Sub New()
    End Sub

    ' Runs once per start of qResto, whichever entry point calls first
    Private Shared _started As Integer = 0

    Private Shared Function FirstCall() As Boolean
        Return Interlocked.Exchange(_started, 1) = 0
    End Function

    ''' <summary>
    ''' For versions WITHOUT the splash screen (no InitializingForm).
    ''' Starts the warm-up in the background and returns at once, so nothing waits.
    ''' Reads the printer names itself. Call it once, early, for example as the
    ''' first line of MainForm_Load:
    '''     Ordering.CrystalWarmUp.Start()
    ''' If the cashier prints before it has finished, that print just runs the way
    ''' it does today; nothing breaks.
    ''' </summary>
    Public Shared Sub Start()
        If Not FirstCall() Then Return
        Dim t As New Thread(Sub()
                                Dim log As New StringBuilder()
                                DoWarmUp(PrintersFromSettings(log), log)
                                WriteLog(log.ToString())
                            End Sub)
        t.IsBackground = True
        t.SetApartmentState(ApartmentState.STA)
        t.Name = "Crystal warm-up"
        t.Start()
    End Sub

    ''' <summary>The printers this PC prints to (Computer Settings), plus the Windows default.</summary>
    Public Shared Function PrintersFromSettings(Optional ByVal log As StringBuilder = Nothing) As List(Of String)
        Dim names As New List(Of String)
        Try
            Dim settings As New ComputerSettingsCodes
            names.Add(Convert.ToString(settings.mGetProcessSummaryPrinter()))
            names.Add(Convert.ToString(settings.mGetORHeaderPrinter()))
        Catch ex As Exception
            If log IsNot Nothing Then Add(log, "printer names not read: " & ex.Message)
        End Try
        Try
            names.Add(New PrinterSettings().PrinterName)   ' Windows default
        Catch
        End Try
        Return names
    End Function

    ''' <summary>
    ''' For versions WITH the splash screen: call from its background worker.
    ''' Runs the warm-up on its own STA thread and waits at most maxWaitMs.
    ''' If it is not finished by then the splash carries on; the thread keeps
    ''' running in the background and finishes on its own.
    ''' Returns a short log (also written to crystal-warmup.log beside qResto.exe).
    ''' </summary>
    Public Shared Function Run(ByVal printerNames As IEnumerable(Of String), Optional ByVal maxWaitMs As Integer = 20000) As String
        Dim log As New StringBuilder()
        If Not FirstCall() Then Return "already warmed up in this run"
        Dim names As New List(Of String)
        If printerNames IsNot Nothing Then names.AddRange(printerNames)

        Dim t As New Thread(Sub() DoWarmUp(names, log))
        t.IsBackground = True                       ' never keeps qResto alive on exit
        t.SetApartmentState(ApartmentState.STA)     ' same apartment as the screens that print
        t.Name = "Crystal warm-up"
        t.Start()
        If Not t.Join(maxWaitMs) Then
            SyncLock log
                log.AppendLine("still running after " & maxWaitMs & " ms; splash continued")
            End SyncLock
        End If

        Dim text As String
        SyncLock log
            text = log.ToString()
        End SyncLock
        WriteLog(text)
        Return text
    End Function

    Private Shared Sub DoWarmUp(ByVal printerNames As List(Of String), ByVal log As StringBuilder)
        Dim sw As Stopwatch = Stopwatch.StartNew()

        ' 1 + 2: engine and formatter, from the kitchen ticket. No database.
        Try
            Using report As ReportDocument = New crptOrders()
                Dim lines As New List(Of classOrdering)
                lines.Add(New classOrdering With {.FoodNames = "WARM-UP", .Quantity = 1D, .Remarks = ""})
                report.SetDataSource(lines)
                FillParameters(report)
                Using s As Stream = report.ExportToStream(ExportFormatType.PortableDocFormat)
                End Using
                report.Close()
            End Using
            Add(log, "engine + formatter: " & sw.ElapsedMilliseconds & " ms")
        Catch ex As Exception
            Add(log, "engine warm-up failed: " & ex.Message)
        End Try

        ' 3: load the database-bound layouts once. Their procedures are not run.
        LoadOnly(log, "crptOR", Function() New crptOR())
        LoadOnly(log, "crptORHeader", Function() New crptORHeader())
        LoadOnly(log, "crptBillingStatement", Function() New crptBillingStatement())

        ' 4: printer drivers
        Dim seen As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
        For Each name As String In printerNames
            If String.IsNullOrWhiteSpace(name) OrElse Not seen.Add(name.Trim()) Then Continue For
            Try
                Dim ps As New PrinterSettings With {.PrinterName = name.Trim()}
                If ps.IsValid Then
                    Dim paper As System.Drawing.Printing.PaperSize = ps.DefaultPageSettings.PaperSize   ' loads the driver (full name: CrystalDecisions.Shared also has a PaperSize)
                    Add(log, "printer ok: " & name)
                Else
                    Add(log, "PRINTER NOT FOUND: '" & name & "' (check Computer Settings)")
                End If
            Catch ex As Exception
                Add(log, "printer '" & name & "': " & ex.Message)
            End Try
        Next

        Add(log, "total: " & sw.ElapsedMilliseconds & " ms")
    End Sub

    Private Shared Sub LoadOnly(ByVal log As StringBuilder, ByVal name As String, ByVal make As Func(Of ReportDocument))
        Try
            Using report As ReportDocument = make()
                Dim tables As Integer = report.Database.Tables.Count   ' forces the layout to load
                report.Close()
            End Using
            Add(log, name & " loaded")
        Catch ex As Exception
            Add(log, name & ": " & ex.Message)
        End Try
    End Sub

    ''' <summary>
    ''' Gives every main-report parameter a harmless value so the dummy export can
    ''' format. Linked subreport parameters are filled by Crystal and skipped.
    ''' </summary>
    Private Shared Sub FillParameters(ByVal report As ReportDocument)
        For Each p As ParameterFieldDefinition In report.DataDefinition.ParameterFields
            Try
                If p.IsLinked() Then Continue For
                Dim value As Object
                Select Case p.ValueType
                    Case FieldValueType.BooleanField
                        value = False
                    Case FieldValueType.NumberField, FieldValueType.CurrencyField,
                         FieldValueType.Int8sField, FieldValueType.Int8uField,
                         FieldValueType.Int16sField, FieldValueType.Int16uField,
                         FieldValueType.Int32sField, FieldValueType.Int32uField
                        value = 0
                    Case FieldValueType.DateField, FieldValueType.DateTimeField
                        value = DateTime.Today
                    Case Else
                        value = ""
                End Select
                If String.IsNullOrEmpty(p.ReportName) Then
                    report.SetParameterValue(p.Name, value)
                Else
                    report.SetParameterValue(p.Name, value, p.ReportName)
                End If
            Catch
                ' one odd parameter must not stop the warm-up
            End Try
        Next
    End Sub

    Private Shared Sub Add(ByVal log As StringBuilder, ByVal line As String)
        SyncLock log
            log.AppendLine(DateTime.Now.ToString("HH:mm:ss") & "  " & line)
        End SyncLock
    End Sub

    Private Shared Sub WriteLog(ByVal text As String)
        Try
            Dim path As String = System.IO.Path.Combine(System.Windows.Forms.Application.StartupPath, "crystal-warmup.log")
            File.WriteAllText(path, "Crystal warm-up " & DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") & Environment.NewLine & text)
        Catch
            ' no write access: the log is optional
        End Try
        Debug.WriteLine(text)
    End Sub

End Class
