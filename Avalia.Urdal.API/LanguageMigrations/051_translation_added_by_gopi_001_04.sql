IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'newOrderWithSameCustomer')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'order', N'newOrderWithSameCustomer', N'Create new with same customer ?', N'Create new with same customer ?', N'Create new with same customer ?', N'Create new with same customer ?')
END;