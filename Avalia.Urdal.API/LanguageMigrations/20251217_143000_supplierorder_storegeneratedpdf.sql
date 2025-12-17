-- Translation for Purchase Order Store Generated PDF feature
-- Section: portal
-- Created: 2025-12-17

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'portal' AND [Key] = 'storeGeneratedPdf')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'portal', N'storeGeneratedPdf', N'Purchase Order. Store generated PDF', N'Innkjøp. Lagre historisk pdf', N'Purchase Order. Store generated PDF', N'Purchase Order. Store generated PDF')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'portal' AND [Key] = 'pdfWillBeStoredUnderAttachmentIfEnabled')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'portal', N'pdfWillBeStoredUnderAttachmentIfEnabled', N'PDF will be stored under attachments if this is enabled', N'PDF will be stored under attachments if this is enabled', N'PDF will be stored under attachments if this is enabled', N'PDF will be stored under attachments if this is enabled')
END;
