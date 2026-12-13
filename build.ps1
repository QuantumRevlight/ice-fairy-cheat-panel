param(
    [Parameter(Mandatory = $true)]
    [string]$GameDir,

    [switch]$Install
)

$ErrorActionPreference = 'Stop'

$repo = Split-Path -Parent $PSScriptRoot
$src = Join-Path $repo 'src\CheatPanel\CheatPanel.cs'
$csc = 'C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe'

if (-not (Test-Path -LiteralPath $csc)) {
    throw "找不到 .NET Framework C# 编译器：$csc"
}
if (-not (Test-Path -LiteralPath $GameDir)) {
    throw "游戏目录不存在：$GameDir"
}
if (-not (Test-Path -LiteralPath $src)) {
    throw "找不到插件源码：$src"
}

$data = Get-ChildItem -LiteralPath $GameDir -Directory |
    Where-Object { $_.Name -like '*_Data' } |
    Select-Object -First 1
if (-not $data) {
    throw "在游戏目录中找不到 *_Data 文件夹：$GameDir"
}

$managed = Join-Path $data.FullName 'Managed'
$bepCore = Join-Path $GameDir 'BepInEx\core'
if (-not (Test-Path -LiteralPath (Join-Path $bepCore 'BepInEx.dll'))) {
    throw "找不到 BepInEx。请先把 BepInEx 5.4.23.6 x64 安装到游戏目录。"
}

$refs = @(
    (Join-Path $managed 'Assembly-CSharp.dll'),
    (Join-Path $bepCore 'BepInEx.dll'),
    (Join-Path $bepCore '0Harmony.dll'),
    (Join-Path $managed 'UnityEngine.dll'),
    (Join-Path $managed 'UnityEngine.CoreModule.dll'),
    (Join-Path $managed 'UnityEngine.IMGUIModule.dll'),
    (Join-Path $managed 'UnityEngine.TextRenderingModule.dll'),
    (Join-Path $managed 'UnityEngine.UIModule.dll'),
    (Join-Path $managed 'Unity.InputSystem.dll'),
    (Join-Path $managed 'netstandard.dll')
)

$outDir = Join-Path $repo 'build\BepInEx\plugins'
New-Item -ItemType Directory -Force -Path $outDir | Out-Null
$outDll = Join-Path $outDir 'IceFairyCheatPanel.dll'

$args = @('/target:library', '/langversion:5', '/nologo', ('/out:' + $outDll))
foreach ($r in $refs) {
    $args += ('/r:' + $r)
}
$args += $src

& $csc @args
if ($LASTEXITCODE -ne 0) {
    throw "编译失败，退出码：$LASTEXITCODE"
}

Write-Host "编译完成：$outDll"

if ($Install) {
    $pluginDir = Join-Path $GameDir 'BepInEx\plugins'
    New-Item -ItemType Directory -Force -Path $pluginDir | Out-Null
    Copy-Item -LiteralPath $outDll -Destination (Join-Path $pluginDir 'IceFairyCheatPanel.dll') -Force
    Write-Host "已安装到：$pluginDir"
}
