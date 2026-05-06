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
    $systemDrive = $env:SystemDrive
    if ([string]::IsNullOrWhiteSpace($systemDrive)) {
        throw 'Nao foi possivel identificar a unidade do sistema.'
    }

    Write-Output "Iniciando diagnostico do disco..."
    Invoke-NativeCommand -FilePath 'chkdsk.exe' -Arguments @($systemDrive, '/scan') -Description "Executando CHKDSK online em $systemDrive..."
    Write-Output "Diagnostico do disco concluido."
    exit 0
}
catch {
    Write-Error "Falha ao executar diagnostico do disco: $_"
    exit 1
}
