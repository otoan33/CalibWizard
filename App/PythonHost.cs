using System.IO;
using System.Linq;
using Python.Runtime;

namespace App
{
    /// <summary>
    /// pythonnet（Python.NET）で組み込みPython（App/PythonRuntime/python）を初期化・終了する。
    /// numpy/scipyを使ったPythonスクリプトをApp/PythonRuntime/scripts配下から呼び出すための入口。
    /// </summary>
    public static class PythonHost
    {
        private static bool _initialized;

        /// <summary>
        /// 組み込みPythonランタイムのルートフォルダ（python.exeがある場所）。
        /// </summary>
        public static string PythonRuntimeDirectory =>
            Path.Combine(AppContext.BaseDirectory, "PythonRuntime", "python");

        /// <summary>
        /// Pythonスクリプト（.py）を置くフォルダ。
        /// </summary>
        public static string ScriptsDirectory =>
            Path.Combine(AppContext.BaseDirectory, "PythonRuntime", "scripts");

        /// <summary>
        /// PythonEngineを初期化する。アプリ起動時に一度だけ呼び出す。
        /// </summary>
        public static void Initialize()
        {
            if (_initialized)
            {
                return;
            }

            var pythonDll = FindPythonDll(PythonRuntimeDirectory);
            if (pythonDll is null)
            {
                throw new InvalidOperationException(
                    $"組み込みPythonが見つかりません。scripts/setup-python-runtime.ps1 を実行して " +
                    $"{PythonRuntimeDirectory} を準備してください。");
            }

            Runtime.PythonDLL = pythonDll;
            PythonEngine.PythonHome = PythonRuntimeDirectory;
            PythonEngine.Initialize();
            PythonEngine.BeginAllowThreads();

            _initialized = true;
        }

        /// <summary>
        /// PythonEngineを終了する。アプリ終了時に一度だけ呼び出す。
        /// </summary>
        public static void Shutdown()
        {
            if (!_initialized)
            {
                return;
            }

            PythonEngine.Shutdown();
            _initialized = false;
        }

        /// <summary>
        /// ScriptsDirectory配下のモジュールをインポートして利用するためのGILスコープを開く。
        /// 使用例:
        /// using (PythonHost.GilScope())
        /// {
        ///     dynamic calibration = Py.Import("calibration_example");
        ///     var offset = calibration.solve_offset(measured, target);
        /// }
        /// </summary>
        public static Py.GILState GilScope()
        {
            if (!_initialized)
            {
                throw new InvalidOperationException("PythonHost.Initialize() を先に呼び出してください。");
            }

            EnsureScriptsPathAdded();
            return Py.GIL();
        }

        private static bool _scriptsPathAdded;

        private static void EnsureScriptsPathAdded()
        {
            if (_scriptsPathAdded)
            {
                return;
            }

            using (Py.GIL())
            {
                dynamic sys = Py.Import("sys");
                sys.path.append(ScriptsDirectory);
            }

            _scriptsPathAdded = true;
        }

        private static string? FindPythonDll(string runtimeDirectory)
        {
            if (!Directory.Exists(runtimeDirectory))
            {
                return null;
            }

            return Directory.GetFiles(runtimeDirectory, "python3*.dll")
                .FirstOrDefault(path => !Path.GetFileName(path).Equals("python3.dll", StringComparison.OrdinalIgnoreCase));
        }
    }
}
