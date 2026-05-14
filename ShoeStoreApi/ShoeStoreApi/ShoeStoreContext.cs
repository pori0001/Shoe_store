using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace ShoeStoreApi;

public partial class ShoeStoreContext : DbContext
{
    public ShoeStoreContext()
    {
    }

    public ShoeStoreContext(DbContextOptions<ShoeStoreContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Category> Categories { get; set; }

    public virtual DbSet<Manufacturer> Manufacturers { get; set; }

    public virtual DbSet<NameProduct> NameProducts { get; set; }

    public virtual DbSet<Order> Orders { get; set; }

    public virtual DbSet<OrderCount> OrderCounts { get; set; }

    public virtual DbSet<PickUpPoint> PickUpPoints { get; set; }

    public virtual DbSet<Product> Products { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<Supplier> Suppliers { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseNpgsql("Host=localhost;Port=5432;Database=shoe_store;Username=postgres;Password=root");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(e => e.IdCategory).HasName("category_pkey");

            entity.ToTable("category");

            entity.Property(e => e.IdCategory).HasColumnName("id_category");
            entity.Property(e => e.NameCategory)
                .HasMaxLength(50)
                .HasColumnName("name_category");
        });

        modelBuilder.Entity<Manufacturer>(entity =>
        {
            entity.HasKey(e => e.IdManufacturer).HasName("manufacturers_pkey");

            entity.ToTable("manufacturers");

            entity.Property(e => e.IdManufacturer).HasColumnName("id_manufacturer");
            entity.Property(e => e.NameManufacturer)
                .HasMaxLength(255)
                .HasColumnName("name_manufacturer");
        });

        modelBuilder.Entity<NameProduct>(entity =>
        {
            entity.HasKey(e => e.IdNameProduct).HasName("name_product_pkey");

            entity.ToTable("name_product");

            entity.Property(e => e.IdNameProduct).HasColumnName("id_name_product");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasColumnName("name");
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(e => e.IdOrder).HasName("orders_pkey");

            entity.ToTable("orders");

            entity.Property(e => e.IdOrder).HasColumnName("id_order");
            entity.Property(e => e.CodeReceipt)
                .HasMaxLength(20)
                .HasColumnName("code_receipt");
            entity.Property(e => e.DateDelivery).HasColumnName("date_delivery");
            entity.Property(e => e.IdPickUpPointFk).HasColumnName("id_pick_up_point_fk");
            entity.Property(e => e.IdUserFk).HasColumnName("id_user_fk");
            entity.Property(e => e.OrderDate).HasColumnName("order_date");
            entity.Property(e => e.StatusOrder)
                .HasMaxLength(50)
                .HasColumnName("status_order");

            entity.HasOne(d => d.IdPickUpPointFkNavigation).WithMany(p => p.Orders)
                .HasForeignKey(d => d.IdPickUpPointFk)
                .HasConstraintName("orders_id_pick_up_point_fk_fkey");

            entity.HasOne(d => d.IdUserFkNavigation).WithMany(p => p.Orders)
                .HasForeignKey(d => d.IdUserFk)
                .HasConstraintName("orders_id_user_fk_fkey");
        });

        modelBuilder.Entity<OrderCount>(entity =>
        {
            entity.HasKey(e => e.IdOrderCount).HasName("order_count_pkey");

            entity.ToTable("order_count");

            entity.Property(e => e.IdOrderCount).HasColumnName("id_order_count");
            entity.Property(e => e.Count)
                .HasDefaultValue(1)
                .HasColumnName("count");
            entity.Property(e => e.IdOrderFk).HasColumnName("id_order_fk");
            entity.Property(e => e.IdProductFk).HasColumnName("id_product_fk");

            entity.HasOne(d => d.IdOrderFkNavigation).WithMany(p => p.OrderCounts)
                .HasForeignKey(d => d.IdOrderFk)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("order_count_id_order_fk_fkey");

            entity.HasOne(d => d.IdProductFkNavigation).WithMany(p => p.OrderCounts)
                .HasForeignKey(d => d.IdProductFk)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("order_count_id_product_fk_fkey");
        });

        modelBuilder.Entity<PickUpPoint>(entity =>
        {
            entity.HasKey(e => e.IdPickUpPoints).HasName("pick_up_points_pkey");

            entity.ToTable("pick_up_points");

            entity.Property(e => e.IdPickUpPoints).HasColumnName("id_pick_up_points");
            entity.Property(e => e.City)
                .HasMaxLength(255)
                .HasColumnName("city");
            entity.Property(e => e.Index)
                .HasMaxLength(6)
                .HasColumnName("index");
            entity.Property(e => e.NumberHouse)
                .HasMaxLength(255)
                .HasColumnName("number_house");
            entity.Property(e => e.Street)
                .HasMaxLength(255)
                .HasColumnName("street");
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(e => e.IdProduct).HasName("products_pkey");

            entity.ToTable("products");

            entity.HasIndex(e => e.Article, "article_uq").IsUnique();

            entity.Property(e => e.IdProduct).HasColumnName("id_product");
            entity.Property(e => e.Article)
                .HasMaxLength(6)
                .HasColumnName("article");
            entity.Property(e => e.Count).HasColumnName("count");
            entity.Property(e => e.Description)
                .HasMaxLength(255)
                .HasColumnName("description");
            entity.Property(e => e.Discount)
                .HasDefaultValue(0)
                .HasColumnName("discount");
            entity.Property(e => e.IdCategoryFk).HasColumnName("id_category_fk");
            entity.Property(e => e.IdManufacturerFk).HasColumnName("id_manufacturer_fk");
            entity.Property(e => e.IdNameProductFk).HasColumnName("id_name_product_fk");
            entity.Property(e => e.IdSuppliersFk).HasColumnName("id_suppliers_fk");
            entity.Property(e => e.Photo)
                .HasMaxLength(255)
                .HasColumnName("photo");
            entity.Property(e => e.Price)
                .HasPrecision(10, 2)
                .HasColumnName("price");

            entity.HasOne(d => d.IdCategoryFkNavigation).WithMany(p => p.Products)
                .HasForeignKey(d => d.IdCategoryFk)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("products_id_category_fk_fkey");

            entity.HasOne(d => d.IdManufacturerFkNavigation).WithMany(p => p.Products)
                .HasForeignKey(d => d.IdManufacturerFk)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("products_id_manufacturer_fk_fkey");

            entity.HasOne(d => d.IdNameProductFkNavigation).WithMany(p => p.Products)
                .HasForeignKey(d => d.IdNameProductFk)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("products_id_name_product_fk_fkey");

            entity.HasOne(d => d.IdSuppliersFkNavigation).WithMany(p => p.Products)
                .HasForeignKey(d => d.IdSuppliersFk)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("products_id_suppliers_fk_fkey");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.IdRole).HasName("role_pkey");

            entity.ToTable("role");

            entity.Property(e => e.IdRole).HasColumnName("id_role");
            entity.Property(e => e.NameRole)
                .HasMaxLength(50)
                .HasColumnName("name_role");
        });

