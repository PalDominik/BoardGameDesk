using BoardGameDesk_PLD;
using System.Runtime.InteropServices;
using System.Windows;

namespace BoardGameDesktop
{
    public partial class App : Application
    {
        [DllImport("kernel32.dll")]
        private static extern bool AllocConsole();

        private void App_Startup(object sender, StartupEventArgs e)
        {
            if (e.Args.Contains("--stat"))
            {
                AllocConsole();          // konzolablak nyitása
                Statisztika.Futtat();
                Shutdown();
            }
            else
            {
                new MainWindow().Show();
            }
        }
    }
}
