Update [dbo].[Translation] Set 
	En_Value = 'Session has expired due to inactivity on 8 hours! Please login and proceed!',
	No_Value = 'Du er blitt logget ut etter 8 timer med inaktivitet. Vennligst logg inn igjen.'
Where SectionKey = 'login' AND [Key] = 'sessionexpired'
GO