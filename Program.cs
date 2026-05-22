using ChefRentalApi.Berles.Api;
using ChefRentalApi.Berles.Persistence;
using ChefRentalApi.Berles.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

builder.Services.AddControllers();

builder.Services.AddDbContext<ChefRentalDbContext>(opt =>
{
    opt.UseSqlite(builder.Configuration.GetConnectionString("ChefRentalDb") ?? "Data Source=chef_rental.db");
});

builder.Services.AddScoped<BerlesService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.MapControllers();
app.Run();

