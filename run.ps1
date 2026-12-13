$ErrorActionPreference = "Stop"

docker compose up -d postgres
dotnet build TestApplication.sln -c Debug
dotnet test tests/TestApplication.E2E -c Debug
