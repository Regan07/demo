IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'hse' AND [Key] = 'expertiseProgress')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'hse', N'expertiseProgress', N'Expertise progress', N'Expertise progress', N'Expertise progress', N'Expertise progress')
END;