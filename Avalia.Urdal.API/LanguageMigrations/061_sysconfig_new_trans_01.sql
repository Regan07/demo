IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'admin' AND [Key] = 'setloggedinuserrespprojlead')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'admin', N'setloggedinuserrespprojlead', N'Set logged in user as both Responsible and Project leader', N'Set logged in user as both Responsible and Project leader', N'Set logged in user as both Responsible and Project leader', N'Set logged in user as both Responsible and Project leader')
END

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'admin' AND [Key] = 'showprefixordercomment')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'admin', N'showprefixordercomment', N'Date and Initial prefix for order comments', N'Date and Initial prefix for order comments', N'Date and Initial prefix for order comments', N'Date and Initial prefix for order comments')
END