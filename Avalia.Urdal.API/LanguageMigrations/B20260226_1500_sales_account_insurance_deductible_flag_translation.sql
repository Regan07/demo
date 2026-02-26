IF NOT EXISTS (SELECT [Key] FROM [dbo].[Translation] WHERE [SectionKey] = 'common' AND [Key] = 'isDefaultForInsuranceDeductible')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value)
    VALUES (N'common', N'isDefaultForInsuranceDeductible', N'Default for deductible in insurance case', N'Standard for egenandel i forsikringssaker', N'Default for deductible in insurance case', N'Default for deductible in insurance case')
END;
