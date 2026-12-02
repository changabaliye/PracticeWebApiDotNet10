# .NET Web API Interview Playground

## Requirements
.NET 10 SDK, and Visual Studio 2026 with ASP.NET and web development workload (or VS Code / terminal). Internet access for initial NuGet restore.

## Visual Studio
Extract the ZIP, open InterviewApi.csproj, select the http launch profile, and press F5 or Ctrl+F5. Swagger should open automatically.

## Terminal
From the folder containing InterviewApi.csproj:

    dotnet restore
    dotnet run --launch-profile http

Open http://localhost:5080/swagger and execute GET /api/Test.

## Practice
- Controllers: create API endpoints, routing and filters.
- Models: create DTOs and validation attributes.
- Services: practice interfaces, implementations and dependency injection.
- Program.cs: register services and configure middleware.

First challenge: implement IEmployeeService with GetEmployeeName(int id), register its implementation as scoped, inject it into EmployeeController and expose a GET endpoint. The solution is intentionally not included.

This starter uses local HTTP for practice only. No database or authentication is configured. Swagger is enabled in Development only. Do not deploy this starter as-is to production.
