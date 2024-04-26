IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'customer' AND [Key] = 'addCostAccount')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'customer', N'addCostAccount', N'Add Cost account', N'Legg til Kostnadskonto')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'customer' AND [Key] = 'updateCostAccount')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'customer', N'updateCostAccount', N'Update Cost account', N'Oppdater Kostnadskonto')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'product' AND [Key] = 'costAccount')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'product', N'costAccount', N'Cost account', N'Kostnadskonto')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'worktype' AND [Key] = 'costAccountNumber')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'worktype', N'costAccountNumber', N'Cost Account no', N'Cost Account no')
END;