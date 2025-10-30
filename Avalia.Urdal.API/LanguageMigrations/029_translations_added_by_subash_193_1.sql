IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'customer' AND [Key] = 'defaultCustomerType')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'customer', N'defaultCustomerType', N'Default customer type', N'Default customer type')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'customer' AND [Key] = 'business')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'customer', N'business', N'Business', N'Business')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'customer' AND [Key] = 'private')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'customer', N'private', N'Private', N'Private')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'receipt' AND [Key] = 'dragAndDropReceipt')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'receipt', N'dragAndDropReceipt', N'Drag and drop receipt here', N'Drag and drop receipt here')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'receipt' AND [Key] = 'captureReceipt')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'receipt', N'captureReceipt', N'to upload/capture receipt!', N'to upload/capture receipt!')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'receipt' AND [Key] = 'processReceipt')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'receipt', N'processReceipt', N'Processing the receipt!', N'Processing the receipt!')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'receipt' AND [Key] = 'predicted')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'receipt', N'predicted', N'Predicted Results', N'Predicted Results')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'receipt' AND [Key] = 'addToOrder')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'receipt', N'addToOrder', N'Add to order', N'Add to order')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'expenses' AND [Key] = 'addExpense')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'expenses', N'addExpense', N'Add expenses', N'Add expenses')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'expenses' AND [Key] = 'updateExpense')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'expenses', N'updateExpense', N'Update expenses', N'Update expenses')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'expenses' AND [Key] = 'open')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'expenses', N'open', N'Open', N'Open')
END 

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'expenses' AND [Key] = 'delivered')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'expenses', N'delivered', N'Delivered', N'Delivered')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'expenses' AND [Key] = 'approved')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'expenses', N'approved', N'Approved', N'Approved')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'expenses' AND [Key] = 'declined')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'expenses', N'declined', N'Declined', N'Declined')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'expenses' AND [Key] = 'completed')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'expenses', N'completed', N'Completed', N'Completed')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoice' AND [Key] = 'supplierInvoiceNrOrExpense')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'invoice', N'supplierInvoiceNrOrExpense', N'Supplier invoice.nr/Expense', N'Supplier invoice.nr/Expense')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'receipt' AND [Key] = 'receipt')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'receipt', N'receipt', N'Receipt', N'Receipt')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'receipt' AND [Key] = 'uploadReceipt')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'receipt', N'uploadReceipt', N'Upload receipt', N'Upload receipt')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'expenses' AND [Key] = 'selectItems')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'expenses', N'selectItems', N'Select items to be added to the expenses', N'Select items to be added to the expenses')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'expenses' AND [Key] = 'selectValidation')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'expenses', N'selectValidation', N'Please select atleast one item', N'Please select atleast one item')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'layout' AND [Key] = 'expenses')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'layout', N'expenses', N'Expenses', N'Expenses')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'expenses' AND [Key] = 'expenses')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'expenses', N'paidWith', N'Paid with', N'Betalt med')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'product' AND [Key] = 'by_pckasse')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'product', N'by_pckasse', N'By PcKasse', N'By PcKasse')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'sentto')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'common', N'sentto', N'Sent to', N'Sent to')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'dashboard' AND [Key] = 'sales')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'dashboard', N'sales', N'Sales', N'Sales')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'dashboard' AND [Key] = 'sales_by_group')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'dashboard', N'sales_by_group', N'Sales by group', N'Sales by group')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'dashboard' AND [Key] = 'sales_by_product')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'dashboard', N'sales_by_product', N'Sales by product', N'Sales by product')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'settings' AND [Key] = 'category')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'settings', N'category', N'Category', N'Kategori')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'product' AND [Key] = 'syncToShopbox')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'product', N'syncToShopbox', N'Sync to Shopbox', N'Synk til Shopbox')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'product' AND [Key] = 'syncToOpencart')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'product', N'syncToOpencart', N'Sync to Opencart', N'Synk til Opencart')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'product' AND [Key] = 'drawing')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'product', N'drawing', N'Drawing', N'Drawing')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'warehouse' AND [Key] = 'syncFromShopbox')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'warehouse', N'syncFromShopbox', N'Sync from Shopbox', N'Synk fra Shopbox')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'warehouse' AND [Key] = 'syncFromOpencart')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'warehouse', N'syncFromOpencart', N'Sync from Opencart', N'Synk fra Opencart')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'customer' AND [Key] = 'wantsOfferOnMail')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'customer', N'wantsOfferOnMail', N'Wants offer/news mail', N'Ønsker nyhetsbrev')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'layout' AND [Key] = 'shopbox')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'layout', N'shopbox', N'Shopbox', N'Shopbox')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'layout' AND [Key] = 'opencart')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'layout', N'opencart', N'Opencart', N'Opencart')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'product' AND [Key] = 'nameOnRegistry')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'product', N'nameOnRegistry', N'Name on cash register', N'Produktnavn(kassa)')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'shopbox' AND [Key] = 'uid')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'shopbox', N'uid', N'UID', N'UID')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'shopbox' AND [Key] = 'totalAmount')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'shopbox', N'totalAmount', N'Totale mengden', N'Totale mengden')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'shopbox' AND [Key] = 'totalNoDiscount')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'shopbox', N'totalNoDiscount', N'Total no discount', N'Total no discount')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'product' AND [Key] = 'store')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'product', N'store', N'Store', N'Butikkken')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'customer' AND [Key] = 'paymentmethod')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'customer', N'paymentmethod', N'Payment Method', N'Payment Method')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'opencart' AND [Key] = 'shippingTotal')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'opencart', N'shippingTotal', N'Shipping total', N'Shipping total')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'shopbox' AND [Key] = 'tax')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'shopbox', N'tax', N'Tax', N'Tax')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'opencart' AND [Key] = 'excludeTax')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'opencart', N'excludeTax', N'Exclude tax', N'Exclude tax')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'opencart' AND [Key] = 'subTotal')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'opencart', N'subTotal', N'Sub Total', N'Sub Total')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'orders' AND [Key] = 'invoiced')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'orders', N'invoiced', N'Invoiced', N'Fakturert')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'orders' AND [Key] = 'notInvoiced')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'orders', N'notInvoiced', N'Not invoiced', N'Ikke fakturert')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'details')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'order', N'details', N'Details', N'Detaljer')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'shopbox' AND [Key] = 'client')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'shopbox', N'client', N'Client', N'Klient')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'shopbox' AND [Key] = 'creationTime')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'shopbox', N'creationTime', N'Creation time', N'Opprettet')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'shopbox' AND [Key] = 'sellingPrice')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'shopbox', N'sellingPrice', N'Selling price', N'Pris')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'shopbox' AND [Key] = 'customPrice')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'shopbox', N'customPrice', N'Custom price', N'Blank pris')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'shopbox' AND [Key] = 'sellingDiscount')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'shopbox', N'sellingDiscount', N'Selling price no discount', N'Pris uten rabatt')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'shopbox' AND [Key] = 'totalNoTax')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'shopbox', N'totalNoTax', N'Total no tax', N'Total no tax')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'shopbox' AND [Key] = 'vat')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'shopbox', N'vat', N'Vat', N'Vat')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'opencart' AND [Key] = 'priceExcludeTax')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'opencart', N'priceExcludeTax', N'Price exclude tax', N'Price exclude tax')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'opencart' AND [Key] = 'totalExcludeTax')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'opencart', N'totalExcludeTax', N'Total exclude tax', N'Total exclude tax')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'integrations' AND [Key] = 'shopbox')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'integrations', N'shopbox', N'Shopbox', N'Shopbox')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'integrations' AND [Key] = 'baseUrl')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'integrations', N'baseUrl', N'Base url', N'Base url')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'integrations' AND [Key] = 'accessToken')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'integrations', N'accessToken', N'Access token', N'Access token')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'integrations' AND [Key] = 'client')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'integrations', N'client', N'Client', N'Client')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'integrations' AND [Key] = 'branch')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'integrations', N'branch', N'Branch', N'Branch')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'integrations' AND [Key] = 'opencart')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'integrations', N'opencart', N'Opencart', N'Opencart')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'integrations' AND [Key] = 'apiToken')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'integrations', N'apiToken', N'API token', N'API token')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'checklist' AND [Key] = 'likeToUpdateOrderoverview')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES 
    (N'checklist', N'likeToUpdateOrderoverview', N'Would you like to update Orderoverview?', N'Would you like to update Orderoverview?')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'checklist' AND [Key] = 'updateOverview')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'checklist', N'updateOverview', N'Update orderoverview', N'Update orderoverview')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'checklist' AND [Key] = 'selectNoOfProducts')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'checklist', N'selectNoOfProducts', N'You can select upto 10 products!', N'You can select upto 10 products!')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'checklist' AND [Key] = 'useProducts')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'checklist', N'useProducts', N'Use products', N'Use products')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'checklist' AND [Key] = 'selectProducts')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'checklist', N'selectProducts', N'Select products', N'Select products')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'hse' AND [Key] = 'firstReminder')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'hse', N'firstReminder', N'First reminder', N'First remainder')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'hse' AND [Key] = 'recipients')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'hse', N'recipients', N'Receipients', N'Receipients')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'hse' AND [Key] = 'reminderTime')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'hse', N'reminderTime', N'Reminder time', N'Remainder time')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'hse' AND [Key] = 'reminderOnPast')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'hse', N'reminderOnPast', N'Reminder on the past due date', N'Remainder on the past due date')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'hse' AND [Key] = 'dueRecipients')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'hse', N'dueRecipients', N'Due recipients', N'Due recipients')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'hse' AND [Key] = 'hseWheel')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'hse', N'hseWheel', N'HSE Wheel', N'HMS Wheel')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'hse' AND [Key] = 'hseCircle')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'hse', N'hseCircle', N'HSE Circle', N'HMS Circle')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'hse' AND [Key] = 'weeksBefore')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'hse', N'weeksBefore', N'Week(s) before', N'Week(s) before')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'hse' AND [Key] = 'monthsBefore')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'hse', N'monthsBefore', N'Month(s) before', N'Month(s) before')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'hse' AND [Key] = 'dueDate')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'hse', N'dueDate', N'Due date', N'Due date')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'hse' AND [Key] = 'nextDueDate')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'hse', N'nextDueDate', N'Next due date', N'Next due date')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'rentedOut')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'equipment', N'rentedOut', N'Rented out', N'Utleid', N'Rented out')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'rentalSettings')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'equipment', N'rentalSettings', N'Rental settings', N'Utleie innstillinger', N'Rental settings')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'recurring')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'equipment', N'recurring', N'Recurring', N'Recurring', N'Recurring')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'productOnInvoice')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'equipment', N'productOnInvoice', N'Product on invoice', N'Product on invoice', N'Product on invoice')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'recurringPayment')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'equipment', N'recurringPayment', N'Recurring payment', N'Recurring payment', N'Recurring payment')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'preparation')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'equipment', N'preparation', N'Preparation', N'Preparation', N'Preparation')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'shipping')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'equipment', N'shipping', N'Shipping', N'Shipping', N'Shipping')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'pricePeriod')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'equipment', N'pricePeriod', N'Price period', N'Price period', N'Price period')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'rentOut')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'equipment', N'rentOut', N'Rent out', N'Ny leie', N'Rent out')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'isRental')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'equipment', N'isRental', N'Is rental', N'Is rental', N'Is rental')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'rental')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'equipment', N'rental', N'Rental', N'Utleie', N'Rental')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'availableTabs')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'order', N'availableTabs', N'Order tabs', N'Order tabs', N'Order tabs')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'rentalInvoicePeriod')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'equipment', N'rentalInvoicePeriod', N'Rental invoice period', N'Utleie fakturering', N'Rental invoice period')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'rentStart')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'equipment', N'rentStart', N'Rent start', N'Rent start', N'Rent start')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'rentEnd')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'equipment', N'rentEnd', N'Rent end', N'Rent end', N'Rent end')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'priceMonthly')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'equipment', N'priceMonthly', N'Price monthly', N'Price monthly', N'Price monthly')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'priceOnTime')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'equipment', N'priceOnTime', N'Price one time', N'Price one time', N'Price one time')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'paused')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'equipment', N'paused', N'Paused', N'Paused', N'Paused')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'model')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'equipment', N'model', N'Model', N'Model', N'Model')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'until')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'equipment', N'until', N'Until', N'Until', N'Until')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'areSureToPause')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'equipment', N'areSureToPause', N'Are you sure want to pause this rental?', N'Are you sure want to pause this rental?', N'Are you sure want to pause this rental?')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'areSureToResume')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'equipment', N'areSureToResume', N'Are you sure want to resume this rental?', N'Are you sure want to resume this rental?', N'Are you sure want to resume this rental?')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'equipName')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'equipment', N'equipName', N'Equip.name', N'Equip.name', N'Equip.name')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'rental' AND [Key] = 'perDay')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'rental', N'perDay', N'Per day', N'Per day', N'Per day')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'rental' AND [Key] = 'dateToday')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'rental', N'dateToday', N'Date today', N'Date today', N'Date today')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'rental' AND [Key] = 'noResultsFound')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'rental', N'noResultsFound', N'No rental found for approval!', N'No rental found for approval!', N'No rental found for approval!')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'rentalReport' AND [Key] = 'monthlyTotalPrice')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'rentalReport', N'monthlyTotalPrice', N'Monthly total price ex VAT', N'Monthly total price ex VAT', N'Monthly total price ex VAT')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'rentalReport' AND [Key] = 'oneTimeTotalPrice')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'rentalReport', N'oneTimeTotalPrice', N'One time total price ex VAT', N'One time total price ex VAT', N'One time total price ex VAT')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'integration' AND [Key] = 'voucherSeriesStartFrom')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'integration', N'voucherSeriesStartFrom', N'Voucher series start from', N'Voucher series start from', N'Voucher series start from')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'integration' AND [Key] = 'invoiceVoucherSeries')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'integration', N'invoiceVoucherSeries', N'Invoice voucher series no', N'Invoice voucher series no', N'Invoice voucher series no')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'integration' AND [Key] = 'creditVoucherSeries')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'integration', N'creditVoucherSeries', N'Creditnote voucher series no', N'Creditnote voucher series no', N'Creditnote voucher series no')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'integration' AND [Key] = 'debitAccount')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'integration', N'debitAccount', N'Debit account', N'Debit account', N'Debit account')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'integration' AND [Key] = 'creditAccount')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'integration', N'creditAccount', N'Credit account', N'Credit account', N'Credit account')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'integration' AND [Key] = 'creditVoucherType')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'integration', N'creditVoucherType', N'Creditnote voucher type', N'Creditnote voucher type', N'Creditnote voucher type')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'integration' AND [Key] = 'currencyNo')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'integration', N'currencyNo', N'Currency', N'Currency', N'Currency')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'integration' AND [Key] = 'getVoucherData')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'integration', N'getVoucherData', N'Get voucher details', N'Get voucher details', N'Get voucher details')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'admin' AND [Key] = 'hideEquipmentDetailsOnInvoice')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'admin', N'hideEquipmentDetailsOnInvoice', N'Hide equipment data on invoice', N'Hide equipment data on invoice', N'Hide equipment data on invoice')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'integration' AND [Key] = 'saleAccountVoucherTypeForCreditNote')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'integration', N'saleAccountVoucherTypeForCreditNote', N'Sales account voucher type for creditnote', N'Sales account voucher type for creditnote', N'Sales account voucher type for creditnote')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'integration' AND [Key] = 'roundingValueVoucherType')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'integration', N'roundingValueVoucherType', N'Rounding value voucher type', N'Rounding value voucher type', N'Rounding value voucher type')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'integration' AND [Key] = 'roundingValueAccountCode')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'integration', N'roundingValueAccountCode', N'Rounding value account code', N'Rounding value account code', N'Rounding value account code')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'integration' AND [Key] = 'totalSumLine')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'integration', N'totalSumLine', N'Total sum line', N'Total sum line', N'Total sum line')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'integration' AND [Key] = 'sumExVatLine')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'integration', N'sumExVatLine', N'Sum ex vat line', N'Sum ex vat line', N'Sum ex vat line')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'integration' AND [Key] = 'taxLine')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'integration', N'taxLine', N'Tax line', N'Tax line', N'Tax line')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'integration' AND [Key] = 'roundingLine')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'integration', N'roundingLine', N'Rounding line', N'Rounding line', N'Rounding line')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipmentRental' AND [Key] = 'pricePerDay')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'equipmentRental', N'pricePerDay', N'Price per day', N'Pris per dag', N'Price per day')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipmentRental' AND [Key] = 'startFee')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'equipmentRental', N'startFee', N'Start fee', N'Oppstart', N'Start fee')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'production' AND [Key] = 'hasProductionModule')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'production', N'hasProductionModule', N'Activate production module', N'Activate production module', N'Activate production module')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'production' AND [Key] = 'moduleByType')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'production', N'moduleByType', N'Production module type', N'Production module type', N'Production module type')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'production' AND [Key] = 'order')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'production', N'order', N'Production order', N'Production order', N'Production order')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'production' AND [Key] = 'hasAkontoCalculation')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'production', N'hasAkontoCalculation', N'Calculate Akonto calculation', N'Calculate Akonto calculation', N'Calculate Akonto calculation')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'production' AND [Key] = 'simplifiedCustomerForm')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'production', N'simplifiedCustomerForm', N'Simplified customer form', N'Forenklet privatkunde visning', N'Simplified customer form')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'production' AND [Key] = 'shortName')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'production', N'shortName', N'Short name', N'Short name', N'Short name')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'production' AND [Key] = 'calendar')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'production', N'calendar', N'Calendar', N'Kalender', N'Calendar')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'production' AND [Key] = 'meetingType')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'production', N'meetingType', N'Meeting type', N'Møtetype', N'Meeting type')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'production' AND [Key] = 'meetingStatus')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'production', N'meetingStatus', N'Meeting status', N'Møtestatus', N'Meeting status')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'production' AND [Key] = 'productionText')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'production', N'productionText', N'Production', N'Utstyr', N'Production')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'rental' AND [Key] = 'availOnly')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value]) VALUES (N'rental', N'availOnly', N'Available only', N'Available only', N'Available only')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'rental' AND [Key] = 'daily')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'rental', N'daily', N'Daily', N'Daily', N'Daily', N'Daily')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'rental' AND [Key] = 'monthly')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'rental', N'monthly', N'Monthly', N'Monthly', N'Monthly', N'Monthly')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'rental' AND [Key] = 'skipHolidays')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'rental', N'skipHolidays', N'Skip holidays', N'Skip holidays', N'Skip holidays', N'Skip holidays')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'rental' AND [Key] = 'rentalPeriod')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'rental', N'rentalPeriod', N'Rental period', N'Rental period', N'Rental period', N'Rental period')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'dashboardWidget' AND [Key] = 'totalOfferThisMonth')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'dashboardWidget', N'totalOfferThisMonth', N'Total offers this month', N'Total offers this month', N'Total offers this month', N'Total offers this month')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'dashboardWidget' AND [Key] = 'totalOfferThisYear')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'dashboardWidget', N'totalOfferThisYear', N'Total offers this year', N'Total offers this year', N'Total offers this year', N'Total offers this year')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'offerList' AND [Key] = 'createdFrom')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'offerList', N'createdFrom', N'Created from', N'Created from', N'Created from', N'Created from')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'offerList' AND [Key] = 'createdTill')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'offerList', N'createdTill', N'Created till', N'Created till', N'Created till', N'Created till')
