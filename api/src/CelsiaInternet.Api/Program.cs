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

// Aplica migraciones pendientes al iniciar. Simplifica el despliegue en Docker
// (no requiere un paso manual de `dotnet ef database update`). Con reintentos porque,
// aunque el healthcheck de MySQL ya pasó, el motor puede tardar unos segundos más en aceptar conexiones.
await MigrateDatabaseAsync(app.Services, app.Logger);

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

static async Task MigrateDatabaseAsync(IServiceProvider services, ILogger logger)
{
    using var scope = services.CreateScope();
    var context = scope.ServiceProvider.GetRequiredService<CelsiaDbContext>();

    const int maxIntentos = 5;
    for (var intento = 1; intento <= maxIntentos; intento++)
    {
        try
        {
            await context.Database.MigrateAsync();
            return;
        }
        catch (Exception ex) when (intento < maxIntentos)
        {
            logger.LogWarning(ex, "Intento {Intento}/{Max} de migración fallido, reintentando...", intento, maxIntentos);
            await Task.Delay(TimeSpan.FromSeconds(3));
        }
    }
}
