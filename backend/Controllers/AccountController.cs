using System.Security.Claims;
using backend.Models;
using backend.Models.DTOs;
using Microsoft.EntityFrameworkCore;

public static class AccountController
{
    public static Guid UserId(this ClaimsPrincipal user) =>
        Guid.Parse(user.FindFirstValue(ClaimTypes.NameIdentifier)!);

    public static async Task<IResult> GetProfile(DevInitContext db, ClaimsPrincipal user)
    {
        var profile = await db.Users.Where(u => u.Id == user.UserId())
            .Select(u => new ProfileDTO(u.Id, u.Name ?? "User", u.Email, u.CreatedAt,
                u.OAuths.Select(o => o.Provider).Distinct().OrderBy(p => p).ToArray()))
            .SingleOrDefaultAsync();
        return profile == null ? Results.NotFound() : Results.Ok(profile);
    }

    public static async Task<IResult> UpdateProfile(DevInitContext db, ClaimsPrincipal user, ProfileUpdateDTO input)
    {
        if (string.IsNullOrWhiteSpace(input.DisplayName) || input.DisplayName.Length > 100)
            return Results.Problem(statusCode: 400, detail: "Display name must contain 1-100 characters.");

        var account = await db.Users.FindAsync(user.UserId());
        if (account == null) return Results.NotFound();
        account.Name = input.DisplayName.Trim();
        await db.SaveChangesAsync();
        return await GetProfile(db, user);
    }

    public static async Task<IResult> GetProviders(DevInitContext db, ClaimsPrincipal user) =>
        Results.Ok(await db.UserOAuths.Where(o => o.UserId == user.UserId())
            .Select(o => o.Provider).Distinct().OrderBy(p => p).ToArrayAsync());
}
