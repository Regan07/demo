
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

    (N'orderOverview', N'fixedPriceOrder', N'Fixed price order', N'Fastpris', N'Fixed price order', N'Fixed price order'),
    (N'orderOverview', N'fixedPrice', N'Fixed price', N'Fastpris', N'Fixed price', N'Fixed price'),
    (N'invoice', N'earningOnCost', N'Earning on cost', N'Avanse', N'Earning on cost', N'Earning on cost'),
    (N'order', N'excludedFromInvoice', N'Excluded from invoice', N'Ikke fakturerbar', N'Excluded from invoice', N'Excluded from invoice'),
    (N'order', N'notExcludedFromInvoice', N'Not excluded from invoice', N'Til fakturering', N'Not excluded from invoice', N'Not excluded from invoice'),
    (N'invoice', N'hoursFilled', N'Hours filled', N'Timer ført', N'Hours filled', N'Hours filled'),
    (N'order', N'orderLineCreatedDate',
    N'Orderline created date',
    N'Lagt til grunnlaget',
    N'Orderline created date',
    N'Orderline created date'),
    (N'warehouse', N'nozone', N'No zone', N'Ingen', N'No zone', N'No zone'),
    (N'orderOverview', N'includeToFixedPrice', N'Include to fixed price', N'Include to fixed price', N'Include to fixed price', N'Include to fixed price'),
    (N'orderOverview', N'includeToFixedPriceInfo', 
    N'Selected rows will be included in fixed price deal', 
    N'Valgte linjer vil være en del av fastprisavtale.', 
    N'Include to fixed price info', 
    N'Include to fixed price info'),
    (N'orderOverview', N'excludeFromFixedPrice', N'Exclude from fixed price (Addon)', N'Exclude from fixed price (Addon)', N'Exclude from fixed price (Addon)', N'Exclude from fixed price (Addon)'),
    (N'orderOverview', N'excludeFromFixedPriceInfo', 
    N'Selected rows will be excluded from fixed price deal and shown as addon', 
    N'Valgte linjer vil bli ekskludert fra avtale og registrert som tillegg.', 
    N'Exclude from fixed price info', 
    N'Exclude from fixed price info'),
    (N'warehouse', N'createSupplierOrder', N'Create supplier order', N'Opprett innkjøp', N'Create supplier order', N'Create supplier order'),
    (N'orderOverview', N'packageInfo', N'Package info', N'Valgte linjer vil bli lagt til i en pakke.', N'Package info', N'Package info'),
    (N'orderOverview', N'packagePerGroupInfo',
    N'Package per group info',
    N'Vil gruppere produkter per produktgruppe og legge dem inn i separate pakker',
    N'Package per group info',
    N'Package per group info'),
    (N'orderOverview', N'fixedPriceInfo', 
    N'Will mark order as fixed price. Hours and products can either be included or excluded.',
    N'Vil merke ordre som fastpris. Timer og produkter kan da enten inkluderes eller legges til som tillegg',
    N'Fixed price info', N'Fixed price info'),
    (N'orderOverview', N'freeTextProduct', N'Hit tab/enter to add free text product!', N'Trykk TAB/Enter for å legge til fritekst linje', N'Hit tab/enter to add free text product!', N'Hit tab/enter to add free text product!');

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
UPDATE [dbo].[Translation] set [No_Value] = 'Dette er en kostpris kunde. Rabatter og avanse er deaktivert. Vennligst endre kundetype for å aktivere dette' WHERE [SectionKey] = 'pricesInfo' AND [Key] = 'setCostEnabled';
UPDATE [dbo].[Translation] set [No_Value] = 'Ikke leverte timer' WHERE [SectionKey] = 'common' AND [Key] = 'showNotDelivered';
UPDATE [dbo].[Translation] set [No_Value] = 'SMS logg' WHERE [SectionKey] = 'sms' AND [Key] = 'smsHistory';
UPDATE [dbo].[Translation] set [No_Value] = 'Prishistorikk' WHERE [SectionKey] = 'products' AND [Key] = 'priceHistory';
UPDATE [dbo].[Translation] set [No_Value] = 'Historikk' WHERE [SectionKey] = 'invoice' AND [Key] = 'history';
-- UPDATE [dbo].[Translation] SET [No_Value] = N'Gyldig til' WHERE [SectionKey] = 'inspection' AND [Key] = 'nextinspection' AND [No_Value] = N'Gyldig til'
