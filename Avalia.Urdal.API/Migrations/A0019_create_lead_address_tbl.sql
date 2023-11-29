CREATE TABLE [dbo].[LeadAddress](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Lead_Id] [int] NOT NULL,
	[Type] [int] NULL,
	[Address1] [varchar](255) NULL,
	[Address2] [varchar](50) NULL,
	[PostCode] [varchar](25) NULL,
	[City] [varchar](100) NULL,
	[Country] [varchar](80) NULL,
	[IsDefault] [bit] NULL,
	[IsMain] [bit] NULL
 CONSTRAINT [PK_LeadAddress] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO