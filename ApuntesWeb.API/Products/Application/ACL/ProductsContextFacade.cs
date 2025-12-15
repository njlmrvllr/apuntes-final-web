using ApuntesWeb.API.Products.Domain.Repositories;
using ApuntesWeb.API.Products.Interfaces.ACL;
using ApuntesWeb.API.Shared.Domain.Repositories;

namespace ApuntesWeb.API.Products.Application.ACL;

/// <summary>
/// Facade implementation for the Products bounded context.
/// Provides product-related operations for other bounded contexts.
/// </summary>
/// <remarks>Author: Salim Ramirez</remarks>
public class ProductsContextFacade(
    IMedicationRepository medicationRepository,
    IUnitOfWork unitOfWork
    )  : IProductsContextFacade
{
    /// <summary>
    /// Attempts to reduce the stock of a medication by a specified quantity.
    /// </summary>
    /// <param name="medicationId">The ID of the medication to reduce stock for.</param>
    /// <param name="quantity">The quantity to reduce.</param>
    /// <returns>True if the stock was successfully reduced; otherwise, false.</returns>
    /// <exception cref="Exception">Thrown when medication is not found.</exception>
    public async Task<bool> ReduceStockAsync(int medicationId, int quantity)
    {
        var medication = await medicationRepository.FindByIdAsync(medicationId);
        if (medication is null) throw new Exception($"Medication with id {medicationId} not found");
        
        var isStockReduced = medication.TryReduceStock(quantity);
        
        if (!isStockReduced) return false;
        
        medicationRepository.Update(medication);
        await unitOfWork.CompleteAsync();
        return true;
    }
}