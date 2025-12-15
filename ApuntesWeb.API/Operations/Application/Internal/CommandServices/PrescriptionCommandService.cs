using ApuntesWeb.API.Operations.Application.Internal.OutboundServices.ACL;
using ApuntesWeb.API.Operations.Domain.Model.Commands;
using ApuntesWeb.API.Operations.Domain.Repositories;
using ApuntesWeb.API.Operations.Domain.Services;
using ApuntesWeb.API.Shared.Domain.Repositories;
using Prescription = ApuntesWeb.API.Operations.Domain.Model.Aggregates.Prescription;

namespace ApuntesWeb.API.Operations.Application.Internal.CommandServices;


/// <summary>
/// Handles commands related to prescription creation.
/// </summary>
/// <remarks>Author: Salim Ramirez</remarks>
public class PrescriptionCommandService(
    IPrescriptionRepository prescriptionRepository,
    IPatientRepository patientRepository,
    IUnitOfWork unitOfWork,
    ExternalProductsService externalProductsService
    ) : IPrescriptionCommandService
{
    /// <summary>
    /// Handles the creation of a new prescription after validating constraints and reducing stock.
    /// </summary>
    public async Task<Prescription?> Handle(CreatePrescriptionCommand command)
    {
        if (!await patientRepository.ExistsAsync(command.PatientId))
            throw new Exception($"Patient with ID {command.PatientId} does not exist");
        
        if (await prescriptionRepository.ExistsByPatientIdAndMedicationId(command.PatientId, command.MedicationId))
            throw new Exception(
                $"Prescription with Patient ID {command.PatientId} and Medication ID {command.MedicationId} already exists");
        
        if (command.Quantity <= 0)
            throw new Exception("Quantity must be greater than 0");
        
        var isStockAvailable = await externalProductsService.ReduceStockAsync(command.MedicationId, command.Quantity);
        if (isStockAvailable is false)
            throw new Exception($"Insufficient stock for Medication ID {command.MedicationId}. Cannot reduce {command.Quantity} units");
        
        var prescription = new Prescription(command);

        try
        {
            await prescriptionRepository.AddAsync(prescription);
            await unitOfWork.CompleteAsync();
            return prescription;
        }
        catch (Exception ex)
        {
            throw new Exception($"An error occured while creating a new prescription: {ex.Message}");
        }
    }
}