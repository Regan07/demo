IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'equipment' AND [Key] = 'customerchangeaddressnotify')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value])
    VALUES (N'equipment', N'customerchangeaddressnotify', N'Do you wish to add the facility address to the new customer also?', N'Do you wish to add the facility address to the new customer also?', N'Do you wish to add the facility address to the new customer also?', N'Do you wish to add the facility address to the new customer also?')
END;