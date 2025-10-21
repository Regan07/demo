-- Add translation for PowerOffice permission
IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'permissions' AND [Key] = 'orders_send_to_poweroffice')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'permissions', N'orders_send_to_poweroffice', N'Can send lines to PowerOffice', N'Kan sende linjer til PowerOffice')
END;
GO
