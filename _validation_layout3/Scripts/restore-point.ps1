$ErrorActionPreference = 'Stop'
[Console]::OutputEncoding = [System.Text.Encoding]::UTF8

try {
    $systemDrive = "$($env:SystemDrive)\"
    if ([string]::IsNullOrWhiteSpace($systemDrive)) {
        throw 'Nao foi possivel identificar a unidade do sistema.'
    }

    Write-Output "Preparando a protecao do sistema em $systemDrive..."

    if (Get-Command Enable-ComputerRestore -ErrorAction SilentlyContinue) {
        try {
            Enable-ComputerRestore -Drive $systemDrive -ErrorAction Stop
            Write-Output "Protecao do sistema ativada para $systemDrive."
        }
        catch {
            Write-Output "Protecao do sistema ja estava ativa ou nao precisou de ajuste."
        }
    }

    if (-not (Get-Command Checkpoint-Computer -ErrorAction SilentlyContinue)) {
        throw 'O recurso de ponto de restauracao nao esta disponivel neste Windows.'
    }

    Write-Output "Criando ponto de restauracao..."
    Checkpoint-Computer -Description 'PC Guardian - Antes da manutencao' -RestorePointType 'MODIFY_SETTINGS'
    Write-Output "Ponto de restauracao criado com sucesso."
    exit 0
}
catch {
    Write-Error "Falha ao criar ponto de restauracao: $_"
    exit 1
}
