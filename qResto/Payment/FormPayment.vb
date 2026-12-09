Imports Codes
Imports CommonFunction
Imports GlobalVariables
Imports System.Windows.Forms
Imports Reports
Imports PoleDisplay
Imports NumberScreen
Imports System.Net.NetworkInformation
Imports System.Drawing.Printing

Public Class FormPayment
    Dim rules As New PaymentCodes
    Dim rules_complimentary As New ComplimentaryCodeCodes
    Dim rules_specialDiscount As New SpecialDiscountCodes
    Dim rules_companyprofile As New CompanyProfileCodes
    Dim com_func As New mCommonFunction
    Dim pole_display As New PoleDisplayCodes
    Dim rules_computersettings As New ComputerSettingsCodes
    Dim printing As New Printing
    Dim senior_citizen_count As Integer
    Dim person_with_disability_count As Integer
    Dim company_count As Integer
    Dim processed_by_user As String
    Dim rulesTable As New TablesCodes
#Region "Mode of Payment"
    Private Sub rbtnCash_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)


    End Sub
#End Region
#Region "Customer Count SC PWD"
    Private Sub txtCustomerCount_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtCustomerCount.ValueChanged
        'txtSCCount.Maximum = txtCustomerCount.Value
        'txtPWDCount.Maximum = txtCustomerCount.Value
        lblTotal.Text = total_text()
        pole_display.PoleDisplayMessage("Amount Due", total_amount_due)
    End Sub

    'Private Sub txtSCCount_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)
    '    txtPWDCount.Maximum = txtCustomerCount.Value - txtSCCount.Value
    '    lblTotal.Text = total_text()
    '    pole_display.PoleDisplayMessage("Amount Due", total_amount_due)
    'End Sub

    'Private Sub txtPWDCount_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)
    '    txtSCCount.Maximum = txtCustomerCount.Value - txtPWDCount.Value
    '    lblTotal.Text = total_text()
    '    pole_display.PoleDisplayMessage("Amount Due", total_amount_due)
    'End Sub
#End Region
#Region "Form Load"
    Private Sub fill_grid()
        com_func.FillGrid(rules.mGetPaymentOrders(mGlobalVariables.mTransactionID), QDataGridView1)
    End Sub
    Private Sub load_information()
        lblTransactionID.Text = mGlobalVariables.mTransactionID
        lblTable.Text = mGlobalVariables.mTableName
        txtCustomerCount.Value = rules.mGetPaymentCustomerCount(mGlobalVariables.mTransactionID)
        lblTotal.Text = total_amount_due()
    End Sub
#End Region
#Region "Special Discount"
    Private Function special_discount_amt() As Decimal
        Dim result As Decimal = 0
        Dim amount As Decimal = 0
        Dim is_percent As Boolean = rbtnSPLPercent.Checked
        If IsNumeric(txtSPLDiscount.Text) Then
            amount = txtSPLDiscount.Text
        Else
            amount = 0
        End If

        If is_percent = True Then
            result = (get_less_vat(regular_customer_total())) * (amount / 100)
        Else
            result = get_less_vat(amount)
        End If
        result = result.ToString("N")
        Return result
    End Function
    Private Function special_discount_vat() As Decimal
        Dim result As Decimal = 0
        Dim amount As Decimal = 0
        Dim is_percent As Boolean = rbtnSPLPercent.Checked
        If IsNumeric(txtSPLDiscount.Text) Then
            amount = txtSPLDiscount.Text
        Else
            amount = 0
        End If

        If is_percent = True Then
            result = get_vat(regular_customer_total() * (amount / 100))
        Else
            result = get_vat(amount)
        End If

        result = result.ToString("N")
        Return result
    End Function
#End Region
#Region "Custom Discount"
    Dim custom_discount_is_percent As Boolean
    Dim custom_discount_text As Decimal
    Private Function custom_discount_amount() As Decimal
        Dim result As Decimal = 0
        Dim amount As Decimal = 0
        Dim is_percent As Boolean = False
        Dim dt As DataTable = rules.mGetPaymentCustomDiscount(txtControlNo.Text)
        If dt.Rows.Count > 0 Then
            amount = dt.Rows(0)("amount")
            is_percent = dt.Rows(0)("is_percent")

            If is_percent = True Then
                result = get_less_vat(regular_customer_total()) * (amount / 100)
            Else
                result = get_less_vat(amount)
            End If
        End If
        custom_discount_is_percent = is_percent
        custom_discount_text = amount
        result = result.ToString("N")
        Return result
    End Function
    Private Function custom_discount_vat() As Decimal
        Dim result As Decimal = 0
        Dim dt As DataTable = rules.mGetPaymentCustomDiscount(txtControlNo.Text)
        If dt.Rows.Count > 0 Then
            Dim amount As Decimal
            Dim is_percent As Boolean
            amount = dt.Rows(0)("amount")
            is_percent = dt.Rows(0)("is_percent")
            If is_percent = True Then
                result = get_vat(regular_customer_total() * (amount / 100))
            Else
                result = get_vat(amount)
            End If
        End If
        result = result.ToString("N")
        Return result
    End Function
#End Region
#Region "Total Order"
    Private Function total_order() As Decimal
        Dim result As Decimal = 0
        If isSplitOrder() = False Then
            For Each row As DataGridViewRow In QDataGridView1.Rows
                result += row.Cells(3).Value
            Next
        Else
            For Each row As DataGridViewRow In QDataGridView1.Rows
                If row.Cells(4).Value = True Then
                    result += row.Cells(3).Value
                End If
            Next
        End If

        result = result.ToString("N")
        Return result
    End Function
    Private Function total_dinein() As Decimal
        Dim result As Decimal = 0
        If isSplitOrder() = False Then
            For Each row As DataGridViewRow In QDataGridView1.Rows
                If row.Cells(9).Value = 1 Then
                    result += row.Cells(3).Value
                End If
            Next
        Else
            For Each row As DataGridViewRow In QDataGridView1.Rows
                If row.Cells(4).Value = True Then
                    If row.Cells(9).Value = 1 Then
                        result += row.Cells(3).Value
                    End If
                End If
            Next
        End If

        result = result.ToString("N")
        Return result
    End Function
    Private Function total_takeout() As Decimal
        Dim result As Decimal = 0
        If isSplitOrder() = False Then
            For Each row As DataGridViewRow In QDataGridView1.Rows
                If row.Cells(9).Value = 2 Then
                    result += row.Cells(3).Value
                End If
            Next
        Else
            For Each row As DataGridViewRow In QDataGridView1.Rows
                If row.Cells(4).Value = True Then
                    If row.Cells(9).Value = 2 Then
                        result += row.Cells(3).Value
                    End If
                End If
            Next
        End If
        result = result.ToString("N")
        Return result
    End Function
    Private Function total_delivery() As Decimal
        Dim result As Decimal = 0
        If isSplitOrder() = False Then
            For Each row As DataGridViewRow In QDataGridView1.Rows
                If row.Cells(9).Value = 3 Then
                    result += row.Cells(3).Value
                End If
            Next
        Else
            For Each row As DataGridViewRow In QDataGridView1.Rows
                If row.Cells(4).Value = True Then
                    If row.Cells(9).Value = 3 Then
                        result += row.Cells(3).Value
                    End If
                End If
            Next
        End If
        result = result.ToString("N")
        Return result
    End Function
    Private Function no_of_items() As Decimal
        Dim result As Decimal = 0
        If isSplitOrder() = False Then
            For Each row As DataGridViewRow In QDataGridView1.Rows
                result += row.Cells(2).Value
            Next
        Else
            For Each row As DataGridViewRow In QDataGridView1.Rows
                If row.Cells(4).Value = True Then
                    result += row.Cells(2).Value
                End If
            Next
        End If

        result = result.ToString("N")
        Return result
    End Function
#End Region
#Region "SC"

    Private Function sc_total_order() As Decimal
        Dim result As Decimal
        Dim sc_count As Integer = senior_citizen_count
        Dim customer_count As Integer = txtCustomerCount.Value
        result = (total_order() / customer_count) * sc_count
        result = result.ToString("N")
        Return result
    End Function
    Private Function SC_discount() As Decimal
        Dim result As Decimal
        Dim sc_count As Integer = senior_citizen_count
        Dim customer_count As Integer = txtCustomerCount.Value

        If mGlobalVariables.mIsVat = False Then
            result = sc_total_order() * 0.2
        Else
            result = (get_less_vat(sc_total_order) * 0.2).ToString("N")
        End If

        Return result.ToString("N")
    End Function
