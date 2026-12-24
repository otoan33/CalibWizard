# PythonRuntime

pythonnet (Python.NET) で組み込むための、CalibWizard専用のPython実行環境です。

## 構成

```
PythonRuntime/
  python/          ← python.org の embeddable package（.gitignore対象。各自セットアップ）
  scripts/         ← C#から呼び出すPythonスクリプト（Gitで管理）
```

`python/` フォルダは numpy/scipy を含めるとサイズが大きく、バイナリの中身も
環境依存のため、リポジトリにはコミットしていません。開発・ビルドのたびに
以下のセットアップスクリプトを一度実行してください。

## セットアップ

リポジトリルートで実行：

```powershell
powershell -ExecutionPolicy Bypass -File scripts/setup-python-runtime.ps1
```

これで `App/PythonRuntime/python` に、以下を含むPython実行環境が作られます。

- python.org の embeddable package（CPython本体）
- pip
- numpy, scipy, matplotlib

## アプリからの利用

Pythonを使う処理の前に `PythonHost.Initialize()` を呼びます（2回目以降は何もしません）。
起動時には初期化していません。終了時の後片付けは `App.xaml.cs` の `OnExit` で行います。
Python側の処理は `PythonRuntime/scripts/*.py` に置き、次のように呼び出します。

```csharp
PythonHost.Initialize();
using (PythonHost.GilScope())
{
    dynamic calibration = Py.Import("calibration_example");
    var offset = calibration.solve_offset(measured, target);
}
```

## 単一exe化（publish）

publishの前にセットアップを済ませてください（未実行だとPythonを含まないexeになります）。

`dotnet publish` で単一exeにする際は、`PythonRuntime` フォルダ一式が
Content としてビルド出力にコピーされ、`PublishSingleFile` + 自己展開設定に
より1つのexeに含められます（`App.csproj` 参照）。

```powershell
dotnet publish App/App.csproj -c Release -r win-x64 `
    -p:PublishSingleFile=true -p:SelfContained=true `
    -p:IncludeAllContentForSelfExtract=true
```
