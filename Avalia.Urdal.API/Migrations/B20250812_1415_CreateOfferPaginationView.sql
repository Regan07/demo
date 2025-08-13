-- Migration: Create OfferPaginationView materialized view table
-- Date: 2025-08-13
-- Description: Creates a materialized view table for offer pagination performance optimization
-- Drop the table if it already exists
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[OfferPaginationView]') AND type in (N'U'))
BEGIN
    DROP TABLE [dbo].[OfferPaginationView];
END


IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[OfferPaginationView]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[OfferPaginationView] (
        [OfferId] [int] NOT NULL,
        [Number] [nvarchar](50) NULL,
        [Name] [nvarchar](500) NULL,
        [StartDate] [datetime] NULL,
        [EndDate] [datetime] NULL,
        [Customer_Id] [int] NULL,
        [CustomerName] [nvarchar](500) NULL,
        [LeadId] [int] NULL,
        [LeadName] [nvarchar](500) NULL,
        [ProjectLead_Id] [int] NULL,
        [ProjectLead_Name] [nvarchar](500) NULL,
        [OurReference_Id] [int] NULL,
        [OurReference_Name] [nvarchar](500) NULL,
        [Description] [nvarchar](max) NULL,
        [Status] [int] NULL,
        [Status_Name] [nvarchar](100) NULL,
        [Status_Color] [nvarchar](20) NULL,
        [Type] [int] NULL,
        [Type_Name] [nvarchar](100) NULL,
        [ParentOrderId] [int] NULL,
        [Parent_OrderNumber] [nvarchar](50) NULL,
        [ChildOrderId] [int] NULL,
        [Child_OrderNumber] [nvarchar](50) NULL,
        [DeliveryTime] [int] NULL,
        [DeliveryTerm] [nvarchar](100) NULL,
        [InvoiceCurrencyId] [int] NULL,
        [ServiceContractId] [int] NULL,
        [Equipment_Id] [int] NULL,
        [Equipment_Fabricate_Id] [int] NULL,
        [Equipment_Model_Id] [int] NULL,
        [Equipment_Serial_Number] [nvarchar](100) NULL,
        [Equipment_Fabricate_Name] [nvarchar](200) NULL,
        [Equipment_Model_Name] [nvarchar](200) NULL,
        [Buildings] [nvarchar](max) NULL,
        [Total_Ex_Vat] [decimal](18, 2) NULL,
        [Total_Incl_Vat] [decimal](18, 2) NULL,
        [Total_Cost] [decimal](18, 2) NULL,
        [Total_Invoiced_Cost] [decimal](18, 2) NULL,
        [Created_On] [datetime] NULL,
        [UpdatedAt] [datetime] NOT NULL DEFAULT GETDATE(),
        
        CONSTRAINT [PK_OfferPaginationView] PRIMARY KEY CLUSTERED ([OfferId] ASC)
    );

    -- Create indexes for better performance
    CREATE NONCLUSTERED INDEX [IX_OfferPaginationView_Customer] ON [dbo].[OfferPaginationView] ([Customer_Id]);
    CREATE NONCLUSTERED INDEX [IX_OfferPaginationView_Lead] ON [dbo].[OfferPaginationView] ([LeadId]);
    CREATE NONCLUSTERED INDEX [IX_OfferPaginationView_Status] ON [dbo].[OfferPaginationView] ([Status]);
    CREATE NONCLUSTERED INDEX [IX_OfferPaginationView_Type] ON [dbo].[OfferPaginationView] ([Type]);
    CREATE NONCLUSTERED INDEX [IX_OfferPaginationView_ProjectLead] ON [dbo].[OfferPaginationView] ([ProjectLead_Id]);
    CREATE NONCLUSTERED INDEX [IX_OfferPaginationView_ServiceContract] ON [dbo].[OfferPaginationView] ([ServiceContractId]);
    CREATE NONCLUSTERED INDEX [IX_OfferPaginationView_CreatedOn] ON [dbo].[OfferPaginationView] ([Created_On]);
    CREATE NONCLUSTERED INDEX [IX_OfferPaginationView_StartDate] ON [dbo].[OfferPaginationView] ([StartDate]);
    CREATE NONCLUSTERED INDEX [IX_OfferPaginationView_Number] ON [dbo].[OfferPaginationView] ([Number]);
    CREATE NONCLUSTERED INDEX [IX_OfferPaginationView_Name] ON [dbo].[OfferPaginationView] ([Name]);
END