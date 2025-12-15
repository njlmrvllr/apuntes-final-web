namespace ApuntesWeb.API.Products.Domain.Model.Commands;

public record CreateMedicationCommand(
    string Code,
    string Name,
    string Category,
    int Stock
);