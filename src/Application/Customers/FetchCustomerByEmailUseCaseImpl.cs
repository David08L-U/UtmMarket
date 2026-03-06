using UtmMarket.Core.Entities;
using UtmMarket.Core.Repositories;
using UtmMarket.Core.UseCases;

namespace UtmMarket.Application.Customers;

/// <summary>
/// Implementación del caso de uso para buscar clientes por email.
/// </summary>
public class FetchCustomerByEmailUseCaseImpl(ICustomerRepository repository) : IFetchCustomerByEmailUseCase
{
    public async Task<Customer?> ExecuteAsync(string email, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            throw new ArgumentException("El correo electrónico es requerido para la búsqueda.", nameof(email));
        }

        return await repository.GetByEmailAsync(email, cancellationToken);
    }
}
