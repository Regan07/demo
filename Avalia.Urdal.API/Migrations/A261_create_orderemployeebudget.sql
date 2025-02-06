CREATE TABLE [dbo].[OrderEmployeeBudget](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[OrderId] INT NOT NULL,
	[UserId] INT NOT NULL,
	[HoursEstimation] decimal(18, 2) NULL,
	[HoursNotifyPercentage] decimal(18, 2) NULL,
	[SumEstimation] decimal(18, 2) NULL,
	[SumNotifyPercentage] decimal(18, 2) NULL,
	[DoNotPermitToAdd] bit NULL
PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
