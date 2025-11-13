UPDATE notificationtemplate
SET 
    emailtemplate = '<p>Hei {EmployeeName}</p>
                     <p>Følgende oppgaver har frist {DueDate}</p>
                     <p>{Task_List}</p>
                     <p>{standard_footer}</p>',
    subject = 'Oppgaver til forfall'
WHERE typecode = 'Due_Task_Reminder'