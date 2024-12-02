CREATE TABLE [dbo].[ServiceContract](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](255) NOT NULL,
	[Number] int NULL,
	[CustomerId] int NULL,
	[EquipmentId] int NULL,
	[FacilityId] int NULL,
	[Type] int NULL,
	[Status] smallint NULL,
	[StartDate] date NULL,
	[EndDate] date NULL,
	[Interval] int NULL,
	[Months] text NULL,
	[ResponsibleId] int NULL,
	[Comment] text NULL,
	[InternalComment] text NULL,
	[FixedPriceAgreement] bit NULL,
  CONSTRAINT [PK_ServiceContract] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO

