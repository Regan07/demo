IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'rental' AND [Key] = 'addQtyToDescription')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'rental', N'addQtyToDescription', N'Add amount to product description on invoice', N'Vis mengde på faktura')
END;
GO
