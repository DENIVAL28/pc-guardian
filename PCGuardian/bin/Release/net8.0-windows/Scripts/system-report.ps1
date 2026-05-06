$ErrorActionPreference = 'Stop'
[Console]::OutputEncoding = [System.Text.Encoding]::UTF8

try {
    Write-Output "Gerando relatorio tecnico..."

    $appRoot = Split-Path -Parent $PSScriptRoot
    $reportDirectory = Join-Path $appRoot 'Reports'
    New-Item -ItemType Directory -Path $reportDirectory -Force | Out-Null

    $timestamp = Get-Date -Format 'yyyyMMdd-HHmmss'
    $reportPath = Join-Path $reportDirectory "pc-guardian-report-$timestamp.txt"

    $os = Get-CimInstance Win32_OperatingSystem
    $computer = Get-CimInstance Win32_ComputerSystem
    $bios = Get-CimInstance Win32_BIOS
    $drives = Get-CimInstance Win32_LogicalDisk -Filter "DriveType=3"
    $uptime = (Get-Date) - $os.LastBootUpTime

    $lines = New-Object System.Collections.Generic.List[string]
    $lines.Add('PC Guardian - Relatorio Tecnico')
    $lines.Add("Gerado em: $(Get-Date -Format 'dd/MM/yyyy HH:mm:ss')")
    $lines.Add('')
    $lines.Add("Computador: $env:COMPUTERNAME")
    $lines.Add("Usuario: $env:USERNAME")
    $lines.Add("Sistema: $($os.Caption) - versao $($os.Version)")
    $lines.Add("Fabricante: $($computer.Manufacturer)")
    $lines.Add("Modelo: $($computer.Model)")
    $lines.Add("Serial BIOS: $($bios.SerialNumber)")
    $lines.Add(("Memoria total: {0:N2} GB" -f ($computer.TotalPhysicalMemory / 1GB)))
    $lines.Add(("Tempo ligado: {0}d {1}h {2}m" -f $uptime.Days, $uptime.Hours, $uptime.Minutes))
    $lines.Add('')
    $lines.Add('Unidades locais:')

    foreach ($drive in $drives) {
        $sizeGb = [math]::Round($drive.Size / 1GB, 2)
        $freeGb = [math]::Round($drive.FreeSpace / 1GB, 2)
        $lines.Add("- $($drive.DeviceID) | Livre: $freeGb GB | Total: $sizeGb GB")
    }

    if (Get-Command Get-MpComputerStatus -ErrorAction SilentlyContinue) {
        $defender = Get-MpComputerStatus
        $lines.Add('')
        $lines.Add('Seguranca:')
        $lines.Add("Windows Defender habilitado: $($defender.AMServiceEnabled)")
        $lines.Add("Protecao em tempo real: $($defender.RealTimeProtectionEnabled)")
        $lines.Add("Ultima atualizacao do antivirus: $($defender.AntivirusSignatureLastUpdated)")
    }

    if (Get-Command Get-NetFirewallProfile -ErrorAction SilentlyContinue) {
        $profiles = Get-NetFirewallProfile | Select-Object Name, Enabled
        $lines.Add('')
        $lines.Add('Firewall:')
        foreach ($profile in $profiles) {
            $lines.Add("- $($profile.Name): $($profile.Enabled)")
        }
    }

    $lines | Set-Content -Path $reportPath -Encoding UTF8

    Write-Output "Relatorio salvo em: $reportPath"
    Write-Output "Relatorio tecnico concluido."
    exit 0
}
catch {
    Write-Error "Falha ao gerar relatorio tecnico: $_"
    exit 1
}
