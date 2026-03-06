using UtmMarket.Core.Entities;
using UtmMarket.Core.Repositories;
using UtmMarket.Core.UseCases;

namespace UtmMarket.Application.Customers;

/// <summary>
/// Implementación del caso de uso para crear clientes.
/// </summary>
public class CreateCustomerUseCaseImpl(ICustomerRepository repository) : ICreateCustomerUseCase
{
    public async Task ExecuteAsync(Customer customer, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(customer);

        // Regla de Negocio: Validar unicidad del email antes de persistir
        var existingCustomer = await repository.GetByEmailAsync(customer.Email, cancellationToken);
        if (existingCustomer != null)
        {
            throw new InvalidOperationException($"El cliente con email '{customer.Email}' ya se encuentra registrado.");
        }

        await repository.AddAsync(customer, cancellationToken);
    }
}
