$ErrorActionPreference = 'Stop'
[Console]::OutputEncoding = [System.Text.Encoding]::UTF8

try {
    Write-Output "Iniciando limpeza de arquivos temporarios..."

    $targets = @(
        $env:TEMP,
        (Join-Path $env:WINDIR 'Temp')
    ) | Where-Object { $_ -and (Test-Path -LiteralPath $_) } | Select-Object -Unique

    $removedItems = 0
    $skippedItems = 0

    foreach ($target in $targets) {
        Write-Output "Limpando: $target"

        Get-ChildItem -LiteralPath $target -Force -ErrorAction SilentlyContinue | ForEach-Object {
            try {
                Remove-Item -LiteralPath $_.FullName -Recurse -Force -ErrorAction Stop
                $removedItems++
            }
            catch {
                $skippedItems++
            }
        }
    }

    if (Get-Command Clear-RecycleBin -ErrorAction SilentlyContinue) {
        try {
            Clear-RecycleBin -Force -ErrorAction Stop | Out-Null
            Write-Output "Lixeira esvaziada."
        }
        catch {
            Write-Output "Nao foi possivel esvaziar toda a Lixeira."
        }
    }

    Write-Output "Itens removidos: $removedItems"
    if ($skippedItems -gt 0) {
        Write-Output "Itens ignorados por estarem em uso ou protegidos: $skippedItems"
    }

    Write-Output "Limpeza concluida."
    exit 0
}
catch {
    Write-Error "Falha ao executar limpeza: $_"
    exit 1
}
