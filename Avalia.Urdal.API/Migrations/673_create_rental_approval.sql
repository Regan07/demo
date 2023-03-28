CREATE TABLE [dbo].[OrderRentalApproval](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[OrderRentalEquipmentId] [int] NOT NULL,
	[StartDate] datetime null,
	[EndDate] datetime null,
	[IsApproved] bit NOT NULL
 CONSTRAINT [PK_OrderRentalApproval] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO