CREATE TABLE [dbo].[EquipmentRefrigerantDetail](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[EquipmentId] [int] NOT NULL,
	[CircleNo] [int] NOT NULL,
	[Refrigerant_Id] [int],
	[Refrigerant_Volume] DECIMAL(18, 2),
	[Cooling_Performance] [varchar](255),
	[Heat_Performance] [varchar](255),
	[GWP] DECIMAL(18, 2),
	[CO2] DECIMAL(18, 2),
	[Leak_Check] DECIMAL(18, 2)
 CONSTRAINT [PK_EquipmentRefrigerantDetail] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO