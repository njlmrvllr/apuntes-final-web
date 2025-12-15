using ApuntesWeb.API.Products.Domain.Model.Queries;
using ApuntesWeb.API.Products.Domain.Repositories;
using ApuntesWeb.API.Products.Domain.Services;
using Medication = ApuntesWeb.API.Products.Domain.Model.Aggregates.Medication;

namespace ApuntesWeb.API.Products.Application.Internal.QueryServices;

/// <summary>
/// Service to handle queries related to Medications.
/// </summary>
/// <remarks>Author: Salim Ramirez</remarks>
public class MedicationQueryService(IMedicationRepository medicationRepository) : IMedicationQueryService
{
    /// <summary>
    /// Retrieves a medication by its identifier.
    /// </summary>
    /// <param name="query">Query containing the MedicationId to search for.</param>
    /// <returns>The medication if found; otherwise, null.</returns>
    public async Task<Medication?> Handle(GetMedicationByIdQuery query)
    {
        return await medicationRepository.FindByIdAsync(query.MedicationId);
    }
}