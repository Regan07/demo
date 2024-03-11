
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
    (N'common', N'controlNumber', N'Control number', N'Kontrollnummer', N'Control number', N'Control number'),
    (N'common', N'reminder', N'Remainder', N'Påminnelse', N'Remainder', N'Remainder'),
    (N'common', N'thirtyMin', N'30 mins', N'30 min', N'30 mins', N'30 mins'),
    (N'common', N'oneHour', N'1 Hr', N'1 time', N'1 Hr', N'1 Hr'),
    (N'common', N'sendBySms', N'Send by sms', N'Send SMS', N'Send by sms', N'Send by sms'),
    (N'common', N'sendByEmail', N'Send by email', N'Send epost', N'Send by email', N'Send by email'),
    (N'equipment', N'inspectionDate', N'Inspection date', N'Kontrolldato', N'Inspection date', N'Inspection date'),
    (N'settings', N'equipmentStatus', N'Equipment status', N'Utstyrsstatus', N'Equipment status', N'Equipment status'),
    (N'layout', N'inspections', N'Inspections', N'Inspeksjoner', N'Inspections', N'Inspections'),
    (N'common', N'inspectedBy', N'Inspection by', N'Kontrollert av', N'Inspection by', N'Inspection by'),
    (N'admin', N'defaultInspection', N'Default inspection', N'Standard inspeksjon', N'Default inspection', N'Default inspection'),
    (N'admin', N'nextInspection', N'Next inspection', N'Neste kontroll', N'Next inspection', N'Next inspection'),
    (N'admin', N'inspectionByOrder', N'Inspection by order', N'Etter ordre', N'Inspection by order', N'Inspection by order'),
    (N'common', N'notControlled', N'Not controlled', N'Ikke kontrollert', N'Not controlled', N'Not controlled'),
    (N'common', N'notApproved', N'Not approved', N'Ikke godkjent', N'Not approved', N'Not approved'),
    (N'common', N'approved', N'Approved', N'Godkjent', N'Approved', N'Approved'),
    (N'common', N'repairedAndApproved', N'Repaired and approved', N'Reparert og Godkjent',  N'Repaired and approved', N'Repaired and approved'),
    (N'common', N'overdue', N'Overdue', N'Passert', N'Overdue', N'Overdue'),
    (N'common', N'addInspection', N'Add inspection', N'Ny inspeksjon', N'Add inspection', N'Add inspection'),
    (N'common', N'updateInspection', N'Update inspection', N'Rediger inspeksjon', N'Update inspection', N'Update inspection'),
    (N'common', N'equipmentInspection', N'Equipment inspection', N'Utstyrsinspeksjon', N'Equipment inspection', N'Equipment inspection'),
    (N'common', N'createInspection', N'Create inspection', N'Ny inspeksjon', N'Create inspection', N'Create inspection'),
    (N'common', N'equipmentNumber', N'Equipment number', N'Utstyrsnr', N'Equipment number', N'Equipment number'),
    (N'equipment', N'dailyChecklist', N'Daily checklist', N'Brukskontroll', N'Daily checklist', N'Daily checklist'),
    (N'equipment', N'fillDailyChecklist', N'Fill daily checklist', N'Utfør brukskontroll', N'Fill daily checklist', N'Fill daily checklist'),
    (N'equipment', N'equipName', N'Equip.name', N'Utstyrsnavn', N'Equip.name', N'Equip.name'),
    (N'checklist', N'owner', N'Owner', N'Firma/Eier', N'Owner', N'Owner'),
    (N'checklist', N'contact', N'Contact', N'Kontaktperson', N'Contact', N'Contact'),
    (N'checklist', N'department', N'Department', N'Avd./Sted', N'Department', N'Department'),
    (N'checklist', N'phone', N'Phone', N'Telefon', N'Phone', N'Phone'),
    (N'checklist', N'customerReferenceNr', N'Customer Ref.', N'Kunderef.', N'Customer Ref.', N'Customer Ref.'),
    (N'checklist', N'hourcount', N'Hourcount', N'Timeteller', N'Hourcount', N'Hourcount'),
    (N'checklist', N'fabricate', N'Fabricate', N'Fabrikat', N'Fabricate', N'Fabricate'),
    (N'checklist', N'model', N'Model', N'Modell', N'Model', N'Model'),
    (N'checklist', N'serialno', N'S.No.', N'Serienr', N'S.No.', N'S.No.'),
    (N'checklist', N'internalid', N'Internal Id', N'Internnr.', N'Internal Id', N'Internal Id'),
    (N'checklist', N'yearmodel', N'Year', N'Årsmodell', N'Year', N'Year'),
    (N'checklist', N'checkpointcomment', 
      N'NA:Not applicable, 0:OK, 1:To be fixed, no new inspection, 2:To be fixed, new inspection required, 3:Usage forbidden new inspection required',
      N'NA:Ikke relevant, 0:OK, 1:Feil rettes, ingen etterkontroll, 2:Feil rettes, krever etterkontroll, 3:Anbefalt bruksforbud, krever etterkontroll', 
      N'NA:Not applicable, 0:OK, 1:To be fixed, no new inspection, 2:To be fixed, new inspection required, 3:Usage forbidden new inspection required',
      N'NA:Not applicable, 0:OK, 1:To be fixed, no new inspection, 2:To be fixed, new inspection required, 3:Usage forbidden new inspection required'),
    (N'checklist', N'likeToUpdateOrderoverview', 
      N'Would you like to update Orderoverview?', 
      N'Vil du oppdatere ordregrunnlag?', 
      N'Would you like to update Orderoverview?', 
      N'Would you like to update Orderoverview?'),
    (N'checklist', N'updateOverview', N'Update orderoverview', N'Oppdater ordregrunnlag', N'Update orderoverview', N'Update orderoverview'),
    (N'checklist', N'selectNoOfProducts', 
      N'You can select upto 10 products!', 
      N'You can select upto 10 products!', 
      N'You can select upto 10 products!', 
      N'You can select upto 10 products!'),
    (N'checklist', N'useProducts', N'Use products', N'Bruk produkter', N'Use products', N'Use products'),
    (N'checklist', N'selectProducts', N'Select products', N'Velg produkter', N'Select products', N'Select products'),
    (N'checklist', N'BrukAnbefalt', N'Can use', N'Bruk anbefalt', N'Can use', N'Can use'),
    (N'checklist', N'includeInFillAndDrain', 
      N'Include in fill and drain', 
      N'Ta med i tapping/påfylling', 
      N'Include in fill and drain', 
      N'Include in fill and drain'),
    (N'checklist', N'isMachineServiceChecklist', 
      N'Machine service checklist', 
      N'Service sjekkliste', 
      N'Machine service checklist', 
      N'Machine service checklist'),
    (N'checklist', N'unhandledDefectsMsg',
      N'There are checkpoints with unresolved defects',
      N'Noen punkter er ikke utbedret',
      N'There are checkpoints with unresolved defects',
      N'There are checkpoints with unresolved defects'),
    (N'checklist', N'selectN_NoOfProducts', 
      N'You can select upto {number} products!', 
      N'Du kan velge opp til {number} produkter!', 
      N'You can select upto {number} products!', 
      N'You can select upto {number} products!'),
    (N'inspection', N'controllnumber', N'Insp. number', N'Kontrollnr', N'Insp. number', N'Insp. number'),
    (N'inspection', N'inspectiondate', N'Inspection date', N'Kontrolldato', N'Inspection date', N'Inspection date'),
    (N'inspection', N'brokenrepaired', N'Repaired', N'Mangler utbedret', N'Repaired', N'Repaired'),
    (N'inspection', N'nextinspection', N'Valid until', N'Gyldig til', N'Valid until', N'Valid until');

-- Final script to insert or update values
SELECT * FROM #TempTranslations;-- Insert or update translations in the [dbo].[Translation] table using set-based operations
MERGE INTO [dbo].[TestTranslations] AS Target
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
