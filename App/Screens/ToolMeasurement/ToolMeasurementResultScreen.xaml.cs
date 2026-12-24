using System.IO;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using Python.Runtime;

namespace App.Screens
{
    public partial class ToolMeasurementResultScreen : UserControl
    {
        public event EventHandler? ApplyRequested;
        public event EventHandler? FinishRequested;

        public ToolMeasurementResultScreen(string sessionFolder, ToolMeasurementConditions conditions)
        {
            InitializeComponent();

            ReferencePositionText.Text =
                $"J1={conditions.J1}  J2={conditions.J2}  J3={conditions.J3}  " +
                $"J4={conditions.J4}  J5={conditions.J5}  J6={conditions.J6}";
            J5RangeText.Text = $"開始角度={conditions.J5Start}  終了角度={conditions.J5End}  ステップ幅={conditions.J5Step}";
            J6RangeText.Text = $"開始角度={conditions.J6Start}  終了角度={conditions.J6End}  ステップ幅={conditions.J6Step}";

            ShowFigure(Path.Combine(sessionFolder, "result.png"));
        }

        private async void ShowFigure(string figurePath)
        {
            try
            {
                // 初期化と終了はUIスレッドで行い、時間のかかる作図だけを別スレッドにする。
                PythonHost.Initialize();
                await Task.Run(() =>
                {
                    using (PythonHost.GilScope())
                    {
                        dynamic plot = Py.Import("plot_result");
                        plot.save_result_figure(figurePath);
                    }
                });

                // OnLoadで読み切り、PNGファイルをロックしない。
                var bitmap = new BitmapImage();
                bitmap.BeginInit();
                bitmap.CacheOption = BitmapCacheOption.OnLoad;
                bitmap.UriSource = new Uri(figurePath);
                bitmap.EndInit();

                FigureImage.Source = bitmap;
                FigureStatusText.Visibility = Visibility.Collapsed;
            }
            catch (Exception ex)
            {
                FigureStatusText.Text = $"図を作成できませんでした：{ex.Message}";
            }
        }

        private void ApplyButton_Click(object sender, RoutedEventArgs e)
        {
            ApplyRequested?.Invoke(this, EventArgs.Empty);
        }

        private void FinishButton_Click(object sender, RoutedEventArgs e)
        {
            FinishRequested?.Invoke(this, EventArgs.Empty);
        }
    }
}
