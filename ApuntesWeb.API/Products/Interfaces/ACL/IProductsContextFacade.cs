namespace ApuntesWeb.API.Products.Interfaces.ACL;

/// <summary>
/// Facade interface for product-related operations in the Products bounded context.
/// </summary>
/// <remarks>Author: Salim Ramirez</remarks>
public interface IProductsContextFacade
{
    /// <summary>
    /// Attempts to reduce the stock of a specified medication by a given quantity.
    /// </summary>
    Task<bool> ReduceStockAsync(int medicationId, int quantity);
}