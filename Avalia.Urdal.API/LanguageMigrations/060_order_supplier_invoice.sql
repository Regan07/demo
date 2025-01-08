IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'suppinvorderclosed')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'order', N'suppinvorderclosed', N'Order is closed. It must be reopened before you can proceed.', N'Ordre er avsluttet. Ordren må åpnes først.', N'Order is closed. It must be reopened before you can proceed.', N'Order is closed. It must be reopened before you can proceed.')
END