END

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'rental' AND [Key] = 'recreateApproval')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'rental', N'recreateApproval', N'The update will trigger the recreation of the approval.', N'The update will trigger the recreation of the approval.', N'The update will trigger the recreation of the approval.', N'The update will trigger the recreation of the approval.')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'rental' AND [Key] = 'rentalPrice')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'rental', N'rentalPrice', N'Rental price', N'Rental price', N'Rental price', N'Rental price')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'rental' AND [Key] = 'sureToProceed')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'rental', N'sureToProceed', N'Are you sure want to proceed?', N'Are you sure want to proceed?', N'Are you sure want to proceed?', N'Are you sure want to proceed?')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'iframeDashabord')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'iframeDashabord', N'Iframe dashboard', N'Iframe dashboard', N'Iframe dashboard', N'Iframe dashboard')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'layout' AND [Key] = 'home')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'layout', N'home', N'Home', N'Home', N'Home', N'Home')
END;

-- LEAD TRANSLATIONS
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'lead' AND [Key] = 'updateStatus')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'lead', N'updateStatus', N'Update status', N'Update status', N'Update status', N'Update status')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'lead' AND [Key] = 'updateResponsible')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'lead', N'updateResponsible', N'Update responsible', N'Update responsible', N'Update responsible', N'Update responsible')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'lead' AND [Key] = 'duplicatesFound')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'lead', N'duplicatesFound', N'Duplicates found from the Import file!', N'Duplicates found from the Import file!', N'Duplicates found from the Import file!', N'Duplicates found from the Import file!')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'lead' AND [Key] = 'duplicatesFoundFromSystem')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'lead', N'duplicatesFoundFromSystem', N'Duplicates found from the System!', N'Duplicates found from the System!', N'Duplicates found from the System!', N'Duplicates found from the System!')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'lead' AND [Key] = 'addAppointment')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'lead', N'addAppointment', N'Add appointment', N'Add appointment', N'Add appointment', N'Add appointment')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'lead' AND [Key] = 'addNotes')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'lead', N'addNotes', N'Add notes', N'Add notes', N'Add notes', N'Add notes')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'lead' AND [Key] = 'sendMail')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'lead', N'sendMail', N'Send mail', N'Send mail', N'Send mail', N'Send mail')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'lead' AND [Key] = 'upcomingActivity')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'lead', N'upcomingActivity', N'Upcoming activity', N'Upcoming activity', N'Upcoming activity', N'Upcoming activity')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'lead' AND [Key] = 'nextVisitOn')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'lead', N'nextVisitOn', N'Next visit on', N'Next visit on', N'Next visit on', N'Next visit on')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'lead' AND [Key] = 'smsSentTo')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'lead', N'smsSentTo', N'SMS sent to', N'SMS sent to', N'SMS sent to', N'SMS sent to')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'lead' AND [Key] = 'mailSentTo')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'lead', N'mailSentTo', N'Mail sent to', N'Mail sent to', N'Mail sent to', N'Mail sent to')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'lead' AND [Key] = 'convertToCustomer')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'lead', N'convertToCustomer', N'Convert to customer', N'Convert to customer', N'Convert to customer', N'Convert to customer')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'lead' AND [Key] = 'createOffer')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'lead', N'createOffer', N'Create offer', N'Create offer', N'Create offer', N'Create offer')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'lead' AND [Key] = 'sureToConvertToCustomer')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'lead', N'sureToConvertToCustomer', N'Are you sure you want to convert to this lead customer?', N'Are you sure you want to convert to this lead customer?', N'Are you sure you want to convert to this lead customer?', N'Are you sure you want to convert to this lead customer?')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'lead' AND [Key] = 'addLead')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'lead', N'addLead', N'Add lead', N'Add lead', N'Add lead', N'Add lead')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'lead' AND [Key] = 'noOfEmp')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'lead', N'noOfEmp', N'No.of Emp', N'No.of Emp', N'No.of Emp', N'No.of Emp')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'lead' AND [Key] = 'companyFrom')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'lead', N'companyFrom', N'Company from', N'Company from', N'Company from', N'Company from')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'lead' AND [Key] = 'industryCode')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'lead', N'industryCode', N'Industry code', N'Industry code', N'Industry code', N'Industry code')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'lead' AND [Key] = 'intervalVisit')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'lead', N'intervalVisit', N'Interval visit', N'Interval visit', N'Interval visit', N'Interval visit')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'lead' AND [Key] = 'industryText')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'lead', N'industryText', N'Industry text', N'Industry text', N'Industry text', N'Industry text')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'leadHistory' AND [Key] = 'dateOn')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'leadHistory', N'dateOn', N'Date on', N'Date on', N'Date on', N'Date on')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'leadHistory' AND [Key] = 'by')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'leadHistory', N'by', N'By', N'By', N'By', N'By')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'leadHistory' AND [Key] = 'oldStatus')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'leadHistory', N'oldStatus', N'Old status', N'Old status', N'Old status', N'Old status')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'leadHistory' AND [Key] = 'newStatus')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'leadHistory', N'newStatus', N'New status', N'New status', N'New status', N'New status')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'leadHistory' AND [Key] = 'content')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'leadHistory', N'content', N'Content', N'Content', N'Content', N'Content')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'lead' AND [Key] = 'notes')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'lead', N'notes', N'Notes', N'Notes', N'Notes', N'Notes')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'dashboard' AND [Key] = 'defaultDashboard')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'dashboard', N'defaultDashboard', N'Select default dashboard', N'Select default dashboard', N'Select default dashboard', N'Select default dashboard')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'lead' AND [Key] = 'noActivities')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'lead', N'noActivities', N'No activities on this date!', N'No activities on this date!', N'No activities on this date!', N'No activities on this date!')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'lead' AND [Key] = 'selectLead')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'lead', N'selectLead', N'Select lead', N'Select lead', N'Select lead', N'Select lead')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'lead' AND [Key] = 'selectCustomer')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'lead', N'selectCustomer', N'Select customer', N'Select customer', N'Select customer', N'Select customer')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'lead' AND [Key] = 'leadOutCome')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'lead', N'leadOutCome', N'Lead outcome', N'Lead outcome', N'Lead outcome', N'Lead outcome')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'lead' AND [Key] = 'leadOutComeComments')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'lead', N'leadOutComeComments', N'Lead outcome comments', N'Lead outcome comments', N'Lead outcome comments', N'Lead outcome comments')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'lead' AND [Key] = 'sendMail')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'lead', N'sendMail', N'Send mail', N'Send mail', N'Send mail', N'Send mail')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'iframeDashboard' AND [Key] = 'addIframeDashboard')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'iframeDashboard', N'addIframeDashboard', N'Add iframe dashboard', N'Add iframe dashboard', N'Add iframe dashboard', N'Add iframe dashboard')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'iframeDashboard' AND [Key] = 'updateIframeDashboard')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'iframeDashboard', N'updateIframeDashboard', N'Update iframe dashboard', N'Update iframe dashboard', N'Update iframe dashboard', N'Update iframe dashboard')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'mailTemplate' AND [Key] = 'addMailTemplate')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'mailTemplate', N'addMailTemplate', N'Add mail template', N'Add mail template', N'Add mail template', N'Add mail template')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'mailTemplate' AND [Key] = 'updateMailTemplate')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'mailTemplate', N'updateMailTemplate', N'Update mail template', N'Update mail template', N'Update mail template', N'Update mail template')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'leadoutcome' AND [Key] = 'addLeadOutcome')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'leadoutcome', N'addLeadOutcome', N'Add lead outcome', N'Add lead outcome', N'Add lead outcome', N'Add lead outcome')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'leadoutcome' AND [Key] = 'updateLeadOutcome')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'leadoutcome', N'updateLeadOutcome', N'Update lead outcome', N'Update lead outcome', N'Update lead outcome', N'Update lead outcome')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'leadStatus' AND [Key] = 'add')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'leadStatus', N'add', N'Add lead status', N'Add lead status', N'Add lead status', N'Add lead status')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'leadStatus' AND [Key] = 'update')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'leadStatus', N'update', N'Update lead status', N'Update lead status', N'Update lead status', N'Update lead status')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'resourcePlanner' AND [Key] = 'createAppointmentForOrder')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'resourcePlanner', N'createAppointmentForOrder', N'Create new appointment for order', N'Create new appointment for order', N'Create new appointment for order', N'Create new appointment for order')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'resourcePlanner' AND [Key] = 'createAppointmentForCustomer')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'resourcePlanner', N'createAppointmentForCustomer', N'Create new appointment for customer', N'Create new appointment for customer', N'Create new appointment for customer', N'Create new appointment for customer')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'resourcePlanner' AND [Key] = 'createAppointmentForLead')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'resourcePlanner', N'createAppointmentForLead', N'Create new appointment for lead', N'Create new appointment for lead', N'Create new appointment for lead', N'Create new appointment for lead')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'resourcePlanner' AND [Key] = 'createNewOrder')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'resourcePlanner', N'createNewOrder', N'Create new order', N'Create new order', N'Create new order', N'Create new order')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'addOrder')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'addOrder', N'Add order', N'Add order', N'Add order', N'Add order')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'addOffer')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'addOffer', N'Add offer', N'Add offer', N'Add offer', N'Add offer')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'addCustomer')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'addCustomer', N'Add customer', N'Add customer', N'Add customer', N'Add customer')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'addLead')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'addLead', N'Add lead', N'Add lead', N'Add lead', N'Add lead')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'appointment' AND [Key] = 'appointmentFor')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'appointment', N'appointmentFor', N'Appointment for', N'Appointment for', N'Appointment for', N'Appointment for')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'appointment' AND [Key] = 'addAsAttendee')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'appointment', N'addAsAttendee', N'Add as attendee', N'Add as attendee', N'Add as attendee', N'Add as attendee')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'appointment' AND [Key] = 'attendeesOrResponsible')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'appointment', N'attendeesOrResponsible', N'Attendees/Responsible', N'Attendees/Responsible', N'Attendees/Responsible', N'Attendees/Responsible')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'appointment' AND [Key] = 'notifyAboutChanges')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'appointment', N'notifyAboutChanges', N'Notify about reminder & changes', N'Notify about reminder & changes', N'Notify about reminder & changes', N'Notify about reminder & changes')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'appointment' AND [Key] = 'bySMS')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'appointment', N'bySMS', N'By SMS', N'By SMS', N'By SMS', N'By SMS')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'appointment' AND [Key] = 'byEmail')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'appointment', N'byEmail', N'By Email', N'By Email', N'By Email', N'By Email')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'appointment' AND [Key] = 'addForOthers')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'appointment', N'addForOthers', N'Add appointment(s) for others', N'Add appointment(s) for others', N'Add appointment(s) for others', N'Add appointment(s) for others')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'appointment' AND [Key] = 'forOrder')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'appointment', N'forOrder', N'For order', N'For order', N'For order', N'For order')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'appointment' AND [Key] = 'forCustomer')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'appointment', N'forCustomer', N'For customer', N'For customer', N'For customer', N'For customer')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'appointment' AND [Key] = 'forLead')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'appointment', N'forLead', N'For lead', N'For lead', N'For lead', N'For lead')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'appointment' AND [Key] = 'willCalculateNextVisit')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'appointment', N'willCalculateNextVisit', N'Calculate next visit', N'Calculate next visit', N'Calculate next visit', N'Calculate next visit')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'lead' AND [Key] = 'nextVisitFrom')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'lead', N'nextVisitFrom', N'Next visit from', N'Next visit from', N'Next visit from', N'Next visit from')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'lead' AND [Key] = 'nextVisitTill')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'lead', N'nextVisitTill', N'Next visit till', N'Next visit till', N'Next visit till', N'Next visit till')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'dashboardWidget' AND [Key] = 'manageCharts')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'dashboardWidget', N'manageCharts', N'Manage charts', N'Manage charts', N'Manage charts', N'Manage charts')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'costVsEarning' AND [Key] = 'monthly')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'costVsEarning', N'monthly', N'Monthly', N'Monthly', N'Monthly', N'Monthly')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'costVsEarning' AND [Key] = 'quaterly')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'costVsEarning', N'quaterly', N'Quaterly', N'Quaterly', N'Quaterly', N'Quaterly')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoice' AND [Key] = 'likeToSendEHF')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoice', N'likeToSendEHF', N'Would you like to resend EHF?', N'Vil du sende faktura (som EHF) på nytt?', N'Would you like to resend EHF?', N'Would you like to resend EHF?')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoice' AND [Key] = 'saveAndUseFaktura')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoice', N'saveAndUseFaktura', N'Save and use eFaktura', N'Save and use eFaktura', N'Save and use eFaktura', N'Save and use eFaktura')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoiceOptions' AND [Key] = 'enableEInvoice')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoiceOptions', N'enableEInvoice', N'Enable E-invoice', N'Enable E-invoice', N'Enable E-invoice', N'Enable E-invoice')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'orderPanels')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'orderPanels', N'Order page panels', N'Order page panels', N'Order page panels', N'Order page panels')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoice' AND [Key] = 'deresbestnummer')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoice', N'deresbestnummer', N'Deres best.nummer', N'Deres best.nummer', N'Deres best.nummer', N'Deres best.nummer')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'settings' AND [Key] = 'internalEquipmentCategory')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'settings', N'internalEquipmentCategory', N'Internal equipment category', N'Internal equipment category', N'Internal equipment category', N'Internal equipment category')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'settings' AND [Key] = 'internalEquipmentFabricate')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'settings', N'internalEquipmentFabricate', N'Internal equipment fabricate', N'Internal equipment fabricate', N'Internal equipment fabricate', N'Internal equipment fabricate')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'settings' AND [Key] = 'internalEquipmentModel')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'settings', N'internalEquipmentModel', N'Internal equipment model', N'Internal equipment model', N'Internal equipment model', N'Internal equipment model')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'settings' AND [Key] = 'updateInternalEquipmentType')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'settings', N'updateInternalEquipmentType', N'Update internal equipment type', N'Update internal equipment type', N'Update internal equipment type', N'Update internal equipment type')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'settings' AND [Key] = 'addInternalEquipmentType')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'settings', N'addInternalEquipmentType', N'Add internal equipment type', N'Add internal equipment type', N'Add internal equipment type', N'Add internal equipment type')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'internalEquipmentName')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'equipment', N'internalEquipmentName', N'Internal equipment name', N'Internal equipment name', N'Internal equipment name', N'Internal equipment name')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'internalEquipmentType')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'equipment', N'internalEquipmentType', N'Internal equipment type', N'Internal equipment type', N'Internal equipment type', N'Internal equipment type')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'internalEquipmentFabricate')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'equipment', N'internalEquipmentFabricate', N'Internal equipment fabricate', N'Internal equipment fabricate', N'Internal equipment fabricate', N'Internal equipment fabricate')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'internalEquipmentModel')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'equipment', N'internalEquipmentModel', N'Internal equipment model', N'Internal equipment model', N'Internal equipment model', N'Internal equipment model')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'settings' AND [Key] = 'certificateCategory')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'settings', N'certificateCategory', N'Certificate category', N'Certificate category', N'Certificate category', N'Certificate category')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'settings' AND [Key] = 'certificateNumber')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'settings', N'certificateNumber', N'Certificate number', N'Certificate number', N'Certificate number', N'Certificate number')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'sharepointSettings' AND [Key] = 'customerFolderProp')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'sharepointSettings', N'customerFolderProp', N'Create customer folder by', N'Create customer folder by', N'Create customer folder by', N'Create customer folder by')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'sharepointSettings' AND [Key] = 'customerFolderPropName')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'sharepointSettings', N'customerFolderPropName', N'Name', N'Name', N'Name', N'Name')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'sharepointSettings' AND [Key] = 'customerFolderPropNumberName')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'sharepointSettings', N'customerFolderPropNumberName', N'Number & name', N'Number & name', N'Number & name', N'Number & name')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'backgroundProcess' AND [Key] = 'importProgress')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'backgroundProcess', N'importProgress', N'Import in progress...', N'Importerer varer ...', N'Import in progress...', N'Import in progress...')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'backgroundProcess' AND [Key] = 'imported')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'backgroundProcess', N'imported', N'Products has been imported', N'Varer er blitt importert.', N'Products has been imported', N'Products has been imported')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'project' AND [Key] = 'willCreateOrder')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'project', N'willCreateOrder', N'Create order', N'Create order', N'Create order', N'Create order')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'updateProjectStatus')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'updateProjectStatus', N'Update project status', N'Update project status', N'Update project status', N'Update project status')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'addProjectStatus')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'addProjectStatus', N'Add project status', N'Add project status', N'Add project status', N'Add project status')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'orderStatus' AND [Key] = 'isOrderInvoicedOnce')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'orderStatus', N'isOrderInvoicedOnce', N'Is order invoiced once?', N'Is order invoiced once?', N'Is order invoiced once?', N'Is order invoiced once?')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'orderStatus' AND [Key] = 'usersRequired')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'orderStatus', N'usersRequired', N'Responsible/Participants are required for this order status', N'Responsible/Participants are required for this order status', N'Responsible/Participants are required for this order status', N'Responsible/Participants are required for this order status')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'orderStatus' AND [Key] = 'usersRequiredSetting')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'orderStatus', N'usersRequiredSetting', N'Are Responsible/Participants required', N'Are Responsible/Participants required', N'Are Responsible/Participants required', N'Are Responsible/Participants required')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'appointment' AND [Key] = 'hours')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'appointment', N'hours', N'hours', N'hours', N'hours', N'hours')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'appointment' AND [Key] = 'days')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'appointment', N'days', N'days', N'days', N'days', N'days')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'rentedOutOrder')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'equipment', N'rentedOutOrder', N'Order rented', N'Order rented', N'Order rented', N'Order rented')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'orderLinesToInvoice')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'order', N'orderLinesToInvoice', N'Ufakturert', N'Order rented', N'Uninvoiced', N'Uninvoiced')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'project' AND [Key] = 'isGenerateNumber')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'project', N'isGenerateNumber', N'Is generate projectnumber?', N'Is generate projectnumber?', N'Is generate projectnumber?', N'Is generate projectnumber?')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'appointment' AND [Key] = 'forEmployee')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'appointment', N'forEmployee', N'For employee', N'For employee', N'For employee', N'For employee')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'drainAndFill' AND [Key] = 'stockAdjustedDone')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'drainAndFill', N'stockAdjustedDone', N'Stock has been adjusted and the invoice is created', N'Stock has been adjusted and the invoice is created', N'Stock has been adjusted and the invoice is created', N'Stock has been adjusted and the invoice is created')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'internalEquipment' AND [Key] = 'approvalHistory')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'internalEquipment', N'approvalHistory', N'Approval history', N'Approval history', N'Approval history', N'Approval history')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'customer' AND [Key] = 'importOnlyNew')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'customer', N'importOnlyNew', N'Dont overwrite the existing and import only new', N'Dont overwrite the existing and import only new', N'Dont overwrite the existing and import only new', N'Dont overwrite the existing and import only new')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'trackingAccuracy')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'equipment', N'trackingAccuracy', N'Accuracy', N'Accuracy', N'Accuracy', N'Accuracy')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'trackingNearbyEmployees')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'equipment', N'trackingNearbyEmployees', N'Nearby employees', N'Nearby employees', N'Nearby employees', N'Nearby employees')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'completeOrderStatus')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'order', N'completeOrderStatus', N'Complete order when responsible completes', N'Complete order when responsible completes', N'Complete order when responsible completes', N'Complete order when responsible completes')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'product' AND [Key] = 'initialStock')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'product', N'initialStock', N'Initial stock', N'Initial stock', N'Initial stock', N'Initial stock')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'customer' AND [Key] = 'myCustomers')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'customer', N'myCustomers', N'My customers', N'My customers', N'My customers', N'My customers')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'contactName')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'order', N'contactName', N'Contact', N'Kontakt', N'Kontakt', N'Kontakt')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'appointment' AND [Key] = 'repeatEvery')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'appointment', N'repeatEvery', N'Repeat every', N'Repeat every', N'Repeat every', N'Repeat every')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'appointment' AND [Key] = 'daily')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'appointment', N'daily', N'Day', N'Day', N'Day', N'Day')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'appointment' AND [Key] = 'weekly')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'appointment', N'weekly', N'Week', N'Week', N'Week', N'Week')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'appointment' AND [Key] = 'monthly')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'appointment', N'monthly', N'Month', N'Month', N'Month', N'Month')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'appointment' AND [Key] = 'isRecurrent')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'appointment', N'isRecurrent', N'Is recurrent', N'Is recurrent', N'Is recurrent', N'Is recurrent')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'appointment' AND [Key] = 'isPrivate')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'appointment', N'isPrivate', N'Is private', N'Is private', N'Is private', N'Is private')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'appointment' AND [Key] = 'busy')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'appointment', N'busy', N'Busy', N'Busy', N'Busy', N'Busy')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'rental' AND [Key] = 'addSameRental')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'rental', N'addSameRental', N'This equipment is already added to this order. Do you want to continue?', N'Utstyr er allerede relatert til ordre. Vil du legge det til igjen?', N'This equipment is already added to this order. Do you want to continue?', N'This equipment is already added to this order. Do you want to continue?')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'setAllAsCompleted')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'setAllAsCompleted', N'Set all series as completed', N'Set all series as completed', N'Set all series as completed', N'Set all series as completed')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'warehouse' AND [Key] = 'activateInitialStock')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'warehouse', N'activateInitialStock', N'Activate initial stock popup', N'Activate initial stock popup', N'Activate initial stock popup', N'Activate initial stock popup')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'orderOverview' AND [Key] = 'zone')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'orderOverview', N'zone', N'Zone', N'Zone', N'Zone', N'Zone')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'orderOverview' AND [Key] = 'freeTextProduct')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'orderOverview', N'freeTextProduct', N'Hit tab/enter to add free text product!', N'Hit tab/enter to add free text product!', N'Hit tab/enter to add free text product!', N'Hit tab/enter to add free text product!')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ccsheetItem' AND [Key] = 'noTooHigh')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ccsheetItem', N'noTooHigh', N'Number is too high!', N'Number is too high!', N'Number is too high!', N'Number is too high!')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'product' AND [Key] = 'batch')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'product', N'batch', N'Batch', N'Batch', N'Batch', N'Batch')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'rental' AND [Key] = 'editRentalLine')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'rental', N'editRentalLine', N'Edit rental line', N'Edit rental line', N'Edit rental line', N'Edit rental line')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'systemConfig' AND [Key] = 'supplierSyncFromExternal')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'systemConfig', N'supplierSyncFromExternal', N'Sync suppliers from external', N'Sync suppliers from external', N'Sync suppliers from external', N'Sync suppliers from external')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ccsheet' AND [Key] = 'alreadyCounted')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ccsheet', N'alreadyCounted', N'Already counted', N'Telt i denne lokasjon', N'Already counted', N'Already counted')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'productionOrder' AND [Key] = 'hideProductionOrderTabs')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'productionOrder', N'hideProductionOrderTabs', N'Hide production order tabs', N'Hide production order tabs', N'Hide production order tabs', N'Hide production order tabs')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'production' AND [Key] = 'startAll')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'production', N'startAll', N'Start all', N'Start alle', N'Start all', N'Start all')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'production' AND [Key] = 'completeAll')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'production', N'completeAll', N'Complete all', N'Fullfør alle', N'Complete all', N'Complete all')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'warehouse' AND [Key] = 'searchLocation')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'warehouse', N'searchLocation', N'Search by location', N'Search by location', N'Search by location', N'Search by location')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'rentalPercentage')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'equipment', N'rentalPercentage', N'Rental %', N'Utleie %', N'Rental %', N'Rental %')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'rentalAvg')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'equipment', N'rentalAvg', N'Rental avg %', N'Utleie gjennomsnitt %', N'Rental avg %', N'Rental avg %')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'rentedOut')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'equipment', N'rentedOut', N'Rented out %', N'Utleid utstyr %', N'Rented out %', N'Rented out %')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'pricesInfo' AND [Key] = 'pricesAndFinance')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'pricesInfo', N'pricesAndFinance', N'Prices', N'Priser', N'Prices', N'Prices')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'pricesInfo' AND [Key] = 'fixesPrices')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'pricesInfo', N'fixesPrices', N'Fixed prices', N'Fastpris', N'Fixed prices', N'Fixed prices')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'pricesInfo' AND [Key] = 'obsoleteHours')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'pricesInfo', N'obsoleteHours', N'OBSOLETE! Hours discounts and earnings', N'AVVIKLES! Timer rabatter og avanse', N'OBSOLETE! Hours discounts and earnings', N'OBSOLETE! Hours discounts and earnings')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'pricesInfo' AND [Key] = 'obsoleteProducts')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'pricesInfo', N'obsoleteProducts', N'OBSOLETE! Product earnings', N'AVVIKLES!: Produkt fortjeneste', N'OBSOLETE! Product earnings', N'OBSOLETE! Product earnings')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'pricesInfo' AND [Key] = 'discountAndMargin')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'pricesInfo', N'discountAndMargin', N'Product discounts and margins', N'Product discounts and margins', N'Product discounts and margins', N'Product discounts and margins')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'pricesInfo' AND [Key] = 'fixedHoursRate')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'pricesInfo', N'fixedHoursRate', N'Fixed hour rates', N'Faste timesatser', N'Fixed hour rates', N'Fixed hour rates')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'pricesInfo' AND [Key] = 'fixedProductsRate')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'pricesInfo', N'fixedProductsRate', N'Fixed product prices', N'Faste produktpriser', N'Fixed product prices', N'Fixed product prices')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'settings' AND [Key] = 'productMarginAndDiscount')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'settings', N'productMarginAndDiscount',
    N'Product margin and discount',
    N'Product margin and discount',
    N'Product margin and discount',
    N'Product margin and discount'
)
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'settings' AND [Key] = 'marginDiscountMatrixNote')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'settings', N'marginDiscountMatrixNote',
    N'These settings will only apply to customers where «Use global settings» is activated. It is activated by default for new customers. Margin is calculated from the cost and Discount is calculated from sales price. Leave blank for no discount or margin applied. Set to any other value to activate the calculation.',
    N'Disse innstillingene vil kun gjelde for kunder hvor "Bruk globale innstillinger" er aktivert. Dette er aktivert som standard for nye kunder. Avanse legges til kostprisen og rabatt trekkes fra salgsprisen. La feltet stå tomt for hvis rabatt eller avanse ikke skal brukes.',
    N'These settings will only apply to customers where «Use global settings» is activated. It is activated by default for new customers. Margin is calculated from the cost and Discount is calculated from sales price. Leave blank for no discount or margin applied. Set to any other value to activate the calculation.',
    N'These settings will only apply to customers where «Use global settings» is activated. It is activated by default for new customers. Margin is calculated from the cost and Discount is calculated from sales price. Leave blank for no discount or margin applied. Set to any other value to activate the calculation.'
)
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'products' AND [Key] = 'margin')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'products', N'margin',
    N'Margin',
    N'Margin',
    N'Margin',
    N'Margin'
)
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'pricesInfo' AND [Key] = 'useGlobalSettings')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'pricesInfo', N'useGlobalSettings', N'Use global settings', N'Use global settings', N'Use global settings', N'Use global settings')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'pricesInfo' AND [Key] = 'setCostEnabled')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'pricesInfo', N'setCostEnabled', N'It is a cost price customer. Cannot set margins or discounts.', N'Dette er en kostpris kunde. Rabatter og marginer er deaktivert. Vennligst endre kundetype for å aktivere dette', N'It is a cost price customer. Cannot set margins or discounts.', N'It is a cost price customer. Cannot set margins or discounts.')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'pricesInfo' AND [Key] = 'hoursAndEarning')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'pricesInfo', N'hoursAndEarning', N'Hours discounts and earnings', N'Timer rabatter og avanse', N'Hours discounts and earnings', N'Hours discounts and earnings')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'pricesInfo' AND [Key] = 'obsoleteHourEarning')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'pricesInfo', N'obsoleteHourEarning', N'OBSOLETE! Hours earnings', N'AVVIKLES! Timer avanse', N'OBSOLETE! Hours earnings', N'OBSOLETE! Hours earnings')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'reports' AND [Key] = 'selectStandard')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'reports', N'selectStandard', N'Select standard', N'Select standard', N'Select standard', N'Select standard')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'stock' AND [Key] = 'locationChange')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'stock', N'locationChange',
    N'There are open sales orders for this product for the current location. Select the action',
    N'Det finnes salgsordre med reserverte produkter mot eksisterende lokasjon. Hva vil du gjøre?',
    N'There are open sales orders for this product for the current location. Select the action',
    N'There are open sales orders for this product for the current location. Select the action')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'stock' AND [Key] = 'moveAllReserved')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'stock', N'moveAllReserved',
    N'Move all reserved qty to new location',
    N'Endre lokasjon for alle reserverte produkter',
    N'Move all reserved qty to new location',
    N'Move all reserved qty to new location')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'stock' AND [Key] = 'leaveReserved')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'stock', N'leaveReserved',
    N'Leave reservation at the same location',
    N'Lokasjon for reserverte skal ikke endres',
    N'Leave reservation at the same location',
    N'Leave reservation at the same location')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'imageUpload')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'equipment', N'imageUpload',
    N'Upload equipment image',
    N'Upload equipment image',
    N'Upload equipment image',
    N'Upload equipment image')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'project' AND [Key] = 'projectName')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'project', N'projectName',
    N'Project name',
    N'Project name',
    N'Project name',
    N'Project name')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'inspectionModule' AND [Key] = 'inspections')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'inspectionModule', N'inspections',
    N'Inspections',
    N'Inspeksjoner',
    N'Inspections',
    N'Inspections')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'pricesInfo' AND [Key] = 'hoursDiscounts')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'pricesInfo', N'hoursDiscounts', N'Hours discounts', N'Timer rabatter', N'Hours discounts', N'Hours discounts')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'iframeDashboard' AND [Key] = 'displayIn')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'iframeDashboard', N'displayIn', N'Display in', N'Display in', N'Display in', N'Display in')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'iframeDashboard' AND [Key] = 'global')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'iframeDashboard', N'global', N'Global', N'Global', N'Global', N'Global')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'customer' AND [Key] = 'financialData')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'customer', N'financialData', N'Financial data', N'Økonomi', N'Financial data', N'Financial data')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'production' AND [Key] = 'batchNumberFormat')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'production', N'batchNumberFormat', N'Batch number format', N'Batch number format', N'Batch number format', N'Batch number format')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'refrigerant' AND [Key] = 'LDS')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'refrigerant', N'LDS', N'LDS', N'LDS', N'LDS', N'LDS')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'refrigerant' AND [Key] = 'HLS')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'refrigerant', N'HLS', N'HLS', N'HLS', N'HLS', N'HLS')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'employee' AND [Key] = 'hasAccessTo')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'employee', N'hasAccessTo', N'Have access to', N'Har tilgang til', N'Have access to', N'Have access to')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'report' AND [Key] = 'selectDepartment')
    BEGIN
        INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'report', N'selectDepartment', N'Select department', N'Select department', N'Select department', N'Select department')
    END
