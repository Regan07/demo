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
  (N'common', N'sendBy', N'Send by', N'Send som', N'Send by', N'Send by'),
  (N'equipment', N'inspectionInterval', N'Inspection interval', N'Kontrollintervall',  N'Inspection interval', N'Inspection interval'),
  (N'equipment', N'exportForBarcodePrint', N'Export for barcode printing', N'Eksporter til QR utskrift',  N'Export for barcode printing', N'Export for barcode printing'),
  (N'equipment', N'equipmentQrCodeFormat', N'Equipment QR code Format', N'Utstyrs QR kode',  N'Equipment QR code Format', N'Equipment QR code Format'),
  (N'equipment', N'sensorDetails', N'Sensor details', N'Sensor detaljer',  N'Sensor details', N'Sensor details'),
  (N'equipment', N'minTemperature', N'Min temperature', N'MIN Temperatur',  N'Min temperature', N'Min temperature'),
  (N'equipment', N'maxTemperature', N'Max temperature', N'MAX Temperatur',  N'Max temperature', N'Max temperature'),
  (N'equipment', N'createDeviationForTemperature', 
    N'Create deviation on temperature exceeding or decreasing', 
    N'Opprett temperaturavvik. (Utenfor Min/Max)',  
    N'Create deviation on temperature exceeding or decreasing', 
    N'Create deviation on temperature exceeding or decreasing'),
  (N'equipment', N'minBattery', N'Min battery', N'Batteri MIN',  N'Min battery', N'Min battery'),
  (N'equipment', N'maxBattery', N'Max battery', N'Batteri MAX',  N'Max battery', N'Max battery'),
  (N'equipment', N'createDeviationForBattery', 
    N'Create deviation on battery exceeding or decreasing', 
    N'Opprett batteriavvik. (Utenfor Min/Max)',  
    N'Create deviation on battery exceeding or decreasing', 
    N'Create deviation on battery exceeding or decreasing'),
  (N'equipment', N'equipmentNotFound', 
    N'Equipment with this barcode not found', 
    N'Utstyr med denne QRkoden er ikke funnet',  
    N'Equipment with this barcode not found', 
    N'Equipment with this barcode not found'),
  (N'equipment', N'areSureToPause', 
    N'Are you sure want to pause this rental?', 
    N'Vil du sette utleie på pause?',  
    N'Are you sure want to pause this rental?', 
    N'Are you sure want to pause this rental?'),
  (N'equipment', N'areSureToResume', 
    N'Are you sure want to resume this rental?', 
    N'Vil du starte utleie?', 
    N'Are you sure want to resume this rental?', 
    N'Are you sure want to resume this rental?'),
  (N'equipment', N'nextInspectionOn', N'Next inspection on', N'Neste kontroll',  N'Next inspection on', N'Next inspection on'),
  (N'equipment', N'nextInspectionFrom', N'Next inspection from', N'Neste kontroll fra',  N'Next inspection from', N'Next inspection from'),
  (N'equipment', N'nextInspectionTill', N'Next inspection till', N'Neste kontroll til',  N'Next inspection till', N'Next inspection till'),
  (N'equipment', N'scheduledDate', N'Scheduled date', N'Planlagt',  N'Scheduled date', N'Scheduled date'),
  (N'equipment', N'imageUpload', N'Upload equipment image', N'Last opp bilde',  N'Upload equipment image', N'Upload equipment image'),
  (N'inspection', N'withoutOrderOnly', N'Without order only', N'Uten ordre',  N'Without order only', N'Without order only'),
  (N'inspection', N'relateToOrder', N'Relate to order', N'Relater til ordre',  N'Relate to order', N'Relate to order'),
  (N'inspection', N'finalizeMessage', 
    N'Cannot finalize/approve before inspection date', 
    N'Kan ikke godkjenne før kontrolldato',  
    N'Cannot finalize/approve before inspection date', 
    N'Cannot finalize/approve before inspection date'),
  (N'inspection', N'finalize', N'Finalize', N'Fullfør',  N'Finalize', N'Finalize'),
  (N'inspection', N'unLock', N'Unlock', N'Lås opp',  N'Unlock', N'Unlock'),
  (N'inspection', N'approve', N'Approve', N'Godkjenn',  N'Approve', N'Approve'),
  (N'inspection', N'repairAndApprove', N'Repair & approve', N'Reparert og godkjent',  N'Repair & approve', N'Repair & approve'),
  (N'inspection', N'checkpointsHasDefectsMsg', 
    N'There are checklist(s) with {defectsCount} defects not handled!', 
    N'Sjekklister med {defectsCount} feil er funnet!', 
    N'There are checklist(s) with {defectsCount} defects not handled!', 
    N'There are checklist(s) with {defectsCount} defects not handled!'),
  (N'inspection', N'upcomingInspections', N'Upcoming inspections', N'Kommende kontroll',  N'Upcoming inspections', N'Upcoming inspections'),
  (N'inspection', N'archivingChecklistsMsg', N'Archived checklist will updated soon', N'Arkivert sjekkliste vil bli oppdatert',  N'Archived checklist will updated soon', N'Archived checklist will updated soon'),
  (N'inspection', N'defectsToBeHandledMsg', 
    N'There are defects in the inspection that require your attention. Please unlock the checklist(s) to handle.', 
    N'Det finnes feil i kontrollpunter. Lås opp inspeksjon for å endre.',  
    N'There are defects in the inspection that require your attention. Please unlock the checklist(s) to handle.', 
    N'There are defects in the inspection that require your attention. Please unlock the checklist(s) to handle.'),
  (N'inspection', N'noChecklistFoundForInspection', 
    N'Checklist is not found for the inspection. Please add checklist!', 
    N'Ingen sjekklister er funnet. Vennligst legg til.',  
    N'Checklist is not found for the inspection. Please add checklist!', 
    N'Checklist is not found for the inspection. Please add checklist!'),
  (N'inspection', N'checklistsNotCompleted', 
    N'There is/are checklist(s) not completed. Please complete and proceed.', 
    N'Sjekkliste(r) er ikke fullført.', 
    N'There is/are checklist(s) not completed. Please complete and proceed.', 
    N'There is/are checklist(s) not completed. Please complete and proceed.'),
  (N'inspection', N'openInspectionFound', 
    N'Open inspection found', 
    N'Det finnes åpen inspeksjon',  
    N'Open inspection found', 
    N'Open inspection found'),
  (N'inspection', N'openInspectionFoundWithStatusMsg', 
    N'There is an open inspection found with status <strong>{inspectionStatus}</strong>.', 
    N'Det finnes en åpen inspeksjon med status <strong>{inspectionStatus}</strong>',  
    N'There is an open inspection found with status <strong>{inspectionStatus}</strong>.', 
    N'There is an open inspection found with status <strong>{inspectionStatus}</strong>.'),
  (N'inspection', N'openExisting', N'Open existing', N'Åpen eksisterende',  N'Open existing', N'Open existing')
  ;

