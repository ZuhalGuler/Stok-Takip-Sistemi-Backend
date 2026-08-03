using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Pomelo.EntityFrameworkCore.MySql.Scaffolding.Internal;
using StokTakibi.API.Models;

namespace StokTakibi.API.Data;

public partial class ApplicationDbContext : DbContext
{
    public ApplicationDbContext()
    {
    }

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<audit_log> audit_logs { get; set; }

    public virtual DbSet<brand> brands { get; set; }

    public virtual DbSet<category> categories { get; set; }

    public virtual DbSet<company> companies { get; set; }

    public virtual DbSet<customer> customers { get; set; }

    public virtual DbSet<holding> holdings { get; set; }

    public virtual DbSet<notification> notifications { get; set; }

    public virtual DbSet<permission> permissions { get; set; }

    public virtual DbSet<product> products { get; set; }

    public virtual DbSet<product_stock> product_stocks { get; set; }

    public virtual DbSet<purchase_order> purchase_orders { get; set; }

    public virtual DbSet<purchase_order_item> purchase_order_items { get; set; }

    public virtual DbSet<role> roles { get; set; }

    public virtual DbSet<role_permission> role_permissions { get; set; }

    public virtual DbSet<sales_order> sales_orders { get; set; }

    public virtual DbSet<sales_order_item> sales_order_items { get; set; }

    public virtual DbSet<stock_movement> stock_movements { get; set; }

    public virtual DbSet<supplier> suppliers { get; set; }

    public virtual DbSet<task> tasks { get; set; }

    public virtual DbSet<task_assignment> task_assignments { get; set; }

    public virtual DbSet<user> users { get; set; }

    public virtual DbSet<warehouse> warehouses { get; set; }

  

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .UseCollation("utf8mb4_unicode_ci")
            .HasCharSet("utf8mb4");

        modelBuilder.Entity<audit_log>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.HasIndex(e => e.action_type, "idx_audit_action");

            entity.HasIndex(e => e.company_id, "idx_audit_company");

            entity.HasIndex(e => e.created_at, "idx_audit_date");

            entity.HasIndex(e => e.table_name, "idx_audit_table");

            entity.HasIndex(e => e.user_id, "idx_audit_user");

