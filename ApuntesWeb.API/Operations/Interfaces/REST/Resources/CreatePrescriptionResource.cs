namespace ApuntesWeb.API.Operations.Interfaces.REST.Resources;

public record CreatePrescriptionResource(
    int PatientId,
    int Quantity
);