-- Migration: Add InsuranceInvoicingEnabled flag to SystemConfiguration table
-- Date: 2026-02-25
-- Description: Adds a flag to activate insurance invoicing feature (split invoice between insurance company and customer)

IF NOT EXISTS (
    SELECT 1 FROM sys.columns
    WHERE object_id = OBJECT_ID(N'[dbo].[SystemConfiguration]')
      AND name = N'InsuranceInvoicingEnabled'
)
BEGIN
    ALTER TABLE [dbo].[SystemConfiguration]
    ADD [InsuranceInvoicingEnabled] BIT NULL;
END
