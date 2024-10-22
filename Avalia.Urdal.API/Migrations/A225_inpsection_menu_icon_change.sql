
Update WebPage Set Icon = 'mdi-text-box-check-outline' where  [Path] = '/inspections';


Update WebPage Set Icon = 'mdi-text-box-outline' where [Path] = '/inspection-types';

Update WebPage Set Icon = 'mdi-text-box-check-outline' where Id = (Select top 1 Parent_Id From WebPage Where [Path] = '/inspection-types');