-- Drop the table if it already exists
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[OfferPaginationView]') AND type in (N'U'))
BEGIN
    DROP TABLE [dbo].[OfferPaginationView];
END


IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[OfferPaginationView]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[OfferPaginationView] (
        [OfferId] [int] NOT NULL,
        [Number] [nvarchar](100) NULL,  -- Increased from 50 to 100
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
        [Status_Name] [nvarchar](200) NULL,  -- Increased from 100 to 200
        [Status_Color] [nvarchar](50) NULL,  -- Increased from 20 to 50
        [Type] [int] NULL,
        [Type_Name] [nvarchar](200) NULL,  -- Increased from 100 to 200
        [ParentOrderId] [int] NULL,
        [Parent_OrderNumber] [nvarchar](100) NULL,  -- Increased from 50 to 100
        [ChildOrderId] [int] NULL,
        [Child_OrderNumber] [nvarchar](100) NULL,  -- Increased from 50 to 100
        [DeliveryTime] [nvarchar](100) NULL,  -- Changed from int to nvarchar to match source Offer table
        [DeliveryTerm] [nvarchar](max) NULL,  -- Increased from 100 to 500 to handle longer delivery terms
        [InvoiceCurrencyId] [int] NULL,
        [ServiceContractId] [int] NULL,
        [Equipment_Id] [int] NULL,
        [Equipment_Fabricate_Id] [int] NULL,
        [Equipment_Model_Id] [int] NULL,
        [Equipment_Serial_Number] [nvarchar](200) NULL,  -- Increased from 100 to 200
        [Equipment_Fabricate_Name] [nvarchar](500) NULL,  -- Increased from 200 to 500
        [Equipment_Model_Name] [nvarchar](500) NULL,  -- Increased from 200 to 500
        [Buildings] [nvarchar](max) NULL,
        -- Financial totals with adequate precision for decimal values
        [Total_Ex_Vat] [decimal](18, 2) NULL,  -- Increased precision from (18,2) to (18,4)
        [Total_Incl_Vat] [decimal](18, 2) NULL,  -- Increased precision from (18,2) to (18,4)
        [Total_Cost] [decimal](18, 2) NULL,  -- Increased precision from (18,2) to (18,4)
        [Total_Invoiced_Cost] [decimal](18, 2) NULL,  -- Increased precision from (18,2) to (18,4)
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