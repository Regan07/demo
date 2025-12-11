-- Add ProjectLastRowVersion field to DuettConfiguration table for tracking Duett project sync
ALTER TABLE [dbo].[DuettConfiguration]
ADD [ProjectLastRowVersion] BIGINT NULL;
