/* Create Department Table */
CREATE TABLE [dbo].[Department](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](255) NOT NULL,
	[IsActive] [bit] NULL,
	[IsDefault] [bit] NULL,
 CONSTRAINT [PK_Department] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO

/* Add Department Id to User table */
Alter table [User]
Add
	DepartmentId int

Go

/* Add Department Ids to Warehouse table */
Alter table [Warehouse]
Add
	DepartmentIds varchar(max)
Go

/* Insert Departments Settings */

INSERT INTO [dbo].[WebPage]
           ([Name_EN]
           ,[Name_NO]
           ,[Name_PO]
           ,[Name_SW]
           ,[TranslationKey]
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
           ('Departments'
           ,'Departments'
           ,'Departments'
           ,'Departments'
           ,'layout.departments'
           ,1
           ,'/departments'
           ,null
           ,null
           ,'mdi-office-building'
           ,(Select (Order_No + 1) from WebPage WHere Is_Setting_Page = 1 AND [Path] = '/userrole')
           ,0
           ,0
           ,1)
Go
