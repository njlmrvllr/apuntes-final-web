using ApuntesWeb.API.Products.Domain.Model.Queries;
using Medication = ApuntesWeb.API.Products.Domain.Model.Aggregates.Medication;

namespace ApuntesWeb.API.Products.Domain.Services;

/// <summary>
/// Service interface for handling medication-related queries.
/// </summary>
/// <remarks>Author: Salim Ramirez</remarks>
public interface IMedicationQueryService
{
    /// <summary>
    /// Handles a query to get a medication by its ID.
    /// </summary>
    /// <param name="query">The query containing the medication ID.</param>
    /// <returns>The <see cref="Medication"/> instance if found; otherwise, null.</returns>
    Task<Medication?> Handle(GetMedicationByIdQuery query);
}