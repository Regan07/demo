IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'customer' AND [Key] = 'globalsearchcustomername')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'customer', N'globalsearchcustomername', N'Global search only customer name', N'Global search only customer name', N'Global search only customer name', N'Global search only customer name')
END;