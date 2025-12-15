using ApuntesWeb.API.Shared.Domain.Repositories;
using Prescription = ApuntesWeb.API.Operations.Domain.Model.Aggregates.Prescription;

namespace ApuntesWeb.API.Operations.Domain.Repositories;

public interface IPrescriptionRepository : IBaseRepository<Prescription>
{
    Task<bool> ExistsByPatientIdAndMedicationId(int patientId, int medicationId);
}