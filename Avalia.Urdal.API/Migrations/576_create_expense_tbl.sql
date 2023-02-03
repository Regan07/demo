CREATE TABLE [dbo].[Expense](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Title] [varchar](400) NOT NULL,
	[Project_Id] int,
	[Order_Id] int NOT NULL,
	[Status] varchar(50),
	[Date] [datetime],
	[TotalPrice] decimal(18, 2),
	[Sharepoint_Id] varchar(MAX),
	[Sharepoint_Link] varchar(MAX),
	[AzureSharePath] varchar(MAX),
	[CreatedOn] [datetime],
	[CreatedBy] int,
	[UpdatedOn] [datetime],
	[UpdatedBy] int,
 CONSTRAINT [PK_Expense] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY];

GO

CREATE TABLE [dbo].[ExpenseItem](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Expense_Id] int NOT NULL,
	[Description] varchar(255),
	[Qty] decimal(18, 2),
	[Price] decimal(18, 2),
	[Comments] varchar(255),
 CONSTRAINT [PK_ExpenseItem] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY];

GO

Alter table [Order]
Add
	ExpenseSharepoint_Id varchar(MAX),
	ExpenseSharepoint_Link varchar(MAX)