#End Region
#Region "PWD"
    Private Function pwd_total_order() As Decimal
        Dim result As Decimal
        Dim pwd_count As Integer = person_with_disability_count
        Dim customer_count As Integer = txtCustomerCount.Value

        result = (total_order() / customer_count) * pwd_count
        result = result.ToString("N")

        Return result
    End Function
    Private Function PWD_Discount_amount() As Decimal
        Dim result As Decimal = 0
        If mGlobalVariables.mIsVat = True Then
            result = get_less_vat(pwd_total_order) * 0.2
        Else
            result = pwd_total_order() * 0.2
        End If
        result = result.ToString("N")
        Return result
    End Function
    Private Function pwd_vattable_sales() As Decimal
        Dim result As Decimal = 0
        'result = get_less_vat(pwd_total_order) - PWD_Discount_amount()
        result = result.ToString("N")
        Return result
    End Function
    Private Function pwd_vat() As Decimal

        Dim result As Decimal = 0

        result = pwd_vattable_sales() * 0.12
        result = result.ToString("N")
        Return result
    End Function
#End Region
#Region "Regular"
    Private Function regular_customer_total() As Decimal
        Dim result As Decimal
        Dim pwd_count As Integer = person_with_disability_count
        Dim sc_count As Integer = senior_citizen_count
        Dim customer_count As Integer = txtCustomerCount.Value
        result = (total_order() / customer_count) * regular_customer_count()
        result = result.ToString("N")
        Return result
    End Function
    Private Function regular_customer_count() As Integer
        Dim result As Integer = 0

        Dim pwd_count As Integer = person_with_disability_count
        Dim sc_count As Integer = senior_citizen_count
        Dim customer_count As Integer = txtCustomerCount.Value

        result = customer_count - (sc_count + pwd_count)

        Return result

    End Function
    Private Function regular_vat() As Decimal
        Dim result As Decimal = 0

        If isZeroRated() = False Then
            result = (regular_customer_total() - (special_discount_amt() + special_discount_vat() + custom_discount_amount() + custom_discount_vat())) - get_less_vat(regular_customer_total() - (special_discount_amt() + special_discount_vat() + custom_discount_amount() + custom_discount_vat()))
        End If

        result = result.ToString("N")
        Return result
    End Function
#End Region
#Region "Functions"
    Private Function zero_rated_vat() As Decimal
        Dim result As Decimal = 0
        If isZeroRated() Then
            result = get_vat(total_order)
        End If
        result = result.ToString("N")
        Return result
    End Function
    Private Function transaction_startdate() As DateTime
        Dim result As DateTime = Date.Now
        Dim dt As DataTable = rules.mGetTransactionStartDate(mGlobalVariables.mTransactionID)
        If dt.Rows.Count > 0 Then
            result = dt.Rows(0)(0)
        End If
        Return result
    End Function
    Private Function transaction_waiter() As String
        Dim result As String = ""
        Dim dt As DataTable = rules.mGetTransactionWaiter(mGlobalVariables.mTransactionID)
        If dt.Rows.Count > 0 Then
            result = dt.Rows(0)(0)
        End If
        Return result
    End Function
    Private Function isSplitOrder() As Boolean
        Dim result As Boolean = False
        For Each row As DataGridViewRow In QDataGridView1.Rows
            If row.Cells(4).Value = True Then
                result = True
            End If
        Next
        Return result
    End Function
    Private Function getORNo() As String
        Dim result As String = ""

        Dim dt As DataTable = rules.mGetOR
        If dt.Rows.Count > 0 Then
            result = dt.Rows(0)(0)
        End If

        Return result

    End Function
    Private Function getTerminalID() As String
        Dim result As String = ""

        Dim dt As DataTable = rules.mGetTerminalID
        If dt.Rows.Count > 0 Then
            result = dt.Rows(0)(0)
        End If

        Return result

    End Function
    Private Function getTerminalName() As String
        Dim result As String = ""

        Dim dt As DataTable = rules.mGetTerminalName
        If dt.Rows.Count > 0 Then
            result = dt.Rows(0)(0)
        End If

        Return result

    End Function
    Private Function getBranch() As String
        Dim result As String = ""

        Dim dt As DataTable = rules.mGetBranch
        If dt.Rows.Count > 0 Then
            result = dt.Rows(0)(0)
        End If

        Return result
    End Function
    Private Function getResetCount() As String
        Dim result As String = ""

        Dim dt As DataTable = rules.mGetResetCount
        If dt.Rows.Count > 0 Then
            result = dt.Rows(0)(0)
        End If

        Return result
    End Function
    Private Function isZeroRated() As Boolean
        Dim result As Boolean = False

        Dim a As Integer = rules.mGetPaymentIsZeroRated(mGlobalVariables.mTransactionID)
        If a > 0 Then
            result = True
        End If

        Return result

    End Function
    Private Function get_less_vat(ByVal amount As Decimal) As Decimal
        Dim result As Decimal = 0

        result = amount / 1.12
        result = result.ToString("N")
        Return result

    End Function
    Private Function get_vat(ByVal amount As Decimal) As Decimal
        Dim result As Decimal = 0

        result = amount - get_less_vat(amount)
        result = result.ToString("N")
        Return result

    End Function
    Private Function or_less_vat() As Decimal
        Dim result As Decimal = 0

        result = get_vat(sc_total_order() + pwd_total_order()) + zero_rated_vat() + IIf(get_vat(sc_total_order() + pwd_total_order()) = 0, 0, regular_vat)

        result = result.ToString("N")

        Return result

    End Function
    Private Function gross_sales() As Decimal
        Dim result As Decimal = 0

        result = special_discount_amt() + custom_discount_amount() + VAT() + VATable() + VATExempt() + ZeroRated()
        result = result.ToString("N")
        Return result

    End Function
    Private Function gross_sc() As Decimal
        Dim result As Decimal = 0

        result = get_less_vat(sc_total_order) + sc_service_charge() + getServiceChargeVat(sc_service_charge) + sc_delivery_charge() + getDeliveryChargeVat(sc_delivery_charge)
        result = result.ToString("N")
        Return result

    End Function
    Private Function gross_pwd() As Decimal
        Dim result As Decimal = 0

        result = pwd_vattable_sales() + pwd_vat() + pwd_service_charge() + getServiceChargeVat(pwd_service_charge) + pwd_delivery_charge() + getDeliveryChargeVat(pwd_delivery_charge) + get_less_vat(pwd_total_order)
        result = result.ToString("N")
        Return result

    End Function
    Private Function sales_exclusive_of_vat() As Decimal
        Dim result As Decimal = 0
        result = get_less_vat(pwd_total_order() + regular_customer_total())
        result = result.ToString("N")
        Return result
    End Function
    Private Function net_sales() As Decimal
        Dim result As Decimal = 0
        result = sales_exclusive_of_vat() + sc_total_order() - (get_vat(sc_total_order) + PWD_Discount_amount() + SC_discount() + special_discount_amt() + custom_discount_amount())
        result = result.ToString("N")
        Return result
    End Function
    Private Function receipt_total() As Decimal
        Dim result As Decimal = 0
        result = sales_exclusive_of_vat() + delivery_charge_amount() + service_charge_amount() - (PWD_Discount_amount() + SC_discount() + special_discount_amt() + custom_discount_amount())

        result = result.ToString("N")
        Return result
    End Function
    Private Function VAT() As Decimal
        Dim result As Decimal = 0

        result = pwd_vat() + getServiceChargeVat(service_charge_amount) + regular_vat() + getDeliveryChargeVat(delivery_charge_amount)

        result = result.ToString("N")
        Return result
    End Function
    Private Function VATable() As Decimal
        Dim result As Decimal = 0
        If isZeroRated() = False Then
            result = get_less_vat(regular_customer_total() - (special_discount_amt() + special_discount_vat() + custom_discount_amount() + custom_discount_vat()))
        End If
        result = result + service_charge_amount() + delivery_charge_amount() + pwd_vattable_sales()
        result = result.ToString("N")
        Return result
    End Function
    Private Function VATExempt()
        Dim result As Decimal = 0
        result = get_less_vat(sc_total_order() + pwd_total_order())
        result = result.ToString("N")
        Return result
    End Function
    Private Function ZeroRated()
        Dim result As Decimal = 0
        If isZeroRated() = True Then
            result = net_sales()
        End If
        result = result.ToString("N")
        Return result
    End Function
    Private Function SSPT()
        Dim result As Decimal = 0

        result = total_amount_due() - VATExempt()

        result = result.ToString("N")
        Return result
    End Function
    Private Function total_amount_due() As Decimal
        Dim result As Decimal = 0
        Dim less As Decimal = 0
        result = total_order() + pwd_vat() + service_charge_amount() + delivery_charge_amount() + getServiceChargeVat(service_charge_amount) + getDeliveryChargeVat(delivery_charge_amount) + regular_vat()
        less = get_vat(regular_customer_total() + pwd_total_order() + sc_total_order()) + SC_discount() + custom_discount_amount() + special_discount_amt() + PWD_Discount_amount()
        result = result - less
        result = result.ToString("N")
        Return result
    End Function
    Private Function total_payments() As Decimal
        Dim result As Decimal = 0
        Dim cash As Decimal = 0
        Dim credit_card As Decimal = 0
        Dim personal_credit As Decimal = 0
        Dim cheque As Decimal = 0
        Dim gc As Decimal = 0
        Dim gcash As Decimal = 0
        Dim paymaya As Decimal = 0
        Dim credit As Decimal = 0
        Dim food_panda As Decimal = 0
        Dim grab_food As Decimal = 0

        If IsNumeric(txtCash.Text) Then
            cash = txtCash.Text
        End If
        If IsNumeric(txtCCAmount.Text) Then
            credit_card = txtCCAmount.Text
        End If
        If IsNumeric(txtPCAmount.Text) Then
            personal_credit = txtPCAmount.Text
        End If
        If IsNumeric(txtChequeAmount.Text) Then
            cheque = txtChequeAmount.Text
        End If
        If IsNumeric(txtGCAmount.Text) Then
            gc = txtGCAmount.Text
        End If
        If IsNumeric(GcashAmountQTextBoxNumeric.Text) Then
            gcash = GcashAmountQTextBoxNumeric.Text
        End If
        If IsNumeric(PaymayaAmountQTextBoxNumeric.Text) Then
            paymaya = PaymayaAmountQTextBoxNumeric.Text
        End If
        If IsNumeric(CreditAmountQTextBoxNumeric.Text) Then
            credit = CreditAmountQTextBoxNumeric.Text
        End If
        If IsNumeric(FPAmountQTextBoxNumeric.Text) Then
            food_panda = FPAmountQTextBoxNumeric.Text
        End If
        If IsNumeric(GFAmountQTextBoxNumeric.Text) Then
            grab_food = GFAmountQTextBoxNumeric.Text
        End If


        result = cash + credit_card + personal_credit + cheque + gc + gcash + paymaya + credit + food_panda + grab_food

        result = result.ToString("N")
        Return result

    End Function
    Private Function change_amount() As Decimal
        Dim result As Decimal = 0
        result = total_payments() - total_amount_due()
        result = result.ToString("N")
        Return result
    End Function
    Private Function total_text() As String
        Dim result As Decimal = 0
        result = total_amount_due() - total_payments()
        Return result.ToString("#,###0.00")
    End Function

#End Region
#Region "Service Charge"
    Dim settings_service_charge_amount As Decimal
    Private Function service_charge_per_customer() As Decimal
        Dim result As Decimal = 0
        Dim customer_count As Integer = txtCustomerCount.Value
        If total_dinein() > 0 Then
            result = (get_less_vat(total_dinein()) - special_discount_amt() + custom_discount_amount()) / customer_count
        End If
        result = result.ToString("N")
        Return result
    End Function
    Private Function regular_service_charge() As Decimal
        Dim result As Decimal = 0
        If total_dinein() > 0 And regular_customer_count() > 0 Then
            Dim regular_customer_order_with_service_charge As Decimal = (service_charge_per_customer() * regular_customer_count()).ToString("N")
            result = regular_customer_order_with_service_charge * settings_service_charge_amount
        End If
        result = result.ToString("N")

        Return result
    End Function
    Private Function sc_service_charge() As Decimal
        Dim result As Decimal = 0


        Dim sc_count As Integer = senior_citizen_count
        If total_dinein() > 0 And sc_count > 0 Then
            Dim sc_customer_order_with_service_charge As Decimal = (service_charge_per_customer() * sc_count).ToString("N")
            result = (sc_customer_order_with_service_charge - SC_discount()) * settings_service_charge_amount
            result = result.ToString("N")

        End If
        Return result
    End Function
    Private Function pwd_service_charge() As Decimal
        Dim result As Decimal = 0

        Dim pwd_count As Integer = person_with_disability_count
        If total_dinein() > 0 And pwd_count > 0 Then

            Dim pwd_customer_order_with_service_charge As Decimal = (service_charge_per_customer() * pwd_count).ToString("N")
            result = (pwd_customer_order_with_service_charge - PWD_Discount_amount()) * settings_service_charge_amount
            result = result.ToString("N")

        End If
        Return result
    End Function
    Private Function service_charge_amount() As Decimal
        Dim result As Decimal = 0
        If total_dinein() > 0 Then
            result = sc_service_charge() + regular_service_charge() + pwd_service_charge()
        End If
        result = result.ToString("N")
        Return result
    End Function
    Private Function getServiceChargeVat(ByVal amount As Decimal) As Decimal
        Dim result As Decimal = 0
        result = amount * 0.12
        result = result.ToString("N")
        Return result
    End Function
#End Region
#Region "Delivery Charge"
    Dim settings_delivery_charge_percent As Boolean
    Dim settings_delivery_charge_amount As Decimal
    Private Function delivery_charge_per_customer() As Decimal
        Dim result As Decimal = 0
        Dim customer_count As Integer = txtCustomerCount.Value
        If total_delivery() > 0 Then
            result = (get_less_vat(total_delivery()) - (special_discount_amt() + custom_discount_amount())) / customer_count
        End If
        result = result.ToString("N")
        Return result
    End Function
    Private Function regular_delivery_charge() As Decimal
        Dim result As Decimal = 0
        If total_delivery() > 0 And regular_customer_count() > 0 Then
            Dim regular_customer_order_with_delivery_charge As Decimal = (delivery_charge_per_customer() * regular_customer_count()).ToString("N")
            If settings_delivery_charge_percent = True Then
                result = regular_customer_order_with_delivery_charge * settings_delivery_charge_amount
            Else

                result = get_less_vat(settings_delivery_charge_amount) * regular_customer_count()


            End If
        End If
        result = result.ToString("N")
        Return result
    End Function
    Private Function sc_delivery_charge() As Decimal
        Dim result As Decimal = 0

        Dim sc_count As Integer = senior_citizen_count
        If total_delivery() > 0 And sc_count > 0 Then
            Dim sc_customer_order_with_delivery_charge As Decimal = (delivery_charge_per_customer() * sc_count).ToString("N")
            If settings_delivery_charge_percent = True Then
                result = (sc_customer_order_with_delivery_charge - SC_discount()) * settings_delivery_charge_amount
            Else

                result = get_less_vat((settings_delivery_charge_amount / txtCustomerCount.Value)) * sc_count


            End If
        End If
        result = result.ToString("N")
        Return result
    End Function
    Private Function pwd_delivery_charge() As Decimal
        Dim result As Decimal = 0

        Dim pwd_count As Integer = person_with_disability_count
        If total_delivery() > 0 And pwd_count > 0 Then
            Dim pwd_customer_order_with_delivery_charge As Decimal = (delivery_charge_per_customer() * pwd_count).ToString("N")
            If settings_delivery_charge_percent = True Then
                result = (pwd_customer_order_with_delivery_charge - PWD_Discount_amount()) * settings_delivery_charge_amount
            Else

                result = get_less_vat((settings_delivery_charge_amount / txtCustomerCount.Value)) * pwd_count

            End If
        End If
        result = result.ToString("N")
        Return result
    End Function
    Private Function delivery_charge_amount() As Decimal
        Dim result As Decimal = 0
        If total_delivery() > 0 Then
            result = sc_delivery_charge() + regular_delivery_charge() + pwd_delivery_charge()
        End If
        result = result.ToString("N")
        Return result
    End Function
    Private Function getDeliveryChargeVat(ByVal amount As Decimal) As Decimal
        Dim result As Decimal = 0
        result = amount * 0.12
        result = result.ToString("N")
        Return result
    End Function
#End Region
#Region "Billing Statement"

    Private Sub insertBillingStatement(ByVal billing_id As String)
        Dim a As Decimal = gross_pwd()
        Dim b As Decimal = gross_sc()
        Dim result As String = rules.mInsertUpdateBillingStatement(billing_id,
                                                        mGlobalVariables.mTransactionID,
                                                        mGlobalVariables.mCutOffDate,
                                                        Date.Now, txtCustomerCount.Value,
                                                        regular_customer_count,
                                                        senior_citizen_count,
                                                       person_with_disability_count,
                                                        ddlSpecialDiscount.Text,
                                                        special_discount_vat,
                                                        rbtnSPLPercent.Checked,
                                                        IIf(IsNumeric(txtSPLDiscount.Text), txtSPLDiscount.Text, 0),
                                                        special_discount_amt,
                                                        txtControlNo.Text,
                                                        lblHolderName.Text,
                                                        custom_discount_is_percent,
                                                        custom_discount_text,
                                                        custom_discount_vat,
                                                        custom_discount_amount,
                                                        gross_sales(),
                                                        total_dinein,
                                                        total_takeout,
                                                        total_delivery,
                                                        gross_sc(),
                                                        SC_discount,
                                                        gross_pwd(),
                                                        PWD_Discount_amount,
                                                        pwd_vattable_sales,
                                                        pwd_vat,
                                                        regular_customer_total,
                                                        regular_vat,
                                                        regular_service_charge,
                                                        sc_service_charge,
                                                        pwd_service_charge,
                                                        service_charge_amount,
                                                        getServiceChargeVat(regular_service_charge),
                                                        getServiceChargeVat(sc_service_charge),
                                                        getServiceChargeVat(pwd_service_charge),
                                                        getServiceChargeVat(service_charge_amount),
                                                        regular_delivery_charge,
                                                        sc_delivery_charge,
                                                        pwd_delivery_charge,
                                                        delivery_charge_amount,
                                                        getDeliveryChargeVat(regular_delivery_charge),
                                                        getDeliveryChargeVat(sc_delivery_charge),
                                                        getDeliveryChargeVat(pwd_delivery_charge),
                                                        getDeliveryChargeVat(delivery_charge_amount),
                                                        sales_exclusive_of_vat,
                                                        net_sales,
                                                        receipt_total,
                                                        VAT,
                                                        VATable,
                                                        VATExempt,
                                                        ZeroRated,
                                                        SSPT,
                                                        total_amount_due,
                                                        getORNo,
                                                        getTerminalID,
                                                        getTerminalName,
                                                        getBranch,
                                                        getResetCount(),
                                                        False,
                                                        lblTable.Text,
                                                        transaction_waiter,
                                                        transaction_startdate,
                                                        Date.Now,
                                                        mGlobalVariables.mIsVat,
                                                        get_vat(sc_total_order),
                                                        zero_rated_vat,
                                                        service_charge_percentage,
                                                        settings_delivery_charge_amount,
                                                        settings_delivery_charge_percent,
                                                        no_of_items,
                                                        mGlobalVariables.mShiftID,
                                                        total_order,
                                                        sc_total_order,
                                                        pwd_total_order,
                                                        or_less_vat,
                                                        ddlSpecialDiscount.SelectedValue)
    End Sub
    Private Sub insertBillingStatementMenuOrders(ByVal billing_id As String)
        Dim result As String = ""
        If isSplitOrder() = False Then
            For Each row As DataGridViewRow In QDataGridView1.Rows
                result = rules.mInsertBillingStatementMenuOrders(billing_id,
                                                      row.Cells(1).Value,
                                                      row.Cells(5).Value,
                                                      row.Cells(2).Value,
                                                      row.Cells(6).Value,
                                                      row.Cells(3).Value,
                                                      row.Cells(7).Value,
                                                      row.Cells(8).Value,
                                                      row.Cells(9).Value,
                                                      row.Cells(10).Value)
            Next
        Else
            For Each row As DataGridViewRow In QDataGridView1.Rows
                If row.Cells(4).Value = True Then
                    result = rules.mInsertBillingStatementMenuOrders(billing_id,
                                                      row.Cells(1).Value,
                                                      row.Cells(5).Value,
                                                      row.Cells(2).Value,
                                                      row.Cells(6).Value,
                                                      row.Cells(3).Value,
                                                      row.Cells(7).Value,
                                                      row.Cells(8).Value,
                                                      row.Cells(9).Value,
                                                      row.Cells(10).Value)
                End If
            Next
        End If

    End Sub
#End Region
#Region "Payment Functions"
    Private Sub insertPayment(ByVal payment_id As String)
        Dim result As String = rules.mInsertUpdatePayment(payment_id,
                                                        mGlobalVariables.mTransactionID,
                                                        mGlobalVariables.mCutOffDate,
                                                        Date.Now, txtCustomerCount.Value,
                                                        regular_customer_count,
                                                        senior_citizen_count,
                                                        person_with_disability_count,
                                                        ddlSpecialDiscount.Text,
                                                        special_discount_vat,
                                                        rbtnSPLPercent.Checked,
                                                        IIf(IsNumeric(txtSPLDiscount.Text), txtSPLDiscount.Text, 0),
                                                        special_discount_amt,
                                                        txtControlNo.Text,
                                                        lblHolderName.Text,
                                                        custom_discount_is_percent,
                                                        custom_discount_text,
                                                        custom_discount_vat,
                                                        custom_discount_amount,
                                                        gross_sales,
                                                        total_dinein,
                                                        total_takeout,
                                                        total_delivery,
                                                        gross_sc,
                                                        SC_discount,
                                                        gross_pwd,
                                                        PWD_Discount_amount,
                                                        pwd_vattable_sales,
                                                        pwd_vat,
                                                        regular_customer_total,
                                                        regular_vat,
                                                        regular_service_charge,
                                                        sc_service_charge,
                                                        pwd_service_charge,
                                                        service_charge_amount,
                                                        getServiceChargeVat(regular_service_charge),
                                                        getServiceChargeVat(sc_service_charge),
                                                        getServiceChargeVat(pwd_service_charge),
                                                        getServiceChargeVat(service_charge_amount),
                                                        regular_delivery_charge,
                                                        sc_delivery_charge,
                                                        pwd_delivery_charge,
                                                        delivery_charge_amount,
                                                        getDeliveryChargeVat(regular_delivery_charge),
                                                        getDeliveryChargeVat(sc_delivery_charge),
                                                        getDeliveryChargeVat(pwd_delivery_charge),
                                                        getDeliveryChargeVat(delivery_charge_amount),
                                                        sales_exclusive_of_vat,
                                                        net_sales,
                                                        receipt_total,
                                                        VAT,
                                                        VATable,
                                                        VATExempt,
                                                        ZeroRated,
                                                        SSPT,
                                                        total_amount_due,
                                                        getORNo,
                                                        getTerminalID,
                                                        getTerminalName,
                                                        getBranch,
                                                        getResetCount(),
                                                        False,
                                                        lblTable.Text,
                                                        transaction_waiter,
                                                        transaction_startdate,
                                                        Date.Now,
                                                        mGlobalVariables.mIsVat,
                                                        get_vat(sc_total_order),
                                                        zero_rated_vat,
                                                        service_charge_percentage,
                                                        settings_delivery_charge_amount,
                                                        settings_delivery_charge_percent,
                                                        no_of_items,
                                                        mGlobalVariables.mShiftID,
                                                        total_order,
                                                        sc_total_order,
                                                        pwd_total_order,
                                                        or_less_vat,
                                                        ddlSpecialDiscount.SelectedValue,
                                                        processed_by_user)
    End Sub
    Private Sub insertPaymentFoodPanda(ByVal payment_id As String)
        Dim amount As Decimal = com_func.toNumber(FPAmountQTextBoxNumeric.Text)
        If amount > 0 Then
            Dim result As String = rules.mInsertFoodPanda(payment_id, FPDetailsQTextBox.Text, FPOrderNoQTextBox2.Text, amount)
        End If
    End Sub
    Private Sub insertPaymentGrabFood(ByVal payment_id As String)
        Dim amount As Decimal = com_func.toNumber(GFAmountQTextBoxNumeric.Text)
        If amount > 0 Then
            Dim result As String = rules.mInsertGrabFood(payment_id, GFDetailsQTextBox.Text, GFOrderNoQTextBox.Text, amount)
        End If
    End Sub
    Private Sub insertPaymentCash(ByVal payment_id As String)
        Dim amount As Decimal = com_func.toNumber(txtCash.Text)
        If amount > 0 Then
            Dim result As String = rules.mInsertCash(payment_id, amount, change_amount)
        End If
    End Sub
    Private Sub insertPaymentCredit(ByVal payment_id As String)
        Dim amount As Decimal = com_func.toNumber(CreditAmountQTextBoxNumeric.Text)
        If amount > 0 Then
            Dim result As String = rules.mInsertCredit(payment_id, credit_id, amount, CreditRemarksQTextBox.Text)
        End If
    End Sub
    Private Sub insertPaymentCheque(ByVal payment_id As String)
        Dim amount As Decimal = com_func.toNumber(txtChequeAmount.Text)
        If amount > 0 Then
            Dim result As String = rules.mInsertCheque(payment_id, txtChequeDate.Text, txtChequeNo.Text, txtChequeBankName.Text, amount)
        End If
    End Sub
    Private Sub insertPaymentCreditCard(ByVal payment_id As String)
        Dim amount As Decimal = com_func.toNumber(txtCCAmount.Text)
        If amount > 0 Then
            Dim result As String = rules.mInsertCreditCard(payment_id, txtCCExpiryDate.Text, txtCCName.Text, txtCCCardProvider.Text, txtCCCode.Text, txtCCCardNumber.Text, amount, False)
        End If
    End Sub
    Private Sub insertPaymentPersonalCredit(ByVal payment_id As String)
        Dim amount As Decimal = com_func.toNumber(txtPCAmount.Text)
        If amount > 0 Then
            Dim result As String = rules.mInsertPersonalCredit(payment_id, txtPCName.Text, txtPCAddress.Text, txtPCContactNo.Text, amount, txtPCTerms.Text)
        End If
    End Sub
    Private Sub insertPaymentGcash(ByVal payment_id As String)
        Dim amount As Decimal = com_func.toNumber(GcashAmountQTextBoxNumeric.Text)
        If amount > 0 Then
            Dim result As String = rules.mInsertGcash(payment_id, GcashNameQTextBox.Text, GcashNumberQTextBox.Text, GCashRefrenceQTextBox.Text, amount)
        End If
    End Sub
    Private Sub insertPaymentPaymaya(ByVal payment_id As String)
        Dim amount As Decimal = com_func.toNumber(PaymayaAmountQTextBoxNumeric.Text)
        If amount > 0 Then
            Dim result As String = rules.mInsertPaymaya(payment_id, PaymayaNameQTextBox.Text, PaymayaAccountQTextBox.Text, PaymayaRefNumberQTextBox.Text, amount)
        End If
    End Sub
    Private Sub insertPaymentGC(ByVal payment_id As String)
        Dim amount As Decimal = com_func.toNumber(txtGCAmount.Text)
        If amount > 0 Then
            Dim result As String = rules.mInsertGC(payment_id, txtGCCardNo.Text, txtGCCode.Text, amount)
        End If
    End Sub
    Private Sub closeTransaction()

        Dim result As String = rules.mCloseTransaction(mGlobalVariables.mTransactionID)

    End Sub
    Private Sub insertPaymentCustomer(ByVal payment_id As String)
        Dim result As String = rules.mInsertPaymentCustomer(payment_id, mGlobalVariables.mTransactionID)
    End Sub
    Private Sub insertPaymentMenuOrders(ByVal payment_id As String)
        Dim result As String = ""
        If isSplitOrder() = False Then
            For Each row As DataGridViewRow In QDataGridView1.Rows
                result = rules.mInsertPaymentMenuOrders(payment_id,
                                                      row.Cells(1).Value,
                                                      row.Cells(5).Value,
                                                      row.Cells(2).Value,
                                                      row.Cells(6).Value,
                                                      row.Cells(3).Value,
                                                      row.Cells(7).Value,
                                                      row.Cells(8).Value,
                                                      row.Cells(9).Value,
                                                      row.Cells(10).Value,
                                                      row.Cells(11).Value)
            Next
        Else
            For Each row As DataGridViewRow In QDataGridView1.Rows
                If row.Cells(4).Value = True Then
                    result = rules.mInsertPaymentMenuOrders(payment_id,
                                                      row.Cells(1).Value,
                                                      row.Cells(5).Value,
                                                      row.Cells(2).Value,
                                                      row.Cells(6).Value,
                                                      row.Cells(3).Value,
                                                      row.Cells(7).Value,
                                                      row.Cells(8).Value,
                                                      row.Cells(9).Value,
                                                      row.Cells(10).Value,
                                                      row.Cells(11).Value)
                End If
            Next
        End If

    End Sub
    Private Sub updateSplitOrders()
        Dim result As String = ""
        If isSplitOrder() = True Then
            For Each row As DataGridViewRow In QDataGridView1.Rows
                If row.Cells(4).Value = True Then
                    result = rules.mUpdateSplitOrder(row.Cells(0).Value,
                                                      row.Cells(2).Value)
                End If
            Next
        End If

    End Sub
