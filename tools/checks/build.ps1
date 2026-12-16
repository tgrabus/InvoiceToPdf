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
    & $dotnet.Source build HtmlToPdf.slnx -warnaserror
    exit $LASTEXITCODE
}
finally {
    Pop-Location
}
