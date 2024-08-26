Alter table ProductionProduct
Add
	CreatedOn datetime,
	WorkflowStates varchar(1000);

GO

Update ProductionProduct Set WorkflowStates = (Select States From ProductWorkFlow Where ProductWorkFlow.Id = (Select Workflow_Id from Product Where Product.Id = ProductionProduct.Product_Id));