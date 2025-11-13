IF NOT EXISTS (
    SELECT 1
    FROM INFORMATION_SCHEMA.COLUMNS
    WHERE TABLE_NAME = 'FieldCustomization'
      AND COLUMN_NAME = 'ShowInsidePanelOnPwa'
)
BEGIN
    ALTER TABLE FieldCustomization 
    ADD ShowInsidePanelOnPwa bit NULL;
END