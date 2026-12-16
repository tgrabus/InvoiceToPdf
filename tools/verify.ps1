param(
    [switch]$CopilotHook
)

$ErrorActionPreference = 'Continue'
$PSNativeCommandUseErrorActionPreference = $false

if ($CopilotHook) {
    $payload = [Console]::In.ReadToEnd()
    if ($payload) {
        try {
            $hookEvent = ConvertFrom-Json -InputObject $payload -ErrorAction Stop
        }
        catch {
            @{ decision = 'block'; reason = 'Copilot Stop hook received invalid event JSON.' } | ConvertTo-Json -Compress
            exit 0
        }

        if ($hookEvent.stop_hook_active -eq $true) {
            Write-Output '{}'
            exit 0
        }
    }
}

$powerShell = (Get-Process -Id $PID).Path
$checks = @(
    @{
        Name = 'Build'
        Path = 'checks\build.ps1'
    },
    @{
        Name = 'Unit tests'
        Path = 'checks\unit-tests.ps1'
    }
)

foreach ($check in $checks) {
    $checkPath = Join-Path $PSScriptRoot $check.Path
    $output = & $powerShell -NoProfile -ExecutionPolicy Bypass -File $checkPath 2>&1
    $exitCode = $LASTEXITCODE

    if (-not $CopilotHook) {
        $output | ForEach-Object { Write-Output $_ }
    }

    if ($exitCode -ne 0) {
        if ($CopilotHook) {
            $details = @($output | ForEach-Object { $_.ToString() } | Select-Object -Last 60) -join "`n"
            if ($details.Length -gt 8000) {
                $details = $details.Substring($details.Length - 8000)
            }

            @{
                decision = 'block'
                reason = "$($check.Name) failed with exit code $exitCode. Fix the issue and rerun .\tools\verify.ps1.`n`n$details"
            } | ConvertTo-Json -Compress
            exit 0
        }

        exit $exitCode
    }
}

if ($CopilotHook) {
    Write-Output '{}'
}

exit 0
