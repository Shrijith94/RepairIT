using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using RepairIT.SalesService.Data;
using RepairIT.SalesService.Services;
using RepairIT.Shared.Configuration;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<DatabaseOptions>(builder.Configuration.GetSection(DatabaseOptions.Section));

builder.Services.AddDbContext<SalesDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("SalesDb"),
        npgsql => npgsql.MigrationsHistoryTable("__EFMigrationsHistory_Sales")));

var services = builder.Configuration.GetSection(ServicesOptions.Section).Get<ServicesOptions>()!;
builder.Services.AddHttpClient("UserService", c => c.BaseAddress = new Uri(services.UserService));
builder.Services.AddHttpClient("CustomerService", c => c.BaseAddress = new Uri(services.CustomerService));
builder.Services.AddHttpClient("CatalogService", c => c.BaseAddress = new Uri(services.CatalogService));

builder.Services.AddScoped<SalesDbInitializer>();
builder.Services.AddScoped<IVenteService, VenteService>();
builder.Services.AddScoped<IStatistiquesVenteService, StatistiquesVenteService>();

builder.Services.AddControllers()
    .AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    await scope.ServiceProvider.GetRequiredService<SalesDbInitializer>().InitialiserAsync();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();

app.Run();
