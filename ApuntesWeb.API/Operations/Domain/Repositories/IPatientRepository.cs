using ApuntesWeb.API.Operations.Domain.Model.Entities;
using ApuntesWeb.API.Shared.Domain.Repositories;

namespace ApuntesWeb.API.Operations.Domain.Repositories;

public interface IPatientRepository : IBaseRepository<Patient>
{
    Task<bool> ExistsAsync(int patientId);
}