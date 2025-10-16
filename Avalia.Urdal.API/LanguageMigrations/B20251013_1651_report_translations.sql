IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'reports' AND [Key] = 'invoicedOnly')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'reports', N'invoicedOnly', N'Invoiced only', N'Invoiced only', N'Invoiced only', N'Invoiced only')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'reports' AND [Key] = 'totalInvoiced')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'reports', N'totalInvoiced', N'Total invoiced', N'Sum fakturert', N'Total invoiced', N'Total invoiced')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'reports' AND [Key] = 'totalProfit')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'reports', N'totalProfit', N'Total invoiced', N'Sum fakturert', N'Total invoiced', N'Total invoiced')
END;