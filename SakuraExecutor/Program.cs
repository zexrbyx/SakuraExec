using System;
using System.Windows.Forms;

namespace SakuraExecutor
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();

            // 1. Create Form1 instance (this runs its constructor, which launches the splash screen)
            Sakura mainForm = new Sakura();
            
            // 2. Run the application loop using the created instance.
            // Form1 remains invisible (Opacity = 0.0) until the splash screen finishes.
            Application.Run(mainForm); 
        }
    }
}