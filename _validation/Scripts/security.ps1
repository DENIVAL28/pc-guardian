$ErrorActionPreference = 'Stop'
[Console]::OutputEncoding = [System.Text.Encoding]::UTF8

try {
    Write-Output "Iniciando verificacao de seguranca..."

    if (Get-Command Get-MpComputerStatus -ErrorAction SilentlyContinue) {
        $defender = Get-MpComputerStatus | Select-Object AMServiceEnabled, RealTimeProtectionEnabled, AntivirusSignatureLastUpdated
        Write-Output "Windows Defender habilitado: $($defender.AMServiceEnabled)"
        Write-Output "Protecao em tempo real: $($defender.RealTimeProtectionEnabled)"
        Write-Output "Ultima atualizacao da assinatura: $($defender.AntivirusSignatureLastUpdated)"
    }
    else {
        Write-Output "Windows Defender: cmdlet Get-MpComputerStatus nao disponivel neste sistema."
    }

    try {
        $secureBoot = Confirm-SecureBootUEFI
        Write-Output "Secure Boot habilitado: $secureBoot"
    }
    catch {
        Write-Output "Secure Boot: indisponivel ou nao suportado neste dispositivo."
    }

    if (Get-Command Get-NetFirewallProfile -ErrorAction SilentlyContinue) {
        $profiles = Get-NetFirewallProfile | Select-Object Name, Enabled
        foreach ($profile in $profiles) {
            Write-Output "Firewall $($profile.Name): $($profile.Enabled)"
        }
    }

    Write-Output "Verificacao de seguranca concluida."
    exit 0
}
catch {
    Write-Error "Falha ao executar verificacao de seguranca: $_"
    exit 1
}
