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
    Write-Output "Iniciando reparo do sistema..."
    Invoke-NativeCommand -FilePath 'DISM.exe' -Arguments @('/Online', '/Cleanup-Image', '/RestoreHealth') -Description 'Executando DISM /Online /Cleanup-Image /RestoreHealth...'
    Invoke-NativeCommand -FilePath 'sfc.exe' -Arguments @('/scannow') -Description 'Executando SFC /scannow...'
    Write-Output "Reparo do sistema concluido."
    exit 0
}
catch {
    Write-Error "Falha ao executar reparo do sistema: $_"
    exit 1
}
