using ApuntesWeb.API.Operations.Domain.Model.Entities;
using ApuntesWeb.API.Operations.Domain.Repositories;
using ApuntesWeb.API.Shared.Infrastructure.Persistence.EFC.Configuration;
using ApuntesWeb.API.Shared.Infrastructure.Persistence.EFC.Repositories;
using Microsoft.EntityFrameworkCore;

namespace ApuntesWeb.API.Operations.Infrastructure.Persistence.EFC.Repositories;

/// <summary>
/// Implements the repository for accessing Patient entities using Entity Framework Core.
/// </summary>
/// <remarks>Author: Salim Ramirez</remarks>
public class PatientRepository(AppDbContext context) : BaseRepository<Patient>(context), IPatientRepository
{
    /// <summary>
    /// Determines whether a patient with the specified ID exists in the database.
    /// </summary>
    public async Task<bool> ExistsAsync(int patientId)
    {
        return await Context.Set<Patient>()
            .AnyAsync(p => p.Id == patientId);
    }
}