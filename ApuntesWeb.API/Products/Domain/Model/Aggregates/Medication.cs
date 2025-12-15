using ApuntesWeb.API.Products.Domain.Model.Commands;

namespace ApuntesWeb.API.Products.Domain.Model.Aggregates;

/// <summary>
/// Represents a medication entity.
/// </summary>
/// <remarks>Author: Salim Ramirez</remarks>
public partial class Medication
{
    public int Id { get; }
    
    public string Code { get; private set; }
    
    public string Name { get; private set; }
    
    public string Category { get; private set; }
    
    public int Stock { get; private set; }

    /// <summary>
    /// Protected constructor for EF and serialization.
    /// </summary>
    protected Medication()
    {
        Code = string.Empty;
        Name = string.Empty;
        Category = string.Empty;
    }

    /// <summary>
    /// Creates a new medication instance from a creation command.
    /// </summary>
    /// <param name="command">The command containing medication creation data.</param>
    public Medication(CreateMedicationCommand command)
    {
        Code = command.Code;
        Name = command.Name;
        Category = command.Category;
        Stock = command.Stock;
    }

    /// <summary>
    /// Attempts to reduce the stock by the specified quantity.
    /// </summary>
    /// <param name="quantity">The amount to reduce.</param>
    /// <returns>True if stock was successfully reduced; otherwise, false.</returns>
    public bool TryReduceStock(int quantity)
    {
        if (quantity <= 0) return false;
        
        if (Stock < quantity) return false;
        
        Stock -= quantity;
        return true;
    }
}