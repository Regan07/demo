IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoice' AND [Key] = 'stralforsactionid')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoice', N'stralforsactionid',
        N'Stralfors Action ID',
        N'Stralfors Action ID',
        N'Stralfors Action ID',
        N'Stralfors Action ID'
    )
END
