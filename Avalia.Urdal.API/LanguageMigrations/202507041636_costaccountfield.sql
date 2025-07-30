IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'costaccount' AND [Key] = 'default')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'costaccount', N'default', N'Default', N'Standard', N'Default', N'Default')
END;