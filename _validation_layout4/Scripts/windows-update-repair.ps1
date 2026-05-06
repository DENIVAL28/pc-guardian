$ErrorActionPreference = 'Stop'
[Console]::OutputEncoding = [System.Text.Encoding]::UTF8

$services = @('BITS', 'wuauserv', 'cryptsvc', 'msiserver')

function Stop-UpdateService {
    param([string] $Name)

    $service = Get-Service -Name $Name -ErrorAction SilentlyContinue
    if ($null -eq $service) {
        Write-Output "Servico $Name nao encontrado."
        return
    }

    if ($service.Status -ne 'Stopped') {
        Write-Output "Parando servico $Name..."
        Stop-Service -Name $Name -Force -ErrorAction Stop
        $service.WaitForStatus('Stopped', [TimeSpan]::FromSeconds(20))
    }
}

function Start-UpdateService {
    param([string] $Name)

    $service = Get-Service -Name $Name -ErrorAction SilentlyContinue
    if ($null -eq $service) {
        return
    }

    if ($service.Status -ne 'Running') {
        Write-Output "Iniciando servico $Name..."
        Start-Service -Name $Name -ErrorAction Stop
        $service.WaitForStatus('Running', [TimeSpan]::FromSeconds(20))
    }
}

try {
    Write-Output "Iniciando reparo do Windows Update..."

    foreach ($serviceName in $services) {
        Stop-UpdateService -Name $serviceName
    }

    $downloadPath = Join-Path $env:WINDIR 'SoftwareDistribution\Download'
    if (Test-Path -LiteralPath $downloadPath) {
        Write-Output "Limpando cache de downloads do Windows Update..."
        Get-ChildItem -LiteralPath $downloadPath -Force -ErrorAction SilentlyContinue | ForEach-Object {
            Remove-Item -LiteralPath $_.FullName -Recurse -Force -ErrorAction SilentlyContinue
        }
    }

    $dosvcPath = Join-Path $env:ProgramData 'Microsoft\Network\Downloader'
    if (Test-Path -LiteralPath $dosvcPath) {
        Write-Output "Limpando cache do servico de entrega..."
        Get-ChildItem -LiteralPath $dosvcPath -Force -ErrorAction SilentlyContinue | ForEach-Object {
            Remove-Item -LiteralPath $_.FullName -Recurse -Force -ErrorAction SilentlyContinue
        }
    }

    foreach ($serviceName in $services) {
        Start-UpdateService -Name $serviceName
    }

    $usoClientPath = Join-Path $env:WINDIR 'System32\UsoClient.exe'
    if (Test-Path -LiteralPath $usoClientPath) {
        Write-Output "Solicitando nova busca de atualizacoes..."
        Start-Process -FilePath $usoClientPath -ArgumentList 'StartScan' -WindowStyle Hidden
    }

    Write-Output "Reparo do Windows Update concluido."
    exit 0
}
catch {
    Write-Error "Falha ao reparar o Windows Update: $_"
    exit 1
}
finally {
    foreach ($serviceName in $services) {
        try {
            Start-UpdateService -Name $serviceName
        }
        catch {
        }
    }
}
