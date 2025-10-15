-- Migration: B20250923_1637_add_additional_vat_fields_to_CustomerSaleType
-- Description: Add ShowAdditionalVatOnInvoice and AdditionalVATCurrencyId fields to CustomerSaleType table
-- Date: 2025-09-23

ALTER TABLE [CustomerSaleType]
  ADD
    ShowAdditionalVatOnInvoice BIT NULL,
    AdditionalVATCurrencyId INT NULL;