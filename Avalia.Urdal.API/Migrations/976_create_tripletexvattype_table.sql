CREATE TABLE [dbo].[TripletexVatType](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[TripletexId] [int] NOT NULL,
	[TripletexUrl] [varchar](250),
	[Percentage] decimal(18, 2),
	[Number] [varchar](30),
	[Name] [varchar](250)
 CONSTRAINT [PK_TripletexVatType] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY];
GO
