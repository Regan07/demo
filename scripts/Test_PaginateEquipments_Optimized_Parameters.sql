-- Quick parameter verification for P_PaginateEquipments_Optimized
-- This script helps verify that all parameters are correctly defined

-- Test call with all parameters
DECLARE @result TABLE (Id INT)

INSERT INTO @result
EXEC P_PaginateEquipments_Optimized
    @offset = 0,
    @limit = 10,
    @search = '',
    @sortcolumn = 'Id',
    @sortOrder = 'ASC',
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
    @inspectionFiltersJson = NULL,
    @detailFilterApplied = 0,
    @inspectionFilterApplied = 0,
    @ids = ''

SELECT COUNT(*) AS ResultCount FROM @result
PRINT 'P_PaginateEquipments_Optimized test completed successfully!'
