GO
Truncate table UserRole
GO
SET IDENTITY_INSERT [dbo].[UserRole] ON 
GO
INSERT [dbo].[UserRole] ([Id], [Name], [IsActive], [Position], [IsDefault]) VALUES (1, N'Administrator', 1, 1, 1)
GO
INSERT [dbo].[UserRole] ([Id], [Name], [IsActive], [Position], [IsDefault]) VALUES (2, N'Ofiice', 1, 2, 0)
GO
INSERT [dbo].[UserRole] ([Id], [Name], [IsActive], [Position], [IsDefault]) VALUES (3, N'Technician', 1, 3, 1)
GO
SET IDENTITY_INSERT [dbo].[UserRole] OFF
GO
