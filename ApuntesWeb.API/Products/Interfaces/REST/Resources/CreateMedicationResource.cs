namespace ApuntesWeb.API.Products.Interfaces.REST.Resources;

public record CreateMedicationResource(
    string Code,
    string Name,
    string Category,
    int Stock
);