# Claude Rules and Configuration for Urdal API Project

## Project Overview
This is a .NET 6.0 Web API project for the Urdal API system, which appears to be an enterprise resource planning (ERP) solution with extensive functionality including customer management, orders, invoicing, equipment tracking, and various integrations.

## Code Standards and Guidelines

### .NET Core Standards (v6.0+)
- Use nullable reference types where appropriate
- Prefer `record` types for DTOs when immutability is desired
- Use minimal APIs for simple endpoints
- Implement proper async/await patterns
- Follow dependency injection best practices
- Use configuration binding with strongly typed options

### Naming Conventions
- **Classes**: PascalCase (e.g., `CustomerController`, `OrderService`)
- **Methods**: PascalCase (e.g., `GetCustomerById`, `CreateOrder`)
- **Properties**: PascalCase (e.g., `CustomerId`, `OrderDate`)
- **Variables**: camelCase (e.g., `customerId`, `orderTotal`)
- **Private fields**: camelCase with underscore prefix (e.g., `_logger`, `_dbContext`)
- **Constants**: PascalCase (e.g., `DefaultPageSize`)
- **Interfaces**: PascalCase with 'I' prefix (e.g., `ICustomerService`, `IOrderRepository`)

### Code Quality Standards
- **Single Responsibility Principle**: Each class should have one reason to change
- **Dependency Injection**: Use constructor injection for dependencies
- **Async Operations**: Use async/await for I/O operations
- **Error Handling**: Use proper exception handling and logging
- **Validation**: Implement input validation using Data Annotations or FluentValidation
- **Testing**: Write unit tests for business logic

### Project Structure
- **Controllers**: Web API controllers following RESTful conventions
- **Services (BLL)**: Business logic layer with service classes
- **Repositories (DAL)**: Data access layer with repository pattern
- **DTOs**: Data transfer objects for API contracts
- **Extensions**: Extension methods and custom converters
- **Cache**: Caching services using Redis

### Database and Migrations
- SQL Server database with Entity Framework Core
- Database migrations are handled via SQL scripts in `Migrations/` and `AdminMigrations/` folders
- Always test migrations on a copy of production data
- Use stored procedures for complex queries (stored in `SqlStoredProcedures/`)

### Integrations and External Services
The project includes integrations with:
- Azure Storage and Azure AI Form Recognizer
- Microsoft Graph API
- SharePoint
- Various ERP systems (PowerOffice, Tripletex, Visma, etc.)
- Payment providers
- Shopify and other e-commerce platforms

### Testing and Coverage
- Unit tests are located in `Avalia.Urdal.Test/`
- Use the coverage report commands found in `coverage-report-cmds.txt`
- Aim for high test coverage on business logic

### Build and Deployment Commands
- **Build**: `dotnet build`
- **Test**: `dotnet test`
- **Run**: `dotnet run --project Avalia.Urdal.API`

### Security Guidelines
- Use proper authentication and authorization
- Validate all inputs
- Never log sensitive information
- Use HTTPS for all communications
- Follow OWASP security guidelines

### Performance Considerations
- Use caching appropriately (Redis integration available)
- Implement pagination for large data sets
- Use async/await for I/O operations
- Monitor with Application Insights/New Relic

### Code Review Checklist
- [ ] Follows .NET 6.0+ best practices
- [ ] Proper naming conventions used
- [ ] Single responsibility principle followed
- [ ] Async/await used for I/O operations
- [ ] Proper error handling implemented
- [ ] Input validation in place
- [ ] Unit tests written for new functionality
- [ ] No sensitive information in logs
- [ ] Performance impact considered
- [ ] Security implications reviewed

## Additional Notes
- The project uses Hangfire for background jobs
- Swagger is configured for API documentation
- Multiple environment configurations available (Development, Staging, Production)
- Extensive multi-language support with translation system
- Complex permission and role-based access control system

## DESIRED RULES
1. First think through the problem, read the codebase for relevant files, and write a plan to tasks/todo.md.
2. The plan should have a list of todo items that you can check off as you complete them
3. Before you begin working, check in with me and I will verify the plan.
4. Then, begin working on the todo items, marking them as complete as you go.
5. On every step of the way just give me a high level explanation of what changes you made
6. Make every task and code change you do as simple as possible. We want to avoid making any massive or complex changes. Every change should impact as little code as possible. Everything is about simplicity.
7. Finally, add a review section to the [todo.md](http://todo.md/) file with a summary of the changes you made and any other relevant information.