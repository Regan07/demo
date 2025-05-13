IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'inspection' AND [Key] = 'repairedby')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'inspection', N'repairedby', N'Repaired by', N'Utbedret av', N'Repaired by', N'Repaired by')
END

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'inspection' AND [Key] = 'selectUser')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'inspection', N'selectUser', N'Select user', N'Velg bruker', N'Select user', N'Select user')
END