CREATE TABLE [dbo].[WebPage](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Name_EN] [nvarchar](200) NULL,
	[Name_NO] [nvarchar](200) NULL,
	[IsEnabled] [bit] NOT NULL,
	[Path] [varchar](max) NULL,
	[ModuleId] [varchar](100) NULL,
	[Url] [varchar](max) NULL,
	[Icon] [varchar](100) NULL,
	[Order_No] [int] NULL,
	[Is_Mobile_Page] [bit] NULL,
	[Parent_Id] [int] NULL,
	[Is_Setting_Page] [bit] NULL,
 CONSTRAINT [PK_WebPage] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY];
Go
CREATE TABLE [dbo].[UserAccess](
	[ID] [int] IDENTITY(1,1) NOT NULL,
	[RoleId] [int] NULL,
	[WebPageId] [int] NULL,
	[CanAccessPage] [bit] NULL,
	[Privilege] [nvarchar](255) NULL,
	[IsActive] [bit] NULL,
	[CreatedBy] [int] NULL,
	[CreatedOn] [datetime] NULL,
	[UpdatedBy] [int] NULL,
	[UpdatedOn] [datetime] NULL,
 CONSTRAINT [PK_UserAccess] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY];
GO
truncate table UserRole
GO
SET IDENTITY_INSERT [dbo].[UserRole] ON 
GO
INSERT [dbo].[UserRole] ([Id], [Name], [IsActive], [Position], [IsDefault]) VALUES (1, N'Admin', 1, 1, 1)
GO
INSERT [dbo].[UserRole] ([Id], [Name], [IsActive], [Position], [IsDefault]) VALUES (2, N'Office', 1, 2, 0)
GO
INSERT [dbo].[UserRole] ([Id], [Name], [IsActive], [Position], [IsDefault]) VALUES (3, N'Technician', 1, 3, 1)
GO
SET IDENTITY_INSERT [dbo].[UserRole] OFF
GO
SET IDENTITY_INSERT [dbo].[WebPage] ON 
GO
INSERT [dbo].[WebPage] ([Id], [Name_EN], [Name_NO], [IsEnabled], [Path], [ModuleId], [Url], [Icon], [Order_No], [Is_Mobile_Page]) VALUES (1, N'Dashboard', N'Dashboard', 1, N'/dashboard', NULL, NULL, N'mdi-developer-board', 1, 0)
GO
SET IDENTITY_INSERT [dbo].[WebPage] OFF
GO