-- Migration: Add Qty to ServiceContractFixedPriceAgreement table

ALTER TABLE [dbo].[ServiceContractFixedPriceAgreement] 
    ADD [Qty] decimal(18, 2) NULL;

GO

UPDATE [ServiceContractFixedPriceAgreement] SET [Qty] = 1