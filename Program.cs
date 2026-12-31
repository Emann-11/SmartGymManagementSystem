using System;
using System.Windows.Forms;

namespace SmartGymManagementSystem
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            
            // Show Splash Screen first
            SplashScreenForm splash = new SplashScreenForm();
            splash.ShowDialog();
            
            // After splash screen closes, show login form
            Application.Run(new LoginForm());
        }
    }
}