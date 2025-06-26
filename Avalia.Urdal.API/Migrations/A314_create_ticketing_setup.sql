-- Ticket Table
CREATE TABLE [dbo].[Ticket] (
    [Id] INT IDENTITY(1,1) NOT NULL,
    [Number] INT NULL UNIQUE,
    [MailId] VARCHAR(255) NULL,
    [Subject] VARCHAR(500) NULL,
    [MailBoxEmail] VARCHAR(255) NULL,
    [MailboxId] INT NULL,
    [AssignedTo] int NULL,
    [AssignedTo_Group] int NULL,
    [Customer_Id] VARCHAR(255) NULL,
    [Status] INT NULL,
    [Priority] INT NULL,
    [Category_Id] INT NULL,
    [Tags] VARCHAR(MAX) NULL,
    [CreatedBy] int NULL,
    [ModifiedBy] int NULL,
    [HasUnread] BIT NULL,
    [LastMailFromCustomer] BIT NULL,
    [Is_Task] BIT NULL,
    [BodyPreview] VARCHAR(MAX) NULL,
    [FromEmail] VARCHAR(255) NULL,
    [HasAttachments] BIT NOT NULL DEFAULT(0),
    [MailBody] VARCHAR(MAX) NULL,
    [OutlookConversationId] VARCHAR(255) NULL,
    [UniqueOutlookConversationId] VARCHAR(255) NULL,
    [ToEmail] VARCHAR(255) NULL,
    [LastRepliedOn] DATETIME NULL,
    [StatusLastChangedAt] DATETIME NULL,
    [StatusLastChangedNotifiedAt] DATETIME NULL,
    [FromSupportForm] BIT NOT NULL DEFAULT(0),
    [CustomFieldsData] NVARCHAR(MAX) NULL,
    [LastReceviedMailId] NVARCHAR(MAX) NULL,
    [ModuleRelations] NVARCHAR(MAX) NULL,
    [Created_At] DATETIME NULL,
    [Modified_At] DATETIME NULL
  CONSTRAINT [PK_Ticket] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO

-- TicketStatus Table
CREATE TABLE [dbo].[TicketStatus] (
    [Id] INT IDENTITY(1,1) NOT NULL,
    [Name] VARCHAR(255) NOT NULL,
    [Position] INT NULL,
    [IsActive] BIT NOT NULL DEFAULT(0),
    [Color] VARCHAR(50) NULL,
    [IsDefault] BIT NULL,
    [IsOpen] BIT NULL,
    [CanClose] BIT NULL,
    [CanReopen] BIT NOT NULL DEFAULT(0),
    [CanReopenAllState] BIT NULL,
    [Send_Auto_Reply] BIT NOT NULL DEFAULT(0),
    [Auto_Reply] VARCHAR(MAX) NULL,
    [DaysToNotifyStatusNotChanged] INT,
    [AutoReplySubject] VARCHAR(255) NULL,
    [Created_At] DATETIME NULL,
    [Modified_At] DATETIME NULL
  CONSTRAINT [PK_TicketStatus] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO

-- TicketPriority Table
CREATE TABLE [dbo].[TicketPriority] (
    [Id] INT IDENTITY(1,1) NOT NULL,
    [Name] VARCHAR(255) NOT NULL,
    [Position] INT NULL,
    [IsActive] BIT NOT NULL DEFAULT(0),
    [Color] VARCHAR(50) NULL,
    [IsDefault] BIT NULL,
    [Created_At] DATETIME NULL,
    [Modified_At] DATETIME NULL
  CONSTRAINT [PK_TicketPriority] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO

-- TicketCategory Table
CREATE TABLE [dbo].[TicketCategory] (
    [Id] INT IDENTITY(1,1) NOT NULL,
    [Name] VARCHAR(255) NOT NULL,
    [Position] INT NULL,
    [IsActive] BIT NOT NULL DEFAULT(0),
    [IsDefault] BIT NULL,
    [Created_At] DATETIME NULL,
    [Modified_At] DATETIME NULL
  CONSTRAINT [PK_TicketCategory] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO

-- TicketComment Table
CREATE TABLE [dbo].[TicketComment] (
    [Id] INT IDENTITY(1,1) NOT NULL,
    [Updated_By] INT NULL,
    [Ticket_Id] INT NOT NULL,
    [Comment] VARCHAR(MAX) NULL,
    [Readonly] BIT NOT NULL DEFAULT(0),
    [Created_At] DATETIME NULL,
    [Modified_At] DATETIME NULL
  CONSTRAINT [PK_TicketComment] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO

-- TicketNote Table
CREATE TABLE [dbo].[TicketNote] (
    [Id] INT IDENTITY(1,1) NOT NULL,
    [Ticket_Id] INT NOT NULL,
    [User_Id] int NULL,
    [Note] VARCHAR(MAX) NULL,
    [Created_At] DATETIME NULL,
    [Modified_At] DATETIME NULL,
  CONSTRAINT [PK_TicketNote] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO

-- TicketHistory Table
CREATE TABLE [dbo].[TicketHistory] (
    [Id] INT IDENTITY(1,1) NOT NULL,
    [TicketId] INT NOT NULL,
    [Histories] NVARCHAR(MAX) NULL, -- JSON array of TicketHistoryInfo
    [Created_At] DATETIME NULL,
    [Modified_At] DATETIME NULL
  CONSTRAINT [PK_TicketHistory] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO

-- TicketCustomField Table
CREATE TABLE [dbo].[TicketCustomField] (
    [Id] INT IDENTITY(1,1) NOT NULL,
    [Tab_Order] INT NULL,
    [Name] VARCHAR(255) NOT NULL,
    [Label] VARCHAR(255) NULL,
    [Type] INT NOT NULL,
    [Placeholder] VARCHAR(255) NULL,
    [IsActive] BIT NOT NULL DEFAULT(0),
    [Is_Internal] BIT NOT NULL DEFAULT(0),
    [Validation] VARCHAR(255) NULL,
    [Default_Value] VARCHAR(255) NULL,
    [Columns] INT NULL,
    [ModuleId] VARCHAR(255) NULL,
    [Created_By] INT NULL,
    [Modified_By] INT NULL,
    [Created_At] DATETIME NULL,
    [Modified_At] DATETIME NULL,
  CONSTRAINT [PK_TicketCustomField] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO

-- TicketSupportForm Table
CREATE TABLE [dbo].[TicketSupportForm] (
    [Id] INT IDENTITY(1,1) NOT NULL,
    [Name] VARCHAR(255) NOT NULL,
    [IsActive] BIT NOT NULL DEFAULT(0),
    [IsPublished] VARCHAR(50) NULL,
    [CustomSuccessMessage] VARCHAR(500) NULL,
    [MailBoxId] VARCHAR(255) NULL,
    [Created_By] VARCHAR(255) NULL,
    [Modified_By] VARCHAR(255) NULL,
    [Created_UserName] VARCHAR(255) NULL,
    [Modified_UserName] VARCHAR(255) NULL,
    [IsIamRobotEnabled] BIT NOT NULL DEFAULT(0),
    [Created_At] DATETIME NULL,
    [Modified_At] DATETIME NULL
  CONSTRAINT [PK_TicketSupportForm] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO

-- TicketSupportFormField Table
CREATE TABLE [dbo].[TicketSupportFormField] (
    [Id] INT IDENTITY(1,1) NOT NULL,
    [TicketSupportFormId] INT NOT NULL,
    [Tab_Order] INT NULL,
    [Name] VARCHAR(255) NOT NULL,
    [Label] VARCHAR(255) NULL,
    [Type] INT NOT NULL,
    [Placeholder] VARCHAR(255) NULL,
    [IsActive] BIT NOT NULL DEFAULT(0),
    [Is_Internal] BIT NOT NULL DEFAULT(0),
    [Validation] VARCHAR(255) NULL,
    [Default_Value] VARCHAR(255) NULL,
    [Columns] INT,
    [Created_By] VARCHAR(255) NULL,
    [Modified_By] VARCHAR(255) NULL,
    [MappedFieldId] VARCHAR(255) NULL,
    [Created_At] DATETIME NULL,
    [Modified_At] DATETIME NULL
  CONSTRAINT [PK_TicketSupportFormField] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO

-- TicketReminder Table
CREATE TABLE [dbo].[TicketReminder] (
    [Id] INT IDENTITY(1,1) NOT NULL,
    [Created_By] VARCHAR(255) NULL,
    [Ticket_Id] INT NOT NULL,
    [Subject] VARCHAR(255) NULL,
    [Body] VARCHAR(MAX) NULL,
    [RemindAt] DATETIME NULL,
    [NotifyTo] NVARCHAR(MAX) NULL, -- JSON array of emails/user ids
    [HangfireJobId] VARCHAR(255) NULL,
    [Created_At] DATETIME NULL,
    [Modified_At] DATETIME NULL
  CONSTRAINT [PK_TicketReminder] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO 

-- TicketAutoAssignStatusSetting Table
CREATE TABLE [dbo].[TicketAutoAssignStatusSetting] (
    [Id] INT IDENTITY(1,1) NOT NULL,
    [EmailAddress] VARCHAR(255) NULL,
    [IsDomain] BIT NOT NULL DEFAULT(0),
    [StatusId] int NULL,
    [MustBeFromOrTo] VARCHAR(50) NULL,
    [Created_At] DATETIME NULL,
    [Modified_At] DATETIME NULL
  CONSTRAINT [PK_TicketAutoAssignStatusSetting] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO 

-- TicketAutoAssignUserSetting Table
CREATE TABLE [dbo].[TicketAutoAssignUserSetting] (
    [Id] INT IDENTITY(1,1) NOT NULL,
    [EmailAddress] VARCHAR(255) NULL,
    [IsDomain] BIT NOT NULL DEFAULT(0),
    [UserId] int NULL,
    [GroupId] int NULL,
    [MustBeFromOrTo] VARCHAR(50) NULL,
    [Created_At] DATETIME NULL,
    [Modified_At] DATETIME NULL
  CONSTRAINT [PK_TicketAutoAssignUserSetting] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO 

-- TicketCall Table
CREATE TABLE [dbo].[TicketCall] (
    [Id] INT IDENTITY(1,1) NOT NULL,
    [ModuleId] VARCHAR(255) NULL,
    [RecordId] VARCHAR(255) NULL,
    [Type] VARCHAR(50) NULL,
    [OutgoingStatus] VARCHAR(50) NULL,
    [StartTime] DATETIME NULL,
    [Duration] VARCHAR(50) NULL,
    [Owner] VARCHAR(255) NULL,
    [Subject] VARCHAR(255) NULL,
    [Description] VARCHAR(MAX) NULL,
    [TicketId] VARCHAR(255) NULL,
    [Created_By] VARCHAR(255) NULL,
    [Modified_By] VARCHAR(255) NULL,
    [Created_At] DATETIME NULL,
    [Modified_At] DATETIME NULL
  CONSTRAINT [PK_TicketCall] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO

-- TicketConfiguration Table
CREATE TABLE [dbo].[TicketConfiguration] (
    [Id] INT IDENTITY(1,1) NOT NULL,
    [TypeOfAuth] VARCHAR(50) NULL,
    [SubscriptionId] VARCHAR(255) NULL,
    [AccessToken] VARCHAR(MAX) NULL,
    [RefreshToken] VARCHAR(MAX) NULL,
    [UserName] VARCHAR(255) NULL,
    [Name] VARCHAR(255) NULL,
    [UserId] VARCHAR(255) NULL,
    [DoSync] BIT NOT NULL DEFAULT(0),
    [Accessible_To_Groups] NVARCHAR(MAX) NULL, -- JSON array of group ids
    [DontSendAutoReply] BIT NOT NULL DEFAULT(0),
    [DontSendNotification] BIT NOT NULL DEFAULT(0),
    [AccessTokenExpiresAt] DATETIME NULL,
    [RefreshTokenValidFrom] DATETIME NULL,
    [GraphWebHookRenewAt] DATETIME NULL,
    [Created_At] DATETIME NULL,
    [Modified_At] DATETIME NULL
  CONSTRAINT [PK_TicketConfiguration] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO

-- OutlookObjectReference Table
CREATE TABLE [dbo].[OutlookObjectReference] (
    [Id] INT IDENTITY(1,1) NOT NULL,
    [ModuleId] VARCHAR(255) NULL,
    [RecordId] VARCHAR(255) NULL,
    [OutlookId] VARCHAR(255) NULL,
    [Created_By] VARCHAR(255) NULL,
    [Modified_By] VARCHAR(255) NULL,
    [Created_At] DATETIME NULL,
    [Modified_At] DATETIME NULL
  CONSTRAINT [PK_OutlookObjectReference] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO

CREATE TABLE MailConfiguration (
    Id INT IDENTITY(1,1)  NOT NULL,
    Name NVARCHAR(255),
    Host NVARCHAR(255),
    Port INT,
    UseSsl BIT,
    UserName NVARCHAR(255),
    Password NVARCHAR(255),
    DoSync BIT,
    SyncFrom DATETIME,
    LastSynced DATETIME,
    Signature NVARCHAR(MAX),
    Accessible_To_Groups NVARCHAR(MAX),
    DontSendAutoReply BIT,
    TypeOfAuth NVARCHAR(255),
    DontSendNotification BIT,
    SubscriptionId NVARCHAR(255),
    AccessToken NVARCHAR(MAX),
    RefreshToken NVARCHAR(MAX),
    UserId NVARCHAR(255),
    AccessTokenExpiresAt DATETIME,
    RefreshTokenValidFrom DATETIME,
    GraphWebHookRenewAt DATETIME,
    ForceRenewWebHook_2 BIT,
    IsDefault BIT,
    Created_At DATETIME,
    Modified_At DATETIME,
  CONSTRAINT [PK_MailConfiguration] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO


CREATE TABLE [dbo].[MailAttachment] (
    [Id] INT IDENTITY(1,1) NOT NULL,
    [MailId] VARCHAR(255) NULL,
    [FilePath] VARCHAR(255) NULL,
    [OriginalFileName] VARCHAR(255) NULL,
    [Extension] VARCHAR(50) NULL,
    [SharePointId] VARCHAR(255) NULL,
    [SharePointUrl] VARCHAR(255) NULL,
    [AzureSharePath] VARCHAR(255) NULL,
    [Created_At] DATETIME NULL,
    [Modified_At] DATETIME NULL
  CONSTRAINT [PK_MailAttachment] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO

-- MergedMail Table
CREATE TABLE [dbo].[MergedMail] (
    [Id] INT IDENTITY(1,1) NOT NULL,
    [MailId] VARCHAR(255) NULL,
    [MergedMails] VARCHAR(MAX) NULL,
    [Created_At] DATETIME NULL,
    [Modified_At] DATETIME NULL
  CONSTRAINT [PK_MergedMail] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO

-- Mail Table
CREATE TABLE [dbo].[Mail] (
    [Id] INT IDENTITY(1,1) NOT NULL,
    [MailId] VARCHAR(255) NOT NULL,
    [Subject] VARCHAR(500) NULL,
    [MailFrom] VARCHAR(255) NULL,
    [MailTo] VARCHAR(255) NULL,
    [MailCc] VARCHAR(255) NULL,
    [MailBcc] VARCHAR(255) NULL,
    [Body] VARCHAR(MAX) NULL,
    [DateTime] DATETIME NULL,
    [MailReferences] VARCHAR(255) NULL,
    [FirstReferenceMailId] VARCHAR(255) NULL,
    [MailboxId] INT NULL,
    [UniqueId] VARCHAR(255) NULL,
    [Created_At] DATETIME NULL,
    [Modified_At] DATETIME NULL
  CONSTRAINT [PK_Mail] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO

CREATE TABLE [dbo].[RestrictedMail] (
    [Id] INT IDENTITY(1,1) NOT NULL,
    [Mail_Address] VARCHAR(255) NOT NULL,
    [Check_For_Domain] BIT NULL,
    [Created_At] DATETIME NULL,
    [Modified_At] DATETIME NULL,
    CONSTRAINT [PK_RestrictedMail] PRIMARY KEY CLUSTERED 
    (
        [Id] ASC
    ) WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO

CREATE TABLE [dbo].[NotificationMail] (
    [Id] INT IDENTITY(1,1) NOT NULL,
    [MailId] VARCHAR(255) NULL,
    [DateTime] DATETIME NULL,
    [Created_At] DATETIME NULL,
    [Modified_At] DATETIME NULL
    CONSTRAINT [PK_NotificationMail] PRIMARY KEY CLUSTERED 
    (
        [Id] ASC
    ) WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO

CREATE TABLE [dbo].[EmailAccount] (
    [Id] INT IDENTITY(1,1) NOT NULL,
    [Name] NVARCHAR(255) NULL,
    [EmailAddress] NVARCHAR(255) NOT NULL,
    [Created_At] DATETIME NULL,
    [Modified_At] DATETIME NULL
    CONSTRAINT [PK_EmailAccount] PRIMARY KEY CLUSTERED 
    (
        [Id] ASC
    ) WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO 

ALTER TABLE SystemConfiguration 
    ADD 
        TicketTerm VARCHAR(255),
        SyncInterval INT;

GO

ALTER TABLE [User] 
    ADD 
        SendMailNotification BIT;

GO

INSERT [dbo].[WebPage] ([Name_EN], [Name_NO], [Name_PO], [Name_SW], [IsEnabled], [Path], [ModuleId], [Url], [Icon], [Order_No], [Is_Mobile_Page], [Parent_Id], [Is_Setting_Page]) 
VALUES (N'Tickets', N'Saker', N'Tickets', N'Tickets', 1, N'/tickets', N'Tickets', NULL, N'mdi-palette-swatch', 5, 0, 0, 0)

GO

DECLARE @TicketMenuId TABLE (Id INT);

INSERT [dbo].[WebPage] ([Name_EN], [Name_NO], [Name_PO], [Name_SW], [IsEnabled], [Path], [ModuleId], [Url], [Icon], [Order_No], [Is_Mobile_Page], [Parent_Id], [Is_Setting_Page]) 
OUTPUT INSERTED.Id INTO @TicketMenuId(Id)
VALUES (N'Tickets', N'Saker', N'Tickets', N'Tickets', 1, NULL, N'Tickets', NULL, N'mdi-palette-swatch', 27, 0, 0, 1)

INSERT [dbo].[WebPage] ([Name_EN], [Name_NO], [Name_PO], [Name_SW], [IsEnabled], [Path], [ModuleId], [Url], [Icon], [Order_No], [Is_Mobile_Page], [Parent_Id], [Is_Setting_Page]) 
VALUES (N'Mail configuration', N'Mail configuration', N'Mail configuration', N'Mail configuration', 1, N'/mail_configuration', NULL, NULL, N'mdi-email-plus-outline', 28, 0, (SELECT Id FROM @TicketMenuId), 1)

INSERT [dbo].[WebPage] ([Name_EN], [Name_NO], [Name_PO], [Name_SW], [IsEnabled], [Path], [ModuleId], [Url], [Icon], [Order_No], [Is_Mobile_Page], [Parent_Id], [Is_Setting_Page]) 
VALUES (N'Mail address filter', N'Mail address filter', N'Mail address filter', N'Mail address filter', 1, N'/mailaddressfilter', NULL, NULL, N'mdi-email-search-outline', 28, 0, (SELECT Id FROM @TicketMenuId), 1)

INSERT [dbo].[WebPage] ([Name_EN], [Name_NO], [Name_PO], [Name_SW], [IsEnabled], [Path], [ModuleId], [Url], [Icon], [Order_No], [Is_Mobile_Page], [Parent_Id], [Is_Setting_Page]) 
VALUES (N'Ticket status', N'Ticket status', N'Ticket status', N'Ticket status', 1, N'/ticketstatus', NULL, NULL, N'mdi-list-status', 29, 0, (SELECT Id FROM @TicketMenuId), 1)

INSERT [dbo].[WebPage] ([Name_EN], [Name_NO], [Name_PO], [Name_SW], [IsEnabled], [Path], [ModuleId], [Url], [Icon], [Order_No], [Is_Mobile_Page], [Parent_Id], [Is_Setting_Page]) 
VALUES (N'Ticket categories', N'Ticket categories', N'Ticket categories', N'Ticket categories', 1, N'/ticketcategories', NULL, NULL, N'mdi-filter-variant-plus', 30, 0, (SELECT Id FROM @TicketMenuId), 1)

INSERT [dbo].[WebPage] ([Name_EN], [Name_NO], [Name_PO], [Name_SW], [IsEnabled], [Path], [ModuleId], [Url], [Icon], [Order_No], [Is_Mobile_Page], [Parent_Id], [Is_Setting_Page]) 
VALUES (N'Ticket categories', N'Ticket categories', N'Ticket categories', N'Ticket categories', 1, N'/ticketcategories', NULL, NULL, N'mdi-filter-variant-plus', 31, 0, (SELECT Id FROM @TicketMenuId), 1)

INSERT [dbo].[WebPage] ([Name_EN], [Name_NO], [Name_PO], [Name_SW], [IsEnabled], [Path], [ModuleId], [Url], [Icon], [Order_No], [Is_Mobile_Page], [Parent_Id], [Is_Setting_Page]) 
VALUES (N'Ticket priority', N'Ticket priority', N'Ticket priority', N'Ticket priority', 1, N'/ticketpriority', NULL, NULL, N'mdi-priority-high', 32, 0, (SELECT Id FROM @TicketMenuId), 1)

INSERT [dbo].[WebPage] ([Name_EN], [Name_NO], [Name_PO], [Name_SW], [IsEnabled], [Path], [ModuleId], [Url], [Icon], [Order_No], [Is_Mobile_Page], [Parent_Id], [Is_Setting_Page]) 
VALUES (N'Ticket advanced', N'Ticket advanced', N'Ticket advanced', N'Ticket advanced', 1, N'/advanced-tickets', NULL, NULL, N'mdi-email-fast-outline', 33, 0, (SELECT Id FROM @TicketMenuId), 1)

GO

INSERT INTO [dbo].[ProcedureMigrations]
           ([ProcedureName] ,[IsExecuted]) VALUES ('P_PaginateTickets.sql' ,0)
GO

ALTER TABLE [Order] 
    ADD 
        TicketId int;

GO

ALTER TABLE [Offer] 
    ADD 
        TicketId int;

GO