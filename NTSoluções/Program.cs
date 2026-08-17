
using NTSoluções.AplicationContext;

namespace NTSoluções
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        public static NTSolutionsContext AppContext { get; private set; } = null!;
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();

            //Database.Initialize();

            AppContext = new NTSolutionsContext();
            Application.Run(AppContext);
        }
    }
}