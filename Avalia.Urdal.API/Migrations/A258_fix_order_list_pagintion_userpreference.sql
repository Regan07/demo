BEGIN TRY
    -- Update the JSON content with REPLACE method
    UPDATE UserPreference
    SET Content = REPLACE(
                    REPLACE(Content, '"sortBy":["name"]', '"sortBy":["OfferNameNumber"]'),
                    '"sortDesc":[false]', '"sortDesc":[true]'
                  )
    WHERE Identifier = 'web_offer_list_filters_pagination';

	UPDATE UserPreference
    SET Content = REPLACE(
                    REPLACE(Content, '"sortBy":["number"]', '"sortBy":["OfferNameNumber"]'),
                    '"sortDesc":[false]', '"sortDesc":[true]'
                  )
    WHERE Identifier = 'web_offer_list_filters_pagination';

    PRINT 'Update successful.';
END TRY
BEGIN CATCH
    -- Handle errors during the update
    PRINT 'An error occurred: ' + ERROR_MESSAGE();
    PRINT 'Error Number: ' + CAST(ERROR_NUMBER() AS NVARCHAR);
    PRINT 'Error Severity: ' + CAST(ERROR_SEVERITY() AS NVARCHAR);
    PRINT 'Error State: ' + CAST(ERROR_STATE() AS NVARCHAR);
    PRINT 'Error Line: ' + CAST(ERROR_LINE() AS NVARCHAR);
    PRINT 'Error Procedure: ' + ISNULL(ERROR_PROCEDURE(), 'N/A');
END CATCH;