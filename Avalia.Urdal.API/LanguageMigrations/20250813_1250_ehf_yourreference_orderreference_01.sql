IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'admin' AND [Key] = 'useYourReferenceInOrderReference')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value])
    VALUES (N'admin', N'useYourReferenceInOrderReference', N'Use "{field}" field in EHF PO number?', N'Use "{field}" field in EHF PO number?', N'Use "{field}" field in EHF PO number?', N'Use "{field}" field in EHF PO number?')
END;


IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'portalinfo' AND [Key] = 'useYourReferenceInOrderReference')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value])
    VALUES (N'portalinfo', N'useYourReferenceInOrderReference', N'Use "{field}" field in EHF PO number?', N'Use "{field}" field in EHF PO number?', N'Use "{field}" field in EHF PO number?', N'Use "{field}" field in EHF PO number?')
END;