IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'order' AND [Key] = 'latestopenorder')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'order', N'latestopenorder', N'Latest open order', N'Latest open order', N'Latest open order', N'Latest open order')
END;