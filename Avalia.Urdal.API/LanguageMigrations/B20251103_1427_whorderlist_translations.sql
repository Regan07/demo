IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'whOrder' AND [Key] = 'purchaseOrderType')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'whOrder', N'purchaseOrderType', N'PO type', N'Innkjøpsordretype', N'PO type', N'PO type')
END;
