#requires -Version 7.0
<#
.SYNOPSIS
  Battle Factory 本地对战依赖安装向导（Foul Play + Pokemon Showdown）。
.DESCRIPTION
  首次运行会安装/检查 Node.js、uv、Rust，创建 Python 3.12 环境，编译 poke-engine，
  安装 Foul Play 与 Showdown，修补本地服务器认证，并做一次导入自检。
  可重复运行；已完成的步骤会跳过。
.PARAMETER Verify
  安装完成后启动一次 foul-bridge 并请求 /api/state 做连通性验证。
.PARAMETER Force
  忽略已安装标记，重新检查全部步骤。
.EXAMPLE
  pwsh -File .\setup.ps1
.EXAMPLE
  pwsh -File .\setup.ps1 -Verify
#>
[CmdletBinding()]
param(
    [switch]$Verify,
    [switch]$Force
)

$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $MyInvocation.MyCommand.Path
$foul = Join-Path (Split-Path -Parent $root) 'foul-play'
$venvPython = Join-Path $foul '.venv312\Scripts\python.exe'
$stateFile = Join-Path $root 'installed.json'
$showdown = Join-Path $root 'node_modules\pokemon-showdown'

function Write-Step([string]$Text) { Write-Host "`n==> $Text" -ForegroundColor Cyan }
function Write-Ok([string]$Text) { Write-Host "  [OK] $Text" -ForegroundColor Green }
function Write-Warn2([string]$Text) { Write-Host "  [!] $Text" -ForegroundColor Yellow }
function Write-Err([string]$Text) { Write-Host "  [X] $Text" -ForegroundColor Red }

function Update-ProcessPath {
    $paths = @(
        (Join-Path $env:USERPROFILE '.cargo\bin'),
        'C:\Program Files\nodejs',
        (Join-Path $env:LOCALAPPDATA 'Microsoft\WinGet\Links')
    )
    foreach ($p in $paths) {
        if ((Test-Path $p) -and ($env:PATH -notlike "*$p*")) { $env:PATH = "$p;$env:PATH" }
    }
    # poke-engine 构建时 httpx 会把 [::1] 误解析成端口，构建期间禁用代理
    $env:NO_PROXY = '*'
    $env:no_proxy = '*'
    $env:HTTP_PROXY = ''
    $env:HTTPS_PROXY = ''
}

function Test-Tool([string]$Name) {
    return [bool](Get-Command $Name -ErrorAction SilentlyContinue)
}

function Install-WingetPackage([string]$Id, [string]$Label) {
    if (-not (Test-Tool 'winget')) {
        Write-Err "$Label 未安装，且系统没有 winget；请手动安装后重试。"
        return $false
    }
    Write-Warn2 "正在通过 winget 安装 $Label ..."
    & winget install --id $Id -e --silent --accept-package-agreements --accept-source-agreements
    Update-ProcessPath
    return (Test-Tool ($(if ($Id -like '*NodeJS*') { 'node' } elseif ($Id -like '*uv*') { 'uv' } else { 'cargo' })))
}

Write-Host 'Battle Factory 依赖安装向导' -ForegroundColor Magenta
Write-Host "  项目目录: $root"
Write-Host "  Foul Play: $foul"

if ((Test-Path $stateFile) -and -not $Force) {
    $state = Get-Content $stateFile -Raw | ConvertFrom-Json
    Write-Host "`n检测到已安装记录（$($state.installedAt)）。加 -Force 可强制重检。" -ForegroundColor DarkGray
}

# 1. 基础工具
Write-Step '1/5 检查 Node.js / uv / Rust'
Update-ProcessPath
if (-not (Test-Tool 'node')) { Install-WingetPackage 'OpenJS.NodeJS.LTS' 'Node.js LTS' | Out-Null }
if (-not (Test-Tool 'node')) { throw 'Node.js 安装失败，请手动安装 https://nodejs.org/ 后重试。' }
Write-Ok "node $(node --version)"

if (-not (Test-Tool 'uv')) { Install-WingetPackage 'astral-sh.uv' 'uv' | Out-Null }
if (-not (Test-Tool 'uv')) { throw 'uv 安装失败，请手动安装 https://docs.astral.sh/uv/ 后重试。' }
Write-Ok "uv $(uv --version)"

if (-not (Test-Tool 'cargo')) { Install-WingetPackage 'Rustlang.Rustup' 'Rust toolchain' | Out-Null }
Update-ProcessPath
if (-not (Test-Tool 'cargo')) { throw 'Rust 安装失败，请手动安装 https://rustup.rs/ 后重试。' }
Write-Ok "cargo $((cargo --version) -replace 'cargo ','')"

if (-not (Test-Path $foul)) {
    Write-Warn2 '缺少 Foul Play 源码，正在克隆...'
    git clone --depth 1 https://github.com/pmariglia/foul-play.git $foul
}
Write-Ok 'Foul Play 源码就绪'

