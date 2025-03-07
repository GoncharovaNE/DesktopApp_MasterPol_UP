using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Master_Pоl.Models;

public partial class _43pGoncharovaUpContext : DbContext
{
    public _43pGoncharovaUpContext()
    {
    }

    public _43pGoncharovaUpContext(DbContextOptions<_43pGoncharovaUpContext> options)
        : base(options)
    {
    }

    public virtual DbSet<HistoryChangesAmountMaterial> HistoryChangesAmountMaterials { get; set; }

    public virtual DbSet<HistoryChangesMinimumCostPartner> HistoryChangesMinimumCostPartners { get; set; }

    public virtual DbSet<Material> Materials { get; set; }

    public virtual DbSet<MaterialsProduct> MaterialsProducts { get; set; }

    public virtual DbSet<Partner> Partners { get; set; }

    public virtual DbSet<PartnersProduct> PartnersProducts { get; set; }

    public virtual DbSet<PlacesOfSale> PlacesOfSales { get; set; }

    public virtual DbSet<Product> Products { get; set; }

    public virtual DbSet<Staff> Staff { get; set; }

    public virtual DbSet<Supplier> Suppliers { get; set; }

    public virtual DbSet<SupplyHistoryMaterial> SupplyHistoryMaterials { get; set; }

    public virtual DbSet<TypesMaterial> TypesMaterials { get; set; }

    public virtual DbSet<TypesPartner> TypesPartners { get; set; }

    public virtual DbSet<TypesProduct> TypesProducts { get; set; }

    public virtual DbSet<TypesSupplier> TypesSuppliers { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseNpgsql("Host=edu.pg.ngknn.local;Port=5432;Database=43P_Goncharova_UP;Username=43P;Password=444444");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<HistoryChangesAmountMaterial>(entity =>
        {
            entity.HasKey(e => e.IdHistory).HasName("history_changes_amount_materials_pkey");

            entity.ToTable("history_changes_amount_materials");

            entity.Property(e => e.IdHistory).HasColumnName("id_history");
            entity.Property(e => e.CurrValue).HasColumnName("curr_value");
            entity.Property(e => e.DateChange).HasColumnName("date_change");
            entity.Property(e => e.PrevValue).HasColumnName("prev_value");
        });

        modelBuilder.Entity<HistoryChangesMinimumCostPartner>(entity =>
        {
            entity.HasKey(e => e.IdHistory).HasName("history_changes_minimum_cost_partner_pkey");

            entity.ToTable("history_changes_minimum_cost_partner");

            entity.Property(e => e.IdHistory).HasColumnName("id_history");
            entity.Property(e => e.CurrValue).HasColumnName("curr_value");
            entity.Property(e => e.DateChange).HasColumnName("date_change");
            entity.Property(e => e.PrevValue).HasColumnName("prev_value");
        });

        modelBuilder.Entity<Material>(entity =>
        {
            entity.HasKey(e => e.IdMaterial).HasName("materials_pkey");

            entity.ToTable("materials");

            entity.Property(e => e.IdMaterial)
                .ValueGeneratedOnAdd()
                .HasColumnName("id_material");
            entity.Property(e => e.Cost).HasColumnName("cost");
            entity.Property(e => e.Description)
                .HasColumnType("character varying")
                .HasColumnName("description");
            entity.Property(e => e.HistoryChangesAmountMaterial).HasColumnName("history_changes_amount_material");
            entity.Property(e => e.IdType).HasColumnName("id_type");
            entity.Property(e => e.MinimumAllowedQuantity).HasColumnName("minimum_allowed_quantity");
            entity.Property(e => e.Picture)
                .HasColumnType("character varying")
                .HasColumnName("picture");
            entity.Property(e => e.QuantityInStock).HasColumnName("quantity_in_stock");
            entity.Property(e => e.QuantityPerPackage).HasColumnName("quantity_per_package");
            entity.Property(e => e.Title)
                .HasColumnType("character varying")
                .HasColumnName("title");
            entity.Property(e => e.UnitOfMeasurement)
                .HasColumnType("character varying")
                .HasColumnName("unit_of_measurement");

            entity.HasOne(d => d.HistoryChangesAmountMaterialNavigation).WithMany(p => p.Materials)
                .HasForeignKey(d => d.HistoryChangesAmountMaterial)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("material_history_changes_fk");

            entity.HasOne(d => d.IdMaterialNavigation).WithOne(p => p.Material)
                .HasForeignKey<Material>(d => d.IdMaterial)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("material_type_material_fk");
        });

        modelBuilder.Entity<MaterialsProduct>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("materials_products_pkey");

            entity.ToTable("materials_products");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Material).HasColumnName("material");
            entity.Property(e => e.NumberOfMaterials).HasColumnName("number_of_materials");
            entity.Property(e => e.Product).HasColumnName("product");

            entity.HasOne(d => d.MaterialNavigation).WithMany(p => p.MaterialsProducts)
                .HasForeignKey(d => d.Material)
                .HasConstraintName("material_materials_products_fk");

