using ApuntesWeb.API.Operations.Domain.Model.Commands;
using Prescription = ApuntesWeb.API.Operations.Domain.Model.Aggregates.Prescription;

namespace ApuntesWeb.API.Operations.Domain.Services;

public interface IPrescriptionCommandService
{
    Task<Prescription?> Handle(CreatePrescriptionCommand command);
}