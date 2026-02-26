-- Migration: Add Is_Default_For_Insurance_Deductible flag to SalesAccount table
-- Description: Adds a flag to mark which sale account is the default for deductible lines in insurance invoicing cases
-- (Standard for egenandel i forsikringssaker)

IF NOT EXISTS (
    SELECT 1 FROM sys.columns
    WHERE object_id = OBJECT_ID(N'dbo.SalesAccount')
      AND name = N'Is_Default_For_Insurance_Deductible'
)
BEGIN
    ALTER TABLE dbo.SalesAccount
        ADD Is_Default_For_Insurance_Deductible BIT NULL;

    PRINT 'Column Is_Default_For_Insurance_Deductible added to SalesAccount.';
END
ELSE
BEGIN
    PRINT 'Column Is_Default_For_Insurance_Deductible already exists in SalesAccount.';
END
