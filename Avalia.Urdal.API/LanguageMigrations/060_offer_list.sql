IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'offer' AND [Key] = 'lastoffersent')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'offer', N'lastoffersent', N'Last offer sent', N'Last offer sent', N'Last offer sent', N'Last offer sent')
END;
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'offer' AND [Key] = 'lastfollowupsent')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'offer', N'lastfollowupsent', N'Last followup sent', N'Last followup sent', N'Last followup sent', N'Last followup sent')
END;
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'common' AND [Key] = 'template')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'template', N'Template', N'Template', N'Template', N'Template')
END;