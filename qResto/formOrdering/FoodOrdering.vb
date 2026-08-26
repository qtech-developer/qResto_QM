Imports Codes
Imports CommonFunction
Imports System.Windows.Forms
Imports System.Drawing
Imports GlobalVariables
Imports CrystalDecisions.CrystalReports.Engine
Imports PoleDisplay
Imports Payment
Imports Reports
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
    Private Sub FoodOrdering_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        load_RoomCategory()
        menu_data_table = rules_MenuItem.mSelectMenuItemFoodOrdering(0, "")
        load_MenuItem(category_id)

        If mGlobalVariables.mPrintORHeaderFirst = True Then
            If mGlobalVariables.mTransactionID = 0 Then
                rules_report.PrintORHeader(mGlobalVariables.mTableName, mGlobalVariables.mUserName)
            End If
        End If
    End Sub
    Private Function tblcolumn() As Integer
        Dim col As Integer = 1
        Dim dt As DataTable = rules_ComputerSettings.mSelectComputerSettings("")
        If dt.Rows.Count > 0 Then
            col = dt.Rows(0)("col")
        End If
        Return col
    End Function
    Private Sub load_RoomCategory()
        tblCategory.Controls.Clear()
        tblCategory.ColumnStyles.Clear()
        tblCategory.ColumnCount = tblcolumn() - 3
        tblCategory.RowCount = 1
        Dim dt As DataTable = rules_MenuCategory.mSelectMenuCategory("")
        For a As Integer = 0 To tblcolumn() - 3
            tblCategory.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        Next
        For a As Integer = 0 To dt.Rows.Count - 1
            Dim myButton = New Button()
            myButton.Name = dt.Rows(a)("id").ToString
            myButton.Text = dt.Rows(a)("name")
            myButton.BackgroundImage = rules_MenuCategory.mGetMenuCategoryImage(dt.Rows(a)("id"))
            myButton.BackgroundImageLayout = ImageLayout.Stretch
            myButton.Width = 120
            myButton.Height = 80
            myButton.ForeColor = System.Drawing.ColorTranslator.FromHtml(dt.Rows(a)("font_color"))
            myButton.FlatStyle = FlatStyle.Flat
            myButton.TextAlign = ContentAlignment.MiddleCenter
            myButton.BackColor = System.Drawing.ColorTranslator.FromHtml(dt.Rows(a)("back_color"))
            myButton.Cursor = Cursors.Hand
            myButton.Font = New Font(myButton.Font.FontFamily(), 10, myButton.Font.Style)
            myButton.Location = New System.Drawing.Point(15, 15)
            AddHandler myButton.Click, AddressOf buttonMenuCategory_click
            tblCategory.Controls.Add(myButton)
        Next
    End Sub
    Dim category_id As Integer = 0
    Private Sub buttonMenuCategory_click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Dim button As Button = DirectCast(sender, Button)
        category_id = button.Name
        load_MenuItem(button.Name)
    End Sub
    Private Sub load_MenuItem(ByVal category_id As Integer)
        tblMenuItem.SuspendLayout()

        tblMenuItem.Controls.Clear()
        tblMenuItem.ColumnStyles.Clear()
        tblMenuItem.ColumnCount = tblcolumn() - 3
        tblMenuItem.RowCount = 1
        Dim dt As DataTable = menu_data_table
        For a As Integer = 0 To tblcolumn() - 3
            tblMenuItem.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        Next

        Dim searchText As String = txtSearch.Text.Replace("'", "''")
        Dim filterExpr As String = $"name like '%{searchText}%'"
        If category_id > 0 Then
            filterExpr &= $" AND category_id={category_id}"
        End If

        Dim rows As DataRow() = dt.Select(filterExpr)
        Dim buttonsToAdd As New List(Of Button)(rows.Length)

        For Each row As DataRow In dt.Select("name like '%" + txtSearch.Text + "%' AND category_id=" + IIf(category_id > 0, category_id.ToString(), "category_id"))
            Dim myButton = New Button()
            myButton.Name = row("id").ToString
            myButton.Width = 120
            myButton.Height = 80
            'myButton.BackgroundImage = rules_MenuItem.mGetMenuItemImage(dt.Rows(a)("id"))
            'myButton.BackgroundImageLayout = ImageLayout.Stretch
            myButton.ForeColor = System.Drawing.ColorTranslator.FromHtml(row("font_color"))
            myButton.BackColor = System.Drawing.ColorTranslator.FromHtml(row("back_color"))
            myButton.FlatStyle = FlatStyle.Flat
            myButton.TextAlign = ContentAlignment.MiddleCenter
            myButton.Text = row("name")
            myButton.Cursor = Cursors.Hand
            myButton.Font = New Font(myButton.Font.FontFamily(), 10, myButton.Font.Style)
            myButton.Location = New System.Drawing.Point(15, 15)
            AddHandler myButton.Click, AddressOf buttonMenuItem_click
            'tblMenuItem.Controls.Add(myButton)
            buttonsToAdd.Add(myButton)
        Next

        tblMenuItem.Controls.AddRange(buttonsToAdd.ToArray())

        tblMenuItem.ResumeLayout
    End Sub
    Private Sub buttonMenuItem_click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Dim button As Button = DirectCast(sender, Button)
        Dim frm As New Quantity
        frm.ShowDialog()
        If OrderingVariables.mQuantity > 0 Then
            Dim dt As DataTable = rules_MenuOrdering.mGetMenuItem(button.Name)
            If dt.Rows.Count > 0 Then
                With dgMenuOrdering
                    Dim n As Integer = .Rows.Add()
                    .Rows.Item(n).Cells(0).Value = dt.Rows(0)("id")
                    .Rows.Item(n).Cells(1).Value = dt.Rows(0)("name")
                    .Rows.Item(n).Cells(2).Value = OrderingVariables.mQuantity
                    .Rows.Item(n).Cells(3).Value = OrderingVariables.mQuantity * dt.Rows(0)("price")
                    .Rows.Item(n).Cells(4).Value = dt.Rows(0)("location_name")
                    .Rows.Item(n).Cells(5).Value = dt.Rows(0)("price")
                    .Rows.Item(n).Cells(6).Value = dt.Rows(0)("cost")
                    .Rows.Item(n).Cells(7).Value = txtRemarks.Text
                    .Rows.Item(n).Cells(8).Value = dt.Rows(0)("printer_name")
                    pole_display.PoleDisplayMessage(dt.Rows(0)("name") & " @" & dt.Rows(0)("price"), OrderingVariables.mQuantity * dt.Rows(0)("price"))
                End With
            End If
        End If
        getTotals()
    End Sub
    Private Sub txtSearch_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtSearch.TextChanged
        load_MenuItem(category_id)
    End Sub
    Private Sub getTotals()
        Dim total As Decimal = 0.0
        For Each row As DataGridViewRow In dgMenuOrdering.Rows
            total += row.Cells(3).Value
        Next
        lblTotal.Text = total.ToString("#,##0.00")
    End Sub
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
                dt.Columns.Add(col.HeaderText, IIf(col.HeaderText = "QTY", GetType(Decimal), GetType(String)))
            Next

            For Each row As DataGridViewRow In dgMenuOrdering.Rows
                Dim dRow As DataRow = dt.NewRow()
                For Each cell As DataGridViewCell In row.Cells
                    dRow(cell.ColumnIndex) = cell.Value
                Next
                dt.Rows.Add(dRow)
            Next
            tempdt = rules_companyProfile.mSelectCompanyProfile("")
            If tempdt.Rows.Count > 0 Then
                If tempdt.Rows(0)("print_on_locations") = True Then
                    ClaimStub(dt)
                    process_summary(dt)
                    process_order(dt)
                Else
                    If mGlobalVariables.mPrintProcessSummary = True Then
                        process_summary(dt)
                    End If

                End If
            End If

            tempdt = rules_ComputerSettings.mSelectComputerSettings("")
            If tempdt.Rows.Count > 0 Then
                If tempdt.Rows(0)("resto_type_sit_down") Then
                    pole_display.PoleDisplayMessage("**Next Customer**", "")
                Else
                    Dim frm As New FormPayment
                    frm.ShowDialog()
                End If
            End If
            Me.DialogResult = System.Windows.Forms.DialogResult.OK

        End If
        Me.Close()
    End Sub
    Private Sub ClaimStub(ByVal dt As DataTable)
        Dim distinctDT As DataTable = dt.DefaultView.ToTable(True, "Location")
        For a As Integer = 0 To distinctDT.Rows.Count - 1
            Dim index As New List(Of classOrdering)
            'Dim rowTOtal As DataRow
            Dim total_qty As Decimal
            index = classOrdering.kitchen(dt.Select("Location='" & distinctDT.Rows(a)("Location") & "'"))
            total_qty = dt.Compute("SUM(QTY)", "Location='" & distinctDT.Rows(a)("Location") & "'")
            Dim temp_dt() As DataRow = dt.Select("Location='" & distinctDT.Rows(a)("Location") & "'")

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
        Dim tempDT As DataTable = rules_ComputerSettings.mSelectComputerSettings("")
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

        Dim distinctDT As DataTable = dt.DefaultView.ToTable(True, "Location")
        For a As Integer = 0 To distinctDT.Rows.Count - 1
            Dim index As New List(Of classOrdering)
            'Dim rowTOtal As DataRow
            Dim total_qty As Decimal
            index = classOrdering.kitchen(dt.Select("Location='" & distinctDT.Rows(a)("Location") & "'"))
            total_qty = dt.Compute("SUM(QTY)", "Location='" & distinctDT.Rows(a)("Location") & "'")
            Dim temp_dt() As DataRow = dt.Select("Location='" & distinctDT.Rows(a)("Location") & "'")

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
    Private Sub FoodOrdering_Shown(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Shown
        Dim frm As New FormOrderType
        frm.ShowDialog()
        order_type_id = frm.OrderType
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
        'For paotsin
        'order_type_id = 1
        'order_type = "DINE-IN"
    End Sub

    Private Sub dgMenuOrdering_CellEndEdit(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgMenuOrdering.CellEndEdit
        Dim i As Integer = dgMenuOrdering.CurrentRow.Index
        dgMenuOrdering.Item(3, i).Value = dgMenuOrdering.Item(2, i).Value * dgMenuOrdering.Item(5, i).Value
        getTotals()
    End Sub

    Private Sub dgMenuOrdering_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles dgMenuOrdering.KeyDown
        If e.KeyCode = Keys.Delete Then
            If MsgBox("Are you sure you want to delete selected records?", MsgBoxStyle.YesNo) = vbYes Then
                For Each cell As DataGridViewCell In dgMenuOrdering.SelectedCells
                    dgMenuOrdering.Rows.Remove(dgMenuOrdering.Rows(cell.RowIndex))
                Next
                getTotals()
            End If
        End If
    End Sub

    Private Sub btnDelete_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDelete.Click
        If MsgBox("Are you sure you want to delete selected records?", MsgBoxStyle.YesNo) = vbYes Then
            For Each cell As DataGridViewCell In dgMenuOrdering.SelectedCells
                dgMenuOrdering.Rows.Remove(dgMenuOrdering.Rows(cell.RowIndex))
            Next
            getTotals()
        End If
    End Sub

    Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer1.Tick
        Dim current_date_n_time As DateTime
        current_date_n_time = Date.Now
    End Sub
End Class