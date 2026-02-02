-- Create WebhookConfiguration table
CREATE TABLE [dbo].[WebhookConfiguration](
    [Id] [int] IDENTITY(1,1) NOT NULL,
    [Name] [nvarchar](200) NOT NULL,
    [ApiUrl] [nvarchar](1000) NOT NULL,
    [AuthHeaderKey] [nvarchar](100) NULL,
    [AuthHeaderValue] [nvarchar](500) NULL,
    [Module] [nvarchar](50) NOT NULL,
    [Events] [nvarchar](100) NOT NULL,
    [IsActive] [bit] NOT NULL DEFAULT(1),
    [RetryCount] [int] NOT NULL DEFAULT(3),
    [TimeoutSeconds] [int] NOT NULL DEFAULT(30),
    [CreatedBy] [int] NULL,
    [CreatedDate] [datetime] NULL,
    [ModifiedBy] [int] NULL,
    [ModifiedDate] [datetime] NULL,
    CONSTRAINT [PK_WebhookConfiguration] PRIMARY KEY CLUSTERED ([Id] ASC)
) ON [PRIMARY]
GO

-- Create WebhookLog table
CREATE TABLE [dbo].[WebhookLog](
    [Id] [int] IDENTITY(1,1) NOT NULL,
    [WebhookConfigurationId] [int] NOT NULL,
    [Module] [nvarchar](50) NOT NULL,
    [Event] [nvarchar](20) NOT NULL,
    [EntityId] [int] NOT NULL,
    [RequestPayload] [nvarchar](max) NULL,
    [ResponseStatus] [int] NULL,
    [ResponseBody] [nvarchar](max) NULL,
    [ErrorMessage] [nvarchar](max) NULL,
    [TriggeredAt] [datetime] NOT NULL,
    [CompletedAt] [datetime] NULL,
    [IsSuccess] [bit] NOT NULL DEFAULT(0),
    [AttemptNumber] [int] NOT NULL DEFAULT(1),
    CONSTRAINT [PK_WebhookLog] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_WebhookLog_WebhookConfiguration] FOREIGN KEY([WebhookConfigurationId])
        REFERENCES [dbo].[WebhookConfiguration] ([Id]) ON DELETE CASCADE
) ON [PRIMARY]
GO

-- Create indexes for better query performance
CREATE NONCLUSTERED INDEX [IX_WebhookConfiguration_Module_IsActive] 
ON [dbo].[WebhookConfiguration] ([Module], [IsActive])
GO

CREATE NONCLUSTERED INDEX [IX_WebhookLog_WebhookConfigurationId_TriggeredAt] 
ON [dbo].[WebhookLog] ([WebhookConfigurationId], [TriggeredAt] DESC)
GO

CREATE NONCLUSTERED INDEX [IX_WebhookLog_IsSuccess_Module] 
ON [dbo].[WebhookLog] ([IsSuccess], [Module])
GO
