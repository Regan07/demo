CREATE TABLE [dbo].[TripletexLedgerAccount](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[TripletexId] [int] NOT NULL,
	[TripletexUrl] [varchar](250),
	[Number] [int],
	[Name] [varchar](250)
 CONSTRAINT [PK_TripletexLedgerAccount] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY];

GO
