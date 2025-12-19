IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'checklist' AND [Key] = 'showCompleteAndCloseBtn')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'checklist', N'showCompleteAndCloseBtn', N'Show complete and close button', N'Show complete and close button', N'Show complete and close button', N'Show complete and close button')
END;
