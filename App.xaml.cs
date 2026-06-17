using System.Configuration;
using System.Data;
using System.Windows;

namespace SubApp
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            Auth auth = new Auth();
            auth.Show();
        }
    }

}
