CREATE TABLE [dbo].[HourWorktypeDiscountEarning](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Worktype_Id] [int] NOT NULL,
	[CustomerPriority_Id] [int] NOT NULL,
	[Discount] decimal(18,2),
	[Earning_Percentage] decimal(18,2),
 CONSTRAINT [PK_HourWorktypeDiscountEarning] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO