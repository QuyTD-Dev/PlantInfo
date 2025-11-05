using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PlantInfo.Models;

namespace PlantInfo.Data;

public partial class MyDbContext : IdentityDbContext<PinfoUser, IdentityRole<int>, int>
{
    public MyDbContext()
    {
    }

    public MyDbContext(DbContextOptions<MyDbContext> options)
        : base(options)
    {
    }

    // public virtual DbSet<AspNetRole> AspNetRoles { get; set; }

    // public virtual DbSet<AspNetRoleClaim> AspNetRoleClaims { get; set; }

    // public virtual DbSet<AspNetUserClaim> AspNetUserClaims { get; set; }

    // public virtual DbSet<AspNetUserLogin> AspNetUserLogins { get; set; }

    // public virtual DbSet<AspNetUserToken> AspNetUserTokens { get; set; }

    public virtual DbSet<AuditLog> AuditLogs { get; set; }

    public virtual DbSet<PinfoCareInstruction> PinfoCareInstructions { get; set; }

    public virtual DbSet<PinfoCategory> PinfoCategories { get; set; }

    public virtual DbSet<PinfoComment> PinfoComments { get; set; }

    public virtual DbSet<PinfoDisease> PinfoDiseases { get; set; }

    public virtual DbSet<PinfoFavorite> PinfoFavorites { get; set; }

    public virtual DbSet<PinfoGrowthType> PinfoGrowthTypes { get; set; }

    public virtual DbSet<PinfoPlant> PinfoPlants { get; set; }

    public virtual DbSet<PinfoPlantImage> PinfoPlantImages { get; set; }

    public virtual DbSet<PinfoReportConfig> PinfoReportConfigs { get; set; }

    public virtual DbSet<PinfoSearchHistory> PinfoSearchHistories { get; set; }

    public virtual DbSet<PinfoTag> PinfoTags { get; set; }

    public virtual DbSet<PinfoTaxonomy> PinfoTaxonomies { get; set; }

    public virtual DbSet<PinfoUser> PinfoUsers { get; set; }

    //     protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    // #warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
    //         => optionsBuilder.UseNpgsql("Host=localhost;Port=5432;Database=PlantInfo;Username=postgres;Password=123");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AuditLog>(entity =>
        {
            entity.HasKey(e => e.LogId).HasName("audit_log_pkey");

            entity.ToTable("audit_log", "plantinfo");

            entity.Property(e => e.LogId).HasColumnName("log_id");
            entity.Property(e => e.Action)
                .HasMaxLength(10)
                .HasColumnName("action");
            entity.Property(e => e.ChangedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("changed_at");
            entity.Property(e => e.ChangedBy).HasColumnName("changed_by");
            entity.Property(e => e.ChangedData)
                .HasColumnType("jsonb")
                .HasColumnName("changed_data");
            entity.Property(e => e.RecordId).HasColumnName("record_id");
            entity.Property(e => e.TableName)
                .HasMaxLength(100)
                .HasColumnName("table_name");

            entity.HasOne(d => d.ChangedByNavigation).WithMany(p => p.AuditLogs)
                .HasForeignKey(d => d.ChangedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("audit_log_changed_by_fkey");
        });

        modelBuilder.Entity<PinfoCareInstruction>(entity =>
        {
            entity.HasKey(e => e.InstructionId).HasName("pinfo_care_instructions_pkey");

            entity.ToTable("pinfo_care_instructions", "plantinfo");

            entity.Property(e => e.InstructionId).HasColumnName("instruction_id");
            entity.Property(e => e.Content).HasColumnName("content");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.PlantId).HasColumnName("plant_id");

            entity.HasOne(d => d.Plant).WithMany(p => p.PinfoCareInstructions)
                .HasForeignKey(d => d.PlantId)
                .HasConstraintName("pinfo_care_instructions_plant_id_fkey");
        });

