CREATE TABLE [dbo].[EquipmentInspectionDetail](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[EquipmentId] [int] NOT NULL,
	[ControlTypeId] [int],
	[ChecklistId] [int],
	[ServiceInterval] [int],
	[CalculatedLastVisitDate] [datetime],
	[CalculatedNextVisitDate] [datetime]
 CONSTRAINT [PK_EquipmentInspectionDetail] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO