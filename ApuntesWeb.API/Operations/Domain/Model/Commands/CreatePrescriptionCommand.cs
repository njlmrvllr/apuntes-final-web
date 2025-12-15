namespace ApuntesWeb.API.Operations.Domain.Model.Commands;

public record CreatePrescriptionCommand(
    int PatientId,
    int MedicationId,
    int Quantity
);