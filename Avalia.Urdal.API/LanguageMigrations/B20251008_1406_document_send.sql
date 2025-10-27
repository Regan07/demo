IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'documents' AND [Key] = 'sendDocumentToCustomer')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'documents', N'sendDocumentToCustomer', N'Send document to customer', N'Send document to customer')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'documents' AND [Key] = 'statusToSyncFinancialData')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'documents', N'attachmentFromDocument', N'Attachment from document', N'Attachment from document')
END;
