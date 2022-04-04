Update WebPage Set IsEnabled = 1 where Path = '/buildings'
Update WebPage Set IsEnabled = 1 where Path = '/equipments'

Update WebPage Set Name_EN = 'Orders' where Path = '/orders'
Update WebPage Set Name_EN = 'Ordre' where Path = '/orders'

Update SystemConfiguration Set HasProjectModule = true
Update SystemConfiguration Set HasEquipmentAndFacilityAddress = true