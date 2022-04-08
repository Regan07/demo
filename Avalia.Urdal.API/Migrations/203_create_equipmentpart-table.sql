CREATE TABLE [dbo].[EquipmentPart](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[EquipmentId] int NOT NULL,
	[Model] [varchar](250) NULL,
	[Description] varchar(max) NULL,
	[Type] [varchar](250) NULL,
	[SerialNumber] [varchar](250) NULL,
	[Year] int NULL,
 CONSTRAINT [PK_EquipmentPart] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO