IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'currency')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'order', N'currency',
        N'Currency',
        N'Valuta',
        N'Currency',
        N'Currency'
    )
END

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'totalExVatNok')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'order', N'totalExVatNok',
        N'Excl vat (NOK)',
        N'Eks. mva (NOK)',
        N'Excl vat (NOK)',
        N'Excl vat (NOK)'
    )
END

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'totalInclVatNok')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'order', N'totalInclVatNok',
        N'Incl vat (NOK)',
        N'Ink. mva (NOK)',
        N'Incl vat (NOK)',
        N'Incl vat (NOK)'
    )
END

