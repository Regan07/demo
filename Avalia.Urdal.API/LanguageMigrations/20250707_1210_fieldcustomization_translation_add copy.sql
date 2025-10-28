IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'user' AND [Key] = 'hideFromResourcePlannerInfo')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'user', N'hideFromResourcePlannerInfo', N'User will not be shown in the resource planner', N'User will not be shown in the resource planner', N'User will not be shown in the resource planner', N'User will not be shown in the resource planner')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'user' AND [Key] = 'hideFromResourcePlanner')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'user', N'hideFromResourcePlanner', N'Hide user from resource planner', N'Hide user from resource planner', N'Hide user from resource planner', N'Hide user from resource planner')
END;