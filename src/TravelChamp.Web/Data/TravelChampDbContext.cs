using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using TravelChamp.Web.Domain;

namespace TravelChamp.Web.Data;

public sealed class TravelChampDbContext(DbContextOptions<TravelChampDbContext> options)
    : IdentityDbContext<ApplicationUser, IdentityRole, string>(options)
{
    public DbSet<Carrier> Carriers => Set<Carrier>();
    public DbSet<Bus> Buses => Set<Bus>();
    public DbSet<Client> Clients => Set<Client>();
    public DbSet<Guide> Guides => Set<Guide>();
    public DbSet<Trip> Trips => Set<Trip>();
    public DbSet<Departure> Departures => Set<Departure>();
    public DbSet<Reservation> Reservations => Set<Reservation>();
    public DbSet<ArchivedTrip> ArchivedTrips => Set<ArchivedTrip>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.HasDefaultSchema("travelchamp");

        modelBuilder.Entity<ApplicationUser>(entity =>
        {
            entity.Property(x => x.ClientId);
            entity.Property(x => x.GuideId);
        });

        modelBuilder.Entity<Carrier>(entity =>
        {
            entity.ToTable("carriers");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Code).HasMaxLength(20);
            entity.Property(x => x.Name).HasMaxLength(100);
            entity.HasIndex(x => x.Code).IsUnique();
        });

        modelBuilder.Entity<Bus>(entity =>
        {
            entity.ToTable("buses");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.SerialNumber).HasMaxLength(30);
            entity.Property(x => x.Make).HasMaxLength(100);
            entity.HasIndex(x => x.SerialNumber).IsUnique();
            entity.HasOne(x => x.Carrier).WithMany(x => x.Buses).HasForeignKey(x => x.CarrierId);
        });

        modelBuilder.Entity<Client>(entity =>
        {
            entity.ToTable("clients");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.FirstName).HasMaxLength(100);
            entity.Property(x => x.LastName).HasMaxLength(100);
            entity.Property(x => x.Email).HasMaxLength(255);
            entity.Property(x => x.PostalCode).HasMaxLength(20);
            entity.HasIndex(x => x.Email).IsUnique();
        });

        modelBuilder.Entity<Guide>(entity =>
        {
            entity.ToTable("guides");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Name).HasMaxLength(100);
            entity.Property(x => x.Phone).HasMaxLength(30);
            entity.HasIndex(x => new { x.Name, x.Phone }).IsUnique();
        });

        modelBuilder.Entity<Trip>(entity =>
        {
            entity.ToTable("trips");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Destination).HasMaxLength(100);
            entity.Property(x => x.PromotionalPhotoPath).HasMaxLength(500);
            entity.HasIndex(x => new { x.TripDate, x.GuideId }).IsUnique();
            entity.HasOne(x => x.Guide).WithMany(x => x.Trips).HasForeignKey(x => x.GuideId);
            entity.HasOne(x => x.Bus).WithMany(x => x.Trips).HasForeignKey(x => x.BusId);
        });

        modelBuilder.Entity<Departure>(entity =>
        {
            entity.ToTable("departures");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Location).HasMaxLength(150);
            entity.HasIndex(x => new { x.TripId, x.DepartureTime }).IsUnique();
            entity.HasOne(x => x.Trip).WithMany(x => x.Departures).HasForeignKey(x => x.TripId);
        });

        modelBuilder.Entity<Reservation>(entity =>
        {
            entity.ToTable("reservations");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Status).HasConversion<string>().HasMaxLength(30);
            entity.Property(x => x.DepositAmount).HasPrecision(10, 2);
            entity.Property(x => x.TotalCost).HasPrecision(10, 2);
            entity.HasIndex(x => new { x.ClientId, x.DepartureId }).IsUnique();
            entity.HasOne(x => x.Client).WithMany(x => x.Reservations).HasForeignKey(x => x.ClientId);
            entity.HasOne(x => x.Departure).WithMany(x => x.Reservations).HasForeignKey(x => x.DepartureId);
        });

        modelBuilder.Entity<ArchivedTrip>(entity =>
        {
            entity.ToTable("trip_archives");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Destination).HasMaxLength(100);
            entity.Property(x => x.PromotionalPhotoPath).HasMaxLength(500);
        });
    }
}
