using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Threading;

namespace CalibWizard
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly ObservableCollection<WizardStep> _steps = new()
        {
            new() { Number = 1, Title = "ようこそ", Subtitle = "はじめに", Heading = "キャリブレーションを始めましょう",
                    Description = "このウィザードでは機器の校正を順を追って行います。" },
            new() { Number = 2, Title = "機器の選択", Subtitle = "対象デバイス", Heading = "校正する機器を選択",
                    Description = "PC に接続されている機器から対象を 1 つ選んでください。" },
            new() { Number = 3, Title = "パラメータ", Subtitle = "測定条件", Heading = "測定条件を設定",
                    Description = "精度とサンプル数を調整します。通常は既定値のままで問題ありません。" },
            new() { Number = 4, Title = "実行", Subtitle = "測定と補正", Heading = "キャリブレーション実行中",
                    Description = "完了するまで機器を動かさないでください。" },
            new() { Number = 5, Title = "完了", Subtitle = "結果の確認", Heading = "キャリブレーション完了",
                    Description = "結果のサマリーです。レポートは自動で保存されました。", IsLast = true },
        };

        private static readonly (double At, string Phase, string Log)[] Script =
        {
            (0,  "接続確認", "[INFO] Connecting to CAM-X200 via USB 3.0 ..."),
            (6,  "接続確認", "[ OK ] Device handshake completed (fw 2.4.1)"),
            (14, "ウォームアップ", "[INFO] Warming up sensor ..."),
            (26, "測定", "[INFO] Measuring reference points 1-16"),
            (42, "測定", "[INFO] Measuring reference points 17-32"),
            (58, "測定", "[INFO] Measuring reference points 33-48"),
            (72, "解析", "[INFO] Fitting correction matrix (LM, 12 iter)"),
            (84, "解析", "[ OK ] Residual RMS = 0.018"),
            (92, "書き込み", "[INFO] Writing calibration table to device ..."),
            (100, "完了", "[ OK ] Calibration finished successfully."),
        };

        private readonly FrameworkElement[] _pages;
        private int _current = -1;
        private readonly DispatcherTimer _timer = new() { Interval = TimeSpan.FromMilliseconds(50) };
        private readonly Random _rng = new();
        private double _progress;
        private int _scriptIndex;

        public MainWindow()
        {
            InitializeComponent();
            _pages = new FrameworkElement[] { Page0, Page1, Page2, Page3, Page4 };
            StepList.ItemsSource = _steps;
            DotList.ItemsSource = _steps;
            _timer.Tick += Timer_Tick;
            Navigate(0);
        }

        private void Navigate(int index)
        {
            int dir = Math.Sign(index - _current);
            if (_current >= 0) _pages[_current].Visibility = Visibility.Collapsed;
            _current = index;

            // ページ切り替えアニメーション（フェード＋スライド）
            var page = _pages[index];
            page.Visibility = Visibility.Visible;
            var tt = new TranslateTransform(36 * dir, 0);
            page.RenderTransform = tt;
            var ease = new CubicEase { EasingMode = EasingMode.EaseOut };
            var duration = TimeSpan.FromMilliseconds(320);
            page.BeginAnimation(OpacityProperty, new DoubleAnimation(0, 1, duration) { EasingFunction = ease });
            tt.BeginAnimation(TranslateTransform.XProperty, new DoubleAnimation(36 * dir, 0, duration) { EasingFunction = ease });

            for (int i = 0; i < _steps.Count; i++)
                _steps[i].State = i < index ? "Done" : i == index ? "Current" : "Pending";
            if (index == _steps.Count - 1) _steps[index].State = "Done";

            var step = _steps[index];
            StepLabel.Text = $"STEP {step.Number} / {_steps.Count}";
            HeaderTitle.Text = step.Heading;
            HeaderDesc.Text = step.Description;

            BackButton.Visibility = index is 0 or 3 or 4 ? Visibility.Hidden : Visibility.Visible;
            NextButton.IsEnabled = true;
            NextIcon.Visibility = Visibility.Visible;
            NextText.Text = index switch
            {
                2 => "キャリブレーション開始",
                4 => "完了",
                _ => "次へ",
            };

            if (index == 3) StartCalibration();
            if (index == 4) PlaySuccess();
        }

        private void StartCalibration()
        {
            NextButton.IsEnabled = false;
            _progress = 0;
            _scriptIndex = 0;
            LogList.Items.Clear();
            UpdateProgress();
            _timer.Start();
        }

        private void Timer_Tick(object? sender, EventArgs e)
        {
            _progress = Math.Min(100, _progress + _rng.NextDouble() * 1.4);
            UpdateProgress();
            if (_progress >= 100)
            {
                _timer.Stop();
                NextButton.IsEnabled = true;
                EtaText.Text = "完了しました";
            }
        }

        private void UpdateProgress()
        {
            while (_scriptIndex < Script.Length && _progress >= Script[_scriptIndex].At)
            {
                var (_, phase, log) = Script[_scriptIndex++];
                PhaseText.Text = phase;
                LogList.Items.Add($"{DateTime.Now:HH:mm:ss}  {log}");
                LogScroll.ScrollToEnd();
            }
            PercentText.Text = $"{_progress:0}%";
            RunProgress.Value = _progress;
            EtaText.Text = $"残り 約 {Math.Ceiling((100 - _progress) * 0.05)} 秒";
            RingArc.Data = BuildArc(_progress / 100.0, 80, 68);
        }

        /// <summary>中心(c,c)・半径 r の円弧を 12 時方向から時計回りに描く</summary>
        private static Geometry BuildArc(double ratio, double c, double r)
        {
            if (ratio <= 0) return Geometry.Empty;
            double angle = Math.Min(ratio, 0.9999) * 2 * Math.PI;
            var start = new Point(c, c - r);
            var end = new Point(c + r * Math.Sin(angle), c - r * Math.Cos(angle));
            var figure = new PathFigure { StartPoint = start, IsClosed = false };
            figure.Segments.Add(new ArcSegment(end, new Size(r, r), 0, angle > Math.PI, SweepDirection.Clockwise, true));
            return new PathGeometry(new[] { figure });
        }

        private void PlaySuccess()
        {
            var anim = new DoubleAnimation(0.3, 1, TimeSpan.FromMilliseconds(700))
            {
                EasingFunction = new ElasticEase { Oscillations = 1, Springiness = 5, EasingMode = EasingMode.EaseOut }
            };
            SuccessScale.BeginAnimation(ScaleTransform.ScaleXProperty, anim);
            SuccessScale.BeginAnimation(ScaleTransform.ScaleYProperty, anim);
        }

        private void Next_Click(object sender, RoutedEventArgs e)
        {
            if (_current == _pages.Length - 1) Close();
            else Navigate(_current + 1);
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            if (_current > 0) Navigate(_current - 1);
        }

        private void Root_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ButtonState == MouseButtonState.Pressed) DragMove();
        }

        private void Minimize_Click(object sender, RoutedEventArgs e) => WindowState = WindowState.Minimized;

        private void Close_Click(object sender, RoutedEventArgs e) => Close();
    }
}
