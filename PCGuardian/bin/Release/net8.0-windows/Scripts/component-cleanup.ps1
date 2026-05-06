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
    Write-Output "Iniciando limpeza de componentes do Windows..."
    Invoke-NativeCommand -FilePath 'Dism.exe' -Arguments @('/Online', '/Cleanup-Image', '/StartComponentCleanup') -Description 'Removendo componentes obsoletos do Windows...'
    Write-Output "Limpeza de componentes concluida."
    exit 0
}
catch {
    Write-Error "Falha ao executar limpeza de componentes: $_"
    exit 1
}
