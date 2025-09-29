Do the code review considering all standards of .Net core version greater/equal to 6

Check for function re-usabilities.

Check for good/standard variable and function and class naming conventions

## Database Migration Conventions

When creating new database migration files, follow the naming convention:
- **Format**: `Byyyymmdd_HHMM_migration_description.sql`
- **Example**: `B20250929_1500_add_relatedorders_to_tripletexsupplierinvoice.sql`
- Place all migration files in the `Migrations` folder
- Use descriptive names that clearly indicate the purpose of the migration
- Always include proper SQL formatting with `GO` statements where appropriate

## Database Entity Class Updates

**IMPORTANT**: When adding new database fields via migrations, always update the corresponding entity class:
- All database entity classes are located in `Avalia.Urdal.DAL\Models\DBModelGeneratorConfig.cs`
- Find the corresponding entity class (e.g., `TripletexSupplierInvoice` class for `TripletexSupplierInvoice` table)
- Add the new property with appropriate data type and attributes
- Use `virtual` modifier for all properties following the existing pattern
- For nullable database fields, use nullable C# types (e.g., `string` for nullable varchar, `int?` for nullable int)
- Follow the existing property naming conventions (PascalCase)

## PowerOffice Integration Patterns

**Integration Reference Tables**: Use integration reference tables to map internal IDs to external system IDs:
- Pattern: `[Entity]IntegrationReference` table with `[Entity]Id` and `PowerOfficeId` columns
- Example: `HourIntegrationReference` maps `HourId` to `PowerOfficeId` for hour tracking sync
- Always include `CreatedOn` and `UpdatedOn` timestamps for tracking
- Use these references for update/delete operations to find the correct external records

**Repository Patterns**:
- Use `Add()` method for creating new records, not `Insert()`
- Use `GetSingle(x => condition)` for finding single records
- Use `Update()` and `Delete()` methods for modifications

**Logging Patterns**:
- Use `_logger.LogInfo()` for informational messages
- Use `_logger.LogError(message)` for errors (single parameter only)
- Avoid LogWarning/LogInformation - use LogInfo instead

**Hour Synchronization Implementation**:
The PowerOffice hour synchronization follows these patterns:
- `SyncHoursToPowerOffice(List<Hour> hours)` - Syncs hours to PowerOffice TimeTracking API
- `RemoveHoursFromPowerOffice(List<Hour> hours)` - Removes hours from PowerOffice
- Uses `HourIntegrationReference` table to track PowerOffice IDs
- **Configuration Control**: Both methods check `PowerOfficeConfiguration.SyncHours` flag to determine if synchronization should occur
- Field mapping uses lookup data (users, departments, orders, customers, work types)
- Maps Hour properties to TimeTrackingEntry:
  - EmployeeCode from User.Employee_Number
  - ActivityCode from WorkType.Ext_Salary_Code  
  - DepartmentCode from PowerOfficeDepartmentCode.Code
  - CustomerCode from Customer.External_Id
  - ProjectCode from Order.Number
  - Minutes from Hour.Amount (converted to minutes)
  - Date from Hour.Start_Date
  - Comments from Hour.Comments/InternalComments
- PowerOffice IDs are stored as strings but converted to Guid for API calls
- Uses comprehensive error handling with individual hour failure logging