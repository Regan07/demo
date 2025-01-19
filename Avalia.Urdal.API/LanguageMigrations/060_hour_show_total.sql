IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'hour' AND [Key] = 'showTotalForEachDay')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'hour', N'showTotalForEachDay', N'Show total for each day', N'Show total for each day', N'Show total for each day', N'Show total for each day')
END;