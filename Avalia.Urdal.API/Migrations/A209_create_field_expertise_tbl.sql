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




INSERT INTO WebPage (Name_EN, Name_NO, IsEnabled, Path, Icon,  Order_No, Is_Mobile_Page, 
		Parent_Id, Is_Setting_Page, TranslationKey, Name_PO, Name_SW, ModuleId)
		VALUES ('Field of expertise', 'Fag', 1, '/field_of_expertises', 'mdi-land-fields', 45, 0, 
		(Select top 1 Parent_Id from WebPage Where Path = '/expertise_type'), 1, 'user.fieldOfExpertise', 'Field of expertise', 'Field of expertise', 'FieldOfExpertise');