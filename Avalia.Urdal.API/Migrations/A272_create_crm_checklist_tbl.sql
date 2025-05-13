CREATE TABLE [dbo].[CustomerChecklist](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Checklist_Id] [varchar](50) NOT NULL,
	[Name] [varchar](255) NULL,
	[Form_Id] [varchar](50) NULL,
	[Updated_On] [datetime] NULL,
	[Updated_By] [int] NULL,
	[Status] [int] NULL,
	[SharePoint_Id] [varchar](100) NULL,
	[IncludeFillAndDrain] [bit] NULL,
	[Checklist_Template_Id] [int] NULL,
	[NameEdited] [bit] NULL,
	[AzureSharePath] [varchar](2000) NULL,
	[Is_Approved] [bit] NULL,
	[Created_By] [int] NULL,
	[Created_On] [datetime] NULL,
	[HasOpenDeviation] [bit] NULL,
	[ChecklistProgressPercentage] [decimal](8, 4) NULL,
	MachineServiceRadioStatus VARCHAR(25),
	[DeviationId] [int] NULL,
 CONSTRAINT [PK_CustomerChecklist] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO

INSERT [dbo].[ListConfiguration] ([VisibleColumns], [Module]) VALUES (N'["modifiedname", "order_data", "equipment_data", "offer_data", "machineserviceradiostatus", "created_by_initial", "created_on", "drainfill_fillqty", "drainfill_drainqty", "user_initial_1", "drainfill_certificatenumber", "initials", "updated_on", "hasopendeviation", "checklistprogresspercentage", "status_actions", "equipment_number", "actions"]
', N'customerchecklists');

GO

INSERT INTO [dbo].[ProcedureMigrations]
           ([ProcedureName] ,[IsExecuted]) VALUES ('P_PaginateModuleChecklists.sql' ,0);

Go

INSERT [dbo].[DefaultMailContent] ([Action], [Content]) VALUES (N'customer_checklists_email', CONCAT('<br> Med vennlig hilsen <br> ', (Select Top(1) CommonSetting.PartyName from CommonSetting)))

GO