            entity.Property(e => e.action_type).HasColumnType("enum('LOGIN','LOGOUT','INSERT','UPDATE','DELETE','EXPORT','IMPORT','APPROVE','REJECT')");
            entity.Property(e => e.created_at)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.ip_address).HasMaxLength(45);
            entity.Property(e => e.new_data).HasColumnType("json");
            entity.Property(e => e.old_data).HasColumnType("json");
            entity.Property(e => e.table_name).HasMaxLength(100);
            entity.Property(e => e.user_agent).HasColumnType("text");

            entity.HasOne(d => d.company).WithMany(p => p.audit_logs)
                .HasForeignKey(d => d.company_id)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_audit_company");

            entity.HasOne(d => d.user).WithMany(p => p.audit_logs)
                .HasForeignKey(d => d.user_id)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_audit_user");
        });

        modelBuilder.Entity<brand>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.HasIndex(e => e.brand_code, "brand_code").IsUnique();

            entity.HasIndex(e => e.company_id, "idx_brand_company");

            entity.HasIndex(e => e.brand_name, "idx_brand_name");

            entity.Property(e => e.brand_code).HasMaxLength(30);
            entity.Property(e => e.brand_name).HasMaxLength(150);
            entity.Property(e => e.created_at)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.description).HasColumnType("text");
            entity.Property(e => e.email).HasMaxLength(150);
            entity.Property(e => e.is_active).HasDefaultValueSql("'1'");
            entity.Property(e => e.logo_url).HasMaxLength(255);
            entity.Property(e => e.phone).HasMaxLength(20);
            entity.Property(e => e.updated_at)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.website).HasMaxLength(255);

            entity.HasOne(d => d.company).WithMany(p => p.brands)
                .HasForeignKey(d => d.company_id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_brand_company");
        });

        modelBuilder.Entity<category>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.HasIndex(e => e.category_code, "category_code").IsUnique();

            entity.HasIndex(e => e.company_id, "idx_category_company");

            entity.HasIndex(e => e.category_name, "idx_category_name");

            entity.HasIndex(e => e.parent_category_id, "idx_category_parent");

            entity.Property(e => e.category_code).HasMaxLength(30);
            entity.Property(e => e.category_name).HasMaxLength(150);
            entity.Property(e => e.created_at)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.description).HasColumnType("text");
            entity.Property(e => e.image_url).HasMaxLength(255);
            entity.Property(e => e.is_active).HasDefaultValueSql("'1'");
            entity.Property(e => e.sort_order).HasDefaultValueSql("'0'");
            entity.Property(e => e.updated_at)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");

            entity.HasOne(d => d.company).WithMany(p => p.categories)
                .HasForeignKey(d => d.company_id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_category_company");

            entity.HasOne(d => d.parent_category).WithMany(p => p.Inverseparent_category)
                .HasForeignKey(d => d.parent_category_id)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_category_parent");
        });

        modelBuilder.Entity<company>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.HasIndex(e => e.company_code, "company_code").IsUnique();

            entity.HasIndex(e => e.holding_id, "idx_company_holding");

            entity.HasIndex(e => e.company_name, "idx_company_name");

            entity.Property(e => e.address).HasColumnType("text");
            entity.Property(e => e.city).HasMaxLength(100);
            entity.Property(e => e.company_code).HasMaxLength(30);
            entity.Property(e => e.company_name).HasMaxLength(150);
            entity.Property(e => e.company_type)
                .HasDefaultValueSql("'Merkez'")
                .HasColumnType("enum('Merkez','Şube','Üretim','Lojistik','Mağaza')");
            entity.Property(e => e.created_at)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.description).HasColumnType("text");
            entity.Property(e => e.district).HasMaxLength(100);
            entity.Property(e => e.email).HasMaxLength(150);
            entity.Property(e => e.employee_count).HasDefaultValueSql("'0'");
            entity.Property(e => e.is_active).HasDefaultValueSql("'1'");
            entity.Property(e => e.logo).HasMaxLength(255);
            entity.Property(e => e.mersis_no).HasMaxLength(30);
            entity.Property(e => e.phone).HasMaxLength(20);
            entity.Property(e => e.tax_number).HasMaxLength(30);
            entity.Property(e => e.tax_office).HasMaxLength(100);
            entity.Property(e => e.trade_registry_no).HasMaxLength(30);
            entity.Property(e => e.updated_at)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.website).HasMaxLength(150);

            entity.HasOne(d => d.holding).WithMany(p => p.companies)
                .HasForeignKey(d => d.holding_id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_company_holding");
        });

        modelBuilder.Entity<customer>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.HasIndex(e => e.company_id, "company_id");

            entity.HasIndex(e => e.customer_code, "customer_code").IsUnique();

            entity.Property(e => e.address).HasColumnType("text");
            entity.Property(e => e.city).HasMaxLength(100);
            entity.Property(e => e.contact_person).HasMaxLength(100);
            entity.Property(e => e.created_at)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.customer_code).HasMaxLength(30);
            entity.Property(e => e.customer_name).HasMaxLength(150);
            entity.Property(e => e.district).HasMaxLength(100);
            entity.Property(e => e.email).HasMaxLength(150);
            entity.Property(e => e.is_active).HasDefaultValueSql("'1'");
            entity.Property(e => e.phone).HasMaxLength(20);
            entity.Property(e => e.tax_number).HasMaxLength(30);
            entity.Property(e => e.updated_at)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");

            entity.HasOne(d => d.company).WithMany(p => p.customers)
                .HasForeignKey(d => d.company_id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("customers_ibfk_1");
        });

        modelBuilder.Entity<holding>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.HasIndex(e => e.holding_code, "holding_code").IsUnique();

            entity.HasIndex(e => e.holding_name, "idx_holding_name");

            entity.Property(e => e.address).HasColumnType("text");
            entity.Property(e => e.city).HasMaxLength(100);
            entity.Property(e => e.created_at)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.description).HasColumnType("text");
            entity.Property(e => e.district).HasMaxLength(100);
            entity.Property(e => e.email).HasMaxLength(150);
            entity.Property(e => e.holding_code).HasMaxLength(30);
            entity.Property(e => e.holding_name).HasMaxLength(150);
            entity.Property(e => e.is_active).HasDefaultValueSql("'1'");
            entity.Property(e => e.logo).HasMaxLength(255);
            entity.Property(e => e.phone).HasMaxLength(20);
            entity.Property(e => e.tax_number).HasMaxLength(30);
            entity.Property(e => e.tax_office).HasMaxLength(100);
            entity.Property(e => e.updated_at)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
        });

        modelBuilder.Entity<notification>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.HasIndex(e => e.company_id, "idx_notification_company");

            entity.HasIndex(e => e.created_at, "idx_notification_created");

            entity.HasIndex(e => e.is_read, "idx_notification_read");

            entity.HasIndex(e => e.user_id, "idx_notification_user");

            entity.Property(e => e.created_at)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.is_read).HasDefaultValueSql("'0'");
            entity.Property(e => e.message).HasColumnType("text");
            entity.Property(e => e.notification_type)
                .HasDefaultValueSql("'Bilgi'")
                .HasColumnType("enum('Bilgi','Başarılı','Uyarı','Hata','Görev','Stok','Sistem')");
            entity.Property(e => e.read_at).HasColumnType("datetime");
            entity.Property(e => e.related_table).HasMaxLength(100);
            entity.Property(e => e.title).HasMaxLength(200);

            entity.HasOne(d => d.company).WithMany(p => p.notifications)
                .HasForeignKey(d => d.company_id)
                .HasConstraintName("fk_notification_company");

            entity.HasOne(d => d.user).WithMany(p => p.notifications)
                .HasForeignKey(d => d.user_id)
                .HasConstraintName("fk_notification_user");
        });

        modelBuilder.Entity<permission>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.HasIndex(e => e.permission_code, "idx_permission_code").IsUnique();

            entity.HasIndex(e => e.module_name, "idx_permission_module");

            entity.Property(e => e.created_at)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.description).HasColumnType("text");
            entity.Property(e => e.is_active).HasDefaultValueSql("'1'");
            entity.Property(e => e.module_name).HasMaxLength(100);
            entity.Property(e => e.permission_code).HasMaxLength(100);
            entity.Property(e => e.permission_name).HasMaxLength(150);
            entity.Property(e => e.updated_at)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
        });

        modelBuilder.Entity<product>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.HasIndex(e => e.barcode, "barcode").IsUnique();

            entity.HasIndex(e => e.brand_id, "idx_product_brand");

            entity.HasIndex(e => e.category_id, "idx_product_category");

            entity.HasIndex(e => e.company_id, "idx_product_company");

            entity.HasIndex(e => e.product_name, "idx_product_name");

            entity.HasIndex(e => e.product_code, "product_code").IsUnique();

            entity.Property(e => e.barcode).HasMaxLength(100);
            entity.Property(e => e.created_at)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.description).HasColumnType("text");
            entity.Property(e => e.image_url).HasMaxLength(255);
            entity.Property(e => e.is_active).HasDefaultValueSql("'1'");
            entity.Property(e => e.maximum_stock).HasDefaultValueSql("'0'");
            entity.Property(e => e.minimum_stock).HasDefaultValueSql("'0'");
            entity.Property(e => e.product_code).HasMaxLength(50);
            entity.Property(e => e.product_name).HasMaxLength(200);
            entity.Property(e => e.purchase_price)
                .HasPrecision(18, 2)
                .HasDefaultValueSql("'0.00'");
            entity.Property(e => e.qr_code).HasMaxLength(100);
            entity.Property(e => e.sale_price)
                .HasPrecision(18, 2)
                .HasDefaultValueSql("'0.00'");
            entity.Property(e => e.short_description).HasMaxLength(500);
            entity.Property(e => e.unit)
                .HasDefaultValueSql("'Adet'")
                .HasColumnType("enum('Adet','Kg','Gram','Litre','Metre','Koli','Paket','Kutu')");
            entity.Property(e => e.updated_at)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.vat_rate)
                .HasPrecision(5, 2)
                .HasDefaultValueSql("'20.00'");

            entity.HasOne(d => d.brand).WithMany(p => p.products)
                .HasForeignKey(d => d.brand_id)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_product_brand");

            entity.HasOne(d => d.category).WithMany(p => p.products)
                .HasForeignKey(d => d.category_id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_product_category");

            entity.HasOne(d => d.company).WithMany(p => p.products)
                .HasForeignKey(d => d.company_id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_product_company");
        });

        modelBuilder.Entity<product_stock>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.HasIndex(e => e.lot_number, "idx_stock_lot");

            entity.HasIndex(e => e.product_id, "idx_stock_product");

            entity.HasIndex(e => e.serial_number, "idx_stock_serial");

            entity.HasIndex(e => e.warehouse_id, "idx_stock_warehouse");

            entity.Property(e => e.aisle).HasMaxLength(30);
            entity.Property(e => e.bin).HasMaxLength(30);
            entity.Property(e => e.created_at)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.critical_stock_level).HasDefaultValueSql("'5'");
            entity.Property(e => e.is_active).HasDefaultValueSql("'1'");
            entity.Property(e => e.last_stock_count).HasColumnType("datetime");
            entity.Property(e => e.location_code).HasMaxLength(30);
            entity.Property(e => e.lot_number).HasMaxLength(100);
            entity.Property(e => e.serial_number).HasMaxLength(100);
            entity.Property(e => e.shelf).HasMaxLength(30);
            entity.Property(e => e.updated_at)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");

            entity.HasOne(d => d.product).WithMany(p => p.product_stocks)
                .HasForeignKey(d => d.product_id)
                .HasConstraintName("fk_stock_product");

            entity.HasOne(d => d.warehouse).WithMany(p => p.product_stocks)
                .HasForeignKey(d => d.warehouse_id)
                .HasConstraintName("fk_stock_warehouse");
        });

        modelBuilder.Entity<purchase_order>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.HasIndex(e => e.company_id, "company_id");

            entity.HasIndex(e => e.created_by, "created_by");

            entity.HasIndex(e => e.order_no, "order_no").IsUnique();

            entity.HasIndex(e => e.supplier_id, "supplier_id");

            entity.Property(e => e.created_at)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.order_no).HasMaxLength(30);
            entity.Property(e => e.status)
                .HasDefaultValueSql("'Bekliyor'")
                .HasColumnType("enum('Bekliyor','Onaylandı','Teslim Edildi','İptal')");
            entity.Property(e => e.total_amount)
                .HasPrecision(18, 2)
                .HasDefaultValueSql("'0.00'");

            entity.HasOne(d => d.company).WithMany(p => p.purchase_orders)
                .HasForeignKey(d => d.company_id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("purchase_orders_ibfk_1");

            entity.HasOne(d => d.created_byNavigation).WithMany(p => p.purchase_orders)
                .HasForeignKey(d => d.created_by)
                .HasConstraintName("purchase_orders_ibfk_3");

            entity.HasOne(d => d.supplier).WithMany(p => p.purchase_orders)
                .HasForeignKey(d => d.supplier_id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("purchase_orders_ibfk_2");
        });

        modelBuilder.Entity<purchase_order_item>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.HasIndex(e => e.product_id, "product_id");

            entity.HasIndex(e => e.purchase_order_id, "purchase_order_id");

            entity.Property(e => e.total_price).HasPrecision(18, 2);
            entity.Property(e => e.unit_price).HasPrecision(18, 2);

            entity.HasOne(d => d.product).WithMany(p => p.purchase_order_items)
                .HasForeignKey(d => d.product_id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("purchase_order_items_ibfk_2");

            entity.HasOne(d => d.purchase_order).WithMany(p => p.purchase_order_items)
                .HasForeignKey(d => d.purchase_order_id)
                .HasConstraintName("purchase_order_items_ibfk_1");
        });

        modelBuilder.Entity<role>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.HasIndex(e => e.role_code, "idx_role_code").IsUnique();

            entity.HasIndex(e => e.role_name, "idx_role_name");

            entity.Property(e => e.created_at)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.description).HasColumnType("text");
            entity.Property(e => e.is_active).HasDefaultValueSql("'1'");
            entity.Property(e => e.is_system_role).HasDefaultValueSql("'0'");
            entity.Property(e => e.role_code).HasMaxLength(30);
            entity.Property(e => e.role_name).HasMaxLength(100);
            entity.Property(e => e.updated_at)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
        });

        modelBuilder.Entity<role_permission>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.HasIndex(e => e.permission_id, "idx_role_permission_permission");

            entity.HasIndex(e => e.role_id, "idx_role_permission_role");

            entity.HasIndex(e => new { e.role_id, e.permission_id }, "uq_role_permission").IsUnique();

            entity.Property(e => e.created_at)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");

            entity.HasOne(d => d.permission).WithMany(p => p.role_permissions)
                .HasForeignKey(d => d.permission_id)
                .HasConstraintName("fk_role_permission_permission");

            entity.HasOne(d => d.role).WithMany(p => p.role_permissions)
                .HasForeignKey(d => d.role_id)
                .HasConstraintName("fk_role_permission_role");
        });

        modelBuilder.Entity<sales_order>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.HasIndex(e => e.company_id, "company_id");

            entity.HasIndex(e => e.created_by, "created_by");

            entity.HasIndex(e => e.customer_id, "customer_id");

            entity.HasIndex(e => e.order_no, "order_no").IsUnique();

            entity.Property(e => e.created_at)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.order_no).HasMaxLength(30);
            entity.Property(e => e.status)
                .HasDefaultValueSql("'Hazırlanıyor'")
                .HasColumnType("enum('Hazırlanıyor','Sevk Edildi','Teslim Edildi','İptal')");
            entity.Property(e => e.total_amount).HasPrecision(18, 2);

            entity.HasOne(d => d.company).WithMany(p => p.sales_orders)
                .HasForeignKey(d => d.company_id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("sales_orders_ibfk_1");

            entity.HasOne(d => d.created_byNavigation).WithMany(p => p.sales_orders)
                .HasForeignKey(d => d.created_by)
                .HasConstraintName("sales_orders_ibfk_3");

            entity.HasOne(d => d.customer).WithMany(p => p.sales_orders)
                .HasForeignKey(d => d.customer_id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("sales_orders_ibfk_2");
        });

        modelBuilder.Entity<sales_order_item>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.HasIndex(e => e.product_id, "product_id");

            entity.HasIndex(e => e.sales_order_id, "sales_order_id");

            entity.Property(e => e.total_price).HasPrecision(18, 2);
            entity.Property(e => e.unit_price).HasPrecision(18, 2);

            entity.HasOne(d => d.product).WithMany(p => p.sales_order_items)
                .HasForeignKey(d => d.product_id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("sales_order_items_ibfk_2");

            entity.HasOne(d => d.sales_order).WithMany(p => p.sales_order_items)
                .HasForeignKey(d => d.sales_order_id)
                .HasConstraintName("sales_order_items_ibfk_1");
        });

        modelBuilder.Entity<stock_movement>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.HasIndex(e => e.source_warehouse_id, "fk_movement_source");

            entity.HasIndex(e => e.target_warehouse_id, "fk_movement_target");

            entity.HasIndex(e => e.movement_date, "idx_movement_date");

            entity.HasIndex(e => e.product_id, "idx_movement_product");

            entity.HasIndex(e => e.movement_type, "idx_movement_type");

            entity.HasIndex(e => e.user_id, "idx_movement_user");

            entity.HasIndex(e => e.movement_no, "movement_no").IsUnique();

            entity.Property(e => e.approval_status)
                .HasDefaultValueSql("'Onaylandı'")
                .HasColumnType("enum('Bekliyor','Onaylandı','Reddedildi')");
            entity.Property(e => e.created_at)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.description).HasColumnType("text");
            entity.Property(e => e.invoice_no).HasMaxLength(100);
            entity.Property(e => e.is_active).HasDefaultValueSql("'1'");
            entity.Property(e => e.movement_date)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.movement_no).HasMaxLength(50);
            entity.Property(e => e.movement_type).HasColumnType("enum('Giriş','Çıkış','Transfer','İade','Sayım','Fire','Düzeltme')");
            entity.Property(e => e.reference_no).HasMaxLength(100);
            entity.Property(e => e.total_price)
                .HasPrecision(18, 2)
                .HasDefaultValueSql("'0.00'");
            entity.Property(e => e.unit_price)
                .HasPrecision(18, 2)
                .HasDefaultValueSql("'0.00'");
            entity.Property(e => e.updated_at)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");

            entity.HasOne(d => d.product).WithMany(p => p.stock_movements)
                .HasForeignKey(d => d.product_id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_movement_product");

            entity.HasOne(d => d.source_warehouse).WithMany(p => p.stock_movementsource_warehouses)
                .HasForeignKey(d => d.source_warehouse_id)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_movement_source");

            entity.HasOne(d => d.target_warehouse).WithMany(p => p.stock_movementtarget_warehouses)
                .HasForeignKey(d => d.target_warehouse_id)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_movement_target");

            entity.HasOne(d => d.user).WithMany(p => p.stock_movements)
                .HasForeignKey(d => d.user_id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_movement_user");
        });

        modelBuilder.Entity<supplier>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.HasIndex(e => e.supplier_code, "idx_supplier_code").IsUnique();

            entity.HasIndex(e => e.company_id, "idx_supplier_company");

            entity.HasIndex(e => e.supplier_name, "idx_supplier_name");

            entity.Property(e => e.address).HasColumnType("text");
            entity.Property(e => e.bank_name).HasMaxLength(100);
            entity.Property(e => e.city).HasMaxLength(100);
            entity.Property(e => e.contact_person).HasMaxLength(150);
            entity.Property(e => e.created_at)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.description).HasColumnType("text");
            entity.Property(e => e.district).HasMaxLength(100);
            entity.Property(e => e.email).HasMaxLength(150);
            entity.Property(e => e.iban).HasMaxLength(50);
            entity.Property(e => e.is_active).HasDefaultValueSql("'1'");
            entity.Property(e => e.phone).HasMaxLength(20);
            entity.Property(e => e.supplier_code).HasMaxLength(30);
            entity.Property(e => e.supplier_name).HasMaxLength(150);
            entity.Property(e => e.tax_number).HasMaxLength(30);
            entity.Property(e => e.tax_office).HasMaxLength(100);
            entity.Property(e => e.updated_at)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.website).HasMaxLength(150);

            entity.HasOne(d => d.company).WithMany(p => p.suppliers)
                .HasForeignKey(d => d.company_id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_supplier_company");
        });

        modelBuilder.Entity<task>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.HasIndex(e => e.created_by, "fk_task_creator");

            entity.HasIndex(e => e.company_id, "idx_task_company");

            entity.HasIndex(e => e.priority, "idx_task_priority");

            entity.HasIndex(e => e.status, "idx_task_status");

            entity.HasIndex(e => e.task_code, "task_code").IsUnique();

            entity.Property(e => e.completed_date).HasColumnType("datetime");
            entity.Property(e => e.created_at)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.description).HasColumnType("text");
            entity.Property(e => e.due_date).HasColumnType("datetime");
            entity.Property(e => e.is_active).HasDefaultValueSql("'1'");
            entity.Property(e => e.priority)
                .HasDefaultValueSql("'Normal'")
                .HasColumnType("enum('Düşük','Normal','Yüksek','Kritik')");
            entity.Property(e => e.start_date).HasColumnType("datetime");
            entity.Property(e => e.status)
                .HasDefaultValueSql("'Bekliyor'")
                .HasColumnType("enum('Bekliyor','Devam Ediyor','Tamamlandı','İptal Edildi')");
            entity.Property(e => e.task_code).HasMaxLength(30);
            entity.Property(e => e.title).HasMaxLength(200);
            entity.Property(e => e.updated_at)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");

            entity.HasOne(d => d.company).WithMany(p => p.tasks)
                .HasForeignKey(d => d.company_id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_task_company");

            entity.HasOne(d => d.created_byNavigation).WithMany(p => p.tasks)
                .HasForeignKey(d => d.created_by)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_task_creator");
        });

        modelBuilder.Entity<task_assignment>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.HasIndex(e => e.assigned_by, "fk_assignment_creator");

            entity.HasIndex(e => e.task_id, "idx_assignment_task");

            entity.HasIndex(e => e.assigned_to, "idx_assignment_user");

            entity.Property(e => e.assigned_date)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.completed_date).HasColumnType("datetime");
            entity.Property(e => e.is_completed).HasDefaultValueSql("'0'");
            entity.Property(e => e.is_read).HasDefaultValueSql("'0'");
            entity.Property(e => e.note).HasColumnType("text");

            entity.HasOne(d => d.assigned_byNavigation).WithMany(p => p.task_assignmentassigned_byNavigations)
                .HasForeignKey(d => d.assigned_by)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_assignment_creator");

            entity.HasOne(d => d.assigned_toNavigation).WithMany(p => p.task_assignmentassigned_toNavigations)
                .HasForeignKey(d => d.assigned_to)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_assignment_user");

            entity.HasOne(d => d.task).WithMany(p => p.task_assignments)
                .HasForeignKey(d => d.task_id)
                .HasConstraintName("fk_assignment_task");
        });

        modelBuilder.Entity<user>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.HasIndex(e => e.email, "email").IsUnique();

            entity.HasIndex(e => e.company_id, "idx_user_company");

            entity.HasIndex(e => e.role_id, "idx_user_role");

            entity.HasIndex(e => e.username, "idx_user_username").IsUnique();

            entity.Property(e => e.created_at)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.email).HasMaxLength(150);
            entity.Property(e => e.failed_login_count).HasDefaultValueSql("'0'");
            entity.Property(e => e.first_name).HasMaxLength(100);
            entity.Property(e => e.gender)
                .HasDefaultValueSql("'Belirtmek İstemiyor'")
                .HasColumnType("enum('Erkek','Kadın','Belirtmek İstemiyor')");
            entity.Property(e => e.is_active).HasDefaultValueSql("'1'");
            entity.Property(e => e.is_email_verified).HasDefaultValueSql("'0'");
            entity.Property(e => e.is_phone_verified).HasDefaultValueSql("'0'");
            entity.Property(e => e.last_login).HasColumnType("datetime");
            entity.Property(e => e.last_name).HasMaxLength(100);
            entity.Property(e => e.password_hash).HasMaxLength(255);
            entity.Property(e => e.phone).HasMaxLength(20);
            entity.Property(e => e.profile_photo).HasMaxLength(255);
            entity.Property(e => e.updated_at)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.username).HasMaxLength(100);

            entity.HasOne(d => d.company).WithMany(p => p.users)
                .HasForeignKey(d => d.company_id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_user_company");

            entity.HasOne(d => d.role).WithMany(p => p.users)
                .HasForeignKey(d => d.role_id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_user_role");
        });

        modelBuilder.Entity<warehouse>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.HasIndex(e => e.warehouse_code, "idx_warehouse_code").IsUnique();

            entity.HasIndex(e => e.company_id, "idx_warehouse_company");

            entity.HasIndex(e => e.manager_id, "idx_warehouse_manager");

            entity.HasIndex(e => e.warehouse_name, "idx_warehouse_name");

            entity.Property(e => e.address).HasColumnType("text");
            entity.Property(e => e.capacity).HasDefaultValueSql("'0'");
            entity.Property(e => e.city).HasMaxLength(100);
            entity.Property(e => e.created_at)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.description).HasColumnType("text");
            entity.Property(e => e.district).HasMaxLength(100);
            entity.Property(e => e.email).HasMaxLength(150);
            entity.Property(e => e.is_active).HasDefaultValueSql("'1'");
            entity.Property(e => e.phone).HasMaxLength(20);
            entity.Property(e => e.updated_at)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.warehouse_code).HasMaxLength(30);
            entity.Property(e => e.warehouse_name).HasMaxLength(150);
            entity.Property(e => e.warehouse_type)
                .HasDefaultValueSql("'Merkez Depo'")
                .HasColumnType("enum('Merkez Depo','Bölge Deposu','Şube Deposu','Soğuk Hava Deposu','Üretim Deposu')");

            entity.HasOne(d => d.company).WithMany(p => p.warehouses)
                .HasForeignKey(d => d.company_id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_warehouse_company");

            entity.HasOne(d => d.manager).WithMany(p => p.warehouses)
                .HasForeignKey(d => d.manager_id)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_warehouse_manager");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
