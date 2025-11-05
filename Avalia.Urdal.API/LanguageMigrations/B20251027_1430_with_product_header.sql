IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'withoutProductHeading')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'order', N'withoutProductHeading', N'Without "Product heading"',  N'Without "Product heading"')
END;
GO
