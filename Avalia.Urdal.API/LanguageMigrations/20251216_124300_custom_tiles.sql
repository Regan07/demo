
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'customTiles' AND [Key] = 'selectModules')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'customTiles', N'selectModules', N'Select modules', N'Select modules', N'Select modules', N'Select modules')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'customTiles' AND [Key] = 'selectModulesHint')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'customTiles', N'selectModulesHint', N'This URL will appear as a new tab within the selected module.', N'This URL will appear as a new tab within the selected module.', N'This URL will appear as a new tab within the selected module.', N'This URL will appear as a new tab within the selected module.')
END;