            entity.HasOne(d => d.ProductNavigation).WithMany(p => p.MaterialsProducts)
                .HasForeignKey(d => d.Product)
                .HasConstraintName("product_materials_products_fk");
        });

        modelBuilder.Entity<Partner>(entity =>
        {
            entity.HasKey(e => e.IdPartner).HasName("partners_pkey");

            entity.ToTable("partners");

            entity.Property(e => e.IdPartner).HasColumnName("id_partner");
            entity.Property(e => e.Director)
                .HasColumnType("character varying")
                .HasColumnName("director");
            entity.Property(e => e.Email)
                .HasColumnType("character varying")
                .HasColumnName("email");
            entity.Property(e => e.Inn).HasColumnName("inn");
            entity.Property(e => e.Logo)
                .HasColumnType("character varying")
                .HasColumnName("logo");
            entity.Property(e => e.PartnerLegalAddress)
                .HasColumnType("character varying")
                .HasColumnName("partner_legal_address");
            entity.Property(e => e.Phone)
                .HasColumnType("character varying")
                .HasColumnName("phone");
            entity.Property(e => e.Rating).HasColumnName("rating");
            entity.Property(e => e.Title)
                .HasColumnType("character varying")
                .HasColumnName("title");
            entity.Property(e => e.TypePartner).HasColumnName("type_partner");

            entity.HasOne(d => d.TypePartnerNavigation).WithMany(p => p.Partners)
                .HasForeignKey(d => d.TypePartner)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("partner_type_partner_fk");
        });

        modelBuilder.Entity<PartnersProduct>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("partners_products_pkey");

            entity.ToTable("partners_products");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.DateOfSale).HasColumnName("date_of_sale");
            entity.Property(e => e.NumberOfProducts).HasColumnName("number_of_products");
            entity.Property(e => e.Partner).HasColumnName("partner");
            entity.Property(e => e.Product).HasColumnName("product");

            entity.HasOne(d => d.PartnerNavigation).WithMany(p => p.PartnersProducts)
                .HasForeignKey(d => d.Partner)
                .HasConstraintName("partner_partners_products_fk");

            entity.HasOne(d => d.ProductNavigation).WithMany(p => p.PartnersProducts)
                .HasForeignKey(d => d.Product)
                .HasConstraintName("product_partners_products_fk");
        });

        modelBuilder.Entity<PlacesOfSale>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("places_of_sale_pkey");

            entity.ToTable("places_of_sale");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Address)
                .HasColumnType("character varying")
                .HasColumnName("address");
            entity.Property(e => e.Partner).HasColumnName("partner");

            entity.HasOne(d => d.PartnerNavigation).WithMany(p => p.PlacesOfSales)
                .HasForeignKey(d => d.Partner)
                .HasConstraintName("partner_places_of_sale_fk");
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(e => e.IdProduct).HasName("products_pkey");

            entity.ToTable("products");

            entity.Property(e => e.IdProduct).HasColumnName("id_product");
            entity.Property(e => e.Article).HasColumnName("article");
            entity.Property(e => e.CostPrice).HasColumnName("cost_price");
            entity.Property(e => e.Description)
                .HasColumnType("character varying")
                .HasColumnName("description");
            entity.Property(e => e.HistoryChangesMinimumCostPartner).HasColumnName("history_changes_minimum_cost_partner");
            entity.Property(e => e.MinimumCostForPartner).HasColumnName("minimum_cost_for_partner");
            entity.Property(e => e.NumberPeopleProduction).HasColumnName("number_people_production");
            entity.Property(e => e.PackageSizeLengthWidthHeight)
                .HasColumnType("character varying")
                .HasColumnName("package_size_length_width_height");
            entity.Property(e => e.Picture)
                .HasColumnType("character varying")
                .HasColumnName("picture");
            entity.Property(e => e.ProductionTime).HasColumnName("production_time");
            entity.Property(e => e.QualityCertificateScannedDocument)
                .HasColumnType("character varying")
                .HasColumnName("quality_certificate_scanned_document");
            entity.Property(e => e.StandardNumber).HasColumnName("standard_number");
            entity.Property(e => e.Title)
                .HasColumnType("character varying")
                .HasColumnName("title");
            entity.Property(e => e.TypeProduct).HasColumnName("type_product");
            entity.Property(e => e.WeightWithPackaging).HasColumnName("weight_with_packaging");
            entity.Property(e => e.WeightWithoutPackaging).HasColumnName("weight_without_packaging");
            entity.Property(e => e.WorkshopNumber).HasColumnName("workshop_number");

            entity.HasOne(d => d.HistoryChangesMinimumCostPartnerNavigation).WithMany(p => p.Products)
                .HasForeignKey(d => d.HistoryChangesMinimumCostPartner)
                .HasConstraintName("product_history_changes_fk");

            entity.HasOne(d => d.TypeProductNavigation).WithMany(p => p.Products)
                .HasForeignKey(d => d.TypeProduct)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("product_type_product_fk");
        });

        modelBuilder.Entity<Staff>(entity =>
        {
            entity.HasKey(e => e.IdStaff).HasName("staff_pkey");

            entity.ToTable("staff");

            entity.Property(e => e.IdStaff).HasColumnName("id_staff");
            entity.Property(e => e.Bic).HasColumnName("bic");
            entity.Property(e => e.Birthday).HasColumnName("birthday");
            entity.Property(e => e.DateOfIssue).HasColumnName("date_of_issue");
            entity.Property(e => e.Fio)
                .HasColumnType("character varying")
                .HasColumnName("fio");
            entity.Property(e => e.HavingFamily).HasColumnName("having_family");
            entity.Property(e => e.HealthStatus)
                .HasColumnType("character varying")
                .HasColumnName("health_status");
            entity.Property(e => e.Inn).HasColumnName("inn");
            entity.Property(e => e.IssuedByWhom)
                .HasColumnType("character varying")
                .HasColumnName("issued_by_whom");
            entity.Property(e => e.KS).HasColumnName("k_s");
            entity.Property(e => e.Kpp).HasColumnName("kpp");
            entity.Property(e => e.NameBank)
                .HasColumnType("character varying")
                .HasColumnName("name_bank");
            entity.Property(e => e.PassportNumber).HasColumnName("passport_number");
            entity.Property(e => e.PassportSeries).HasColumnName("passport_series");
            entity.Property(e => e.PersonalAccount).HasColumnName("personal_account");
        });

        modelBuilder.Entity<Supplier>(entity =>
        {
            entity.HasKey(e => e.IdSupplier).HasName("suppliers_pkey");

            entity.ToTable("suppliers");

            entity.Property(e => e.IdSupplier).HasColumnName("id_supplier");
            entity.Property(e => e.Inn).HasColumnName("inn");
            entity.Property(e => e.Title)
                .HasColumnType("character varying")
                .HasColumnName("title");
            entity.Property(e => e.TypeSuppliers).HasColumnName("type_suppliers");

            entity.HasOne(d => d.TypeSuppliersNavigation).WithMany(p => p.Suppliers)
                .HasForeignKey(d => d.TypeSuppliers)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("suppliers_type_suppliers_fk");
        });

        modelBuilder.Entity<SupplyHistoryMaterial>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("supply_history_materials_pkey");

            entity.ToTable("supply_history_materials");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.DateOfSale).HasColumnName("date_of_sale");
            entity.Property(e => e.Material).HasColumnName("material");
            entity.Property(e => e.NumberOfMaterial).HasColumnName("number_of_material");
            entity.Property(e => e.Supplier).HasColumnName("supplier");

            entity.HasOne(d => d.MaterialNavigation).WithMany(p => p.SupplyHistoryMaterials)
                .HasForeignKey(d => d.Material)
                .HasConstraintName("material_supply_history_materials_fk");

            entity.HasOne(d => d.SupplierNavigation).WithMany(p => p.SupplyHistoryMaterials)
                .HasForeignKey(d => d.Supplier)
                .HasConstraintName("supplier_supply_history_materials_fk");
        });

        modelBuilder.Entity<TypesMaterial>(entity =>
        {
            entity.HasKey(e => e.IdType).HasName("types_material_pkey");

            entity.ToTable("types_material");

            entity.Property(e => e.IdType).HasColumnName("id_type");
            entity.Property(e => e.PercentDefectMaterial).HasColumnName("percent_defect_material");
            entity.Property(e => e.TypeName)
                .HasColumnType("character varying")
                .HasColumnName("type_name");
        });

        modelBuilder.Entity<TypesPartner>(entity =>
        {
            entity.HasKey(e => e.IdType).HasName("types_partner_pkey");

            entity.ToTable("types_partner");

            entity.Property(e => e.IdType).HasColumnName("id_type");
            entity.Property(e => e.TypeName)
                .HasColumnType("character varying")
                .HasColumnName("type_name");
        });

        modelBuilder.Entity<TypesProduct>(entity =>
        {
            entity.HasKey(e => e.IdType).HasName("types_product_pkey");

            entity.ToTable("types_product");

            entity.Property(e => e.IdType).HasColumnName("id_type");
            entity.Property(e => e.ProductTypeCoefficient).HasColumnName("product_type_coefficient");
            entity.Property(e => e.TypeName)
                .HasColumnType("character varying")
                .HasColumnName("type_name");
        });

        modelBuilder.Entity<TypesSupplier>(entity =>
        {
            entity.HasKey(e => e.IdType).HasName("types_suppliers_pkey");

            entity.ToTable("types_suppliers");

            entity.Property(e => e.IdType).HasColumnName("id_type");
            entity.Property(e => e.TypeName)
                .HasColumnType("character varying")
                .HasColumnName("type_name");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
