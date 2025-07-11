IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'overview' AND [Key] = 'selectPackingBatchesInfo')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'overview', N'selectPackingBatchesInfo', N'If no items are selected, the full order quantity will be used.', N'If no items are selected, the full order quantity will be used.', N'If no items are selected, the full order quantity will be used.', N'If no items are selected, the full order quantity will be used.')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'overview' AND [Key] = 'selectedQty')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'overview', N'selectedQty', N'Selected qty', N'Selected qty', N'Selected qty', N'Selected qty')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'overview' AND [Key] = 'availablePackingBatches')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'overview', N'availablePackingBatches', N'Available packing batches', N'Available packing batches', N'Available packing batches', N'Available packing batches')
END;