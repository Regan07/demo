CREATE TABLE [dbo].[PackingList](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[OrderId] int NOT NULL,
	[OrderOverviewId] int NOT NULL,
	[PackedQty] float,
	[DateOn] datetime,
	[PackedBy] int
 CONSTRAINT [PK_PackingList] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO