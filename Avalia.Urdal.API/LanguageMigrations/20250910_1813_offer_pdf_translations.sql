IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'reports' AND [Key] = 'offerInformation')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'reports', N'offerInformation', N'Offer information', N'Tilbudsinformasjon', N'Offer information', N'Offer information')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'reports' AND [Key] = 'machineInformation')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'reports', N'machineInformation', N'Machine information', N'Maskininformasjon', N'Machine information', N'Machine information')
END;