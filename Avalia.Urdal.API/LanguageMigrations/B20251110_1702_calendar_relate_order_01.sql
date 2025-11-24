IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'resourcePlanner' AND [Key] = 'relateOrder')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'resourcePlanner', N'relateOrder', N'Relate order', N'Relate order', N'Relate order', N'Relate order')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'resourcePlanner' AND [Key] = 'pasteEvent')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'resourcePlanner', N'pasteEvent', N'Paste event', N'Paste event', N'Paste event', N'Paste event')
END;