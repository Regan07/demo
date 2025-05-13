IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'updateprice')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'order', N'updateprice', N'Update prices', N'Oppdater priser', N'Update prices', N'Update prices')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'updatepriceconfirm')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'order', N'updatepriceconfirm', N'Update prices confirm', N'Ønsker du å oppdatere priser', N'Update prices confirm', N'Update prices confirm')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'updatepricedialog')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'order', N'updatepricedialog', N'Prices will be updated from {source}. Would you like to proceed?', N'Prisene vil bli hentet fra {source}. Vil du fortsette?', N'Prices will be updated from {source}. Would you like to proceed?', N'Prices will be updated from {source}. Would you like to proceed?')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'updatepricefromservicecontract')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'order', N'updatepricefromservicecontract', N'service contract', N'service avtale', N'service contract', N'service contract')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'updatepricefromcustomer')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'order', N'updatepricefromcustomer', N'customer', N'kundekortet', N'customer', N'customer')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'updatepricefromfacility')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'order', N'updatepricefromfacility', N'facility address', N'anleggets adresse', N'facility address', N'facility address')
END;