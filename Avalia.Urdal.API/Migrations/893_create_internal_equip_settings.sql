CREATE TABLE [dbo].[InternalEquipmentCategory](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](max) NULL,
	[IsActive] [bit] NULL,
	[IsDefault] [bit] NULL,
 CONSTRAINT [PK_InternalEquipmentCategory] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO

CREATE TABLE [dbo].[InternalEquipmentType](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](255) NOT NULL,
	[IsActive] [bit] NULL,
	[IsDefault] [bit] NULL,
	[Position] [int] NULL,
	[InternalCategoryId] [int] NULL,
 CONSTRAINT [PK_InternalEquipmentType] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO

CREATE TABLE [dbo].[InternalEquipmentFabricate](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](255) NOT NULL,
	[IsActive] [bit] NULL,
	[IsDefault] [bit] NULL,
	[Position] [int] NULL,
 CONSTRAINT [PK_InternalEquipmentFabricate] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO

CREATE TABLE [dbo].[InternalEquipmentModel](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](255) NOT NULL,
	[IsActive] [bit] NULL,
	[IsDefault] [bit] NULL,
	[Position] [int] NULL,
	[InternalFabricateId] [int] NULL,
 CONSTRAINT [PK_InternalEquipmentModel] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO



INSERT INTO [dbo].[WebPage]
           ([Name_EN]
           ,[Name_NO]
           ,[IsEnabled]
           ,[Icon]
		   ,[ModuleId]
           ,[Order_No]
           ,[Is_Mobile_Page]
           ,[Parent_Id]
           ,[Is_Setting_Page]
           ,[Name_PO]
           ,[Name_SW])
     VALUES
           ('Internal equipment'
           ,'Internal equipment'
           ,1
           ,'mdi-dresser'
		   ,'internalequipment_setting'
           ,35
           ,0
           ,0
           ,1
           ,'Internal equipment'
           ,'Internal equipment')

GO

INSERT INTO [dbo].[WebPage]
           ([Name_EN] ,[Name_NO]  ,[IsEnabled] ,[Path] ,[Icon] ,[ModuleId] ,[Order_No] ,[Is_Mobile_Page] ,[Parent_Id] ,[Is_Setting_Page] ,[Name_PO] ,[Name_SW])
     VALUES
           ('Internal equipment category' ,'Internal equipment category' ,1 ,'/internalmachinecategories' ,'mdi-family-tree' ,'internal_equipment_category' ,35 ,0 
		   ,(select Id from WebPage where ModuleId = 'internalequipment_setting')
           ,1
           ,'Internal equipment category'
           ,'Internal equipment category')
GO

INSERT INTO [dbo].[WebPage]
           ([Name_EN] ,[Name_NO]  ,[IsEnabled] ,[Path] ,[Icon] ,[ModuleId] ,[Order_No] ,[Is_Mobile_Page] ,[Parent_Id] ,[Is_Setting_Page] ,[Name_PO] ,[Name_SW])
     VALUES
           ('Internal equipment type' ,'Internal equipment type' , 1 ,'/internal_equipmenttypes' ,'mdi-file-tree' ,'internal_equipment_type' ,36 ,0 
		   ,(select Id from WebPage where ModuleId = 'internalequipment_setting')
           ,1
           ,'Internal equipment type'
           ,'Internal equipment type')
GO

INSERT INTO [dbo].[WebPage]
           ([Name_EN] ,[Name_NO]  ,[IsEnabled] ,[Path] ,[Icon] ,[ModuleId] ,[Order_No] ,[Is_Mobile_Page] ,[Parent_Id] ,[Is_Setting_Page] ,[Name_PO] ,[Name_SW])
     VALUES
           ('Internal equipment fabricate' ,'Internal equipment fabricate' , 1 ,'/internal_equipmentfabricate' ,'mdi-view-dashboard-variant' ,'internal_equipment_fabricate' ,37 ,0 
		   ,(select Id from WebPage where ModuleId = 'internalequipment_setting')
           ,1
           ,'Internal equipment fabricate'
           ,'Internal equipment fabricate')
GO

INSERT INTO [dbo].[WebPage]
           ([Name_EN] ,[Name_NO]  ,[IsEnabled] ,[Path] ,[Icon] ,[ModuleId] ,[Order_No] ,[Is_Mobile_Page] ,[Parent_Id] ,[Is_Setting_Page] ,[Name_PO] ,[Name_SW])
     VALUES
           ('Internal equipment model' ,'Internal equipment model' , 1 ,'/internal_equipmentmodel' ,'mdi-globe-model' ,'internal_equipment_fabricate' ,38 ,0 
		   ,(select Id from WebPage where ModuleId = 'internalequipment_setting')
           ,1
           ,'Internal equipment model'
           ,'Internal equipment model')
GO

