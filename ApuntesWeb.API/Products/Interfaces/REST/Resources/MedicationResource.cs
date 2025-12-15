namespace ApuntesWeb.API.Products.Interfaces.REST.Resources;

public record MedicationResource(
    int Id,
    string Code,
    string Name,
    string Category,
    int Stock
);