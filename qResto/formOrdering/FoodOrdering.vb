'Imports Codes
'Imports CommonFunction
'Imports System.Windows.Forms
'Imports System.Drawing
'Imports GlobalVariables
'Imports CrystalDecisions.CrystalReports.Engine
'Imports PoleDisplay
'Imports Payment
'Imports Reports
'Public Class FoodOrdering
'    Dim rules_MenuCategory As New MenuCategoryCodes
'    Dim rules_MenuItem As New MenuItemCodes
'    Dim rules_ComputerSettings As New ComputerSettingsCodes
'    Dim rules_MenuOrdering As New MenuOrderingCodes
'    Dim rules_companyProfile As New CompanyProfileCodes
'    Dim pole_display As New PoleDisplayCodes
'    Dim rules_table As New TablesCodes
'    Dim rules_report As New Printing
'    Dim printing As New Printing
'    Dim menu_data_table As New DataTable
'    Private Sub FoodOrdering_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
'        load_RoomCategory()
'        menu_data_table = rules_MenuItem.mSelectMenuItemFoodOrdering(0, "")
'        load_MenuItem(category_id)

'        If mGlobalVariables.mPrintORHeaderFirst = True Then
'            If mGlobalVariables.mTransactionID = 0 Then
'                rules_report.PrintORHeader(mGlobalVariables.mTableName, mGlobalVariables.mUserName)
'            End If
'        End If
'    End Sub
'    Private Function tblcolumn() As Integer
'        Dim col As Integer = 1
'        Dim dt As DataTable = rules_ComputerSettings.mSelectComputerSettings("")
'        If dt.Rows.Count > 0 Then
'            col = dt.Rows(0)("col")
'        End If
'        Return col
'    End Function
'    Private Sub load_RoomCategory()
'        tblCategory.Controls.Clear()
'        tblCategory.ColumnStyles.Clear()
'        tblCategory.ColumnCount = tblcolumn() - 3
'        tblCategory.RowCount = 1
'        Dim dt As DataTable = rules_MenuCategory.mSelectMenuCategory("")
'        For a As Integer = 0 To tblcolumn() - 3
'            tblCategory.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
'        Next
'        For a As Integer = 0 To dt.Rows.Count - 1
'            Dim myButton = New Button()
'            myButton.Name = dt.Rows(a)("id").ToString
'            myButton.Text = dt.Rows(a)("name")
'            myButton.BackgroundImage = rules_MenuCategory.mGetMenuCategoryImage(dt.Rows(a)("id"))
'            myButton.BackgroundImageLayout = ImageLayout.Stretch
'            myButton.Width = 120
'            myButton.Height = 80
'            myButton.ForeColor = System.Drawing.ColorTranslator.FromHtml(dt.Rows(a)("font_color"))
'            myButton.FlatStyle = FlatStyle.Flat
'            myButton.TextAlign = ContentAlignment.MiddleCenter
'            myButton.BackColor = System.Drawing.ColorTranslator.FromHtml(dt.Rows(a)("back_color"))
'            myButton.Cursor = Cursors.Hand
'            myButton.Font = New Font(myButton.Font.FontFamily(), 10, myButton.Font.Style)
'            myButton.Location = New System.Drawing.Point(15, 15)
'            AddHandler myButton.Click, AddressOf buttonMenuCategory_click
'            tblCategory.Controls.Add(myButton)
'        Next
'    End Sub
'    Dim category_id As Integer = 0
'    Private Sub buttonMenuCategory_click(ByVal sender As System.Object, ByVal e As System.EventArgs)
'        Dim button As Button = DirectCast(sender, Button)
'        category_id = button.Name
'        load_MenuItem(button.Name)
'    End Sub
'    Private Sub load_MenuItem(ByVal category_id As Integer)
'        tblMenuItem.SuspendLayout()

'        tblMenuItem.Controls.Clear()
'        tblMenuItem.ColumnStyles.Clear()
'        tblMenuItem.ColumnCount = tblcolumn() - 3
'        tblMenuItem.RowCount = 1
'        Dim dt As DataTable = menu_data_table
'        For a As Integer = 0 To tblcolumn() - 3
'            tblMenuItem.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
'        Next

'        Dim searchText As String = txtSearch.Text.Replace("'", "''")
'        Dim filterExpr As String = $"name like '%{searchText}%'"
'        If category_id > 0 Then
'            filterExpr &= $" AND category_id={category_id}"
'        End If

'        Dim rows As DataRow() = dt.Select(filterExpr)
'        Dim buttonsToAdd As New List(Of Button)(rows.Length)

'        For Each row As DataRow In dt.Select("name like '%" + txtSearch.Text + "%' AND category_id=" + IIf(category_id > 0, category_id.ToString(), "category_id"))
'            Dim myButton = New Button()
'            myButton.Name = row("id").ToString
'            myButton.Width = 120
'            myButton.Height = 80
'            'myButton.BackgroundImage = rules_MenuItem.mGetMenuItemImage(dt.Rows(a)("id"))
'            'myButton.BackgroundImageLayout = ImageLayout.Stretch
'            myButton.ForeColor = System.Drawing.ColorTranslator.FromHtml(row("font_color"))
'            myButton.BackColor = System.Drawing.ColorTranslator.FromHtml(row("back_color"))
'            myButton.FlatStyle = FlatStyle.Flat
'            myButton.TextAlign = ContentAlignment.MiddleCenter
'            myButton.Text = row("name")
'            myButton.Cursor = Cursors.Hand
'            myButton.Font = New Font(myButton.Font.FontFamily(), 10, myButton.Font.Style)
'            myButton.Location = New System.Drawing.Point(15, 15)
'            AddHandler myButton.Click, AddressOf buttonMenuItem_click
'            'tblMenuItem.Controls.Add(myButton)
'            buttonsToAdd.Add(myButton)
'        Next

'        tblMenuItem.Controls.AddRange(buttonsToAdd.ToArray())

