using ExteraECommerceV2.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace ExteraECommerceV2.Data
{
    public class ApplicationDbContext:IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : base(options)
        {
        }

        public ApplicationDbContext()
        {
        }

        public DbSet<Product> Products {  get; set; }
        public DbSet<Category> categories { get; set; }
        public DbSet<Brand> Brands  { get; set; }
        public DbSet<ProductColor> ProductColors  { get; set; }
        public DbSet<ProductSubImg>ProductSubImgs  { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            optionsBuilder.UseSqlServer("Data Source=.;Initial Catalog=ExteraECommerceV2;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True;Application Intent=ReadWrite;Multi Subnet Failover=False");
        }
    }
}
