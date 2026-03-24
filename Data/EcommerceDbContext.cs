using Microsoft.EntityFrameworkCore;
using EcommerceAdmin.Models;
using E_CommerceApi.Models;
using EcommerceAdminAPI.Models;

namespace EcommerceAdmin.Data
{
    public class EcommerceDbContext : DbContext
    {
        public EcommerceDbContext(DbContextOptions<EcommerceDbContext> options)
            : base(options)
        {
        }

        public DbSet<AdminUser> AdminUsers { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<ProductVariant> ProductVariants { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Inventory> Inventories { get; set; }
        public DbSet<Warehouse> Warehouses { get; set; }
        public DbSet<ProductImage> ProductImages { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderStatusHistory> OrderStatusHistories { get; set; }
        public DbSet<OrderStateTransition> OrderStateTransitions { get; set; }

        
        public DbSet<Role> Roles { get; set; }
        public DbSet<Permission> Permissions { get; set; }
        public DbSet<RolePermission> RolePermissions { get; set; }
        public DbSet<AdminUserRole> AdminUserRoles { get; set; }

        public DbSet<OrderItem> OrderItems { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<AdminUser>()
                .HasKey(a => a.AdminId);

            modelBuilder.Entity<Product>()
                .HasKey(p => p.ProductId);

            modelBuilder.Entity<ProductVariant>()
                .HasKey(v => v.VariantId);

            modelBuilder.Entity<Inventory>().ToTable("Inventory");

            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<ProductVariant>()
                .HasOne<Product>()
                .WithMany()
                .HasForeignKey(pv => pv.ProductId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ProductVariant>()
             .HasOne(v => v.Product)
             .WithMany(p => p.Variants)
             .HasForeignKey(v => v.ProductId);

            modelBuilder.Entity<ProductImage>()
            .HasKey(p => p.ImageId);

            modelBuilder.Entity<ProductImage>()
                .HasOne(p => p.Product)
                .WithMany(p => p.Images)
                .HasForeignKey(p => p.ProductId);

            modelBuilder.Entity<Order>()
            .HasIndex(o => o.UserId);

            modelBuilder.Entity<Order>()
                .HasIndex(o => o.CreatedAt);

            modelBuilder.Entity<RolePermission>()
                .HasKey(rp => new { rp.RoleId, rp.PermissionId });

            modelBuilder.Entity<AdminUserRole>()
                .HasKey(ar => new { ar.AdminId, ar.RoleId });

          
                modelBuilder.Entity<OrderItem>().ToTable("order_items");
                modelBuilder.Entity<Inventory>().ToTable("inventory");
            
            base.OnModelCreating(modelBuilder);


        }
    }
}
