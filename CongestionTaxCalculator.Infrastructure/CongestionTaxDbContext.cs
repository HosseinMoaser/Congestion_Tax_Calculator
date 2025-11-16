using CongestionTaxCalculator.Core.Domain.Vehicles.Enums;
using CongestionTaxCalculator.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace CongestionTaxCalculator.Infrastructure;

public class CongestionTaxDbContext : DbContext
{
    public DbSet<City> Cities => Set<City>();
    public DbSet<TollInterval> TollIntervals => Set<TollInterval>();
    public DbSet<TollFreeDate> TollFreeDates => Set<TollFreeDate>();
    public DbSet<TollFreeVehicleType> TollFreeVehicleTypes => Set<TollFreeVehicleType>();

    public CongestionTaxDbContext(DbContextOptions<CongestionTaxDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        ConfigureCity(modelBuilder);
        ConfigureTollInterval(modelBuilder);
        ConfigureTollFreeDate(modelBuilder);
        ConfigureTollFreeVehicleType(modelBuilder);

        SeedGothenburg2013(modelBuilder);
    }

    private static void ConfigureCity(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<City>(entity =>
        {
            entity.ToTable("Cities");
            entity.HasKey(c => c.Id);
            entity.Property(c => c.Name).HasMaxLength(100).IsRequired();
            entity.Property(c => c.DailyCap).IsRequired();
            entity.Property(c => c.SingleChargeWindowMinutes).IsRequired();
        });
    }

    private static void ConfigureTollInterval(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TollInterval>(entity =>
        {
            entity.ToTable("TollIntervals");
            entity.HasKey(t => t.Id);

            entity.Property(t => t.FromTime).IsRequired();
            entity.Property(t => t.ToTime).IsRequired();
            entity.Property(t => t.Fee).IsRequired();

            entity.HasOne(t => t.City)
                  .WithMany(c => c.TollIntervals)
                  .HasForeignKey(t => t.CityId);
        });
    }

    private static void ConfigureTollFreeDate(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TollFreeDate>(entity =>
        {
            entity.ToTable("TollFreeDates");
            entity.HasKey(t => t.Id);

            entity.Property(t => t.Date).IsRequired();

            entity.HasOne(t => t.City)
                  .WithMany(c => c.TollFreeDates)
                  .HasForeignKey(t => t.CityId);
        });
    }

    private static void ConfigureTollFreeVehicleType(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TollFreeVehicleType>(entity =>
        {
            entity.ToTable("TollFreeVehicleTypes");
            entity.HasKey(t => t.Id);

            entity.Property(t => t.VehicleType).IsRequired();

            entity.HasOne(t => t.City)
                  .WithMany(c => c.TollFreeVehicleTypes)
                  .HasForeignKey(t => t.CityId);
        });
    }

