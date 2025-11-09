using Domain.Classes;
using Domain.Enum;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace Data.Context
{
    public class ECommerceContext : DbContext
    {

        public ECommerceContext(DbContextOptions options) : base(options) { }


        public virtual DbSet<User>? Users { get; set; }
        public virtual DbSet<Product> Products { get; set; }
        public virtual DbSet<Brand> Brands { get; set; }
        public virtual DbSet<Category> Categories { get; set; }
        public virtual DbSet<ProductColor> ProductColors { get; set; }
        public virtual DbSet<UserSession> UserSessions { get; set; }
        public virtual DbSet<Purchase> Purchases { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>().ToTable("Users").Property(x => x.Role).HasColumnName("Role").IsRequired().HasConversion(
             role => role.ToString(), str => (ERole)Enum.Parse(typeof(ERole), str)).HasColumnType("nvarchar(max)");

            modelBuilder.Entity<Purchase>().ToTable("Purchases");
            modelBuilder.Entity<Product>().ToTable("Products");
            modelBuilder.Entity<Brand>().ToTable("Brands");
            modelBuilder.Entity<Category>().ToTable("Categories").HasKey(c => c.Name);
            modelBuilder.Entity<ProductColor>().ToTable("ProductColors").HasKey(c => c.Name);
            modelBuilder.Entity<UserSession>().ToTable("UserSessions");
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                string directory = Directory.GetCurrentDirectory();

                IConfigurationRoot configuration = new ConfigurationBuilder()
                .SetBasePath(directory)
                .AddJsonFile("appsettings.json")
                .Build();

                var connectionString = configuration.GetConnectionString(@"ecommercedb");

                optionsBuilder.UseSqlServer(connectionString);
            }
        }
    }
}
