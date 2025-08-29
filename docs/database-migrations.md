# 🗄️ Database Migrations with DbUp

## Overview

The Digitool ERP system uses DbUp for database migrations instead of Entity Framework migrations. This provides more control over SQL execution and better support for complex multi-tenant database operations.

## Migration File Structure

### Naming Convention

**Current Standard** (2025+):
```
B{yyyymmdd}_{time}_{descriptive_name}.sql
```

**Examples:**
- `B20250714_1256_alter_user_tbl.sql`
- `B20250703_1218_add_city_filters.sql` 
- `B20250710_1719_run_offer_paginate_procedures.sql`

**Legacy Patterns** (Historical):
- Numbered: `001_initial_creation.sql` to `999_2_alter_appointment_occurence_tbl.sql`
- Alpha-Numeric: `A0001_modify_appointment_occurence_table.sql` to `A323_fieldcustomiztion_order_our_reference.sql`

### File Location
All migration files are stored in:
```
Avalia.Urdal.API/Migrations/
```

## Migration Execution

### How DbUp Works
1. **Tracking**: DbUp maintains a table to track executed migrations
2. **Order**: Files are executed in alphabetical order
3. **Once-Only**: Each migration file is executed only once per database
4. **Multi-Tenant**: Each tenant database receives the same migrations

### Execution Process
```csharp
// DbUp configuration in Program.cs or Startup.cs
var upgrader = DeployChanges.To
    .SqlDatabase(connectionString)
    .WithScriptsFromFileSystem(migrationPath)
    .LogToConsole()
    .Build();

var result = upgrader.PerformUpgrade();
```

## Migration Types

### 1. Schema Changes
```sql
-- Add new columns
ALTER TABLE [User] ADD WorkPhone NVARCHAR(50);

-- Create new tables
CREATE TABLE [EquipmentArea] (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL,
    Description NVARCHAR(255),
    CreatedDate DATETIME2 DEFAULT GETDATE()
);

-- Add indexes
CREATE INDEX IX_Equipment_SerialNumber ON Equipment(SerialNumber);
```

### 2. Data Updates
```sql
-- Insert configuration data
INSERT INTO SystemConfigurationV2 (PropertyName, PropertyValue, Description)
VALUES ('EnableTimerTeller', 'false', 'Enable timer teller functionality');

-- Update existing records
UPDATE [User] SET ReceiveSystemNotification = 1 WHERE ReceiveSystemNotification IS NULL;
```

### 3. Stored Procedure Updates
```sql
-- Create or alter procedures
CREATE OR ALTER PROCEDURE P_GetEquipmentPagination
    @TenantId INT,
    @PageSize INT = 50,
    @PageNumber INT = 1
AS
BEGIN
    -- Procedure logic here
END;
```

### 4. Menu and Configuration Updates
```sql
-- Add new web menu items
INSERT INTO WebPage (MenuText, MenuUrl, ModuleId, ParentId, SortOrder)
VALUES ('Equipment Status', '/equipment-status', 1, 10, 5);

-- Insert list configuration
INSERT INTO ListConfiguration (ModuleName, ColumnName, IsVisible, SortOrder)
VALUES ('Equipment', 'SerialNumber', 1, 3);
```

## Best Practices

### 1. File Naming
- Use descriptive names that explain the change
- Include date/time for clear ordering
- Group related changes in single migration when possible

### 2. Script Structure
```sql
-- Migration: B20250714_1300_add_equipment_tracking
-- Description: Add tracking fields to equipment table
-- Author: Developer Name
-- Date: 2025-07-14

-- Add new columns
ALTER TABLE Equipment ADD LastServiceDate DATETIME2;
ALTER TABLE Equipment ADD NextServiceDate DATETIME2;

-- Create related table
CREATE TABLE EquipmentServiceHistory (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    EquipmentId INT NOT NULL,
    ServiceDate DATETIME2 NOT NULL,
    Description NVARCHAR(500),
    FOREIGN KEY (EquipmentId) REFERENCES Equipment(Id)
);

-- Insert default configuration
INSERT INTO SystemConfigurationV2 (PropertyName, PropertyValue, Description)
VALUES ('EquipmentServiceReminderDays', '30', 'Days before service reminder');
```

### 3. Error Handling
```sql
-- Use transactions for complex changes
BEGIN TRANSACTION;

BEGIN TRY
    -- Migration changes here
    ALTER TABLE Equipment ADD TrackingNumber NVARCHAR(50);
    
    -- Verify changes
    IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Equipment') AND name = 'TrackingNumber')
        THROW 50000, 'Failed to add TrackingNumber column', 1;
    
    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    ROLLBACK TRANSACTION;
    THROW;
END CATCH;
```

### 4. Conditional Logic
```sql
-- Check if change is needed
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('User') AND name = 'WorkPhone')
BEGIN
    ALTER TABLE [User] ADD WorkPhone NVARCHAR(50);
END;

-- Check if stored procedure exists
IF NOT EXISTS (SELECT * FROM sys.procedures WHERE name = 'P_GetEquipmentTracking')
BEGIN
    EXEC('CREATE PROCEDURE P_GetEquipmentTracking AS SELECT 1');
END;
```

## Migration Categories

### Schema Migrations
- Table creation and modification
- Column additions and alterations
- Index and constraint management
- Foreign key relationships

### Data Migrations
- Configuration insertions
- Default value updates
- Data transformations
- Reference data setup

### Procedure Migrations
- Stored procedure creation/updates
- Function definitions
- Trigger modifications
- View updates

### Menu and UI Migrations
- WebPage menu insertions
- ListConfiguration updates
- FieldCustomization settings
- Permission configurations

## Multi-Tenant Considerations

### Tenant Database Strategy
- **Admin Database**: Contains tenant list and global configuration
- **Tenant Databases**: Each tenant has separate database with same schema
- **Migration Execution**: All tenant databases receive same migrations

### Tenant-Specific Data
```sql
-- Avoid tenant-specific data in migrations
-- Instead, use configuration tables
INSERT INTO SystemConfigurationV2 (PropertyName, PropertyValue, Description)
VALUES ('DefaultOrderType', '1', 'Default order type for new orders');

-- Let each tenant configure their own values
```

### Context Handling
```sql
-- Ensure migrations work across all tenant databases
-- Avoid hardcoded IDs or tenant-specific references
-- Use relative references and configuration-driven values
```

## Testing Migrations

### Pre-Deployment Testing
1. **Local Testing**: Test on local development database
2. **Staging Validation**: Run against staging environment copy
3. **Rollback Plan**: Prepare rollback scripts for complex changes
4. **Performance Testing**: Verify migration performance on large datasets

### Validation Queries
```sql
-- Verify column addition
SELECT COUNT(*) FROM sys.columns 
WHERE object_id = OBJECT_ID('Equipment') AND name = 'TrackingNumber';

-- Verify data insertion
SELECT COUNT(*) FROM SystemConfigurationV2 
WHERE PropertyName = 'EquipmentServiceReminderDays';

-- Verify procedure creation
SELECT COUNT(*) FROM sys.procedures 
WHERE name = 'P_GetEquipmentTracking';
```

## Common Migration Patterns

### Adding System Configuration
```sql
INSERT INTO SystemConfigurationV2 (PropertyName, PropertyValue, Description)
VALUES ('NewFeatureEnabled', 'true', 'Enable new feature functionality');
```

### Adding Menu Items
```sql
-- Add main menu
INSERT INTO WebPage (MenuText, MenuUrl, ModuleId, ParentId, SortOrder, IsActive)
VALUES ('New Feature', '/new-feature', 1, NULL, 10, 1);

-- Add submenu
INSERT INTO WebPage (MenuText, MenuUrl, ModuleId, ParentId, SortOrder, IsActive)
SELECT 'Feature Settings', '/new-feature/settings', 1, Id, 1, 1
FROM WebPage WHERE MenuText = 'New Feature';
```

### Adding List Configuration
```sql
INSERT INTO ListConfiguration (ModuleName, ColumnName, DisplayName, IsVisible, SortOrder, ColumnType)
VALUES 
    ('Equipment', 'TrackingNumber', 'Tracking #', 1, 5, 'string'),
    ('Equipment', 'LastServiceDate', 'Last Service', 1, 6, 'date');
```

### Adding Field Customization
```sql
INSERT INTO FieldCustomization (ModuleName, FieldName, IsVisible, IsRequired, SortOrder)
VALUES 
    ('Equipment', 'TrackingNumber', 1, 0, 10),
    ('Equipment', 'ServiceNotes', 1, 0, 11);
```

## Troubleshooting

### Common Issues
1. **Migration Not Running**: Check file naming convention and location
2. **Duplicate Execution**: DbUp tracking may be corrupted
3. **Syntax Errors**: SQL syntax issues prevent execution
4. **Permission Errors**: Database user lacks required permissions

### Debugging Steps
1. Check DbUp execution logs
2. Verify migration file is in correct location
3. Test SQL syntax in SQL Server Management Studio
4. Check database permissions for migration user
5. Review DbUp schema version table

### Recovery Procedures
```sql
-- Check executed migrations
SELECT * FROM [dbo].[SchemaVersions] ORDER BY Applied DESC;

-- Manually mark migration as executed (if needed)
INSERT INTO [dbo].[SchemaVersions] (ScriptName, Applied)
VALUES ('B20250714_1300_add_equipment_tracking.sql', GETDATE());
```

## Integration with Development Workflow

### Feature Development Process
1. **Design Change**: Plan database schema changes
2. **Create Migration**: Write migration script following conventions
3. **Test Locally**: Execute migration on development database
4. **Code Implementation**: Update models and services to use new schema
5. **Testing**: Verify application works with new schema
6. **Deployment**: Deploy migration with application code

### Model Generation
After schema changes, regenerate database models:
```bash
# Regenerate entities in DBModelGeneratorConfig.cs
# This contains 9000+ lines of auto-generated database entities
```

### Version Control
- Migration files are committed with application code
- Sequential execution ensures consistent database state
- Branch merging may require migration file coordination
