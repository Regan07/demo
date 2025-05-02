  Insert INTO [FieldCustomization] (Module, FieldName, Label, OrderIndex, IsVisible, IsRequired, IsVisibleInPwa, Type)
  VALUES ('equipment', 'synctopo', 'message.equipment.syncToPO', 45, 0, 0, 0, 'field');

Insert into SystemConfiguration_V2  ([KeyName],[Value]) values ('set_synctopo_flasg_as_true_while_equip_create', 'false');