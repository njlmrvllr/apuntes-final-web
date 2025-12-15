using ApuntesWeb.API.Shared.Domain.Repositories;
using Medication = ApuntesWeb.API.Products.Domain.Model.Aggregates.Medication;

namespace ApuntesWeb.API.Products.Domain.Repositories;

/// <summary>
/// Repository interface for Medication aggregate root.
/// </summary>
/// <remarks>Author: Salim Ramirez</remarks>
public interface IMedicationRepository : IBaseRepository<Medication>
{
    /// <summary>
    /// Checks if a medication exists by its unique code.
    /// </summary>
    /// <param name="code">The medication code to check.</param>
    /// <returns>True if a medication with the specified code exists; otherwise, false.</returns>
    Task<bool> ExistsByCodeAsync(string code);
}