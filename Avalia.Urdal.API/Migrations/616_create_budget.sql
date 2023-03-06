Alter table Project
Add
	BudgetType varchar(20)

GO

CREATE TABLE [dbo].[Budget](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Year] [int] NOT NULL,
	[ProjectId] [int],
	[OrderId] [int],
	[UpdatedBy] int,
	[UpdatedOn] datetime,
	[NewSales] decimal(18,2),
	[RestFromLastYear] decimal(18,2),
	[ExpectedCoveragePercent] decimal(18,2),
	[ExpectedCoverage] decimal(18,2),
	[Quarter1] decimal(18,2),
	[Quarter2] decimal(18,2),
	[Quarter3] decimal(18,2),
	[Quarter4] decimal(18,2),
	[Turnover] decimal(18,2),
	[TotalCoverage] decimal(18,2),
	[RestSales] decimal(18,2),
	[Quarter1_TotalExVat] decimal(18,2),
	[Quarter2_TotalExVat] decimal(18,2),
	[Quarter3_TotalExVat] decimal(18,2),
	[Quarter4_TotalExVat] decimal(18,2),
	[Quarter1_Difference] decimal(18,2),
	[Quarter2_Difference] decimal(18,2),
	[Quarter3_Difference] decimal(18,2),
	[Quarter4_Difference] decimal(18,2),
	[TotalDifference] decimal(18,2),
	[TotalExVat] decimal(18,2),
	[TotalTurnover] decimal(18,2)
 CONSTRAINT [PK_Budget] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO