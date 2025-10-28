-- Add DontSyncProject flag to TripletexSetting table
-- This flag allows customers to disable project syncing to Tripletex
-- When set to true, project syncing will be skipped
-- Default value is NULL (project sync enabled by default)

ALTER TABLE [dbo].[TripletexSetting] 
ADD [DontSyncProject] bit NULL
GO