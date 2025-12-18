-- Add DoReverseStock field to Invoice table for controlling stock reversal on credit notes
ALTER TABLE [dbo].[Invoice]
ADD [DoReverseStock] BIT NULL;
