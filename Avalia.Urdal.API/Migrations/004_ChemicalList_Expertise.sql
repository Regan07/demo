CREATE TABLE [dbo].[ChemicalList](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[SupplierId] [int] NOT NULL,
	[ActFra]  [datetime] NULL,
	[ActTil]  [datetime] NULL,
	[Name] [varchar](255) NULL,
	[Location] [varchar](600) NULL,
	[Risks] [varchar](400) NULL,
	[Note] [varchar](max) NULL,
 CONSTRAINT [PK_ChemicalList] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY];

CREATE TABLE [dbo].[Expertise](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[UserId] [int] NOT NULL,
	[ExpertiseType] [int] NULL,
	[Title] [varchar](400) NULL,
	[Description] [varchar](max) NULL,
	[Achieved]  [datetime] NULL,
	[Expires]  [datetime] NULL,
	[Notification]  [datetime] NULL,
	[HourNr] [varchar](400) NULL,
 CONSTRAINT [PK_Expertise] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]