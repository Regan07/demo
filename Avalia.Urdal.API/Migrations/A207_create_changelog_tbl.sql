-- Check if the table exists and drop it if it does
IF OBJECT_ID('dbo.ChangeLog', 'U') IS NOT NULL
BEGIN
    DROP TABLE dbo.ChangeLog;
END
GO

-- testing env already has ChangeLog taBLE

-- Create the new table
CREATE TABLE [dbo].[ChangeLog](
    [ChangeID] [int] IDENTITY(1,1) NOT NULL,
    [TableName] [nvarchar](255) NULL,
	[OperationType] [char](1) NULL,
    [PrimaryKeyValue] [int] NULL,
    [ChangeTimestamp] [datetime] NULL,
    [Processed] [bit] NULL,
    [Purpose] [varchar](80) NULL,
PRIMARY KEY CLUSTERED 
(
    [ChangeID] ASC
)WITH (
    PAD_INDEX = OFF, 
    STATISTICS_NORECOMPUTE = OFF, 
    IGNORE_DUP_KEY = OFF, 
    ALLOW_ROW_LOCKS = ON, 
    ALLOW_PAGE_LOCKS = ON, 
    OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF
) ON [PRIMARY]
) ON [PRIMARY]
GO