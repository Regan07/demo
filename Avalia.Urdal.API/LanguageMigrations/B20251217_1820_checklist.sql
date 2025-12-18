IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'layout' AND [Key] = 'checklistPdfGenerating')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'layout', N'checklistPdfGenerating', N'Checklist PDF generating', N'Checklist PDF generating', N'Checklist PDF generating', N'Checklist PDF generating')
END;