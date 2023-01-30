CREATE TABLE [dbo].[BuildingAddress](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[BuildingId] [int] NOT NULL,
	[Address1] [varchar](255) NULL,
	[Address2] [varchar](50) NULL,
	[PostCode] [varchar](25) NULL,
	[City] [varchar](100) NULL,
	[Country] [varchar](80) NULL,
	[IsDefault] [bit] NULL
 CONSTRAINT [PK_BuildingAddress] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