    /// <summary>
    /// Guthenberg Seed Data
    /// </summary>
    private static void SeedGothenburg2013(ModelBuilder modelBuilder)
    {
        // 1) Add City (Guthenberg)
        modelBuilder.Entity<City>().HasData(
            new City
            {
                Id = 1,
                Name = "Gothenburg",
                DailyCap = 60,
                SingleChargeWindowMinutes = 60
            });

        // 2) Time Intervals with their tax values
        modelBuilder.Entity<TollInterval>().HasData(
            new TollInterval
            {
                Id = 1,
                CityId = 1,
                FromTime = new TimeSpan(6, 0, 0),
                ToTime = new TimeSpan(6, 29, 0),
                Fee = 8
            },
            new TollInterval
            {
                Id = 2,
                CityId = 1,
                FromTime = new TimeSpan(6, 30, 0),
                ToTime = new TimeSpan(6, 59, 0),
                Fee = 13
            },
            new TollInterval
            {
                Id = 3,
                CityId = 1,
                FromTime = new TimeSpan(7, 0, 0),
                ToTime = new TimeSpan(7, 59, 0),
                Fee = 18
            },
            new TollInterval
            {
                Id = 4,
                CityId = 1,
                FromTime = new TimeSpan(8, 0, 0),
                ToTime = new TimeSpan(8, 29, 0),
                Fee = 13
            },
            new TollInterval
            {
                Id = 5,
                CityId = 1,
                FromTime = new TimeSpan(8, 30, 0),
                ToTime = new TimeSpan(14, 59, 0),
                Fee = 8
            },
            new TollInterval
            {
                Id = 6,
                CityId = 1,
                FromTime = new TimeSpan(15, 0, 0),
                ToTime = new TimeSpan(15, 29, 0),
                Fee = 13
            },
            new TollInterval
            {
                Id = 7,
                CityId = 1,
                FromTime = new TimeSpan(15, 30, 0),
                ToTime = new TimeSpan(16, 59, 0),
                Fee = 18
            },
            new TollInterval
            {
                Id = 8,
                CityId = 1,
                FromTime = new TimeSpan(17, 0, 0),
                ToTime = new TimeSpan(17, 59, 0),
                Fee = 13
            },
            new TollInterval
            {
                Id = 9,
                CityId = 1,
                FromTime = new TimeSpan(18, 0, 0),
                ToTime = new TimeSpan(18, 29, 0),
                Fee = 8
            });

        // 3) Example Tax-exempt Dates
        modelBuilder.Entity<TollFreeDate>().HasData(
            new TollFreeDate { Id = 1, CityId = 1, Date = new DateTime(2013, 1, 1) },
            new TollFreeDate { Id = 2, CityId = 1, Date = new DateTime(2013, 3, 28) },
            new TollFreeDate { Id = 3, CityId = 1, Date = new DateTime(2013, 3, 29) },
            new TollFreeDate { Id = 4, CityId = 1, Date = new DateTime(2013, 4, 1) },
            new TollFreeDate { Id = 5, CityId = 1, Date = new DateTime(2013, 4, 30) },
            new TollFreeDate { Id = 6, CityId = 1, Date = new DateTime(2013, 5, 1) },
            new TollFreeDate { Id = 7, CityId = 1, Date = new DateTime(2013, 5, 8) },
            new TollFreeDate { Id = 8, CityId = 1, Date = new DateTime(2013, 5, 9) },
            new TollFreeDate { Id = 9, CityId = 1, Date = new DateTime(2013, 6, 5) },
            new TollFreeDate { Id = 10, CityId = 1, Date = new DateTime(2013, 6, 6) },
            new TollFreeDate { Id = 11, CityId = 1, Date = new DateTime(2013, 6, 21) },
            new TollFreeDate { Id = 12, CityId = 1, Date = new DateTime(2013, 11, 1) },
            new TollFreeDate { Id = 13, CityId = 1, Date = new DateTime(2013, 12, 24) },
            new TollFreeDate { Id = 14, CityId = 1, Date = new DateTime(2013, 12, 25) },
            new TollFreeDate { Id = 15, CityId = 1, Date = new DateTime(2013, 12, 26) },
            new TollFreeDate { Id = 16, CityId = 1, Date = new DateTime(2013, 12, 31) }
        );

        // 4) Tax-exempt vehicles
        modelBuilder.Entity<TollFreeVehicleType>().HasData(
            new TollFreeVehicleType { Id = 1, CityId = 1, VehicleType = VehicleType.Motorbike },
            new TollFreeVehicleType { Id = 2, CityId = 1, VehicleType = VehicleType.Bus },
            new TollFreeVehicleType { Id = 3, CityId = 1, VehicleType = VehicleType.Emergency },
            new TollFreeVehicleType { Id = 4, CityId = 1, VehicleType = VehicleType.Diplomat },
            new TollFreeVehicleType { Id = 5, CityId = 1, VehicleType = VehicleType.Foreign },
            new TollFreeVehicleType { Id = 6, CityId = 1, VehicleType = VehicleType.Military }
            );
    }
}