        modelBuilder.Entity<PinfoCategory>(entity =>
        {
            entity.HasKey(e => e.CategoryId).HasName("pinfo_categories_pkey");

            entity.ToTable("pinfo_categories", "plantinfo");

            entity.Property(e => e.CategoryId).HasColumnName("category_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasColumnName("name");
            entity.Property(e => e.TooltipText)
                .HasMaxLength(255)
                .HasColumnName("tooltip_text");
        });

        modelBuilder.Entity<PinfoComment>(entity =>
        {
            entity.HasKey(e => e.CommentId).HasName("pinfo_comments_pkey");

            entity.ToTable("pinfo_comments", "plantinfo");

            entity.Property(e => e.CommentId).HasColumnName("comment_id");
            entity.Property(e => e.Content).HasColumnName("content");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                // .HasColumnType("timestamp without time zone")
                .HasColumnType("timestamptz")
                .HasColumnName("created_at");
            entity.Property(e => e.EnduserId).HasColumnName("enduser_id");
            entity.Property(e => e.PlantId).HasColumnName("plant_id");
            entity.Property(e => e.Rating).HasColumnName("rating");

            entity.HasOne(d => d.Enduser).WithMany(p => p.PinfoComments)
                .HasForeignKey(d => d.EnduserId)
                .HasConstraintName("pinfo_comments_enduser_id_fkey");

            entity.HasOne(d => d.Plant).WithMany(p => p.PinfoComments)
                .HasForeignKey(d => d.PlantId)
                .HasConstraintName("pinfo_comments_plant_id_fkey");
        });

        modelBuilder.Entity<PinfoDisease>(entity =>
        {
            entity.HasKey(e => e.DiseaseId).HasName("pinfo_diseases_pkey");

            entity.ToTable("pinfo_diseases", "plantinfo");

            entity.Property(e => e.DiseaseId).HasColumnName("disease_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
        });

        modelBuilder.Entity<PinfoFavorite>(entity =>
        {
            entity.HasKey(e => new { e.EnduserId, e.PlantId }).HasName("pinfo_favorites_pkey");

            entity.ToTable("pinfo_favorites", "plantinfo");

            entity.Property(e => e.EnduserId).HasColumnName("enduser_id");
            entity.Property(e => e.PlantId).HasColumnName("plant_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                // .HasColumnType("timestamp without time zone")
                .HasColumnType("timestamptz")
                .HasColumnName("created_at");

            entity.HasOne(d => d.Enduser).WithMany(p => p.PinfoFavorites)
                .HasForeignKey(d => d.EnduserId)
                .HasConstraintName("pinfo_favorites_enduser_id_fkey");

            entity.HasOne(d => d.Plant).WithMany(p => p.PinfoFavorites)
                .HasForeignKey(d => d.PlantId)
                .HasConstraintName("pinfo_favorites_plant_id_fkey");
        });

        modelBuilder.Entity<PinfoGrowthType>(entity =>
        {
            entity.HasKey(e => e.GrowthTypeId).HasName("pinfo_growth_types_pkey");

            entity.ToTable("pinfo_growth_types", "plantinfo");

            entity.Property(e => e.GrowthTypeId).HasColumnName("growth_type_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasColumnName("name");
        });

        modelBuilder.Entity<PinfoPlant>(entity =>
        {
            entity.HasKey(e => e.PlantId).HasName("pinfo_plants_pkey");

            entity.ToTable("pinfo_plants", "plantinfo");

            entity.HasIndex(e => e.CommonName, "idx_plants_common_name");

            entity.HasIndex(e => e.ScientificName, "idx_plants_scientific_name");

            entity.Property(e => e.PlantId).HasColumnName("plant_id");
            entity.Property(e => e.CommonName)
                .HasMaxLength(100)
                .HasColumnName("common_name");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.CreatedBy).HasColumnName("created_by");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.GrowthTypeId).HasColumnName("growth_type_id");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("is_active");
            entity.Property(e => e.Origin)
                .HasMaxLength(100)
                .HasColumnName("origin");
            entity.Property(e => e.ScientificName)
                .HasMaxLength(100)
                .HasColumnName("scientific_name");
            entity.Property(e => e.TaxonomyId).HasColumnName("taxonomy_id");
            entity.Property(e => e.TooltipText)
                .HasMaxLength(255)
                .HasColumnName("tooltip_text");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("updated_at");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.PinfoPlants)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("pinfo_plants_created_by_fkey");

            entity.HasOne(d => d.GrowthType).WithMany(p => p.PinfoPlants)
                .HasForeignKey(d => d.GrowthTypeId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("pinfo_plants_growth_type_id_fkey");

            entity.HasOne(d => d.Taxonomy).WithMany(p => p.PinfoPlants)
                .HasForeignKey(d => d.TaxonomyId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("pinfo_plants_taxonomy_id_fkey");

            entity.HasMany(d => d.Categories).WithMany(p => p.Plants)
                .UsingEntity<Dictionary<string, object>>(
                    "PinfoPlantCategory",
                    r => r.HasOne<PinfoCategory>().WithMany()
                        .HasForeignKey("CategoryId")
                        .HasConstraintName("pinfo_plant_category_category_id_fkey"),
                    l => l.HasOne<PinfoPlant>().WithMany()
                        .HasForeignKey("PlantId")
                        .HasConstraintName("pinfo_plant_category_plant_id_fkey"),
                    j =>
                    {
                        j.HasKey("PlantId", "CategoryId").HasName("pinfo_plant_category_pkey");
                        j.ToTable("pinfo_plant_category", "plantinfo");
                        j.IndexerProperty<int>("PlantId").HasColumnName("plant_id");
                        j.IndexerProperty<int>("CategoryId").HasColumnName("category_id");
                    });

            entity.HasMany(d => d.Diseases).WithMany(p => p.Plants)
                .UsingEntity<Dictionary<string, object>>(
                    "PinfoPlantDisease",
                    r => r.HasOne<PinfoDisease>().WithMany()
                        .HasForeignKey("DiseaseId")
                        .HasConstraintName("pinfo_plant_diseases_disease_id_fkey"),
                    l => l.HasOne<PinfoPlant>().WithMany()
                        .HasForeignKey("PlantId")
                        .HasConstraintName("pinfo_plant_diseases_plant_id_fkey"),
                    j =>
                    {
                        j.HasKey("PlantId", "DiseaseId").HasName("pinfo_plant_diseases_pkey");
                        j.ToTable("pinfo_plant_diseases", "plantinfo");
                        j.IndexerProperty<int>("PlantId").HasColumnName("plant_id");
                        j.IndexerProperty<int>("DiseaseId").HasColumnName("disease_id");
                    });

            entity.HasMany(d => d.Tags).WithMany(p => p.Plants)
                .UsingEntity<Dictionary<string, object>>(
                    "PinfoPlantTag",
                    r => r.HasOne<PinfoTag>().WithMany()
                        .HasForeignKey("TagId")
                        .HasConstraintName("pinfo_plant_tags_tag_id_fkey"),
                    l => l.HasOne<PinfoPlant>().WithMany()
                        .HasForeignKey("PlantId")
                        .HasConstraintName("pinfo_plant_tags_plant_id_fkey"),
                    j =>
                    {
                        j.HasKey("PlantId", "TagId").HasName("pinfo_plant_tags_pkey");
                        j.ToTable("pinfo_plant_tags", "plantinfo");
                        j.IndexerProperty<int>("PlantId").HasColumnName("plant_id");
                        j.IndexerProperty<int>("TagId").HasColumnName("tag_id");
                    });
        });

        modelBuilder.Entity<PinfoPlantImage>(entity =>
        {
            entity.HasKey(e => e.ImageId).HasName("pinfo_plant_images_pkey");

            entity.ToTable("pinfo_plant_images", "plantinfo");

            entity.Property(e => e.ImageId).HasColumnName("image_id");
            entity.Property(e => e.FileName)
                .HasMaxLength(100)
                .HasColumnName("file_name");
            entity.Property(e => e.FilePath)
                .HasMaxLength(255)
                .HasColumnName("file_path");
            entity.Property(e => e.FileSize).HasColumnName("file_size");
            entity.Property(e => e.FileType)
                .HasMaxLength(50)
                .HasColumnName("file_type");
            entity.Property(e => e.PlantId).HasColumnName("plant_id");
            entity.Property(e => e.UploadedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("uploaded_at");

            entity.HasOne(d => d.Plant).WithMany(p => p.PinfoPlantImages)
                .HasForeignKey(d => d.PlantId)
                .HasConstraintName("pinfo_plant_images_plant_id_fkey");
        });

        modelBuilder.Entity<PinfoReportConfig>(entity =>
        {
            entity.HasKey(e => e.ReportId).HasName("pinfo_report_configs_pkey");

            entity.ToTable("pinfo_report_configs", "plantinfo");

            entity.Property(e => e.ReportId).HasColumnName("report_id");
            entity.Property(e => e.ConfigJson).HasColumnName("config_json");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.CreatedBy).HasColumnName("created_by");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.PinfoReportConfigs)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("pinfo_report_configs_created_by_fkey");
        });

        modelBuilder.Entity<PinfoSearchHistory>(entity =>
        {
            entity.HasKey(e => e.SearchId).HasName("pinfo_search_history_pkey");

            entity.ToTable("pinfo_search_history", "plantinfo");

            entity.Property(e => e.SearchId).HasColumnName("search_id");
            entity.Property(e => e.EnduserId).HasColumnName("enduser_id");
            entity.Property(e => e.Keyword)
                .HasMaxLength(255)
                .HasColumnName("keyword");
            entity.Property(e => e.SearchedAt)
                .HasDefaultValueSql("now()")
                // .HasColumnType("timestamp without time zone")
                .HasColumnType("timestamptz")
                .HasColumnName("searched_at");

            entity.HasOne(d => d.Enduser).WithMany(p => p.PinfoSearchHistories)
                .HasForeignKey(d => d.EnduserId)
                .HasConstraintName("pinfo_search_history_enduser_id_fkey");
        });

        modelBuilder.Entity<PinfoTag>(entity =>
        {
            entity.HasKey(e => e.TagId).HasName("pinfo_tags_pkey");

            entity.ToTable("pinfo_tags", "plantinfo");

            entity.Property(e => e.TagId).HasColumnName("tag_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasColumnName("name");
        });

        modelBuilder.Entity<PinfoTaxonomy>(entity =>
        {
            entity.HasKey(e => e.TaxonomyId).HasName("pinfo_taxonomy_pkey");

            entity.ToTable("pinfo_taxonomy", "plantinfo");

            entity.Property(e => e.TaxonomyId).HasColumnName("taxonomy_id");
            entity.Property(e => e.Class)
                .HasMaxLength(100)
                .HasColumnName("class");
            entity.Property(e => e.Family)
                .HasMaxLength(100)
                .HasColumnName("family");
            entity.Property(e => e.Genus)
                .HasMaxLength(100)
                .HasColumnName("genus");
            entity.Property(e => e.Kingdom)
                .HasMaxLength(100)
                .HasColumnName("kingdom");
            entity.Property(e => e.Order)
                .HasMaxLength(100)
                .HasColumnName("order");
            entity.Property(e => e.Phylum)
                .HasMaxLength(100)
                .HasColumnName("phylum");
            entity.Property(e => e.Species)
                .HasMaxLength(100)
                .HasColumnName("species");
        });

        // modelBuilder.Entity<PinfoUser>(entity =>
        // {
        //     entity.HasKey(e => e.UserId).HasName("pinfo_users_pkey");

        //     entity.ToTable("pinfo_users", "plantinfo");

        //     entity.HasIndex(e => e.Email, "pinfo_users_email_key").IsUnique();

        //     entity.HasIndex(e => e.Username, "pinfo_users_username_key").IsUnique();

        //     entity.Property(e => e.UserId).HasColumnName("user_id");
        //     entity.Property(e => e.AccessFailedCount).HasDefaultValue(0);
        //     entity.Property(e => e.CreatedAt)
        //         .HasDefaultValueSql("now()")
        //         .HasColumnName("created_at");
        //     entity.Property(e => e.Email)
        //         .HasMaxLength(100)
        //         .HasColumnName("email");
        //     entity.Property(e => e.EmailConfirmed).HasDefaultValue(false);
        //     entity.Property(e => e.LockoutEnabled).HasDefaultValue(false);
        //     entity.Property(e => e.NormalizedEmail).HasMaxLength(256);
        //     entity.Property(e => e.NormalizedUserName).HasMaxLength(256);
        //     entity.Property(e => e.Password)
        //         .HasMaxLength(255)
        //         .HasColumnName("password");
        //     entity.Property(e => e.PhoneNumber).HasMaxLength(50);
        //     entity.Property(e => e.PhoneNumberConfirmed).HasDefaultValue(false);
        //     entity.Property(e => e.Role)
        //         .HasMaxLength(20)
        //         .HasDefaultValueSql("'enduser'::character varying")
        //         .HasColumnName("role");
        //     entity.Property(e => e.TwoFactorEnabled).HasDefaultValue(false);
        //     entity.Property(e => e.Username)
        //         .HasMaxLength(50)
        //         .HasColumnName("username");

        //     entity.HasMany(d => d.Roles).WithMany(p => p.Users)
        //         .UsingEntity<Dictionary<string, object>>(
        //             "AspNetUserRole",
        //             r => r.HasOne<AspNetRole>().WithMany().HasForeignKey("RoleId"),
        //             l => l.HasOne<PinfoUser>().WithMany().HasForeignKey("UserId"),
        //             j =>
        //             {
        //                 j.HasKey("UserId", "RoleId").HasName("AspNetUserRoles_pkey");
        //                 j.ToTable("AspNetUserRoles");
        //                 j.HasIndex(new[] { "RoleId" }, "IX_AspNetUserRoles_RoleId");
        //             });
        // });

        // Map PinfoUser sang bảng pinfo_users
        modelBuilder.Entity<PinfoUser>(b =>
            {
                b.ToTable("pinfo_users", "plantinfo");
                b.Property(u => u.Id).HasColumnName("user_id");
                b.Property(u => u.UserName).HasColumnName("username");
                b.Property(u => u.NormalizedUserName).HasColumnName("NormalizedUserName");
                b.Property(u => u.Email).HasColumnName("email");
                b.Property(u => u.NormalizedEmail).HasColumnName("NormalizedEmail");
                b.Property(u => u.EmailConfirmed).HasColumnName("EmailConfirmed");
                b.Property(u => u.PasswordHash).HasColumnName("password");
                b.Property(u => u.SecurityStamp).HasColumnName("SecurityStamp");
                b.Property(u => u.ConcurrencyStamp).HasColumnName("ConcurrencyStamp");
                b.Property(u => u.PhoneNumber).HasColumnName("PhoneNumber");
                b.Property(u => u.PhoneNumberConfirmed).HasColumnName("PhoneNumberConfirmed");
                b.Property(u => u.TwoFactorEnabled).HasColumnName("TwoFactorEnabled");
                b.Property(u => u.LockoutEnd).HasColumnName("LockoutEnd");
                b.Property(u => u.LockoutEnabled).HasColumnName("LockoutEnabled");
                b.Property(u => u.AccessFailedCount).HasColumnName("AccessFailedCount");
                b.Property(u => u.Role).HasColumnName("role");
                b.Property(u => u.CreatedAt).HasColumnName("created_at");
            });

        // Map các bảng Identity mặc định sang bảng bạn đã tạo
        modelBuilder.Entity<IdentityRole<int>>(b => { b.ToTable("AspNetRoles"); });
        modelBuilder.Entity<IdentityUserRole<int>>(b => { b.ToTable("AspNetUserRoles"); });
        modelBuilder.Entity<IdentityUserClaim<int>>(b => { b.ToTable("AspNetUserClaims"); });
        modelBuilder.Entity<IdentityUserLogin<int>>(b => { b.ToTable("AspNetUserLogins"); });
        modelBuilder.Entity<IdentityUserToken<int>>(b => { b.ToTable("AspNetUserTokens"); });
        modelBuilder.Entity<IdentityRoleClaim<int>>(b => { b.ToTable("AspNetRoleClaims"); });

        modelBuilder.Entity<IdentityUserLogin<int>>(b =>
        {
            b.ToTable("AspNetUserLogins");
            b.HasKey(l => new { l.LoginProvider, l.ProviderKey });
        });

        modelBuilder.Entity<IdentityUserRole<int>>(b =>
        {
            b.ToTable("AspNetUserRoles");
            b.HasKey(r => new { r.UserId, r.RoleId });
        });

        modelBuilder.Entity<IdentityUserToken<int>>(b =>
        {
            b.ToTable("AspNetUserTokens");
            b.HasKey(t => new { t.UserId, t.LoginProvider, t.Name });
        });


        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
