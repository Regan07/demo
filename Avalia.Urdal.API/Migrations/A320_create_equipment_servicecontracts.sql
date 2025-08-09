CREATE TABLE [dbo].[EquipmentServiceContract](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[EquipmentId] [int] NOT  NULL,
	[ServiceContractId] [int] NOT  NULL
 CONSTRAINT [PK_EquipmentServiceContract] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY];

GO;

INSERT INTO [EquipmentServiceContract] (EquipmentId, ServiceContractId)
SELECT Id AS EquipmentId, ServiceContractId
FROM [Equipment]
WHERE ServiceContractId IS NOT NULL;

GO;