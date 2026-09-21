--QM Override update
--Execute this update all the said stored procedures

--CREATE TABLE SCRIPT
IF COL_LENGTH('dbo.qResto_User', 'override_code') IS NULL
BEGIN
    -- The column does not exist, so let's add it
    ALTER TABLE dbo.qResto_User
    ADD override_code NVARCHAR(500) NOT NULL DEFAULT '';
END
ELSE
BEGIN
	PRINT 'override_code COLUMN ALREADY EXISTS'
END
GO

CREATE OR ALTER PROCEDURE qResto_spSelectUserOverrideCodeChecker
	@override_code NVARCHAR(100) = '',
	@current_user_id INT = 0
AS
BEGIN
	SELECT TOP 1 1 FROM qResto_User
	WHERE [disable] = 0 AND override_code = @override_code
	AND id <> @current_user_id
END
GO


ALTER PROCEDURE [dbo].[qResto_spInsertUpdateUserManagement]
@preturn INT=0 OUT,
@id INT,
@firstname NVARCHAR(100),
@middlename NVARCHAR(100),
@lastname NVARCHAR(100),
@override	BIT,
@cashier	BIT,
@override_code NVARCHAR(500) = ''
AS
BEGIN
IF @id=0
BEGIN
INSERT INTO qResto_User
(
firstname,
middlename,
lastname,
override,
cashier,
override_code
)
VALUES
(
@firstname,
@middlename,
@lastname,
@override,
@cashier,
@override_code
)
SET @preturn=SCOPE_IDENTITY()
END
ELSE
BEGIN
UPDATE qResto_User SET
firstname = @firstname,
middlename = @middlename,
lastname = @lastname,
override=@override,
cashier=@cashier,
override_code = @override_code
WHERE id=@id
SET @preturn=@id
END
RETURN @preturn
END
GO

CREATE OR ALTER PROCEDURE qResto_spGetUserOverrideCode
@user_id INT
AS
BEGIN
	SELECT override_code 
	FROM qResto_User 
	WHERE id = @user_id
END
GO


ALTER PROCEDURE [dbo].[qResto_spInsertAuditTrail]
	@type			VARCHAR(100),
	@table_name		VARCHAR(100),
	@pk				VARCHAR(100),
	@field_name		VARCHAR(100),
	@old_value		VARCHAR(1000),
	@new_value		VARCHAR(1000),
	@user_id		VARCHAR(100)
AS
BEGIN
	INSERT INTO qRestoEmeraldLog_db.dbo.qResto_AuditTrail
				(type,
				 table_name,
				 pk,
				 field_name,
				 old_value,
				 new_value,
				 user_id,
				 update_date)
				 VALUES
				(@type,
				 @table_name,
				 @pk,
				 @field_name,
				 @old_value,
				 @new_value,
				 @user_id,
				 GETDATE()
				)
END
GO

ALTER PROCEDURE [dbo].[qResto_spSelectUser]
@name VARCHAR(50)
AS
BEGIN
SELECT 
id,
firstname,
middlename,
lastname,
username,
password,
lastname + ', ' + firstname + ' ' + middlename name,
override override_id,
CASE override WHEN 0 THEN 'No' ELSE 'Yes' END override,
cashier,
CASE cashier WHEN 0 THEN 'No' ELSE 'Yes' END cashier_txt
FROM qResto_User
WHERE disable=0 and (firstname LIKE '%' + @name + '%' or middlename LIKE '%' + @name + '%' or lastname LIKE '%' + @name + '%')
ORDER BY firstname
END
GO

ALTER PROCEDURE [dbo].[qResto_spInsertUpdateUser]
@preturn INT=0 OUT,
@id INT,
@firstname NVARCHAR(100),
@middlename NVARCHAR(100),
@lastname NVARCHAR(100),
@username NVARCHAR(100),
@password NVARCHAR(100),
@override	BIT,
@cashier	BIT,
@override_code NVARCHAR(500) = ''
AS
BEGIN
IF @id=0
BEGIN
INSERT INTO qResto_User
(
firstname,
middlename,
lastname,
username,
password,
override,
cashier,
disable
)
VALUES
(
@firstname,
@middlename,
@lastname,
@username,
@password,
@override,
@cashier,
0
)
SET @preturn=SCOPE_IDENTITY()
INSERT INTO qResto_UserAccess
SELECT @preturn,module_id,0
FROM qResto_Module
END
ELSE
BEGIN
UPDATE qResto_User SET
firstname = @firstname,
middlename = @middlename,
lastname = @lastname,
username = @username,
password = @password,
override=@override,
cashier=@cashier
WHERE id=@id
SET @preturn=@id
END
RETURN @preturn
END
SET ANSI_NULLS ON
GO

