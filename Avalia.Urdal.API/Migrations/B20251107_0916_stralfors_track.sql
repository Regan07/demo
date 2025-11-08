ALTER TABLE [InvoiceActivity]
  ADD StralforsSent bit NULL, StralforsTrackFileId int NULL, StralforsChannelName varchar(500) NULL, StralforsStatus varchar(500) NULL;

GO

UPDATE [InvoiceActivity]
  SET StralforsSent = 1
  WHERE MailStatus = 'EHF Sent' AND Type IN (10, 11, 12);

GO

UPDATE [InvoiceActivity]
  SET MailStatus = NULL
  WHERE MailStatus IN ('EHF Sent', 'EHF Failed') AND Type IN (10, 11, 12);