param(
    [Parameter(Mandatory = $true)]
    [string]$VersionTag,

    [Parameter(Mandatory = $true)]
    [string]$ApkPath,

    [string]$BuildLogPath,

    [string]$OutputRoot = "Builds/Delivery"
)

$ErrorActionPreference = "Stop"

$repoRoot = (Resolve-Path (Join-Path $PSScriptRoot "..")).Path
$resolvedApk = (Resolve-Path -LiteralPath $ApkPath).Path
$tagCommit = git -C $repoRoot rev-list -n 1 $VersionTag
if (-not $tagCommit) {
    throw "Git tag not found: $VersionTag"
}

$safeVersion = $VersionTag -replace '[^A-Za-z0-9._-]', '_'
$deliveryDirectory = Join-Path (Join-Path $repoRoot $OutputRoot) $safeVersion
New-Item -ItemType Directory -Force -Path $deliveryDirectory | Out-Null

$apkName = Split-Path -Leaf $resolvedApk
$deliveryApk = Join-Path $deliveryDirectory $apkName
Copy-Item -LiteralPath $resolvedApk -Destination $deliveryApk -Force

$sourceName = "Solar-System-AR-$safeVersion-source.zip"
$sourceArchive = Join-Path $deliveryDirectory $sourceName
git -C $repoRoot archive --format=zip --output=$sourceArchive $VersionTag
if ($LASTEXITCODE -ne 0) {
    throw "git archive failed for tag $VersionTag"
}

$artifacts = @($deliveryApk, $sourceArchive)
if ($BuildLogPath) {
    $resolvedLog = (Resolve-Path -LiteralPath $BuildLogPath).Path
    $deliveryLog = Join-Path $deliveryDirectory (Split-Path -Leaf $resolvedLog)
    Copy-Item -LiteralPath $resolvedLog -Destination $deliveryLog -Force
    $artifacts += $deliveryLog
}

$checksumLines = foreach ($artifact in $artifacts) {
    $hash = (Get-FileHash -LiteralPath $artifact -Algorithm SHA256).Hash
    "$hash  $(Split-Path -Leaf $artifact)"
}

$checksumPath = Join-Path $deliveryDirectory "SHA256SUMS.txt"
Set-Content -LiteralPath $checksumPath -Value $checksumLines -Encoding ascii

Write-Output "TAG_COMMIT=$tagCommit"
Write-Output "DELIVERY_DIRECTORY=$deliveryDirectory"
Get-Content -LiteralPath $checksumPath
