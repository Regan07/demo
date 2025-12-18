# UniMicro 2-Way Sync Implementation Guide

## Overview

This document describes the implementation of bidirectional synchronization between Digitool and UniMicro ERP system for Customers and Products. The implementation enables UniMicro to push changes back to Digitool via webhooks when entities are created or updated in UniMicro.

**Implementation Date:** December 2025  
**Integration Type:** Webhook-based real-time sync  
**Supported Entities:** Customers, Products

---

## Architecture

### Components

1. **Webhook Controller** - `UniMicroController.cs`
   - Receives webhook events from UniMicro
   - Validates incoming requests
   - Schedules background jobs via Hangfire

2. **Hangfire Background Service** - `UniMicroHangfireServices.cs`
   - Processes sync operations asynchronously
   - Handles entity mapping and upsert logic
   - Manages nested entities (contacts, addresses)

3. **Event Model** - `UniMicroEventResponse`
   - Wrapper class for UniMicro webhook payloads
   - Contains event metadata and entity data

4. **Database Procedures** - `DBProcedureRepository.cs`
   - Atomic upsert operations to prevent duplicates
   - Placeholder record creation pattern

---

## Webhook Endpoints

### Base Route
```
POST /api/unimicro/{domain}/{endpoint}
```

### Customer Webhook
**Endpoint:** `POST /api/unimicro/{domain}/customer`

**Purpose:** Receives customer create/update events from UniMicro

**Request Body Example:**
```json
{
  "EventType": "Update",
  "EntityName": "Customer",
  "Entity": {
    "CustomerNumber": 100004,
    "BusinessRelationID": 8,
    "IsPrivate": false,
    "Info": {
      "Name": "Customer Name",
      "Contacts": [],
      "Addresses": [],
      "Phones": [],
      "Emails": [
        {
          "EmailAddress": "customer@example.com",
          "BusinessRelationID": 8,
          "ID": 5
        }
      ],
      "DefaultEmailID": 5,
      "ID": 8
    },
    "ID": 5
  },
  "EntityID": 5,
  "MessageID": "1014997-0",
  "SessionID": "e7fa49d5-519b-4a06-8e28-3b5e43e8d0f4",
  "TimeStamp": "2025-12-15T07:31:17.1127516Z",
  "CompanyKey": "751c432e-b50e-4f6b-b0b9-85f2e9da3356",
  "Reason": "PUT /api/biz/customers/5"
}
```

**Implementation:**
```csharp
[HttpPost]
[Route("customer")]
public ActionResult<bool> CustomerEvent(
    [FromServices] IUniMicroHangfireServices uniMicroHangfireServices,
    string domain,
    UniMicroEventResponse model)
{
    _loggerManager.LogInfo($"UniMicro customer event received for domain: {domain}");
    
    if (model != null && model.Entity != null)
    {
        // Schedule background job with 10-second delay
        Hangfire.BackgroundJob.Schedule(
            () => uniMicroHangfireServices.SyncCustomerFromUniMicroWithHangfire(domain, model),
            TimeSpan.FromSeconds(10));
    }
    
    return true;
}
```

### Product Webhook
**Endpoint:** `POST /api/unimicro/{domain}/product`

**Purpose:** Receives product create/update events from UniMicro

**Implementation:** Similar pattern to customer webhook, calling `SyncProductFromUniMicroWithHangfire()`

---

## Background Job Processing

### Customer Sync Flow

1. **Tenant Resolution**
   - Lookup tenant by domain parameter
   - Get tenant-specific database connection

2. **Upsert Customer Record**
   - Call `UpsertCustomerForUniMicro(uniMicroId)` to create placeholder or get existing ID
   - Prevents duplicate records during concurrent webhooks

3. **Map UniMicro Data → Digitool**
   - Extract customer details from `Entity` object
   - Parse nested structures (emails, phones, addresses)
   - Map to Digitool `Customer` entity properties

4. **Sync Nested Entities**
   - **Contacts:** Parse name into FirstName/LastName, sync email and phone
   - **Addresses:** Map address fields, handle multiple addresses

5. **Update/Insert Records**
   - Update existing customer or insert new one
   - Update related contacts and addresses

### Product Sync Flow

