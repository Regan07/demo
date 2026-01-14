IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'offer' AND [Key] = 'showOnlyHavingOrder')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'offer', N'showOnlyHavingOrder',
        N'Show only having order',
        N'Show only having order',
        N'Show only having order',
        N'Show only having order'
    )
END
GO