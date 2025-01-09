IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'fillDescriptionFromProductWithPageBreak')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'order', N'fillDescriptionFromProductWithPageBreak', N'Fill description from product with page break', N'Fill description from product with page break', N'Fill description from product with page break', N'Fill description from product with page break')
END;