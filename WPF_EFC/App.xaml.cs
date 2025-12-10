using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Configuration;
using System.Data;
using System.Windows;
using WPF_EFC.Data;
using WPF_EFC.ViewModels;

namespace WPF_EFC
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    //Ez minden WPF program Entry Pointja
    public partial class App : Application
    {
        //Overridoljuk az OnStartupot, melyet program indításkor automatikusan meghív.
        protected override void OnStartup(StartupEventArgs e) {

            #region DB Migration
            //minden programindításkor lefut az EF Core migrációellenőrzés, és ha vannak új migrációk, azokat alkalmazza
            using(var context = new ContosoPizzaContext()) {
                // Csak futtatja a migrációkat, ha vannak függőben
                if(context.Database.GetPendingMigrations().Any()) {
                    context.Database.Migrate();
                }
            }
            #endregion

            //Főablak példányosítása és megjeelenításe
            MainWindow = new MainWindow();
            MainWindow.Show();

            base.OnStartup(e);
        }
    }

}
