UPDATE notificationtemplate
SET 
    emailtemplate = '<p>Dear {EmployeeName},</p>
                     <p>This is a summary of expertise that are nearing expiry:</p>
                     <p>{Expertise_List}</p>
                     <p>Please take the necessary action to renew them.</p>
                     <p>Thanks!</p>
                     <p>{standard_footer}</p>',
    subject = 'Expertise expiry reminder'
WHERE typecode = 'Expertise_Expires_Reminder';