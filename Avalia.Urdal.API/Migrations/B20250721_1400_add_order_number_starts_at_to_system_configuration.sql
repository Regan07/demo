-- Migration: B20250721_1400_add_order_number_starts_at_to_system_configuration
-- Description: Add OrderNumberStartsAt field to SystemConfiguration table for configurable order number generation
-- Author: GitHub Copilot
-- Date: 2025-07-21

-- Add new column for order number start configuration
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('SystemConfiguration') AND name = 'OrderNumberStartsAt')
BEGIN
    ALTER TABLE SystemConfiguration ADD OrderNumberStartsAt INT NULL;
END;

GO

-- Set default value to 10000 (current hardcoded default)
UPDATE SystemConfiguration 
SET OrderNumberStartsAt = 10000 
WHERE OrderNumberStartsAt IS NULL;
