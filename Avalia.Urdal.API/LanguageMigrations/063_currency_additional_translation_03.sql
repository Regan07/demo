IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'currency' AND [Key] = 'use')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'currency', N'use',
        N'Use',
        N'Use',
        N'Use',
        N'Use'
    )
END

GO

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'currency' AND [Key] = 'liveratenorgesbank')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'currency', N'liveratenorgesbank',
        N'Live rates from Norges Bank',
        N'Valutakurs fra Norges Bank',
        N'Live rates from Norges Bank',
        N'Live rates from Norges Bank'
    )
END

GO

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'currency' AND [Key] = 'setcurrency')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'currency', N'setcurrency',
        N'Set currency',
        N'Oppdater valutakurs',
        N'Set currency',
        N'Set currency'
    )
END

GO

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'currency' AND [Key] = 'norgesbankupdateinfo')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'currency', N'norgesbankupdateinfo',
        N'Update currency from Norges Bank',
        N'Update currency from Norges Bank',
        N'Update currency from Norges Bank',
        N'Update currency from Norges Bank'
    )
END