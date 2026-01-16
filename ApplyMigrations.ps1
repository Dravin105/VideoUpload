# PowerShell script to apply database migrations
Write-Host "Applying database migrations..." -ForegroundColor Green

# Change to project directory
Set-Location $PSScriptRoot

# Apply migrations
dotnet ef database update

Write-Host "Migration completed!" -ForegroundColor Green
Write-Host "Press any key to continue..."
$null = $Host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown")
