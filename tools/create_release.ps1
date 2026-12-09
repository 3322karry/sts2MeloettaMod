#requires -Version 7.0
<#
.SYNOPSIS
  Create the GitHub release for MeloettaMod and upload dll/json/pck assets.
.DESCRIPTION
  需要一个带 repo 权限的 GitHub Token（环境变量 GITHUB_TOKEN 或 -Token）。
  本机的 git 凭据只能用于 push，调用 REST API 会被拒（Bad credentials）。
.EXAMPLE
  $env:GITHUB_TOKEN='ghp_xxx'; pwsh -File tools\create_release.ps1
#>
param(
    [string]$Token = $env:GITHUB_TOKEN,
    [string]$Tag = 'v1.0.00.114.0',
    [string]$Repo = '3322karry/sts2MeloettaMod',
    [string]$NotesFile = 'docs/RELEASE_NOTES_v1.0.00.114.0.md',
    [switch]$Prerelease
)

$ErrorActionPreference = 'Stop'
if (-not $Token) { throw '缺少 GITHUB_TOKEN（需要 repo 权限的 PAT）' }

$root = Split-Path -Parent (Split-Path -Parent $MyInvocation.MyCommand.Path)
$headers = @{ Authorization = "token $Token"; 'User-Agent' = 'MeloettaRelease'; Accept = 'application/vnd.github+json' }
$body = @{
    tag_name   = $Tag
    name       = 'Meloetta Mod (Beta) v1.0.00.114.0'
    prerelease = [bool]$Prerelease
    draft      = $false
    body       = (Get-Content (Join-Path $root $NotesFile) -Raw)
} | ConvertTo-Json

$release = Invoke-RestMethod "https://api.github.com/repos/$Repo/releases" -Method Post -Headers $headers `
    -Body $body -ContentType 'application/json'
Write-Host "release: $($release.html_url)"

$assets = @(
    @{ Path = 'dist/0.114.0/MeloettaMod.dll'; Name = 'MeloettaMod.dll' },
    @{ Path = 'dist/0.114.0/MeloettaMod.json'; Name = 'MeloettaMod.json' },
    @{ Path = 'dist/0.114.0/MeloettaMod.pck'; Name = 'MeloettaMod.pck' }
)
foreach ($asset in $assets) {
    $path = Join-Path $root $asset.Path
    if (-not (Test-Path $path)) { Write-Warning "missing $path"; continue }
    $url = "https://uploads.github.com/repos/$Repo/releases/$($release.id)/assets?name=$($asset.Name)"
    $r = Invoke-RestMethod $url -Method Post -Headers $headers -ContentType 'application/octet-stream' -InFile $path
    Write-Host "asset: $($r.name) $([math]::Round($r.size/1MB,1)) MB"
}
