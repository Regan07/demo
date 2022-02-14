update WebPage set Parent_Id=38 where id in (39,40)
GO
--Hide Facilities and Equipments (main, settings, and mobile menu pages)
update WebPage set IsEnabled=0 where id in (4,5,34,35,36,37,55,56)