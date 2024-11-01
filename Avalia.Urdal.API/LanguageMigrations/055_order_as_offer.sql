IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'admin' AND [Key] = 'considerOrderAsOfferModule')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'admin', N'considerOrderAsOfferModule', N'Consider order as offer', N'Consider order as offer', N'Consider order as offer', N'Consider order as offer')
END;
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'admin' AND [Key] = 'showProductsInOrderDetail')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'admin', N'showProductsInOrderDetail', N'Show products in order detail', N'Show products in order detail', N'Show products in order detail', N'Show products in order detail')
END;
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'addInspectionChecklistWithOffer')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'order', N'addInspectionChecklistWithOffer', N'Add inspection checklist with offer', N'Add inspection checklist with offer', N'Add inspection checklist with offer', N'Add inspection checklist with offer')
END;
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'addProductAttachmentWithOffer')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'order', N'addProductAttachmentWithOffer', N'Add product attachment with offer', N'Add product attachment with offer', N'Add product attachment with offer', N'Add product attachment with offer')
END;
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'cloneAndAssignOrder')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'order', N'cloneAndAssignOrder', N'Clone and assign order', N'Clone and assign order', N'Clone and assign order', N'Clone and assign order')
END;