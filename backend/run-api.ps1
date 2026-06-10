# Local API dev: MySQL in Docker + dotnet run on :5000
$ErrorActionPreference = "Stop"
Set-Location $PSScriptRoot

. "$PSScriptRoot\scripts\free-api-port.ps1"

Write-Host "Starting MySQL + Adminer..."
docker compose up -d mysql adminer

Write-Host "Waiting for MySQL..."
$ready = $false
for ($i = 0; $i -lt 30; $i++) {
    $status = docker inspect -f "{{.State.Health.Status}}" survey-backend-mysql 2>$null
    if ($status -eq "healthy") { $ready = $true; break }
    Start-Sleep -Seconds 2
}
if (-not $ready) { Write-Warning "MySQL may not be ready yet; continuing anyway..." }

Write-Host "Starting API at http://localhost:5000/swagger"
Set-Location Api
dotnet run
