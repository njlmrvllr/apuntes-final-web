using ApuntesWeb.API.Operations.Interfaces.REST.Resources;
using Prescription = ApuntesWeb.API.Operations.Domain.Model.Aggregates.Prescription;

namespace ApuntesWeb.API.Operations.Interfaces.REST.Transform;

/// <summary>
/// Assembles a PrescriptionResource from a Prescription entity.
/// </summary>
/// <remarks>Author: Salim Ramirez</remarks>
public class PrescriptionResourceFromEntityAssembler
{
    /// <summary>
    /// Converts a Prescription entity to a PrescriptionResource.
    /// </summary>
    /// <param name="entity">The Prescription entity from the domain model.</param>
    /// <returns>A PrescriptionResource representing the entity.</returns>
    public static PrescriptionResource ToResourceFromEntity(Prescription entity)
    {
        return new PrescriptionResource(
            entity.Id,
            entity.PatientId,
            entity.MedicationId,
            entity.Quantity,
            entity.PrescribedAt
        );
    }
}