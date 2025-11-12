-- Migration to ensure all Ticket foreign key columns are INT type
-- This handles Customer_Id, Status, Category_Id, Priority, AssignedTo, AssignedTo_Group, MailboxId, CreatedBy, ModifiedBy

BEGIN TRANSACTION;

BEGIN TRY
    DECLARE @columnName NVARCHAR(100);
    DECLARE @dataType NVARCHAR(100);
    DECLARE @isNullable NVARCHAR(10);

    -- Create a table to track columns that need conversion
    CREATE TABLE #ColumnsToConvert (
        ColumnName NVARCHAR(100),
        CurrentDataType NVARCHAR(100),
        IsNullable BIT
    );

    -- Check each column and add to conversion list if it's not INT
    INSERT INTO #ColumnsToConvert (ColumnName, CurrentDataType, IsNullable)
    SELECT 
        c.name,
        t.name,
        c.is_nullable
    FROM sys.columns c
    INNER JOIN sys.types t ON c.user_type_id = t.user_type_id
    WHERE c.object_id = OBJECT_ID(N'[dbo].[Ticket]')
    AND c.name IN ('Customer_Id', 'Status', 'Category_Id', 'Priority', 'AssignedTo', 'AssignedTo_Group', 'MailboxId', 'CreatedBy', 'ModifiedBy')
    AND t.name != 'int';

    -- Process each column that needs conversion
    DECLARE column_cursor CURSOR FOR
    SELECT ColumnName, IsNullable FROM #ColumnsToConvert;

    OPEN column_cursor;
    FETCH NEXT FROM column_cursor INTO @columnName, @isNullable;

    WHILE @@FETCH_STATUS = 0
    BEGIN
        DECLARE @tempColumnName NVARCHAR(100) = @columnName + '_Temp';
        DECLARE @sqlCmd NVARCHAR(MAX);

        PRINT 'Converting column: ' + @columnName;

        -- Step 1: Add temporary INT column
        SET @sqlCmd = 'ALTER TABLE [dbo].[Ticket] ADD ' + QUOTENAME(@tempColumnName) + ' INT NULL;';
        EXEC sp_executesql @sqlCmd;

        -- Step 2: Convert and copy data
        SET @sqlCmd = '
        UPDATE [dbo].[Ticket]
        SET ' + QUOTENAME(@tempColumnName) + ' = 
            CASE 
                WHEN TRY_CAST(' + QUOTENAME(@columnName) + ' AS INT) IS NOT NULL THEN CAST(' + QUOTENAME(@columnName) + ' AS INT)
                ELSE NULL
            END
        WHERE ' + QUOTENAME(@columnName) + ' IS NOT NULL;';
        EXEC sp_executesql @sqlCmd;

        -- Step 3: Drop the old column (drop any constraints first)
        -- Drop foreign keys referencing this column if they exist
        DECLARE @constraintName NVARCHAR(255);
        DECLARE constraint_cursor CURSOR FOR
        SELECT fk.name
        FROM sys.foreign_keys fk
        INNER JOIN sys.foreign_key_columns fkc ON fk.object_id = fkc.constraint_object_id
        INNER JOIN sys.columns c ON fkc.parent_column_id = c.column_id AND fkc.parent_object_id = c.object_id
        WHERE fk.parent_object_id = OBJECT_ID(N'[dbo].[Ticket]')
        AND c.name = @columnName;

        OPEN constraint_cursor;
        FETCH NEXT FROM constraint_cursor INTO @constraintName;

        WHILE @@FETCH_STATUS = 0
        BEGIN
            SET @sqlCmd = 'ALTER TABLE [dbo].[Ticket] DROP CONSTRAINT ' + QUOTENAME(@constraintName);
            EXEC sp_executesql @sqlCmd;
            PRINT 'Dropped constraint: ' + @constraintName;
            FETCH NEXT FROM constraint_cursor INTO @constraintName;
        END

        CLOSE constraint_cursor;
        DEALLOCATE constraint_cursor;

        -- Drop the old column
        SET @sqlCmd = 'ALTER TABLE [dbo].[Ticket] DROP COLUMN ' + QUOTENAME(@columnName);
        EXEC sp_executesql @sqlCmd;

        -- Step 4: Rename temp column to original name
        EXEC sp_rename '[dbo].[Ticket].' + @tempColumnName, @columnName, 'COLUMN';

        PRINT 'Successfully converted ' + @columnName + ' to INT';

        FETCH NEXT FROM column_cursor INTO @columnName, @isNullable;
    END

    CLOSE column_cursor;
    DEALLOCATE column_cursor;

    -- Drop the tracking table
    DROP TABLE #ColumnsToConvert;

    -- Step 5: Add foreign key constraints where appropriate
    -- FK to Customer
    IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_Ticket_Customer')
    AND EXISTS (SELECT * FROM sys.tables WHERE name = 'Customer' AND schema_id = SCHEMA_ID('dbo'))
    BEGIN
        ALTER TABLE [dbo].[Ticket]
        ADD CONSTRAINT FK_Ticket_Customer
        FOREIGN KEY (Customer_Id) REFERENCES [dbo].[Customer](Id);
        PRINT 'Added FK_Ticket_Customer';
    END

    -- FK to TicketStatus
    IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_Ticket_TicketStatus')
    AND EXISTS (SELECT * FROM sys.tables WHERE name = 'TicketStatus' AND schema_id = SCHEMA_ID('dbo'))
    BEGIN
        ALTER TABLE [dbo].[Ticket]
        ADD CONSTRAINT FK_Ticket_TicketStatus
        FOREIGN KEY (Status) REFERENCES [dbo].[TicketStatus](Id);
        PRINT 'Added FK_Ticket_TicketStatus';
    END

    -- FK to TicketCategory
    IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_Ticket_TicketCategory')
    AND EXISTS (SELECT * FROM sys.tables WHERE name = 'TicketCategory' AND schema_id = SCHEMA_ID('dbo'))
    BEGIN
        ALTER TABLE [dbo].[Ticket]
        ADD CONSTRAINT FK_Ticket_TicketCategory
        FOREIGN KEY (Category_Id) REFERENCES [dbo].[TicketCategory](Id);
        PRINT 'Added FK_Ticket_TicketCategory';
    END

    -- FK to TicketPriority
    IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_Ticket_TicketPriority')
    AND EXISTS (SELECT * FROM sys.tables WHERE name = 'TicketPriority' AND schema_id = SCHEMA_ID('dbo'))
    BEGIN
        ALTER TABLE [dbo].[Ticket]
        ADD CONSTRAINT FK_Ticket_TicketPriority
        FOREIGN KEY (Priority) REFERENCES [dbo].[TicketPriority](Id);
        PRINT 'Added FK_Ticket_TicketPriority';
    END

    -- FK to User for AssignedTo
    IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_Ticket_User_AssignedTo')
    AND EXISTS (SELECT * FROM sys.tables WHERE name = 'User' AND schema_id = SCHEMA_ID('dbo'))
    BEGIN
        ALTER TABLE [dbo].[Ticket]
        ADD CONSTRAINT FK_Ticket_User_AssignedTo
        FOREIGN KEY (AssignedTo) REFERENCES [dbo].[User](Id);
        PRINT 'Added FK_Ticket_User_AssignedTo';
    END

    -- FK to MailConfiguration
    IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_Ticket_MailConfiguration')
    AND EXISTS (SELECT * FROM sys.tables WHERE name = 'MailConfiguration' AND schema_id = SCHEMA_ID('dbo'))
    BEGIN
        ALTER TABLE [dbo].[Ticket]
        ADD CONSTRAINT FK_Ticket_MailConfiguration
        FOREIGN KEY (MailboxId) REFERENCES [dbo].[MailConfiguration](Id);
        PRINT 'Added FK_Ticket_MailConfiguration';
    END

    COMMIT TRANSACTION;
    PRINT 'All Ticket foreign key columns successfully converted to INT with proper constraints';

END TRY
BEGIN CATCH
    IF CURSOR_STATUS('global','column_cursor') >= -1
    BEGIN
        IF CURSOR_STATUS('global','column_cursor') > -1
        BEGIN
            CLOSE column_cursor;
        END
        DEALLOCATE column_cursor;
    END

    IF CURSOR_STATUS('global','constraint_cursor') >= -1
    BEGIN
        IF CURSOR_STATUS('global','constraint_cursor') > -1
        BEGIN
            CLOSE constraint_cursor;
        END
        DEALLOCATE constraint_cursor;
    END

    IF OBJECT_ID('tempdb..#ColumnsToConvert') IS NOT NULL
        DROP TABLE #ColumnsToConvert;

    ROLLBACK TRANSACTION;
    
    DECLARE @ErrorMessage NVARCHAR(4000);
    DECLARE @ErrorSeverity INT;
    DECLARE @ErrorState INT;

    SELECT 
        @ErrorMessage = ERROR_MESSAGE(),
        @ErrorSeverity = ERROR_SEVERITY(),
        @ErrorState = ERROR_STATE();

    RAISERROR (@ErrorMessage, @ErrorSeverity, @ErrorState);
END CATCH;
