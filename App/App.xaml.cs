using System.Configuration;
using System.Data;
using System.Windows;

namespace App
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class AppBootstrap : Application
    {
        protected override void OnExit(ExitEventArgs e)
        {
            // PythonHost.Initialize()を呼んでいた場合のみ後片付けする（未使用なら何もしない）。
            PythonHost.Shutdown();
            base.OnExit(e);
        }
    }

}
