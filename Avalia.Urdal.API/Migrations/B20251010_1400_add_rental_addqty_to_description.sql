-- Add AddQtyToDescription column to RentalSettings table
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[RentalSettings]') AND name = 'AddQtyToDescription')
BEGIN
    ALTER TABLE [dbo].[RentalSettings]
    ADD [AddQtyToDescription] [bit] NULL
END
GO
