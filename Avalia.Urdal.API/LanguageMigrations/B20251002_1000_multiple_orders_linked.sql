IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'multipleOrdersLinked')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'order', N'multipleOrdersLinked', N'Multiple orders linked', N'Flere ordrer koblet')
END;
