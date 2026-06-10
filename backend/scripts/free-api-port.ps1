# Free port 5000 before local `dotnet run` — stops Docker API and stale Api.exe processes.
# Called from Api.csproj (BeforeTargets) and run-api.ps1.

Write-Host "Stopping Docker API (if running) to avoid port conflicts..."
docker stop survey-backend-api 2>$null | Out-Null

Write-Host "Freeing port 5000..."
$pids = @(
    # Anything listening on 5000 (previous dotnet run, etc.)
    Get-NetTCPConnection -LocalPort 5000 -ErrorAction SilentlyContinue |
        Select-Object -ExpandProperty OwningProcess -Unique
    # Orphan Api process that still holds the DLL
    Get-Process -Name "Api" -ErrorAction SilentlyContinue |
        Select-Object -ExpandProperty Id
) | Select-Object -Unique

if ($pids) {
    $pids | ForEach-Object { Stop-Process -Id $_ -Force -ErrorAction SilentlyContinue }
    Start-Sleep -Seconds 1
}
