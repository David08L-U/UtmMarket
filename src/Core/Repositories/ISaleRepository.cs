using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using UtmMarket.Core.Entities;

namespace UtmMarket.Core.Repositories;

/// <summary>
/// Defines the pure domain contract for managing and persisting the Sale aggregate root.
/// All operations are infrastructure-agnostic and fully compatible with Native AOT compilation.
/// </summary>
public interface ISaleRepository
{
    /// <summary>
    /// Retrieves all sales using asynchronous streaming.
    /// This approach minimizes memory consumption by processing sales one by one as they arrive from the database.
    /// </summary>
    /// <param name="cancellationToken">Optional token for cooperative cancellation.</param>
    /// <returns>An asynchronous stream of Sale domain objects.</returns>
    IAsyncEnumerable<Sale> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves a single sale by its unique database identifier, including all its associated details.
    /// </summary>
    /// <param name="id">The unique identifier of the sale.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The Sale domain object if found, or null otherwise.</returns>
    Task<Sale?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Searches for sales based on advanced criteria.
    /// Uses the SaleFilter record to avoid generic Expressions, ensuring compatibility with Native AOT interceptors.
    /// </summary>
    /// <param name="filter">The filtering criteria for the search.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>An asynchronous stream of sales matching the filter criteria.</returns>
    IAsyncEnumerable<Sale> FindAsync(SaleFilter filter, CancellationToken cancellationToken = default);

    /// <summary>
    /// Persists a new Sale aggregate into the store.
    /// The implementation must ensure the atomicity of the operation, including header and all details.
    /// </summary>
    /// <param name="sale">The Sale domain object to persist.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The persisted Sale object with its database identity and generated folio.</returns>
    Task<Sale> AddAsync(Sale sale, CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates an existing Sale aggregate, including its header status and details.
    /// Typically used for finalizing or cancelling a sale.
    /// </summary>
    /// <param name="sale">The Sale domain object with updated values.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A task representing the asynchronous update operation.</returns>
    Task UpdateAsync(Sale sale, CancellationToken cancellationToken = default);

    /// <summary>
    /// Checks if a folio already exists in the system to prevent duplicates before submission.
    /// </summary>
    /// <param name="folio">The folio string to check.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>True if the folio exists; false otherwise.</returns>
    Task<bool> ExistsByFolioAsync(string folio, CancellationToken cancellationToken = default);
}
