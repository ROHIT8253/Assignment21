using CustVendorWebAPIsCRUD.Model;


using Microsoft.EntityFrameworkCore;


namespace CustVendorWebAPIsCRUD.Data
{
    public class AppDbContext : DbContext 
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { 
        }

        public DbSet<Customer> Customers { get; set; }

        public DbSet<Vendor> Vendors { get; set; }
    }
}
