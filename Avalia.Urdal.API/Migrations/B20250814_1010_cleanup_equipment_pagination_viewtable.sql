DELETE EPV
	FROM  EquipmentPaginationView EPV
		  LEFT JOIN Equipment  ON EPV.EquipmentId = Equipment.Id
	WHERE Equipment.Id IS NULL;