-- Insert new notification template for Employee Monthly Expense Share
INSERT INTO NotificationTemplate (Title, TypeCode, Subject, EmailTemplate, SMSTemplate, IsActive) 
VALUES (
    'message.notification.employeeMonthlyExpenseReportShare',
    'Employee_Monthly_Expense_Report_Share',
    'Rapport Utlegg - {EmployeeName}',
    'Hi, <br/> Please find the attached expense report for {EmployeeName} generated on {Date}',
    NULL,
    1
)
GO
