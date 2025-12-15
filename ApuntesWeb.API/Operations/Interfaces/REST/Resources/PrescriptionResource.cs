namespace ApuntesWeb.API.Operations.Interfaces.REST.Resources;

public record PrescriptionResource(
    int Id,
    int PatientId,
    int MedicationId,
    int Quantity,
    DateTime PrescribedAt
);