using System.IO;
using System.Text.Json;
using System.Windows;

namespace App.Screens
{
    /// <summary>
    /// 条件設定画面の初期値を、"Results" と同じ階層の "default_conditions.json" から読み込む。
    /// </summary>
    public sealed class DefaultConditions
    {
        private const string FileName = "default_conditions.json";

        private static readonly JsonDocumentOptions DocumentOptions = new()
        {
            CommentHandling = JsonCommentHandling.Skip,
            AllowTrailingCommas = true,
        };

        private readonly JsonElement _section;

        private DefaultConditions(JsonElement section)
        {
            _section = section;
        }

        private static string FilePath => Path.Combine(AppDomain.CurrentDomain.BaseDirectory, FileName);

        /// <summary>
        /// ファイルが無ければひな形を書き出す。既にあるファイルは上書きしない。
        /// </summary>
        public static void EnsureFileExists()
        {
            if (File.Exists(FilePath))
            {
                return;
            }

            try
            {
                using var template = typeof(DefaultConditions).Assembly.GetManifestResourceStream(FileName)!;
                using var file = File.Create(FilePath);
                template.CopyTo(file);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                // 書き出せない場合は、読み込み時に警告を表示する。
            }
        }

        public static DefaultConditions Load(string sectionName)
        {
            try
            {
                EnsureFileExists();
                using var document = JsonDocument.Parse(File.ReadAllText(FilePath), DocumentOptions);
                if (document.RootElement.ValueKind == JsonValueKind.Object &&
                    document.RootElement.TryGetProperty(sectionName, out var section))
                {
                    return new DefaultConditions(section.Clone());
                }
            }
            catch (Exception ex) when (ex is JsonException or IOException or UnauthorizedAccessException)
            {
                MessageBox.Show($"{FileName} を読み込めないため、初期値なしで表示します。\n\n{ex.Message}",
                    "初期値の読み込み", MessageBoxButton.OK, MessageBoxImage.Warning);
            }

            return new DefaultConditions(default);
        }

        /// <summary>
        /// 入力欄に表示する文字列を返す。項目が無い、または null の場合は空文字。
        /// </summary>
        public string GetText(string key)
        {
            if (_section.ValueKind != JsonValueKind.Object || !_section.TryGetProperty(key, out var value))
            {
                return "";
            }

            return value.ValueKind switch
            {
                JsonValueKind.Number => value.GetRawText(),
                JsonValueKind.String => value.GetString()!,
                _ => "",
            };
        }
    }
}
