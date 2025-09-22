using Microsoft.EntityFrameworkCore;

namespace MilesCarRental.Infrastructure.Persistence;

public partial class DBContext : DbContext
{
    public DBContext()
    {
    }

    public DBContext(DbContextOptions<DBContext> options)
        : base(options)
    {
    }

    public virtual DbSet<ApiEndpoint> ApiEndpoints { get; set; }

    public virtual DbSet<ApiRequestLog> ApiRequestLogs { get; set; }

    public virtual DbSet<ApiEndpointHeader> ApiEndpointHeaders { get; set; }

    public virtual DbSet<AuthProvider> AuthProviders { get; set; }

    public virtual DbSet<Barrio> Barrios { get; set; }

    public virtual DbSet<Branch> Branches { get; set; }

    public virtual DbSet<Ciudad> Ciudads { get; set; }

    public virtual DbSet<EmailVerificationToken> EmailVerificationTokens { get; set; }

    public virtual DbSet<EntitySearchCache> EntitySearchCaches { get; set; }

    public virtual DbSet<FleetStock> FleetStocks { get; set; }

    public virtual DbSet<GeocodingCache> GeocodingCaches { get; set; }

    public virtual DbSet<JobRun> JobRuns { get; set; }

    public virtual DbSet<Localidad> Localidads { get; set; }

    public virtual DbSet<Log> Logs { get; set; }

    public virtual DbSet<Market> Markets { get; set; }

    public virtual DbSet<Pai> Pais { get; set; }

    public virtual DbSet<PasswordResetToken> PasswordResetTokens { get; set; }

    public virtual DbSet<Point> Points { get; set; }

    public virtual DbSet<PointType> PointTypes { get; set; }

    public virtual DbSet<PricingRule> PricingRules { get; set; }

    public virtual DbSet<Quote> Quotes { get; set; }

