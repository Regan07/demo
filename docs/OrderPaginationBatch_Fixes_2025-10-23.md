# Order Pagination Batch Processing - Safety Fixes

**Date:** October 23, 2025  
**Branch:** 26544_duett_order_sync  
**File Modified:** `Avalia.Urdal.DAL/DBBackgroundActions/DBBackgroundActionsManager.cs`

## Overview

Two critical safety fixes applied to prevent race conditions and resource exhaustion in the batch processing system.

---

## Fix #1: Watchdog Lock Check (Critical)

### Problem
Watchdog could attempt emergency processing while the batch job was still running, causing:
- Duplicate database execution
- Race condition on Redis key deletion
- Potential data corruption

### Scenario
```
T=34s:  Batch starts processing (lock exists, list exists)
T=35s:  Watchdog arrives, sees list exists
T=35.1s: Watchdog reads list and starts emergency processing ❌
T=36s:  Batch completes and tries to delete keys
Result: BOTH processing same data simultaneously
```

### Solution
Added lock existence check in `VerifyOrderPaginationBatchCompleted` method before emergency processing:

```csharp
if (listExists)
{
    // CRITICAL: Check if batch job is still processing
    var lockExists = await cache.KeyExistsAsync(batchLockKey);
    Log($"[WATCHDOG-STEP 5.5] LockExists result: {lockExists}");
    
    if (lockExists)
    {
        Log($"[WATCHDOG-SKIP] Lock exists - batch job is still processing. Exiting gracefully to avoid race condition.");
        return; // Exit - let batch job finish
    }
    
    // Lock missing but list exists = batch failed, safe to process
    // ... continue with emergency processing
}
```

### Impact
- ✅ Prevents duplicate execution
- ✅ Watchdog only acts when batch truly fails
- ✅ Clean separation of responsibilities
- ✅ Lock serves as processing semaphore

### Log Changes
Updated watchdog log step numbers to reflect new check:
- New: `WATCHDOG-STEP 5.5` - Lock existence check
- Shifted: Steps 6-19 renumbered from previous 5-18

---

## Fix #2: Hangfire Retry Limit (Recommended)

### Problem
Batch job would retry indefinitely on persistent errors:
- SQL syntax errors
- Data corruption
- Invalid data format
- Configuration issues

Result: Resource exhaustion and log spam.

### Solution
Added `[AutomaticRetry]` attribute to `ProcessOrderPaginationBatchSafe`:

```csharp
/// <summary>
/// Processes a batch of OrderPagination changes from Redis list.
/// Includes automatic retry mechanism with 3 attempts.
/// If all retries fail, the watchdog will pick up the changes.
/// </summary>
[AutomaticRetry(Attempts = 3, OnAttemptsExceeded = AttemptsExceededAction.Delete)]
public async Task ProcessOrderPaginationBatchSafe(...)
```

### Retry Behavior
1. **Attempt 1**: Immediate execution
2. **Attempt 2**: After delay (Hangfire default: ~1 minute)
3. **Attempt 3**: After delay (Hangfire default: ~10 minutes)
4. **After 3 failures**: Job deleted, watchdog handles recovery at 35 seconds

### Impact
- ✅ Prevents infinite retries
- ✅ Watchdog provides final safety net
- ✅ Reduces log spam
- ✅ Faster recovery from persistent errors

---

## Testing Recommendations

### Test Scenario 1: Normal Operation
1. Update multiple records rapidly
2. Verify batch processes within 1-10 seconds
3. Confirm watchdog logs: `[WATCHDOG-SUCCESS] List does not exist`
4. No emergency processing

### Test Scenario 2: Simulated Batch Delay
1. Add artificial delay in batch processing (30+ seconds)
2. Watchdog arrives at 35s
3. Should see: `[WATCHDOG-SKIP] Lock exists - batch job is still processing`
4. Watchdog exits without processing
5. Batch completes normally

