using Microsoft.EntityFrameworkCore;
using WebApplication2.Models;

namespace WebApplication2.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Role> Roles { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Stock> Stocks { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<StockMovement> StockMovements { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Role>().ToTable("roles");
            modelBuilder.Entity<User>().ToTable("users");
            modelBuilder.Entity<Category>().ToTable("categories");
            modelBuilder.Entity<Product>().ToTable("products");
            modelBuilder.Entity<Stock>().ToTable("stock");
            modelBuilder.Entity<Order>().ToTable("orders");
            modelBuilder.Entity<OrderItem>().ToTable("order_items");
            modelBuilder.Entity<StockMovement>().ToTable("stock_movements");


            modelBuilder.Entity<Product>(entity =>
            {
                entity.Property(p => p.Id).HasColumnName("id");
                entity.Property(p => p.CategoryId).HasColumnName("category_id");
                entity.Property(p => p.Name).HasColumnName("name");
                entity.Property(p => p.Description).HasColumnName("description");
                entity.Property(p => p.Composition).HasColumnName("composition");
                entity.Property(p => p.Price).HasColumnName("price");
                entity.Property(p => p.PhotoUrl).HasColumnName("photo_url");
                entity.Property(p => p.IsActive).HasColumnName("is_active");
                entity.Property(p => p.CreatedAt).HasColumnName("created_at");
            });

            modelBuilder.Entity<Role>(entity =>
            {
                entity.Property(r => r.Id).HasColumnName("id");
                entity.Property(r => r.Name).HasColumnName("name");
            });

            modelBuilder.Entity<User>(entity =>
            {
                entity.Property(u => u.Id).HasColumnName("id");
                entity.Property(u => u.RoleId).HasColumnName("role_id");
                entity.Property(u => u.FullName).HasColumnName("full_name");
                entity.Property(u => u.Email).HasColumnName("email");
                entity.Property(u => u.Phone).HasColumnName("phone");
                entity.Property(u => u.PasswordHash).HasColumnName("password_hash");
                entity.Property(u => u.Address).HasColumnName("address");
                entity.Property(u => u.IsBlocked).HasColumnName("is_blocked");
                entity.Property(u => u.CreatedAt).HasColumnName("created_at");
            });

            modelBuilder.Entity<Category>(entity =>
            {
                entity.Property(c => c.Id).HasColumnName("id");
                entity.Property(c => c.Name).HasColumnName("name");
                entity.Property(c => c.Description).HasColumnName("description");
            });

            modelBuilder.Entity<Product>(entity =>
            {
                entity.Property(p => p.Id).HasColumnName("id");
                entity.Property(p => p.CategoryId).HasColumnName("category_id");
                entity.Property(p => p.Name).HasColumnName("name");
                entity.Property(p => p.Description).HasColumnName("description");
                entity.Property(p => p.Composition).HasColumnName("composition");
                entity.Property(p => p.Price).HasColumnName("price");
                entity.Property(p => p.PhotoUrl).HasColumnName("photo_url");
                entity.Property(p => p.IsActive).HasColumnName("is_active");
                entity.Property(p => p.CreatedAt).HasColumnName("created_at");
            });

            modelBuilder.Entity<Stock>(entity =>
            {
                entity.Property(s => s.Id).HasColumnName("id");
                entity.Property(s => s.ProductId).HasColumnName("product_id");
                entity.Property(s => s.Quantity).HasColumnName("quantity");
                entity.Property(s => s.MinQuantity).HasColumnName("min_quantity");
                entity.Property(s => s.UpdatedAt).HasColumnName("updated_at");
            });

            modelBuilder.Entity<Order>(entity =>
            {
                entity.Property(o => o.Id).HasColumnName("id");
                entity.Property(o => o.ClientId).HasColumnName("client_id");
                entity.Property(o => o.ManagerId).HasColumnName("manager_id");
                entity.Property(o => o.Status).HasColumnName("status");
                entity.Property(o => o.DeliveryAddress).HasColumnName("delivery_address");
                entity.Property(o => o.DeliveryDate).HasColumnName("delivery_date");
                entity.Property(o => o.CardText).HasColumnName("card_text");
                entity.Property(o => o.TotalPrice).HasColumnName("total_price");
                entity.Property(o => o.CreatedAt).HasColumnName("created_at");
            });

            modelBuilder.Entity<OrderItem>(entity =>
            {
                entity.Property(oi => oi.Id).HasColumnName("id");
                entity.Property(oi => oi.OrderId).HasColumnName("order_id");
                entity.Property(oi => oi.ProductId).HasColumnName("product_id");
                entity.Property(oi => oi.Quantity).HasColumnName("quantity");
                entity.Property(oi => oi.PriceAtOrder).HasColumnName("price_at_order");
            });

            modelBuilder.Entity<StockMovement>(entity =>
            {
                entity.Property(sm => sm.Id).HasColumnName("id");
                entity.Property(sm => sm.ProductId).HasColumnName("product_id");
                entity.Property(sm => sm.UserId).HasColumnName("user_id");
                entity.Property(sm => sm.Type).HasColumnName("type");
                entity.Property(sm => sm.QuantityChange).HasColumnName("quantity_change");
                entity.Property(sm => sm.Comment).HasColumnName("comment");
                entity.Property(sm => sm.CreatedAt).HasColumnName("created_at");
            });

            modelBuilder.Entity<Order>()
                .HasOne(o => o.Client)
                .WithMany()
                .HasForeignKey(o => o.ClientId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Order>()
                .HasOne(o => o.Manager)
                .WithMany()
                .HasForeignKey(o => o.ManagerId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Stock>()
                .HasOne(s => s.Product)
                .WithOne(p => p.Stock)
                .HasForeignKey<Stock>(s => s.ProductId);
        }
    }
}
