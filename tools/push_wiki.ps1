#requires -Version 7.0
<#
.SYNOPSIS
  把本地 wiki/ 目录推送到 GitHub Wiki（与蕾冠王模组同一套做法）。
.DESCRIPTION
  先决条件：GitHub 上已有仓库，且该仓库的 Wiki 已启用并至少创建过一个页面
  （否则 <repo>.wiki.git 不存在，无法 clone）。
.EXAMPLE
  pwsh -File tools\push_wiki.ps1 -Repo https://github.com/<user>/sts2MeloettaMod.git -Message "docs: 初始化 wiki"
#>
param(
    [Parameter(Mandatory = $true)][string]$Repo,
    [string]$Message = "docs: update wiki",
    [switch]$DryRun
)

$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent (Split-Path -Parent $MyInvocation.MyCommand.Path)
$pages = Join-Path $root 'wiki'
if (-not (Test-Path $pages)) { throw "missing wiki pages: $pages (run tools/build_wiki.py first)" }

$wikiUrl = $Repo -replace '\.git$', '' -replace '/$', ''
$wikiUrl = "$wikiUrl.wiki.git"
$work = Join-Path $root 'build\wiki-push'

if (Test-Path $work) { Remove-Item $work -Recurse -Force }
git clone $wikiUrl $work

Copy-Item (Join-Path $pages '*.md') $work -Force
Push-Location $work
try {
    git add -A
    $status = git status --porcelain
    if (-not $status) { Write-Host '没有变更，跳过提交'; return }
    if ($DryRun) { Write-Host "DryRun: 待提交变更`n$status"; return }
    git -c user.name="LampyStar" -c user.email="lampystar@users.noreply.github.com" commit -m $Message
    git push
    Write-Host "已推送 -> $wikiUrl"
} finally {
    Pop-Location
}
