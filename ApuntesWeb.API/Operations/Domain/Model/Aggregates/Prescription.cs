using ApuntesWeb.API.Operations.Domain.Model.Commands;

namespace ApuntesWeb.API.Operations.Domain.Model.Aggregates;

/// <summary>
/// Represents a prescription record linking a patient and a medication.
/// </summary>
/// <remarks>Author: Salim Ramirez</remarks>
public partial class Prescription
{
    public int Id { get; }
    
    public int PatientId { get; private set; }
    
    public int MedicationId { get; private set; }
    
    public int Quantity { get; private set; }
    
    public DateTime PrescribedAt { get; private set; }
    
    /// <summary>
    /// Protected parameterless constructor for ORM.
    /// </summary>
    protected Prescription() { }

    /// <summary>
    /// Initializes a new instance of the <see cref="Prescription"/> class from the specified command.
    /// Sets the prescription date to the current date and time.
    /// </summary>
    /// <param name="command">The command containing prescription data.</param>
    public Prescription(CreatePrescriptionCommand command)
    {
        PatientId = command.PatientId;
        MedicationId = command.MedicationId;
        Quantity = command.Quantity;
        PrescribedAt = DateTime.Now;
    }
}