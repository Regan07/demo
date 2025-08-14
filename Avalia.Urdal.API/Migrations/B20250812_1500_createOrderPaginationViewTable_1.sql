-- Create OrderPaginationView table for improved order pagination performance
-- Drop the table if it already exists
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[OrderPaginationView]') AND type in (N'U'))
BEGIN
    DROP TABLE [dbo].[OrderPaginationView];
END

-- Create the table
BEGIN
    CREATE TABLE [dbo].[OrderPaginationView](
        [OrderId] [int] NOT NULL,
        [Number] [varchar](100) NULL,
        [Name] [varchar](255) NULL,
        [CustomerId] [int] NULL,
        [CustomerName] [varchar](255) NULL,
        [Contact_FirstName] [varchar](100) NULL,
        [Contact_LastName] [varchar](100) NULL,
        [ProjectLead_Id] [int] NULL,
        [ProjectLead_Name] [varchar](255) NULL,
        [OurReference_Name] [varchar](255) NULL,
        [DepartmentId] [int] NULL,
        [Responsible_Id] [int] NULL,
        [ResponsibleName] [varchar](100) NULL,
        [SharePoint_Id] [varchar](100) NULL,
        [Heading] [varchar](255) NULL,
        [Progress] [decimal](18, 2) NULL,  -- Increased precision from (5,2) to (10,4) for better accuracy
        [StartDate] [datetime] NULL,
        [EndDate] [datetime] NULL,
        [ProjectAddressId] [int] NULL,
        [ServiceContractId] [int] NULL,
        [UnInvoicedRowsCount] [int] NULL,
        [StartAt] [varchar](255) NULL,
        [EndAt] [varchar](255) NULL,
        [Type_Id] [int] NULL,
        [OrderDate] [datetime] NULL,
        [DeliveryDate] [datetime] NULL,
        [DeliveryTime] [varchar](100) NULL,
        [DeliveryTerm] [varchar](500) NULL,  -- Increased from 100 to 500 to handle longer delivery terms
        [VismaBusiness_Id] [varchar](100) NULL,
        [InvoiceCurrencyId] [int] NULL,
        [Type] [varchar](255) NULL,
        [Standard] [varchar](255) NULL,
        [DepartmentName] [varchar](255) NULL,
        [Description] [varchar](max) NULL,
        [Tasks_Performed] [varchar](max) NULL,
        [Internal_Comments] [varchar](max) NULL,
        [Participant] [varchar](2000) NULL,
        [NewSupplierInvoicesCount] [int] NULL,
        [Participant_Name] [varchar](2000) NULL,
        [Status] [int] NULL,
        [Status_Name] [varchar](255) NULL,
        [Status_Color] [varchar](50) NULL,
        [ProjectAddress_Zip] [varchar](200) NULL,  -- Changed from int to varchar to handle non-numeric zip codes
        [ProjectAddress_Info] [varchar](max) NULL,
        [Equipment_Fabricate_Id] [int] NULL,
        [Equipment_Model_Id] [int] NULL,
        [Equipment_Serial_Number] [varchar](200) NULL,  -- Increased from 100 to 200
        [Equipment_Fabricate_Name] [varchar](500) NULL,  -- Increased from 255 to 500
        [Equipment_Model_Name] [varchar](500) NULL,  -- Increased from 255 to 500
        [Equipment_Id] [int] NULL,
        -- User-specific fields are calculated at runtime, not stored in materialized view
        [ResponsibleStatus_UserId] [int] NULL,
        [ResponsibleStatus_State] [int] NULL,
        --
        [Project_Id] [int] NULL,
        [InvoiceReference] [varchar](500) NULL,  -- Increased from 255 to 500
        [Your_Reference] [varchar](500) NULL,  -- Increased from 255 to 500
        [CustomerPhone_Dialcode] [varchar](10) NULL,
        [CustomerPhone] [varchar](100) NULL,  -- Increased from 50 to 100
        [CustomerEmail] [varchar](500) NULL,  -- Increased from 255 to 500
        [ProjectNumber] [varchar](200) NULL,  -- Increased from 100 to 200
        [ProjectName] [varchar](500) NULL,  -- Increased from 255 to 500
        -- User-specific calculated fields are computed at runtime, not stored
        [Is_UnAssigned] [bit] NULL,
        [ParticipantCount] [int] NULL,
        [ResponsibleFilter] [int] NULL,
        [StatusFilter] [int] NULL,
        [BookingId] [int] NULL,
        [CustomerBookingId] [int] NULL,
        [LatestBookingStatus] [int] NULL,
        
        -- Additional calculated fields
        [Total_UninvoicedRows_Count] [int] NULL,
        [Total_Ex_Vat] [decimal](18, 2) NULL,
        [Total_DB] [decimal](18, 2) NULL,
        [Total_Incl_Vat] [decimal](18, 2) NULL,
        [Total_Cost] [decimal](18, 2) NULL,
        [Total_Invoiced_Cost] [decimal](18, 2) NULL,
        [Total_DG] [decimal](18, 2) NULL,
        [Buildings] [varchar](max) NULL,
        [UpcomoingTaskId] [int] NULL,
        [UpcomoingTaskDueDate] [datetime] NULL,
        [LastSmsSent] [datetime] NULL,
        [LastMailSent] [datetime] NULL,
        
        -- Metadata
        [CreatedAt] [datetime] NULL,
        [UpdatedAt] [datetime] NOT NULL DEFAULT GETDATE(),
        
        CONSTRAINT [PK_OrderPaginationView] PRIMARY KEY CLUSTERED ([OrderId] ASC)
    );
    
    -- Create indexes for commonly searched/sorted fields
    CREATE NONCLUSTERED INDEX [IX_OrderPaginationView_Number] ON [dbo].[OrderPaginationView] ([Number]);
    CREATE NONCLUSTERED INDEX [IX_OrderPaginationView_Name] ON [dbo].[OrderPaginationView] ([Name]);
    CREATE NONCLUSTERED INDEX [IX_OrderPaginationView_CustomerId] ON [dbo].[OrderPaginationView] ([CustomerId]);
    CREATE NONCLUSTERED INDEX [IX_OrderPaginationView_Status] ON [dbo].[OrderPaginationView] ([Status]);
    CREATE NONCLUSTERED INDEX [IX_OrderPaginationView_StartDate] ON [dbo].[OrderPaginationView] ([StartDate]);
    CREATE NONCLUSTERED INDEX [IX_OrderPaginationView_Responsible_Id] ON [dbo].[OrderPaginationView] ([Responsible_Id]);
    CREATE NONCLUSTERED INDEX [IX_OrderPaginationView_ProjectLead_Id] ON [dbo].[OrderPaginationView] ([ProjectLead_Id]);
    CREATE NONCLUSTERED INDEX [IX_OrderPaginationView_DepartmentId] ON [dbo].[OrderPaginationView] ([DepartmentId]);
    CREATE NONCLUSTERED INDEX [IX_OrderPaginationView_Type_Id] ON [dbo].[OrderPaginationView] ([Type_Id]);
    CREATE NONCLUSTERED INDEX [IX_OrderPaginationView_Project_Id] ON [dbo].[OrderPaginationView] ([Project_Id]);
    CREATE NONCLUSTERED INDEX [IX_OrderPaginationView_ProjectAddressId] ON [dbo].[OrderPaginationView] ([ProjectAddressId]);
    CREATE NONCLUSTERED INDEX [IX_OrderPaginationView_ServiceContractId] ON [dbo].[OrderPaginationView] ([ServiceContractId]);
    CREATE NONCLUSTERED INDEX [IX_OrderPaginationView_Equipment_Id] ON [dbo].[OrderPaginationView] ([Equipment_Id]);
    CREATE NONCLUSTERED INDEX [IX_OrderPaginationView_OrderDate] ON [dbo].[OrderPaginationView] ([OrderDate]);
    CREATE NONCLUSTERED INDEX [IX_OrderPaginationView_DeliveryDate] ON [dbo].[OrderPaginationView] ([DeliveryDate]);
    
END