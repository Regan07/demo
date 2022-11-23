Alter table SystemConfiguration
Add
	Equipment_Having_Sensors bit,
	EnabledDashboards varchar(255)
GO

Alter table [Event]
Add
	EquipmentId int

GO

Alter table Equipment
Add
	SensorId varchar(50),
	MaxTemperature float,
	MinTemperature float,
	MaxBattery float,
	MinBattery float,
	CreateDeviationForTemperature bit,
	CreateDeviationForBattery bit
GO

CREATE TABLE [dbo].[SensorData](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[EquipmentId] [int] NOT NULL,
	[DateOn] [datetime] NULL,
	[Data] varchar(1000)
 CONSTRAINT [PK_SensorData] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY];


