IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'machineCheckListFirstPage' AND [Key] = 'status')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'machineCheckListFirstPage', N'status', N'STATUS', N'STATUS', N'STATUS', N'STATUS')
END;