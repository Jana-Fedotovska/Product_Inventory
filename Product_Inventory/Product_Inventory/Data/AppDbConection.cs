using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Product_Inventory.Models;
using StoreInventory.Models;

namespace Product_Inventory.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Product> Products { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Database created in the app working directory (output folder)
            optionsBuilder.UseSqlite("Data Source=storeInventory.db");
        }
    }

}
