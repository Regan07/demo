UPDATE [Translation] set [No_Value] = 'Vil du returnere varene til lager?' WHERE [SectionKey] = 'orderOverview' AND [Key] = 'sureToPutBackStock';

GO

UPDATE [Translation] set [No_Value] = 'Kreditere hele' WHERE [SectionKey] = 'invoice' AND [Key] = 'fullCredit';

GO

UPDATE [Translation] set [No_Value] = 'Del kreditere' WHERE [SectionKey] = 'invoice' AND [Key] = 'partialCredit';

GO

UPDATE [Translation] set [No_Value] = 'Velg type eller avbryt' WHERE [SectionKey] = 'invoice' AND [Key] = 'chooseCreditType';

GO