### Test Scenario 3: Simulated Batch Failure
1. Throw exception in `OrderPaginate_BatchInsertAndUpdate`
2. Batch releases lock but preserves list
3. Retry occurs (up to 3 times)
4. After 3rd failure, watchdog processes at 35s
5. Should see: `[WATCHDOG-STEP 6] Lock missing but list exists - batch processing must have failed!`
6. Emergency processing succeeds

### Test Scenario 4: Database Connection Failure
1. Temporarily disable database connection
2. Batch fails with SQL timeout
3. Lock released after attempt 1
4. Hangfire retries at attempt 2
5. If still failing, attempt 3
6. After 3 failures, watchdog handles recovery

---

## System Resilience Matrix

| Failure Scenario | Detection | Recovery | Max Delay |
|------------------|-----------|----------|-----------|
| Normal operation | N/A | N/A | 1-10s |
| Batch delayed by Hangfire | Lock check | Wait for batch | ~35s |
| Batch crashes | Lock expired, list exists | Watchdog emergency | ~35s |
| Database timeout | Exception | Retry 3x, then watchdog | ~35s + retries |
| Redis connection loss | Top-level catch | Fallback to immediate | 0s (fallback) |
| Invalid data format | Parsing error | Watchdog processes valid entries | ~35s |

---

## Code Changes Summary

### File: `DBBackgroundActionsManager.cs`

**1. Added using statement:**
```csharp
using Hangfire;
```

**2. Added method attribute:**
```csharp
[AutomaticRetry(Attempts = 3, OnAttemptsExceeded = AttemptsExceededAction.Delete)]
public async Task ProcessOrderPaginationBatchSafe(...)
```

**3. Enhanced watchdog lock check (lines ~683-705):**
- Added lock existence verification
- Early return if lock exists
- Updated log messages and step numbering

**4. Renumbered watchdog log steps:**
- Steps 5.5 (new): Lock check
- Steps 6-19: Shifted from 5-18

---

## Related Documentation

- **Previous fixes:**
  - 2025-10-22: Lock TTL increased to 60s (accounts for Hangfire delays)
  - 2025-10-22: Watchdog delay increased to 35s (prevents race condition)
  - 2025-10-22: Added defensive lock check in batch processing

- **Architecture:**
  - Batch aggregation pattern with Redis
  - Distributed locking for coordination
  - Watchdog pattern for failure recovery
  - Deduplication at multiple levels

---

## Monitoring Guidelines

### Success Indicators
```log
[BATCH-START-xxxxxxxx]
[BATCH-STEP 2.6] LockExists: True
[BATCH-SUCCESS-xxxxxxxx] All cleanup completed successfully
[WATCHDOG-SUCCESS] List does not exist
```

### Warning Signs
```log
[WATCHDOG-SKIP] Lock exists - batch job is still processing
// Action: Normal if occasional, investigate if frequent
```

### Critical Alerts
```log
[WATCHDOG-ALERT] WARNING: Batch list still has N items
[WATCHDOG-STEP 8] Triggering emergency processing
// Action: Review batch job failures, check Hangfire health
```

### Error Patterns
```log
[BATCH-ERROR-xxxxxxxx] Exception caught
[BATCH-RECOVERY-xxxxxxxx] Deleting only the lock key
// Action: Check exception details, verify watchdog recovery
```

---

## Performance Metrics (Expected)

- **Queue to execution**: 1-10 seconds (normal)
- **Batch processing**: 1-3 seconds (database call)
- **Total latency**: 2-13 seconds (normal operations)
- **Recovery latency**: ~35 seconds (batch failure scenario)
- **Deduplication rate**: 30-50% (typical workload)

---

## Rollback Plan

If issues arise, revert these specific changes:

1. Remove `[AutomaticRetry]` attribute - allows infinite retries (original behavior)
2. Remove lock check in watchdog - allows potential race conditions (original behavior)
3. Restore original log step numbers

Original behavior restored but loses safety improvements.

---

## Questions & Contact

For questions about these fixes, reference:
- Log files: `C:\tfs\TempLakkspesialisten\DebugLogs\OrderPaginationBatch_*.txt`
- This document: `docs/OrderPaginationBatch_Fixes_2025-10-23.md`
- Branch: `26544_duett_order_sync`
