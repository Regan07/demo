IF NOT EXISTS(SELECT 1 FROM sys.columns 
          WHERE Name = N'IsForRent'
          AND Object_ID = Object_ID(N'ProductPaginationView'))
BEGIN
    ALTER TABLE ProductPaginationView
    ADD IsForRent BIT NULL;
END
GO
