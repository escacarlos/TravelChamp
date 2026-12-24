using Microsoft.AspNetCore.Identity;

namespace TravelChamp.Web.Data;

public sealed class ApplicationUser : IdentityUser
{
    public int? ClientId { get; set; }
    public int? GuideId { get; set; }
}
