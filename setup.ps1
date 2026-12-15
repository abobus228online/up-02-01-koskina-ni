param(
    [ValidateSet('bikes','toys','materials','all')]
    [string]$Variant = 'all',
    [string]$Server = '.\SQLEXPRESS',
    [ValidatePattern('^[A-Za-z0-9_]{0,32}$')]
    [string]$DatabaseSuffix = ''
)

$ErrorActionPreference = 'Stop'
$databases = [ordered]@{ bikes = 'Velosipedy'; toys = 'Igrushki'; materials = 'StroyMaterialy' }
$variants = if ($Variant -eq 'all') { $databases.Keys } else { $Variant }
foreach ($key in $variants) {
    $database = $databases[$key] + $DatabaseSuffix
    $exists = & sqlcmd -S $Server -E -b -h -1 -W -Q "SET NOCOUNT ON; SELECT IIF(DB_ID(N'$database') IS NULL, 0, 1);"
    if ($LASTEXITCODE) { throw "Cannot connect to $Server." }
    if ($exists -contains '1') {
        Write-Host "$database already exists. Skipping."
        continue
    }
    & sqlcmd -S $Server -E -b -Q "CREATE DATABASE [$database];"
    if ($LASTEXITCODE) { throw "Cannot create $database." }
    $schema = Get-Content -LiteralPath (Join-Path $PSScriptRoot 'db/express.sql') -Encoding UTF8 -Raw
    $seed = Get-Content -LiteralPath (Join-Path $PSScriptRoot "$key/db/seed.sql") -Encoding UTF8 -Raw
    $temp = [IO.Path]::GetTempFileName()
    try {
        $script = "SET XACT_ABORT ON;`nBEGIN TRANSACTION;`n$schema`n$seed`nCOMMIT;"
        [IO.File]::WriteAllText($temp, $script, [Text.UTF8Encoding]::new($true))
        & sqlcmd -S $Server -E -b -x -f 65001 -d $database -i $temp
        if ($LASTEXITCODE) { throw "Cannot initialize $database." }
        Write-Host "$database created."
    } finally {
        Remove-Item -LiteralPath $temp
    }
}
