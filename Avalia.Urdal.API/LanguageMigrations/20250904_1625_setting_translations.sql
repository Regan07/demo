IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'orderConfirmationPdfDownloadDefaultSelection')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'order', N'orderConfirmationPdfDownloadDefaultSelection', N'Order pdf download default selection', N'Order pdf download default selection', N'Order pdf download default selection', N'Order pdf download default selection')
END;
