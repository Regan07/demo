IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'warehouse' AND [Key] = 'supplierproductnumber')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'warehouse', N'supplierproductnumber',
        N'Supp. No.',
        N'Lev.nr.',
        N'Supp. No.',
        N'Supp. No.'
    )
END
