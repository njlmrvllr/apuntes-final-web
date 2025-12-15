using ApuntesWeb.API.Products.Domain.Model.Commands;
using ApuntesWeb.API.Products.Domain.Repositories;
using ApuntesWeb.API.Products.Domain.Services;
using ApuntesWeb.API.Shared.Domain.Repositories;
using Medication = ApuntesWeb.API.Products.Domain.Model.Aggregates.Medication;

namespace ApuntesWeb.API.Products.Application.Internal.CommandServices;

/// <summary>
/// Service to handle commands related to Medications.
/// </summary>
/// <remarks>Author: Salim Ramirez</remarks>
public class MedicationCommandService(
    IMedicationRepository medicationRepository,
    IUnitOfWork unitOfWork
    ) : IMedicationCommandService
{
    /// <summary>
    /// Creates a new medication after validating business rules.
    /// </summary>
    /// <param name="command">Command containing the data to create the medication.</param>
    /// <returns>The created medication or null if creation fails.</returns>
    /// <exception cref="Exception">Thrown when validation fails or an error occurs during creation.</exception>
    public async Task<Medication?> Handle(CreateMedicationCommand command)
    {
        var medication = new Medication(command);
        
        var alreadyExists = await medicationRepository.ExistsByCodeAsync(medication.Code);
        if (alreadyExists)
            throw new Exception($"Medication with code {command.Code} already exists");
        
        var validCategories = new[] { "GENERIC", "BRAND", "CONTROLLED" };
        if (!validCategories.Contains(command.Category?.ToUpperInvariant()))
            throw new Exception($"Category '{command.Category}' is invalid. Must be GENERIC, BRAND or CONTROLLED");
        
        if (command.Stock is < 10 or > 500)
            throw new Exception($"Stock must be between 10 and 500. Provided: {command.Stock}");
        
        if (string.IsNullOrWhiteSpace(command.Code) || command.Code.Length > 10)
            throw new Exception("Code is required and must be at most 10 characters");
        
        if (string.IsNullOrWhiteSpace(command.Name) || command.Name.Length > 50)
            throw new Exception("Name is required and must be at most 50 characters");
        
        if (string.IsNullOrWhiteSpace(command.Category) || command.Category.Length > 10)
            throw new Exception("Category is required and must be at most 10 characters");

        try
        {
            await medicationRepository.AddAsync(medication);
            await unitOfWork.CompleteAsync();
            return medication;
        }
        catch (Exception ex)
        {
            throw new Exception($"An error occured while creating a medication: {ex.Message}");
        }
    }
}