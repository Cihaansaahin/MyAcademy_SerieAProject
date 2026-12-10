using Microsoft.EntityFrameworkCore;
using SerieA.API.Context;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// appsettings.json'dan bağlantı adresini oku; bulunamazsa açık bir hata ver
var connectionString = builder.Configuration.GetConnectionString("SerieADb")
    ?? throw new InvalidOperationException("'SerieADb' connection string bulunamadı.");

// DbContext'i uygulamaya tanıt: SQL Server kullanacak
builder.Services.AddDbContext<SerieADbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddAutoMapper(cfg => cfg.LicenseKey = builder.Configuration["AutoMapper:LicenseKey"], typeof(Program));

// Add services to the container.

builder.Services.AddControllers()
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options =>
        options.SwaggerEndpoint("/openapi/v1.json", "SerieA API v1"));   // Ekran: /swagger
    app.Services.GetRequiredService<AutoMapper.IMapper>().ConfigurationProvider.AssertConfigurationIsValid();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
