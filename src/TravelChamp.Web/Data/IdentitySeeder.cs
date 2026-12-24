using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TravelChamp.Web.Domain;

namespace TravelChamp.Web.Data;

public static class IdentitySeeder
{
    private static readonly string[] Roles = ["Client", "Guide", "Administrator"];

    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var db = scope.ServiceProvider.GetRequiredService<TravelChampDbContext>();

        foreach (var role in Roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                var result = await roleManager.CreateAsync(new IdentityRole(role));
                if (!result.Succeeded)
                {
                    throw new InvalidOperationException(
                        $"Could not create role '{role}': {string.Join(", ", result.Errors.Select(e => e.Description))}");
                }
            }
        }

        await SeedSampleDomainDataAsync(db);

        var email = Environment.GetEnvironmentVariable("TRAVELCHAMP_BOOTSTRAP_ADMIN_EMAIL");
        var password = Environment.GetEnvironmentVariable("TRAVELCHAMP_BOOTSTRAP_ADMIN_PASSWORD");

        if (!string.IsNullOrWhiteSpace(email) && !string.IsNullOrWhiteSpace(password))
        {
            var admin = await userManager.FindByEmailAsync(email);
            if (admin is null)
            {
                admin = new ApplicationUser
                {
                    UserName = email,
                    Email = email,
                    EmailConfirmed = true
                };

                var createResult = await userManager.CreateAsync(admin, password);
                if (!createResult.Succeeded)
                {
                    throw new InvalidOperationException(
                        "Could not create bootstrap administrator. The configured "
                        + "TRAVELCHAMP_BOOTSTRAP_ADMIN_PASSWORD does not meet Identity's "
                        + "password policy (at least 10 characters, with uppercase, "
                        + "lowercase, digit, and non-alphanumeric requirements). "
                        + $"Details: {string.Join(", ", createResult.Errors.Select(e => e.Description))}");
                }
            }

            if (!await userManager.IsInRoleAsync(admin, "Administrator"))
            {
                var roleResult = await userManager.AddToRoleAsync(admin, "Administrator");
                if (!roleResult.Succeeded)
                {
                    throw new InvalidOperationException(
                        $"Could not assign Administrator role: {string.Join(", ", roleResult.Errors.Select(e => e.Description))}");
                }
            }
        }

        await SeedOptionalRoleAccountAsync(
            userManager,
            db,
            "TRAVELCHAMP_DEV_CLIENT_EMAIL",
            "TRAVELCHAMP_DEV_CLIENT_PASSWORD",
            "Client",
            clientId: null);

        await SeedOptionalRoleAccountAsync(
            userManager,
            db,
            "TRAVELCHAMP_DEV_GUIDE_EMAIL",
            "TRAVELCHAMP_DEV_GUIDE_PASSWORD",
            "Guide",
            guideId: null);
    }

    private static async Task SeedOptionalRoleAccountAsync(
        UserManager<ApplicationUser> userManager,
        TravelChampDbContext db,
        string emailVariable,
        string passwordVariable,
        string role,
        int? clientId = null,
        int? guideId = null)
    {
        var email = Environment.GetEnvironmentVariable(emailVariable);
        var password = Environment.GetEnvironmentVariable(passwordVariable);
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            return;
        }

        if (role == "Client")
        {
            var client = await db.Clients
                .FirstOrDefaultAsync(candidate => candidate.Email == email)
                ?? await db.Clients.OrderBy(candidate => candidate.Id).FirstOrDefaultAsync();

            if (client is not null)
            {
                client.Email = email.Trim();
                clientId = client.Id;
                await db.SaveChangesAsync();
            }
        }
        else if (role == "Guide")
        {
            guideId = await db.Guides
                .OrderBy(candidate => candidate.Id)
                .Select(candidate => (int?)candidate.Id)
                .FirstOrDefaultAsync();
        }

        var user = await userManager.FindByEmailAsync(email);
        if (user is null)
        {
            user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true,
                ClientId = clientId,
                GuideId = guideId
            };

            var createResult = await userManager.CreateAsync(user, password);
            if (!createResult.Succeeded)
            {
                throw new InvalidOperationException(
                    $"Could not create {role} account: {string.Join(", ", createResult.Errors.Select(e => e.Description))}");
            }
        }

        var accountChanged = false;
        if (clientId is not null && user.ClientId != clientId)
        {
            user.ClientId = clientId;
            accountChanged = true;
        }
        if (guideId is not null && user.GuideId != guideId)
        {
            user.GuideId = guideId;
            accountChanged = true;
        }
        if (accountChanged)
        {
            await userManager.UpdateAsync(user);
        }

        if (!await userManager.IsInRoleAsync(user, role))
        {
            await userManager.AddToRoleAsync(user, role);
        }
    }

    private static async Task SeedSampleDomainDataAsync(TravelChampDbContext db)
    {
        if (await db.Carriers.AnyAsync())
        {
            return;
        }

        var carrier = new Carrier
        {
            Code = "TC001",
            Name = "TravelChamp Transport",
            Contact = "Development sample",
            City = "Quebec"
        };
        var bus = new Bus
        {
            SerialNumber = "TC001",
            Make = "Sample Coach",
            Year = 2024,
            SeatCount = 50,
            Carrier = carrier
        };
        var guides = new[]
        {
            new Guide { Name = "Sample Guide", Phone = "(000)000-0000" },
            new Guide { Name = "Sample Administrator Guide", Phone = "(000)000-0001", IsAdministrator = true }
        };
        var clients = new[]
        {
            new Client { FirstName = "Alex", LastName = "Traveler", Email = "alex@example.test" },
            new Client { FirstName = "Jamie", LastName = "Traveler", Email = "jamie@example.test" }
        };

        db.AddRange(bus, guides[0], guides[1], clients[0], clients[1]);
        await db.SaveChangesAsync();

        var trips = new[]
        {
            new Trip
            {
                TripDate = DateOnly.FromDateTime(DateTime.Today.AddMonths(1)),
                Destination = "Toronto",
                Guide = guides[0],
                Bus = bus,
                MealTime = new TimeOnly(12, 0),
                ReturnTime = new TimeOnly(22, 0)
            },
            new Trip
            {
                TripDate = DateOnly.FromDateTime(DateTime.Today.AddMonths(2)),
                Destination = "New York",
                Guide = guides[1],
                Bus = bus,
                MealTime = new TimeOnly(12, 30),
                ReturnTime = new TimeOnly(23, 0)
            }
        };
        db.Trips.AddRange(trips);
        await db.SaveChangesAsync();

        var departure = new Departure
        {
            Trip = trips[0],
            DepartureTime = new TimeOnly(7, 0),
            Location = "Sample departure point"
        };
        db.Departures.Add(departure);
        await db.SaveChangesAsync();

        db.Reservations.Add(new Reservation
        {
            Client = clients[0],
            Departure = departure,
            NumberOfDays = 3,
            DepositAmount = 100m,
            TotalCost = 300m,
            Status = ReservationStatus.Confirmed
        });
        await db.SaveChangesAsync();
    }
}
