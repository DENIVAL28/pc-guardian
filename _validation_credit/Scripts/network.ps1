$ErrorActionPreference = 'Stop'
[Console]::OutputEncoding = [System.Text.Encoding]::UTF8

function Invoke-NativeCommand {
    param(
        [Parameter(Mandatory = $true)]
        [string] $FilePath,

        [Parameter(Mandatory = $true)]
        [string[]] $Arguments,

        [Parameter(Mandatory = $true)]
        [string] $Description
    )

    Write-Output $Description
    & $FilePath @Arguments

    if ($LASTEXITCODE -ne 0) {
        throw "$FilePath retornou codigo $LASTEXITCODE."
    }
}

try {
    Write-Output "Iniciando otimizacao de rede..."
    Invoke-NativeCommand -FilePath 'ipconfig.exe' -Arguments @('/flushdns') -Description 'Limpando cache DNS...'
    Invoke-NativeCommand -FilePath 'netsh.exe' -Arguments @('winsock', 'reset') -Description 'Redefinindo catalogo Winsock...'
    Write-Output "Pode ser necessario reiniciar o Windows para concluir parte das mudancas de rede."
    Write-Output "Otimizacao de rede concluida."
    exit 0
}
catch {
    Write-Error "Falha ao executar otimizacao de rede: $_"
    exit 1
}