-- Final script to insert or update values
SELECT * FROM #TempTranslations;-- Insert or update translations in the [dbo].[Translation] table using set-based operations
MERGE INTO [dbo].[Translation] AS Target
USING #TempTranslations AS Source
ON Target.[SectionKey] = Source.[SectionKey] AND Target.[Key] = Source.[Key]
WHEN MATCHED THEN
    UPDATE SET
        [No_Value] = CASE WHEN Target.[No_Value] = Source.[En_Value] THEN Source.[No_Value] ELSE Target.[No_Value] END,
        [Po_Value] = CASE WHEN Target.[Po_Value] IS NULL THEN Source.[En_Value] ELSE Target.[Po_Value] END,
        [Sw_Value] = CASE WHEN Target.[Sw_Value] IS NULL THEN Source.[En_Value] ELSE Target.[Sw_Value] END
WHEN NOT MATCHED BY TARGET THEN
    INSERT ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value])
    VALUES (Source.[SectionKey], Source.[Key], Source.[En_Value], Source.[No_Value], Source.[Po_Value], Source.[Sw_Value]);

-- Drop the temporary table
DROP TABLE #TempTranslations;


-- UPDATE existing translations even if they have norwegian translations. Like corrections
UPDATE [dbo].[Translation] SET [En_Value] = N'Payment due' WHERE [SectionKey] = 'reports' AND [Key] = 'dueDate' AND [En_Value] = N'Forfallsdato';
UPDATE [dbo].[Translation] SET [En_Value] = N'Payment due' WHERE [SectionKey] = 'invoicePdf' AND [Key] = 'dueDate' AND [En_Value] = N'Forfallsdato';
UPDATE [dbo].[Translation] SET [En_Value] = N'Telephone' WHERE [SectionKey] = 'invoicePdf' AND [Key] = 'telePhone' AND [En_Value] = [No_Value];
UPDATE [dbo].[Translation] SET [En_Value] = N'Email' WHERE [SectionKey] = 'invoicePdf' AND [Key] = 'emailLabel' AND [En_Value] = [No_Value];
UPDATE [dbo].[Translation] SET [En_Value] = N'Sender' WHERE [SectionKey] = 'invoicePdf' AND [Key] = 'sender' AND [En_Value] = [No_Value];
UPDATE [dbo].[Translation] SET [En_Value] = N'VAT reg. number' WHERE [SectionKey] = 'invoicePdf' AND [Key] = 'orgNumber' AND [En_Value] = [No_Value];
UPDATE [dbo].[Translation] SET [En_Value] = N'' WHERE [SectionKey] = 'invoicePdf' AND [Key] = 'businessRegister' AND [En_Value] = [No_Value];
UPDATE [dbo].[Translation] SET [En_Value] = N'Accoun NO' WHERE [SectionKey] = 'invoicePdf' AND [Key] = 'accountNo' AND [En_Value] = [No_Value];
UPDATE [dbo].[Translation] SET [En_Value] = N'Invoice' WHERE [SectionKey] = 'invoicePdf' AND [Key] = 'Invoice' AND [En_Value] = [No_Value];
UPDATE [dbo].[Translation] SET [En_Value] = N'Visiting address' WHERE [SectionKey] = 'invoicePdf' AND [Key] = 'visitingAddress' AND [En_Value] = [No_Value];
UPDATE [dbo].[Translation] SET [En_Value] = N'Postal address' WHERE [SectionKey] = 'invoicePdf' AND [Key] = 'postalAddress' AND [En_Value] = [No_Value];
UPDATE [dbo].[Translation] SET [En_Value] = N'Telephone' WHERE [SectionKey] = 'invoicePdf' AND [Key] = 'telephoneNumber' AND [En_Value] = [No_Value];
UPDATE [dbo].[Translation] SET [En_Value] = N'Invoice amount' WHERE [SectionKey] = 'invoicePdf' AND [Key] = 'invoiceAmount' AND [En_Value] = [No_Value];
UPDATE [dbo].[Translation] SET [En_Value] = N'Payment reminder' WHERE [SectionKey] = 'invoicePdf' AND [Key] = 'paymentReminder' AND [En_Value] = [No_Value];
UPDATE [dbo].[Translation] SET [En_Value] = N'We have not registered your payment for this invoice. We ask that outstanding amounts be paid in immediately. If you have paid within the last few days, please disregard this inquiry.' 
  WHERE [SectionKey] = 'invoicePdf' AND [Key] = 'paymentReminderMessage' AND [En_Value] = [No_Value];

