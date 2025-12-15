using ApuntesWeb.API.Products.Interfaces.ACL;

namespace ApuntesWeb.API.Operations.Application.Internal.OutboundServices.ACL;

/// <summary>
/// Service that acts as an Anti-Corruption Layer to interact with the Products context.
/// </summary>
/// <remarks>Author: Salim Ramirez</remarks>
public class ExternalProductsService(IProductsContextFacade productsContextFacade)
{
    /// <summary>
    /// Attempts to reduce the stock of a specific medication by the given quantity.
    /// </summary>
    public async Task<bool> ReduceStockAsync(int medicationId, int quantity)
    {
        return await productsContextFacade.ReduceStockAsync(medicationId, quantity);
    }
}