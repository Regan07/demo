-- Language migration for SkipWeekends dropdown options
-- Adding translations for the new dropdown values

-- Translation for "None" option
IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'skipWeekends' AND [Key] = 'none')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'skipWeekends', N'none', N'None', N'None', N'None', N'None')
END;

-- Translation for "Weekends" option
IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'skipWeekends' AND [Key] = 'weekends')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'skipWeekends', N'weekends', N'Weekends', N'Weekends', N'Weekends', N'Weekends')
END;

-- Translation for "Saturday" option
IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'skipWeekends' AND [Key] = 'saturday')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'skipWeekends', N'saturday', N'Saturday', N'Saturday', N'Saturday', N'Saturday')
END;

-- Translation for "Sunday" option
IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'skipWeekends' AND [Key] = 'sunday')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'skipWeekends', N'sunday', N'Sunday', N'Sunday', N'Sunday', N'Sunday')
END;