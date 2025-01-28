CREATE TABLE [dbo].[CCSheetCountHistory](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[ProductId] [int] NOT NULL,
	[CCSheetItemId] [int] NOT NULL,
	[CCSheetId] [int] NOT NULL,
	[LocationId] [int] NOT NULL,
	[BatchNumber] [varchar](max) NULL,
	[OnStock] [decimal](18, 2) NOT NULL,
	[Counted] [decimal](18, 2) NULL,
	[CountedBy] [int] NULL,
	[CountedOn] [datetime] NULL,
 CONSTRAINT [PK_CCSheetCountHistory] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO