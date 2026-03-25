using System;
using System.Windows.Forms;
using KuilansERP.Controllers;
using KuilansERP.Views.Auth;

namespace KuilansERP
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Start the login form
            LoginView loginView = new LoginView();
            Application.Run(loginView);
        }
    }
}