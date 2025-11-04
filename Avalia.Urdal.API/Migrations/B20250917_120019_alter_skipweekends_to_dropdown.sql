-- Migration to change SkipWeekends from boolean to integer for dropdown support
-- Options: 0=None, 1=Weekends, 2=Saturday, 3=Sunday

-- Step 1: Add a new temporary column to store the new dropdown values
ALTER TABLE [dbo].[OrderRentalEquipment]
ADD [SkipWeekendsType] INT NULL;

GO

-- Step 2: Migrate existing data
-- Convert existing boolean values to the new dropdown system:
-- NULL or false -> 0 (None)
-- true -> 1 (Weekends - closest match to original boolean behavior)
UPDATE [dbo].[OrderRentalEquipment]
SET [SkipWeekendsType] = CASE 
    WHEN [SkipWeekends] = 1 THEN 1  -- true becomes Weekends (1)
    ELSE 0  -- NULL or false becomes None (0)
END;

-- Step 3: Drop the old boolean column
ALTER TABLE [dbo].[OrderRentalEquipment]
DROP COLUMN [SkipWeekends];

-- Step 4: Rename the new column to the original name
EXEC sp_rename 'dbo.OrderRentalEquipment.SkipWeekendsType', 'SkipWeekends', 'COLUMN';

-- Step 5: Set default value for new records
ALTER TABLE [dbo].[OrderRentalEquipment]
ADD CONSTRAINT DF_OrderRentalEquipment_SkipWeekends DEFAULT 0 FOR [SkipWeekends];

-- Step 6: Add check constraint to ensure only valid values are allowed
ALTER TABLE [dbo].[OrderRentalEquipment]
ADD CONSTRAINT CK_OrderRentalEquipment_SkipWeekends CHECK ([SkipWeekends] IN (0, 1, 2, 3));