 

using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using TaskDATA; // Contexto de la base de datos
using TaskInterface; // Interfaces (IAuthService, ITaskService)
using TaskNegocio; // Implementaciones de servicios

var builder = WebApplication.CreateBuilder(args);
var configuration = builder.Configuration;

 

// 1. Configuración de Entity Framework Core (Base de Datos en Memoria)
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseInMemoryDatabase("TodoDb"));

 
builder.Services.AddScoped<ITaskService, TaskNegocio.TaskService>();
builder.Services.AddScoped<IAuthService, TaskNegocio.AuthService>(); // AÑADIDO: Ahora la DI funciona.

// 3. Configuración de JWT Authentication
var jwtKey = configuration["Jwt:Key"] ?? throw new ArgumentNullException("JWT Key not found.");
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = configuration["Jwt:Issuer"],
            ValidAudience = configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
        };
    });

// 4. Configuración Estándar del API (Swagger y Controllers)
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


var app = builder.Build();

app.UseMiddleware<ErrorHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors(policy => policy.AllowAnyHeader().AllowAnyMethod().AllowAnyOrigin()); // CORS para Angular

app.UseAuthentication();  
app.UseAuthorization();

app.MapControllers();

// Inicialización de datos (Asegura que el seed data se cargue en la DB en memoria al inicio)
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<ApplicationDbContext>(); 
    context.Database.EnsureCreated();
}

app.Run();