IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoicePdf' AND [Key] = 'phoneShort')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoicePdf', N'phoneShort', N'Tlf', N'Tlf', N'Tlf', N'Tlf')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoicePdf' AND [Key] = 'mailShort')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoicePdf', N'mailShort', N'Mail', N'Mail', N'Mail', N'Mail')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoicePdf' AND [Key] = 'webShort')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoicePdf', N'webShort', N'Web', N'Web', N'Web', N'Web')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoicePdf' AND [Key] = 'swiftbic')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoicePdf', N'swiftbic', N'SWIFT/BIC', N'SWIFT/BIC', N'SWIFT/BIC', N'SWIFT/BIC')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoicePdf' AND [Key] = 'ibannok')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoicePdf', N'ibannok', N'IBAN NOK', N'IBAN NOK', N'IBAN NOK', N'IBAN NOK')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoicePdf' AND [Key] = 'ibaneur')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoicePdf', N'ibaneur', N'IBAN EUR', N'IBAN EUR', N'IBAN EUR', N'IBAN EUR')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoicePdf' AND [Key] = 'ibanusd')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoicePdf', N'ibanusd', N'IBAN USD', N'IBAN USD', N'IBAN USD', N'IBAN USD')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoicePdf' AND [Key] = 'powermecfooterpretext')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoicePdf', N'powermecfooterpretext', N'Please visit our website www.powermec.no, for our General purchasing conditions.', N'Please visit our website www.powermec.no, for our General purchasing conditions.', N'Please visit our website www.powermec.no, for our General purchasing conditions.', N'Please visit our website www.powermec.no, for our General purchasing conditions.')
END;