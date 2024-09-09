IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'reports' AND [Key] = 'offerPDF')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'reports', N'offerPDF', N'Offer PDF', N'Offer PDF')
END;