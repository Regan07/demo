IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'sureToDeleteOrderPlan')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'order', N'sureToDeleteOrderPlan', N'Are you sure you want to delete this order plan?', N'Er du sikker på at du vil slette denne ordreplanen?', N'Are you sure you want to delete this order plan?', N'Are you sure you want to delete this order plan?')
END;