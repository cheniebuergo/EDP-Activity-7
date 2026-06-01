using System;
using System.Windows.Forms;
using RestaurantIS.Forms;

namespace RestaurantIS
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new LoginForm());   
        }
    }
}