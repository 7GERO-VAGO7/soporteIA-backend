using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using SoporteIA.Application.Interfaces;
using SoporteIA.Application.Services;
using SoporteIA.Infrastructure.DependencyInjection;
using System.Text;
using FluentValidation;
using FluentValidation.AspNetCore;
using SoporteIA.Application.Validators;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddScoped<IUsuarioService, UsuarioService>();
builder.Services.AddScoped<IRegistroAccesoService, RegistroAccesoService>();

// CORS para Angular
builder.Services.AddCors(options =>
{
    options.AddPolicy("Angular", policy =>
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod());
});

var jwtSecret = builder.Configuration["Jwt:Secret"]!;
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtSecret)),
            ValidateIssuer = false,
            ValidateAudience = false,
            ClockSkew = TimeSpan.Zero
        };
    });

// Políticas por rol
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("SoloAdmin", p =>
        p.RequireClaim("rol", "Administrador"));
    options.AddPolicy("AdminOJefe", p =>
        p.RequireClaim("rol", "Administrador", "JefeDepartamento"));
    options.AddPolicy("SoloAgente", p =>
        p.RequireClaim("rol", "Administrador", "Agente"));
});

builder.Services.AddControllers();
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddValidatorsFromAssemblyContaining<CrearUsuarioValidator>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();
app.UseCors("Angular");
app.UseMiddleware<SoporteIA.API.Middleware.ErrorHandlingMiddleware>();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();