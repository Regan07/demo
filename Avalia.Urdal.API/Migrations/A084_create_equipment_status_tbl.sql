/* Create EquipmentOwnStatusList Table */
CREATE TABLE [dbo].[EquipmentOwnStatusList](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](255) NOT NULL,
	[IsActive] [bit] NULL,
	[IsDefault] [bit] NULL,
 CONSTRAINT [PK_EquipmentOwnStatusList] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO