# DotNet_First_Project
# Things to Learn 
- Controllers · Routing · Middleware · Authentication
- Validation · Business Rules · Dependency Injection
- DbContext · Entities · LINQ · Migrations
- Tables · Relationships · Constraints · SQL (In Postgres)

1. To run project
 - dotnet build 
 - dotnet run / dotnet watch run 
 - dotnet tool uninstall --global dotnet-ef (to remove any package)

2. For check DB connection 
 - dotnet ef migrations add InitialCreate
 - add migration initialMigration 
 - dotnet ef database update (for migration)