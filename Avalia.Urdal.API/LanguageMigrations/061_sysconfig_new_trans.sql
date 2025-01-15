IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'admin' AND [Key] = 'setloggedinuserrespprojlead')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'admin', N'setloggedinuserrespprojlead', N'Set logged in user as both Responsible and Project leader', N'Set logged in user as both Responsible and Project leader', N'Set logged in user as both Responsible and Project leader', N'Set logged in user as both Responsible and Project leader')
END