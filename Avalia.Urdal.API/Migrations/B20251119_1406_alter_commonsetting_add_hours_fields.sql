-- Add new fields to CommonSetting table for hours configuration
-- Group_Logged_Hours_On_Orders: Boolean flag to enable/disable grouping of logged hours on orders
-- Hours_Default_Description: Default description for hours entries
-- Hours_Default_Salesprice: Default sales price for hours

ALTER TABLE [CommonSetting]
ADD 
    Group_Logged_Hours_On_Orders BIT NULL,
    Hours_Default_Description NVARCHAR(500) NULL,
    Hours_Default_Salesprice DECIMAL(18,2) NULL;

GO

ALTER TABLE [Order]
ADD IsGroupHours BIT NULL;

GO
