USE qRestoPaotsinCore_db
DELETE FROM qResto_BillingStatement
DELETE FROM qResto_BillingStatementMenuOrders
DELETE FROM qResto_Cash
DELETE FROM qResto_Cheque
DELETE FROM qResto_CompanyProfile
DBCC CHECKIDENT('qResto_CompanyProfile', RESEED, 0)
DELETE FROM qResto_ComparativeSales
DELETE FROM qResto_CreditCard
DELETE FROM qResto_CustomDiscount
DBCC CHECKIDENT('qResto_CustomDiscount', RESEED, 0)
DELETE FROM qResto_Customer
DBCC CHECKIDENT('qResto_Customer', RESEED, 0)
DELETE FROM qResto_CustomerTransaction
DBCC CHECKIDENT('qResto_CustomerTransaction', RESEED, 0)
DELETE FROM qResto_Cutoff
DBCC CHECKIDENT('qResto_Cutoff', RESEED, 0)
DELETE FROM qResto_GC
DELETE FROM qResto_InventoryCutoff
DBCC CHECKIDENT('qResto_InventoryCutoff', RESEED, 0)
DELETE FROM qResto_InventoryDelivery
DBCC CHECKIDENT('qResto_InventoryDelivery', RESEED, 0)
DELETE FROM qResto_InventoryHistory
DBCC CHECKIDENT('qResto_InventoryHistory', RESEED, 0)
DELETE FROM qResto_InventoryItems
DBCC CHECKIDENT('qResto_InventoryItems', RESEED, 0)
DELETE FROM qResto_MenuCategory
DBCC CHECKIDENT('qResto_MenuCategory', RESEED, 0)
DELETE FROM qResto_MenuIngredients
DBCC CHECKIDENT('qResto_MenuIngredients', RESEED, 0)
DELETE FROM qResto_MenuItem
DBCC CHECKIDENT('qResto_MenuItem', RESEED, 0)
DELETE FROM qResto_MenuOrdering
DBCC CHECKIDENT('qResto_MenuOrdering', RESEED, 0)
DELETE FROM qResto_Payment
DELETE FROM qResto_PaymentCustomer
DELETE FROM qResto_PaymentMenuOrders
DELETE FROM qResto_PersonalCredit
DELETE FROM qResto_POSReset
DELETE FROM qResto_ReprintOR
DBCC CHECKIDENT('qResto_ReprintOR', RESEED, 0)
DELETE FROM qResto_SalesPerHour
DBCC CHECKIDENT('qResto_SalesPerHour', RESEED, 0)
DELETE FROM qResto_SalesPerHourHistory
DBCC CHECKIDENT('qResto_SalesPerHourHistory', RESEED, 0)
DELETE FROM qResto_SpecialDiscount
DBCC CHECKIDENT('qResto_SpecialDiscount', RESEED, 0)
DELETE FROM qResto_TableCategory
DBCC CHECKIDENT('qResto_TableCategory', RESEED, 0)
DELETE FROM qResto_Tables
DBCC CHECKIDENT('qResto_Tables', RESEED, 0)
DELETE FROM qResto_TableTransaction
DELETE FROM qResto_UploadingOfDiscounts
DBCC CHECKIDENT('qResto_UploadingOfDiscounts', RESEED, 0)
DELETE FROM qResto_UploadingOfHourlySales
DBCC CHECKIDENT('qResto_UploadingOfHourlySales', RESEED, 0)
DELETE FROM qResto_UploadingOfSales
DBCC CHECKIDENT('qResto_UploadingOfSales', RESEED, 0)
DELETE FROM qResto_UserAccess
DBCC CHECKIDENT('qResto_UserAccess', RESEED, 0)
DELETE FROM qResto_UserLogins
DBCC CHECKIDENT('qResto_UserLogins', RESEED, 0)
DELETE FROM qResto_VoidedOrder
DBCC CHECKIDENT('qResto_VoidedOrder', RESEED, 0)
DELETE FROM qResto_Waiters
DBCC CHECKIDENT('qResto_Waiters', RESEED, 0)
DELETE FROM qResto_XReading
DBCC CHECKIDENT('qResto_XReading', RESEED, 0)
DELETE FROM qResto_XReadingPayment
DBCC CHECKIDENT('qResto_XReadingPayment', RESEED, 0)
DELETE FROM qResto_YReading
DBCC CHECKIDENT('qResto_YReading', RESEED, 0)
DELETE FROM qResto_YReadingPayment
DBCC CHECKIDENT('qResto_YReadingPayment', RESEED, 0)
DELETE FROM qResto_ZReading
DBCC CHECKIDENT('qResto_ZReading', RESEED, 0)
DELETE FROM qResto_ZReadingPayment
DBCC CHECKIDENT('qResto_ZReadingPayment', RESEED, 0)
DELETE FROM qResto_ZReprint
DBCC CHECKIDENT('qResto_ZReprint', RESEED, 0)
DELETE FROM qResto_BIR
DBCC CHECKIDENT('qResto_BIR', RESEED, 0)