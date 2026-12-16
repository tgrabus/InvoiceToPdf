$ErrorActionPreference = 'Continue'
$PSNativeCommandUseErrorActionPreference = $false

$dotnet = Get-Command dotnet -CommandType Application -ErrorAction SilentlyContinue | Select-Object -First 1
if (-not $dotnet) {
    [Console]::Error.WriteLine('The .NET SDK is not on PATH.')
    exit 1
}

$repositoryRoot = (Resolve-Path (Join-Path $PSScriptRoot '..\..')).Path
Push-Location -LiteralPath $repositoryRoot
try {
    & $dotnet.Source test --solution HtmlToPdf.slnx --no-build -- --filter-trait 'Category=Unit' --ignore-exit-code 8
    exit $LASTEXITCODE
}
finally {
    Pop-Location
}
