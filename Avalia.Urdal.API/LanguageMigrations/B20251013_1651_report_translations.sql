IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'reports' AND [Key] = 'invoicedOnly')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'reports', N'invoicedOnly', N'Invoiced only', N'Invoiced only', N'Invoiced only', N'Invoiced only')
END;