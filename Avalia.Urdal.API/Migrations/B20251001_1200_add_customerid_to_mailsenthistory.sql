-- Migration: Add CustomerId field to MailSentHistory table
-- Date: 2025-10-01 12:00
-- Description: Adds CustomerId int nullable field to track which customer the mail was sent for

ALTER TABLE MailSentHistory 
ADD CustomerId int NULL
GO

-- Add foreign key constraint to Customer table if needed (optional)
-- ALTER TABLE MailSentHistory
-- ADD CONSTRAINT FK_MailSentHistory_Customer 
-- FOREIGN KEY (CustomerId) REFERENCES Customer(Id)
-- GO