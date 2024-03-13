ALTER TABLE [AbsenceType]
	Add Ext_Salary_Code varchar(100),
		Ext_Account_No varchar(100);
GO


CREATE TABLE [dbo].[EquipmentSosLog](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[EquipmentId] int NOT NULL,
	[OrderId] int,
	[UserId] int,
	[Action] [varchar](1000),
	[Log] [varchar](max),
	[CreatedOn] datetime,
	[CreatedBy] int
 CONSTRAINT [PK_EquipmentSosLog] PRIMARY KEY CLUSTERED 
(
[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO