using System.Data.Entity;
using StroyMaterialy.Models;

namespace StroyMaterialy.Data
{
    public class AppDbContext : DbContext
    {
        static AppDbContext()
        {
            Database.SetInitializer<AppDbContext>(null);
        }

        public AppDbContext() : base("name=StroyMaterialyConnection")
        {
        }

        public DbSet<Role> Roles { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Manufacturer> Manufacturers { get; set; }
        public DbSet<Supplier> Suppliers { get; set; }
        public DbSet<Unit> Units { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<PickupPoint> PickupPoints { get; set; }
        public DbSet<CustomerOrder> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<OrderItem>().HasKey(item => new { item.OrderId, item.Article });
            modelBuilder.Entity<Product>().Property(product => product.Price).HasPrecision(18, 2);

            modelBuilder.Entity<User>()
                .HasRequired(user => user.Role)
                .WithMany(role => role.Users)
                .HasForeignKey(user => user.RoleId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Product>()
                .HasRequired(product => product.Category)
                .WithMany(category => category.Products)
                .HasForeignKey(product => product.CategoryId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Product>()
                .HasRequired(product => product.Manufacturer)
                .WithMany(manufacturer => manufacturer.Products)
                .HasForeignKey(product => product.ManufacturerId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Product>()
                .HasRequired(product => product.Supplier)
                .WithMany(supplier => supplier.Products)
                .HasForeignKey(product => product.SupplierId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Product>()
                .HasRequired(product => product.Unit)
                .WithMany(unit => unit.Products)
                .HasForeignKey(product => product.UnitId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<CustomerOrder>()
                .HasRequired(order => order.Client)
                .WithMany(user => user.Orders)
                .HasForeignKey(order => order.ClientId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<CustomerOrder>()
                .HasRequired(order => order.PickupPoint)
                .WithMany(point => point.Orders)
                .HasForeignKey(order => order.PickupPointId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<OrderItem>()
                .HasRequired(item => item.Order)
                .WithMany(order => order.Items)
                .HasForeignKey(item => item.OrderId)
                .WillCascadeOnDelete(true);

            modelBuilder.Entity<OrderItem>()
                .HasRequired(item => item.Product)
                .WithMany(product => product.OrderItems)
                .HasForeignKey(item => item.Article)
                .WillCascadeOnDelete(false);

            base.OnModelCreating(modelBuilder);
        }
    }
}