# 2. Python 环境
Write-Step '2/5 创建 Python 3.12 环境'
if (-not (Test-Path $venvPython)) {
    Push-Location $foul
    try {
        uv venv --python 3.12 .venv312
        if ($LASTEXITCODE -ne 0) { throw 'uv venv 失败' }
    } finally { Pop-Location }
}
Write-Ok 'venv312 就绪'

Write-Step '3/5 安装 Foul Play 依赖（首次编译 poke-engine，约 1-3 分钟）'
Push-Location $foul
try {
    uv pip install --python $venvPython requests==2.33.0 websockets==14.1 python-dateutil==2.8.0
    if ($LASTEXITCODE -ne 0) { throw '基础依赖安装失败' }
    $probe = & $venvPython -c "import poke_engine, fp; print('ok')" 2>&1
    if ($probe -notmatch 'ok') {
        Write-Warn2 'poke-engine 未安装，开始编译...'
        uv pip install --python $venvPython 'poke-engine==0.0.48'
        if ($LASTEXITCODE -ne 0) { throw 'poke-engine 编译失败' }
    }
    $probe = & $venvPython -c "import poke_engine, fp; print('ok')" 2>&1
    if ($probe -notmatch 'ok') { throw "Foul Play 导入自检失败: $probe" }
    Write-Ok 'Foul Play / poke-engine 导入正常'
} finally { Pop-Location }

# 3. Node 依赖与本地服务器补丁
Write-Step '4/5 安装 Showdown 与桥接依赖'
Push-Location $root
try {
    if (-not (Test-Path 'node_modules')) { npm install --no-audit --no-fund }
    if (-not (Test-Path 'node_modules\ws')) { npm install ws --no-audit --no-fund }
    if (-not (Test-Path 'node_modules\pokemon-showdown')) { npm install pokemon-showdown@0.11.11 --no-audit --no-fund }
    Write-Ok 'node_modules 就绪'
} finally { Pop-Location }

if (Test-Path $showdown) {
    $logsRepl = Join-Path $showdown 'logs\repl'
    if (-not (Test-Path $logsRepl)) { New-Item -ItemType Directory -Force -Path $logsRepl | Out-Null }

    $config = Join-Path $showdown 'config\config.js'
    if (Test-Path $config) {
        $text = Get-Content $config -Raw
        if ($text -match 'exports\.noguestsecurity = false;') {
            $text = $text -replace 'exports\.noguestsecurity = false;', 'exports.noguestsecurity = true;'
            Set-Content $config $text -Encoding UTF8
            Write-Ok '已开启本地游客认证（noguestsecurity）'
        } else { Write-Ok '游客认证已是开启状态' }
    }

    $usersJs = Join-Path $showdown 'dist\server\users.js'
    if (Test-Path $usersJs) {
        $text = Get-Content $usersJs -Raw
        if ($text -notmatch "token\.startsWith\(';'\)") {
            $text = $text.Replace('if (!token && Config.noguestsecurity) {', "if ((!token || token.startsWith(';')) && Config.noguestsecurity) {")
            Set-Content $usersJs $text -Encoding UTF8
            Write-Ok '已修补游客 token 兼容（Foul Play 使用 ; 占位）'
        } else { Write-Ok '游客 token 兼容已修补' }
    }
}

$installed = [ordered]@{
    installedAt = (Get-Date -Format 'yyyy-MM-ddTHH:mm:ssK')
    node = (node --version)
    uv = (uv --version)
    python = (& $venvPython --version)
    showdown = (Test-Path $showdown)
}
$installed | ConvertTo-Json | Set-Content $stateFile -Encoding UTF8
Write-Ok "依赖安装完成，记录写入 $stateFile"

# 4. 可选连通性验证
if ($Verify) {
    Write-Step '5/5 启动 foul-bridge 做连通性验证'
    $proc = Start-Process node -ArgumentList 'foul-bridge.mjs' -WorkingDirectory $root -PassThru -WindowStyle Hidden
    try {
        Start-Sleep -Seconds 20
        $response = Invoke-RestMethod -Uri 'http://127.0.0.1:15530/api/start' -Method Post -TimeoutSec 90
        if ($response.ok -and $response.state.myActive.species) {
            Write-Ok "桥接正常：我方 $($response.state.myActive.species)，对手 $($response.state.opponent)"
        } else {
            Write-Warn2 "桥接返回异常: $($response | ConvertTo-Json -Compress)"
        }
    } catch {
        Write-Warn2 "验证失败: $($_.Exception.Message)"
    } finally {
        Stop-Process -Id $proc.Id -Force -ErrorAction SilentlyContinue
    }
} else {
    Write-Host "`n安装完成。可执行：pwsh -File .\setup.ps1 -Verify 做一次对战连通性检查。" -ForegroundColor Green
}

Write-Host '完成。进入游戏事件「对战工厂」时会自动启动 Node 桥接与 Foul Play。' -ForegroundColor Green
