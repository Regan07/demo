
IF NOT EXISTS(SELECT 1 FROM sys.columns 
    WHERE Name = N'InspectionBy'
    AND Object_ID = Object_ID(N'SystemConfiguration'))
BEGIN
	Alter table SystemConfiguration
	Add 
		InspectionBy varchar(50)
END
-- Set default value
GO

Update SystemConfiguration
	Set InspectionBy = 'inspection_by_order'
Go

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Inspection')
BEGIN
	
	-- Create inspection table
	CREATE TABLE [dbo].[Inspection](
		[Id] [int] IDENTITY(1,1) NOT NULL,
		[Name] [varchar](255),
		[ControlNumber] [varchar](255),
		[InspectedBy] int,
		[Date]	datetime,
		[LastInspected] datetime,
		[NextInspection] datetime,
		TimeInterval int,
		OrderId int,
		CustomerId int,
		[Status] varchar(50),
		CustomerSignature varchar(max),
		EquipmentId int,
		CreatedBy int,
		ModifiedBy int,
		CreatedAt datetime,
		ModifiedAt datetime

	 CONSTRAINT [PK_Inspection] PRIMARY KEY CLUSTERED 
	(
		[Id] ASC
	)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
	) ON [PRIMARY]

END
Go