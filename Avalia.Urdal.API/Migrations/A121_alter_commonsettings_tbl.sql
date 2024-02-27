ALTER TABLE [CommonSetting] ADD 
	MachineChecklistFooter_InspectorSignature varchar(MAX),
	MachineChecklistFooter_ResponsibleSignature varchar(MAX),
	MachineChecklistFooter_CustomerSignature varchar(MAX),
	MachineChecklistFooter_Description varchar(MAX)
Go


-- Set default MachineChecklistFooter_Description value 
Update CommonSetting 
	Set
	MachineChecklistFooter_Description = 'Integritet - taushetserklæring ved sakkyndig kontroll. Om sakkyndig kontrollør får informasjon om tekniske-/forretningsmessige forhold i bedriften, bekreftes det at disse skal forbli mellom utfører og oppdragsgiver. Informasjonen skal ikke hindre at kontrollør kan utføre sin kontroll i henhold til forskrift nr. 703 § 13-4 og forskrift 706 § 8-6 med faglig integritet. Kontrollskjemaet er etter underskrifter en bekreftelse på dette av begge parter.'
Go