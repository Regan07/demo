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

UPDATE [dbo].[Translation] SET 
    [En_Value] = N'Exchangerate',
    [Po_Value] = N'Exchangerate',
    [Sw_Value] = N'Exchangerate',
    [No_Value] = N'Vekslingskurs'
WHERE [SectionKey] = 'currency' AND [Key] = 'exchangeRate';

UPDATE [dbo].[Translation] SET 
    [En_Value] = N'This button will update all product supplier''s prices where current currency is set, and if the supplier is a "Main" supplier then product''s price as well will be updated',
    [Po_Value] = N'This button will update all product supplier''s prices where current currency is set, and if the supplier is a "Main" supplier then product''s price as well will be updated',
    [Sw_Value] = N'This button will update all product supplier''s prices where current currency is set, and if the supplier is a "Main" supplier then product''s price as well will be updated',
    [No_Value] = N'This button will update all product supplier''s prices where current currency is set, and if the supplier is a "Main" supplier then product''s price as well will be updated'
WHERE [SectionKey] = 'currency' AND [Key] = 'norgesbankupdateinfo';