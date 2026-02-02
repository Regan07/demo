IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'offer' AND [Key] = 'mergeAttachmentsToOfferPdf')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'offer', N'mergeAttachmentsToOfferPdf', N'Merge attachments into offer pdf', N'Slå sammen vedlegg til tilbuds pdf', N'Merge attachments into offer pdf', N'Merge attachments into offer pdf')
END;