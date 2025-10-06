-- Create Invoice Turnover Summary table for dashboard performance optimization
-- This table stores pre-calculated turnover data to avoid complex calculations on every dashboard load

CREATE TABLE [dbo].[InvoiceTurnoverSummary] (
    [Id] INT IDENTITY(1,1) NOT NULL,
    [InvoiceId] INT NOT NULL,
    [InvoiceNumber] INT NULL,
    [CustomerId] INT NULL,
    [CustomerName] NVARCHAR(255) NULL,
    [CustomerGroupId] INT NULL,
    [CustomerGroupName] NVARCHAR(255) NULL,
    [CustomerIndustryId] INT NULL,
    [CustomerIndustryName] NVARCHAR(255) NULL,
    [InvoiceDate] DATETIME2 NULL,
    [InvoiceYear] INT NULL,
    [InvoiceMonth] INT NULL,
    [Currency] NVARCHAR(10) NULL,
    [CurrencyRate] DECIMAL(18,6) NULL,
    [SumExVat] DECIMAL(18,2) NULL,           -- Original currency amount
    [SumExVatNOK] DECIMAL(18,2) NULL,        -- Converted to NOK
    [Vat] DECIMAL(18,2) NULL,
    [VatRef] DECIMAL(18,2) NULL,             -- Absolute VAT value
    [TotalNOK] DECIMAL(18,2) NULL,           -- Total including VAT in NOK
    [RoundDown] DECIMAL(18,2) NULL,
    [InvoiceType] INT NULL,
    [DG] DECIMAL(18,2) NULL,                 -- DG Percentage
    [TotalCostNOK] DECIMAL(18,2) NULL,
    [TotalDBNOK] DECIMAL(18,2) NULL,         -- Total DB (Deckningsbidrag) in NOK
    [TotalDB] DECIMAL(18,2) NULL,            -- Total DB in original currency
    [InvoiceStatus] NVARCHAR(50) NULL,       -- Invoice status as string
    [IsCompleted] BIT NOT NULL DEFAULT 0,    -- Only completed invoices count for turnover
    [CreatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [UpdatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    
    CONSTRAINT [PK_InvoiceTurnoverSummary] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_InvoiceTurnoverSummary_Invoice] FOREIGN KEY ([InvoiceId]) REFERENCES [Invoice] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_InvoiceTurnoverSummary_Customer] FOREIGN KEY ([CustomerId]) REFERENCES [Customer] ([Id])
);

-- Create indexes for performance
CREATE NONCLUSTERED INDEX [IX_InvoiceTurnoverSummary_InvoiceId] 
ON [dbo].[InvoiceTurnoverSummary] ([InvoiceId]);

CREATE NONCLUSTERED INDEX [IX_InvoiceTurnoverSummary_CustomerId] 
ON [dbo].[InvoiceTurnoverSummary] ([CustomerId]);

CREATE NONCLUSTERED INDEX [IX_InvoiceTurnoverSummary_InvoiceDate] 
ON [dbo].[InvoiceTurnoverSummary] ([InvoiceDate]);

CREATE NONCLUSTERED INDEX [IX_InvoiceTurnoverSummary_YearMonth] 
ON [dbo].[InvoiceTurnoverSummary] ([InvoiceYear], [InvoiceMonth]);

CREATE NONCLUSTERED INDEX [IX_InvoiceTurnoverSummary_Dashboard] 
ON [dbo].[InvoiceTurnoverSummary] ([IsCompleted], [InvoiceYear], [InvoiceMonth])
INCLUDE ([SumExVatNOK], [TotalCostNOK], [TotalDBNOK], [Vat]);

-- Create unique constraint to prevent duplicates
CREATE UNIQUE NONCLUSTERED INDEX [IX_InvoiceTurnoverSummary_InvoiceId_Unique] 
ON [dbo].[InvoiceTurnoverSummary] ([InvoiceId]);
