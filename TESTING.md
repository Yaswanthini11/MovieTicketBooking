# MovieTicketBooking testing setup

The repository contains a separate .NET 10 test project:

```text
MovieTicketBooking/
├── MovieTicketBooking/          # API project
├── MovieTicketBooking.Tests/    # xUnit unit and integration tests
├── MovieTicketBooking.slnx
└── TESTING.md
```

## Configure User Secrets

The API already has a User Secrets ID in `MovieTicketBooking/MovieTicketBooking.csproj`. Configure a local JWT key from the repository root; the secret is stored outside the repository and must not be committed.

```powershell
$rng = [System.Security.Cryptography.RandomNumberGenerator]::Create()
try {
	$bytes = New-Object byte[] 32
	$rng.GetBytes($bytes)
	$key = [Convert]::ToBase64String($bytes)
}
finally {
	$rng.Dispose()
}

dotnet user-secrets set "Jwt:Key" "$key" --project .\MovieTicketBooking\MovieTicketBooking.csproj
dotnet user-secrets list --project .\MovieTicketBooking\MovieTicketBooking.csproj
```

The API also requires the admin seed settings when running locally:

```powershell
dotnet user-secrets set "Admin:Email" "admin@example.com" --project .\MovieTicketBooking\MovieTicketBooking.csproj
dotnet user-secrets set "Admin:Password" "Use-a-local-strong-password!123" --project .\MovieTicketBooking\MovieTicketBooking.csproj
```

## Restore, build, and test

Run these commands from the repository root:

```powershell
dotnet restore .\MovieTicketBooking.slnx
dotnet build .\MovieTicketBooking.slnx
dotnet test .\MovieTicketBooking.Tests\MovieTicketBooking.Tests.csproj
```

The integration tests replace the production SQL Server context with an isolated SQLite in-memory database. They do not modify the application connection string and do not require SQL Server.

## Coverage

```powershell
dotnet test .\MovieTicketBooking.Tests\MovieTicketBooking.Tests.csproj --collect:"XPlat Code Coverage"

dotnet tool install -g dotnet-reportgenerator-globaltool
reportgenerator "-reports:.\MovieTicketBooking.Tests\TestResults\*\coverage.cobertura.xml" "-targetdir:.\CoverageReport" "-reporttypes:Html"
Start-Process .\CoverageReport\index.html
```

`TestResults/` and `CoverageReport/` are ignored by Git. The repository already has Git initialized at its root; the test project is included in the existing solution and can be committed normally with the other source files.