UPDATE [dbo].[Translation] SET [En_Value] = N'Sum hours' WHERE [SectionKey] = 'reports' AND [Key] = 'sumTimer' AND [En_Value] = [No_Value];
UPDATE [dbo].[Translation] SET [En_Value] = N'Product No' WHERE [SectionKey] = 'reports' AND [Key] = 'prodNo' AND [En_Value] = [No_Value];
UPDATE [dbo].[Translation] SET [En_Value] = N'Machine name' WHERE [SectionKey] = 'reports' AND [Key] = 'machineName' AND [En_Value] = [No_Value];
UPDATE [dbo].[Translation] SET [En_Value] = N'Invoice details' WHERE [SectionKey] = 'reports' AND [Key] = 'invoiceInformation' AND [En_Value] = [No_Value];
UPDATE [dbo].[Translation] SET [En_Value] = N'Bank account' WHERE [SectionKey] = 'reports' AND [Key] = 'bankAccount' AND [En_Value] = [No_Value];
UPDATE [dbo].[Translation] SET [En_Value] = N'Amount' WHERE [SectionKey] = 'reports' AND [Key] = 'amount' AND [En_Value] = [No_Value];
UPDATE [dbo].[Translation] SET [En_Value] = N'Billing details' WHERE [SectionKey] = 'reports' AND [Key] = 'billingInformation' AND [En_Value] = [No_Value];
UPDATE [dbo].[Translation] SET [En_Value] = N'VAT Rate' WHERE [SectionKey] = 'reports' AND [Key] = 'vatRate' AND [En_Value] = [No_Value];
UPDATE [dbo].[Translation] SET [En_Value] = N'Basis' WHERE [SectionKey] = 'reports' AND [Key] = 'basis' AND [En_Value] = [No_Value];
UPDATE [dbo].[Translation] SET [En_Value] = N'VAT' WHERE [SectionKey] = 'reports' AND [Key] = 'mva' AND [En_Value] = [No_Value];
UPDATE [dbo].[Translation] SET [En_Value] = N'Total ex.VAT' WHERE [SectionKey] = 'reports' AND [Key] = 'sumExclMva' AND [En_Value] = [No_Value];
UPDATE [dbo].[Translation] SET [En_Value] = N'Total VAT' WHERE [SectionKey] = 'reports' AND [Key] = 'sumMva' AND [En_Value] = [No_Value];
UPDATE [dbo].[Translation] SET [En_Value] = N'Rounding' WHERE [SectionKey] = 'reports' AND [Key] = 'rounding' AND [En_Value] = [No_Value];
UPDATE [dbo].[Translation] SET [En_Value] = N'Invoice total' WHERE [SectionKey] = 'reports' AND [Key] = 'totalPay' AND [En_Value] = [No_Value];
UPDATE [dbo].[Translation] SET [En_Value] = N'' WHERE [SectionKey] = 'reports' AND [Key] = '' AND [En_Value] = [No_Value];
UPDATE [dbo].[Translation] SET [En_Value] = N'' WHERE [SectionKey] = 'reports' AND [Key] = '' AND [En_Value] = [No_Value];

UPDATE [dbo].[Translation] SET [No_Value] = N'Forbruk 12 måneder' WHERE [SectionKey] = 'reports' AND [Key] = 'monthUsage' AND [En_Value] = [No_Value];
UPDATE [dbo].[Translation] SET [No_Value] = N'Vis total uten ordre' WHERE [SectionKey] = 'reports' AND [Key] = 'onlySumWithoutOrders' AND [En_Value] = [No_Value];

-- UPDATE [dbo].[Translation] SET [No_Value] = N'Gyldig til' WHERE [SectionKey] = 'inspection' AND [Key] = 'nextinspection' AND [No_Value] = N'Gyldig til'
