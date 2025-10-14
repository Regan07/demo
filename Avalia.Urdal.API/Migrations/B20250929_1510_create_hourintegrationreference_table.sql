-- Create HourIntegrationReference table for storing hour-PowerOffice mapping
CREATE TABLE [dbo].[HourIntegrationReference](
    [Id] [int] IDENTITY(1,1) NOT NULL,
    [HourId] [int] NOT NULL,
    [PowerOfficeId] [varchar](100) NULL,
    [CreatedOn] [datetime] NULL DEFAULT GETDATE(),
    [UpdatedOn] [datetime] NULL,
 CONSTRAINT [PK_HourIntegrationReference] PRIMARY KEY CLUSTERED 
(
    [Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO

-- Create index on HourId for faster lookups
CREATE NONCLUSTERED INDEX [IX_HourIntegrationReference_HourId] ON [dbo].[HourIntegrationReference]
(
    [HourId] ASC
) ON [PRIMARY]

GO