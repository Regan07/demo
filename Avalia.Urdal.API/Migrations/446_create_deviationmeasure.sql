CREATE TABLE [dbo].[DeviationMeasure](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	DeviationId int,
	[Title] [varchar](max) NOT NULL,
	[Deadline] datetime,
	InChargeUserId int,
	Description varchar(max)
 CONSTRAINT [PK_DeviationMeasure] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY];