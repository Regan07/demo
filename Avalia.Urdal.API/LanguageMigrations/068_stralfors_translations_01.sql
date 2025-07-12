IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoice' AND [Key] = 'stralforsactionid')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoice', N'stralforsactionid',
        N'Stralfors Action ID',
        N'Stralfors Action ID',
        N'Stralfors Action ID',
        N'Stralfors Action ID'
    )
END

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoice' AND [Key] = 'stralforsprint')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'invoice', N'stralforsprint',
        N'Invoice by post',
        N'Brevfaktura',
        N'Invoice by post',
        N'Invoice by post'
    )
END
