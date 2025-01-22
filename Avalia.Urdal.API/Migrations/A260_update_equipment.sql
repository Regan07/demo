
IF NOT EXISTS (
    SELECT 1
    FROM INFORMATION_SCHEMA.COLUMNS
    WHERE TABLE_NAME = 'Equipment' AND COLUMN_NAME = 'QrCodeSource'
)
BEGIN
Alter table Equipment
Add
	QrCodeSource varchar(400)
END;