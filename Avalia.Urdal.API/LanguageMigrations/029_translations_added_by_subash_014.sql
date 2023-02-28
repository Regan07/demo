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