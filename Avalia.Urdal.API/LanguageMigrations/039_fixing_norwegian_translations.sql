
IF OBJECT_ID('tempdb..#TempTranslations') IS NOT NULL
    DROP TABLE #TempTranslations;
   
-- Create a temporary table to store translations
CREATE TABLE #TempTranslations (
	[SectionKey] NVARCHAR(100),
    [Key] NVARCHAR(100),
    [En_Value] NVARCHAR(MAX),
    [No_Value] NVARCHAR(MAX),
    [Po_Value] NVARCHAR(MAX),
    [Sw_Value] NVARCHAR(MAX)
);
-- Equipment section
-- Insert values into the temporary table
INSERT INTO #TempTranslations ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value])
VALUES 
    (N'checklist', N'addChecklist', N'Add checklist', N'Ny sjekkliste', N'Add checklist', N'Add checklist'),
    (N'checklist', N'checkbox', N'CheckBox', N'Avkr.boks', N'CheckBox', N'CheckBox'),
    (N'checklist', N'customizedChecklistDownloadName', N'Customized checklist download name', N'Filnavn til nedlasting', N'Customized checklist download name', N'Customized checklist download name'),
    (N'checklist', N'enterText', N'Enter text', N'Skriv tekst', N'Enter text', N'Enter text'),
    (N'checklist', N'enterTitleAndWidthOfColumn', N'Enter Title and Width Of Each Columns', N'Skriv in tittel og kollonnebredde', N'Enter Title and Width Of Each Columns', N'Enter Title and Width Of Each Columns'),
    (N'checklist', N'isMultiSelect', N'Is multiselect', N'Flervalg', N'Is multiselect', N'Is multiselect'),
    (N'checklist', N'noFieldsFound', N'No fields added!. Add some fields.', N'Ingenting er lagt til', N'No fields added!. Add some fields.', N'No fields added!. Add some fields.'),
    (N'checklist', N'select', N'Select', N'Velg', N'Select', N'Select'),
    (N'checklist', N'updateChecklist', N'Update checklist', N'Oppdater sjekkliste', N'Update checklist', N'Update checklist'),
    (N'checklist', N'valueForCalculation', N'Value for calculation', N'VErdi for beregning', N'Value for calculation', N'Value for calculation'),
    (N'checklist', N'yearinspection', N'Annual', N'Årskontroll', N'Annual', N'Annual'),
    (N'equipment', N'trackingDeviceDetails', N'Tracking device details', N'Sporingsenhet detaljer', N'Tracking device details', N'Tracking device details'),
    (N'equipment', N'trackingDeviceId', N'Device Id', N'Enhetsid', N'Device Id', N'Device Id'),
    (N'equipment', N'trackingRingDevice', N'Ring device', N'Ring enhet', N'Ring device', N'Ring device'),
    (N'equipment', N'trackingRestart', N'Restart', N'Omstart', N'Restart', N'Restart'),
    (N'equipment', N'trackingPowerOff', N'Power off', N'Skru av', N'Power off', N'Power off'),
    (N'equipment', N'trackingGoToMarker', N'Go to marker', N'Gå til markør', N'Go to marker', N'Go to marker'),
    (N'equipment', N'trackingSOSNumber', N'SOS number', N'SOS nummer', N'SOS number', N'SOS number'),
    (N'equipment', N'trackingDeviceOnline', N'Online', N'Online', N'Online', N'Online'),
    (N'equipment', N'trackingDeviceOffline', N'Offline', N'Offline', N'Offline', N'Offline'),
    (N'equipment', N'trackingLatitude', N'Latitude', N'Latitude', N'Latitude', N'Latitude'),
    (N'equipment', N'trackingLongitude', N'Longitude', N'Longitude', N'Longitude', N'Longitude'),
    (N'equipment', N'trackingBattery', N'Battery', N'Batteri', N'Battery', N'Battery'),
    (N'equipment', N'trackingAccuracy', N'Accuracy', N'Nøyaktighet', N'Accuracy', N'Accuracy'),
    (N'equipment', N'trackingTimestamp', N'Timestamp', N'Tidspunkt', N'Timestamp', N'Timestamp'),
    (N'equipment', N'trackingSOS', N'SOS', N'SOS', N'SOS', N'SOS'),
    (N'equipment', N'trackingDateTriggered', N'Date Triggered', N'Utløst dato', N'Date Triggered', N'Date Triggered'),
    (N'equipment', N'trackingDeviceStatus', N'Device status', N'Enhetsstatus', N'Device status', N'Device status'),
    (N'equipment', N'trackingServerStatus', N'Server status', N'Server status', N'Server status', N'Server status'),
    (N'equipment', N'trackingDeviceType', N'Device type', N'Enhetstype', N'Device type', N'Device type'),
    (N'inspection', N'inspectionDue', N'Valid until', N'Kontrollfrist', N'Valid until', N'Valid until'),
    (N'order', 
      N'updateOrderDateFromScheduledDates', 
      N'Update order date from scheduled dates', 
      N'Oppdater ordre dato fra planlagte datoer', 
      N'Update order date from scheduled dates', 
      N'Update order date from scheduled dates'),
    (N'common', N'trackerDashboard', N'Tracker Dashboard', N'Sporingsdashboard', N'Tracker Dashboard', N'Tracker Dashboard'),
    (N'equipment', N'trackingCloseSOS', N'Close SOS', N'Lukk SOS', N'Close SOS', N'Close SOS'),
    (N'order', N'trackingRefreshTrackers', N'Refresh trackers', N'Oppdater enheter', N'Refresh trackers', N'Refresh trackers');

-- Final script to insert or update values
SELECT * FROM #TempTranslations;-- Insert or update translations in the [dbo].[Translation] table using set-based operations
MERGE INTO [dbo].[Translation] AS Target
USING #TempTranslations AS Source
ON Target.[SectionKey] = Source.[SectionKey] AND Target.[Key] = Source.[Key]
WHEN MATCHED THEN
    UPDATE SET
        [No_Value] = CASE WHEN Target.[No_Value] = Source.[En_Value] THEN Source.[No_Value] ELSE Target.[No_Value] END
WHEN NOT MATCHED BY TARGET THEN
    INSERT ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value])
    VALUES (Source.[SectionKey], Source.[Key], Source.[En_Value], Source.[No_Value], Source.[Po_Value], Source.[Sw_Value]);

-- Drop the temporary table
DROP TABLE #TempTranslations;


-- UPDATE existing translations even if they have norwegian translations. Like corrections
UPDATE [dbo].[Translation] SET [No_Value] = N'Frist fra' WHERE [SectionKey] = 'hse' AND [Key] = 'deadlineFrom' AND [No_Value] = N'Frist Von'
UPDATE [dbo].[Translation] SET [No_Value] = N'Frist til' WHERE [SectionKey] = 'hse' AND [Key] = 'deadlineTo' AND [No_Value] = N'Frist Zu'
-- UPDATE [dbo].[Translation] SET [No_Value] = N'Gyldig til' WHERE [SectionKey] = 'inspection' AND [Key] = 'nextinspection' AND [No_Value] = N'Gyldig til'