1. **Tenant Resolution** (same as customer)

2. **Upsert Product Record**
   - Call `UpsertProductForUniMicro(uniMicroId)`

3. **Map UniMicro Data → Digitool**
   - Product name, number, description
   - Prices (sales price, cost price)
   - VAT type mapping (1→0%, 2→12%, 3→15%, 4→25%)

4. **Link Product Unit**
   - Find matching unit by Name or Iso_Name
   - Associate with product

5. **Update/Insert Product**

---

## Key Implementation Details

### Upsert Pattern

**Purpose:** Prevent duplicate records and enable idempotent webhook processing

**Database Methods:**
```csharp
Task<int> UpsertCustomerForUniMicro(int uniMicroId);
Task<int> UpsertProductForUniMicro(int uniMicroId);
```

**SQL Logic:**
```sql
-- Check if record exists with UniMicro_Id
IF NOT EXISTS (SELECT 1 FROM Customer WHERE UniMicro_Id = @UniMicroId)
BEGIN
    -- Insert placeholder with minimal data
    INSERT INTO Customer (UniMicro_Id, CreatedAt) 
    OUTPUT Inserted.Id 
    VALUES (@UniMicroId, GETDATE())
END
ELSE
BEGIN
    -- Return existing record ID
    SELECT Id FROM Customer WHERE UniMicro_Id = @UniMicroId
END
```

**Benefits:**
- ✅ Atomic operation (race condition safe)
- ✅ Idempotent (can retry safely)
- ✅ Placeholder pattern (fill in details later)

### Entity Mapping

#### Customer Mapping
```csharp
existingCustomer.UniMicro_Id = uniMicroCustomer.ID;
existingCustomer.Custom_Number = uniMicroCustomer.CustomerNumber;
existingCustomer.Name = uniMicroCustomer.Info?.Name;
existingCustomer.OrganizationNumber = uniMicroCustomer.OrgNumber;
existingCustomer.Email = // extracted from DefaultEmail
existingCustomer.Phone = // extracted from DefaultPhone
existingCustomer.Address = // extracted from InvoiceAddress
```

#### Product Mapping
```csharp
existingProduct.UniMicro_Id = uniMicroProduct.ID;
existingProduct.Name = uniMicroProduct.Name;
existingProduct.Number = uniMicroProduct.ExternalProductNumber;
existingProduct.SalesPrice = (decimal?)uniMicroProduct.PriceExVat;
existingProduct.CostPrice = (decimal?)uniMicroProduct.CostPrice;
existingProduct.VATId = // mapped from VatTypeID
```

### VAT Type Mapping
```csharp
switch (uniMicroProduct.VatTypeID.Value)
{
    case 1: existingProduct.VATId = 0;  break;  // 0%
    case 2: existingProduct.VATId = 12; break;  // 12%
    case 3: existingProduct.VATId = 15; break;  // 15%
    case 4: existingProduct.VATId = 25; break;  // 25%
    default: existingProduct.VATId = 25; break; // Default 25%
}
```

### Error Handling

- **Retry Policy:** `[AutomaticRetry(Attempts = 0)]` - No automatic retries
- **Exception Logging:** All exceptions logged with full stack trace
- **Graceful Failures:** Webhook returns 200 OK even if processing fails
- **Manual Retry:** Failed jobs visible in Hangfire dashboard

---

## Configuration

### Webhook Registration in UniMicro

**Manual Setup Required:**
1. Log into UniMicro admin panel
2. Navigate to Webhooks/Event Subscriptions
3. Register webhook URLs:
   - Customer: `https://your-domain.com/api/unimicro/{domain}/customer`
   - Product: `https://your-domain.com/api/unimicro/{domain}/product`
4. Configure event triggers (Create, Update)

**Note:** Unlike Tripletex, UniMicro does not support programmatic webhook subscription via API

### Domain Parameter

The `{domain}` route parameter identifies the tenant:
- Used to lookup `Tenant` record in admin database
- Determines which database connection to use
- Format: tenant subdomain (e.g., "acme" for acme.digitool.no)

### Hangfire Configuration

Background jobs scheduled with:
- **Delay:** 10 seconds (buffer for potential race conditions)
- **Queue:** Default Hangfire queue
- **Retry:** Disabled (manual intervention required)

