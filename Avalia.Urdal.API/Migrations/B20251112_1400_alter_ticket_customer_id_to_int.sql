-- Migration to convert Ticket.Customer_Id from varchar to int
-- Clears non-integer values before converting the column type

BEGIN TRANSACTION;

BEGIN TRY
    -- Step 1: Clear non-integer values (set them to NULL)
    UPDATE [dbo].[Ticket]
    SET Customer_Id = NULL
    WHERE TRY_CAST(Customer_Id AS INT) IS NULL
    AND Customer_Id IS NOT NULL;

    -- Step 2: Alter the column type to INT
    ALTER TABLE [dbo].[Ticket]
    ALTER COLUMN Customer_Id INT NULL;

    
    COMMIT TRANSACTION;

    PRINT 'Successfully converted Ticket.Customer_Id from varchar to int';
END TRY
BEGIN CATCH
    ROLLBACK TRANSACTION;
    
    -- Get error information
    DECLARE @ErrorMessage NVARCHAR(4000);
    DECLARE @ErrorSeverity INT;
    DECLARE @ErrorState INT;

    SELECT 
        @ErrorMessage = ERROR_MESSAGE(),
        @ErrorSeverity = ERROR_SEVERITY(),
        @ErrorState = ERROR_STATE();

    RAISERROR (@ErrorMessage, @ErrorSeverity, @ErrorState);
END CATCH;
