using System.IO;
using System.Text.Json;

namespace App.Screens
{
    /// <summary>
    /// 計測セッションごとの結果保存フォルダを作成し、条件をJSONとして保存する。
    /// </summary>
    public static class SessionStorage
    {
        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            WriteIndented = true,
        };

        /// <summary>
        /// "Results/yyyyMMdd_HHmmss_プロセス名" のセッションフォルダを作成する。
        /// </summary>
        public static string CreateSession(string processName)
        {
            // 単一exeでは BaseDirectory が一時展開先になるため、exeのあるフォルダを基準にする。
            var exeDirectory = Path.GetDirectoryName(Environment.ProcessPath) ?? AppContext.BaseDirectory;
            var resultsRoot = Path.Combine(exeDirectory, "Results");
            var sessionFolder = Path.Combine(resultsRoot, $"{DateTime.Now:yyyyMMdd_HHmmss}_{processName}");
            Directory.CreateDirectory(sessionFolder);
            return sessionFolder;
        }

        /// <summary>
        /// 条件を "conditions.json" としてセッションフォルダに保存する。
        /// </summary>
        public static void SaveConditions<T>(string sessionFolder, T conditions)
        {
            var json = JsonSerializer.Serialize(conditions, JsonOptions);
            File.WriteAllText(Path.Combine(sessionFolder, "conditions.json"), json);
        }

        /// <summary>
        /// セッションフォルダにCSVファイルを新規作成する。
        /// </summary>
        public static StreamWriter CreateCsv(string sessionFolder, string fileName, string header)
        {
            var path = Path.Combine(sessionFolder, fileName);
            var writer = new StreamWriter(path, append: false);
            writer.WriteLine(header);
            return writer;
        }

        /// <summary>
        /// CSVファイルに1行書き込む。
        /// </summary>
        public static void WriteCsvLine(StreamWriter writer, string line)
        {
            writer.WriteLine(line);
        }

        /// <summary>
        /// CSVファイルを閉じる。
        /// </summary>
        public static void CloseCsv(StreamWriter writer)
        {
            writer.Flush();
            writer.Close();
        }
    }
}
