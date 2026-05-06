$ErrorActionPreference = 'Stop'

$projectRoot = Split-Path -Parent $MyInvocation.MyCommand.Path
$solutionPath = Join-Path $projectRoot 'PC-Guardian.sln'
$configuration = 'Release'
$targetFramework = 'net8.0-windows'
$exePath = Join-Path $projectRoot "PCGuardian\bin\$configuration\$targetFramework\PCGuardian.exe"

Write-Host 'Compilando PC Guardian...'
& dotnet build $solutionPath -c $configuration

if ($LASTEXITCODE -ne 0) {
    throw "Falha ao compilar o projeto. Codigo: $LASTEXITCODE"
}

if (-not (Test-Path -LiteralPath $exePath)) {
    throw "Executavel nao encontrado em: $exePath"
}

Write-Host 'Abrindo PC Guardian...'
Start-Process -FilePath $exePath -WorkingDirectory (Split-Path -Parent $exePath)
