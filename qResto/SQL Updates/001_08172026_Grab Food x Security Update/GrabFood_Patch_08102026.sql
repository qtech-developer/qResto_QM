-- ============================================================================
-- 1. IDEMPOTENT TABLE CREATION
-- This checks if the table exists. If it doesn't, it creates it.
-- If it does, it skips creation and prevents the "table already exists" error.
-- ============================================================================
IF OBJECT_ID('dbo.qResto_GrabFood', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.qResto_GrabFood (
        id INT NOT NULL PRIMARY KEY IDENTITY (1,1),
        payment_id NVARCHAR(100) NULL,
		details NVARCHAR(500) NULL,
        order_number NVARCHAR(50) NULL,
        amount DECIMAL(18,2) NULL,
        shift_id INT NULL,
        cutoff_date DATETIME NULL
    );
    PRINT 'Table [qResto_GrabFood] created successfully.';
END
ELSE
BEGIN
    PRINT 'Table [qResto_GrabFood] already exists. Skipping creation.';
END
GO

-- ============================================================================
-- 2. PROCEDURES ROOM
-- Paste your CREATE OR ALTER PROCEDURE queries below.
-- IMPORTANT: You must place the word "GO" after every procedure definition 
-- so SQL Server processes them as separate batches.
-- ============================================================================

-- Procedure Space 1
CREATE OR ALTER PROCEDURE [dbo].[qResto_spInsertGrabFood]
@payment_id NVARCHAR(100),
@details NVARCHAR(100),
@order_number NVARCHAR(100),
@amount DECIMAL(18,2),
@shift_id	INT,
@cutoff_date	DATETIME
AS
BEGIN

INSERT INTO qResto_GrabFood
(
payment_id,
details,
order_number,
amount,
shift_id,
cutoff_date
)
VALUES
(
@payment_id,
@details,
@order_number,
@amount,
@shift_id,
@cutoff_date
)

END
GO

-- Procedure Space 2
ALTER PROCEDURE [dbo].[qResto_spInsertZReading] 
	@cutoff_date		DATETIME,
	@user_name			NVARCHAR(100),
	@preturn			INT OUT
AS
BEGIN
DECLARE @void_count			INT,
		@void_amount		DECIMAL(18,2),
		@new_grand_total	DECIMAL(18,2),
		@old_grand_total	DECIMAL(18,2),
		@zcount			INT,
		@start_or			NVARCHAR(100),
		@end_or				NVARCHAR(100),
		@terminal_name		NVARCHAR(100),
		@reset_count		INT,
		@terminal_id		NVARCHAR(100),
		@zreading_id		INT,
		@is_vat				BIT,
		@transaction_count	INT


SELECT @is_vat=is_vat_reg
FROM qResto_BIR

SELECT TOP 1 @start_or=or_no
FROM qResto_Payment
WHERE cutoff_date=@cutoff_date  and void=0
ORDER BY date_transaction ASC

SELECT TOP 1 @end_or=or_no
FROM qResto_Payment
WHERE cutoff_date=@cutoff_date and void=0
ORDER BY date_transaction DESC

SELECT @reset_count=COUNT(*)
FROM qResto_POSReset

SELECT @terminal_name=terminal_name,@terminal_id=terminal_id
FROM qResto_CompanyProfile


SELECT  @void_amount=ISNULL(SUM(total_amount_due),0),@void_count=COUNT(*)
FROM qResto_Payment
WHERE cutoff_date=@cutoff_date and void=1

SELECT  @transaction_count=COUNT(*)
FROM qResto_Payment
WHERE cutoff_date=@cutoff_date 

SELECT @new_grand_total=SUM(total_amount_due)
FROM qResto_Payment
WHERE void=0 and date_voided is null

SELECT @zcount=COUNT(*)+1
FROM qResto_ZReading


INSERT INTO qResto_ZReading (report_date,
							pos_name,
							reset_count,
							user_name,
							new_grand_total,
							old_grand_total,
							start_or,
							end_or,
							vatable,
							vat,
							vat_exempt,
							zero_rated,
							total_discount,
							service_charge,
							delivery_charge,
							custom_discount_amount,
							custom_discount_count,
							special_discount_amount,
							special_discount_count,
							pwd_discount_amount,
							pwd_discount_count,
							sc_discount_amount,
							sc_discount_count,
							void_count,
							void_amount,
							refund_count,
							refund_amount,
							void_returns_count,
							void_returns_amount,
							transaction_count,
							terminal_id,
							cutoff_date,
							is_vat,
							zcount,
							net_sales,
							gross_sales,
							customer_count)

SELECT	GETDATE() report_date,
		@terminal_name terminal_name,
		@reset_count reset_count,
		@user_name operators_name,
		@new_grand_total new_grand_total,
		@new_grand_total-ISNULL(SUM(total_amount_due),0.00) old_grand_total,
		ISNULL(@start_or,'') start_or,
		ISNULL(@end_or,'') end_or,
		ISNULL(SUM(vatable),0) vatable,
		ISNULL(SUM(vat),0) vat,
		ISNULL(SUM(vat_exempt),0) vat_exempt,
		ISNULL(SUM(zero_rated),0) zero_rated,
		ISNULL(SUM(sc_discount+pwd_discount+custom_discount_amount+special_discount_amount)*-1,0) total_discount,
		ISNULL(SUM(service_charge_amount),0) service_charge,
		ISNULL(SUM(delivery_charge_amount),0) delivery_charge,
		ISNULL(SUM(custom_discount_amount)*-1,0) custom_discount_amount,
		ISNULL(SUM(CASE WHEN custom_discount_amount>0 then 1 ELSE 0 END),0) custom_discount_count,
		ISNULL(SUM(special_discount_amount)*-1,0) special_discount_amount,
		ISNULL(SUM(CASE WHEN special_discount_amount>0 then 1 ELSE 0 END),0) special_discount_count,
		ISNULL(SUM(pwd_discount)*-1,0) pwd_discount_amount,
		ISNULL(SUM(CASE WHEN pwd_discount>0 then 1 ELSE 0 END),0) pwd_discount_count,
		ISNULL(SUM(sc_discount)*-1,0) sc_discount_amount,
		ISNULL(SUM(CASE WHEN sc_discount>0 then 1 ELSE 0 END),0) sc_discount_count,
		ISNULL(@void_count,0) void_count,
		ISNULL(@void_amount,0) void_amount,
		0 refund_count,
		0.00 refund_amount,
		0 void_returns_count,
		0.00 void_returns_amount,
		ISNULL(@transaction_count,0) transaction_count,
		@terminal_id terminal_id,
		@cutoff_date cutoff_date,
		@is_vat,
		@zcount,
		ISNULL(SUM(total_amount_due),0),
		ISNULL(SUM(gross_sales),0),
		ISNULL(SUM(a.customer_count),0)
FROM qResto_Payment a
WHERE cutoff_date=@cutoff_date
and void=0 and date_voided is null

SET @zreading_id=SCOPE_IDENTITY()
--PAYMENT
DECLARE @table			TABLE(name			NVARCHAR(100),
							  pay_count		INT,
							  amount		DECIMAL(18,2))

INSERT INTO @table (amount,pay_count,name)
	SELECT ISNULL(SUM(b1.amount),0.00),COUNT(*),card_provider
	FROM qResto_Payment a1
	INNER JOIN qResto_CreditCard b1 ON a1.id=b1.payment_id
	WHERE  void=0 and b1.cutoff_date=@cutoff_date  and date_voided is null
	GROUP BY card_provider

INSERT INTO @table (amount,pay_count,name)
	SELECT ISNULL(SUM(b1.amount),0.00),COUNT(*),'CHEQUE - ' + b1.bank_name
	FROM qResto_Payment a1
	INNER JOIN qResto_Cheque b1 ON a1.id=b1.payment_id
	WHERE  void=0 and b1.cutoff_date=@cutoff_date and date_voided is null
	GROUP BY bank_name

INSERT INTO @table (amount,pay_count,name)
	SELECT ISNULL(SUM(b1.amount),0.00),COUNT(*),'PERSONAL - ' + b1.name
	FROM qResto_Payment a1
	INNER JOIN qResto_PersonalCredit b1 ON a1.id=b1.payment_id
	WHERE  void=0 and b1.cutoff_date=@cutoff_date and date_voided is null
	GROUP BY b1.name

INSERT INTO @table (amount,pay_count,name)
	SELECT ISNULL(SUM(b1.amount),0.00),COUNT(*),'GC'
	FROM qResto_Payment a1
	INNER JOIN qResto_GC b1 ON a1.id=b1.payment_id
	WHERE  void=0 and b1.cutoff_date=@cutoff_date and date_voided is null


	INSERT INTO @table (amount,pay_count,name)
	SELECT ISNULL(SUM(b1.cash-b1.change),0.00),COUNT(*),'Cash'
	FROM qResto_Payment a1
	INNER JOIN qResto_Cash b1 ON a1.id=b1.payment_id
	WHERE  void=0 and b1.cutoff_date=@cutoff_date and date_voided is null

	INSERT INTO @table (amount,pay_count,name)
	SELECT ISNULL(SUM(b1.amount),0.00),COUNT(*),'GCASH'
	FROM qResto_Payment a1
	INNER JOIN qResto_Gcash b1 ON a1.id=b1.payment_id
	WHERE  void=0 and b1.cutoff_date=@cutoff_date and date_voided is null
	
	INSERT INTO @table (amount,pay_count,name)
	SELECT ISNULL(SUM(b1.amount),0.00),COUNT(*),'PAYMAYA'
	FROM qResto_Payment a1
	INNER JOIN qResto_Paymaya b1 ON a1.id=b1.payment_id
	WHERE  void=0 and b1.cutoff_date=@cutoff_date and date_voided is null


	INSERT INTO @table (amount,pay_count,name)
	SELECT ISNULL(SUM(b1.amount),0.00),COUNT(*),
			d1.name
	FROM qResto_Payment a1
	INNER JOIN qResto_Credit b1 ON a1.id=b1.payment_id
	INNER JOIN qResto_ComplimentaryCode c1 ON b1.complimentary_code_id=c1.id
	INNER JOIN qResto_ComplimentaryCategory d1 ON c1.category_id=d1.id
	WHERE  void=0 and b1.cutoff_date=@cutoff_date and date_voided is null
	GROUP BY c1.category_id ,d1.name
	
	
	INSERT INTO @table (amount,pay_count,name)
	SELECT ISNULL(SUM(b1.amount),0.00),COUNT(*),'FOOD PANDA'
	FROM qResto_Payment a1
	INNER JOIN qResto_FoodPanda b1 ON a1.id=b1.payment_id
	WHERE  void=0 and b1.cutoff_date=@cutoff_date and date_voided is null

	INSERT INTO @table (amount,pay_count,name)
	SELECT ISNULL(SUM(b1.amount),0.00),COUNT(*),'GRAB FOOD'
	FROM qResto_Payment a1
	INNER JOIN qResto_GrabFood b1 ON a1.id=b1.payment_id
	WHERE  void=0 and b1.cutoff_date=@cutoff_date and date_voided is null

	INSERT INTO qResto_ZReadingPayment
	SELECT @zreading_id,name,pay_count,amount
	FROM @table
	WHERE amount<>0

	UPDATE qResto_Cutoff SET end_date=GETDATE() WHERE end_date is null

	SET @preturn=@zreading_id
	RETURN @preturn
END
GO


BEGIN
	IF NOT EXISTS (
		SELECT * 
		FROM INFORMATION_SCHEMA.COLUMNS 
		WHERE TABLE_NAME = 'qResto_Payment' 
		AND COLUMN_NAME = 'processed_by'
	)
	BEGIN
		ALTER TABLE qResto_Payment 
		ADD processed_by VARCHAR(200) -- Replace VARCHAR(100) with your actual data type
	END
END
GO

ALTER PROCEDURE [dbo].[qResto_spReportOR]
@id			NVARCHAR(100)
AS
BEGIN
SELECT 
a.id,
CONVERT(VARCHAR(100),a.transaction_id) transaction_id,
a.cutoff_date,
a.date_transaction,
a.customer_count,
a.regular_customer_count,
a.sc_count,
a.pwd_count,
a.special_discount_name,
a.special_discount_vat,
a.special_discount_is_percent,
a.special_discount_text,
a.special_discount_amount,
a.custom_control_no,
a.custom_name,
a.custom_is_percent,
a.custom_discount_text,
a.custom_discount_vat,
a.custom_discount_amount,
a.total_order gross_sales,
a.gross_dine_in,
a.gross_take_out,
a.gross_delivery,
a.sc_gross,
a.sc_discount,
a.pwd_gross,
a.pwd_discount,
a.pwd_vatable_sales,
a.pwd_vat,
a.regular_customer_gross,
a.regular_customer_vat,
a.regular_service_charge,
a.sc_service_charge,
a.pwd_service_charge,
a.service_charge_amount,
a.regular_service_charge_vat,
a.sc_service_charge_vat,
a.pwd_service_charge_vat,
a.service_charge_vat,
a.regular_delivery_charge,
a.sc_delivery_charge,
a.pwd_delivery_charge,
a.delivery_charge_amount,
a.regular_delivery_charge_vat,
a.sc_delivery_charge_vat,
a.pwd_delivery_charge_vat,
a.delivery_charge_vat,
a.sales_exclusive_of_vat,
a.net_sales,
a.receipt_total,
a.vat,
a.vatable,
a.vat_exempt,
a.zero_rated,
a.sspt,
a.total_amount_due,
a.or_no,
a.terminal_id,
a.terminal_name,
a.branch_name,
a.reset_count,
a.void,
a.date_voided,
a.user_id,
a.user_name,
a.table_name,
a.waiters_name,
CONVERT(VARCHAR(5),a.start_date,108) start_date,
CONVERT(VARCHAR(5),a.end_date,108) end_date,
a.is_vat,
a.sc_vat,
a.zero_rated_vat,
or_less_vat less_vat,
a.settings_service_charge,
CONVERT(VARCHAR(100),CASE a.settings_delivery_charge_is_percent WHEN 1 THEN CONVERT(INT,a.settings_delivery_charge) ELSE a.settings_delivery_charge END) settings_delivery_charge,
ISNULL(b.amount,0) cheque_amount,
ISNULL(c.amount,0) credit_card_amount,
ISNULL(d.amount,0) personal_credit_card_amount,
ISNULL(e.amount,0) gc_amount,
ISNULL(f.cash,0) cash_amount,
ISNULL(f.change,0) change_amount,
no_of_items,
b.date cheque_date,
b.bank_name cheque_bank_name,
b.cheque_no cheque_no,
c.card_provider card_type,
'*************' + RIGHT(c.card_no,3) card_no,
c.name card_holder,
c.code,
e.card_no gc_card_no,
e.code gc_code,
d.name personal_credit_name,
d.contact_no personal_credit_contact,
d.address personal_credit_address,
dbo.qResto_fnCustomerEncodedCount(a.id) Customer_Encoded_Count,
ISNULL(g.name,'') gcash_name,
ISNULL(g.gcash_number,'') gcash_number,
ISNULL(g.reference_number,'') gcash_ref_number,
ISNULL(g.amount,0.00) gcash_amount,
ISNULL(h.account_number,'') paymaya_number,
ISNULL(h.name,'') paymaya_name,
ISNULL(h.reference_number,'') paymaya_ref_number,
ISNULL(h.amount,0.00) paymaya_amount,
ISNULL(k.name,'') comp_name,
ISNULL(k.code,'') comp_code,
ISNULL(k.company,'') comp_company,
ISNULL(i.amount,0.00) credit_amount,
ISNULL(j.details,'') fp_details,
ISNULL(j.order_number,'') fp_order_number,
ISNULL(j.amount,0.00) fp_amount,
ISNULL(gf.details, '') gf_details,
ISNULL(gf.order_number, '') gf_order_number,
ISNULL(gf.amount, 0.00) gf_amount,
ISNULL(a.processed_by, '') processed_by_user
FROM qResto_Payment a
LEFT JOIN qResto_Cheque b ON a.id=b.payment_id
LEFT JOIN qResto_CreditCard c ON a.id=c.payment_id
LEFT JOIN qResto_PersonalCredit d ON a.id=d.payment_id
LEFT JOIN qResto_GC e ON a.id=e.payment_id
LEFT JOIN qResto_Cash f ON a.id=f.payment_id
LEFT JOIN qResto_Gcash g ON a.id=g.payment_id
LEFT JOIN qResto_Paymaya h ON a.id=h.payment_id
LEFT JOIN qResto_Credit i ON a.id=i.payment_id
LEFT JOIN qResto_FoodPanda j ON a.id=j.payment_id
LEFT JOIN qResto_ComplimentaryCode k ON i.complimentary_code_id=k.id
LEFT JOIN qResto_GrabFood gf ON a.id = gf.payment_id
WHERE a.id=@id
END

GO

ALTER PROCEDURE [dbo].[qResto_spInsertPayment]
@id NVARCHAR(100),
@transaction_id INT,
@cutoff_date DATETIME,
@date_transaction DATETIME,
@customer_count INT,
@regular_customer_count INT,
@sc_count INT,
@pwd_count INT,
@special_discount_name NVARCHAR(100),
@special_discount_vat DECIMAL(18,2),
@special_discount_is_percent BIT,
@special_discount_text DECIMAL(18,2),
@special_discount_amount DECIMAL(18,2),
@custom_control_no NVARCHAR(100),
@custom_name NVARCHAR(100),
@custom_is_percent BIT,
@custom_discount_text DECIMAL(18,2),
@custom_discount_vat DECIMAL(18,2),
@custom_discount_amount DECIMAL(18,2),
@gross_sales DECIMAL(18,2),
@gross_dine_in DECIMAL(18,2),
@gross_take_out DECIMAL(18,2),
@gross_delivery DECIMAL(18,2),
@sc_gross DECIMAL(18,2),
@sc_discount DECIMAL(18,2),
@pwd_gross DECIMAL(18,2),
@pwd_discount DECIMAL(18,2),
@pwd_vatable_sales DECIMAL(18,2),
@pwd_vat DECIMAL(18,2),
@regular_customer_gross DECIMAL(18,2),
@regular_customer_vat DECIMAL(18,2),
@regular_service_charge DECIMAL(18,2),
@sc_service_charge DECIMAL(18,2),
@pwd_service_charge DECIMAL(18,2),
@service_charge_amount DECIMAL(18,2),
@regular_service_charge_vat DECIMAL(18,2),
@sc_service_charge_vat DECIMAL(18,2),
@pwd_service_charge_vat DECIMAL(18,2),
@service_charge_vat DECIMAL(18,2),
@regular_delivery_charge DECIMAL(18,2),
@sc_delivery_charge DECIMAL(18,2),
@pwd_delivery_charge DECIMAL(18,2),
@delivery_charge_amount DECIMAL(18,2),
@regular_delivery_charge_vat DECIMAL(18,2),
@sc_delivery_charge_vat DECIMAL(18,2),
@pwd_delivery_charge_vat DECIMAL(18,2),
@delivery_charge_vat DECIMAL(18,2),
@sales_exclusive_of_vat DECIMAL(18,2),
@net_sales DECIMAL(18,2),
@receipt_total DECIMAL(18,2),
@vat DECIMAL(18,2),
@vatable DECIMAL(18,2),
@vat_exempt DECIMAL(18,2),
@zero_rated DECIMAL(18,2),
@sspt DECIMAL(18,2),
@total_amount_due DECIMAL(18,2),
@or_no NVARCHAR(100),
@terminal_id NVARCHAR(100),
@terminal_name NVARCHAR(100),
@branch_name NVARCHAR(100),
@reset_count INT,
@void BIT,
@user_id INT,
@user_name NVARCHAR(100),
@table_name NVARCHAR(100),
@waiters_name NVARCHAR(100),
@start_date DATETIME,
@end_date DATETIME,
@is_vat	BIT,
@sc_vat	DECIMAL(18,2),
@zero_rated_vat	DECIMAL(18,2),
@settings_service_charge DECIMAL(18,2),
@settings_delivery_charge DECIMAL(18,2),
@settings_delivery_charge_is_percent BIT,
@no_of_items DECIMAL(18,2),
@shift_id	INT,
@total_order	DECIMAL(18,2),
@sc_total_order DECIMAL(18,2),
@pwd_total_order DECIMAL(18,2),
@or_less_vat	DECIMAL(18,2),
@transaction_count	INT,
@special_discount_id	INT,
@processed_by_user NVARCHAR(200)

AS
BEGIN

INSERT INTO qResto_Payment
(
id,
transaction_id,
cutoff_date,
date_transaction,
customer_count,
regular_customer_count,
sc_count,
pwd_count,
special_discount_name,
special_discount_vat,
special_discount_is_percent,
special_discount_text,
special_discount_amount,
custom_control_no,
custom_name,
custom_is_percent,
custom_discount_text,
custom_discount_vat,
custom_discount_amount,
gross_sales,
gross_dine_in,
gross_take_out,
gross_delivery,
sc_gross,
sc_discount,
pwd_gross,
pwd_discount,
pwd_vatable_sales,
pwd_vat,
regular_customer_gross,
regular_customer_vat,
regular_service_charge,
sc_service_charge,
pwd_service_charge,
service_charge_amount,
regular_service_charge_vat,
sc_service_charge_vat,
pwd_service_charge_vat,
service_charge_vat,
regular_delivery_charge,
sc_delivery_charge,
pwd_delivery_charge,
delivery_charge_amount,
regular_delivery_charge_vat,
sc_delivery_charge_vat,
pwd_delivery_charge_vat,
delivery_charge_vat,
sales_exclusive_of_vat,
net_sales,
receipt_total,
vat,
vatable,
vat_exempt,
zero_rated,
sspt,
total_amount_due,
or_no,
terminal_id,
terminal_name,
branch_name,
reset_count,
void,
user_id,
user_name,
table_name,
waiters_name,
start_date,
end_date,
is_vat,
sc_vat,
zero_rated_vat,
settings_service_charge,
settings_delivery_charge,
settings_delivery_charge_is_percent,
no_of_items,
shift_id,
total_order,
sc_total_order,
pwd_total_order,
or_less_vat,
transaction_count,
special_discount_id,
processed_by
)
VALUES
(
@id,
@transaction_id,
@cutoff_date,
@date_transaction,
@customer_count,
@regular_customer_count,
@sc_count,
@pwd_count,
@special_discount_name,
@special_discount_vat,
@special_discount_is_percent,
@special_discount_text,
@special_discount_amount,
@custom_control_no,
@custom_name,
@custom_is_percent,
@custom_discount_text,
@custom_discount_vat,
@custom_discount_amount,
@gross_sales,
@gross_dine_in,
@gross_take_out,
@gross_delivery,
@sc_gross,
@sc_discount,
@pwd_gross,
@pwd_discount,
@pwd_vatable_sales,
@pwd_vat,
@regular_customer_gross,
@regular_customer_vat,
@regular_service_charge,
@sc_service_charge,
@pwd_service_charge,
@service_charge_amount,
@regular_service_charge_vat,
@sc_service_charge_vat,
@pwd_service_charge_vat,
@service_charge_vat,
@regular_delivery_charge,
@sc_delivery_charge,
@pwd_delivery_charge,
@delivery_charge_amount,
@regular_delivery_charge_vat,
@sc_delivery_charge_vat,
@pwd_delivery_charge_vat,
@delivery_charge_vat,
@sales_exclusive_of_vat,
@net_sales,
@receipt_total,
@vat,
@vatable,
@vat_exempt,
@zero_rated,
@sspt,
@total_amount_due,
@or_no,
@terminal_id,
@terminal_name,
@branch_name,
@reset_count,
@void,
@user_id,
@user_name,
@table_name,
@waiters_name,
@start_date,
GETDATE(),
@is_vat,
@sc_vat,
@zero_rated_vat,
@settings_service_charge,
@settings_delivery_charge,
@settings_delivery_charge_is_percent,
@no_of_items,
@shift_id,
@total_order,
@sc_total_order,
@pwd_total_order,
@or_less_vat,
@transaction_count,
@special_discount_id,
@processed_by_user
)
END
GO

ALTER PROCEDURE [dbo].[qResto_spInsertXReading] 
	@shift_id			INT,
	@preturn			INT OUT
AS
BEGIN
DECLARE @void_count		INT,
		@void_amount	DECIMAL(18,2),
		@opening_amount	DECIMAL(18,2),
		@batch_no		INT,
		@start_or		NVARCHAR(100),
		@end_or			NVARCHAR(100),
		@cutoff_date	DATETIME,
		@terminal_name		NVARCHAR(100),
		@operators_name		NVARCHAR(100),
		@reset_count		INT,
		@terminal_id		NVARCHAR(100),
		@xreading_id		INT,
		@is_vat				BIT,
		@transaction_count	INT

SELECT @is_vat=is_vat_reg
FROM qResto_BIR

SELECT TOP 1 @start_or=or_no
FROM qResto_Payment
WHERE shift_id=@shift_id and void=0
ORDER BY date_transaction ASC

SELECT TOP 1 @end_or=or_no
FROM qResto_Payment
WHERE shift_id=@shift_id  and void=0
ORDER BY date_transaction DESC

SELECT @reset_count=COUNT(*)
FROM qResto_POSReset

SELECT @terminal_name=terminal_name,@terminal_id=terminal_id
FROM qResto_CompanyProfile
SELECT @cutoff_date=date
FROM qResto_Cutoff
WHERE end_date is null

SELECT @void_count=COUNT(*),
	   @void_amount=ISNULL(SUM(total_amount_due),0)
FROM qResto_Payment
WHERE shift_id=@shift_id and void=1

SELECT @transaction_count=COUNT(*)
FROM qResto_Payment
WHERE shift_id=@shift_id

SELECT @opening_amount=initial_money,@operators_name=b.firstname + ' ' + b.middlename + ' ' + b.lastname
FROM qResto_UserLogins a
INNER JOIN qResto_User b ON a.user_id=b.id
WHERE a.id=@shift_id

SELECT @batch_no=COUNT(*)+1
FROM qResto_XReading
WHERE cutoff_date=@cutoff_date


INSERT INTO qResto_XReading (report_date,
							pos_name,
							reset_count,
							user_name,
							batch_no,
							opening_amount,
							ending_amount,
							start_or,
							end_or,
							vatable,
							vat,
							vat_exempt,
							zero_rated,
							total_discount,
							service_charge,
							delivery_charge,
							custom_discount_amount,
							custom_discount_count,
							special_discount_amount,
							special_discount_count,
							pwd_discount_amount,
							pwd_discount_count,
							sc_discount_amount,
							sc_discount_count,
							void_count,
							void_amount,
							refund_count,
							refund_amount,
							void_returns_count,
							void_returns_amount,
							transaction_count,
							terminal_id,
							cutoff_date,
							shift_id,
							is_vat)

SELECT	GETDATE() report_date,
		@terminal_name terminal_name,
		@reset_count reset_count,
		@operators_name operators_name,
		@batch_no batch_no,
		@opening_amount opening_amount,
		SUM(total_amount_due)+@opening_amount ending_total,
		@start_or start_or,
		@end_or end_or,
		SUM(vatable) vatable,
		SUM(vat) vat,
		SUM(vat_exempt) vat_exempt,
		SUM(zero_rated) zero_rated,
		SUM(sc_discount+pwd_discount+custom_discount_amount+special_discount_amount)*-1 total_discount,
		SUM(service_charge_amount) service_charge,
		SUM(delivery_charge_amount) delivery_charge,
		SUM(custom_discount_amount)*-1 custom_discount_amount,
		SUM(CASE WHEN custom_discount_amount>0 then 1 ELSE 0 END) custom_discount_count,
		SUM(special_discount_amount)*-1 special_discount_amount,
		SUM(CASE WHEN special_discount_amount>0 then 1 ELSE 0 END) special_discount_count,
		SUM(pwd_discount)*-1 pwd_discount_amount,
		SUM(CASE WHEN pwd_discount>0 then 1 ELSE 0 END) pwd_discount_count,
		SUM(sc_discount)*-1 sc_discount_amount,
		SUM(CASE WHEN sc_discount>0 then 1 ELSE 0 END) sc_discount_count,
		@void_count void_count,
		@void_amount void_amount,
		0 refund_count,
		0.00 refund_amount,
		0 void_returns_count,
		0.00 void_returns_amount,
		@transaction_count transaction_count,
		@terminal_id terminal_id,
		@cutoff_date cutoff_date,
		@shift_id shift_id,
		@is_vat
FROM qResto_Payment a
WHERE shift_id=@shift_id
and void=0 and date_voided is null

SET @xreading_id=SCOPE_IDENTITY()
--PAYMENT
DECLARE @table			TABLE(name			NVARCHAR(100),
							  pay_count		INT,
							  amount		DECIMAL(18,2))

INSERT INTO @table (amount,pay_count,name)
	SELECT ISNULL(SUM(b1.amount),0.00),COUNT(*),card_provider
	FROM qResto_Payment a1
	INNER JOIN qResto_CreditCard b1 ON a1.id=b1.payment_id
	WHERE  void=0 and b1.shift_id=@shift_id and date_voided is null
	GROUP BY card_provider

INSERT INTO @table (amount,pay_count,name)
	SELECT ISNULL(SUM(b1.amount),0.00),COUNT(*),'CHEQUE - ' + b1.bank_name
	FROM qResto_Payment a1
	INNER JOIN qResto_Cheque b1 ON a1.id=b1.payment_id
	WHERE  void=0 and b1.shift_id=@shift_id and date_voided is null
	GROUP BY bank_name

INSERT INTO @table (amount,pay_count,name)
	SELECT ISNULL(SUM(b1.amount),0.00),COUNT(*),'PERSONAL - ' + b1.name
	FROM qResto_Payment a1
	INNER JOIN qResto_PersonalCredit b1 ON a1.id=b1.payment_id
	WHERE  void=0 and b1.shift_id=@shift_id and date_voided is null
	GROUP BY b1.name

INSERT INTO @table (amount,pay_count,name)
	SELECT ISNULL(SUM(b1.amount),0.00),COUNT(*),'GC'
	FROM qResto_Payment a1
	INNER JOIN qResto_GC b1 ON a1.id=b1.payment_id
	WHERE  void=0 and b1.shift_id=@shift_id and date_voided is null


	INSERT INTO @table (amount,pay_count,name)
	SELECT ISNULL(SUM(b1.cash-b1.change),0.00),COUNT(*),'Cash'
	FROM qResto_Payment a1
	INNER JOIN qResto_Cash b1 ON a1.id=b1.payment_id
	WHERE  void=0 and b1.shift_id=@shift_id and date_voided is null

	INSERT INTO @table (amount,pay_count,name)
	SELECT ISNULL(SUM(b1.amount),0.00),COUNT(*),'GCASH'
	FROM qResto_Payment a1
	INNER JOIN qResto_Gcash b1 ON a1.id=b1.payment_id
	WHERE  void=0 and b1.shift_id=@shift_id and date_voided is null
	
	INSERT INTO @table (amount,pay_count,name)
	SELECT ISNULL(SUM(b1.amount),0.00),COUNT(*),'PAYMAYA'
	FROM qResto_Payment a1
	INNER JOIN qResto_Paymaya b1 ON a1.id=b1.payment_id
	WHERE  void=0 and b1.shift_id=@shift_id and date_voided is null

	INSERT INTO @table (amount,pay_count,name)
	SELECT ISNULL(SUM(b1.amount),0.00),COUNT(*),
			d1.name	
	FROM qResto_Payment a1
	INNER JOIN qResto_Credit b1 ON a1.id=b1.payment_id
	INNER JOIN qResto_ComplimentaryCode c1 ON b1.complimentary_code_id=c1.id
	INNER JOIN qResto_ComplimentaryCategory d1 ON c1.category_id=d1.id
	WHERE  void=0 and b1.shift_id=@shift_id and date_voided is null
	GROUP BY c1.category_id ,d1.name

	INSERT INTO @table (amount,pay_count,name)
	SELECT ISNULL(SUM(b1.amount),0.00),COUNT(*),'FOOD PANDA'
	FROM qResto_Payment a1
	INNER JOIN qResto_FoodPanda b1 ON a1.id=b1.payment_id
	WHERE  void=0 and b1.shift_id=@shift_id and date_voided is null

	INSERT INTO @table (amount,pay_count,name)
	SELECT ISNULL(SUM(b1.amount),0.00),COUNT(*),'GRAB FOOD'
	FROM qResto_Payment a1
	INNER JOIN qResto_GrabFood b1 ON a1.id=b1.payment_id
	WHERE  void=0 and b1.shift_id=@shift_id and date_voided is null

	INSERT INTO qResto_XReadingPayment
	SELECT @xreading_id,name,pay_count,amount
	FROM @table
	WHERE amount<>0

	SET @preturn=@xreading_id
	RETURN @preturn
END
GO


-- Add as many procedure spaces as you need below, always ending with GO.