using ApuntesWeb.API.Products.Interfaces.REST.Resources;
using Medication = ApuntesWeb.API.Products.Domain.Model.Aggregates.Medication;

namespace ApuntesWeb.API.Products.Interfaces.REST.Transform;

/// <summary>
/// Converts Medication aggregate entities into REST resource objects.
/// </summary>
/// <remarks>Author: Salim Ramirez</remarks>
public class MedicationResourceFromEntityAssembler
{
    public static MedicationResource ToResourceFromEntity(Medication entity)
    {
        return new MedicationResource(
            entity.Id,
            entity.Code,
            entity.Name,
            entity.Category,
            entity.Stock
        );
    }
}