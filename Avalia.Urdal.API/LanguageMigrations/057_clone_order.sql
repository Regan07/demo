IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'insertClonedOrder')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'insertClonedOrder', N'Insert cloned order', N'Insert cloned order', N'Insert cloned order', N'Insert cloned order')
END;
