IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'equipment' AND [Key] = 'getDateFromInspectionDue')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'equipment', N'getDateFromInspectionDue', N'Set date from inspection due', N'Set date from inspection due', N'Set date from inspection due', N'Set date from inspection due')
END;