<#
.SYNOPSIS
    App/PythonRuntime/python に、pythonnet から呼び出すための組み込み用Python
    （python.org の embeddable package）を用意し、numpy/scipy/matplotlib をインストールする。

.DESCRIPTION
    このスクリプトはローカル環境でのセットアップ用。App/PythonRuntime/python は
    .gitignore 済みなので、開発者・ビルドマシンごとに一度実行する想定。
    最終的に dotnet publish で単一exeに固める際は、この PythonRuntime フォルダ
    一式が Content として同梱され、自己展開される。

.PARAMETER PythonVersion
    使用するPythonのバージョン（python.orgのembeddable packageとして配布されているもの）。

.EXAMPLE
    powershell -ExecutionPolicy Bypass -File scripts/setup-python-runtime.ps1
#>
[CmdletBinding()]
param(
    [string]$PythonVersion = "3.11.9"
)

$ErrorActionPreference = "Stop"

$repoRoot = Split-Path -Parent $PSScriptRoot
$runtimeRoot = Join-Path $repoRoot "App\PythonRuntime\python"
$downloadDir = Join-Path $env:TEMP "CalibWizard-pyruntime"

New-Item -ItemType Directory -Force -Path $downloadDir | Out-Null

if (Test-Path $runtimeRoot) {
    Write-Host "既に $runtimeRoot が存在します。作り直す場合は先に削除してください。" -ForegroundColor Yellow
    exit 0
}

# 1. embeddable package のダウンロードと展開
$zipUrl = "https://www.python.org/ftp/python/$PythonVersion/python-$PythonVersion-embed-amd64.zip"
$zipPath = Join-Path $downloadDir "python-embed.zip"
Write-Host "Downloading $zipUrl ..."
Invoke-WebRequest -Uri $zipUrl -OutFile $zipPath

New-Item -ItemType Directory -Force -Path $runtimeRoot | Out-Null
Expand-Archive -Path $zipPath -DestinationPath $runtimeRoot -Force

# 2. site-packages を有効化（embeddable版はデフォルトでは無効）
$pthFile = Get-ChildItem -Path $runtimeRoot -Filter "python*._pth" | Select-Object -First 1
if (-not $pthFile) {
    throw "python*._pth が見つかりません。"
}
(Get-Content $pthFile.FullName) -replace '^#import site$', 'import site' |
    Set-Content $pthFile.FullName
Add-Content -Path $pthFile.FullName -Value "./Lib/site-packages"

# 3. pip の導入
$getPipPath = Join-Path $downloadDir "get-pip.py"
Write-Host "Downloading get-pip.py ..."
Invoke-WebRequest -Uri "https://bootstrap.pypa.io/get-pip.py" -OutFile $getPipPath

$pythonExe = Join-Path $runtimeRoot "python.exe"
& $pythonExe $getPipPath --no-warn-script-location
if ($LASTEXITCODE -ne 0) { throw "インストールに失敗しました。$runtimeRoot を削除して再実行してください。" }

# 4. numpy / scipy / matplotlib のインストール
& $pythonExe -m pip install --no-warn-script-location numpy scipy matplotlib
if ($LASTEXITCODE -ne 0) { throw "インストールに失敗しました。$runtimeRoot を削除して再実行してください。" }

Write-Host "完了しました: $runtimeRoot" -ForegroundColor Green
Write-Host "App/PythonRuntime/python 配下に組み込み用Python（numpy/scipy/matplotlib込み）が用意されました。"

