using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using PedidosService.Api.Autenticacion;
using PedidosService.Application.Autenticacion;
using PedidosService.Application.Pedidos;
using PedidosService.Domain.Entities;
using PedidosService.Infrastructure.Persistencia;
using Polly.CircuitBreaker;
using System.Threading.RateLimiting;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("Pedidos")
    ?? throw new InvalidOperationException("Falta configurar la conexión 'Pedidos'.");
builder.Services.AddDbContext<PedidosDbContext>(options =>
    options.UseSqlServer(connectionString, sql => sql.EnableRetryOnFailure()));

builder.Services.AddSingleton<CircuitoSql>();
builder.Services.AddScoped<IPedidoRepository, PedidoRepository>();
builder.Services.AddScoped<CrearPedido>();
builder.Services.AddScoped<ActualizarPedido>();

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

    options.AddPolicy("login", contexto =>
    {
        var ip = contexto.Connection.RemoteIpAddress?.ToString() ?? "desconocida";

        return RateLimitPartition.GetFixedWindowLimiter(ip, _ =>
            new FixedWindowRateLimiterOptions
            {
                PermitLimit = 5,
                Window = TimeSpan.FromMinutes(1),
                QueueLimit = 0
            });
    });
});

var claveBase64 = builder.Configuration["Jwt:Clave"]?? throw new InvalidOperationException("Falta configurar Jwt:Clave.");

var claveJwt = new SymmetricSecurityKey(Convert.FromBase64String(claveBase64));

builder.Services.AddSingleton<IEmisorToken>(new EmisorToken(claveJwt));
builder.Services.AddScoped<IValidadorCredenciales, ValidadorCredenciales>();
builder.Services.AddScoped<IniciarSesion>(); 

builder.Services.AddScoped<IPasswordHasher<Usuario>, PasswordHasher<Usuario>>();

builder.Services.AddAuthentication("PedidosJwt")
    .AddJwtBearer("PedidosJwt", options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = EmisorToken.Emisor,
            ValidateAudience = true,
            ValidAudience = EmisorToken.Audiencia,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = claveJwt,
            ValidAlgorithms = new[] { SecurityAlgorithms.HmacSha256 },
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromSeconds(30)
        };
    });

builder.Services.AddAuthorization();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<PedidosDbContext>();
    await db.Database.MigrateAsync();
    var emailDemo = app.Configuration["UsuarioDemo:Email"]?.Trim().ToLowerInvariant();
    var passwordDemo = app.Configuration["UsuarioDemo:Password"];

    if (!string.IsNullOrWhiteSpace(emailDemo) &&
        !string.IsNullOrWhiteSpace(passwordDemo) &&
        !await db.Usuarios.AnyAsync(u => u.Email == emailDemo))
    {
        var hasher = scope.ServiceProvider
            .GetRequiredService<IPasswordHasher<Usuario>>();

        var usuario = new Usuario { Email = emailDemo };
        usuario.PasswordHash = hasher.HashPassword(usuario, passwordDemo);

        db.Usuarios.Add(usuario);
        await db.SaveChangesAsync();
    }

    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.Use(async (contexto, siguiente) =>
{
    try
    {
        await siguiente();
    }
    catch (Exception ex) when (
        !contexto.Response.HasStarted &&
        (ex is BrokenCircuitException || CircuitoSql.EsFalloDeDisponibilidad(ex)))
    {
        app.Logger.LogWarning(ex, "SQL Server no está disponible para {Ruta}",
            contexto.Request.Path);

        await Results.Problem(
            statusCode: StatusCodes.Status503ServiceUnavailable,
            title: "Base de datos temporalmente no disponible.")
            .ExecuteAsync(contexto);
    }
});
app.UseRouting();
app.UseRateLimiter();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.Run();
