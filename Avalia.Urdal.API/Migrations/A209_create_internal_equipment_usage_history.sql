CREATE TABLE [dbo].[InternalEquipmentUsageHistory](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[CheckedOutAt] [datetime] NOT NULL,
	[CheckedOutBy] [int] NOT NULL,
	[InternalEquipmentId] [int] NOT NULL,
	[CheckedInBy] [int],
	[CheckedInAt] [datetime],
 CONSTRAINT [PK_InternalEquipmentUsageHistory] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]