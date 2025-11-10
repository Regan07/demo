# Order Overview ERP Sync Procedure - Implementation Guide

## Overview
Created a new stored procedure and corresponding infrastructure to retrieve OrderOverview items for ERP synchronization (specifically for PowerOffice integration).

## Files Created/Modified

### 1. Stored Procedure
**File:** `c:\tfs\digitool-workspace\UrdalAPI\Avalia.Urdal.API\SqlStoredProcedures\P_GetOrderOverviewForERPSync.sql`

This procedure:
- Takes `@order_id` as a parameter
- Returns OrderOverview items with necessary fields for ERP sync
- Includes JOIN operations to get account numbers from SalesAccount and CostAccount
- Filters out parent rows (similar to invoice items)
- Matches the structure of `P_GetInvoiceItemsForERPSync.sql`

**Key Fields Returned:**
- Id, Qty, Base_Price, Net_Price, Price
- SaleAccountId, SaleAccountNumber
- CostAccountId, CostAccountNumber
- CostAccount2Id, WarehouseCostAccountNumber
- Description, Discount, Vat, VatCode, Cost
- Product_Id
- EquipmentIdFromOrderLine, DepartmentIdFromOrderLine

### 2. DTO Class
**File:** `c:\tfs\digitool-workspace\UrdalAPI\Avalia.Urdal.DTO\Projections\DTO_OrderOverviewForERPSync.cs`

This DTO:
- Mirrors the stored procedure's output structure
- Contains only properties needed for ERP integration
- Uses nullable types for optional fields
- Well-documented with XML comments

### 3. Interface Update
**File:** `c:\tfs\digitool-workspace\UrdalAPI\Avalia.Urdal.DAL\Interfaces\IDBProcedureRepository.cs`

Added method signature:
```csharp
Task<IEnumerable<DTO_OrderOverviewForERPSync>> GetOrderOverviewForERPSync(DynamicParameters parameters);
```

### 4. Repository Implementation
**File:** `c:\tfs\digitool-workspace\UrdalAPI\Avalia.Urdal.DAL\DBProcedureRepository.cs`

Added implementation:
```csharp
public async Task<IEnumerable<DTO_OrderOverviewForERPSync>> GetOrderOverviewForERPSync(DynamicParameters parameters)
{
    using (var _con = new SqlConnection(_connString))
    {
        await _con.OpenAsync();
        return await _con.QueryAsync<DTO_OrderOverviewForERPSync>("P_GetOrderOverviewForERPSync", parameters, commandType: CommandType.StoredProcedure);
    }
}
```

## Usage in PowerOfficeServices

You can now use this in your `CreateManualJournalEntry` method:

```csharp
// In PowerOfficeServices.cs - CreateManualJournalEntry method

var parameters = new DynamicParameters();
parameters.Add("@order_id", orderId);

var orderItems = await _dBProcedureRepository.GetOrderOverviewForERPSync(parameters);

foreach (var item in orderItems)
{
    // Access the properties you need:
    var saleAccountNumber = item.SaleAccountNumber;
    var costAccountNumber = item.CostAccountNumber;
    var warehouseCostAccountNumber = item.WarehouseCostAccountNumber;
    var equipmentId = item.EquipmentIdFromOrderLine;
    var departmentId = item.DepartmentIdFromOrderLine;
    var qty = item.Qty;
    var price = item.Price;
    var vat = item.Vat;
    // ... etc
}
```

## Next Steps

1. **Run the SQL Script**: Execute `P_GetOrderOverviewForERPSync.sql` in your database

2. **Build the Solution**: The code should compile once the DTO project is built

3. **Update PowerOfficeServices**: Replace the current logic in `CreateManualJournalEntry` to use this new procedure

4. **Test**: Verify that the procedure returns the expected data for your orders

## Benefits

- **Consistent Pattern**: Matches the existing invoice sync procedure pattern
- **Performance**: Single database call instead of multiple queries
- **Maintainability**: All logic in one stored procedure
- **Type Safety**: Strong typing with DTO
- **Reusability**: Can be used anywhere ERP sync is needed for orders

## Example Call

```csharp
var parameters = new DynamicParameters();
parameters.Add("@order_id", 12345);

var items = await _dBProcedureRepository.GetOrderOverviewForERPSync(parameters);

// items now contains all OrderOverview records for order 12345
// with all necessary account numbers and references
```
