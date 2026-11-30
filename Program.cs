using Microsoft.EntityFrameworkCore;
using Iknow_Project.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<IknowDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

app.MapGet("/", () => "Hello World!");

app.MapGet("/test-db", async (IknowDbContext db) =>
{
    var users = await db.Users.ToListAsync();
    return Results.Ok(users);
});

app.Run();
