# GHA-CI-L01-GitHubFlowLab
Independent training project. Requires .NET 10 SDK, Git and NuGet access. No database, secrets or Docker required.

From the root:
```powershell
dotnet --version
dotnet restore TicketCatalog.slnx
dotnet build TicketCatalog.slnx -c Release --no-restore
dotnet test TicketCatalog.slnx -c Release --no-build
dotnet run --project src/TicketCatalog.Api --no-launch-profile -- --urls http://localhost:5080
```
Expected: 10 passing unit test cases. In another terminal: `Invoke-RestMethod http://localhost:5080/api/tickets`.
CI YAML is intentionally comment-only and may be reported as invalid by GitHub until M03. Do not enable required checks yet. xUnit v2 is a maintenance-mode baseline chosen for familiar VSTest commands. Actual compilation not verified in authoring environment (SDK absent).

Bulk ticket discounts apply to purchases of five or more tickets.

Main branch requires successful integration CI before merging.