---

## Testing

### Manual Webhook Testing

**Using Postman/cURL:**
```bash
curl -X POST "https://your-api.com/api/unimicro/testdomain/customer" \
  -H "Content-Type: application/json" \
  -d '{
    "EventType": "Update",
    "EntityName": "Customer",
    "Entity": {
      "ID": 123,
      "CustomerNumber": 10001,
      "Info": {
        "Name": "Test Customer"
      }
    },
    "EntityID": 123
  }'
```

### Monitoring

1. **Logs:** Check application logs for "UniMicro customer/product event received"
2. **Hangfire Dashboard:** Monitor job execution at `/hangfire`
3. **Database:** Verify `UniMicro_Id` populated correctly

---

## Troubleshooting

### Common Issues

**1. Webhook Not Triggering**
- Verify webhook URL registered correctly in UniMicro
- Check firewall/network allows UniMicro IPs
- Review UniMicro webhook delivery logs

**2. Duplicate Records Created**
- Should not happen due to upsert pattern
- Check `UniMicro_Id` field is properly set
- Verify stored procedure logic

**3. Nested Entities Not Syncing**
- Check `Entity.Info.Contacts` and `Entity.Info.Addresses` structure
- Verify dynamic object deserialization
- Review logs for parsing errors

**4. VAT Mapping Incorrect**
- Verify UniMicro's VatTypeID values
- Update switch statement if UniMicro uses different codes

### Debug Logging

Enable detailed logging by checking:
```
_loggerManager.LogInfo($"Response: " + JsonConvert.SerializeObject(model));
```

---

## Comparison with Tripletex Integration

| Feature | UniMicro | Tripletex |
|---------|----------|-----------|
| Webhook Setup | Manual (UI) | Programmatic (API) |
| Event Model | `UniMicroEventResponse` | `TripletexEventResponse` |
| Entity in Payload | Full object | ID + metadata |
| Upsert Method | `UpsertCustomerForUniMicro` | `UpsertCustomerForTripletex` |
| ID Field | `UniMicro_Id` (int) | `Tripletex_Id` (string) |
| Background Jobs | 10s delay | 10s delay |
| Retry Policy | None | None |

---

## Related Files

### Core Implementation
- `Controllers/UniMicroController.cs` - Webhook endpoints
- `Services/HangfireJobs/UniMicroHangfireServices.cs` - Sync logic
- `Services/HangfireJobs/Interfaces/IUniMicroHangfireServices.cs` - Service contract

### Models
- `BLL/Models/UniIntegrationWrapper.cs` - UniMicroEventResponse, UniMicroCustomerModel, UniMicroProduct

### Database
- `DAL/DBProcedureRepository.cs` - UpsertCustomerForUniMicro, UpsertProductForUniMicro
- `DAL/Interfaces/IDBProcedureRepository.cs` - Method signatures
- `SqlStoredProcedures/P_UpsertCustomerForUniMicro.sql` - SQL implementation
- `SqlStoredProcedures/P_UpsertProductForUniMicro.sql` - SQL implementation

### Service Registration
- `ServiceRegistrations/AppServicesRegistrationExtension.cs` - DI registration

---

## Future Enhancements

### Potential Improvements
1. **Delete Event Handling:** Add support for entity deletion webhooks
2. **Batch Processing:** Handle bulk updates more efficiently  
3. **Conflict Resolution:** Implement timestamp-based conflict detection
4. **Retry Logic:** Add configurable retry policy for transient failures
5. **Webhook Security:** Add signature verification or API key validation
6. **Event Replay:** Store webhook payloads for debugging/replay
7. **More Entities:** Extend to support Orders, Projects, Invoices

### Performance Optimization
- Consider webhook payload validation before scheduling job
- Implement connection pooling for database operations
- Add caching for frequently accessed lookup data (units, VAT types)

---

## Support & Maintenance

**For Issues:**
1. Check Hangfire dashboard for failed jobs
2. Review application logs for error messages
3. Verify webhook configuration in UniMicro
4. Test webhook endpoint manually with sample payload

**Contact:** Development Team

---

**Last Updated:** December 2025  
**Version:** 1.0
