using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using TravelChamp.Web.Data;
using TravelChamp.Web.Domain;

namespace TravelChamp.Web.Pages.Account;

public sealed class RegisterModel(
    UserManager<ApplicationUser> userManager,
    SignInManager<ApplicationUser> signInManager,
    TravelChampDbContext db) : PageModel
{
    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync(
        string firstName,
        string lastName,
        string email,
        string password,
        string confirmPassword)
    {
        if (password != confirmPassword)
        {
            ModelState.AddModelError(string.Empty, "Passwords do not match.");
            return Page();
        }

        var normalizedEmail = email.Trim();
        if (await db.Clients.AnyAsync(client => client.Email == normalizedEmail))
        {
            ModelState.AddModelError(string.Empty, "This email is already registered.");
            return Page();
        }

        await using var transaction = await db.Database.BeginTransactionAsync();

        var client = new Client
        {
            FirstName = firstName.Trim(),
            LastName = lastName.Trim(),
            Email = normalizedEmail
        };
        db.Clients.Add(client);
        await db.SaveChangesAsync();

        var user = new ApplicationUser
        {
            UserName = normalizedEmail,
            Email = normalizedEmail,
            EmailConfirmed = true,
            ClientId = client.Id
        };

        var createResult = await userManager.CreateAsync(user, password);
        if (!createResult.Succeeded)
        {
            foreach (var error in createResult.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            await transaction.RollbackAsync();
            return Page();
        }

        var roleResult = await userManager.AddToRoleAsync(user, "Client");
        if (!roleResult.Succeeded)
        {
            foreach (var error in roleResult.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            await transaction.RollbackAsync();
            return Page();
        }

        await db.SaveChangesAsync();
        await transaction.CommitAsync();
        await signInManager.SignInAsync(user, isPersistent: false);
        return Redirect("/profile");
    }
}
