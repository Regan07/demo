CREATE TABLE [dbo].[OrderBalance](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[OrderId] int NOT NULL,
	[Date] [datetime],
	[Cost] real,
	[Sale] real,
	[Comment] varchar(1000)
 CONSTRAINT [PK_OrderBalance] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO