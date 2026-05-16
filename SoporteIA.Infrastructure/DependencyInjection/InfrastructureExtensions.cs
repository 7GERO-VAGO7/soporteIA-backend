using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SoporteIA.Application.Interfaces;
using SoporteIA.Infrastructure.Persistence;
using SoporteIA.Infrastructure.Repositories;

namespace SoporteIA.Infrastructure.DependencyInjection
{
    public static class InfrastructureExtensions
    {
        public static IServiceCollection AddInfrastructure(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            services.AddDbContext<SoporteDbContext>(options =>
                options.UseSqlServer(
                    configuration.GetConnectionString("DefaultConnection")));

            services.AddScoped<IUsuarioRepository, UsuarioRepository>();
            services.AddScoped<IRegistroAccesoRepository, RegistroAccesoRepository>();

            return services;
        }
    }
}