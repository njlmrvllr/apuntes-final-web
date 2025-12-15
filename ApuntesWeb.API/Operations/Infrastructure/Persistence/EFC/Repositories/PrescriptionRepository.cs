using ApuntesWeb.API.Operations.Domain.Repositories;
using ApuntesWeb.API.Shared.Infrastructure.Persistence.EFC.Configuration;
using ApuntesWeb.API.Shared.Infrastructure.Persistence.EFC.Repositories;
using Microsoft.EntityFrameworkCore;
using Prescription = ApuntesWeb.API.Operations.Domain.Model.Aggregates.Prescription;

namespace ApuntesWeb.API.Operations.Infrastructure.Persistence.EFC.Repositories;

/// <summary>
/// Implements the repository for Prescription aggregate root using Entity Framework Core.
/// </summary>
/// <remarks>Author: Salim Ramirez</remarks>
public class PrescriptionRepository(AppDbContext context) : BaseRepository<Prescription>(context), IPrescriptionRepository
{
    /// <summary>
    /// Checks if a prescription exists for the specified patient and medication.
    /// </summary>
    public async Task<bool> ExistsByPatientIdAndMedicationId(int patientId, int medicationId)
    {
        return await Context.Set<Prescription>()
            .AnyAsync(p => p.PatientId == patientId && p.MedicationId == medicationId);
    }
}