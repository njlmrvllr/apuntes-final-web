using ApuntesWeb.API.Products.Domain.Model.Commands;
using Medication = ApuntesWeb.API.Products.Domain.Model.Aggregates.Medication;

namespace ApuntesWeb.API.Products.Domain.Services;

/// <summary>
/// Service interface for handling medication-related commands.
/// </summary>
/// <remarks>Author: Salim Ramirez</remarks>
public interface IMedicationCommandService
{
    /// <summary>
    /// Handles the creation of a new medication.
    /// </summary>
    /// <param name="command">The command containing medication creation details.</param>
    /// <returns>The created <see cref="Medication"/> instance or null.</returns>
    Task<Medication?> Handle(CreateMedicationCommand command);
}