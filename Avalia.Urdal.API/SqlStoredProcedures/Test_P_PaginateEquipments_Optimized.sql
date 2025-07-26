-- Test script for P_PaginateEquipments_Optimized to verify column name issues are resolved
-- This tests basic functionality without any complex filters

DECLARE @TestOffset INT = 0
DECLARE @TestLimit INT = 10
DECLARE @TestSearch VARCHAR(255) = ''
DECLARE @TestSortColumn NVARCHAR(MAX) = 'Id'
DECLARE @TestSortOrder NVARCHAR(MAX) = 'ASC'
DECLARE @TestLastVisitFromDate VARCHAR(50) = '1950-01-01 00:00:00'
DECLARE @TestLastVisitToDate VARCHAR(50) = '9999-01-01 00:00:00'
DECLARE @TestFromDate VARCHAR(50) = '1950-01-01 00:00:00'
DECLARE @TestTillDate VARCHAR(50) = '9999-01-01 00:00:00'
DECLARE @TestBuildingId INT = 0
DECLARE @TestPlannedFilter INT = 0
DECLARE @TestServiceAgreement BIT = 0
DECLARE @TestHasNoDefaultChecklistOnly BIT = 0
DECLARE @TestZipFrom INT = 0
DECLARE @TestZipTo INT = 0
DECLARE @TestFollowupFrom VARCHAR(50) = '1950-01-01 00:00:00'
DECLARE @TestFollowupTo VARCHAR(50) = '9999-01-01 00:00:00'
DECLARE @TestDistrictSearchTerm VARCHAR(255) = ''
DECLARE @TestCustomerId INT = 0
DECLARE @TestCustomerCustomFieldId INT = 0
DECLARE @TestCustomerIdsForCp VARCHAR(255) = ''
DECLARE @TestOrderId INT = 0
DECLARE @TestOfferId INT = 0
DECLARE @TestTypeId INT = 0
DECLARE @TestTypeIds VARCHAR(MAX) = ''
DECLARE @TestFabricateId INT = 0
DECLARE @TestFabricateIds VARCHAR(MAX) = ''
DECLARE @TestModelId INT = 0
DECLARE @TestModelIds VARCHAR(MAX) = ''
DECLARE @TestOrderEquipmentStatusId INT = 0
DECLARE @TestCategoryId INT = 0
DECLARE @TestAvailableForRental BIT = 0
DECLARE @TestInspectionStatuses NVARCHAR(MAX) = ''
DECLARE @TestStatus INT = -1
DECLARE @TestOwnStatusIds VARCHAR(MAX) = ''
DECLARE @TestResponsibleIds VARCHAR(MAX) = ''
DECLARE @TestLatestBookingStatus VARCHAR(MAX) = ''
DECLARE @TestEquipmentAreaId INT = 0
DECLARE @TestServiceContractId INT = 0
DECLARE @TestCustomerPriorityId INT = 0
DECLARE @TestNumber VARCHAR(100) = ''
DECLARE @TestInspectionTypeColumnIdForSort INT = NULL
DECLARE @TestInspectionTypeColumnNameForSort VARCHAR(MAX) = ''
DECLARE @TestCitiesFilter VARCHAR(MAX) = ''
DECLARE @TestInspectionFiltersJson NVARCHAR(MAX) = NULL
DECLARE @TestDetailFilterApplied INT = 0
DECLARE @TestInspectionFilterApplied INT = 0
DECLARE @TestIds VARCHAR(MAX) = ''

PRINT 'Testing P_PaginateEquipments_Optimized with basic parameters...'

BEGIN TRY
    EXEC [dbo].[P_PaginateEquipments_Optimized]
        @offset = @TestOffset,
        @limit = @TestLimit,
        @search = @TestSearch,
        @sortcolumn = @TestSortColumn,
        @sortOrder = @TestSortOrder,
        @lastVisitFromDate = @TestLastVisitFromDate,
        @lastVisitToDate = @TestLastVisitToDate,
        @fromdate = @TestFromDate,
        @tilldate = @TestTillDate,
        @buildingid = @TestBuildingId,
        @plannedfilter = @TestPlannedFilter,
        @serviceagreement = @TestServiceAgreement,
        @hasnodefaultchecklistonly = @TestHasNoDefaultChecklistOnly,
        @zipfrom = @TestZipFrom,
        @zipto = @TestZipTo,
        @followupFrom = @TestFollowupFrom,
        @followupTo = @TestFollowupTo,
        @districtSearchTerm = @TestDistrictSearchTerm,
        @customer_id = @TestCustomerId,
        @customer_customfieldid = @TestCustomerCustomFieldId,
        @customer_ids_for_cp = @TestCustomerIdsForCp,
        @order_id = @TestOrderId,
        @offer_id = @TestOfferId,
        @typeId = @TestTypeId,
        @typeIds = @TestTypeIds,
        @fabricateId = @TestFabricateId,
        @fabricateIds = @TestFabricateIds,
        @modelId = @TestModelId,
        @modelIds = @TestModelIds,
        @orderEquipmentStatusId = @TestOrderEquipmentStatusId,
        @categoryId = @TestCategoryId,
        @availableForRental = @TestAvailableForRental,
        @inspectionStatuses = @TestInspectionStatuses,
        @status = @TestStatus,
        @ownStatusIds = @TestOwnStatusIds,
        @responsibleIds = @TestResponsibleIds,
        @latestbookingstatus = @TestLatestBookingStatus,
        @equipmentareaid = @TestEquipmentAreaId,
        @servicecontractid = @TestServiceContractId,
        @customerpriorityid = @TestCustomerPriorityId,
        @number = @TestNumber,
        @inspectionTypeColumnIdForSort = @TestInspectionTypeColumnIdForSort,
        @inspectionTypeColumnNameForSort = @TestInspectionTypeColumnNameForSort,
        @citiesfilter = @TestCitiesFilter,
        @inspectionFiltersJson = @TestInspectionFiltersJson,
        @detailFilterApplied = @TestDetailFilterApplied,
        @inspectionFilterApplied = @TestInspectionFilterApplied,
        @ids = @TestIds

    PRINT 'SUCCESS: P_PaginateEquipments_Optimized executed without column name errors!'
    
END TRY
BEGIN CATCH
    PRINT 'ERROR occurred during execution:'
    PRINT 'Error Number: ' + CAST(ERROR_NUMBER() AS VARCHAR(10))
    PRINT 'Error Message: ' + ERROR_MESSAGE()
    PRINT 'Error Line: ' + CAST(ERROR_LINE() AS VARCHAR(10))
END CATCH

PRINT 'Test completed.'
