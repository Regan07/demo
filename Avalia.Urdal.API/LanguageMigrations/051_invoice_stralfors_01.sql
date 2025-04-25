IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'efaktura')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'common', N'efaktura', N'eFaktura', N'eFaktura')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'invoice' AND [Key] = 'usestralforsapi')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'invoice', N'usestralforsapi', N'Use Stralfors API', N'Use Stralfors API')
END;
