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

// CORS para Angular
builder.Services.AddCors(options =>
{
    options.AddPolicy("Angular", policy =>
        policy.WithOrigins("http://localhost:4200")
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
});

builder.Services.AddControllers();
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddValidatorsFromAssemblyContaining<CrearUsuarioValidator>();
var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();
app.UseMiddleware<SoporteIA.API.Middleware.ErrorHandlingMiddleware>();

app.UseCors("Angular");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();