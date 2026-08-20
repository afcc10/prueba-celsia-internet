using CelsiaInternet.Api.Common;
using CelsiaInternet.Api.Data;
using CelsiaInternet.Api.Repositories;
using CelsiaInternet.Api.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

const string CorsPolicyName = "FrontendCorsPolicy";

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "Celsia Internet - API de Clientes y Servicios",
        Version = "v1"
    });
});

var connectionString = builder.Configuration.GetConnectionString("CelsiaDb")
    ?? throw new InvalidOperationException("No se encontró la cadena de conexión 'CelsiaDb'");

// Versión fija en lugar de ServerVersion.AutoDetect: evita depender de una conexión real
// a MySQL en tiempo de diseño (migraciones) y coincide con la imagen mysql:8 del docker-compose.
var mySqlServerVersion = new MySqlServerVersion(new Version(8, 0, 36));

builder.Services.AddDbContext<CelsiaDbContext>(options =>
    options.UseMySql(connectionString, mySqlServerVersion));

builder.Services.AddScoped<IClienteRepository, ClienteRepository>();
builder.Services.AddScoped<IServicioRepository, ServicioRepository>();
builder.Services.AddScoped<IClienteService, ClienteService>();
builder.Services.AddScoped<IServicioService, ServicioService>();

var frontendOrigins = builder.Configuration.GetSection("FrontendOrigins").Get<string[]>()
    ?? new[] { "http://localhost:4200" };

builder.Services.AddCors(options =>
{
    options.AddPolicy(CorsPolicyName, policy =>
    {
        policy.WithOrigins(frontendOrigins)
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "Celsia Internet API v1");
});

app.UseMiddleware<ExceptionHandlingMiddleware>();

app.UseCors(CorsPolicyName);

app.UseAuthorization();

app.MapControllers();

app.Run();
