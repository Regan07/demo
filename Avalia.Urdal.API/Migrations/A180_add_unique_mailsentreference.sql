CREATE UNIQUE NONCLUSTERED INDEX idx_mailid_notnull
ON [MailSentHistory](MailId)
WHERE MailId IS NOT NULL;