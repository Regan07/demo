DROP TABLE ChemicalListAttachment;
Go
DROP TABLE ExpertiseAttachment;
Go
DROP TABLE InvoiceAttachment;
Go
DROP TABLE ToDoList;
Go
DROP TABLE UserImage;
Go

CREATE TABLE [dbo].[SystemCustomization](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Key] varchar(200),
	[Value] varchar(max)
 CONSTRAINT [PK_SystemCustomization] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO

INSERT [dbo].[SystemCustomization] ([Key], [Value]) VALUES ('orderdashboard_chartbars', '[{"key":"expectedSale","isactive":true,"order":1},{"key":"actualSale","isactive":true,"order":2},{"key":"restSale","isactive":true,"order":3},{"key":"expectedCost","isactive":true,"order":4},{"key":"actualCost","isactive":true,"order":5},{"key":"actualCostFromERPCalculatedSum","isactive":true,"order":6},{"key":"actualCostOnlySupplierInvAndHours","isactive":true,"order":7},{"key":"expectedEarning","isactive":true,"order":8},{"key":"actualEarning","isactive":true,"order":9},{"key":"actualEarningFromAllSupplierInvoiceAndHours","isactive":true,"order":10}]')