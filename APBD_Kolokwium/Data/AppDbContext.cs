namespace APBD_Kolokwium.Data;
using APBD_Kolokwium.Models;
using Microsoft.EntityFrameworkCore;
public class AppDbContext : DbContext
{
    public DbSet<User> Users { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderItem> OrderItems { get; set; }
    public DbSet<Payment> Payments { get; set; }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(et =>
        {
            et.ToTable("Users");
            et.HasKey(e => e.UserId);
            et.Property(e => e.UserName)
                .IsRequired()
                .HasMaxLength(100);
            
            et.Property(e => e.Email)
                .IsRequired()
                .HasMaxLength(100);
            
            et.Property(e => e.PasswordHash)
                .IsRequired()
                .HasMaxLength(100);
            et.Property(e => e.CreatedAt).HasColumnType("date");
        });

        modelBuilder.Entity<Product>(et =>
        {
            et.ToTable("Products");
            et.HasKey(e => e.ProductId);
            et.Property(e => e.Name)
                .IsRequired()
                .HasMaxLength(100);
            et.Property(e => e.Description)
                .IsRequired()
                .HasMaxLength(100);

            et.Property(e => e.Price)
                .IsRequired()
                .HasColumnType("decimal(10, 2)");
        });

        modelBuilder.Entity<Order>(et =>
        {
            et.ToTable("Orders");
            et.HasKey(e => e.OrderID);
            et.Property(e => e.OrderDate).HasColumnType("date");
            et.Property(e => e.Status)
                .IsRequired()
                .HasMaxLength(100);

            et.Property(e => e.TotalAmount)
                .IsRequired()
                .HasColumnType("decimal(10, 2)");
            et.Property(e => e.UserId)
                .HasColumnName("Users_UserId");
        });

        modelBuilder.Entity<OrderItem>(et =>
        {
            et.ToTable("Order_Items");
            et.HasKey(e => new { e.OrderId, e.ProductId });
            et.Property(e => e.Price)
                .IsRequired()
                .HasColumnType("decimal(10, 2)");
        });

        modelBuilder.Entity<Payment>(et =>
        {
            et.ToTable("Payments");
            et.HasKey(e => e.PaymentId);
            et.Property(e => e.PaymentMethod)
                .IsRequired()
                .HasMaxLength(100);
            et.Property(e => e.PaymentStatus)
                .IsRequired()
                .HasMaxLength(100);

            et.Property(e => e.Amount)
                .IsRequired()
                .HasColumnType("decimal(10, 2)");
            et.Property(e => e.OrderId)
                .HasColumnName("Orders_OrderId");
        });



        modelBuilder.Entity<Order>()
            .HasOne(o => o.User)
            .WithMany(u => u.Orders)
            .HasForeignKey(o => o.UserId);
        modelBuilder.Entity<OrderItem>()
            .HasOne(oi => oi.Order)
            .WithMany(o => o.OrderItems)
            .HasForeignKey(oi => oi.OrderId);
        
        modelBuilder.Entity<OrderItem>()
            .HasOne(oi => oi.Product)
            .WithMany(p => p.OrderItems)
            .HasForeignKey(oi => oi.ProductId);

        modelBuilder.Entity<Payment>()
            .HasOne(p => p.Order)
            .WithMany(o => o.Payments)
            .HasForeignKey(p => p.OrderId);
    }


}