using ApuntesWeb.API.Products.Domain.Model.Commands;
using ApuntesWeb.API.Products.Interfaces.REST.Resources;

namespace ApuntesWeb.API.Products.Interfaces.REST.Transform;

/// <summary>
/// Converts REST resource objects into command objects for medication creation.
/// </summary>
/// <remarks>Author: Salim Ramirez</remarks>
public class CreateMedicationCommandFromResourceAssembler
{
    public static CreateMedicationCommand ToCommandFromResource(CreateMedicationResource resource)
    {
        return new CreateMedicationCommand(
            resource.Code,
            resource.Name,
            resource.Category,
            resource.Stock
        );
    }
}