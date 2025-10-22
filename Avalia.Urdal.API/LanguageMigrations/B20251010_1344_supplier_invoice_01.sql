IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'supplierinvoice' AND [Key] = 'waitingForClarification')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'supplierinvoice', N'waitingForClarification', N'Waiting for clarification', N'Waiting for clarification', N'Waiting for clarification', N'Waiting for clarification')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'supplierinvoice' AND [Key] = 'registerInvoice')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'supplierinvoice', N'registerInvoice', N'Register invoice', N'Registrer faktura', N'Register invoice', N'Register invoice')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'supplierinvoice' AND [Key] = 'registered')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'supplierinvoice', N'registered', N'Registered', N'Registrert', N'Registered', N'Registered')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'supplierinvoice' AND [Key] = 'deleted')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'supplierinvoice', N'deleted', N'Deleted', N'Slettet', N'Deleted', N'Deleted')
END;