'        tblMenuItem.ResumeLayout
'    End Sub
'    Private Sub buttonMenuItem_click(ByVal sender As System.Object, ByVal e As System.EventArgs)
'        Dim button As Button = DirectCast(sender, Button)
'        Dim frm As New Quantity
'        frm.ShowDialog()
'        If OrderingVariables.mQuantity > 0 Then
'            Dim dt As DataTable = rules_MenuOrdering.mGetMenuItem(button.Name)
'            If dt.Rows.Count > 0 Then
'                With dgMenuOrdering
'                    Dim n As Integer = .Rows.Add()
'                    .Rows.Item(n).Cells(0).Value = dt.Rows(0)("id")
'                    .Rows.Item(n).Cells(1).Value = dt.Rows(0)("name")
'                    .Rows.Item(n).Cells(2).Value = OrderingVariables.mQuantity
'                    .Rows.Item(n).Cells(3).Value = OrderingVariables.mQuantity * dt.Rows(0)("price")
'                    .Rows.Item(n).Cells(4).Value = dt.Rows(0)("location_name")
'                    .Rows.Item(n).Cells(5).Value = dt.Rows(0)("price")
'                    .Rows.Item(n).Cells(6).Value = dt.Rows(0)("cost")
'                    .Rows.Item(n).Cells(7).Value = txtRemarks.Text
'                    .Rows.Item(n).Cells(8).Value = dt.Rows(0)("printer_name")
'                    pole_display.PoleDisplayMessage(dt.Rows(0)("name") & " @" & dt.Rows(0)("price"), OrderingVariables.mQuantity * dt.Rows(0)("price"))
'                End With
'            End If
'        End If
'        getTotals()
'    End Sub
'    Private Sub txtSearch_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtSearch.TextChanged
'        load_MenuItem(category_id)
'    End Sub
'    Private Sub getTotals()
'        Dim total As Decimal = 0.0
'        For Each row As DataGridViewRow In dgMenuOrdering.Rows
'            total += row.Cells(3).Value
'        Next
'        lblTotal.Text = total.ToString("#,##0.00")
'    End Sub
'    Private Sub btnCloseOrder_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCloseOrder.Click
'        btnCloseOrder.Enabled = False
'        Dim tempdt As DataTable
'        If dgMenuOrdering.RowCount > 0 Then
'            pole_display.PoleDisplayMessage("Total", lblTotal.Text)
'            Dim result As String = ""
'            If mGlobalVariables.mTransactionID = 0 Then
'                mGlobalVariables.mTransactionID = rules_MenuOrdering.mInsertTableTransaction(mGlobalVariables.mTableID, mGlobalVariables.mWaiterID, mGlobalVariables.mCustomerCount)

'            End If

'            For Each row As DataGridViewRow In dgMenuOrdering.Rows
'                result = rules_MenuOrdering.mInsertMenuOrderingTransaction(0,
'                                                                           row.Cells(0).Value,
'                                                                           mGlobalVariables.mTransactionID,
'                                                                           row.Cells(1).Value,
'                                                                           row.Cells(5).Value,
'                                                                           row.Cells(2).Value,
'                                                                           row.Cells(6).Value,
'                                                                           row.Cells(7).Value,
'                                                                           order_type_id,
'                                                                           mGlobalVariables.mTableName,
'                                                                           driver,
'                                                                           plate_number,
'                                                                           customer_name,
'                                                                           customer_address,
'                                                                           customer_number)
'            Next
'            Dim dt As New DataTable

'            For Each col As DataGridViewColumn In dgMenuOrdering.Columns
'                dt.Columns.Add(col.HeaderText, IIf(col.HeaderText = "QTY", GetType(Decimal), GetType(String)))
'            Next

'            For Each row As DataGridViewRow In dgMenuOrdering.Rows
'                Dim dRow As DataRow = dt.NewRow()
'                For Each cell As DataGridViewCell In row.Cells
'                    dRow(cell.ColumnIndex) = cell.Value
'                Next
'                dt.Rows.Add(dRow)
'            Next
'            tempdt = rules_companyProfile.mSelectCompanyProfile("")
'            If tempdt.Rows.Count > 0 Then
'                If tempdt.Rows(0)("print_on_locations") = True Then
'                    ClaimStub(dt)
'                    process_summary(dt)
'                    process_order(dt)
'                Else
'                    If mGlobalVariables.mPrintProcessSummary = True Then
'                        process_summary(dt)
'                    End If

'                End If
'            End If

'            tempdt = rules_ComputerSettings.mSelectComputerSettings("")
'            If tempdt.Rows.Count > 0 Then
'                If tempdt.Rows(0)("resto_type_sit_down") Then
'                    pole_display.PoleDisplayMessage("**Next Customer**", "")
'                Else
'                    Dim frm As New FormPayment
'                    frm.ShowDialog()
'                End If
'            End If
'            Me.DialogResult = System.Windows.Forms.DialogResult.OK

'        End If
'        Me.Close()
'    End Sub
'    Private Sub ClaimStub(ByVal dt As DataTable)
'        Dim distinctDT As DataTable = dt.DefaultView.ToTable(True, "Location")
'        For a As Integer = 0 To distinctDT.Rows.Count - 1
'            Dim index As New List(Of classOrdering)
'            'Dim rowTOtal As DataRow
'            Dim total_qty As Decimal
'            index = classOrdering.kitchen(dt.Select("Location='" & distinctDT.Rows(a)("Location") & "'"))
'            total_qty = dt.Compute("SUM(QTY)", "Location='" & distinctDT.Rows(a)("Location") & "'")
'            Dim temp_dt() As DataRow = dt.Select("Location='" & distinctDT.Rows(a)("Location") & "'")

'            Dim param_location As String = temp_dt(0)("Location")
'            Dim printer_name As String = temp_dt(0)("PrinterName")
'            Dim remarks As String = temp_dt(0)("Remarks")
'            Dim report As New ReportDocument
'            report = New crptOrders
'            report.SetDataSource(index)
'            report.SetParameterValue("room", mGlobalVariables.mTableName)
'            report.SetParameterValue("transaction_no", mGlobalVariables.mTransactionID)
'            report.SetParameterValue("total_items", total_qty)
'            report.SetParameterValue("report_title", "Claim Stub")
'            report.SetParameterValue("location", param_location)
'            report.SetParameterValue("remarks", remarks)
'            report.SetParameterValue("order_type", order_type)
'            report.SetParameterValue("transaction_count", rules_table.mGetTransactionCount())
'            report.SetParameterValue("customer_name", customer_name)
'            report.SetParameterValue("customer_address", customer_address)
'            report.SetParameterValue("customer_number", customer_number)
'            report.PrintOptions.ApplyPageMargins(printing.mGetPrinterMargin())
'            'report.PrintOptions.PrinterName = printer_name
'            report.PrintToPrinter(1, False, 0, 0)
'            report.Close()
'            report.Dispose()
'            'report.
'            'CrystalReportViewer1.DisplayGroupTree = False
'            'CrystalReportViewer1.PrintMode = CrystalDecisions.Web.PrintMode.Pdf

'        Next
'    End Sub
'    Private Sub process_summary(ByVal dt As DataTable)