CREATE OR ALTER PROCEDURE qResto_spSelectOverrideCodeUser
@override_code NVARCHAR(200)
AS
BEGIN
	SELECT ISNULL(id, 0) AS id 
	FROM qResto_User 
	WHERE [disable] = 0 AND override_code = @override_code
END
GO

ALTER PROCEDURE [dbo].[qResto_spReportReprintOR]
@or_no			NVARCHAR(100)
AS
BEGIN
SELECT TOP 1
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
dbo.qResto_fnCustomerEncodedCount(a.id) Customer_Encoded_Count
FROM qResto_Payment a
LEFT JOIN qResto_Cheque b ON a.id=b.payment_id
LEFT JOIN qResto_CreditCard c ON a.id=c.payment_id
LEFT JOIN qResto_PersonalCredit d ON a.id=d.payment_id
LEFT JOIN qResto_GC e ON a.id=e.payment_id
LEFT JOIN qResto_Cash f ON a.id=f.payment_id
WHERE (or_no=@or_no
OR or_no LIKE '%-' + RIGHT('0000000000' + @or_no, 10))
ORDER BY date_transaction DESC
END
GO

ALTER PROCEDURE [dbo].[qResto_spCheckOR]
	@or_no				NVARCHAR(100),
	@preturn			INT OUT
AS
BEGIN
	SELECT @preturn=COUNT(*)
	FROM qResto_Payment
	WHERE or_no=@or_no
	OR or_no LIKE '%-' + RIGHT('0000000000' + @or_no, 10)
	RETURN @preturn
END
GO

ALTER PROCEDURE [dbo].[qResto_spCheckVoidedOR]
	@or_no				NVARCHAR(100),
	@preturn			INT OUT
AS
BEGIN
	SELECT @preturn=COUNT(*)
	FROM qResto_Payment
	WHERE (or_no=@or_no and void=1)
	OR (or_no LIKE '%-' + RIGHT('0000000000' + @or_no, 10)  and void=1)
	RETURN @preturn
END
GO


ALTER PROCEDURE [dbo].[qResto_spInsertVoidOR]
	@or_no			NVARCHAR(100),
	@user_id		INT,
	@user_name		NVARCHAR(100),
	@shift_id		INT,
	@cutoff_date	DATETIME
AS
BEGIN

	DECLARE @transaction_no			INT,
			@is_void				BIT,
			@old_transaction_no		INT,
			@new_transaction_id		INT,
			@actual_or_no			NVARCHAR(100) -- Captured full OR string
	


	SELECT TOP 1 @is_void=void,
							@old_transaction_no=transaction_id,
							@actual_or_no = or_no
	FROM qResto_Payment a
	WHERE a.or_no=@or_no OR  (or_no LIKE '%-' + RIGHT('0000000000' + @or_no, 10))
	ORDER BY transaction_id DESC

	
	IF @is_void=0
		BEGIN

	
	SELECT @new_transaction_id=dbo.qResto_fnGetNewTrasactionID()

	INSERT INTO qResto_TableTransaction (id,table_id,waiter_id,time_in,customer_count,status,transaction_count,cutoff_date,disable)
	SELECT @new_transaction_id,table_id,waiter_id,time_in,customer_count,status,transaction_count,@cutoff_date,disable
	FROM qResto_TableTransaction
	WHERE id=@old_transaction_no
	--SET @new_transaction_id=SCOPE_IDENTITY()
	
	UPDATE qResto_Payment SET date_voided=GETDATE() WHERE or_no=@actual_or_no

	INSERT INTO qResto_Payment
(id,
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
date_voided,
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
transaction_count
)	
SELECT 
id,
@new_transaction_id,
@cutoff_date,
GETDATE(),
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
1,
GETDATE(),
@user_id,
@user_name,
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
@shift_id,
total_order,
sc_total_order,
pwd_total_order,
or_less_vat,
transaction_count
FROM qResto_Payment
WHERE or_no=@actual_or_no
END
END
GO