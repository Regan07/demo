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