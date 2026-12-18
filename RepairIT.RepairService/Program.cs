using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using RepairIT.RepairService.Data;
using RepairIT.RepairService.Services;
using RepairIT.Shared.Configuration;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<DatabaseOptions>(builder.Configuration.GetSection(DatabaseOptions.Section));

builder.Services.AddDbContext<RepairDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("RepairDb"),
        npgsql => npgsql.MigrationsHistoryTable("__EFMigrationsHistory_Repairs")));

var services = builder.Configuration.GetSection(ServicesOptions.Section).Get<ServicesOptions>()!;
builder.Services.AddHttpClient("UserService", c => c.BaseAddress = new Uri(services.UserService));
builder.Services.AddHttpClient("CustomerService", c => c.BaseAddress = new Uri(services.CustomerService));
builder.Services.AddHttpClient("CatalogService", c => c.BaseAddress = new Uri(services.CatalogService));

builder.Services.AddScoped<RepairDbInitializer>();
builder.Services.AddScoped<IReparationService, ReparationService>();

builder.Services.AddControllers()
    .AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    await scope.ServiceProvider.GetRequiredService<RepairDbInitializer>().InitialiserAsync();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();

app.Run();