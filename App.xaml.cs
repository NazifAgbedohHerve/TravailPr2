using Microsoft.EntityFrameworkCore;
using System.Configuration;
using System.Data;
using System.Windows;
using TravailPr2.Data;

namespace TravailPr2
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            var factory = new DbContextFactory();
            using var db = factory.CreateDbContext(Array.Empty<string>());
            db.Database.Migrate();
        }
    }

}
