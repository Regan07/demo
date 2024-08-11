IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'user' AND [Key] = 'receivesystemnotification')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value]) VALUES (N'user', N'receivesystemnotification', N'Receive system notifications', N'Motta systemvarslinger')
END;