ALTER TABLE [dbo].[DuettConfiguration]
ADD [StatusToSetOnOrderCreation] NVARCHAR(50) NULL;

GO

UPDATE [dbo].[DuettConfiguration] 
SET [StatusToSetOnOrderCreation] = 'orderReadyToSend'
WHERE [StatusToSetOnOrderCreation] IS NULL;