CREATE TABLE [dbo].[CustomerCustomField](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](255) NOT NULL,
	[IsActive] [bit] NULL,
	[IsDefault] [bit] NULL,
 CONSTRAINT [PK_CustomerCustomField] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO


Alter table  Customer
	Add CustomFieldId int;

INSERT [dbo].[WebPage] ([Name_EN], [Name_NO], [IsEnabled], [Path], [ModuleId], [Url], [Icon], [Order_No], [Is_Mobile_Page], [Parent_Id], [Is_Setting_Page],[TranslationKey]) 
				VALUES ('Custom Field', 'Tilpasset felt', 1, '/customer_customfields', 'customer_customfields', NULL, 'mdi-view-grid-plus', 26, 0, 0, 1,'layout.customerCustomFields');



Update WebPage Set 
Parent_Id = (Select Parent_Id from WebPage Where Path = '/customer_priority')
,Order_No = (Select Order_No from WebPage Where Path = '/customer_priority') Where Path = '/customer_customfields'


