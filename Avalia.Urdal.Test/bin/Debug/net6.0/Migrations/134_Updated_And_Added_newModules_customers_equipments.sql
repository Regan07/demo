--/customers
--/equipments
Go
update Modules set IsEnabled=0 where ModuleId in('equipments','buildings')
Go

IF EXISTS(select * from Modules where Path ='%/event_report%')            
BEGIN            
 update Modules set ModuleId='hse',IsEnabled=1 where Path = '%/event_report%'  
End                    
else            
begin  
	insert into Modules (Name,Type,IsEnabled,Path,Icon,ModuleId,Order_No) values('message.layout.evenReport',1,1,'/event_report','mdi-file-table-box-multiple-outline','hse',16)  
end 