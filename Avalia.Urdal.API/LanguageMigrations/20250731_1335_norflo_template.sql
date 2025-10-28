IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'norflo' AND [Key] = 'purchaseNo')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'norflo', N'purchaseNo', N'Purchase order no', N'Purchase order no', N'Purchase order no', N'Purchase order no')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'norflo' AND [Key] = 'purchaseOrder')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'norflo', N'purchaseOrder', N'Purchase order', N'Purchase order', N'Purchase order', N'Purchase order')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'norflo' AND [Key] = 'theirRef')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'norflo', N'theirRef', N'Their ref', N'Their ref', N'Their ref', N'Their ref')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'norflo' AND [Key] = 'otherRef')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'norflo', N'otherRef', N'Other ref', N'Other ref', N'Other ref', N'Other ref')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'norflo' AND [Key] = 'supplierNo')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'norflo', N'supplierNo', N'Supplier no', N'Supplier no', N'Supplier no', N'Supplier no')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'norflo' AND [Key] = 'subTotal')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'norflo', N'subTotal', N'Subtotal', N'Subtotal', N'Subtotal', N'Subtotal')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'norflo' AND [Key] = 'packingDetails')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'norflo', N'packingDetails', N'Packing details', N'Packing details', N'Packing details', N'Packing details')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'norflo' AND [Key] = 'delivery')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'norflo', N'delivery', N'Delivery', N'Delivery', N'Delivery', N'Delivery')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'norflo' AND [Key] = 'projectId')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'norflo', N'projectId', N'Project ID', N'Project ID', N'Project ID', N'Project ID')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'norflo' AND [Key] = 'number')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'norflo', N'number', N'No', N'No', N'No', N'No')
END;

IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'norflo' AND [Key] = 'attention')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'norflo', N'attention', N'Attention', N'Attention', N'Attention', N'Attention')
END;