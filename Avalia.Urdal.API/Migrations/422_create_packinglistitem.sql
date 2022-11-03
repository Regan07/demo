CREATE TABLE [dbo].[PackingListItem](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[PackingListId] int NOT NULL,
	[OrderOverviewId] int NOT NULL,
	[PackedQty] float
 CONSTRAINT [PK_PackingListItem] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO

Alter Table PackingList
Drop column OrderOverviewId


Alter table PackingList
Drop column PackedQty

GO