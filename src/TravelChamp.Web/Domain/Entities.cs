namespace TravelChamp.Web.Domain;

public sealed class Carrier
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Contact { get; set; }
    public string? Phone { get; set; }
    public string? Address { get; set; }
    public string? City { get; set; }
    public string? PostalCode { get; set; }
    public ICollection<Bus> Buses { get; set; } = [];
}

public sealed class Bus
{
    public int Id { get; set; }
    public string SerialNumber { get; set; } = string.Empty;
    public string Make { get; set; } = string.Empty;
    public int Year { get; set; }
    public int SeatCount { get; set; }
    public int CarrierId { get; set; }
    public Carrier Carrier { get; set; } = null!;
    public ICollection<Trip> Trips { get; set; } = [];
}

public sealed class Client
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? Address { get; set; }
    public string? City { get; set; }
    public string? PostalCode { get; set; }
    public int? ResponsibleClientId { get; set; }
    public Client? ResponsibleClient { get; set; }
    public ICollection<Reservation> Reservations { get; set; } = [];
}

public sealed class Guide
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public bool IsAdministrator { get; set; }
    public ICollection<Trip> Trips { get; set; } = [];
}

public sealed class Trip
{
    public int Id { get; set; }
    public DateOnly TripDate { get; set; }
    public string Destination { get; set; } = string.Empty;
    public int GuideId { get; set; }
    public Guide Guide { get; set; } = null!;
    public int BusId { get; set; }
    public Bus Bus { get; set; } = null!;
    public TimeOnly? MealTime { get; set; }
    public TimeOnly? ReturnTime { get; set; }
    public string? PromotionalPhotoPath { get; set; }
    public string? Notes { get; set; }
    public ICollection<Departure> Departures { get; set; } = [];
}

public sealed class Departure
{
    public int Id { get; set; }
    public int TripId { get; set; }
    public Trip Trip { get; set; } = null!;
    public TimeOnly DepartureTime { get; set; }
    public string? Location { get; set; }
    public ICollection<Reservation> Reservations { get; set; } = [];
}

public enum ReservationStatus
{
    Pending,
    Confirmed,
    Cancelled
}

public sealed class Reservation
{
    public int Id { get; set; }
    public int ClientId { get; set; }
    public Client Client { get; set; } = null!;
    public int DepartureId { get; set; }
    public Departure Departure { get; set; } = null!;
    public int? NumberOfDays { get; set; }
    public decimal? DepositAmount { get; set; }
    public decimal? TotalCost { get; set; }
    public string? ReturnBusReference { get; set; }
    public string? RoomReference { get; set; }
    public ReservationStatus Status { get; set; } = ReservationStatus.Pending;
}

public sealed class ArchivedTrip
{
    public int Id { get; set; }
    public DateOnly TripDate { get; set; }
    public string Destination { get; set; } = string.Empty;
    public int GuideId { get; set; }
    public int BusId { get; set; }
    public TimeOnly? MealTime { get; set; }
    public TimeOnly? ReturnTime { get; set; }
    public string? PromotionalPhotoPath { get; set; }
    public string? Notes { get; set; }
}
