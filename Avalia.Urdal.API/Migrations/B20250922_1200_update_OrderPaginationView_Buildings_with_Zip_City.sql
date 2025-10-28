-- Migration to update existing Buildings JSON in OrderPaginationView to include Zip and City fields
-- This migration updates all existing records to include the new Zip and City fields in the Buildings JSON

-- Update existing records in OrderPaginationView to include Zip and City in Buildings JSON
UPDATE OrderPaginationView
SET Buildings = (
    SELECT Building.Address, Building.Short_Name, Building.Zip, Building.City 
    FROM Building 
    WHERE Building.Id IN (
        SELECT OrderBuilding.Building_Id 
        FROM OrderBuilding 
        WHERE OrderBuilding.Order_Id = OrderPaginationView.OrderId
    ) 
    FOR JSON AUTO
),
UpdatedAt = GETDATE();