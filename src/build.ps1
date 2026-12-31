param(
    [switch]$SkipIcons
)

$ErrorActionPreference = 'Stop'
$srcDir = Split-Path -Parent $MyInvocation.MyCommand.Path
$outDir = Split-Path -Parent $srcDir
$csc = 'C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe'

if (-not (Test-Path $csc)) {
    throw "未找到 Windows 内置 C# 编译器: $csc"
}

$iconGenCs   = Join-Path $srcDir 'IconGen.cs'
$blackCs     = Join-Path $srcDir 'BlackScreen.cs'
$hotkeyCs    = Join-Path $srcDir 'HotkeySupport.cs'
$blackIco    = Join-Path $srcDir 'BlackScreen.ico'
$switchIco   = Join-Path $srcDir 'ModeSwitch.ico'
$mainExe     = Join-Path $outDir '一键黑屏.exe'
$settingsExe = Join-Path $outDir '黑屏设置.exe'

if (-not $SkipIcons) {
    Write-Host '[1/3] 正在生成多分辨率图标...' -ForegroundColor Cyan
    $iconGenExe = Join-Path $srcDir 'IconGen.exe'
    & $csc /nologo /optimize+ "/out:$iconGenExe" /r:System.Drawing.dll $iconGenCs
    if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }
    & $iconGenExe $srcDir
    Remove-Item $iconGenExe, (Join-Path $srcDir 'BlackScreen_preview.png'), (Join-Path $srcDir 'ModeSwitch_preview.png') -ErrorAction SilentlyContinue
}

Write-Host '[2/3] 正在编译 一键黑屏.exe ...' -ForegroundColor Cyan
& $csc /nologo /target:winexe /optimize+ /utf8output `
    "/win32icon:$blackIco" `
    "/out:$mainExe" `
    /r:System.Windows.Forms.dll /r:System.Drawing.dll `
    $blackCs $hotkeyCs
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }

Write-Host '[3/3] 正在编译 黑屏设置.exe ...' -ForegroundColor Cyan
& $csc /nologo /target:winexe /optimize+ /utf8output `
    "/win32icon:$switchIco" `
    "/out:$settingsExe" `
    /r:System.Windows.Forms.dll /r:System.Drawing.dll `
    $blackCs $hotkeyCs
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }

Write-Host '编译完成！输出目录:' $outDir -ForegroundColor Green
Get-ChildItem (Join-Path $outDir '*.exe') | Select-Object Name, Length, LastWriteTime
