-- Migration: Add IsSentWith365 and OutlookConversationId columns to MailSentHistory table
-- Date: 2025-08-07
-- Purpose: Track emails sent via Microsoft Graph API (Office 365) and Outlook conversation tracking

-- Add IsSentWith365 column
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[MailSentHistory]') AND name = 'IsSentWith365')
BEGIN
    ALTER TABLE [dbo].[MailSentHistory] 
    ADD [IsSentWith365] BIT NULL;
    
    PRINT 'Added IsSentWith365 column to MailSentHistory table';
END
ELSE
BEGIN
    PRINT 'IsSentWith365 column already exists in MailSentHistory table';
END

-- Add OutlookConversationId column
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[MailSentHistory]') AND name = 'OutlookConversationId')
BEGIN
    ALTER TABLE [dbo].[MailSentHistory] 
    ADD [OutlookConversationId] VARCHAR(255) NULL;
    
    PRINT 'Added OutlookConversationId column to MailSentHistory table';
END
ELSE
BEGIN
    PRINT 'OutlookConversationId column already exists in MailSentHistory table';
END

GO

-- Set default value for existing records (assuming they were sent via SMTP)
UPDATE [dbo].[MailSentHistory] 
SET [IsSentWith365] = 0 
WHERE [IsSentWith365] IS NULL;

PRINT 'Migration completed: IsSentWith365 and OutlookConversationId columns added to MailSentHistory table';

GO