CREATE TABLE [dbo].[RentalPauseAndResume](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[OrderRentalEquipmentId] [int] NOT NULL,
	[PausedOn] datetime NOT NULL,
	[ResumedOn] datetime NULL,
	PausedBy int,
	ResumedBy int
 CONSTRAINT [PK_RentalPauseAndResume] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO

Alter table OrderRentalEquipment
drop column [PausedOn]
      ,[PausedBy]
      ,[ResumedOn]
      ,[ResumedBy]