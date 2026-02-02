-- Add supplier_number field to FieldCustomization table for customer module
-- This enables the supplier_number field to appear in field customization settings

-- Insert supplier_number field configuration
-- OrderIndex set to 3.5 to place it right after custom_number (which has OrderIndex 3)
INSERT INTO [dbo].[FieldCustomization] ([Module], [FieldName], [Label], [OrderIndex], [IsVisible], [IsVisibleInPWA], [Type])
SELECT 
    'customer' AS [Module],
    'supplier_number' AS [FieldName],
    'message.customer.supplierNumber' AS [Label],
    (Select FieldCustomization.OrderIndex from FieldCustomization where [Module] = 'customer' and [FieldName] = 'custom_number') AS [OrderIndex], -- Placing after custom_number
    1 AS [IsVisible],
    1 AS [IsVisibleInPWA],
    'field' AS [Type]
WHERE NOT EXISTS (
    SELECT 1 
    FROM [dbo].[FieldCustomization] 
    WHERE [Module] = 'customer' 
    AND [FieldName] = 'supplier_number'
);

GO
