using ApuntesWeb.API.Operations.Domain.Model.Commands;
using ApuntesWeb.API.Operations.Interfaces.REST.Resources;

namespace ApuntesWeb.API.Operations.Interfaces.REST.Transform;

/// <summary>
/// Assembles a CreatePrescriptionCommand from an incoming resource.
/// </summary>
/// <remarks>Author: Salim Ramirez</remarks>
public class CreatePrescriptionCommandFromResourceAssembler
{
    /// <summary>
    /// Converts a CreatePrescriptionResource and medication ID into a CreatePrescriptionCommand.
    /// </summary>
    /// <param name="medicationId">The ID of the medication being prescribed.</param>
    /// <param name="resource">The prescription resource data from the client.</param>
    /// <returns>A command to create a prescription.</returns>
    public static CreatePrescriptionCommand ToCommandFromResource(int medicationId, CreatePrescriptionResource resource)
    {
        return new CreatePrescriptionCommand(
            resource.PatientId,
            medicationId,
            resource.Quantity
        );
    }
}