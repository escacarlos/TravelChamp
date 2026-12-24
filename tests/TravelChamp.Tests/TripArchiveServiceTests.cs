using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.InMemory;
using Microsoft.EntityFrameworkCore.Diagnostics;
using TravelChamp.Web.Data;
using TravelChamp.Web.Domain;
using TravelChamp.Web.Services;

namespace TravelChamp.Tests;

public sealed class TripArchiveServiceTests
{
    [Fact]
    public async Task ArchiveRejectsCutoffNewerThanEighteenMonths()
    {
        await using var db = CreateDb();
        var service = new TripArchiveService(db);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.ArchiveTripsBeforeAsync(
                DateOnly.FromDateTime(DateTime.Today)));
    }

    [Fact]
    public async Task ArchiveMovesOldTripWithoutReservations()
    {
        await using var db = CreateDb();
        var carrier = new Carrier { Code = "TEST", Name = "Test Carrier" };
        var bus = new Bus
        {
            SerialNumber = "TEST01",
            Make = "Test",
            Year = 2024,
            SeatCount = 40,
            Carrier = carrier
        };
        var guide = new Guide { Name = "Test Guide" };
        var trip = new Trip
        {
            TripDate = new DateOnly(2024, 1, 1),
            Destination = "Test",
            Guide = guide,
            Bus = bus
        };
        db.AddRange(trip);
        await db.SaveChangesAsync();

        var service = new TripArchiveService(db);
        var archivedCount = await service.ArchiveTripsBeforeAsync(new DateOnly(2025, 1, 1));

        Assert.Equal(1, archivedCount);
        Assert.False(await db.Trips.AnyAsync());
        Assert.True(await db.ArchivedTrips.AnyAsync());
    }

    [Fact]
    public async Task ArchiveRejectsTripWithReservations()
    {
        await using var db = CreateDb();
        var carrier = new Carrier { Code = "TEST", Name = "Test Carrier" };
        var bus = new Bus
        {
            SerialNumber = "TEST01",
            Make = "Test",
            Year = 2024,
            SeatCount = 40,
            Carrier = carrier
        };
        var guide = new Guide { Name = "Test Guide" };
        var client = new Client { FirstName = "Test", LastName = "Client" };
        var trip = new Trip
        {
            TripDate = new DateOnly(2024, 1, 1),
            Destination = "Test",
            Guide = guide,
            Bus = bus
        };
        var departure = new Departure
        {
            Trip = trip,
            DepartureTime = new TimeOnly(7, 0)
        };
        var reservation = new Reservation
        {
            Client = client,
            Departure = departure,
            Status = ReservationStatus.Confirmed
        };
        db.AddRange(reservation);
        await db.SaveChangesAsync();

        var service = new TripArchiveService(db);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.ArchiveTripsBeforeAsync(new DateOnly(2025, 1, 1)));
    }

    private static TravelChampDbContext CreateDb()
    {
        var options = new DbContextOptionsBuilder<TravelChampDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .ConfigureWarnings(warnings =>
                warnings.Ignore(InMemoryEventId.TransactionIgnoredWarning))
            .Options;
        return new TravelChampDbContext(options);
    }
}
