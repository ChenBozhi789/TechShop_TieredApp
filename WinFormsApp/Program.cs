using BusinessLayer;
using DataAccessLayer.Models.Admin_App.Forms;
using Microsoft.Extensions.DependencyInjection;

namespace DataAccessLayer.Models
{
    internal static class Program
    {
        private const string ConnectionString =
            "Server=(localdb)\\SDV701ComputerApp;Database=ComputerStoreDB;Trusted_Connection=True;";

        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();

            // Composition root: wire each layer through its own registration method.
            var services = new ServiceCollection();
            services.AddInfrastructure(ConnectionString);
            services.AddApplication();
            services.AddTransient<MainForm>();

            using var provider = services.BuildServiceProvider();
            // One scope for the lifetime of the app, so the forms share one DbContext.
            using var scope = provider.CreateScope();

            Application.Run(scope.ServiceProvider.GetRequiredService<MainForm>());
        }
    }
}
