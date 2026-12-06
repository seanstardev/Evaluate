param([string] $OutputDirectory)

$ErrorActionPreference = 'Stop'
$repositoryRoot = Split-Path (Split-Path $PSScriptRoot -Parent) -Parent

if ([string]::IsNullOrWhiteSpace($OutputDirectory)) {
    $OutputDirectory = Join-Path $repositoryRoot ('artifacts/web/' + (Get-Date -Format 'yyyyMMdd-HHmmss'))
}

$outputPath = [System.IO.Path]::GetFullPath($OutputDirectory)

if (Test-Path -LiteralPath $outputPath) {
    throw "Choose a new output directory: $outputPath already exists."
}

& dotnet publish (Join-Path $PSScriptRoot 'Evaluate.App.Web.csproj') -c Release "-p:PublishDir=$outputPath/" --nologo

if ($LASTEXITCODE -ne 0) {
    throw 'Browser publish failed.'
}

$sitePath = Join-Path $outputPath 'wwwroot'
Copy-Item -LiteralPath (Join-Path $repositoryRoot 'THIRD-PARTY-NOTICES.md') -Destination $sitePath

# Preserve the notices from the browser runtime actually resolved by restore.
$assets = Get-Content -Raw -LiteralPath (Join-Path $PSScriptRoot 'obj/project.assets.json') | ConvertFrom-Json
$runtime = $assets.project.frameworks.PSObject.Properties.Value.downloadDependencies |
    Where-Object name -EQ 'Microsoft.NETCore.App.Runtime.Mono.browser-wasm' | Select-Object -First 1
$runtimeVersion = $runtime.version.Trim('[', ']').Split(',')[0].Trim()
$relativeRuntime = $runtime.name.ToLowerInvariant() + '/' + $runtimeVersion
$packageRoot = $assets.packageFolders.PSObject.Properties.Name | Where-Object {
    Test-Path -LiteralPath (Join-Path $_ $relativeRuntime)
} | Select-Object -First 1

if ($null -eq $packageRoot) {
    throw 'Cannot locate browser runtime notices.'
}

$noticePath = Join-Path $sitePath 'licenses'
New-Item -ItemType Directory -Path $noticePath -Force | Out-Null
Copy-Item -LiteralPath (Join-Path $packageRoot "$relativeRuntime/LICENSE.TXT") -Destination $noticePath
Copy-Item -LiteralPath (Join-Path $packageRoot "$relativeRuntime/THIRD-PARTY-NOTICES.TXT") -Destination $noticePath

Write-Output "Upload all contents of $sitePath, including .htaccess and _framework, to the website's Evaluate folder."
