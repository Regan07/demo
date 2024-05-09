IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS 
               WHERE TABLE_NAME = 'FikenConfiguration' AND COLUMN_NAME = 'BankAccountCode')
BEGIN
    ALTER TABLE FikenConfiguration
    ADD BankAccountCode VARCHAR(20);
END;