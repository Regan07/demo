CREATE TABLE [dbo].[WarehouseOrderTracking](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[WarehouseOrder_Id] [int] NOT NULL,
	[Date_On] [datetime] NOT NULL,
	[UserId] [int] NOT NULL,
	[Action] [varchar](2000) NOT NULL,
	[Recepient] [varchar](2000) NULL
 CONSTRAINT [PK_WarehouseOrderTracking] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO