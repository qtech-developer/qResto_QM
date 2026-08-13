Imports System.Data.SqlClient
Imports CommonFunction
Imports DBSettings
Imports GlobalVariables
Public Class PaymentCodes
    Dim com_func As New mCommonFunction
    Dim dbset As New mDBSettings
    Dim audit As New AuditCodes
    Dim rules_tables As New TablesCodes
    Public Function mGetPaymentOrders(ByVal transaction_id As Integer) As DataTable
        Dim result As DataTable = Nothing
        Dim arrInputParameters(0) As SqlParameter
        Dim arrInputValues(0) As String

        arrInputParameters(0) = New SqlParameter("transaction_id", SqlDbType.VarChar)
        arrInputValues(0) = transaction_id


        result = dbset.mExecProcDt("qResto_spGetPaymentOrders", arrInputParameters, arrInputValues)

        Return result
    End Function
    Public Function mGetPaymentCustomerCount(ByVal transaction_id As Integer) As Integer
        Dim result As Integer
        Dim arrInputParameters(0) As SqlParameter
        Dim arrInputValues(0) As String

        arrInputParameters(0) = New SqlParameter("transaction_id", SqlDbType.VarChar)
        arrInputValues(0) = transaction_id


        result = dbset.mExecProcReturnValue("qResto_spGetPaymentCustomerCount", arrInputParameters, arrInputValues)

        Return result
    End Function
    Public Function mInsertCustomerTransaction(ByVal transaction_id As Integer, ByVal customer_id As Integer) As Integer
        Dim result As Integer
        Dim arrInputParameters(1) As SqlParameter
        Dim arrInputValues(1) As String

        arrInputParameters(0) = New SqlParameter("transaction_id", SqlDbType.VarChar)
        arrInputParameters(1) = New SqlParameter("customer_id", SqlDbType.VarChar)

        arrInputValues(0) = transaction_id
        arrInputValues(1) = customer_id

        result = dbset.mExecProcReturnValue("qResto_spInsertCustomerTransaction", arrInputParameters, arrInputValues)
      
        audit.InsertDeleteAudit("INSERT", "qResto_CustomerTransaction", result, mGlobalVariables.mUserID)

        Return result
    End Function
    Public Function mSelectCustomerTransaction(ByVal transaction_id As Integer) As DataTable
        Dim result As DataTable
        Dim arrInputParameters(0) As SqlParameter
        Dim arrInputValues(0) As String

        arrInputParameters(0) = New SqlParameter("transaction_id", SqlDbType.VarChar)

        arrInputValues(0) = transaction_id

        result = dbset.mExecProcDt("qResto_spSelectCustomerTransaction", arrInputParameters, arrInputValues)

        Return result
    End Function
    Public Function mGetPaymentCustomDiscount(ByVal control_no As String) As DataTable
        Dim result As DataTable = Nothing
        Dim arrInputParameters(0) As SqlParameter
        Dim arrInputValues(0) As String

        arrInputParameters(0) = New SqlParameter("control_no", SqlDbType.VarChar)

        arrInputValues(0) = control_no


        result = dbset.mExecProcDt("qResto_spGetCustomDiscount", arrInputParameters, arrInputValues)

        Return result
    End Function
    Public Function mGetPaymentIsZeroRated(ByVal transaction_id As Integer) As Integer
        Dim result As Integer
        Dim arrInputParameters(0) As SqlParameter
        Dim arrInputValues(0) As String

        arrInputParameters(0) = New SqlParameter("transaction_id", SqlDbType.VarChar)

        arrInputValues(0) = transaction_id


        result = dbset.mExecProcReturnValue("qResto_spGetPaymentIsZeroRated", arrInputParameters, arrInputValues)

        Return result
    End Function

    Public Function mInsertUpdatePayment(ByVal id As String, _
  ByVal transaction_id As Integer, _
  ByVal cutoff_date As DateTime, _
  ByVal date_transaction As DateTime, _
  ByVal customer_count As Integer, _
  ByVal regular_customer_count As Integer, _
  ByVal sc_count As Integer, _
  ByVal pwd_count As Integer, _
  ByVal special_discount_name As String, _
  ByVal special_discount_vat As Decimal, _
  ByVal special_discount_is_percent As Boolean, _
  ByVal special_discount_text As Decimal, _
  ByVal special_discount_amount As Decimal, _
  ByVal custom_control_no As String, _
  ByVal custom_name As String, _
  ByVal custom_is_percent As Boolean, _
  ByVal custom_discount_text As Decimal, _
  ByVal custom_discount_vat As Decimal, _
  ByVal custom_discount_amount As Decimal, _
  ByVal gross_sales As Decimal, _
  ByVal gross_dine_in As Decimal, _
  ByVal gross_take_out As Decimal, _
  ByVal gross_delivery As Decimal, _
  ByVal sc_gross As Decimal, _
  ByVal sc_discount As Decimal, _
  ByVal pwd_gross As Decimal, _
  ByVal pwd_discount As Decimal, _
  ByVal pwd_vatable_sales As Decimal, _
  ByVal pwd_vat As Decimal, _
  ByVal regular_customer_gross As Decimal, _
  ByVal regular_customer_vat As Decimal, _
  ByVal regular_service_charge As Decimal, _
  ByVal sc_service_charge As Decimal, _
  ByVal pwd_service_charge As Decimal, _
  ByVal service_charge_amount As Decimal, _
  ByVal regular_service_charge_vat As Decimal, _
  ByVal sc_service_charge_vat As Decimal, _
  ByVal pwd_service_charge_vat As Decimal, _
  ByVal service_charge_vat As Decimal, _
  ByVal regular_delivery_charge As Decimal, _
  ByVal sc_delivery_charge As Decimal, _
  ByVal pwd_delivery_charge As Decimal, _
  ByVal delivery_charge_amount As Decimal, _
  ByVal regular_delivery_charge_vat As Decimal, _
  ByVal sc_delivery_charge_vat As Decimal, _
  ByVal pwd_delivery_charge_vat As Decimal, _
  ByVal delivery_charge_vat As Decimal, _
  ByVal sales_exclusive_of_vat As Decimal, _
  ByVal net_sales As Decimal, _
  ByVal receipt_total As Decimal, _
  ByVal vat As Decimal, _
  ByVal vatable As Decimal, _
  ByVal vat_exempt As Decimal, _
  ByVal zero_rated As Decimal, _
  ByVal sspt As Decimal, _
  ByVal total_amount_due As Decimal, _
  ByVal or_no As String, _
  ByVal terminal_id As String, _
  ByVal terminal_name As String, _
  ByVal branch_name As String, _
  ByVal reset_count As Integer, _
  ByVal void As Boolean, _
  ByVal table_name As String, _
  ByVal waiters_name As String, _
  ByVal start_date As DateTime, _
  ByVal end_date As DateTime, _
  ByVal is_vat As Boolean, _
  ByVal sc_vat As Decimal, _
  ByVal zero_rated_vat As Decimal, _
 ByVal settings_service_charge As Integer, _
 ByVal settings_delivery_charge As Decimal, _
 ByVal settings_delivery_charge_is_percent As Boolean, _
 ByVal no_of_items As Decimal, _
 ByVal shift_id As Integer, _
ByVal total_order As Decimal, _
ByVal sc_total_order As Decimal, _
ByVal pwd_total_order As Decimal, _
ByVal or_less_vat As Decimal, _
ByVal special_discount_id As Integer) As String

        Dim result As String
        Dim arrInputParameters(81) As SqlParameter
        Dim arrInputValues(81) As String

        arrInputParameters(0) = New SqlParameter("id", SqlDbType.VarChar)
        arrInputParameters(1) = New SqlParameter("transaction_id", SqlDbType.VarChar)
        arrInputParameters(2) = New SqlParameter("cutoff_date", SqlDbType.VarChar)
        arrInputParameters(3) = New SqlParameter("date_transaction", SqlDbType.VarChar)
        arrInputParameters(4) = New SqlParameter("customer_count", SqlDbType.VarChar)
        arrInputParameters(5) = New SqlParameter("regular_customer_count", SqlDbType.VarChar)
        arrInputParameters(6) = New SqlParameter("sc_count", SqlDbType.VarChar)
        arrInputParameters(7) = New SqlParameter("pwd_count", SqlDbType.VarChar)
        arrInputParameters(8) = New SqlParameter("special_discount_name", SqlDbType.VarChar)
        arrInputParameters(9) = New SqlParameter("special_discount_vat", SqlDbType.VarChar)
        arrInputParameters(10) = New SqlParameter("special_discount_is_percent", SqlDbType.VarChar)
        arrInputParameters(11) = New SqlParameter("special_discount_text", SqlDbType.VarChar)
        arrInputParameters(12) = New SqlParameter("special_discount_amount", SqlDbType.VarChar)
        arrInputParameters(13) = New SqlParameter("custom_control_no", SqlDbType.VarChar)
        arrInputParameters(14) = New SqlParameter("custom_name", SqlDbType.VarChar)
        arrInputParameters(15) = New SqlParameter("custom_is_percent", SqlDbType.VarChar)
        arrInputParameters(16) = New SqlParameter("custom_discount_text", SqlDbType.VarChar)
        arrInputParameters(17) = New SqlParameter("custom_discount_vat", SqlDbType.VarChar)
        arrInputParameters(18) = New SqlParameter("custom_discount_amount", SqlDbType.VarChar)
        arrInputParameters(19) = New SqlParameter("gross_sales", SqlDbType.VarChar)
        arrInputParameters(20) = New SqlParameter("gross_dine_in", SqlDbType.VarChar)
        arrInputParameters(21) = New SqlParameter("gross_take_out", SqlDbType.VarChar)
        arrInputParameters(22) = New SqlParameter("gross_delivery", SqlDbType.VarChar)
        arrInputParameters(23) = New SqlParameter("sc_gross", SqlDbType.VarChar)
        arrInputParameters(24) = New SqlParameter("sc_discount", SqlDbType.VarChar)
        arrInputParameters(25) = New SqlParameter("pwd_gross", SqlDbType.VarChar)
        arrInputParameters(26) = New SqlParameter("pwd_discount", SqlDbType.VarChar)
        arrInputParameters(27) = New SqlParameter("pwd_vatable_sales", SqlDbType.VarChar)
        arrInputParameters(28) = New SqlParameter("pwd_vat", SqlDbType.VarChar)
        arrInputParameters(29) = New SqlParameter("regular_customer_gross", SqlDbType.VarChar)
        arrInputParameters(30) = New SqlParameter("regular_customer_vat", SqlDbType.VarChar)
        arrInputParameters(31) = New SqlParameter("regular_service_charge", SqlDbType.VarChar)
        arrInputParameters(32) = New SqlParameter("sc_service_charge", SqlDbType.VarChar)
        arrInputParameters(33) = New SqlParameter("pwd_service_charge", SqlDbType.VarChar)
        arrInputParameters(34) = New SqlParameter("service_charge_amount", SqlDbType.VarChar)
        arrInputParameters(35) = New SqlParameter("regular_service_charge_vat", SqlDbType.VarChar)
        arrInputParameters(36) = New SqlParameter("sc_service_charge_vat", SqlDbType.VarChar)
        arrInputParameters(37) = New SqlParameter("pwd_service_charge_vat", SqlDbType.VarChar)
        arrInputParameters(38) = New SqlParameter("service_charge_vat", SqlDbType.VarChar)
        arrInputParameters(39) = New SqlParameter("regular_delivery_charge", SqlDbType.VarChar)
        arrInputParameters(40) = New SqlParameter("sc_delivery_charge", SqlDbType.VarChar)
        arrInputParameters(41) = New SqlParameter("pwd_delivery_charge", SqlDbType.VarChar)
        arrInputParameters(42) = New SqlParameter("delivery_charge_amount", SqlDbType.VarChar)
        arrInputParameters(43) = New SqlParameter("regular_delivery_charge_vat", SqlDbType.VarChar)
        arrInputParameters(44) = New SqlParameter("sc_delivery_charge_vat", SqlDbType.VarChar)
        arrInputParameters(45) = New SqlParameter("pwd_delivery_charge_vat", SqlDbType.VarChar)
        arrInputParameters(46) = New SqlParameter("delivery_charge_vat", SqlDbType.VarChar)
        arrInputParameters(47) = New SqlParameter("sales_exclusive_of_vat", SqlDbType.VarChar)
        arrInputParameters(48) = New SqlParameter("net_sales", SqlDbType.VarChar)
        arrInputParameters(49) = New SqlParameter("receipt_total", SqlDbType.VarChar)
        arrInputParameters(50) = New SqlParameter("vat", SqlDbType.VarChar)
        arrInputParameters(51) = New SqlParameter("vatable", SqlDbType.VarChar)
        arrInputParameters(52) = New SqlParameter("vat_exempt", SqlDbType.VarChar)
        arrInputParameters(53) = New SqlParameter("zero_rated", SqlDbType.VarChar)
        arrInputParameters(54) = New SqlParameter("sspt", SqlDbType.VarChar)
        arrInputParameters(55) = New SqlParameter("total_amount_due", SqlDbType.VarChar)
        arrInputParameters(56) = New SqlParameter("or_no", SqlDbType.VarChar)
        arrInputParameters(57) = New SqlParameter("terminal_id", SqlDbType.VarChar)
        arrInputParameters(58) = New SqlParameter("terminal_name", SqlDbType.VarChar)
        arrInputParameters(59) = New SqlParameter("branch_name", SqlDbType.VarChar)
        arrInputParameters(60) = New SqlParameter("reset_count", SqlDbType.VarChar)
        arrInputParameters(61) = New SqlParameter("void", SqlDbType.VarChar)
        arrInputParameters(62) = New SqlParameter("user_id", SqlDbType.VarChar)
        arrInputParameters(63) = New SqlParameter("user_name", SqlDbType.VarChar)
        arrInputParameters(64) = New SqlParameter("table_name", SqlDbType.VarChar)
        arrInputParameters(65) = New SqlParameter("waiters_name", SqlDbType.VarChar)
        arrInputParameters(66) = New SqlParameter("start_date", SqlDbType.VarChar)
        arrInputParameters(67) = New SqlParameter("end_date", SqlDbType.VarChar)
        arrInputParameters(68) = New SqlParameter("is_vat", SqlDbType.VarChar)
        arrInputParameters(69) = New SqlParameter("sc_vat", SqlDbType.VarChar)
        arrInputParameters(70) = New SqlParameter("zero_rated_vat", SqlDbType.VarChar)
        arrInputParameters(71) = New SqlParameter("settings_service_charge", SqlDbType.VarChar)
        arrInputParameters(72) = New SqlParameter("settings_delivery_charge", SqlDbType.VarChar)
        arrInputParameters(73) = New SqlParameter("settings_delivery_charge_is_percent", SqlDbType.VarChar)
        arrInputParameters(74) = New SqlParameter("no_of_items", SqlDbType.VarChar)
        arrInputParameters(75) = New SqlParameter("shift_id", SqlDbType.VarChar)
        arrInputParameters(76) = New SqlParameter("total_order", SqlDbType.VarChar)
        arrInputParameters(77) = New SqlParameter("sc_total_order", SqlDbType.VarChar)
        arrInputParameters(78) = New SqlParameter("pwd_total_order", SqlDbType.VarChar)
        arrInputParameters(79) = New SqlParameter("or_less_vat", SqlDbType.VarChar)
        arrInputParameters(80) = New SqlParameter("transaction_count", SqlDbType.VarChar)
        arrInputParameters(81) = New SqlParameter("special_discount_id", SqlDbType.VarChar)

        arrInputValues(0) = id
        arrInputValues(1) = transaction_id
        arrInputValues(2) = cutoff_date
        arrInputValues(3) = date_transaction
        arrInputValues(4) = customer_count
        arrInputValues(5) = regular_customer_count
        arrInputValues(6) = sc_count
        arrInputValues(7) = pwd_count
        arrInputValues(8) = special_discount_name
        arrInputValues(9) = special_discount_vat
        arrInputValues(10) = special_discount_is_percent
        arrInputValues(11) = special_discount_text
        arrInputValues(12) = special_discount_amount
        arrInputValues(13) = custom_control_no
        arrInputValues(14) = custom_name
        arrInputValues(15) = custom_is_percent
        arrInputValues(16) = custom_discount_text
        arrInputValues(17) = custom_discount_vat
        arrInputValues(18) = custom_discount_amount
        arrInputValues(19) = gross_sales
        arrInputValues(20) = gross_dine_in
        arrInputValues(21) = gross_take_out
        arrInputValues(22) = gross_delivery
        arrInputValues(23) = sc_gross
        arrInputValues(24) = sc_discount
        arrInputValues(25) = pwd_gross
        arrInputValues(26) = pwd_discount
        arrInputValues(27) = pwd_vatable_sales
        arrInputValues(28) = pwd_vat
        arrInputValues(29) = regular_customer_gross
        arrInputValues(30) = regular_customer_vat
        arrInputValues(31) = regular_service_charge
        arrInputValues(32) = sc_service_charge
        arrInputValues(33) = pwd_service_charge
        arrInputValues(34) = service_charge_amount
        arrInputValues(35) = regular_service_charge_vat
        arrInputValues(36) = sc_service_charge_vat
        arrInputValues(37) = pwd_service_charge_vat
        arrInputValues(38) = service_charge_vat
        arrInputValues(39) = regular_delivery_charge
        arrInputValues(40) = sc_delivery_charge
        arrInputValues(41) = pwd_delivery_charge
        arrInputValues(42) = delivery_charge_amount
        arrInputValues(43) = regular_delivery_charge_vat
        arrInputValues(44) = sc_delivery_charge_vat
        arrInputValues(45) = pwd_delivery_charge_vat
        arrInputValues(46) = delivery_charge_vat
        arrInputValues(47) = sales_exclusive_of_vat
        arrInputValues(48) = net_sales
        arrInputValues(49) = receipt_total
        arrInputValues(50) = vat
        arrInputValues(51) = vatable
        arrInputValues(52) = vat_exempt
        arrInputValues(53) = zero_rated
        arrInputValues(54) = sspt
        arrInputValues(55) = total_amount_due
        arrInputValues(56) = or_no
        arrInputValues(57) = terminal_id
        arrInputValues(58) = terminal_name
        arrInputValues(59) = branch_name
        arrInputValues(60) = reset_count
        arrInputValues(61) = void
        arrInputValues(62) = mGlobalVariables.mUserID
        arrInputValues(63) = mGlobalVariables.mUserName
        arrInputValues(64) = table_name
        arrInputValues(65) = waiters_name
        arrInputValues(66) = start_date
        arrInputValues(67) = end_date
        arrInputValues(68) = is_vat
        arrInputValues(69) = sc_vat
        arrInputValues(70) = zero_rated_vat
        arrInputValues(71) = settings_service_charge
        arrInputValues(72) = settings_delivery_charge
        arrInputValues(73) = settings_delivery_charge_is_percent
        arrInputValues(74) = no_of_items
        arrInputValues(75) = shift_id
        arrInputValues(76) = total_order
        arrInputValues(77) = sc_total_order
        arrInputValues(78) = pwd_total_order
        arrInputValues(79) = or_less_vat
        arrInputValues(80) = rules_tables.mGetTransactionCount
        arrInputValues(81) = special_discount_id

        result = dbset.mExecProcStr("qResto_spInsertPayment", arrInputParameters, arrInputValues)
        audit.InsertDeleteAudit("INSERT", "qResto_Payment", id, mGlobalVariables.mUserID)


        Return result
    End Function
    Public Function mGetOR() As DataTable
        Dim result As DataTable = Nothing

        result = dbset.mExecProcDt("qResto_spGetORNo")

        Return result
    End Function
    Public Function mGetTerminalID() As DataTable
        Dim result As DataTable = Nothing

        result = dbset.mExecProcDt("qResto_spGetTerminalID")

        Return result
    End Function
    Public Function mGetTerminalName() As DataTable
        Dim result As DataTable = Nothing

        result = dbset.mExecProcDt("qResto_spGetTerminalName")

        Return result
    End Function
    Public Function mGetBranch() As DataTable
        Dim result As DataTable = Nothing

        result = dbset.mExecProcDt("qResto_spGetBranch")

        Return result
    End Function
    Public Function mGetResetCount() As DataTable
        Dim result As DataTable = Nothing

        result = dbset.mExecProcDt("qResto_spGetResetCount")

        Return result
    End Function
    Public Function mInsertCash(ByVal payment_id As String,
  ByVal cash As Decimal,
  ByVal change As Decimal) As String

        Dim result As String
        Dim arrInputParameters(4) As SqlParameter
        Dim arrInputValues(4) As String

        arrInputParameters(0) = New SqlParameter("payment_id", SqlDbType.VarChar)
        arrInputParameters(1) = New SqlParameter("cash", SqlDbType.VarChar)
        arrInputParameters(2) = New SqlParameter("change", SqlDbType.VarChar)
        arrInputParameters(3) = New SqlParameter("shift_id", SqlDbType.VarChar)
        arrInputParameters(4) = New SqlParameter("cutoff_date", SqlDbType.VarChar)

        arrInputValues(0) = payment_id
        arrInputValues(1) = cash
        arrInputValues(2) = change
        arrInputValues(3) = mGlobalVariables.mShiftID
        arrInputValues(4) = mGlobalVariables.mCutOffDate



        result = dbset.mExecProcStr("qResto_spInsertCash", arrInputParameters, arrInputValues)


        Return result
    End Function
    Public Function mInsertFoodPanda(ByVal payment_id As String,
  ByVal details As String,
  ByVal order_number As String,
                                     ByVal amount As Decimal) As String

        Dim result As String
        Dim arrInputParameters(5) As SqlParameter
        Dim arrInputValues(5) As String

        arrInputParameters(0) = New SqlParameter("payment_id", SqlDbType.VarChar)
        arrInputParameters(1) = New SqlParameter("details", SqlDbType.VarChar)
        arrInputParameters(2) = New SqlParameter("order_number", SqlDbType.VarChar)
        arrInputParameters(3) = New SqlParameter("amount", SqlDbType.VarChar)
        arrInputParameters(4) = New SqlParameter("shift_id", SqlDbType.VarChar)
        arrInputParameters(5) = New SqlParameter("cutoff_date", SqlDbType.VarChar)

        arrInputValues(0) = payment_id
        arrInputValues(1) = details
        arrInputValues(2) = order_number
        arrInputValues(3) = amount
        arrInputValues(4) = mGlobalVariables.mShiftID
        arrInputValues(5) = mGlobalVariables.mCutOffDate



        result = dbset.mExecProcStr("qResto_spInsertFoodPanda", arrInputParameters, arrInputValues)


        Return result
    End Function

    Public Function mInsertGrabFood(ByVal payment_id As String,
  ByVal details As String,
  ByVal order_number As String,
                                     ByVal amount As Decimal) As String

        Dim result As String
        Dim arrInputParameters(5) As SqlParameter
        Dim arrInputValues(5) As String

        arrInputParameters(0) = New SqlParameter("payment_id", SqlDbType.VarChar)
        arrInputParameters(1) = New SqlParameter("details", SqlDbType.VarChar)
        arrInputParameters(2) = New SqlParameter("order_number", SqlDbType.VarChar)
        arrInputParameters(3) = New SqlParameter("amount", SqlDbType.VarChar)
        arrInputParameters(4) = New SqlParameter("shift_id", SqlDbType.VarChar)
        arrInputParameters(5) = New SqlParameter("cutoff_date", SqlDbType.VarChar)

        arrInputValues(0) = payment_id
        arrInputValues(1) = details
        arrInputValues(2) = order_number
        arrInputValues(3) = amount
        arrInputValues(4) = mGlobalVariables.mShiftID
        arrInputValues(5) = mGlobalVariables.mCutOffDate



        result = dbset.mExecProcStr("qResto_spInsertGrabFood", arrInputParameters, arrInputValues)


        Return result
    End Function
    Public Function mInsertCredit(payment_id As String,
  ByVal complimentary_code_id As Integer,
  ByVal amount As Decimal,
                                  ByVal remarks As String) As String

        Dim result As String
        Dim arrInputParameters(5) As SqlParameter
        Dim arrInputValues(5) As String

        arrInputParameters(0) = New SqlParameter("payment_id", SqlDbType.VarChar)
        arrInputParameters(1) = New SqlParameter("complimentary_code_id", SqlDbType.VarChar)
        arrInputParameters(2) = New SqlParameter("amount", SqlDbType.VarChar)
        arrInputParameters(3) = New SqlParameter("shift_id", SqlDbType.VarChar)
        arrInputParameters(4) = New SqlParameter("cutoff_date", SqlDbType.VarChar)
        arrInputParameters(5) = New SqlParameter("remarks", SqlDbType.VarChar)

        arrInputValues(0) = payment_id
        arrInputValues(1) = complimentary_code_id
        arrInputValues(2) = amount
        arrInputValues(3) = mGlobalVariables.mShiftID
        arrInputValues(4) = mGlobalVariables.mCutOffDate
        arrInputValues(5) = remarks



        result = dbset.mExecProcStr("qResto_spInsertCredit", arrInputParameters, arrInputValues)


        Return result
    End Function
    Public Function mInsertCheque(ByVal payment_id As String, _
  ByVal _date As DateTime, _
  ByVal cheque_no As String, _
  ByVal bank_name As String, _
  ByVal amount As Decimal) As String

        Dim result As String
        Dim arrInputParameters(6) As SqlParameter
        Dim arrInputValues(6) As String

        arrInputParameters(0) = New SqlParameter("payment_id", SqlDbType.VarChar)
        arrInputParameters(1) = New SqlParameter("date", SqlDbType.VarChar)
        arrInputParameters(2) = New SqlParameter("cheque_no", SqlDbType.VarChar)
        arrInputParameters(3) = New SqlParameter("bank_name", SqlDbType.VarChar)
        arrInputParameters(4) = New SqlParameter("amount", SqlDbType.VarChar)
        arrInputParameters(5) = New SqlParameter("shift_id", SqlDbType.VarChar)
        arrInputParameters(6) = New SqlParameter("cutoff_date", SqlDbType.VarChar)

        arrInputValues(0) = payment_id
        arrInputValues(1) = _date
        arrInputValues(2) = cheque_no
        arrInputValues(3) = bank_name
        arrInputValues(4) = amount
        arrInputValues(5) = mGlobalVariables.mShiftID
        arrInputValues(6) = mGlobalVariables.mCutOffDate



        result = dbset.mExecProcStr("qResto_spInsertCheque", arrInputParameters, arrInputValues)


        Return result
    End Function
    Public Function mInsertGC(ByVal payment_id As String, _
  ByVal card_no As String, _
  ByVal code As String, _
  ByVal amount As Decimal) As String

        Dim result As String
        Dim arrInputParameters(5) As SqlParameter
        Dim arrInputValues(5) As String

        arrInputParameters(0) = New SqlParameter("payment_id", SqlDbType.VarChar)
        arrInputParameters(1) = New SqlParameter("card_no", SqlDbType.VarChar)
        arrInputParameters(2) = New SqlParameter("code", SqlDbType.VarChar)
        arrInputParameters(3) = New SqlParameter("amount", SqlDbType.VarChar)
        arrInputParameters(4) = New SqlParameter("shift_id", SqlDbType.VarChar)
        arrInputParameters(5) = New SqlParameter("cutoff_date", SqlDbType.VarChar)

        arrInputValues(0) = payment_id
        arrInputValues(1) = card_no
        arrInputValues(2) = code
        arrInputValues(3) = amount
        arrInputValues(4) = mGlobalVariables.mShiftID
        arrInputValues(5) = mGlobalVariables.mCutOffDate



        result = dbset.mExecProcStr("qResto_spInsertGC", arrInputParameters, arrInputValues)


        Return result
    End Function
    Public Function mInsertPersonalCredit(ByVal payment_id As String,
  ByVal name As String,
  ByVal address As String,
  ByVal contact_no As String,
  ByVal amount As Decimal,
  ByVal terms As Decimal) As String

        Dim result As String
        Dim arrInputParameters(7) As SqlParameter
        Dim arrInputValues(7) As String

        arrInputParameters(0) = New SqlParameter("payment_id", SqlDbType.VarChar)
        arrInputParameters(1) = New SqlParameter("name", SqlDbType.VarChar)
        arrInputParameters(2) = New SqlParameter("address", SqlDbType.VarChar)
        arrInputParameters(3) = New SqlParameter("contact_no", SqlDbType.VarChar)
        arrInputParameters(4) = New SqlParameter("amount", SqlDbType.VarChar)
        arrInputParameters(5) = New SqlParameter("terms", SqlDbType.VarChar)
        arrInputParameters(6) = New SqlParameter("shift_id", SqlDbType.VarChar)
        arrInputParameters(7) = New SqlParameter("cutoff_date", SqlDbType.VarChar)

        arrInputValues(0) = payment_id
        arrInputValues(1) = name
        arrInputValues(2) = address
        arrInputValues(3) = contact_no
        arrInputValues(4) = amount
        arrInputValues(5) = terms
        arrInputValues(6) = mGlobalVariables.mShiftID
        arrInputValues(7) = mGlobalVariables.mCutOffDate


        result = dbset.mExecProcStr("qResto_spInsertPersonalCredit", arrInputParameters, arrInputValues)

        Return result
    End Function
    Public Function mInsertGcash(ByVal payment_id As String,
  ByVal name As String,
  ByVal gcash_number As String,
  ByVal reference_number As String,
  ByVal amount As Decimal) As String

        Dim result As String
        Dim arrInputParameters(6) As SqlParameter
        Dim arrInputValues(6) As String

        arrInputParameters(0) = New SqlParameter("payment_id", SqlDbType.VarChar)
        arrInputParameters(1) = New SqlParameter("name", SqlDbType.VarChar)
        arrInputParameters(2) = New SqlParameter("gcash_number", SqlDbType.VarChar)
        arrInputParameters(3) = New SqlParameter("reference_number", SqlDbType.VarChar)
        arrInputParameters(4) = New SqlParameter("amount", SqlDbType.VarChar)
        arrInputParameters(5) = New SqlParameter("shift_id", SqlDbType.VarChar)
        arrInputParameters(6) = New SqlParameter("cutoff_date", SqlDbType.VarChar)

        arrInputValues(0) = payment_id
        arrInputValues(1) = name
        arrInputValues(2) = gcash_number
        arrInputValues(3) = reference_number
        arrInputValues(4) = amount
        arrInputValues(5) = mGlobalVariables.mShiftID
        arrInputValues(6) = mGlobalVariables.mCutOffDate


        result = dbset.mExecProcStr("qResto_spInsertGcash", arrInputParameters, arrInputValues)

        Return result
    End Function
    Public Function mInsertPaymaya(ByVal payment_id As String,
  ByVal name As String,
  ByVal account_number As String,
  ByVal reference_number As String,
  ByVal amount As Decimal) As String

        Dim result As String
        Dim arrInputParameters(6) As SqlParameter
        Dim arrInputValues(6) As String

        arrInputParameters(0) = New SqlParameter("payment_id", SqlDbType.VarChar)
        arrInputParameters(1) = New SqlParameter("name", SqlDbType.VarChar)
        arrInputParameters(2) = New SqlParameter("account_number", SqlDbType.VarChar)
        arrInputParameters(3) = New SqlParameter("reference_number", SqlDbType.VarChar)
        arrInputParameters(4) = New SqlParameter("amount", SqlDbType.VarChar)
        arrInputParameters(5) = New SqlParameter("shift_id", SqlDbType.VarChar)
        arrInputParameters(6) = New SqlParameter("cutoff_date", SqlDbType.VarChar)

        arrInputValues(0) = payment_id
        arrInputValues(1) = name
        arrInputValues(2) = account_number
        arrInputValues(3) = reference_number
        arrInputValues(4) = amount
        arrInputValues(5) = mGlobalVariables.mShiftID
        arrInputValues(6) = mGlobalVariables.mCutOffDate


        result = dbset.mExecProcStr("qResto_spInsertPaymaya", arrInputParameters, arrInputValues)

        Return result
    End Function
    Public Function mInsertCreditCard(ByVal payment_id As String, _
  ByVal expiry_date As DateTime, _
  ByVal name As String, _
  ByVal card_provider As String, _
  ByVal code As String, _
  ByVal card_no As String, _
  ByVal amount As Decimal, _
  ByVal is_paid As Boolean) As String

        Dim result As String
        Dim arrInputParameters(9) As SqlParameter
        Dim arrInputValues(9) As String

        arrInputParameters(0) = New SqlParameter("payment_id", SqlDbType.VarChar)
        arrInputParameters(1) = New SqlParameter("expiry_date", SqlDbType.VarChar)
        arrInputParameters(2) = New SqlParameter("name", SqlDbType.VarChar)
        arrInputParameters(3) = New SqlParameter("card_provider", SqlDbType.VarChar)
        arrInputParameters(4) = New SqlParameter("code", SqlDbType.VarChar)
        arrInputParameters(5) = New SqlParameter("card_no", SqlDbType.VarChar)
        arrInputParameters(6) = New SqlParameter("amount", SqlDbType.VarChar)
        arrInputParameters(7) = New SqlParameter("is_paid", SqlDbType.VarChar)
        arrInputParameters(8) = New SqlParameter("shift_id", SqlDbType.VarChar)
        arrInputParameters(9) = New SqlParameter("cutoff_date", SqlDbType.VarChar)

        arrInputValues(0) = payment_id
        arrInputValues(1) = expiry_date
        arrInputValues(2) = name
        arrInputValues(3) = card_provider
        arrInputValues(4) = code
        arrInputValues(5) = card_no
        arrInputValues(6) = amount
        arrInputValues(7) = is_paid
        arrInputValues(8) = mGlobalVariables.mShiftID
        arrInputValues(9) = mGlobalVariables.mCutOffDate

        result = dbset.mExecProcStr("qResto_spInsertCreditCard", arrInputParameters, arrInputValues)

        Return result
    End Function
    Public Function mCloseTransaction(ByVal transaction_id As Integer) As String

        Dim result As String
        Dim arrInputParameters(0) As SqlParameter
        Dim arrInputValues(0) As String

        arrInputParameters(0) = New SqlParameter("transaction_id", SqlDbType.VarChar)


        arrInputValues(0) = transaction_id


        result = dbset.mExecProcStr("qResto_spCloseTransaction", arrInputParameters, arrInputValues)


        Return result
    End Function
    Public Function mBillReleased(ByVal transaction_id As Integer) As String

        Dim result As String
        Dim arrInputParameters(0) As SqlParameter
        Dim arrInputValues(0) As String

        arrInputParameters(0) = New SqlParameter("transaction_id", SqlDbType.VarChar)


        arrInputValues(0) = transaction_id


        result = dbset.mExecProcStr("qResto_spUpdateBillReleased", arrInputParameters, arrInputValues)


        Return result
    End Function
    Public Function mInsertPaymentCustomer(ByVal payment_id As String, _
  ByVal transaction_id As Integer) As String

        Dim result As String
        Dim arrInputParameters(1) As SqlParameter
        Dim arrInputValues(1) As String

        arrInputParameters(0) = New SqlParameter("payment_id", SqlDbType.VarChar)
        arrInputParameters(1) = New SqlParameter("transaction_id", SqlDbType.VarChar)


        arrInputValues(0) = payment_id
        arrInputValues(1) = transaction_id


        result = dbset.mExecProcStr("qResto_spInsertPaymentCustomer", arrInputParameters, arrInputValues)


        Return result
    End Function
    Public Function mInsertPaymentMenuOrders(ByVal payment_id As String, _
  ByVal name As String, _
  ByVal price As Decimal, _
  ByVal qty As Decimal, _
  ByVal cost As Decimal, _
  ByVal total As Decimal, _
  ByVal remarks As String, _
  ByVal _date As DateTime, _
  ByVal order_type_id As Integer, _
  ByVal table_name As String, _
  ByVal menu_id As Integer) As String

        Dim result As String
        Dim arrInputParameters(10) As SqlParameter
        Dim arrInputValues(10) As String

        arrInputParameters(0) = New SqlParameter("payment_id", SqlDbType.VarChar)
        arrInputParameters(1) = New SqlParameter("name", SqlDbType.VarChar)
        arrInputParameters(2) = New SqlParameter("price", SqlDbType.VarChar)
        arrInputParameters(3) = New SqlParameter("qty", SqlDbType.VarChar)
        arrInputParameters(4) = New SqlParameter("cost", SqlDbType.VarChar)
        arrInputParameters(5) = New SqlParameter("total", SqlDbType.VarChar)
        arrInputParameters(6) = New SqlParameter("remarks", SqlDbType.VarChar)
        arrInputParameters(7) = New SqlParameter("date", SqlDbType.VarChar)
        arrInputParameters(8) = New SqlParameter("order_type_id", SqlDbType.VarChar)
        arrInputParameters(9) = New SqlParameter("table_name", SqlDbType.VarChar)
        arrInputParameters(10) = New SqlParameter("menu_id", SqlDbType.VarChar)

        arrInputValues(0) = payment_id
        arrInputValues(1) = name
        arrInputValues(2) = price
        arrInputValues(3) = qty
        arrInputValues(4) = cost
        arrInputValues(5) = total
        arrInputValues(6) = remarks
        arrInputValues(7) = _date
        arrInputValues(8) = order_type_id
        arrInputValues(9) = table_name
        arrInputValues(10) = menu_id

        result = dbset.mExecProcStr("qResto_spInsertPaymentMenuOrders", arrInputParameters, arrInputValues)

        Return result
    End Function
    Public Function mGetMinMaxOrderQTY(ByVal id As Integer) As DataTable
        Dim result As DataTable = Nothing
        Dim arrInputParameters(0) As SqlParameter
        Dim arrInputValues(0) As String

        arrInputParameters(0) = New SqlParameter("id", SqlDbType.VarChar)

        arrInputValues(0) = id


        result = dbset.mExecProcDt("qResto_spGetMinMaxOrderQTY", arrInputParameters, arrInputValues)

        Return result
    End Function
    Public Function mUpdateSplitOrder(ByVal id As String, _
  ByVal new_qty As Decimal) As String

        Dim result As String
        Dim arrInputParameters(1) As SqlParameter
        Dim arrInputValues(1) As String

        arrInputParameters(0) = New SqlParameter("id", SqlDbType.VarChar)
        arrInputParameters(1) = New SqlParameter("new_qty", SqlDbType.VarChar)


        arrInputValues(0) = id
        arrInputValues(1) = new_qty


        result = dbset.mExecProcStr("qResto_spUpdateSplitOrder", arrInputParameters, arrInputValues)


        Return result
    End Function
#Region "Billing Statement"
    Public Function mInsertUpdateBillingStatement(ByVal id As String, _
 ByVal transaction_id As Integer, _
 ByVal cutoff_date As DateTime, _
 ByVal date_transaction As DateTime, _
 ByVal customer_count As Integer, _
 ByVal regular_customer_count As Integer, _
 ByVal sc_count As Integer, _
 ByVal pwd_count As Integer, _
 ByVal special_discount_name As String, _
 ByVal special_discount_vat As Decimal, _
 ByVal special_discount_is_percent As Boolean, _
 ByVal special_discount_text As Decimal, _
 ByVal special_discount_amount As Decimal, _
 ByVal custom_control_no As String, _
 ByVal custom_name As String, _
 ByVal custom_is_percent As Boolean, _
 ByVal custom_discount_text As Decimal, _
 ByVal custom_discount_vat As Decimal, _
 ByVal custom_discount_amount As Decimal, _
 ByVal gross_sales As Decimal, _
 ByVal gross_dine_in As Decimal, _
 ByVal gross_take_out As Decimal, _
 ByVal gross_delivery As Decimal, _
 ByVal sc_gross As Decimal, _
 ByVal sc_discount As Decimal, _
 ByVal pwd_gross As Decimal, _
 ByVal pwd_discount As Decimal, _
 ByVal pwd_vatable_sales As Decimal, _
 ByVal pwd_vat As Decimal, _
 ByVal regular_customer_gross As Decimal, _
 ByVal regular_customer_vat As Decimal, _
 ByVal regular_service_charge As Decimal, _
 ByVal sc_service_charge As Decimal, _
 ByVal pwd_service_charge As Decimal, _
 ByVal service_charge_amount As Decimal, _
 ByVal regular_service_charge_vat As Decimal, _
 ByVal sc_service_charge_vat As Decimal, _
 ByVal pwd_service_charge_vat As Decimal, _
 ByVal service_charge_vat As Decimal, _
 ByVal regular_delivery_charge As Decimal, _
 ByVal sc_delivery_charge As Decimal, _
 ByVal pwd_delivery_charge As Decimal, _
 ByVal delivery_charge_amount As Decimal, _
 ByVal regular_delivery_charge_vat As Decimal, _
 ByVal sc_delivery_charge_vat As Decimal, _
 ByVal pwd_delivery_charge_vat As Decimal, _
 ByVal delivery_charge_vat As Decimal, _
 ByVal sales_exclusive_of_vat As Decimal, _
 ByVal net_sales As Decimal, _
 ByVal receipt_total As Decimal, _
 ByVal vat As Decimal, _
 ByVal vatable As Decimal, _
 ByVal vat_exempt As Decimal, _
 ByVal zero_rated As Decimal, _
 ByVal sspt As Decimal, _
 ByVal total_amount_due As Decimal, _
 ByVal or_no As String, _
 ByVal terminal_id As String, _
 ByVal terminal_name As String, _
 ByVal branch_name As String, _
 ByVal reset_count As Integer, _
 ByVal void As Boolean, _
 ByVal table_name As String, _
 ByVal waiters_name As String, _
 ByVal start_date As DateTime, _
 ByVal end_date As DateTime, _
 ByVal is_vat As Boolean, _
 ByVal sc_vat As Decimal, _
 ByVal zero_rated_vat As Decimal, _
 ByVal settings_service_charge As Integer, _
 ByVal settings_delivery_charge As Decimal, _
 ByVal settings_delivery_charge_is_percent As Boolean, _
 ByVal no_of_items As Decimal, _
 ByVal shift_id As Integer, _
 ByVal total_order As Decimal, _
ByVal sc_total_order As Decimal, _
ByVal pwd_total_order As Decimal, _
ByVal or_less_vat As Decimal, _
ByVal special_discount_id As Integer) As String

        Dim result As String
        Dim arrInputParameters(81) As SqlParameter
        Dim arrInputValues(81) As String

        arrInputParameters(0) = New SqlParameter("id", SqlDbType.VarChar)
        arrInputParameters(1) = New SqlParameter("transaction_id", SqlDbType.VarChar)
        arrInputParameters(2) = New SqlParameter("cutoff_date", SqlDbType.VarChar)
        arrInputParameters(3) = New SqlParameter("date_transaction", SqlDbType.VarChar)
        arrInputParameters(4) = New SqlParameter("customer_count", SqlDbType.VarChar)
        arrInputParameters(5) = New SqlParameter("regular_customer_count", SqlDbType.VarChar)
        arrInputParameters(6) = New SqlParameter("sc_count", SqlDbType.VarChar)
        arrInputParameters(7) = New SqlParameter("pwd_count", SqlDbType.VarChar)
        arrInputParameters(8) = New SqlParameter("special_discount_name", SqlDbType.VarChar)
        arrInputParameters(9) = New SqlParameter("special_discount_vat", SqlDbType.VarChar)
        arrInputParameters(10) = New SqlParameter("special_discount_is_percent", SqlDbType.VarChar)
        arrInputParameters(11) = New SqlParameter("special_discount_text", SqlDbType.VarChar)
        arrInputParameters(12) = New SqlParameter("special_discount_amount", SqlDbType.VarChar)
        arrInputParameters(13) = New SqlParameter("custom_control_no", SqlDbType.VarChar)
        arrInputParameters(14) = New SqlParameter("custom_name", SqlDbType.VarChar)
        arrInputParameters(15) = New SqlParameter("custom_is_percent", SqlDbType.VarChar)
        arrInputParameters(16) = New SqlParameter("custom_discount_text", SqlDbType.VarChar)
        arrInputParameters(17) = New SqlParameter("custom_discount_vat", SqlDbType.VarChar)
        arrInputParameters(18) = New SqlParameter("custom_discount_amount", SqlDbType.VarChar)
        arrInputParameters(19) = New SqlParameter("gross_sales", SqlDbType.VarChar)
        arrInputParameters(20) = New SqlParameter("gross_dine_in", SqlDbType.VarChar)
        arrInputParameters(21) = New SqlParameter("gross_take_out", SqlDbType.VarChar)
        arrInputParameters(22) = New SqlParameter("gross_delivery", SqlDbType.VarChar)
        arrInputParameters(23) = New SqlParameter("sc_gross", SqlDbType.VarChar)
        arrInputParameters(24) = New SqlParameter("sc_discount", SqlDbType.VarChar)
        arrInputParameters(25) = New SqlParameter("pwd_gross", SqlDbType.VarChar)
        arrInputParameters(26) = New SqlParameter("pwd_discount", SqlDbType.VarChar)
        arrInputParameters(27) = New SqlParameter("pwd_vatable_sales", SqlDbType.VarChar)
        arrInputParameters(28) = New SqlParameter("pwd_vat", SqlDbType.VarChar)
        arrInputParameters(29) = New SqlParameter("regular_customer_gross", SqlDbType.VarChar)
        arrInputParameters(30) = New SqlParameter("regular_customer_vat", SqlDbType.VarChar)
        arrInputParameters(31) = New SqlParameter("regular_service_charge", SqlDbType.VarChar)
        arrInputParameters(32) = New SqlParameter("sc_service_charge", SqlDbType.VarChar)
        arrInputParameters(33) = New SqlParameter("pwd_service_charge", SqlDbType.VarChar)
        arrInputParameters(34) = New SqlParameter("service_charge_amount", SqlDbType.VarChar)
        arrInputParameters(35) = New SqlParameter("regular_service_charge_vat", SqlDbType.VarChar)
        arrInputParameters(36) = New SqlParameter("sc_service_charge_vat", SqlDbType.VarChar)
        arrInputParameters(37) = New SqlParameter("pwd_service_charge_vat", SqlDbType.VarChar)
        arrInputParameters(38) = New SqlParameter("service_charge_vat", SqlDbType.VarChar)
        arrInputParameters(39) = New SqlParameter("regular_delivery_charge", SqlDbType.VarChar)
        arrInputParameters(40) = New SqlParameter("sc_delivery_charge", SqlDbType.VarChar)
        arrInputParameters(41) = New SqlParameter("pwd_delivery_charge", SqlDbType.VarChar)
        arrInputParameters(42) = New SqlParameter("delivery_charge_amount", SqlDbType.VarChar)
        arrInputParameters(43) = New SqlParameter("regular_delivery_charge_vat", SqlDbType.VarChar)
        arrInputParameters(44) = New SqlParameter("sc_delivery_charge_vat", SqlDbType.VarChar)
        arrInputParameters(45) = New SqlParameter("pwd_delivery_charge_vat", SqlDbType.VarChar)
        arrInputParameters(46) = New SqlParameter("delivery_charge_vat", SqlDbType.VarChar)
        arrInputParameters(47) = New SqlParameter("sales_exclusive_of_vat", SqlDbType.VarChar)
        arrInputParameters(48) = New SqlParameter("net_sales", SqlDbType.VarChar)
        arrInputParameters(49) = New SqlParameter("receipt_total", SqlDbType.VarChar)
        arrInputParameters(50) = New SqlParameter("vat", SqlDbType.VarChar)
        arrInputParameters(51) = New SqlParameter("vatable", SqlDbType.VarChar)
        arrInputParameters(52) = New SqlParameter("vat_exempt", SqlDbType.VarChar)
        arrInputParameters(53) = New SqlParameter("zero_rated", SqlDbType.VarChar)
        arrInputParameters(54) = New SqlParameter("sspt", SqlDbType.VarChar)
        arrInputParameters(55) = New SqlParameter("total_amount_due", SqlDbType.VarChar)
        arrInputParameters(56) = New SqlParameter("or_no", SqlDbType.VarChar)
        arrInputParameters(57) = New SqlParameter("terminal_id", SqlDbType.VarChar)
        arrInputParameters(58) = New SqlParameter("terminal_name", SqlDbType.VarChar)
        arrInputParameters(59) = New SqlParameter("branch_name", SqlDbType.VarChar)
        arrInputParameters(60) = New SqlParameter("reset_count", SqlDbType.VarChar)
        arrInputParameters(61) = New SqlParameter("void", SqlDbType.VarChar)
        arrInputParameters(62) = New SqlParameter("user_id", SqlDbType.VarChar)
        arrInputParameters(63) = New SqlParameter("user_name", SqlDbType.VarChar)
        arrInputParameters(64) = New SqlParameter("table_name", SqlDbType.VarChar)
        arrInputParameters(65) = New SqlParameter("waiters_name", SqlDbType.VarChar)
        arrInputParameters(66) = New SqlParameter("start_date", SqlDbType.VarChar)
        arrInputParameters(67) = New SqlParameter("end_date", SqlDbType.VarChar)
        arrInputParameters(68) = New SqlParameter("is_vat", SqlDbType.VarChar)
        arrInputParameters(69) = New SqlParameter("sc_vat", SqlDbType.VarChar)
        arrInputParameters(70) = New SqlParameter("zero_rated_vat", SqlDbType.VarChar)
        arrInputParameters(71) = New SqlParameter("settings_service_charge", SqlDbType.VarChar)
        arrInputParameters(72) = New SqlParameter("settings_delivery_charge", SqlDbType.VarChar)
        arrInputParameters(73) = New SqlParameter("settings_delivery_charge_is_percent", SqlDbType.VarChar)
        arrInputParameters(74) = New SqlParameter("no_of_items", SqlDbType.VarChar)
        arrInputParameters(75) = New SqlParameter("shift_id", SqlDbType.VarChar)
        arrInputParameters(76) = New SqlParameter("total_order", SqlDbType.VarChar)
        arrInputParameters(77) = New SqlParameter("sc_total_order", SqlDbType.VarChar)
        arrInputParameters(78) = New SqlParameter("pwd_total_order", SqlDbType.VarChar)
        arrInputParameters(79) = New SqlParameter("or_less_vat", SqlDbType.VarChar)
        arrInputParameters(80) = New SqlParameter("transaction_count", SqlDbType.VarChar)
        arrInputParameters(81) = New SqlParameter("special_discount_id", SqlDbType.VarChar)

        arrInputValues(0) = id
        arrInputValues(1) = transaction_id
        arrInputValues(2) = cutoff_date
        arrInputValues(3) = date_transaction
        arrInputValues(4) = customer_count
        arrInputValues(5) = regular_customer_count
        arrInputValues(6) = sc_count
        arrInputValues(7) = pwd_count
        arrInputValues(8) = special_discount_name
        arrInputValues(9) = special_discount_vat
        arrInputValues(10) = special_discount_is_percent
        arrInputValues(11) = special_discount_text
        arrInputValues(12) = special_discount_amount
        arrInputValues(13) = custom_control_no
        arrInputValues(14) = custom_name
        arrInputValues(15) = custom_is_percent
        arrInputValues(16) = custom_discount_text
        arrInputValues(17) = custom_discount_vat
        arrInputValues(18) = custom_discount_amount
        arrInputValues(19) = gross_sales
        arrInputValues(20) = gross_dine_in
        arrInputValues(21) = gross_take_out
        arrInputValues(22) = gross_delivery
        arrInputValues(23) = sc_gross
        arrInputValues(24) = sc_discount
        arrInputValues(25) = pwd_gross
        arrInputValues(26) = pwd_discount
        arrInputValues(27) = pwd_vatable_sales
        arrInputValues(28) = pwd_vat
        arrInputValues(29) = regular_customer_gross
        arrInputValues(30) = regular_customer_vat
        arrInputValues(31) = regular_service_charge
        arrInputValues(32) = sc_service_charge
        arrInputValues(33) = pwd_service_charge
        arrInputValues(34) = service_charge_amount
        arrInputValues(35) = regular_service_charge_vat
        arrInputValues(36) = sc_service_charge_vat
        arrInputValues(37) = pwd_service_charge_vat
        arrInputValues(38) = service_charge_vat
        arrInputValues(39) = regular_delivery_charge
        arrInputValues(40) = sc_delivery_charge
        arrInputValues(41) = pwd_delivery_charge
        arrInputValues(42) = delivery_charge_amount
        arrInputValues(43) = regular_delivery_charge_vat
        arrInputValues(44) = sc_delivery_charge_vat
        arrInputValues(45) = pwd_delivery_charge_vat
        arrInputValues(46) = delivery_charge_vat
        arrInputValues(47) = sales_exclusive_of_vat
        arrInputValues(48) = net_sales
        arrInputValues(49) = receipt_total
        arrInputValues(50) = vat
        arrInputValues(51) = vatable
        arrInputValues(52) = vat_exempt
        arrInputValues(53) = zero_rated
        arrInputValues(54) = sspt
        arrInputValues(55) = total_amount_due
        arrInputValues(56) = or_no
        arrInputValues(57) = terminal_id
        arrInputValues(58) = terminal_name
        arrInputValues(59) = branch_name
        arrInputValues(60) = reset_count
        arrInputValues(61) = void
        arrInputValues(62) = mGlobalVariables.mUserID
        arrInputValues(63) = mGlobalVariables.mUserName
        arrInputValues(64) = table_name
        arrInputValues(65) = waiters_name
        arrInputValues(66) = start_date
        arrInputValues(67) = end_date
        arrInputValues(68) = is_vat
        arrInputValues(69) = sc_vat
        arrInputValues(70) = zero_rated_vat
        arrInputValues(71) = settings_service_charge
        arrInputValues(72) = settings_delivery_charge
        arrInputValues(73) = settings_delivery_charge_is_percent
        arrInputValues(74) = no_of_items
        arrInputValues(75) = shift_id
        arrInputValues(76) = total_order
        arrInputValues(77) = sc_total_order
        arrInputValues(78) = pwd_total_order
        arrInputValues(79) = or_less_vat
        arrInputValues(80) = rules_tables.mGetTransactionCount
        arrInputValues(81) = special_discount_id



        result = dbset.mExecProcStr("qResto_spInsertBillingStatement", arrInputParameters, arrInputValues)
        audit.InsertDeleteAudit("INSERT", "qResto_BillingStatement", id, mGlobalVariables.mUserID)


        Return result
    End Function
    Public Function mInsertBillingStatementMenuOrders(ByVal billing_id As String, _
 ByVal name As String, _
 ByVal price As Decimal, _
 ByVal qty As Decimal, _
 ByVal cost As Decimal, _
 ByVal total As Decimal, _
 ByVal remarks As String, _
 ByVal _date As DateTime, _
 ByVal order_type_id As Integer, _
 ByVal table_name As String) As String

        Dim result As String
        Dim arrInputParameters(9) As SqlParameter
        Dim arrInputValues(9) As String

        arrInputParameters(0) = New SqlParameter("billing_id", SqlDbType.VarChar)
        arrInputParameters(1) = New SqlParameter("name", SqlDbType.VarChar)
        arrInputParameters(2) = New SqlParameter("price", SqlDbType.VarChar)
        arrInputParameters(3) = New SqlParameter("qty", SqlDbType.VarChar)
        arrInputParameters(4) = New SqlParameter("cost", SqlDbType.VarChar)
        arrInputParameters(5) = New SqlParameter("total", SqlDbType.VarChar)
        arrInputParameters(6) = New SqlParameter("remarks", SqlDbType.VarChar)
        arrInputParameters(7) = New SqlParameter("date", SqlDbType.VarChar)
        arrInputParameters(8) = New SqlParameter("order_type_id", SqlDbType.VarChar)
        arrInputParameters(9) = New SqlParameter("table_name", SqlDbType.VarChar)

        arrInputValues(0) = billing_id
        arrInputValues(1) = name
        arrInputValues(2) = price
        arrInputValues(3) = qty
        arrInputValues(4) = cost
        arrInputValues(5) = total
        arrInputValues(6) = remarks
        arrInputValues(7) = _date
        arrInputValues(8) = order_type_id
        arrInputValues(9) = table_name



        result = dbset.mExecProcStr("qResto_spInsertBillingStatementMenuOrders", arrInputParameters, arrInputValues)


        Return result
    End Function
    Public Function mGetTransactionStartDate(ByVal transaction_id As Integer) As DataTable
        Dim result As DataTable = Nothing
        Dim arrInputParameters(0) As SqlParameter
        Dim arrInputValues(0) As String

        arrInputParameters(0) = New SqlParameter("transaction_id", SqlDbType.VarChar)

        arrInputValues(0) = transaction_id


        result = dbset.mExecProcDt("qResto_spGetTransactionStartDate", arrInputParameters, arrInputValues)

        Return result
    End Function
    Public Function mGetTransactionWaiter(ByVal transaction_id As Integer) As DataTable
        Dim result As DataTable = Nothing
        Dim arrInputParameters(0) As SqlParameter
        Dim arrInputValues(0) As String

        arrInputParameters(0) = New SqlParameter("transaction_id", SqlDbType.VarChar)

        arrInputValues(0) = transaction_id


        result = dbset.mExecProcDt("qResto_spGetTransactionWaiter", arrInputParameters, arrInputValues)

        Return result
    End Function