ELSE 
    BEGIN
        UPDATE [dbo].[Translation] Set [No_Value] = 'Velg avdeling' where [SectionKey] = 'report' AND [Key] = 'selectDepartment'
    END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'orderOverview' AND [Key] = 'fixedPriceOffer')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'orderOverview', N'fixedPriceOffer', N'Fixed price offer', N'Fixed price offer', N'Fixed price offer', N'Fixed price offer')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'offerReport' AND [Key] = 'priceIncVat')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'offerReport', N'priceIncVat', N'Price inc vat', N'Price inc vat', N'Price inc vat', N'Price inc vat')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'offerReport' AND [Key] = 'sumIncVat')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'offerReport', N'sumIncVat', N'Sum inc vat', N'Sum inc vat', N'Sum inc vat', N'Sum inc vat')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'offerReport' AND [Key] = 'offerTemplateShowIncVat')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'offerReport', N'offerTemplateShowIncVat', N'Offer template showing inc VAT', N'Offer template showing inc VAT', N'Offer template showing inc VAT', N'Offer template showing inc VAT')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'checklistForm' AND [Key] = 'commentsOnYes')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'checklistForm', N'commentsOnYes', N'Comments on yes', N'Comments on yes', N'Comments on yes', N'Comments on yes')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'checklistForm' AND [Key] = 'commentsOnNo')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'checklistForm', N'commentsOnNo', N'Comments on no', N'Comments on no', N'Comments on no', N'Comments on no')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'checklistForm' AND [Key] = 'documentNo')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'checklistForm', N'documentNo', N'Document no', N'Dokument nr.', N'Document no', N'Document no')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'checklistForm' AND [Key] = 'version')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'checklistForm', N'version', N'Version', N'Versjon', N'Version', N'Version')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'checklistForm' AND [Key] = 'enableVersion')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'checklistForm', N'enableVersion', N'Enable version', N'Enable version', N'Enable version', N'Enable version')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'checklistForm' AND [Key] = 'certificateNumber')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'checklistForm', N'certificateNumber', N'Certificate number', N'Certificate number', N'Certificate number', N'Certificate number')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'checklistForm' AND [Key] = 'yesLabel')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'checklistForm', N'yesLabel', N'Yes translation', N'Yes translation', N'Yes translation', N'Yes translation')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'checklistForm' AND [Key] = 'noLabel')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'checklistForm', N'noLabel', N'No translation', N'No translation', N'No translation', N'No translation')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoiceReport' AND [Key] = 'orderInformation')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoiceReport', N'orderInformation', N'Order information', N'Order information', N'Order information', N'Order information')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoiceReport' AND [Key] = 'orderName')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoiceReport', N'orderName', N'Order name', N'Order name', N'Order name', N'Order name')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'stocks' AND [Key] = 'backOrder')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'stocks', N'backOrder', N'Backorder', N'Backorder', N'Backorder', N'Backorder')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'backOrder' AND [Key] = 'saleOrder')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'backOrder', N'saleOrder', N'Sale Order', N'Sale Order', N'Sale Order', N'Sale Order')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'backOrder' AND [Key] = 'soldQty')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'backOrder', N'soldQty', N'Sold qty', N'Sold qty', N'Sold qty', N'Sold qty')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'backOrder' AND [Key] = 'createBackOrder')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'backOrder', N'createBackOrder', N'Create back order', N'Create back order', N'Create back order', N'Create back order')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'backOrder' AND [Key] = 'warehouseReport')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'backOrder', N'warehouseReport', N'Warehouse report', N'Warehouse report', N'Warehouse report', N'Warehouse report')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'orderOverview' AND [Key] = 'packProducts')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'orderOverview', N'packProducts', N'Pack products', N'Pack products', N'Pack products', N'Pack products')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'orderOverview' AND [Key] = 'reversePacking')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'orderOverview', N'reversePacking', N'Reverse packing', N'Reverse packing', N'Reverse packing', N'Reverse packing')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'orderOverview' AND [Key] = 'sureToPutBackStock')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'orderOverview', N'sureToPutBackStock', N'Are you sure you want to put product back to stock?', N'Are you sure you want to put product back to stock?', N'Are you sure you want to put product back to stock?', N'Are you sure you want to put product back to stock?')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'orderOverview' AND [Key] = 'packingReversed')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'orderOverview', N'packingReversed', N'Packing reversed!', N'Packing reversed!', N'Packing reversed!', N'Packing reversed!')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'orderOverview' AND [Key] = 'productsCount')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'orderOverview', N'productsCount', N'Products count', N'Products count', N'Products count', N'Products count')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'missingWarehouseLocAndBatchOnMaterials')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'order', N'missingWarehouseLocAndBatchOnMaterials', N'Orderline(s) found with {fields} not set!', N'Orderline(s) found with {fields} not set!', N'Orderline(s) found with {fields} not set!', N'Orderline(s) found with {fields} not set!')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'orderMaterials' AND [Key] = 'materialsWithoutBatchExists')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'orderMaterials', N'materialsWithoutBatchExists', N'Orderline(s) found without warehouse/location/batch selected!', N'Orderline(s) found without warehouse/location/batch selected!', N'Orderline(s) found without warehouse/location/batch selected!', N'Orderline(s) found without warehouse/location/batch selected!')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'unlock')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'unlock', N'Unlock', N'Unlock', N'Unlock', N'Unlock')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'unableToDeleteOrder')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'order', N'unableToDeleteOrder', N'Cannot delete the order. It contains products and/or hours, please remove them first', N'Kan ikke slette ordre. Produkter/timer må fjernes fra ordre.', N'Cannot delete the order. It contains products and/or hours, please remove them first', N'Cannot delete the order. It contains products and/or hours, please remove them first')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'fgas' AND [Key] = 'reportHeader')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'fgas', N'reportHeader', N'Anleggsoversikt i henhold til F-gass forodning EU 517/2014', N'Anleggsoversikt i henhold til F-gass forodning EU 517/2014', N'Anleggsoversikt i henhold til F-gass forodning EU 517/2014', N'Anleggsoversikt i henhold til F-gass forodning EU 517/2014')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'fgas' AND [Key] = 'anlegg')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'fgas', N'anlegg', N'Anleggseier', N'Anleggseier', N'Anleggseier', N'Anleggseier')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'fgas' AND [Key] = 'oppstillingssted')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'fgas', N'oppstillingssted', N'Oppstillingssted', N'Oppstillingssted', N'Oppstillingssted', N'Oppstillingssted')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'fgas' AND [Key] = 'adresse')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'fgas', N'adresse', N'Adresse', N'Adresse', N'Adresse', N'Adresse')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'fgas' AND [Key] = 'utfyllende')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'fgas', N'utfyllende', N'Utfyllende opplysninger', N'Utfyllende opplysninger', N'Utfyllende opplysninger', N'Utfyllende opplysninger')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'fgas' AND [Key] = 'anleggsnummer')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'fgas', N'anleggsnummer', N'Anleggsnummer', N'Anleggsnummer', N'Anleggsnummer', N'Anleggsnummer')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'fgas' AND [Key] = 'funksjon')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'fgas', N'funksjon', N'Funksjon', N'Funksjon', N'Funksjon', N'Funksjon')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'fgas' AND [Key] = 'anleggsoversikt')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'fgas', N'anleggsoversikt', N'Anleggsoversikt', N'Anleggsoversikt', N'Anleggsoversikt', N'Anleggsoversikt')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'fgas' AND [Key] = 'kuldemedium')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'fgas', N'kuldemedium', N'Kuldemedium', N'Kuldemedium', N'Kuldemedium', N'Kuldemedium')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'fgas' AND [Key] = 'mengdekg')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'fgas', N'mengdekg', N'Mengde (kg)', N'Mengde (kg)', N'Mengde (kg)', N'Mengde (kg)')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'fgas' AND [Key] = 'tCO2eq')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'fgas', N'tCO2eq', N'tCO2eq', N'tCO2eq', N'tCO2eq', N'tCO2eq')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'fgas' AND [Key] = 'lds')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'fgas', N'lds', N'Lekkasjedeteksjonssystem', N'Lekkasjedeteksjonssystem', N'Lekkasjedeteksjonssystem', N'Lekkasjedeteksjonssystem')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'fgas' AND [Key] = 'hls')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'fgas', N'hls', N'HLS', N'HLS', N'HLS', N'HLS')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'hermeticallySealed')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'equipment', N'hermeticallySealed', N'Hermetically sealed', N'Hermetisk lukket', N'Hermetically sealed', N'Hermetically sealed')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'facilityOverview')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'equipment', N'facilityOverview', N'Facility overview', N'Anleggsoversikt', N'Facility overview', N'Facility overview')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'production' AND [Key] = 'startNumber')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'production', N'startNumber', N'Start number', N'Start number', N'Start number', N'Start number')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'production' AND [Key] = 'copyBatch')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'production', N'copyBatch', N'Copy batch', N'Copy batch', N'Copy batch', N'Copy batch')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'userExpertise' AND [Key] = 'protocolFgas')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'userExpertise', N'protocolFgas', N'Used in F-Gass protocol', N'Brukes i F-Gass protokoll', N'Used in F-Gass protocol', N'Used in F-Gass protocol')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'protocol' AND [Key] = 'circle')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'protocol', N'circle', N'Circle', N'Krets', N'Circle', N'Circle')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'product' AND [Key] = 'forSaleUnit')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'product', N'forSaleUnit', N'If unchecked the product will not appear in offers/orders. It will not be for sale.', N'Fjern avkr. for å sperre produktet for salg.', N'If unchecked the product will not appear in offers/orders. It will not be for sale.', N'If unchecked the product will not appear in offers/orders. It will not be for sale.')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'mailSend' AND [Key] = 'sending')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'mailSend', N'sending', N'Sending...', N'Sending...', N'Sending...', N'Sending...')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'overview' AND [Key] = 'errorDetails')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'overview', N'errorDetails', N'Error', N'Error', N'Error', N'Error')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'overview' AND [Key] = 'lineNo')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'overview', N'lineNo', N'Line no', N'Line no', N'Line no', N'Line no')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'overview' AND [Key] = 'packedQty')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'overview', N'packedQty', N'Packed qty', N'Packed qty', N'Packed qty', N'Packed qty')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'overview' AND [Key] = 'packedQtyWarning')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'overview', N'packedQtyWarning', N'Products that are partially picked will be split in muliple rows.', N'Products that are partially picked will be split in muliple rows.', N'Products that are partially picked will be split in muliple rows.', N'Products that are partially picked will be split in muliple rows.')
