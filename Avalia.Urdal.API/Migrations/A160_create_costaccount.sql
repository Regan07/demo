CREATE TABLE [dbo].[CostAccount](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[AccountNumber] [int] NOT NULL,
	[Name] [varchar](255) NOT NULL,
	[IsActive] [bit] NOT NULL,
	[IsDefault] [bit] NULL,
	[ForExpense] [bit] NOT NULL,
	[VatId] [int] NULL,
	[Keywords] [varchar](max) NULL,
	[RelatedVatCodes] [varchar](max) NULL,
 CONSTRAINT [PK_CostAccount] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO

ALTER TABLE [dbo].[CostAccount] ADD  DEFAULT ((0)) FOR [ForExpense]
GO


Alter table Product
Add
	CostAccountId int