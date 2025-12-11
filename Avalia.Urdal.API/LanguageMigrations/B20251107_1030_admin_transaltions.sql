IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'portalinfo' AND [Key] = 'enableProductShortNameSearch')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) 
    VALUES (N'portalinfo', N'enableProductShortNameSearch', N'Enable product shortname search', N'Enable product shortname search', N'Enable product shortname search', N'Enable product shortname search')
END;