IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'registerinvoice')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'registerinvoice',
        N'Register invoice',
        N'Registrer faktura',
        N'Register invoice',
        N'Register invoice'
    )
END
