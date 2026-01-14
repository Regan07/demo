
IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'norfloReport' AND [Key] = 'customerPO')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'norfloReport', N'customerPO', N'Customer PO', N'Customer PO', N'Customer PO', N'Customer PO')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'norfloReport' AND [Key] = 'customerRef')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'norfloReport', N'customerRef', N'Customer ref.', N'Customer ref.', N'Customer ref.', N'Customer ref.')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'norfloReport' AND [Key] = 'requestId')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'norfloReport', N'requestId', N'Request Id', N'Request Id', N'Request Id', N'Request Id')
END;

IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'whOrder' AND [Key] = 'deliveryTermId')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) 
    VALUES (N'whOrder', N'deliveryTermId', N'Deliveryterm Id', N'Deliveryterm Id', N'Deliveryterm Id', N'Deliveryterm Id')
END;
