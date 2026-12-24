using Microsoft.EntityFrameworkCore;
using TravelChamp.Web.Data;
using TravelChamp.Web.Domain;

namespace TravelChamp.Web.Services;

public sealed class TripArchiveService(TravelChampDbContext db)
{
    public async Task<int> ArchiveTripsBeforeAsync(
        DateOnly cutoff,
        CancellationToken cancellationToken = default)
    {
        if (cutoff > DateOnly.FromDateTime(DateTime.Today.AddMonths(-18)))
        {
            throw new InvalidOperationException(
                "The cutoff date must be older than eighteen months.");
        }

        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);

        var trips = await db.Trips
            .Where(trip => trip.TripDate < cutoff)
            .Include(trip => trip.Departures)
                .ThenInclude(departure => departure.Reservations)
            .ToListAsync(cancellationToken);

        var tripsWithReservations = trips
            .Where(trip => trip.Departures.SelectMany(departure => departure.Reservations).Any())
            .Select(trip => trip.Id)
            .ToList();

        if (tripsWithReservations.Count > 0)
        {
            throw new InvalidOperationException(
                "Trips with reservations cannot be archived by this workflow.");
        }

        var archived = trips.Select(trip => new ArchivedTrip
        {
            Id = trip.Id,
            TripDate = trip.TripDate,
            Destination = trip.Destination,
            GuideId = trip.GuideId,
            BusId = trip.BusId,
            MealTime = trip.MealTime,
            ReturnTime = trip.ReturnTime,
            PromotionalPhotoPath = trip.PromotionalPhotoPath,
            Notes = trip.Notes
        }).ToList();

        foreach (var trip in archived)
        {
            if (!await db.ArchivedTrips.AnyAsync(existing => existing.Id == trip.Id, cancellationToken))
            {
                db.ArchivedTrips.Add(trip);
            }
        }

        db.Trips.RemoveRange(trips);
        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return trips.Count;
    }
}