'        Dim index As New List(Of classOrdering)
'        'Dim rowTOtal As DataRow
'        Dim total_qty As Decimal
'        index = classOrdering.kitchen(dt.Select(""))
'        total_qty = dt.Compute("SUM(Qty)", "")
'        Dim report As New ReportDocument
'        report = New crptOrders
'        report.SetDataSource(index)
'        report.SetParameterValue("room", mGlobalVariables.mTableName)
'        report.SetParameterValue("transaction_no", mGlobalVariables.mTransactionID)
'        report.SetParameterValue("total_items", total_qty)
'        report.SetParameterValue("report_title", "Process Summary")
'        report.SetParameterValue("location", "")
'        report.SetParameterValue("remarks", "")
'        report.SetParameterValue("order_type", order_type)
'        report.SetParameterValue("customer_name", customer_name)
'        report.SetParameterValue("customer_address", customer_address)
'        report.SetParameterValue("customer_number", customer_number)
'        report.SetParameterValue("transaction_count", rules_table.mGetTransactionCount())
'        Dim tempDT As DataTable = rules_ComputerSettings.mSelectComputerSettings("")
'        If tempDT.Rows.Count > 0 Then
'            report.PrintOptions.PrinterName = tempDT.Rows(0)("process_summary_location")
'        End If
'        report.PrintOptions.ApplyPageMargins(printing.mGetPrinterMargin())
'        report.PrintToPrinter(1, False, 0, 0)
'        report.Close()
'        report.Dispose()
'        'report.
'        'CrystalReportViewer1.DisplayGroupTree = False
'        'CrystalReportViewer1.PrintMode = CrystalDecisions.Web.PrintMode.Pdf


'    End Sub

'    Private Sub process_order(ByVal dt As DataTable)

'        Dim distinctDT As DataTable = dt.DefaultView.ToTable(True, "Location")
'        For a As Integer = 0 To distinctDT.Rows.Count - 1
'            Dim index As New List(Of classOrdering)
'            'Dim rowTOtal As DataRow
'            Dim total_qty As Decimal
'            index = classOrdering.kitchen(dt.Select("Location='" & distinctDT.Rows(a)("Location") & "'"))
'            total_qty = dt.Compute("SUM(QTY)", "Location='" & distinctDT.Rows(a)("Location") & "'")
'            Dim temp_dt() As DataRow = dt.Select("Location='" & distinctDT.Rows(a)("Location") & "'")

'            Dim param_location As String = temp_dt(0)("Location")
'            Dim printer_name As String = temp_dt(0)("PrinterName")
'            Dim remarks As String = temp_dt(0)("Remarks")
'            Dim report As New ReportDocument
'            report = New crptOrders
'            report.SetDataSource(index)
'            report.SetParameterValue("room", mGlobalVariables.mTableName)
'            report.SetParameterValue("transaction_no", mGlobalVariables.mTransactionID)
'            report.SetParameterValue("total_items", total_qty)
'            report.SetParameterValue("report_title", "Process Order")
'            report.SetParameterValue("location", param_location)
'            report.SetParameterValue("remarks", remarks)
'            report.SetParameterValue("order_type", order_type)
'            report.SetParameterValue("transaction_count", rules_table.mGetTransactionCount())
'            report.SetParameterValue("customer_name", customer_name)
'            report.SetParameterValue("customer_address", customer_address)
'            report.SetParameterValue("customer_number", customer_number)
'            report.PrintOptions.PrinterName = printer_name
'            report.PrintOptions.ApplyPageMargins(printing.mGetPrinterMargin())
'            report.PrintToPrinter(1, False, 0, 0)
'            report.Close()
'            report.Dispose()

'            'report.
'            'CrystalReportViewer1.DisplayGroupTree = False
'            'CrystalReportViewer1.PrintMode = CrystalDecisions.Web.PrintMode.Pdf

'        Next
'    End Sub
'    Dim order_type_id As Integer = 0
'    Dim order_type As String = ""
'    Dim driver As String = ""
'    Dim plate_number As String = ""
'    Dim customer_name As String = ""
'    Dim customer_address As String = ""
'    Dim customer_number As String = ""
'    Private Sub FoodOrdering_Shown(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Shown
'        Dim frm As New FormOrderType
'        frm.ShowDialog()
'        order_type_id = frm.OrderType
'        If order_type_id = 1 Then
'            order_type = "DINE-IN"
'        ElseIf order_type_id = 2 Then
'            order_type = "TAKE-OUT"
'        Else
'            order_type = "DELIVERY"
'            customer_name = frm.CustomerName
'            customer_address = frm.CustomerAddress
'            customer_number = frm.CustomerNumber
'            driver = frm.Driver
'            plate_number = frm.PlateNumber
'        End If
'        'For paotsin
'        'order_type_id = 1
'        'order_type = "DINE-IN"
'    End Sub

'    Private Sub dgMenuOrdering_CellEndEdit(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgMenuOrdering.CellEndEdit
'        Dim i As Integer = dgMenuOrdering.CurrentRow.Index
'        dgMenuOrdering.Item(3, i).Value = dgMenuOrdering.Item(2, i).Value * dgMenuOrdering.Item(5, i).Value
'        getTotals()
'    End Sub

'    Private Sub dgMenuOrdering_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles dgMenuOrdering.KeyDown
'        If e.KeyCode = Keys.Delete Then
'            If MsgBox("Are you sure you want to delete selected records?", MsgBoxStyle.YesNo) = vbYes Then
'                For Each cell As DataGridViewCell In dgMenuOrdering.SelectedCells
'                    dgMenuOrdering.Rows.Remove(dgMenuOrdering.Rows(cell.RowIndex))
'                Next
'                getTotals()
'            End If
'        End If
'    End Sub

'    Private Sub btnDelete_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDelete.Click
'        If MsgBox("Are you sure you want to delete selected records?", MsgBoxStyle.YesNo) = vbYes Then
'            For Each cell As DataGridViewCell In dgMenuOrdering.SelectedCells
'                dgMenuOrdering.Rows.Remove(dgMenuOrdering.Rows(cell.RowIndex))
'            Next
'            getTotals()
'        End If
'    End Sub

'    Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer1.Tick
'        Dim current_date_n_time As DateTime
'        current_date_n_time = Date.Now
'    End Sub
'End Class