    public virtual DbSet<Reservation> Reservations { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<SpatialCache> SpatialCaches { get; set; }

    public virtual DbSet<Token> Tokens { get; set; }

    public virtual DbSet<TokensExpirado> TokensExpirados { get; set; }

    public virtual DbSet<UserExternalLogin> UserExternalLogins { get; set; }

    public virtual DbSet<Usuario> Usuarios { get; set; }

    public virtual DbSet<Vehicle> Vehicles { get; set; }

    public virtual DbSet<VehicleCategory> VehicleCategories { get; set; }

    public virtual DbSet<VehicleMake> VehicleMakes { get; set; }

    public virtual DbSet<VehicleModel> VehicleModels { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            // Esta configuración se usará solo si no se ha configurado externamente
            optionsBuilder.UseSqlServer(options => options.UseNetTopologySuite());
        }
        base.OnConfiguring(optionsBuilder);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Configuración para tipos espaciales NetTopologySuite con SQL Server
        
        modelBuilder.Entity<Localidad>(entity =>
        {
            entity.Property(e => e.Geom)
                .HasColumnType("geography")
                .HasColumnName("Geom");
        });

        modelBuilder.Entity<Barrio>(entity =>
        {
            entity.Property(e => e.Geom)
                .HasColumnType("geography")
                .HasColumnName("Geom");
        });

        modelBuilder.Entity<Ciudad>(entity =>
        {
            entity.Property(e => e.Centro)
                .HasColumnType("geography")
                .HasColumnName("Centro");
        });

        modelBuilder.Entity<Point>(entity =>
        {
            entity.Property(e => e.Location)
                .HasColumnType("geography")
                .HasColumnName("Location");
        });

        modelBuilder.Entity<SpatialCache>(entity =>
        {
            entity.Property(e => e.Geometry)
                .HasColumnType("geography")
                .HasColumnName("Geometry");
        });

        modelBuilder.Entity<Branch>(entity =>
        {
            entity.Property(e => e.Location)
                .HasColumnType("geography")
                .HasColumnName("Location");

            entity.HasOne(d => d.Localidad)
                .WithMany()
                .HasForeignKey(d => d.LocalidadId)
                .HasConstraintName("FK_Branch_Localidad");
        });
        modelBuilder.Entity<ApiEndpoint>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__ApiEndpo__3214EC076FDAB0F9");

            entity.ToTable("ApiEndpoint", "cache");

            entity.HasIndex(e => e.Name, "UQ__ApiEndpo__737584F64CC21BAB").IsUnique();

            entity.Property(e => e.BaseUrl).HasMaxLength(500);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.IsEnabled).HasDefaultValue(true);
            entity.Property(e => e.MaxRetries).HasDefaultValue((byte)3);
            entity.Property(e => e.Name).HasMaxLength(100);
            entity.Property(e => e.RateLimitMs).HasDefaultValue(1500);
            entity.Property(e => e.TimeoutSeconds).HasDefaultValue(30);
        });

        modelBuilder.Entity<ApiRequestLog>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__ApiReque__3214EC07075CA036");

            entity.ToTable("ApiRequestLog", "cache");

            entity.Property(e => e.ErrorMessage).HasMaxLength(500);
            entity.Property(e => e.RequestUrl).HasMaxLength(1000);
            entity.Property(e => e.RequestedAt).HasDefaultValueSql("(sysutcdatetime())");

            entity.HasOne(d => d.Endpoint).WithMany(p => p.ApiRequestLogs)
                .HasForeignKey(d => d.EndpointId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ApiRequestLog_Endpoint");
        });

        modelBuilder.Entity<ApiEndpointHeader>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.ToTable("ApiEndpointHeader", "cache");
            entity.Property(e => e.Name).HasMaxLength(100);
            entity.Property(e => e.Value).HasMaxLength(1000);
            entity.Property(e => e.IsSensitive).HasDefaultValue(false);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");

            entity.HasOne(d => d.Endpoint).WithMany(p => p.ApiEndpointHeaders)
                .HasForeignKey(d => d.EndpointId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_ApiEndpointHeader_Endpoint");
        });

        modelBuilder.Entity<AuthProvider>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__AuthProv__3214EC079F2957C2");

            entity.ToTable("AuthProvider", "auth");

            entity.HasIndex(e => e.Name, "UQ__AuthProv__737584F6F79C8E6B").IsUnique();

            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.Name).HasMaxLength(50);
            entity.Property(e => e.Type).HasMaxLength(30);
        });

        modelBuilder.Entity<Barrio>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Barrio__3214EC0737843000");

            entity.ToTable("Barrio", "geo");

            entity.HasIndex(e => e.Codigo, "IX_Barrio_Codigo");

            entity.HasIndex(e => e.LocalidadId, "IX_Barrio_Localidad");

            entity.HasIndex(e => e.Nombre, "IX_Barrio_Nombre");

            entity.HasIndex(e => e.Geom, "SIX_Barrio_Geom");

            entity.Property(e => e.Activo).HasDefaultValue(true);
            entity.Property(e => e.Codigo).HasMaxLength(50);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.Nombre).HasMaxLength(150);

            entity.HasOne(d => d.CacheEntity).WithMany(p => p.Barrios)
                .HasForeignKey(d => d.CacheEntityId)
                .HasConstraintName("FK_Barrio_Cache");

            entity.HasOne(d => d.Localidad).WithMany(p => p.Barrios)
                .HasForeignKey(d => d.LocalidadId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Barrio_Localidad");
        });

        modelBuilder.Entity<Branch>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Branch__3214EC07EAE8953B");

            entity.ToTable("Branch", "rental");

            entity.HasIndex(e => e.CiudadId, "IX_Branch_Ciudad");

            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.Nombre).HasMaxLength(150);

            entity.HasOne(d => d.Ciudad).WithMany(p => p.Branches)
                .HasForeignKey(d => d.CiudadId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Branch_Ciudad");
        });

        modelBuilder.Entity<Ciudad>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Ciudad__3214EC0794DD9066");

            entity.ToTable("Ciudad", "geo");

            entity.Property(e => e.Codigo).HasMaxLength(50);
            entity.Property(e => e.Nombre).HasMaxLength(150);

            entity.HasOne(d => d.Pais).WithMany(p => p.Ciudads)
                .HasForeignKey(d => d.PaisId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Ciudad_Pais");
        });

        modelBuilder.Entity<EmailVerificationToken>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__EmailVer__3214EC071A33450C");

            entity.ToTable("EmailVerificationToken", "auth");

            entity.HasIndex(e => e.Token, "UQ__EmailVer__1EB4F81729172CCE").IsUnique();

            entity.Property(e => e.Id).HasDefaultValueSql("(newid())");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.Token).HasMaxLength(200);

            entity.HasOne(d => d.Usuario).WithMany(p => p.EmailVerificationTokens)
                .HasForeignKey(d => d.UsuarioId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmailVer_User");
        });

        modelBuilder.Entity<EntitySearchCache>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__EntitySe__3214EC079D8CAD12");

            entity.ToTable("EntitySearchCache", "cache");

            entity.HasIndex(e => e.EntityType, "IX_EntitySearchCache_EntityType");

            entity.HasIndex(e => e.LastUsed, "IX_EntitySearchCache_LastUsed");

            entity.HasIndex(e => e.QueryHash, "UQ__EntitySe__3547DAFBAFEE8437").IsUnique();

            entity.Property(e => e.CachedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.EntityType).HasMaxLength(50);
            entity.Property(e => e.ExpiresAt).HasDefaultValueSql("(dateadd(day,(7),sysutcdatetime()))");
            entity.Property(e => e.HitCount).HasDefaultValue(1);
            entity.Property(e => e.LastUsed).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.QueryHash)
                .HasMaxLength(8000)
                .HasComputedColumnSql("(hashbytes('SHA2_256',concat([EntityType],'|',lower([SearchQuery]))))", true);
            entity.Property(e => e.SearchQuery).HasMaxLength(200);
        });

        modelBuilder.Entity<FleetStock>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__FleetSto__3214EC070A81C11B");

            entity.ToTable("FleetStock", "rental");

            entity.HasIndex(e => new { e.BranchId, e.CategoryId }, "UQ__FleetSto__00F8BC64EB1F8985").IsUnique();

            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("(sysutcdatetime())");

            entity.HasOne(d => d.Branch).WithMany(p => p.FleetStocks)
                .HasForeignKey(d => d.BranchId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_FleetStock_Branch");

            entity.HasOne(d => d.Category).WithMany(p => p.FleetStocks)
                .HasForeignKey(d => d.CategoryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_FleetStock_Category");
        });

        modelBuilder.Entity<GeocodingCache>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Geocodin__3214EC07528CC2C2");

            entity.ToTable("GeocodingCache", "cache");

            entity.HasIndex(e => e.LastUsed, "IX_GeocodingCache_LastUsed");

            entity.HasIndex(e => e.Query, "IX_GeocodingCache_Query");

            entity.HasIndex(e => e.QueryHash, "UQ__Geocodin__3547DAFB65C113A7").IsUnique();

            entity.Property(e => e.BoundingBox).HasMaxLength(200);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.DisplayName).HasMaxLength(400);
            entity.Property(e => e.HitCount).HasDefaultValue(1);
            entity.Property(e => e.LastUsed).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.Provider)
                .HasMaxLength(50)
                .HasDefaultValue("nominatim");
            entity.Property(e => e.Query).HasMaxLength(400);
            entity.Property(e => e.QueryHash)
                .HasMaxLength(8000)
                .HasComputedColumnSql("(hashbytes('SHA2_256',concat([Query],'|',[Provider])))", true);
        });

        modelBuilder.Entity<JobRun>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__JobRun__3214EC073DB3D2F6");

            entity.ToTable("JobRun", "ops");

            entity.HasIndex(e => e.JobName, "IX_JobRun_JobName");

            entity.HasIndex(e => e.StartedAt, "IX_JobRun_StartedAt");

            entity.Property(e => e.JobName).HasMaxLength(100);
            entity.Property(e => e.JobType).HasMaxLength(50);
            entity.Property(e => e.StartedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.Status).HasMaxLength(30);
        });

        modelBuilder.Entity<Localidad>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Localida__3214EC07339EAD82");

            entity.ToTable("Localidad", "geo");

            entity.HasIndex(e => e.CiudadId, "IX_Localidad_Ciudad");

            entity.HasIndex(e => e.Codigo, "IX_Localidad_Codigo");

            entity.HasIndex(e => e.Nombre, "IX_Localidad_Nombre");

            entity.HasIndex(e => e.Geom, "SIX_Localidad_Geom");

            entity.Property(e => e.Activo).HasDefaultValue(true);
            entity.Property(e => e.AreaHa).HasComputedColumnSql("(case when [Geom] IS NOT NULL then [Geom].[STArea]()/(10000.0)  end)", true);
            entity.Property(e => e.Codigo).HasMaxLength(50);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.Nombre).HasMaxLength(150);

            entity.HasOne(d => d.CacheEntity).WithMany(p => p.Localidads)
                .HasForeignKey(d => d.CacheEntityId)
                .HasConstraintName("FK_Localidad_Cache");

            entity.HasOne(d => d.Ciudad).WithMany(p => p.Localidads)
                .HasForeignKey(d => d.CiudadId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Localidad_Ciudad");
        });

        modelBuilder.Entity<Log>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Logs__3214EC074E3A57CE");

            entity.ToTable("Logs", "auth");

            entity.Property(e => e.Accion).HasMaxLength(200);
            entity.Property(e => e.Fecha).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.Ip).HasMaxLength(45);
            entity.Property(e => e.Nivel).HasMaxLength(30);

            entity.HasOne(d => d.Usuario).WithMany(p => p.Logs)
                .HasForeignKey(d => d.UsuarioId)
                .HasConstraintName("FK_Logs_Usuarios");
        });

        modelBuilder.Entity<Market>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Market__3214EC075EB3967F");

            entity.ToTable("Market", "rental");

            entity.HasIndex(e => e.Code, "UQ__Market__A25C5AA7F12F8353").IsUnique();

            entity.Property(e => e.Code).HasMaxLength(50);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.Name).HasMaxLength(150);

            entity.HasOne(d => d.Ciudad).WithMany(p => p.Markets)
                .HasForeignKey(d => d.CiudadId)
                .HasConstraintName("FK_Market_Ciudad");

            entity.HasOne(d => d.Localidad).WithMany(p => p.Markets)
                .HasForeignKey(d => d.LocalidadId)
                .HasConstraintName("FK_Market_Localidad");
        });

        modelBuilder.Entity<Pai>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Pais__3214EC07E1353865");

            entity.ToTable("Pais", "geo");

            entity.HasIndex(e => e.CodigoIso2, "UQ__Pais__FCC80D5B86A66F84").IsUnique();

            entity.Property(e => e.CodigoIso2)
                .HasMaxLength(2)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Nombre).HasMaxLength(100);
        });

        modelBuilder.Entity<PasswordResetToken>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Password__3214EC07BC2FC6E0");

            entity.ToTable("PasswordResetToken", "auth");

            entity.HasIndex(e => e.Token, "UQ__Password__1EB4F81792F3CB2D").IsUnique();

            entity.Property(e => e.Id).HasDefaultValueSql("(newid())");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.Token).HasMaxLength(200);

            entity.HasOne(d => d.Usuario).WithMany(p => p.PasswordResetTokens)
                .HasForeignKey(d => d.UsuarioId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PassReset_User");
        });

        modelBuilder.Entity<Point>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Point__3214EC078F5971E1");

            entity.ToTable("Point", "geo");

            entity.HasIndex(e => e.MarketCode, "IX_Point_Market");

            entity.HasIndex(e => e.Nombre, "IX_Point_Nombre");

            entity.HasIndex(e => e.PointTypeId, "IX_Point_PointType");

            entity.HasIndex(e => e.Location, "SIX_Point_Location");

            entity.Property(e => e.Address).HasMaxLength(200);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.MarketCode).HasMaxLength(50);
            entity.Property(e => e.Nombre).HasMaxLength(150);

            entity.HasOne(d => d.Barrio).WithMany(p => p.Points)
                .HasForeignKey(d => d.BarrioId)
                .HasConstraintName("FK_Point_Barrio");

            entity.HasOne(d => d.Ciudad).WithMany(p => p.Points)
                .HasForeignKey(d => d.CiudadId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Point_Ciudad");

            entity.HasOne(d => d.Localidad).WithMany(p => p.Points)
                .HasForeignKey(d => d.LocalidadId)
                .HasConstraintName("FK_Point_Localidad");

            entity.HasOne(d => d.Market).WithMany(p => p.Points)
                .HasForeignKey(d => d.MarketId)
                .HasConstraintName("FK_Point_Market");

            entity.HasOne(d => d.PointType).WithMany(p => p.Points)
                .HasForeignKey(d => d.PointTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Point_PointType");
        });

        modelBuilder.Entity<PointType>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__PointTyp__3214EC07D9AE046D");

            entity.ToTable("PointType", "geo");

            entity.HasIndex(e => e.Nombre, "UQ__PointTyp__75E3EFCF1BD57984").IsUnique();

            entity.Property(e => e.Nombre).HasMaxLength(50);
        });

        modelBuilder.Entity<PricingRule>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__PricingR__3214EC0764FE8BA1");

            entity.ToTable("PricingRule", "rental");

            entity.HasIndex(e => new { e.CategoryId, e.StartDate, e.EndDate }, "IX_PricingRule_CatDates");

            entity.Property(e => e.MarketCode).HasMaxLength(50);
            entity.Property(e => e.OneWayFee).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.PricePerDay).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.TaxesPct)
                .HasDefaultValue(190m)
                .HasColumnType("decimal(5, 2)");

            entity.HasOne(d => d.Category).WithMany(p => p.PricingRules)
                .HasForeignKey(d => d.CategoryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Pricing_Category");

            entity.HasOne(d => d.Ciudad).WithMany(p => p.PricingRules)
                .HasForeignKey(d => d.CiudadId)
                .HasConstraintName("FK_Pricing_Ciudad");

            entity.HasOne(d => d.Localidad).WithMany(p => p.PricingRules)
                .HasForeignKey(d => d.LocalidadId)
                .HasConstraintName("FK_Pricing_Localidad");
        });

        modelBuilder.Entity<Quote>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Quote__3214EC0761E1D615");

            entity.ToTable("Quote", "rental");

            entity.HasIndex(e => e.PickupAt, "IX_Quote_PickupAt");

            entity.HasIndex(e => e.UsuarioId, "IX_Quote_Usuario");

            entity.Property(e => e.BasePrice).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.Days).HasComputedColumnSql("(datediff(day,[PickupAt],[DropoffAt]))", true);
            entity.Property(e => e.OneWayFee).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Source).HasMaxLength(30);
            entity.Property(e => e.Taxes).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Total).HasColumnType("decimal(18, 2)");

            entity.HasOne(d => d.Category).WithMany(p => p.Quotes)
                .HasForeignKey(d => d.CategoryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Quote_Category");

            entity.HasOne(d => d.DropoffPoint).WithMany(p => p.QuoteDropoffPoints)
                .HasForeignKey(d => d.DropoffPointId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Quote_Dropoff");

            entity.HasOne(d => d.PickupPoint).WithMany(p => p.QuotePickupPoints)
                .HasForeignKey(d => d.PickupPointId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Quote_Pickup");
        });

        modelBuilder.Entity<Reservation>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Reservat__3214EC07AB4B2F02");

            entity.ToTable("Reservation", "rental");

            entity.HasIndex(e => e.ReservationCode, "UQ__Reservat__2081C0BB178DCF72").IsUnique();

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.ReservationCode).HasMaxLength(20);
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .HasDefaultValue("Pending");

            entity.HasOne(d => d.Quote).WithMany(p => p.Reservations)
                .HasForeignKey(d => d.QuoteId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Reservation_Quote");

            entity.HasOne(d => d.Usuario).WithMany(p => p.Reservations)
                .HasForeignKey(d => d.UsuarioId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Reservation_User");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Roles__3214EC0720C92EF5");

            entity.ToTable("Roles", "auth");

            entity.HasIndex(e => e.Nombre, "UQ__Roles__75E3EFCF9A86CDBE").IsUnique();

            entity.Property(e => e.Activo).HasDefaultValue(true);
            entity.Property(e => e.Descripcion).HasMaxLength(200);
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.Nombre).HasMaxLength(50);
        });

        modelBuilder.Entity<SpatialCache>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__SpatialC__3214EC07247EEF5B");

            entity.ToTable("SpatialCache", "cache");

            entity.HasIndex(e => e.EntityName, "IX_SpatialCache_EntityName");

            entity.HasIndex(e => e.EntityType, "IX_SpatialCache_EntityType");

            entity.HasIndex(e => e.LastUsed, "IX_SpatialCache_LastUsed");

            entity.HasIndex(e => e.Geometry, "SIX_SpatialCache_Geometry");

            entity.HasIndex(e => new { e.EntityType, e.EntityCode }, "UQ__SpatialC__5F1B6673162F2004").IsUnique();

            entity.Property(e => e.CachedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.EntityCode).HasMaxLength(50);
            entity.Property(e => e.EntityName).HasMaxLength(200);
            entity.Property(e => e.EntityType).HasMaxLength(50);
            entity.Property(e => e.HitCount).HasDefaultValue(1);
            entity.Property(e => e.LastUsed).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.ParentEntityCode).HasMaxLength(50);
            entity.Property(e => e.SourceUrl).HasMaxLength(500);
        });

        modelBuilder.Entity<Token>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Tokens__3214EC070100EF06");

            entity.ToTable("Tokens", "auth");

            entity.Property(e => e.Id).HasDefaultValueSql("(newid())");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.Ip).HasMaxLength(45);
            entity.Property(e => e.Token1)
                .HasMaxLength(1000)
                .HasColumnName("Token");
            entity.Property(e => e.UserAgent).HasMaxLength(200);

            entity.HasOne(d => d.Usuario).WithMany(p => p.Tokens)
                .HasForeignKey(d => d.UsuarioId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tokens_Usuarios");
        });

        modelBuilder.Entity<TokensExpirado>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__TokensEx__3214EC07811D8C57");

            entity.ToTable("TokensExpirados", "auth");

            entity.Property(e => e.Id).HasDefaultValueSql("(newid())");
            entity.Property(e => e.Ip).HasMaxLength(45);
            entity.Property(e => e.Motivo).HasMaxLength(200);
            entity.Property(e => e.Token).HasMaxLength(1000);
            entity.Property(e => e.UserAgent).HasMaxLength(200);

            entity.HasOne(d => d.Usuario).WithMany(p => p.TokensExpirados)
                .HasForeignKey(d => d.UsuarioId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TokensExp_Usuarios");
        });

        modelBuilder.Entity<UserExternalLogin>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__UserExte__3214EC0796633A58");

            entity.ToTable("UserExternalLogin", "auth");

            entity.HasIndex(e => new { e.ProviderId, e.ExternalUserId }, "UQ_UserExternalLogin").IsUnique();

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.Email).HasMaxLength(200);
            entity.Property(e => e.ExternalUserId).HasMaxLength(200);

            entity.HasOne(d => d.Provider).WithMany(p => p.UserExternalLogins)
                .HasForeignKey(d => d.ProviderId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_UserExternalLogin_Provider");

            entity.HasOne(d => d.Usuario).WithMany(p => p.UserExternalLogins)
                .HasForeignKey(d => d.UsuarioId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_UserExternalLogin_User");
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Usuarios__3214EC07419878AE");

            entity.ToTable("Usuarios", "auth");

            entity.HasIndex(e => e.Email, "UQ__Usuarios__A9D105347F507C9B").IsUnique();

            entity.Property(e => e.Id).HasDefaultValueSql("(newid())");
            entity.Property(e => e.Activo).HasDefaultValue(true);
            entity.Property(e => e.Apellido).HasMaxLength(100);
            entity.Property(e => e.Email).HasMaxLength(200);
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.HashPassword).HasMaxLength(256);
            entity.Property(e => e.Nombre).HasMaxLength(100);
            entity.Property(e => e.Salt).HasMaxLength(128);

            entity.HasOne(d => d.Rol).WithMany(p => p.Usuarios)
                .HasForeignKey(d => d.RolId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Usuarios_Roles");
        });

        modelBuilder.Entity<Vehicle>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Vehicle__3214EC07B0529014");

            entity.ToTable("Vehicle", "rental");

            entity.HasIndex(e => e.Plate, "UQ__Vehicle__830E47DCFFB41D43").IsUnique();

            entity.HasIndex(e => e.Vin, "UQ__Vehicle__C5F0B454932B14AD").IsUnique();

            entity.Property(e => e.Plate).HasMaxLength(20);
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .HasDefaultValue("Active");
            entity.Property(e => e.Vin).HasMaxLength(50);

            entity.HasOne(d => d.Model).WithMany(p => p.Vehicles)
                .HasForeignKey(d => d.ModelId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Vehicle_Model");
        });

        modelBuilder.Entity<VehicleCategory>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__VehicleC__3214EC0781726582");

            entity.ToTable("VehicleCategory", "rental");

            entity.HasIndex(e => e.Code, "UQ__VehicleC__A25C5AA7B047EDC6").IsUnique();

            entity.Property(e => e.Code).HasMaxLength(20);
            entity.Property(e => e.Description).HasMaxLength(300);
            entity.Property(e => e.ImageUrl).HasMaxLength(500);
            entity.Property(e => e.Name).HasMaxLength(100);
            entity.Property(e => e.Transmission).HasMaxLength(20);
        });

        modelBuilder.Entity<VehicleMake>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__VehicleM__3214EC07F77EC784");

            entity.ToTable("VehicleMake", "rental");

            entity.HasIndex(e => e.Name, "UQ__VehicleM__737584F6DA0D72B5").IsUnique();

            entity.Property(e => e.Name).HasMaxLength(100);
        });

        modelBuilder.Entity<VehicleModel>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__VehicleM__3214EC071B1F8A22");

            entity.ToTable("VehicleModel", "rental");

            entity.Property(e => e.Name).HasMaxLength(100);

            entity.HasOne(d => d.Category).WithMany(p => p.VehicleModels)
                .HasForeignKey(d => d.CategoryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_VehicleModel_Category");

            entity.HasOne(d => d.Make).WithMany(p => p.VehicleModels)
                .HasForeignKey(d => d.MakeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_VehicleModel_Make");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
