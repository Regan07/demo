Alter table ProductionProduct
Add
	CreatedOn datetime,
	Workflow_Id int,
	WorkflowStates varchar(1000);

GO

Update ProductionProduct Set WorkflowStates = (Select States From ProductWorkFlow Where ProductWorkFlow.Id = (Select Workflow_Id from Product Where Product.Id = ProductionProduct.Product_Id));


Update ProductionProduct Set Workflow_Id = (Select Workflow_Id from Product Where Product.Id = ProductionProduct.Product_Id);