        modelBuilder.Entity<Supplier>(entity =>
        {
            entity.HasKey(e => e.IdSupplier).HasName("suppliers_pkey");

            entity.ToTable("suppliers");

            entity.Property(e => e.IdSupplier).HasColumnName("id_supplier");
            entity.Property(e => e.NameSupplier)
                .HasMaxLength(255)
                .HasColumnName("name_supplier");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.IdUser).HasName("users_pkey");

            entity.ToTable("users");

            entity.Property(e => e.IdUser).HasColumnName("id_user");
            entity.Property(e => e.FirstName)
                .HasMaxLength(255)
                .HasColumnName("first_name");
            entity.Property(e => e.IdRoleFk).HasColumnName("id_role_fk");
            entity.Property(e => e.Login)
                .HasMaxLength(255)
                .HasColumnName("login");
            entity.Property(e => e.Password)
                .HasMaxLength(6)
                .HasColumnName("password");
            entity.Property(e => e.SecondName)
                .HasMaxLength(255)
                .HasColumnName("second_name");
            entity.Property(e => e.Surname)
                .HasMaxLength(255)
                .HasColumnName("surname");

            entity.HasOne(d => d.IdRoleFkNavigation).WithMany(p => p.Users)
                .HasForeignKey(d => d.IdRoleFk)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("users_id_role_fk_fkey");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