Imports Codes
Imports CommonFunction
Imports System.Windows.Forms
Imports System.Drawing
Imports GlobalVariables
Imports CrystalDecisions.CrystalReports.Engine
Imports PoleDisplay
Imports Payment
Imports Reports
Imports System.Configuration
Public Class FoodOrdering
    Dim rules_MenuCategory As New MenuCategoryCodes
    Dim rules_MenuItem As New MenuItemCodes
    Dim rules_ComputerSettings As New ComputerSettingsCodes
    Dim rules_MenuOrdering As New MenuOrderingCodes
    Dim rules_companyProfile As New CompanyProfileCodes
    Dim pole_display As New PoleDisplayCodes
    Dim rules_table As New TablesCodes
    Dim rules_report As New Printing
    Dim printing As New Printing
    Dim menu_data_table As New DataTable
    Dim computer_settings_data_table As New DataTable
    Dim new_order_dt As New DataTable
    Dim print_on_location As Boolean
    ' ============================================================================
    ' [FIX] Responsive layout + buttons created once + drag-to-scroll
    '       (see APPLY-ordering.md). No designer changes needed.
    ' ============================================================================

    ' True = ask the quantity on every tap (old behaviour). False = tap adds 1, use - / + in the grid.
    Private Const ASK_QUANTITY As Boolean = False

    ' False = menu tiles show the name only, like the old buttons. True = name + price.
    Private Const SHOW_PRICE As Boolean = False

    ' [FIX] Drawn tiles: one control per panel instead of one Button per item
    Private pnlCategory As CommonControls.qTilePanel
    Private pnlMenu As CommonControls.qTilePanel
    Private tlpContent As TableLayoutPanel
    Private lblOrderInfo As Label
    Private ReadOnly allMenuTiles As New List(Of CommonControls.qTilePanel.Tile)   ' built once, filtered in memory
    Private loadedImages As Dictionary(Of Integer, Image)
    Private WithEvents searchTimer As New Timer With {.Interval = 250}
    Private Shared ReadOnly TileFont As New Font("Segoe UI", 10.0!, FontStyle.Bold)
    Private Const CAT_W As Integer = 130, CAT_H As Integer = 56
    Private Const MENU_W As Integer = 150, MENU_H As Integer = 84
    Private colMinus As DataGridViewButtonColumn
    Private colPlus As DataGridViewButtonColumn
    Dim category_id As Integer = 0

    ' [FIX] Data for the buttons, read on a background thread while the order type dialog is open
    Private Class MenuData
        Public Settings As DataTable
        Public Menu As DataTable
        Public Categories As DataTable
        Public Images As New Dictionary(Of Integer, Image)
    End Class
    Private loadTask As System.Threading.Tasks.Task(Of MenuData)

    ' Uses its own Codes objects so nothing is shared with the screen's thread
    Private Shared Function LoadMenuData() As MenuData
        Dim d As New MenuData
        Dim cats As New MenuCategoryCodes
        d.Settings = New ComputerSettingsCodes().mSelectComputerSettings("")
        d.Menu = New MenuItemCodes().mSelectMenuItemFoodOrdering(0, "")
        d.Categories = cats.mSelectMenuCategory("")
        For Each row As DataRow In d.Categories.Rows
            d.Images(CInt(row("id"))) = cats.mGetMenuCategoryImage(row("id"))
        Next
        Return d
    End Function

    ' [FIX] Paint the whole form in one pass: no flicker while the docked panels and buttons settle
    Protected Overrides ReadOnly Property CreateParams() As CreateParams
        Get
            Dim cp As CreateParams = MyBase.CreateParams
            cp.ExStyle = cp.ExStyle Or &H2000000   ' WS_EX_COMPOSITED
            Return cp
        End Get
    End Property

    Private Sub FoodOrdering_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Ordering.CrystalWarmUp.Start()
        'VersionLabel.Text = mGlobalVariables.mVersion
        loadTask = System.Threading.Tasks.Task.Run(Function() LoadMenuData())   ' starts now, no waiting
        BuildLayout()
        SetupOrderGrid()
        UpdateResponsive()
        Label3.Text = "Menu (loading...)"
    End Sub

    ' [FIX] Runs after the order type dialog; by then the data is usually ready
    Private Async Function FinishLoadingAsync() As System.Threading.Tasks.Task
        Dim data As MenuData
        Try
            data = Await loadTask
        Catch ex As Exception
            Label3.Text = "Menu"
            MsgBox("Could not load the menu: " & ex.Message, MsgBoxStyle.Critical, "qResto")
            Return
        End Try
        computer_settings_data_table = data.Settings
        menu_data_table = data.Menu

        ' Hidden while the buttons are added, then shown once: one layout, one paint
        loadedImages = data.Images
        BuildCategoryTiles(data)
        BuildMenuTiles()
        ApplyMenuFilter()
        Label3.Text = "Menu"

        ' Moved from Load: the first Crystal print is slow and used to delay the whole screen
        If mGlobalVariables.mPrintORHeaderFirst = True Then
            If mGlobalVariables.mTransactionID = 0 Then
                rules_report.PrintORHeader(mGlobalVariables.mTableName, mGlobalVariables.mUserName)
            End If
        End If
    End Function

    ' Moves the designer's controls into docked layout panels at runtime,
    ' so the screen fits 1366x768, 1024x768 and 1280x1024 without designer edits.
    Private Sub BuildLayout()
        Me.SuspendLayout()

        ' Header: title | table, order type, waiter ........ version | close
        Dim header As New Panel With {.Dock = DockStyle.Fill, .Margin = New Padding(0)}
        lblOrderInfo = New Label With {.Dock = DockStyle.Fill, .ForeColor = Color.White,
            .Font = New Font("Segoe UI", 12.0!), .TextAlign = ContentAlignment.MiddleLeft,
            .Padding = New Padding(12, 0, 0, 0)}
        Label1.AutoSize = False : Label1.Dock = DockStyle.Left : Label1.Width = 160
        Label1.TextAlign = ContentAlignment.MiddleLeft
        CloseButton1.Dock = DockStyle.Right
        'VersionLabel.AutoSize = False : VersionLabel.Dock = DockStyle.Right : VersionLabel.Width = 180
        'VersionLabel.TextAlign = ContentAlignment.MiddleRight
        header.Controls.Add(lblOrderInfo)     ' the Fill control first, then the docked sides
        header.Controls.Add(Label1)
        'header.Controls.Add(VersionLabel)
        header.Controls.Add(CloseButton1)

        ' Black/lime total bar (same look)
        lblTotal.AutoSize = False : lblTotal.Dock = DockStyle.Fill : lblTotal.Margin = New Padding(0)
        lblTotal.TextAlign = ContentAlignment.MiddleRight

        ' Left side: Category / buttons / Search / Menu / buttons
        pnlCategory = New CommonControls.qTilePanel With {.Dock = DockStyle.Fill, .Margin = New Padding(0),
            .TileWidth = CAT_W, .TileHeight = CAT_H, .TileSpacing = 6, .Font = TileFont}
        pnlMenu = New CommonControls.qTilePanel With {.Dock = DockStyle.Fill, .Margin = New Padding(0),
            .TileWidth = MENU_W, .TileHeight = MENU_H, .TileSpacing = 6, .Font = TileFont}
        AddHandler pnlCategory.TileClicked, AddressOf Category_TileClicked
        AddHandler pnlMenu.TileClicked, AddressOf Menu_TileClicked
        txtSearch.Dock = DockStyle.Fill
        Label2.Margin = New Padding(0, 4, 0, 4) : Label3.Margin = New Padding(0, 4, 0, 4)

        Dim leftSide As New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 1, .RowCount = 5, .Margin = New Padding(0)}
        leftSide.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        leftSide.RowStyles.Add(New RowStyle(SizeType.AutoSize))                  ' "Category"
        leftSide.RowStyles.Add(New RowStyle(SizeType.Absolute, 6 + (CAT_H + 6) * 2))  ' 2 rows of categories, then drag to see more
        leftSide.RowStyles.Add(New RowStyle(SizeType.AutoSize))                  ' search box
        leftSide.RowStyles.Add(New RowStyle(SizeType.AutoSize))                  ' "Menu"
        leftSide.RowStyles.Add(New RowStyle(SizeType.Percent, 100))              ' menu buttons
        leftSide.Controls.Add(Label2, 0, 0)
        leftSide.Controls.Add(pnlCategory, 0, 1)
        leftSide.Controls.Add(txtSearch, 0, 2)
        leftSide.Controls.Add(Label3, 0, 3)
        leftSide.Controls.Add(pnlMenu, 0, 4)

        ' Right side: Remarks / order grid / Delete + Close Order
        Dim remarksRow As New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 2, .RowCount = 1, .AutoSize = True, .Margin = New Padding(0, 0, 0, 6)}
        remarksRow.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        remarksRow.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        Label4.Anchor = AnchorStyles.Left : txtRemarks.Dock = DockStyle.Fill
        remarksRow.Controls.Add(Label4, 0, 0)
        remarksRow.Controls.Add(txtRemarks, 1, 0)

        Dim buttonsRow As New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 2, .RowCount = 1, .Margin = New Padding(0, 8, 0, 0)}
        buttonsRow.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50))
        buttonsRow.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50))
        btnDelete.Dock = DockStyle.Fill : btnCloseOrder.Dock = DockStyle.Fill
        buttonsRow.Controls.Add(btnDelete, 0, 0)
        buttonsRow.Controls.Add(btnCloseOrder, 1, 0)

        dgMenuOrdering.Dock = DockStyle.Fill
        Dim rightSide As New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 1, .RowCount = 3, .Margin = New Padding(12, 0, 0, 0)}
        rightSide.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        rightSide.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        rightSide.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
        rightSide.RowStyles.Add(New RowStyle(SizeType.Absolute, 74))
        rightSide.Controls.Add(remarksRow, 0, 0)
        rightSide.Controls.Add(dgMenuOrdering, 0, 1)
        rightSide.Controls.Add(buttonsRow, 0, 2)

        tlpContent = New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 2, .RowCount = 1, .Padding = New Padding(12, 8, 12, 12), .Margin = New Padding(0)}
        tlpContent.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        tlpContent.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 520))
        tlpContent.Controls.Add(leftSide, 0, 0)
        tlpContent.Controls.Add(rightSide, 1, 0)

        Dim root As New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 1, .RowCount = 3, .Margin = New Padding(0)}
        root.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        root.RowStyles.Add(New RowStyle(SizeType.Absolute, 52))
        root.RowStyles.Add(New RowStyle(SizeType.Absolute, 84))
        root.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
        root.Controls.Add(header, 0, 0)
        root.Controls.Add(lblTotal, 0, 1)
        root.Controls.Add(tlpContent, 0, 2)

        ' The old fixed grids stay in the designer but are no longer used
        tblCategory.Visible = False
        tblMenuItem.Visible = False

        Me.Controls.Add(root)
        root.BringToFront()
        AddHandler Me.Resize, Sub() UpdateResponsive()
        Me.ResumeLayout(True)
    End Sub

    ' Order panel width steps down on narrower (square) monitors.
    Private Sub UpdateResponsive()
        If tlpContent Is Nothing Then Return
        Dim w As Integer = Me.ClientSize.Width
        Dim orderW As Integer = If(w >= 1360, 520, If(w >= 1260, 480, 400))
        tlpContent.ColumnStyles(1).Width = orderW
        clmnRemarks.Width = If(orderW >= 480, 120, 96)
    End Sub

    Private Sub SetupOrderGrid()
        dgMenuOrdering.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgMenuOrdering.MultiSelect = True
        dgMenuOrdering.AllowUserToAddRows = False
        dgMenuOrdering.RowTemplate.Height = 44
        clmnQTY.ReadOnly = True      ' no typing in QTY: no letters, no zero or negative quantities
        colMinus = New DataGridViewButtonColumn With {.Name = "clmnMinus", .HeaderText = "", .Text = "-", .UseColumnTextForButtonValue = True, .Width = 40, .FlatStyle = FlatStyle.Flat}
        colPlus = New DataGridViewButtonColumn With {.Name = "clmnPlus", .HeaderText = "", .Text = "+", .UseColumnTextForButtonValue = True, .Width = 40, .FlatStyle = FlatStyle.Flat}
        ' Added at the END so every existing Cells(0..8) index stays the same; displayed beside QTY
        dgMenuOrdering.Columns.Add(colMinus)
        dgMenuOrdering.Columns.Add(colPlus)
        colMinus.DisplayIndex = clmnQTY.DisplayIndex
        colPlus.DisplayIndex = clmnQTY.DisplayIndex + 1
    End Sub

    ' [FIX] Same as the old FromHtml call, but trimmed (CHAR columns are padded with spaces).
    ' Blank -> Color.Empty, so the button takes the screen's colour like the old code did.
    ' An unreadable value no longer crashes; it is written to the Output window instead.
    Private Function SafeColor(ByVal value As Object) As Color
        If value Is Nothing OrElse IsDBNull(value) Then Return Color.Empty
        Dim s As String = CStr(value).Trim()
        If s = "" Then Return Color.Empty
        Try
            Return ColorTranslator.FromHtml(s)
        Catch ex As Exception
            System.Diagnostics.Debug.WriteLine("qResto ordering: unreadable colour '" & s & "'")
            Return Color.Empty
        End Try
    End Function

    ' Category tiles: "All Items" first (category 0 = all). Colours straight from the database.
    Private Sub BuildCategoryTiles(ByVal data As MenuData)
        Dim tiles As New List(Of CommonControls.qTilePanel.Tile)
        tiles.Add(New CommonControls.qTilePanel.Tile With {.Id = 0, .Text = "All Items", .Fore = Color.White, .Back = Color.DarkSlateGray})
        For Each row As DataRow In data.Categories.Rows
            Dim id As Integer = CInt(row("id"))
            tiles.Add(New CommonControls.qTilePanel.Tile With {
                .id = id,
                .Text = CStr(row("name")),
                .Fore = SafeColor(row("font_color")),
                .Back = SafeColor(row("back_color")),
                .Image = If(data.Images.ContainsKey(id), data.Images(id), Nothing)})
        Next
        pnlCategory.SetTiles(tiles)
        pnlCategory.SelectedId = category_id
    End Sub

    ' Menu tiles: plain data, created once. Category and search only choose which ones to show.
    Private Sub BuildMenuTiles()
        Dim hasPrice As Boolean = SHOW_PRICE AndAlso menu_data_table.Columns.Contains("price")
        For Each row As DataRow In menu_data_table.Rows
            Dim caption As String = CStr(row("name"))
            If hasPrice AndAlso Not IsDBNull(row("price")) Then caption &= vbCrLf & CDec(row("price")).ToString("#,##0.00")
            allMenuTiles.Add(New CommonControls.qTilePanel.Tile With {
                .Id = CInt(row("id")),
                .Text = caption,
                .Fore = SafeColor(row("font_color")),
                .Back = SafeColor(row("back_color")),
                .Tag = row})
        Next
    End Sub

    ' In memory, no database call: instant, and apostrophes are safe
    Private Sub ApplyMenuFilter()
        Dim q As String = txtSearch.Text.Trim().ToLowerInvariant()
        Dim shown As New List(Of CommonControls.qTilePanel.Tile)
        For Each t As CommonControls.qTilePanel.Tile In allMenuTiles
            Dim row As DataRow = DirectCast(t.Tag, DataRow)
            Dim inCategory As Boolean = (category_id = 0) OrElse (CInt(row("category_id")) = category_id)
            Dim matches As Boolean = (q = "") OrElse CStr(row("name")).ToLowerInvariant().Contains(q)
            If inCategory AndAlso matches Then shown.Add(t)
        Next
        pnlMenu.SetTiles(shown)
        pnlMenu.AutoScrollPosition = New Point(0, 0)
    End Sub

    Private Sub Category_TileClicked(ByVal sender As Object, ByVal e As CommonControls.qTilePanel.TileClickedEventArgs)
        category_id = e.Id
        pnlCategory.SelectedId = e.Id          ' lime border on the open category
        pnlCategory.Invalidate()
        ApplyMenuFilter()
    End Sub

    Private Sub Menu_TileClicked(ByVal sender As Object, ByVal e As CommonControls.qTilePanel.TileClickedEventArgs)
        Menu_ItemClick(DirectCast(e.Tile.Tag, DataRow))
    End Sub

    ' Category images belong to the form: released when it closes
    Private Sub FoodOrdering_FormClosed(ByVal sender As Object, ByVal e As FormClosedEventArgs) Handles MyBase.FormClosed
        searchTimer.Stop()
        If loadedImages IsNot Nothing Then
            For Each img As Image In loadedImages.Values
                If img IsNot Nothing Then img.Dispose()
            Next
            loadedImages.Clear()
        End If
    End Sub

    Private Sub Menu_ItemClick(ByVal menuRow As DataRow)
        Dim qty As Decimal = 1D
        If ASK_QUANTITY Then
            OrderingVariables.mQuantity = 0
            Dim frm As New Quantity
            frm.ShowDialog()
            qty = OrderingVariables.mQuantity
            If qty <= 0 Then Return
        End If
        Dim dt As DataTable = rules_MenuOrdering.mGetMenuItem(CStr(menuRow("id")))
        If dt.Rows.Count = 0 Then Return
        Dim id As String = CStr(dt.Rows(0)("id"))
        Dim price As Decimal = CDec(dt.Rows(0)("price"))
        Dim remarks As String = txtRemarks.Text.Trim()

        ' Same item + same remarks -> add to that line; different remarks -> new line (kitchen notes stay apart)
        Dim target As DataGridViewRow = Nothing
        For Each r As DataGridViewRow In dgMenuOrdering.Rows
            If CStr(r.Cells(0).Value) = id AndAlso CStr(If(r.Cells(7).Value, "")) = remarks Then
                target = r
                Exit For
            End If
        Next
        If target Is Nothing Then
            Dim n As Integer = dgMenuOrdering.Rows.Add()
            target = dgMenuOrdering.Rows(n)
            target.Cells(0).Value = dt.Rows(0)("id")
            target.Cells(1).Value = dt.Rows(0)("name")
            target.Cells(2).Value = 0D
            target.Cells(4).Value = dt.Rows(0)("location_name")
            target.Cells(5).Value = price
            target.Cells(6).Value = dt.Rows(0)("cost")
            target.Cells(7).Value = remarks
            target.Cells(8).Value = dt.Rows(0)("printer_name")
        End If
        SetLineQty(target, CDec(target.Cells(2).Value) + qty)
        SelectLine(target.Index)   ' [FIX] current row too, not just highlighted
        pole_display.PoleDisplayMessage(dt.Rows(0)("name") & " @" & price, CDec(target.Cells(3).Value))
        txtSearch.Text = ""
        txtSearch.Focus()
    End Sub

    Private Sub SetLineQty(ByVal row As DataGridViewRow, ByVal qty As Decimal)
        If qty < 1D Then qty = 1D
        row.Cells(2).Value = qty
        row.Cells(3).Value = qty * CDec(row.Cells(5).Value)
        getTotals()
    End Sub

    ' - / + buttons in the order grid
    Private Sub dgMenuOrdering_CellContentClick(ByVal sender As Object, ByVal e As DataGridViewCellEventArgs) Handles dgMenuOrdering.CellContentClick
        If e.RowIndex < 0 Then Return
        Dim row As DataGridViewRow = dgMenuOrdering.Rows(e.RowIndex)
        If dgMenuOrdering.Columns(e.ColumnIndex) Is colPlus Then
            SetLineQty(row, CDec(row.Cells(2).Value) + 1D)
        ElseIf dgMenuOrdering.Columns(e.ColumnIndex) Is colMinus Then
            SetLineQty(row, CDec(row.Cells(2).Value) - 1D)
        End If
    End Sub

    Private Sub txtSearch_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtSearch.TextChanged
        ' Filter once typing pauses, not on every key
        searchTimer.Stop()
        searchTimer.Start()
    End Sub

    Private Sub searchTimer_Tick(ByVal sender As Object, ByVal e As EventArgs) Handles searchTimer.Tick
        searchTimer.Stop()
        ApplyMenuFilter()
    End Sub

    Private Sub getTotals()
        Dim total As Decimal = 0D
        For Each row As DataGridViewRow In dgMenuOrdering.Rows
            If row.Cells(3).Value IsNot Nothing AndAlso Not IsDBNull(row.Cells(3).Value) Then total += CDec(row.Cells(3).Value)
        Next
        lblTotal.Text = total.ToString("#,##0.00")
    End Sub

    ' For DataTable.Select / Compute filters: a quote inside a value must be doubled
    Private Shared Function Esc(ByVal value As Object) As String
        If value Is Nothing OrElse IsDBNull(value) Then Return ""
        Return CStr(value).Replace("'", "''")
    End Function

    Private Sub btnCloseOrder_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCloseOrder.Click
        btnCloseOrder.Enabled = False
        Dim tempdt As DataTable
        If dgMenuOrdering.RowCount > 0 Then
            pole_display.PoleDisplayMessage("Total", lblTotal.Text)
            Dim result As String = ""
            If mGlobalVariables.mTransactionID = 0 Then
                mGlobalVariables.mTransactionID = rules_MenuOrdering.mInsertTableTransaction(mGlobalVariables.mTableID, mGlobalVariables.mWaiterID, mGlobalVariables.mCustomerCount)

            End If

            For Each row As DataGridViewRow In dgMenuOrdering.Rows
                result = rules_MenuOrdering.mInsertMenuOrderingTransaction(0,
                                                                           row.Cells(0).Value,
                                                                           mGlobalVariables.mTransactionID,
                                                                           row.Cells(1).Value,
                                                                           row.Cells(5).Value,
                                                                           row.Cells(2).Value,
                                                                           row.Cells(6).Value,
                                                                           row.Cells(7).Value,
                                                                           order_type_id,
                                                                           mGlobalVariables.mTableName,
                                                                           driver,
                                                                           plate_number,
                                                                           customer_name,
                                                                           customer_address,
                                                                           customer_number)
            Next
            Dim dt As New DataTable

            For Each col As DataGridViewColumn In dgMenuOrdering.Columns
                If TypeOf col Is DataGridViewButtonColumn Then Continue For   ' [FIX] skip - / + columns
                dt.Columns.Add(col.HeaderText, IIf(col.HeaderText = "QTY", GetType(Decimal), GetType(String)))
            Next

            For Each row As DataGridViewRow In dgMenuOrdering.Rows
                Dim dRow As DataRow = dt.NewRow()
                For Each cell As DataGridViewCell In row.Cells
                    If TypeOf cell Is DataGridViewButtonCell Then Continue For   ' [FIX]
                    dRow(cell.ColumnIndex) = If(cell.Value, DBNull.Value)
                Next
                dt.Rows.Add(dRow)
            Next
            tempdt = rules_companyProfile.mSelectCompanyProfile("")
            If tempdt.Rows.Count > 0 Then
                'If tempdt.Rows(0)("print_on_locations") = True Then
                '    ClaimStub(dt)
                '    process_summary(dt)
                '    process_order(dt)
                'Else
                'If mGlobalVariables.mPrintProcessSummary = True Then
                '    process_summary(dt)
                'End If

                print_on_location = tempdt.Rows(0)("print_on_locations")
                new_order_dt = dt

                'End If
            End If

            tempdt = computer_settings_data_table
            If tempdt.Rows.Count > 0 Then
                If tempdt.Rows(0)("resto_type_sit_down") Then
                    pole_display.PoleDisplayMessage("**Next Customer**", "")
                    order_printer(print_on_location)
                Else
                    Dim frm As New FormPayment
                    AddHandler frm.FormClosed, AddressOf frm_Closed_Handler
                    frm.ShowDialog()
                End If
            End If
            Me.DialogResult = System.Windows.Forms.DialogResult.OK

        End If
        print_on_location = False
        Me.Close()
    End Sub

    Private Sub frm_Closed_Handler(sender As Object, e As FormClosedEventArgs)
        order_printer(print_on_location)
    End Sub

    Private Sub order_printer(ByVal print_loc As Boolean)
        Dim pr_claimStubQty As Integer = GetConfigInt("claimStubQty", 1)
        Dim pr_processOrderQty As Integer = GetConfigInt("processOrderQty", 1)
        Dim pr_processSummaryQty As Integer = GetConfigInt("processSummaryQty", 1)

        If print_loc = True Then
            'ClaimStub(new_order_dt)
            'process_summary(new_order_dt)
            'process_order(new_order_dt)
            For i As Integer = 1 To pr_claimStubQty
                ClaimStub(new_order_dt)
            Next

            For i As Integer = 1 To pr_processSummaryQty
                process_summary(new_order_dt)
            Next

            For i As Integer = 1 To pr_processOrderQty
                process_order(new_order_dt)
            Next
        Else
            If mGlobalVariables.mPrintProcessSummary = True Then
                For i As Integer = 1 To pr_processSummaryQty
                    process_summary(new_order_dt)
                Next
            End If
        End If
    End Sub
    Private Sub ClaimStub(ByVal dt As DataTable)
        Dim distinctDT As DataTable = dt.DefaultView.ToTable(True, "Location")
        For a As Integer = 0 To distinctDT.Rows.Count - 1
            Dim index As New List(Of classOrdering)
            'Dim rowTOtal As DataRow
            Dim total_qty As Decimal
            index = classOrdering.kitchen(dt.Select("Location='" & Esc(distinctDT.Rows(a)("Location")) & "'"))
            total_qty = dt.Compute("SUM(QTY)", "Location='" & Esc(distinctDT.Rows(a)("Location")) & "'")
            Dim temp_dt() As DataRow = dt.Select("Location='" & Esc(distinctDT.Rows(a)("Location")) & "'")
            Dim param_location As String = temp_dt(0)("Location")
            Dim printer_name As String = temp_dt(0)("PrinterName")
            Dim remarks As String = temp_dt(0)("Remarks")
            Dim report As New ReportDocument
            report = New crptOrders
            report.SetDataSource(index)
            report.SetParameterValue("room", mGlobalVariables.mTableName)
            report.SetParameterValue("transaction_no", mGlobalVariables.mTransactionID)
            report.SetParameterValue("total_items", total_qty)
            report.SetParameterValue("report_title", "Claim Stub")
            report.SetParameterValue("location", param_location)
            report.SetParameterValue("remarks", remarks)
            report.SetParameterValue("order_type", order_type)
            report.SetParameterValue("transaction_count", rules_table.mGetTransactionCount())
            report.SetParameterValue("customer_name", customer_name)
            report.SetParameterValue("customer_address", customer_address)
            report.SetParameterValue("customer_number", customer_number)
            report.PrintOptions.ApplyPageMargins(printing.mGetPrinterMargin())
            'report.PrintOptions.PrinterName = printer_name
            report.PrintToPrinter(1, False, 0, 0)
            report.Close()
            report.Dispose()
            'report.
            'CrystalReportViewer1.DisplayGroupTree = False
            'CrystalReportViewer1.PrintMode = CrystalDecisions.Web.PrintMode.Pdf

        Next
    End Sub
    Private Sub process_summary(ByVal dt As DataTable)

        Dim index As New List(Of classOrdering)
        'Dim rowTOtal As DataRow
        Dim total_qty As Decimal
        index = classOrdering.kitchen(dt.Select(""))
        total_qty = dt.Compute("SUM(Qty)", "")
        Dim report As New ReportDocument
        report = New crptOrders
        report.SetDataSource(index)
        report.SetParameterValue("room", mGlobalVariables.mTableName)
        report.SetParameterValue("transaction_no", mGlobalVariables.mTransactionID)
        report.SetParameterValue("total_items", total_qty)
        report.SetParameterValue("report_title", "Process Summary")
        report.SetParameterValue("location", "")
        report.SetParameterValue("remarks", "")
        report.SetParameterValue("order_type", order_type)
        report.SetParameterValue("customer_name", customer_name)
        report.SetParameterValue("customer_address", customer_address)
        report.SetParameterValue("customer_number", customer_number)
        report.SetParameterValue("transaction_count", rules_table.mGetTransactionCount())
        report.SetParameterValue("customer_name", customer_name)
        report.SetParameterValue("customer_address", customer_address)
        report.SetParameterValue("customer_number", customer_number)
        Dim tempDT As DataTable = computer_settings_data_table
        If tempDT.Rows.Count > 0 Then
            report.PrintOptions.PrinterName = tempDT.Rows(0)("process_summary_location")
        End If
        report.PrintOptions.ApplyPageMargins(printing.mGetPrinterMargin())
        report.PrintToPrinter(1, False, 0, 0)
        report.Close()
        report.Dispose()
        'report.
        'CrystalReportViewer1.DisplayGroupTree = False
        'CrystalReportViewer1.PrintMode = CrystalDecisions.Web.PrintMode.Pdf


    End Sub

    Private Sub process_order(ByVal dt As DataTable)

        Dim distinctDT As DataTable = dt.DefaultView.ToTable(True, "id")
        For a As Integer = 0 To distinctDT.Rows.Count - 1
            Dim index As New List(Of classOrdering)
            'Dim rowTOtal As DataRow
            Dim total_qty As Decimal
            index = classOrdering.kitchen(dt.Select("id='" & distinctDT.Rows(a)("id") & "'"))
            total_qty = dt.Compute("SUM(Qty)", "id='" & distinctDT.Rows(a)("id") & "'")
            Dim temp_dt() As DataRow = dt.Select("id='" & distinctDT.Rows(a)("id") & "'")

            Dim param_location As String = temp_dt(0)("Location")
            Dim printer_name As String = temp_dt(0)("PrinterName")
            Dim remarks As String = temp_dt(0)("Remarks")
            Dim report As New ReportDocument
            report = New crptOrders
            report.SetDataSource(index)
            report.SetParameterValue("room", mGlobalVariables.mTableName)
            report.SetParameterValue("transaction_no", mGlobalVariables.mTransactionID)
            report.SetParameterValue("total_items", total_qty)
            report.SetParameterValue("report_title", "Process Order")
            report.SetParameterValue("location", param_location)
            report.SetParameterValue("remarks", remarks)
            report.SetParameterValue("order_type", order_type)
            report.SetParameterValue("transaction_count", rules_table.mGetTransactionCount())
            report.SetParameterValue("customer_name", customer_name)
            report.SetParameterValue("customer_address", customer_address)
            report.SetParameterValue("customer_number", customer_number)
            report.PrintOptions.PrinterName = printer_name
            report.PrintOptions.ApplyPageMargins(printing.mGetPrinterMargin())
            report.PrintToPrinter(1, False, 0, 0)
            report.Close()
            report.Dispose()

            'report.
            'CrystalReportViewer1.DisplayGroupTree = False
            'CrystalReportViewer1.PrintMode = CrystalDecisions.Web.PrintMode.Pdf

        Next
    End Sub
    Dim order_type_id As Integer = 0
    Dim order_type As String = ""
    Dim driver As String = ""
    Dim plate_number As String = ""
    Dim customer_name As String = ""
    Dim customer_address As String = ""
    Dim customer_number As String = ""
    Private Async Sub FoodOrdering_Shown(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Shown   ' [FIX] Async
        Dim frm As New FormOrderType
        frm.ShowDialog()
        order_type_id = frm.OrderType
        If order_type_id = 0 Then order_type_id = 1   ' [FIX] closed without choosing -> DINE-IN, not DELIVERY
        If order_type_id = 1 Then
            order_type = "DINE-IN"
        ElseIf order_type_id = 2 Then
            order_type = "TAKE-OUT"
        Else
            order_type = "DELIVERY"
            customer_name = frm.CustomerName
            customer_address = frm.CustomerAddress
            customer_number = frm.CustomerNumber
            driver = frm.Driver
            plate_number = frm.PlateNumber
        End If
        lblOrderInfo.Text = mGlobalVariables.mTableName & "  ·  " & order_type & "  ·  Waiter: " & mGlobalVariables.mWaiterName   ' [FIX]
        'For paotsin
        'order_type_id = 1
        'order_type = "DINE-IN"
        Await FinishLoadingAsync()   ' [FIX] build the buttons now (data was read while the dialog was open)
    End Sub

    Private Sub dgMenuOrdering_CellEndEdit(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgMenuOrdering.CellEndEdit
        ' [FIX] QTY is read-only now (use - / +); only Remarks can be edited in the grid
        getTotals()
    End Sub

    Private Sub dgMenuOrdering_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles dgMenuOrdering.KeyDown
        If e.KeyCode = Keys.Delete Then
            e.Handled = True              ' [FIX] the grid does nothing else with Delete
            e.SuppressKeyPress = True
            ConfirmAndDeleteLines()
        End If
    End Sub

    Private Sub btnDelete_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDelete.Click
        ConfirmAndDeleteLines()           ' [FIX] same path for the button and the Delete key
    End Sub

    Private Sub ConfirmAndDeleteLines()
        If dgMenuOrdering.SelectedCells.Count = 0 Then
            dgMenuOrdering.Focus()
            Return
        End If
        If MsgBox("Are you sure you want to delete selected records?", MsgBoxStyle.YesNo) = vbYes Then
            DeleteSelectedLines()
            getTotals()
        End If
        dgMenuOrdering.Focus()            ' [FIX] focus back on the grid, even after No
    End Sub

    Private Sub DeleteSelectedLines()
        ' [FIX] collect each selected row once, then remove (the old loop removed wrong rows or crashed)
        Dim rows As New List(Of DataGridViewRow)
        For Each cell As DataGridViewCell In dgMenuOrdering.SelectedCells
            Dim r As DataGridViewRow = dgMenuOrdering.Rows(cell.RowIndex)
            If Not rows.Contains(r) AndAlso Not r.IsNewRow Then rows.Add(r)
        Next
        If rows.Count = 0 Then Return

        ' Where the cursor should land: the line that moves up into the first deleted spot
        Dim firstIndex As Integer = Integer.MaxValue
        For Each r As DataGridViewRow In rows
            firstIndex = Math.Min(firstIndex, r.Index)
        Next

        For Each r As DataGridViewRow In rows
            dgMenuOrdering.Rows.Remove(r)
        Next

        SelectLine(Math.Min(firstIndex, dgMenuOrdering.Rows.Count - 1))
    End Sub

    ' [FIX] Select one line and make it the current one, so the next Delete
    ' or - / + works on it straight away. Same result on the first delete as on later ones.
    Private Sub SelectLine(ByVal index As Integer)
        dgMenuOrdering.ClearSelection()
        If index < 0 OrElse index >= dgMenuOrdering.Rows.Count Then
            dgMenuOrdering.CurrentCell = Nothing
            Return
        End If
        Dim row As DataGridViewRow = dgMenuOrdering.Rows(index)
        For Each cell As DataGridViewCell In row.Cells
            If cell.Visible Then
                dgMenuOrdering.CurrentCell = cell      ' moves the cursor, not just the highlight
                Exit For
            End If
        Next
        row.Selected = True
    End Sub

    Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer1.Tick
        Dim current_date_n_time As DateTime
        current_date_n_time = Date.Now
    End Sub

    Private Function GetConfigInt(key As String, Optional defaultValue As Integer = 1) As Integer
        Dim parsed As Integer
        If Integer.TryParse(ConfigurationManager.AppSettings(key), parsed) Then
            Return parsed
        End If
        Return defaultValue
    End Function
End Class