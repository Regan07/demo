IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'updatepricesourcetext')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'order', N'updatepricesourcetext',
        N'Select where you want to update the prices from',
        N'Velg hvor prisene skal oppdateres fra',
        N'Select where you want to update the prices from',
        N'Select where you want to update the prices from'
    )
END
