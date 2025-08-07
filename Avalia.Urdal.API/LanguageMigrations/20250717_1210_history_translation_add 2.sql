
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'history' AND [Key] = 'showFullText')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'history', N'showFullText', N'Show full text', N'Show full text', N'Show full text', N'Show full text')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'history' AND [Key] = 'changedFrom')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'history', N'changedFrom', N'changed from', N'changed from', N'changed from', N'changed from')
END;



IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'history' AND [Key] = 'to')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'history', N'to', N'to', N'to', N'to', N'to')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'history' AND [Key] = 'previous')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'history', N'previous', N'Previous', N'Previous', N'Previous', N'Previous')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'history' AND [Key] = 'current')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'history', N'current', N'Current', N'Current', N'Current', N'Current')
END;


IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'history' AND [Key] = 'modified')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'history', N'modified', N'modified', N'modified', N'modified', N'modified')
END;