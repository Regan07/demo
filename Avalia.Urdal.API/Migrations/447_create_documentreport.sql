CREATE TABLE [dbo].[DocumentReport](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Title] [varchar](255),
	Description varchar(max),
	Documents varchar(max),
	OnlyForModules varchar(50),
	FirstPageContent varchar(max),
	IsActive bit,
	CreatedBy int,
	CreatedOn datetime,
	ModifiedBy int,
	ModifiedOn datetime
 CONSTRAINT [PK_DocumentReport] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY];