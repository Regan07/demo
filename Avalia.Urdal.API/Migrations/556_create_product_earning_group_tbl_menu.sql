CREATE TABLE [dbo].[ProductEarningGroup](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](max) NOT NULL,
	[IsActive] [bit] NULL,
	[IsDefault] [bit] NULL
 CONSTRAINT [PK_ProductEarningGroup] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY];


INSERT 
[dbo].[WebPage] ([Name_EN], [Name_NO], [IsEnabled], [Path], [ModuleId], [Url], [Icon], [Order_No], [Is_Mobile_Page], [Parent_Id], [Is_Setting_Page])
VALUES
(N'Product earning groups', N'Product earning groups', 1, N'/product_earning_groups', NULL, NULL, N'mdi-apache-kafka',
(SELECT (Order_No + 1) FROM [dbo].[WebPage] where Path = '/product_group'),
0, 29, 1)
GO