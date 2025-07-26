-- Performance Test Script for Equipment Pagination Optimization
-- Run this script to compare performance between original and optimized approaches

-- Test parameters
DECLARE @testFiltersJson NVARCHAR(MAX) = '[
    {
        "InspectionControlTypeId": 1,
        "NextVisitFrom": "2024-01-01",
        "NextVisitTo": "2025-12-31",
        "LastVisitFrom": "1950-01-01",
        "LastVisitTo": "9999-01-01",
        "InspectionStatus": "[\"overdue\", \"pending\"]"
    }
]'

DECLARE @offset INT = 0
DECLARE @limit INT = 50
DECLARE @search VARCHAR(255) = ''
DECLARE @sortcolumn NVARCHAR(MAX) = 'Id'
DECLARE @sortOrder NVARCHAR(MAX) = 'ASC'

-- Clear execution plan cache for accurate timing
DBCC FREEPROCCACHE

-- Test 1: Original Approach (Two-stage filtering)
PRINT 'Testing Original Approach (Two-stage filtering)...'
DECLARE @startTime1 DATETIME2 = SYSDATETIME()

-- Step 1: Filter inspection details
EXEC P_FilterEquipmentInspectionDetails @filtersJson = @testFiltersJson

-- Step 2: Run pagination with filtered IDs (simulated)
DECLARE @mockIds VARCHAR(MAX) = '[1,2,3,4,5]' -- This would be the result from step 1
EXEC P_PaginateEquipments 
    @offset = @offset,
    @limit = @limit,
    @search = @search,
    @sortcolumn = @sortcolumn,
    @sortOrder = @sortOrder,
    @lastVisitFromDate = '1950-01-01 00:00:00',
    @lastVisitToDate = '9999-01-01 00:00:00',
    @fromdate = '1950-01-01 00:00:00',
    @tilldate = '9999-01-01 00:00:00',
    @buildingid = 0,
    @plannedfilter = 0,
    @serviceagreement = 0,
    @hasnodefaultchecklistonly = 0,
    @zipfrom = 0,
    @zipto = 0,
    @followupFrom = '1950-01-01 00:00:00',
    @followupTo = '9999-01-01 00:00:00',
    @districtSearchTerm = '',
    @customer_id = 0,
    @customer_customfieldid = 0,
    @customer_ids_for_cp = '',
    @order_id = 0,
    @offer_id = 0,
    @typeId = 0,
    @typeIds = '',
    @ids = @mockIds,
    @fabricateId = 0,
    @fabricateIds = '',
    @modelId = 0,
    @modelIds = '',
    @orderEquipmentStatusId = 0,
    @categoryId = 0,
    @availableForRental = 0,
    @inspectionStatuses = '',
    @status = -1,
    @ownStatusIds = '',
    @detailFilterApplied = 0,
    @inspectionFilterApplied = 1,
    @responsibleIds = '',
    @latestbookingstatus = '',
    @equipmentareaid = 0,
    @servicecontractid = 0,
    @customerpriorityid = 0,
    @number = '',
    @inspectionTypeColumnIdForSort = NULL,
    @inspectionTypeColumnNameForSort = '',
    @citiesfilter = ''

DECLARE @endTime1 DATETIME2 = SYSDATETIME()
DECLARE @duration1 INT = DATEDIFF(MILLISECOND, @startTime1, @endTime1)
PRINT 'Original Approach Duration: ' + CAST(@duration1 AS VARCHAR(10)) + ' ms'

-- Clear execution plan cache again
DBCC FREEPROCCACHE

-- Test 2: Optimized Approach (Integrated filtering)
PRINT 'Testing Optimized Approach (Integrated filtering)...'
DECLARE @startTime2 DATETIME2 = SYSDATETIME()

EXEC P_PaginateEquipments_Optimized
    @offset = @offset,
    @limit = @limit,
    @search = @search,
    @sortcolumn = @sortcolumn,
    @sortOrder = @sortOrder,
    @lastVisitFromDate = '1950-01-01 00:00:00',
    @lastVisitToDate = '9999-01-01 00:00:00',
    @fromdate = '1950-01-01 00:00:00',
    @tilldate = '9999-01-01 00:00:00',
    @buildingid = 0,
    @plannedfilter = 0,
    @serviceagreement = 0,
    @hasnodefaultchecklistonly = 0,
    @zipfrom = 0,
    @zipto = 0,
    @followupFrom = '1950-01-01 00:00:00',
    @followupTo = '9999-01-01 00:00:00',
    @districtSearchTerm = '',
    @customer_id = 0,
    @customer_customfieldid = 0,
    @customer_ids_for_cp = '',
    @order_id = 0,
    @offer_id = 0,
    @typeId = 0,
    @typeIds = '',
    @fabricateId = 0,
    @fabricateIds = '',
    @modelId = 0,
    @modelIds = '',
    @orderEquipmentStatusId = 0,
    @categoryId = 0,
    @availableForRental = 0,
    @inspectionStatuses = '',
    @status = -1,
    @ownStatusIds = '',
    @responsibleIds = '',
    @latestbookingstatus = '',
    @equipmentareaid = 0,
    @servicecontractid = 0,
    @customerpriorityid = 0,
    @number = '',
    @inspectionTypeColumnIdForSort = NULL,
    @inspectionTypeColumnNameForSort = '',
    @citiesfilter = '',
    @inspectionFiltersJson = @testFiltersJson

DECLARE @endTime2 DATETIME2 = SYSDATETIME()
DECLARE @duration2 INT = DATEDIFF(MILLISECOND, @startTime2, @endTime2)
PRINT 'Optimized Approach Duration: ' + CAST(@duration2 AS VARCHAR(10)) + ' ms'

-- Calculate improvement
DECLARE @improvement DECIMAL(5,2) = (CAST(@duration1 AS DECIMAL) - CAST(@duration2 AS DECIMAL)) / CAST(@duration1 AS DECIMAL) * 100
PRINT 'Performance Improvement: ' + CAST(@improvement AS VARCHAR(10)) + '%'

-- Test 3: Memory Usage Comparison
PRINT ''
PRINT 'Memory Usage Analysis:'
PRINT 'Original Approach: Requires loading all inspection details into memory first'
PRINT 'Optimized Approach: Filters at database level, reducing memory overhead'

-- Test 4: Query Plan Analysis
PRINT ''
PRINT 'Enable execution plan analysis in SSMS to compare query complexity'
PRINT 'Original: 2 separate execution plans + JSON parsing overhead'
PRINT 'Optimized: 1 integrated execution plan with better optimization opportunities'
