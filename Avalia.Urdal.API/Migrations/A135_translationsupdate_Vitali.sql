-- Update menu translations
IF OBJECT_ID('tempdb..#TempTranslations') IS NOT NULL
    DROP TABLE #TempTranslations;
   
-- Create a temporary table to store translations
CREATE TABLE #TempTranslations (
	[Path] NVARCHAR(MAX),
  [En_Value] NVARCHAR(200),
  [No_Value] NVARCHAR(200),
  [Po_Value] NVARCHAR(200),
  [Sw_Value] NVARCHAR(200)
);
-- Equipment section
-- Insert values into the temporary table
INSERT INTO #TempTranslations ([Path], [En_Value], [No_Value], [Po_Value], [Sw_Value])
VALUES 
    ('/equipment_description_template', N'Equipment-Order description', N'Ordrebeskrivelse', N'Equipment-Order description', N'Equipment-Order description'),
    ('/inspections', N'Inspections', N'Inspeksjoner', N'Inspections', N'Inspections'),
    ('/field_customization', N'Field customization', N'Feltvalg', N'Field customization', N'Field customization'),
    ('/default_mail_contents', N'Default mail contents', N'Epost innhold', N'Default mail contents', N'Default mail contents'),
    ('/default_sms_contents', N'Default sms contents', N'SMS innhold', N'Default sms contents', N'Default sms contents'),
    ('/mail_templates', N'Mail templates', N'Epostmaler', N'Mail templates', N'Mail templates'),
    ('/first_page_template', N'First page templates', N'Førsteside', N'First page templates', N'First page templates'),
    ('/sms_templates', N'Sms templates', N'SMSmaler', N'Sms templates', N'Sms templates'),
    ('/default_term_contents', N'Default terms & text', N'Betingelser og ordretekst', N'Default terms & text', N'Default terms & text');

-- Final script to insert or update values
SELECT * FROM #TempTranslations;-- Insert or update translations in the [dbo].[Translation] table using set-based operations
MERGE INTO [dbo].[WebPage] AS Target
USING #TempTranslations AS Source
ON Target.[Path] = Source.[Path]
WHEN MATCHED THEN
    UPDATE SET
        [Name_NO] = CASE WHEN Target.[Name_NO] = Source.[En_Value] THEN Source.[No_Value] ELSE Target.[Name_NO] END;
-- Drop the temporary table
DROP TABLE #TempTranslations;

INSERT INTO WebPage (Name_EN, Name_NO, Name_PO, Name_SW, IsEnabled, Path, ModuleId, Icon, Order_No, Is_Mobile_Page, Parent_Id, Is_Setting_Page)
	VALUES ('Templates', 'Malverk', 'Templates', 'Templates', 1, NULL, NULL, 'mdi-text-box-edit-outline', 25, 0, 0, 1)

UPDATE WebPage
SET Parent_Id = (Select Parent_Id from WebPage where Name_NO = 'Malverk')
WHERE Path in (
  '/default_mail_contents',
  '/default_sms_contents',
  '/mail_templates',
  '/first_page_template',
  '/sms_templates',
  '/default_term_contents',
  '/notification_template'
);

UPDATE WebPage
SET Name_NO = 'Utleie'
WHERE Name_NO = 'Rental';