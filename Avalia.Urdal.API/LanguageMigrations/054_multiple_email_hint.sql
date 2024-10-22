IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'separateAddressByComma')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'separateAddressByComma', N'Separate addresses by comma', N'Skill adressene med komma', N'Separate addresses by comma', N'Separate addresses by comma')
END;
