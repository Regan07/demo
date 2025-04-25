IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoicePdf' AND [Key] = 'mvaEur')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoicePdf', N'mvaEur', N'VAT in EUR', N'MVA EUR', N'VAT in EUR', N'VAT in EUR')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoicePdf' AND [Key] = 'mvaTotalNok')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoicePdf', N'mvaTotalNok', N'Value in NOK', N'Value in NOK', N'Value in NOK', N'Value in NOK')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoicePdf' AND [Key] = 'mvaTotalSek')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoicePdf', N'mvaTotalSek', N'Value in SEK', N'Value in SEK', N'Value in SEK', N'Value in SEK')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoicePdf' AND [Key] = 'mvaTotalEur')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoicePdf', N'mvaTotalEur', N'Value in EUR', N'Value in EUR', N'Value in EUR', N'Value in EUR')
END;