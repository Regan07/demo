CREATE TABLE [dbo].[FieldOfExpertise](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](255) NOT NULL,
	[IsActive] [bit] NULL,
	[IsDefault] [bit] NULL,
 CONSTRAINT [PK_FieldOfExpertise] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO


Alter Table Department
	Add FieldOfExpertiseId int;

Alter Table [Order]
	Add FieldOfExpertiseId int;

Alter Table [OrderOverview]
	Add FieldOfExpertiseId int;

Alter Table [OfferOrderOverview]
	Add FieldOfExpertiseId int;

Alter Table [Hour]
	Add FieldOfExpertiseId int;