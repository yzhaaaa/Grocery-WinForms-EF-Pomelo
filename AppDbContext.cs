using Microsoft.EntityFrameworkCore;
using WinFormsApp1.Models;

namespace WinFormsApp1
{
    public class AppDbContext : DbContext
    {
        public DbSet<UserT> UsersT { get; set; }
        public DbSet<GroceryItemT> GroceryItemT { get; set; }
        public DbSet<CategoryT> CategoryT { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            var connectionString = "Server=localhost;Database=GroceryDb;User=root;Password='';";
            optionsBuilder.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString));
        }
    }
}