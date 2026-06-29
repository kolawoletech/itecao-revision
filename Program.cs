using System;
using System.Windows.Forms;
using Revision.Forms;

namespace Revision
{
    /// <summary>
    /// Application entry point for the Event Ticketing System.
    /// 
    /// TEACHING NOTES - Entry Point:
    /// ==============================
    /// 
    /// WHAT IS PROGRAM.CS?
    /// - First file executed when application starts
    /// - Contains Main() method - application entry point
    /// - For Windows Forms: Initializes Application and starts first form
    /// 
    /// APPLICATION FLOW:
    /// 1. Program.cs Main() runs
    /// 2. Application.EnableVisualStyles() - Modern look
    /// 3. Application.Run(new LoginForm()) - Show first form
    /// 4. LoginForm displays
    /// 5. When LoginForm closes, application ends
    /// 
    /// WINDOWS FORMS vs CONSOLE:
    /// Console: System.Console.WriteLine()
    /// Windows Forms: Uses Application class to manage windows/forms
    /// </summary>
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // TEACHING: Enable visual styles for modern appearance
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // TEACHING: ApplicationConfiguration required for Windows Forms
            Application.ApplicationExit += Application_ApplicationExit;

            // TEACHING: Run the LoginForm as the first form
            // Application.Run() keeps the application running
            // When LoginForm closes, application exits
            Application.Run(new LoginForm());
        }

        private static void Application_ApplicationExit(object sender, EventArgs e)
        {
            // TEACHING: Cleanup code runs when application closes
            // Could save data, close files, etc.
        }
    }
}
