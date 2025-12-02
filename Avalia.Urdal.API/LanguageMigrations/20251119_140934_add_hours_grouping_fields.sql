-- Language migration for hours grouping fields
-- CommonSetting fields: Group_Logged_Hours_On_Orders, Hours_Default_Description, Hours_Default_Salesprice
-- Order field: IsGroupHours

-- Translation for Group_Logged_Hours_On_Orders
IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'commonSettings' AND [Key] = 'groupLoggedHoursOnOrders')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'commonSettings', N'groupLoggedHoursOnOrders', N'Group logged hours on orders', N'Grupper loggede timer på ordrer', N'Group logged hours on orders', N'Gruppera loggade timmar på order')
END;

-- Translation for Hours_Default_Description
IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'commonSettings' AND [Key] = 'hoursDefaultDescription')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'commonSettings', N'hoursDefaultDescription', N'Default description', N'Standard beskrivelse for timer', N'Default description', N'Default description')
END;

-- Translation for Hours_Default_Salesprice
IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'commonSettings' AND [Key] = 'hoursDefaultSalesprice')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'commonSettings', N'hoursDefaultSalesprice', N'Default sales price', N'Standard salgspris', N'Default sales price', N'Default sales price')
END;

-- Translation for IsGroupHours (Order field)
IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'order' AND [Key] = 'isGroupHours')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'order', N'isGroupHours', N'Group hours', N'Grupper timer', N'Group hours', N'Group hours')
END;
