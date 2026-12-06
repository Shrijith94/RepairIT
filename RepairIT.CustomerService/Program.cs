using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using RepairIT.CustomerService.Data;
using RepairIT.CustomerService.Services;
using RepairIT.Shared.Configuration;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<DatabaseOptions>(builder.Configuration.GetSection(DatabaseOptions.Section));

builder.Services.AddDbContext<CustomerDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("CustomerDb"),
        npgsql => npgsql.MigrationsHistoryTable("__EFMigrationsHistory_Customers")));

builder.Services.AddScoped<CustomerDbInitializer>();
builder.Services.AddScoped<IClientService, ClientService>();

builder.Services.AddControllers()
    .AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    await scope.ServiceProvider.GetRequiredService<CustomerDbInitializer>().InitialiserAsync();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();

app.Run();