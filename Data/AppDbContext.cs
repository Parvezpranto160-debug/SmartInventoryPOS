using System;
using System.IO;
using Microsoft.EntityFrameworkCore;
using SmartInventoryPOS.Models;

namespace SmartInventoryPOS.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Product> Products => Set<Product>();
        public DbSet<Purchase> Purchases => Set<Purchase>();
        public DbSet<Supplier> Suppliers => Set<Supplier>();
        public DbSet<Sale> Sales => Set<Sale>();
        public DbSet<Customer> Customers => Set<Customer>();
        protected override void OnConfiguring(
            DbContextOptionsBuilder optionsBuilder)
        {
            string appFolder = Path.Combine(
                Environment.GetFolderPath(
                    Environment.SpecialFolder.LocalApplicationData),
                "SmartInventoryPOS");

            Directory.CreateDirectory(appFolder);

            string databasePath = Path.Combine(appFolder, "inventory.db");

            optionsBuilder.UseSqlite($"Data Source={databasePath}");
        }
    }
}
