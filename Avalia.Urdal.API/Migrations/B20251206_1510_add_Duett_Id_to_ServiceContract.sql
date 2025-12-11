-- Add Duett_Id field to ServiceContract table for tracking Duett project sync
ALTER TABLE [dbo].[ServiceContract]
ADD [Duett_Id] BIGINT NULL;
