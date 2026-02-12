IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES 
               WHERE TABLE_SCHEMA = 'dbo' 
               AND TABLE_NAME = 'SystemCertificate')
BEGIN
CREATE TABLE [dbo].[SystemCertificate](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[CaseBusiness] varchar(255),
	[CaseBusinessDepartment] varchar(255),
	[CertificationBody] varchar(255),
	[CertificateCategory] varchar(255),
	[CertificateNumber] varchar(255),
	[CertificateLogo] varchar(MAX),
	[Certificate_Info] varchar(255),
	[IsDefault] bit
 CONSTRAINT [PK_SystemCertificate] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

END

GO

-- Add new column
ALTER TABLE [CheckList] ADD CertificateId INT;

GO

-- Add new column
ALTER TABLE [CheckList] ADD CertificateId INT;

GO

-- DECLARE @NewCertificate TABLE (Id INT);

--INSERT INTO [dbo].[SystemCertificate] 
--([CaseBusiness], [CaseBusinessDepartment], [CertificationBody], [CertificateCategory], [CertificateNumber], [CertificateLogo], [Certificate_Info], [IsDefault])
--OUTPUT INSERTED.Id INTO @NewCertificate(Id)
--VALUES (
--    (SELECT TOP (1) CaseBusiness FROM CommonSetting),
--    (SELECT TOP (1) CaseBusinessDepartment FROM CommonSetting),
--    (SELECT TOP (1) CertificationBody FROM CommonSetting),
--    (SELECT TOP (1) CertificateCategory FROM CommonSetting),
--    (SELECT TOP (1) CertificateNumber FROM CommonSetting),
--    (SELECT TOP (1) Certification_Logo FROM SystemConfiguration),
--    (SELECT TOP (1) Certificate_Info FROM SystemConfiguration),
--    1
--);

-- Use the inserted ID to update CheckList
-- UPDATE [CheckList] SET CertificateId = (SELECT Id FROM @NewCertificate) WHERE IsMachineServiceChecklist = 1;

GO
--DROP Existing fields!
ALTER TABLE [CommonSetting] DROP COLUMN CaseBusiness;
GO

ALTER TABLE [CommonSetting] DROP COLUMN CaseBusinessDepartment;
GO

ALTER TABLE [CommonSetting] DROP COLUMN CertificationBody;
GO

ALTER TABLE [CommonSetting] DROP COLUMN CertificateCategory;
GO

ALTER TABLE [CommonSetting] DROP COLUMN CertificateNumber;
GO

ALTER TABLE [SystemConfiguration] DROP COLUMN Certification_Logo;
GO

ALTER TABLE [SystemConfiguration] DROP COLUMN Certificate_Info;
GO

INSERT [dbo].[WebPage] ([Name_EN], [Name_NO], [IsEnabled], [Path], [ModuleId], [Url], [Icon], [Order_No], [Is_Mobile_Page], [Parent_Id], [Is_Setting_Page]) VALUES (N'System certification', N'System certification', 1, N'/system_certificate', NULL, NULL, N'mdi-certificate', 57, 0, (select Parent_Id from [WebPage] where Path = '/system_config'), 1)

GO

INSERT INTO [dbo].[ProcedureMigrations]
           ([ProcedureName] ,[IsExecuted]) VALUES ('P_PaginateModuleChecklists.sql' ,0);