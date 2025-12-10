using Microsoft.EntityFrameworkCore;
using WPF_EFC.Models;

namespace WPF_EFC.Data {
    internal class ContosoPizzaContext  : DbContext{

        public DbSet<Costumer> Costumers { get; set; } = null;

        public DbSet<Order> Orders { get; set; } = null;

        public DbSet<Product> Products { get; set; } = null;

        public DbSet<OrderDetail> OrderDetails { get; set; } = null;
        

        //Itt van a Connectiuon string ami nagyon rossz helyen van itt!!!!!
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) {
            optionsBuilder.UseSqlServer(@"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=ContosoPizza-Part1;Integrated Security=True;");
        }

    }
}
