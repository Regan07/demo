IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'calendar' AND [Key] = 'onOrderStartDate')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'calendar', N'onOrderStartDate', N'Follow order start date', N'Follow order start date', N'Follow order start date', N'Follow order start date')
END;