#End Region
#Region "Form Events"
    Private Sub btnClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub
    Private Sub FormPayment_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        QDataGridView1.AutoGenerateColumns = False

        load_delivery_charge_and_service_charge_settings()
        load_information()
        com_func.FillDropDownList("None", rules_specialDiscount.mSelectSpecialDiscount(""), "name", "id", ddlSpecialDiscount)
        fill_grid()
        getCustomer()
        mGetMinimumCustomerCount()
        lblTotal.Text = total_text()

        pole_display.PoleDisplayMessage("Amount Due", total_amount_due)
        Dim dt As DataTable = rules_companyprofile.mSelectCompanyProfile("")
        If dt.Rows.Count > 0 Then
            lblCompanyName.Text = dt.Rows(0)("name")
        End If
        ModeOfPaymentComboBox.SelectedIndex = 0
        BackgroundWorker1.RunWorkerAsync()
    End Sub
    Private Sub btnAddCustomer_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAddCustomer.Click
        Dim frm As New FormPaymentCustomer
        frm.ShowDialog()
        getCustomer()
        mGetMinimumCustomerCount()
        lblTotal.Text = total_text()
        pole_display.PoleDisplayMessage("Amount Due", total_amount_due)
    End Sub
    Private Sub txtSPLDiscount_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtSPLDiscount.TextChanged
        lblTotal.Text = total_text()
        pole_display.PoleDisplayMessage("Amount Due", total_amount_due)
    End Sub
    Private Sub rbtnSPLPercent_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rbtnSPLPercent.CheckedChanged
        lblTotal.Text = total_text()
        pole_display.PoleDisplayMessage("Amount Due", total_amount_due)
    End Sub
    Private Sub rbtnSPLPHP_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rbtnSPLPHP.CheckedChanged
        lblTotal.Text = total_text()
        pole_display.PoleDisplayMessage("Amount Due", total_amount_due)
    End Sub
    Private Sub txtControlNo_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtControlNo.TextChanged
        lblTotal.Text = total_text()
        pole_display.PoleDisplayMessage("Amount Due", total_amount_due)
    End Sub

    Private Sub txtGCAmount_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles txtGCAmount.MouseClick
        Dim amount As Decimal = 0
        If IsNumeric(txtGCAmount.Text) Then
            amount = txtGCAmount.Text
        Else
            amount = 0
        End If
        Dim frm As New FormNumber
        frm.Number = amount
        If frm.ShowDialog = System.Windows.Forms.DialogResult.OK Then
            txtGCAmount.Text = frm.Number
        End If
    End Sub
    Private Sub txtGCAmount_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtGCAmount.TextChanged
        lblTotal.Text = total_text()
    End Sub

    Private Sub txtPCAmount_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles txtPCAmount.MouseClick
        Dim amount As Decimal = 0
        If IsNumeric(txtPCAmount.Text) Then
            amount = txtPCAmount.Text
        Else
            amount = 0
        End If
        Dim frm As New FormNumber
        frm.Number = amount
        If frm.ShowDialog = System.Windows.Forms.DialogResult.OK Then
            txtPCAmount.Text = frm.Number
        End If
    End Sub
    Private Sub txtPCAmount_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtPCAmount.TextChanged
        lblTotal.Text = total_text()
    End Sub

    Private Sub txtCash_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles txtCash.MouseClick
        'Dim amount As Decimal = 0
        'If IsNumeric(txtCash.Text) Then
        '    amount = txtCash.Text
        'Else
        '    amount = 0
        'End If
        'Dim frm As New FormNumber
        'frm.Number = amount
        'If frm.ShowDialog = Windows.Forms.DialogResult.OK Then
        '    txtCash.Text = frm.Number
        'End If
    End Sub
    Private Sub txtCash_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtCash.TextChanged, FPAmountQTextBoxNumeric.TextChanged
        lblTotal.Text = total_text()
    End Sub

    Private Sub txtChequeAmount_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles txtChequeAmount.MouseClick
        Dim amount As Decimal = 0
        If IsNumeric(txtChequeAmount.Text) Then
            amount = txtChequeAmount.Text
        Else
            amount = 0
        End If
        Dim frm As New FormNumber
        frm.Number = amount
        If frm.ShowDialog = System.Windows.Forms.DialogResult.OK Then
            txtChequeAmount.Text = frm.Number
        End If
    End Sub
    Private Sub txtChequeAmount_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtChequeAmount.TextChanged
        lblTotal.Text = total_text()
    End Sub

    Private Sub txtCCAmount_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles txtCCAmount.MouseClick
        Dim amount As Decimal = 0
        If IsNumeric(txtCCAmount.Text) Then
            amount = txtCCAmount.Text
        Else
            amount = 0
        End If
        Dim frm As New FormNumber
        frm.Number = amount
        If frm.ShowDialog = System.Windows.Forms.DialogResult.OK Then
            txtCCAmount.Text = frm.Number
        End If
    End Sub
    Private Sub txtCCAmount_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtCCAmount.TextChanged
        lblTotal.Text = total_text()
    End Sub
    Private Sub QDataGridView1_CellEndEdit(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles QDataGridView1.CellEndEdit
        Dim id As Integer = 0
        Dim i As Integer = QDataGridView1.CurrentRow.Index
        id = QDataGridView1.Item(0, i).Value
        If QDataGridView1.Item(4, i).Value = True Then
            QDataGridView1.Item(2, i).ReadOnly = False
        End If
        Dim dt As DataTable = rules.mGetMinMaxOrderQTY(id)
        If dt.Rows.Count > 0 Then
            If QDataGridView1.Item(2, i).Value < dt.Rows(0)("min_qty") Then
                MsgBox("Minimum quantity for this item is " & dt.Rows(0)("min_qty"), MsgBoxStyle.Information, "qResto")
                QDataGridView1.Item(2, i).Value = dt.Rows(0)("min_qty")
            ElseIf QDataGridView1.Item(2, i).Value > dt.Rows(0)("max_qty") Then
                MsgBox("Maximum quantity for this item is " & dt.Rows(0)("max_qty"), MsgBoxStyle.Information, "qResto")
                QDataGridView1.Item(2, i).Value = dt.Rows(0)("max_qty")
            End If
            If QDataGridView1.Item(4, i).Value = False Then
                QDataGridView1.Item(2, i).Value = dt.Rows(0)("max_qty")
                QDataGridView1.Item(2, i).ReadOnly = True
            End If
        End If
        QDataGridView1.Item(3, i).Value = QDataGridView1.Item(2, i).Value * QDataGridView1.Item(5, i).Value
        lblTotal.Text = total_text()
        pole_display.PoleDisplayMessage("Amount Due", total_amount_due)
    End Sub
    Private Sub btnOK_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnOK.Click
        If CDec(lblTotal.Text) <= 0 Then
            Dim processed_by As New FormProcessedBy
            processed_by.ShowDialog()
            processed_by_user = processed_by.processed_by_user

            processed_by_user = processed_by.processed_by_user
            If (String.IsNullOrEmpty(processed_by_user)) Then
                MsgBox("Please select a user first!", MsgBoxStyle.Exclamation, "qResto")
                Return
            End If


            btnExactAmount.Enabled = False
            btnOK.Enabled = False
            transaction_ok()
        Else
            MsgBox("Not enough cash.", MsgBoxStyle.Exclamation, "Payment")
        End If

    End Sub
    Private Sub transaction_ok()

        'If txtSCCount.Value > 0 Or txtPWDCount.Value > 0 Or isZeroRated() = True Then
        '    If rules.mGetCustomerEncoded(mGlobalVariables.mTransactionID, txtSCCount.Value, txtPWDCount.Value, isZeroRated) = 0 Then
        '        MsgBox("Please add customer first before payment", MsgBoxStyle.Information, "Payment")
        '        Exit Sub
        '    End If
        'End If
        ''closeTransaction()
        StartPrint()
        'Print(eCentre + "Thank You For Your Support!" + eLeft)
        Print(eDrawer)
        EndPrint()
        Dim guid_id As Guid
        guid_id = Guid.NewGuid()
        Dim payment_id As String = guid_id.ToString
        insertPayment(payment_id)
        insertPaymentFoodPanda(payment_id)
        insertPaymentGrabFood(payment_id)
        insertPaymentCash(payment_id)
        insertPaymentCheque(payment_id)
        insertPaymentCreditCard(payment_id)
        insertPaymentGC(payment_id)
        insertPaymentPersonalCredit(payment_id)
        insertPaymentGcash(payment_id)
        insertPaymentPaymaya(payment_id)
        insertPaymentCredit(payment_id)
        insertPaymentCustomer(payment_id)
        insertPaymentMenuOrders(payment_id)

        updateSplitOrders()
        print_or(payment_id)
        If isSplitOrder() = False Then
            closeTransaction()
            'pole_display.PoleDisplayMessage("Change", change_amount)
            'MsgBox("Press Enter for new transaction", MsgBoxStyle.Information, "Payment")
            Me.DialogResult = System.Windows.Forms.DialogResult.OK
            pole_display.PoleDisplayMessage("**Next Customer**", "")

            Me.Close()
        Else

            Me.Close()
        End If
        fill_grid()

    End Sub
    Public Const eClear As String = Chr(27) + "@"
    Public Const eCentre As String = Chr(27) + Chr(97) + "1"
    Public Const eLeft As String = Chr(27) + Chr(97) + "0"
    Public Const eRight As String = Chr(27) + Chr(97) + "2"
    Public Const eDrawer As String = eClear + Chr(27) + "p" + Chr(0) + ".}"
    Public Const eCut As String = Chr(27) + "i" + vbCrLf
    Public Const eSmlText As String = Chr(27) + "!" + Chr(1)
    Public Const eNmlText As String = Chr(27) + "!" + Chr(0)
    Public Const eInit As String = eNmlText + Chr(13) + Chr(27) + "c6" + Chr(1) + Chr(27) + "R3" + vbCrLf
    Public Const eBigCharOn As String = Chr(27) + "!" + Chr(56)
    Public Const eBigCharOff As String = Chr(27) + "!" + Chr(0)
    Private PrintBuffer As String
    Private prn As New RawPrinterHelper
    Public Sub StartPrint()
        PrintBuffer = ""
        Dim settings As New PrinterSettings()
        prn.OpenPrint(settings.PrinterName)
    End Sub
    Public Sub Print(Line As String)
        Dim settings As New PrinterSettings()
        prn.SendStringToPrinter(settings.PrinterName, Line + vbLf)
    End Sub
    Public Sub PrintDashes()
        Print(eLeft + eNmlText + "-".PadRight(42, "-"))
    End Sub
    Public Sub EndPrint()
        prn.ClosePrint()
    End Sub
    Private Sub print_or(ByVal payment_id As String)
        If senior_citizen_count > 0 Or person_with_disability_count > 0 Then
            printing.PrintOR(payment_id, "Customer's Copy", False)
            printing.PrintOR(payment_id, "Accounting Copy", False)
        Else
            printing.PrintOR(payment_id, "", False)
        End If
    End Sub
    Private Sub btnBliilingStatement_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnBliilingStatement.Click
        Dim guid_id As Guid
        guid_id = Guid.NewGuid()
        Dim billing_id As String = guid_id.ToString
        insertBillingStatement(billing_id)
        insertBillingStatementMenuOrders(billing_id)
        printing.PrintBillingStatement(billing_id)
        rules.mBillReleased(mGlobalVariables.mTransactionID)
        Dim result As String = rulesTable.mUpdateTableTransaction(mGlobalVariables.mTransactionID, mGlobalVariables.mTableID, txtCustomerCount.Value)
        Me.DialogResult = System.Windows.Forms.DialogResult.OK
        pole_display.PoleDisplayMessage("**Next Customer**", "")
        Me.Close()
    End Sub
#End Region
#Region "Settings"
    Dim service_charge_percentage As Integer
    Private Sub load_delivery_charge_and_service_charge_settings()
        Dim dt1 As DataTable = rules_companyprofile.mSelectCompanyProfile("")
        If dt1.Rows.Count > 0 Then
            service_charge_percentage = dt1.Rows(0)("service_charge")
            settings_service_charge_amount = CDec(dt1.Rows(0)("service_charge")) / 100
            settings_delivery_charge_percent = dt1.Rows(0)("delivery_is_percent")
            If settings_delivery_charge_percent = True Then
                settings_delivery_charge_amount = CDec(dt1.Rows(0)("delivery_charge")) / 100
            Else
                settings_delivery_charge_amount = CDec(dt1.Rows(0)("delivery_charge"))
            End If
        End If
    End Sub
#End Region
#Region "Server Network"
    Private Sub TimerPingServer_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TimerPingServer.Tick
        If Not BackgroundWorker1.IsBusy Then
            BackgroundWorker1.RunWorkerAsync()
        End If
    End Sub
    Private Sub BackgroundWorker1_DoWork(ByVal sender As System.Object, ByVal e As System.ComponentModel.DoWorkEventArgs) Handles BackgroundWorker1.DoWork
        If rules_computersettings.IsServerOnline = True Then
            mGlobalVariables.mIsServerOnline = True
        Else
            mGlobalVariables.mIsServerOnline = False
        End If
    End Sub

    Private Sub BackgroundWorker1_RunWorkerCompleted(ByVal sender As Object, ByVal e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles BackgroundWorker1.RunWorkerCompleted
        If mGlobalVariables.mIsServerOnline = True Then
            lblNetworkStatus.Text = "ONLINE"
            'Dim result As String = rules.mInsertTransactionToServer
        Else
            lblNetworkStatus.Text = "OFFLINE"
        End If
    End Sub
    Public Sub NetworkStatus()
        AddHandler NetworkChange.NetworkAvailabilityChanged, AddressOf AddressChangedCallback
    End Sub 'Main
    Private Sub AddressChangedCallback(ByVal sender As Object, ByVal e As NetworkAvailabilityEventArgs)
        BackgroundWorker1.RunWorkerAsync()
    End Sub
#End Region
#Region "Cash Buttons"""
    Private Sub btnClear_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClear.Click
        txtCash.Text = ""
    End Sub
    Private Sub btnExactAmount_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnExactAmount.Click
        Dim processed_by As New FormProcessedBy
        processed_by.ShowDialog()
        processed_by_user = processed_by.processed_by_user
        If (String.IsNullOrEmpty(processed_by_user)) Then
            MsgBox("Please select a user first!", MsgBoxStyle.Exclamation, "qResto")
            Return
        End If

        btnExactAmount.Enabled = False
        btnOK.Enabled = False
        txtCash.Text = total_amount_due()
        transaction_ok()
    End Sub

    Private Sub btnCash0_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCash0.Click
        If txtCash.SelectionLength > 0 = False Then
            txtCash.Text = txtCash.Text & 0
        Else
            txtCash.Text = 0
        End If
        txtCash.SelectionStart = txtCash.ToString.Length()
    End Sub
    Private Sub btnCash1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCash1.Click
        If txtCash.SelectionLength > 0 = False Then
            txtCash.Text = txtCash.Text & 1
        Else
            txtCash.Text = 1
        End If
        txtCash.SelectionStart = txtCash.ToString.Length()
    End Sub
    Private Sub btnCash2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCash2.Click
        If txtCash.SelectionLength > 0 = False Then
            txtCash.Text = txtCash.Text & 2
        Else
            txtCash.Text = 2
        End If
        txtCash.SelectionStart = txtCash.ToString.Length()
    End Sub
    Private Sub btnCash3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCash3.Click
        If txtCash.SelectionLength > 0 = False Then
            txtCash.Text = txtCash.Text & 3
        Else
            txtCash.Text = 3
        End If
        txtCash.SelectionStart = txtCash.ToString.Length()
    End Sub
    Private Sub btnCash4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCash4.Click
        If txtCash.SelectionLength > 0 = False Then
            txtCash.Text = txtCash.Text & 4
        Else
            txtCash.Text = 4
        End If
        txtCash.SelectionStart = txtCash.ToString.Length()
    End Sub
    Private Sub btnCash5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCash5.Click
        If txtCash.SelectionLength > 0 = False Then
            txtCash.Text = txtCash.Text & 5
        Else
            txtCash.Text = 5
        End If
        txtCash.SelectionStart = txtCash.ToString.Length()
    End Sub
    Private Sub btnCash6_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCash6.Click
        If txtCash.SelectionLength > 0 = False Then
            txtCash.Text = txtCash.Text & 6
        Else
            txtCash.Text = 6
        End If
        txtCash.SelectionStart = txtCash.ToString.Length()
    End Sub
    Private Sub btnCash7_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCash7.Click
        If txtCash.SelectionLength > 0 = False Then
            txtCash.Text = txtCash.Text & 7
        Else
            txtCash.Text = 7
        End If
        txtCash.SelectionStart = txtCash.ToString.Length()
    End Sub
    Private Sub btnCash8_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCash8.Click
        If txtCash.SelectionLength > 0 = False Then
            txtCash.Text = txtCash.Text & 8
        Else
            txtCash.Text = 8
        End If
        txtCash.SelectionStart = txtCash.ToString.Length()
    End Sub
    Private Sub btnCash9_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCash9.Click
        If txtCash.SelectionLength > 0 = False Then
            txtCash.Text = txtCash.Text & 9
        Else
            txtCash.Text = 9
        End If
        txtCash.SelectionStart = txtCash.ToString.Length()
    End Sub
#End Region
#Region "Button Bills"
    Private Sub addCash(ByVal amount As Decimal)
        Dim cash As Decimal = IIf(IsNumeric(txtCash.Text), txtCash.Text, 0)
        cash += amount
        txtCash.Text = cash
    End Sub

    Private Sub btn50_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn50.Click
        addCash(50)
    End Sub


    Private Sub btn100_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn100.Click
        addCash(100)
    End Sub

    Private Sub btn200_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn200.Click
        addCash(200)
    End Sub

    Private Sub btn500_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn500.Click
        addCash(500)
    End Sub

    Private Sub btn1000_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn1000.Click
        addCash(1000)
    End Sub

    Private Sub btn1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn1.Click
        addCash(1)
    End Sub

    Private Sub btn5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn5.Click
        addCash(5)
    End Sub

    Private Sub btn10_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn10.Click
        addCash(10)
    End Sub

    Private Sub btn20_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn20.Click
        addCash(20)
    End Sub
#End Region
    Private Sub getCustomer()
        senior_citizen_count = 0
        person_with_disability_count = 0
        Dim dt As DataTable = rules.mGetCustomer(mGlobalVariables.mTransactionID)
        If dt.Rows.Count > 0 Then
            For a As Integer = 0 To dt.Rows.Count - 1
                If dt.Rows(a)("type_id") = 1 Then
                    'Company
                    company_count = dt.Rows(a)("count")
                ElseIf dt.Rows(a)("type_id") = 2 Then
                    senior_citizen_count = dt.Rows(a)("count")
                ElseIf dt.Rows(a)("type_id") = 3 Then
                    person_with_disability_count = dt.Rows(a)("count")
                End If
            Next
        End If
        mGetMinimumCustomerCount()
    End Sub

    Private Sub mGetMinimumCustomerCount()
        Dim total_customer As Integer = (senior_citizen_count + person_with_disability_count + company_count)
        If total_customer > txtCustomerCount.Value Then
            txtCustomerCount.Value = total_customer
            txtCustomerCount.Minimum = total_customer
        End If

    End Sub
    Dim credit_id As Integer
    Private Sub CreditCodeQTextBox_TextChanged(sender As Object, e As EventArgs) Handles CreditCodeQTextBox.TextChanged
        Dim dt As New DataTable
        dt.Columns.Add("id", GetType(Integer))
        dt.Columns.Add("code", GetType(String))
        dt.Columns.Add("name", GetType(String))
        dt.Columns.Add("company", GetType(String))
        dt = rules_complimentary.mSelectComplimentaryCode("")

        Dim filterDT As DataTable = dt.Clone()
        Dim rows As DataRow() = dt.Select("code='" + CreditCodeQTextBox.Text + "'")
        For Each row As DataRow In rows
            filterDT.ImportRow(row)
        Next
        If (filterDT.Rows.Count > 0) Then
            credit_id = filterDT.Rows(0)(0)
            Dim name As String = filterDT.Rows(0)(2)
            Dim company As String = filterDT.Rows(0)(3)

            CreditNameLabel.Text = name
            CreditCompanyLabel.Text = company

            CreditAmountQTextBoxNumeric.Enabled = True
        Else
            credit_id = 0
            CreditNameLabel.Text = ""
            CreditCompanyLabel.Text = ""
            CreditAmountQTextBoxNumeric.Text = ""
            CreditAmountQTextBoxNumeric.Enabled = False
        End If

    End Sub

    Private Sub ModeOfPaymentComboBox_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ModeOfPaymentComboBox.SelectedIndexChanged
        If ModeOfPaymentComboBox.SelectedIndex = 0 Then
            grpBoxCash.Visible = True
            grpBoxCreditCard.Visible = False
            grpBoxGC.Visible = False
            grpBoxPersonalCredit.Visible = False
            grpBoxCheque.Visible = False
            GcashGroupBox.Visible = False
            PaymayaGroupBox.Visible = False
            CreditGroupBox.Visible = False
            FoodPandaGroupBox.Visible = False
            GrabFoodGroupBox.Visible = False
        ElseIf ModeOfPaymentComboBox.SelectedIndex = 1 Then
            grpBoxCash.Visible = False
            grpBoxCreditCard.Visible = False
            grpBoxGC.Visible = False
            grpBoxPersonalCredit.Visible = False
            grpBoxCheque.Visible = True
            GcashGroupBox.Visible = False
            PaymayaGroupBox.Visible = False
            CreditGroupBox.Visible = False
            FoodPandaGroupBox.Visible = False
            GrabFoodGroupBox.Visible = False
        ElseIf ModeOfPaymentComboBox.SelectedIndex = 2 Then
            grpBoxCash.Visible = False
            grpBoxCreditCard.Visible = True
            grpBoxGC.Visible = False
            grpBoxPersonalCredit.Visible = False
            grpBoxCheque.Visible = False
            GcashGroupBox.Visible = False
            PaymayaGroupBox.Visible = False
            CreditGroupBox.Visible = False
            FoodPandaGroupBox.Visible = False
            GrabFoodGroupBox.Visible = False
        ElseIf ModeOfPaymentComboBox.SelectedIndex = 3 Then
            grpBoxCash.Visible = False
            grpBoxCreditCard.Visible = False
            grpBoxGC.Visible = False
            grpBoxPersonalCredit.Visible = True
            grpBoxCheque.Visible = False
            GcashGroupBox.Visible = False
            PaymayaGroupBox.Visible = False
            CreditGroupBox.Visible = False
            FoodPandaGroupBox.Visible = False
            GrabFoodGroupBox.Visible = False
        ElseIf ModeOfPaymentComboBox.SelectedIndex = 4 Then
            grpBoxCash.Visible = False
            grpBoxCreditCard.Visible = False
            grpBoxGC.Visible = True
            grpBoxPersonalCredit.Visible = False
            grpBoxCheque.Visible = False
            GcashGroupBox.Visible = False
            PaymayaGroupBox.Visible = False
            CreditGroupBox.Visible = False
            FoodPandaGroupBox.Visible = False
        ElseIf ModeOfPaymentComboBox.SelectedIndex = 5 Then
            grpBoxCash.Visible = False
            grpBoxCreditCard.Visible = False
            grpBoxGC.Visible = False
            grpBoxPersonalCredit.Visible = False
            grpBoxCheque.Visible = False
            GcashGroupBox.Visible = True
            PaymayaGroupBox.Visible = False
            CreditGroupBox.Visible = False
            FoodPandaGroupBox.Visible = False
            GrabFoodGroupBox.Visible = False
        ElseIf ModeOfPaymentComboBox.SelectedIndex = 6 Then
            grpBoxCash.Visible = False
            grpBoxCreditCard.Visible = False
            grpBoxGC.Visible = False
            grpBoxPersonalCredit.Visible = False
            grpBoxCheque.Visible = False
            GcashGroupBox.Visible = False
            PaymayaGroupBox.Visible = True
            CreditGroupBox.Visible = False
            FoodPandaGroupBox.Visible = False
            GrabFoodGroupBox.Visible = False
        ElseIf ModeOfPaymentComboBox.SelectedIndex = 7 Then
            grpBoxCash.Visible = False
            grpBoxCreditCard.Visible = False
            grpBoxGC.Visible = False
            grpBoxPersonalCredit.Visible = False
            grpBoxCheque.Visible = False
            GcashGroupBox.Visible = False
            PaymayaGroupBox.Visible = False
            CreditGroupBox.Visible = True
            FoodPandaGroupBox.Visible = False
            GrabFoodGroupBox.Visible = False
        ElseIf ModeOfPaymentComboBox.SelectedIndex = 8 Then
            grpBoxCash.Visible = False
            grpBoxCreditCard.Visible = False
            grpBoxGC.Visible = False
            grpBoxPersonalCredit.Visible = False
            grpBoxCheque.Visible = False
            GcashGroupBox.Visible = False
            PaymayaGroupBox.Visible = False
            CreditGroupBox.Visible = False
            FoodPandaGroupBox.Visible = True
            GrabFoodGroupBox.Visible = False
        ElseIf ModeOfPaymentComboBox.SelectedIndex = 9 Then
            grpBoxCash.Visible = False
            grpBoxCreditCard.Visible = False
            grpBoxGC.Visible = False
            grpBoxPersonalCredit.Visible = False
            grpBoxCheque.Visible = False
            GcashGroupBox.Visible = False
            PaymayaGroupBox.Visible = False
            CreditGroupBox.Visible = False
            FoodPandaGroupBox.Visible = False
            GrabFoodGroupBox.Visible = True
        End If
    End Sub

    Private Sub CreditAmountQTextBoxNumeric_TextChanged(sender As Object, e As EventArgs) Handles CreditAmountQTextBoxNumeric.TextChanged
        lblTotal.Text = total_text()
    End Sub

    Private Sub PaymayaAmountQTextBoxNumeric_TextChanged(sender As Object, e As EventArgs) Handles PaymayaAmountQTextBoxNumeric.TextChanged
        lblTotal.Text = total_text()
    End Sub

    Private Sub GcashAmountQTextBoxNumeric_TextChanged(sender As Object, e As EventArgs) Handles GcashAmountQTextBoxNumeric.TextChanged
        lblTotal.Text = total_text()
    End Sub

    Private Sub GFAmountQTextBoxNumeric_TextChanged(sender As Object, e As EventArgs) Handles GFAmountQTextBoxNumeric.TextChanged
        lblTotal.Text = total_text()
    End Sub

    Private Sub QButton1_Click(sender As Object, e As EventArgs)
        Dim processor_form As New FormProcessedBy
        processor_form.ShowDialog()
    End Sub
End Class