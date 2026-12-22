using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using backend.Models;
using Microsoft.EntityFrameworkCore;


public static class ServiceController
{
    public static async Task<IResult> GetAllServices(DevInitContext db)
    {
        var services = await db.Services.ToListAsync();

        return Results.Ok(services);
    }
}
