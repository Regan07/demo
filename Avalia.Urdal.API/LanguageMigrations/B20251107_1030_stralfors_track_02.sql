IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'stralfors' AND [Key] = 'ehfSent')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'stralfors', N'ehfSent', N'Sent', N'Sent', N'Sent', N'Sent')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'stralfors' AND [Key] = 'ehfFailed')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'stralfors', N'ehfFailed', N'Failed', N'Failed', N'Failed', N'Failed')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'stralfors' AND [Key] = 'refreshHistory')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'stralfors', N'refreshHistory', N'Refresh Stralfors Status', N'Refresh Stralfors Status', N'Refresh Stralfors Status', N'Refresh Stralfors Status')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'stralfors' AND [Key] = 'refreshInvoiceStatus')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'stralfors', N'refreshInvoiceStatus', N'Refresh invoice status', N'Hent fakturastatus', N'Refresh invoice status', N'Refresh invoice status')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'stralfors' AND [Key] = 'statusCheck')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'stralfors', N'statusCheck', N'Invoice status check', N'Fakturastatus', N'Invoice status check', N'Invoice status check')
END;