using System.Configuration;
using System.Data;
using System.Windows;

namespace CS3280Assignment5
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            DispatcherUnhandledException += (sender, args) =>
            {
                MessageBox.Show("Unhandled exception: " + args.Exception.Message);
                args.Handled = true;
            };
        }
    }

}
