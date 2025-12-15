using ApuntesWeb.API.Products.Domain.Repositories;
using ApuntesWeb.API.Shared.Infrastructure.Persistence.EFC.Configuration;
using ApuntesWeb.API.Shared.Infrastructure.Persistence.EFC.Repositories;
using Microsoft.EntityFrameworkCore;
using Medication = ApuntesWeb.API.Products.Domain.Model.Aggregates.Medication;

namespace ApuntesWeb.API.Products.Infrastructure.Persistence.EFC.Repositories;

/// <summary>
/// Repository implementation for Medication aggregate root using Entity Framework Core.
/// </summary>
/// <remarks>Author: Salim Ramirez</remarks>
public class MedicationRepository(AppDbContext context) : BaseRepository<Medication>(context), IMedicationRepository
{
    /// <inheritdoc />
    public async Task<bool> ExistsByCodeAsync(string code)
    {
        return await Context.Set<Medication>()
            .AnyAsync(m => m.Code == code);
    }
}