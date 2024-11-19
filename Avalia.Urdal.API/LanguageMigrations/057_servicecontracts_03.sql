IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'layout' AND [Key] = 'servicecontract')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'layout', N'servicecontract', N'Service contract', N'Servicekontrakt', N'Servicekontrakt', N'Servicekontrakt')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'servicecontract' AND [Key] = 'startingnumber')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'servicecontract', N'startingnumber', N'Contract starting number', N'Contract starting number', N'Contract starting number', N'Contract starting number')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'servicecontract' AND [Key] = 'configuration')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'servicecontract', N'configuration', N'Service contract settings', N'Service contract settings', N'Service contract settings', N'Service contract settings')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'servicecontract' AND [Key] = 'createTitle')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'servicecontract', N'createTitle', N'Add Service contract', N'Add Service contract', N'Add Service contract', N'Add Service contract')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'servicecontract' AND [Key] = 'updateTitle')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'servicecontract', N'updateTitle', N'Update Service contract', N'Update Service contract', N'Update Service contract', N'Update Service contract')
END;