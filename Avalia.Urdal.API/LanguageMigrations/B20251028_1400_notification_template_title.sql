IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'notification' AND [Key] = 'employeeMonthlyExpenseReportShare')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], Po_Value, Sw_Value) VALUES (N'notification', N'employeeMonthlyExpenseReportShare', N'Employee monthly expense report share', N'Employee monthly expense report share', N'Employee monthly expense report share', N'Employee monthly expense report share')
END;