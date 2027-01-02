using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using backend.Models;
using Microsoft.AspNetCore.Authentication.OAuth;
using Microsoft.EntityFrameworkCore;

namespace backend.Extensions
{
    public static class OAuth
    {
        public static async Task OnCreatingTicket(OAuthCreatingTicketContext ctx)
        {
            using var scope = ctx.HttpContext.RequestServices.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<DevInitContext>();

            var providerId = ctx.Principal!.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var provider = ctx.Scheme.Name.ToLowerInvariant();

            var name = ctx.Principal.FindFirstValue(ClaimTypes.Name) ?? ctx.Principal.FindFirstValue("urn:github:login") ?? "User";
            
            var userOAuth = db.UserOAuths.FirstOrDefault(o => o.Provider == provider && o.ProviderId == providerId);

            Guid userId;

            if(userOAuth == null)
            {
                var user = new User
                {
                    Name = name,
                };

                user.OAuths.Add(new UserOAuth
                {
                    Provider = provider,
                    ProviderId = providerId
                });

                db.Users.Add(user);

                try
                {
                    await db.SaveChangesAsync();
                    userId = user.Id;
                }catch(DbUpdateException ex) when (ex.InnerException is Npgsql.PostgresException { SqlState: "23505"})
                {
                    db.ChangeTracker.Clear();
                    userId = (await db.UserOAuths.AsNoTracking()
                        .FirstAsync(o => o.Provider == provider && o.ProviderId == providerId)).UserId;
                }
            }
            else
            {
                userId = userOAuth.UserId;
            }

            var identity = (ClaimsIdentity)ctx.Principal.Identity!;
            identity.AddClaim(new Claim("user_id" , userId.ToString()));
        }
    }
}