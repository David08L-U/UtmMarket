using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using UtmMarket.Core.Repositories;
using UtmMarket.Infrastructure.Data;
using UtmMarket.Infrastructure.Repositories;

namespace UtmMarket.Infrastructure.DependencyInjection;

/// <summary>
/// Contenedor de extensiones para el registro de servicios de infraestructura.
/// </summary>
public static class InfrastructureServices
{
    /// <summary>
    /// Registra la infraestructura de persistencia con Dapper y SQL Server.
    /// </summary>
    public static IServiceCollection AddInfrastructureData(this IServiceCollection services, IConfiguration configuration)
    {
        // 1. Extraer y validar la cadena de conexión desde los secretos o configuración
        string connectionString = configuration.GetConnectionString("DefaultConnection") 
            ?? throw new InvalidOperationException("La cadena de conexión 'DefaultConnection' no fue encontrada.");

        // 2. Registro Singleton de la factoría de conexiones
        services.AddSingleton<IDbConnectionFactory>(_ => new SqlConnectionFactory(connectionString));

        // 3. Registro de Repositorios optimizados para AOT
        services.AddScoped<IProductRepository, ProductRepositoryImpl>();
        services.AddScoped<ISaleRepository, SaleRepositoryImpl>();
        services.AddScoped<ICustomerRepository, CustomerRepositoryImpl>();

        return services;
    }
}
