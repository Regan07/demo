CREATE TABLE [dbo].[ChecklistDefault](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](255) NOT NULL,
	[IsActive] [bit] NULL,
	[IsDefault] [bit] NULL,
 CONSTRAINT [PK_ChecklistDefault] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]


Alter table Checklist
Add
	ChecklistDefaultId int;


INSERT INTO [dbo].[WebPage]
           ([Name_EN]
           ,[Name_NO]
           ,[IsEnabled]
           ,[Path]
           ,[ModuleId]
           ,[Url]
           ,[Icon]
           ,[Order_No]
           ,[Is_Mobile_Page]
           ,[Parent_Id]
           ,[Is_Setting_Page])
     VALUES
           ('Checklist defaults'
           ,'Sjekkliste standard'
           ,1
           ,'/checklist_defaults'
           ,null
           ,null
           ,'mdi-playlist-check'
           ,29
           ,0
           ,99
           ,1)