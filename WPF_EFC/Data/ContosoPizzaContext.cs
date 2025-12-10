using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System.IO;
using WPF_EFC.Models;

namespace WPF_EFC.Data {
    internal class ContosoPizzaContext  : DbContext{

        public DbSet<Costumer> Costumers { get; set; } = null;

        public DbSet<Order> Orders { get; set; } = null;

        public DbSet<Product> Products { get; set; } = null;

        public DbSet<OrderDetail> OrderDetails { get; set; } = null;
        

        
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) {
            //Itt van a Connectiuon string ami nagyon rossz helyen van itt, csak fejlesztéshez jó!!!!!
            // optionsBuilder.UseSqlServer(@"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=ContosoPizza-Part1;Integrated Security=True;");

            //Connection string olvasása json fájlból
            if(!optionsBuilder.IsConfigured) {
                // config fájl betöltése
                IConfigurationRoot configuration = new ConfigurationBuilder()
                    .SetBasePath(Directory.GetCurrentDirectory())
                    .AddJsonFile("appsettings.json")
                    .Build();

                var connectionString = configuration.GetConnectionString("DefaultConnection");

                optionsBuilder.UseSqlServer(connectionString);
            }

        }

    }
}