END
ELSE 
    UPDATE [dbo].[Translation] set 
    [En_Value] = 'Partially picked orderlines will be split. Only picked rows can be invoiced. Would you like to continue?',
    [No_Value] = 'Delvis plukkede ordrelinjer vil bli splittet og kun plukkede linjene vil bli fakturert. Vil du fortsette?',
    [Po_Value] = 'Partially picked orderlines will be split. Only picked rows can be invoiced. Would you like to continue?',
    [Sw_Value] = 'Partially picked orderlines will be split. Only picked rows can be invoiced. Would you like to continue?'
    WHERE [SectionKey] = 'overview' AND [Key] = 'packedQtyWarning';

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'overview' AND [Key] = 'packageContentNotPacked')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'overview', N'packageContentNotPacked', N'Package contents must be packed fully before invoicing.', N'Package contents must be packed fully before invoicing.', N'Package contents must be packed fully before invoicing.', N'Package contents must be packed fully before invoicing.')
END
ELSE
    UPDATE [dbo].[Translation] set 
    [En_Value] = 'Partially picked orderlines under contents found!, pack it fully to proceed!',
    [No_Value] = 'Partially picked orderlines under contents found!, pack it fully to proceed!',
    [Po_Value] = 'Partially picked orderlines under contents found!, pack it fully to proceed!',
    [Sw_Value] = 'Partially picked orderlines under contents found!, pack it fully to proceed!'
    WHERE [SectionKey] = 'overview' AND [Key] = 'packageContentNotPacked';

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'overview' AND [Key] = 'productReturn')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'overview', N'productReturn', N'Product returns', N'Vare retur', N'Product returns', N'Product returns')
END
ELSE
    UPDATE [dbo].[Translation] set 
    [En_Value] = 'Product return',
    [No_Value] = 'Vare retur',
    [Po_Value] = 'Product return',
    [Sw_Value] = 'Product return'
    WHERE [SectionKey] = 'overview' AND [Key] = 'productReturn';


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'overview' AND [Key] = 'productPackOrReturn')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'overview', N'productPackOrReturn', N'Product packing/return', N'Vare pakking/retur', N'Product packing/return', N'Product packing/return')
END

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'overview' AND [Key] = 'returnQty')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'overview', N'returnQty', N'Return qty', N'Returneres', N'Return qty', N'Return qty')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'packOrReturnQtyExceedsQtyIssue')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'order', N'packOrReturnQtyExceedsQtyIssue', N'Some orderlines pack/return qty exceeds qty', N'Some orderlines pack/return qty exceeds qty', N'Some orderlines pack/return qty exceeds qty', N'Some orderlines pack/return qty exceeds qty')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoicePdf' AND [Key] = 'originalInvoiceNo')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoicePdf', N'originalInvoiceNo', N'Original invoice', N'Kreditnota for faktura', N'Original invoice', N'Original invoice')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'inspection' AND [Key] = 'selectActionToComplete')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'inspection', N'selectActionToComplete', N'Please choose an action to complete the inspection process.', N'Please choose an action to complete the inspection process.', N'Please choose an action to complete the inspection process.', N'Please choose an action to complete the inspection process.')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'warehouseSettings' AND [Key] = 'enableAutoPick')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'warehouseSettings', N'enableAutoPick', N'Enable autopick', N'Enable autopick', N'Enable autopick', N'Enable autopick')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'pickOrder')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'order', N'pickOrder', N'Pick order', N'Velg ordre', N'Pick order', N'Pick order')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'toPick')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'order', N'toPick', N'To pick', N'Skal hentes', N'To pick', N'To pick')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'picked')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'order', N'picked', N'Picked', N'Hentet', N'Picked', N'Picked')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'notValidBatch')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'order', N'notValidBatch', N'Batchnumber is not valid!', N'Batchnummer er ugyldig!', N'Batchnumber is not valid!', N'Batchnumber is not valid!')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'orderOverview' AND [Key] = 'packAll')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'orderOverview', N'packAll', N'Pack all', N'Pack all', N'Pack all', N'Pack all')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'orderOverview' AND [Key] = 'returnAll')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'orderOverview', N'returnAll', N'Return all', N'Return all', N'Return all', N'Return all')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'admin' AND [Key] = 'printOnlyPackageForPacking')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'admin', N'printOnlyPackageForPacking', N'Show only package for packing report', N'Show only package for packing report', N'Show only package for packing report', N'Show only package for packing report')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'admin' AND [Key] = 'enableCommercialInvoice')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'admin', N'enableCommercialInvoice', N'Enable commercial invoice', N'Enable commercial invoice', N'Enable commercial invoice', N'Enable commercial invoice')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'overview' AND [Key] = 'commercialInvoice')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'overview', N'commercialInvoice', N'Commercial Invoice', N'Commercial Inv.', N'Commercial Invoice', N'Commercial Invoice')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'product' AND [Key] = 'by_gross_margin')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'product', N'by_gross_margin', N'By gross margin', N'By gross margin', N'By gross margin', N'By gross margin')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'product' AND [Key] = 'printWithSalePrice')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'product', N'printWithSalePrice', N'With sales price', N'Med salgspris', N'With sales price', N'With sales price')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'orderOverview' AND [Key] = 'excludeFromPackage')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'orderOverview', N'excludeFromPackage', N'Exclude from Package', N'Exclude from Package', N'Exclude from Package', N'Exclude from Package')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'checklist' AND [Key] = 'configComments')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'checklist', N'configComments', N'Comments configuration', N'Comments configuration', N'Comments configuration', N'Comments configuration')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'checklist' AND [Key] = 'checkpoints')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'checklist', N'checkpoints', N'Checkpoints', N'Checkpoints', N'Checkpoints', N'Checkpoints')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'checklist' AND [Key] = 'noCheckpointsFound')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'checklist', N'noCheckpointsFound', N'No checkpoints found', N'No checkpoints found', N'No checkpoints found', N'No checkpoints found')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'admin' AND [Key] = 'stopPriceCalculationForPackage')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'admin', N'stopPriceCalculationForPackage', N'Stop price calculation for open structure when overwritten', N'Stop price calculation for open structure when overwritten', N'Stop price calculation for open structure when overwritten', N'Stop price calculation for open structure when overwritten')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'productUnit' AND [Key] = 'addAtleastOneUnit')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'productUnit', N'addAtleastOneUnit', N'Add atleast one unit and one supplier/sale unit', N'Legg til minst én enhet og én leverandør/sale enhet', N'Add atleast one unit and one supplier/sale unit', N'Add atleast one unit and one supplier/sale unit')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'orderOverview' AND [Key] = 'copyRowComments')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'orderOverview', N'copyRowComments', N'Do you want to copy product comments to the supplier order?', N'Vil du kopiere produkt kommentarer til leverandørordre?', N'Do you want to copy product comments to the supplier order?', N'Do you want to copy product comments to the supplier order?')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'product' AND [Key] = 'shopifyDescription')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'product', N'shopifyDescription', N'Shopify description', N'Shopify description', N'Shopify description', N'Shopify description')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'checklist' AND [Key] = 'skipPrint')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'checklist', N'skipPrint', N'Skip print', N'Skjul print', N'Skip print', N'Skip print')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'product' AND [Key] = 'activeInShopify')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'product', N'activeInShopify', N'Active in shopify', N'Active in shopify', N'Active in shopify', N'Active in shopify')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'shopifySync' AND [Key] = 'syncingHasStarted')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'shopifySync', N'syncingHasStarted', N'Syncing has been started to add catalogs.', N'Syncing has been started to add catalogs.', N'Syncing has been started to add catalogs.', N'Syncing has been started to add catalogs.')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'settings' AND [Key] = 'syncToShopify')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'settings', N'syncToShopify', N'Sync to shopify', N'Sync to shopify', N'Sync to shopify', N'Sync to shopify')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'orderOverview' AND [Key] = 'downloadAllProducts')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'orderOverview', N'downloadAllProducts', N'Download slip for all products', N'Download slip for all products', N'Download slip for all products', N'Download slip for all products')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'admin' AND [Key] = 'showdownloadalloptiononpackinglist')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'admin', N'showdownloadalloptiononpackinglist', N'Enable option to download all products on packing slip', N'Enable option to download all products on packing slip', N'Enable option to download all products on packing slip', N'Enable option to download all products on packing slip')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'contact' AND [Key] = 'emailDuplicateInfo')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'contact', N'emailDuplicateInfo', N'This email is already linked to another company {companyName} on Shopify.', N'This email is already linked to another company {companyName} on Shopify.', N'This email is already linked to another company {companyName} on Shopify.', N'This email is already linked to another company {companyName} on Shopify.')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'contact' AND [Key] = 'transferContact')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'contact', N'transferContact', N'Would you like to reassign this contact to the current company instead?', N'Would you like to reassign this contact to the current company instead?.', N'Would you like to reassign this contact to the current company instead?', N'Would you like to reassign this contact to the current company instead?')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'contact' AND [Key] = 'transferContactAdditionalInfo')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'contact', N'transferContactAdditionalInfo', N'This will remove the existing association from the previous company in Shopify and link it to this one.', N'This will remove the existing association from the previous company in Shopify and link it to this one.', N'This will remove the existing association from the previous company in Shopify and link it to this one.', N'This will remove the existing association from the previous company in Shopify and link it to this one.')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'contact' AND [Key] = 'transfer')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'contact', N'transfer', N'Transfer', N'Transfer', N'Transfer', N'Transfer')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'contact' AND [Key] = 'shopifyCompany')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'contact', N'shopifyCompany', N'Shopify company', N'Shopify company', N'Shopify company', N'Shopify company')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'orderNotes')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'order', N'orderNotes', N'Order notes', N'Order notes', N'Order notes', N'Order notes')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'customerNotes')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'order', N'customerNotes', N'Customer notes', N'Customer notes', N'Customer notes', N'Customer notes')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'reports' AND [Key] = 'costPerUnit')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'reports', N'costPerUnit', N'Cost per unit', N'Cost per unit', N'Cost per unit', N'Cost per unit')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'admin' AND [Key] = 'showProductNumberByDefault')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'admin', N'showProductNumberByDefault', N'Show product number on packing slip by default', N'Vis produktnummer på pakkseddel som standard', N'Show product number on packing slip by default', N'Show product number on packing slip by default')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'admin' AND [Key] = 'certificateLogo')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'admin', N'certificateLogo', N'Certificate logo', N'Certificate logo', N'Certificate logo', N'Certificate logo')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'checklist' AND [Key] = 'certificate')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'checklist', N'certificate', N'Certificate', N'Certificate', N'Certificate', N'Certificate')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'product' AND [Key] = 'negativeStockNotAllowed')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'product', N'negativeStockNotAllowed', N'Negative stock is not allowed', N'Ikke tillat negativ beholdning', N'Negative stock is not allowed', N'Negative stock is not allowed')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'product' AND [Key] = 'negativeStockNotAllowedTooltip')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'product', N'negativeStockNotAllowedTooltip', N'The positive stock will be required when picking the stock.', N'Kan plukkes kun ved positiv beholdning.', N'The positive stock will be required when picking the stock.', N'The positive stock will be required when picking the stock.')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'product' AND [Key] = 'negativeStockProductFound')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'product', N'negativeStockProductFound', N'Negative stock not allowed for below products', N'Negative stock not allowed for below products', N'Negative stock not allowed for below products', N'Negative stock not allowed for below products')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'overview' AND [Key] = 'packingProcessed')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'overview', N'packingProcessed', N'All other items have been processed, except for the ones mentioned above.', N'All other items have been processed, except for the ones mentioned above.', N'All other items have been processed, except for the ones mentioned above.', N'All other items have been processed, except for the ones mentioned above.')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ccsheet' AND [Key] = 'defaultLocation')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ccsheet', N'defaultLocation', N'The product has different default location: {locationName}', N'Standard location er {locationName}', N'The product has different default location: {locationName}', N'The product has different default location: {locationName}')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'ccsheet' AND [Key] = 'availableInMultipleLocations')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'ccsheet', N'availableInMultipleLocations', N'Product has stock in multiple locations', N'Produktet finnes i flere lokasjoner', N'Product has stock in multiple locations', N'Product has stock in multiple locations')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'shopify' AND [Key] = 'defaultProductVariant')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'shopify', N'defaultProductVariant', N'Default variant name', N'Default variant name', N'Default variant name', N'Default variant name')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'admin' AND [Key] = 'includeTasksPerformedInEHF')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'admin', N'includeTasksPerformedInEHF', N'Include Tasks performed in EHF', N'Include Tasks performed in EHF', N'Include Tasks performed in EHF', N'Include Tasks performed in EHF')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'folderName' AND [Key] = 'order')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'folderName', N'order', N'Order folder', N'Ordre folder', N'Order folder', N'Order folder')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'folderName' AND [Key] = 'customer')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'folderName', N'customer', N'Customer folder', N'Kunder folder', N'Customer folder', N'Customer folder')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'folderName' AND [Key] = 'equipment')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'folderName', N'equipment', N'Equipment folder', N'Anlegg folder', N'Equipment folder', N'Equipment folder')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'folderName' AND [Key] = 'offer')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'folderName', N'offer', N'Offer folder', N'Tilbud folder', N'Offer folder', N'Offer folder')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'folderName' AND [Key] = 'project')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'folderName', N'project', N'Project folder', N'Prosjekter folder', N'Project folder', N'Project folder')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'folderName' AND [Key] = 'employee')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'folderName', N'employee', N'Employee folder', N'Ansattmappe folder', N'Employee folder', N'Employee folder')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'folderName' AND [Key] = 'building')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'folderName', N'building', N'Facilityaddress folder', N'Anleggsadresser folder', N'Facilityaddress folder', N'Facilityaddress folder')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'folderName' AND [Key] = 'events')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'folderName', N'events', N'Events folder', N'Events folder', N'Events folder', N'Events folder')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'folderName' AND [Key] = 'chemicalList')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'folderName', N'chemicalList', N'Chemical List folder', N'Chemical List folder', N'Chemical List folder', N'Chemical List folder')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'folderName' AND [Key] = 'expertise')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'folderName', N'expertise', N'Expertise folder', N'Expertise folder', N'Expertise folder', N'Expertise folder')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'folderName' AND [Key] = 'hse')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'folderName', N'hse', N'HSE folder', N'HSE folder', N'HSE folder', N'HSE folder')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'folderName' AND [Key] = 'tasks')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'folderName', N'tasks', N'Tasks folder', N'Tasks folder', N'Tasks folder', N'Tasks folder')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'folderName' AND [Key] = 'product')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'folderName', N'product', N'Product folder', N'Produkter folder', N'Product folder', N'Product folder')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'folderName' AND [Key] = 'internalEquipment')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'folderName', N'internalEquipment', N'Internal equipment folder', N'Internt utstyr folder', N'Internal equipment folder', N'Internal equipment folder')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'folderName' AND [Key] = 'productionOrder')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'folderName', N'productionOrder', N'Production order folder', N'ProductionOrdre folder', N'Production order folder', N'Production order folder')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'folderName' AND [Key] = 'inspection')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'folderName', N'inspection', N'Inspection folder', N'Inspection folder', N'Inspection folder', N'Inspection folder')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'folderName' AND [Key] = 'lead')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'folderName', N'lead', N'Lead folder', N'Lead folder', N'Lead folder', N'Lead folder')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'folderName' AND [Key] = 'expenses')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'folderName', N'expenses', N'Expenses folder', N'Expenses folder', N'Expenses folder', N'Expenses folder')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'folderName' AND [Key] = 'serviceContract')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'folderName', N'serviceContract', N'ServiceContract folder', N'Servicekontrakt folder', N'ServiceContract folder', N'ServiceContract folder')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'folderName' AND [Key] = 'configFolderName')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'folderName', N'configFolderName', N'Config DMS folder names', N'Config DMS folder names', N'Config DMS folder names', N'Config DMS folder names')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'folderName' AND [Key] = 'checklists')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'folderName', N'checklists', N'Checklists folder', N'Checklists folder', N'Checklists folder', N'Checklists folder')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'clickSend' AND [Key] = 'ownNumberInfo')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'clickSend', N'ownNumberInfo', N'Config your own number at ClickSend', N'Config your own number at ClickSend', N'Config your own number at ClickSend', N'Config your own number at ClickSend')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'clickSend' AND [Key] = 'displayName')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'clickSend', N'displayName', N'Display name', N'Display name', N'Display name', N'Display name')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'clickSend' AND [Key] = 'displayNamePlaceholder')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'clickSend', N'displayNamePlaceholder', N'Enter display name for SMS sender', N'Enter display name for SMS sender', N'Enter display name for SMS sender', N'Enter display name for SMS sender')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'clickSend' AND [Key] = 'requestOtp')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'clickSend', N'requestOtp', N'Request OTP', N'Request OTP', N'Request OTP', N'Request OTP')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'clickSend' AND [Key] = 'otpSent')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'clickSend', N'otpSent', N'OTP sent to your phone.', N'OTP sent to your phone.', N'OTP sent to your phone.', N'OTP sent to your phone.')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'verify')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'verify', N'Verify', N'Verify', N'Verify', N'Verify')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'clickSend' AND [Key] = 'somethingWrongWhileRequestingOTP')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'clickSend', N'somethingWrongWhileRequestingOTP', N'Something went wrong while sending the OTP!', N'Something went wrong while sending the OTP!', N'Something went wrong while sending the OTP!', N'Something went wrong while sending the OTP!')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'clickSend' AND [Key] = 'verifiedSuccess')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'clickSend', N'verifiedSuccess', N'Verification completed successfully. All subsequent messages will be sent to your registered mobile number.', N'Verification completed successfully. All subsequent messages will be sent to your registered mobile number.', N'Verification completed successfully. All subsequent messages will be sent to your registered mobile number.', N'Verification completed successfully. All subsequent messages will be sent to your registered mobile number.')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'clickSend' AND [Key] = 'somethingWrongWhenVerification')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'clickSend', N'somethingWrongWhenVerification', N'Something went wrong while sending the OTP!', N'Something went wrong while sending the OTP!', N'Something went wrong while sending the OTP!', N'Something went wrong while sending the OTP!')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'clickSend' AND [Key] = 'resendOtp')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'clickSend', N'resendOtp', N'Resend OTP', N'Resend OTP', N'Resend OTP', N'Resend OTP')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'clickSend' AND [Key] = 'approachingExpiryIn')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'clickSend', N'approachingExpiryIn', N'Own number verification expires in {days} days. Re-verify to keep sending from your number.', N'Own number verification expires in {days} days. Re-verify to keep sending from your number.', N'Own number verification expires in {days} days. Re-verify to keep sending from your number.', N'Own number verification expires in {days} days. Re-verify to keep sending from your number.')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'clickSend' AND [Key] = 'configuredSuccess')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'clickSend', N'configuredSuccess', N'Your number is set at ClickSend. Messages will be sent from it.', N'Your number is set at ClickSend. Messages will be sent from it.', N'Your number is set at ClickSend. Messages will be sent from it.', N'Your number is set at ClickSend. Messages will be sent from it.')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'clickSend' AND [Key] = 'verificationExpired')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'clickSend', N'verificationExpired', N'Verification expired. Re-verify to use your own number for sending.', N'Verification expired. Re-verify to use your own number for sending.', N'Verification expired. Re-verify to use your own number for sending.', N'Verification expired. Re-verify to use your own number for sending.')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'sms' AND [Key] = 'senderDefault')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'sms', N'senderDefault', N'Default sender', N'Default sender', N'Default sender', N'Default sender')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'sms' AND [Key] = 'senderOwn')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'sms', N'senderOwn', N'Send from own number', N'Send from own number', N'Send from own number', N'Send from own number')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'confirmationAboutCustomerOrInvoiceToPrice')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'order', N'confirmationAboutCustomerOrInvoiceToPrice', N'Invoiceto was changed, would like to update the settings Earning/Discount and CustomerSaleType based on newly selected customer?', N'Invoiceto was changed, would like to update the settings Earning/Discount and CustomerSaleType based on newly selected customer?', N'Invoiceto was changed, would like to update the settings Earning/Discount and CustomerSaleType based on newly selected customer?', N'Invoiceto was changed, would like to update the settings Earning/Discount and CustomerSaleType based on newly selected customer?')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'confirmationForInvoiceToPrice')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'order', N'confirmationForInvoiceToPrice', N'Invoice to customer is changed. Would you like to update prices for this order from <b>{invoice_to_name}</b>', N'Faktura til er endret. Vil du hente prisstruktur fra <b>{invoice_to_name}</b>', N'Invoice to customer is changed. Would you like to update prices for this order from <b>{invoice_to_name}</b>', N'Invoice to customer is changed. Would you like to update prices for this order from <b>{invoice_to_name}</b>')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'confirmationForCustomerToPrice')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'order', N'confirmationForCustomerToPrice', N'Invoice to customer is removed. Would you like to update prices for this order from <b>{order_customer_name}</b>', N'Invoice to customer is removed. Would you like to update prices for this order from <b>{order_customer_name}</b>', N'Invoice to customer is removed. Would you like to update prices for this order from <b>{order_customer_name}</b>', N'Invoice to customer is removed. Would you like to update prices for this order from <b>{order_customer_name}</b>')
END;
