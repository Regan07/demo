
Update [WebPage] Set IsEnabled = 0  Where Path = '/servicecontracts' OR  Path = '/servicecontract_settings' OR  Path = '/servicecontract_type' OR  Path = '/servicecontracts'
									OR Id IN (Select Parent_Id From [WebPage] Where   Path = '/servicecontracts' OR  Path = '/servicecontract_settings' OR  Path = '/servicecontract_type' OR  Path = '/servicecontracts')