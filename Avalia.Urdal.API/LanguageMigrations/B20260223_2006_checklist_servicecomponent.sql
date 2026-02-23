
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'props' AND [Key] = 'placeCommentToField')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value)
    VALUES (N'props', N'placeCommentToField', N'Place comment to field', N'Place comment to field', N'Place comment to field', N'Place comment to field')
END;