#End Region
    Public Function mGetCustomerEncoded(ByVal transaction_id As Integer, ByVal sc_count As Integer, ByVal pwd_count As Integer, ByVal zero_rated As Boolean) As Integer
        Dim result As Integer = 0

        Dim arrInputParameters(3) As SqlParameter
        Dim arrInputValues(3) As String

        arrInputParameters(0) = New SqlParameter("transaction_id", SqlDbType.VarChar)
        arrInputParameters(1) = New SqlParameter("sc_count", SqlDbType.VarChar)
        arrInputParameters(2) = New SqlParameter("pwd_count", SqlDbType.VarChar)
        arrInputParameters(3) = New SqlParameter("zero_rated", SqlDbType.VarChar)


        arrInputValues(0) = transaction_id
        arrInputValues(1) = sc_count
        arrInputValues(2) = pwd_count
        arrInputValues(3) = zero_rated

        result = dbset.mExecProcReturnValue("qResto_spGetCustomerEncoded", arrInputParameters, arrInputValues)

        Return result
    End Function
    Public Function mDeleteCustomerTransaction(ByVal transaction_id As Integer, ByVal customer_id As Integer) As String
        Dim result As String
        Dim arrInputParameters(1) As SqlParameter
        Dim arrInputValues(1) As String

        arrInputParameters(0) = New SqlParameter("transaction_id", SqlDbType.VarChar)
        arrInputParameters(1) = New SqlParameter("id", SqlDbType.VarChar)

        arrInputValues(0) = transaction_id
        arrInputValues(1) = customer_id


        result = dbset.mExecProcStr("qResto_spDeleteCustomerTransaction", arrInputParameters, arrInputValues)

        Return result
    End Function
    Public Function mGetCustomer(ByVal transaction_id As Integer) As DataTable
        Dim result As DataTable

        Dim arrInputParameters(0) As SqlParameter
        Dim arrInputValues(0) As String

        arrInputParameters(0) = New SqlParameter("transaction_id", SqlDbType.VarChar)

        arrInputValues(0) = transaction_id

        result = dbset.mExecProcDt("qResto_spGetCustomer", arrInputParameters, arrInputValues)

        Return result
    End Function
End Class
