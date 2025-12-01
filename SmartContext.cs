using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMartProject
{
    public class SmartContext : DbContext
    {
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<SalesRecord> SalesRecords { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // LocalDB for development
            optionsBuilder.UseSqlServer(@"Server=(localdb)\MSSQLLocalDB;Database=SmartMartDB;Trusted_Connection=True;");
        }
    }
}

