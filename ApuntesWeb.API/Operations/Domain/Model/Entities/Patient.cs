namespace ApuntesWeb.API.Operations.Domain.Model.Entities;

/// <summary>
/// Represents a patient with personal and treatment information.
/// </summary>
/// <remarks>Author: Salim Ramirez</remarks>
public class Patient
{
    public int Id { get; init; }
    
    public string FirstName { get; private set; }
    
    public string LastName { get; private set; }
    
    public string TypeDocument { get; private set; }
    
    public string DocumentNumber  { get; private set; }
    
    public int TreatmentId { get; private set; }

    /// <summary>
    /// Protected constructor for ORM or serialization.
    /// </summary>
    protected Patient()
    {
        FirstName = string.Empty;
        LastName = string.Empty;
        TypeDocument = string.Empty;
        DocumentNumber = string.Empty;
    }

    /// <summary>
    /// Creates a new patient with the specified data.
    /// </summary>
    /// <param name="firstName">First name of the patient.</param>
    /// <param name="lastName">Last name of the patient.</param>
    /// <param name="typeDocument">Type of document (DNI, PASAPORTE, RUC).</param>
    /// <param name="documentNumber">Document number.</param>
    /// <param name="treatmentId">Associated treatment ID.</param>
    public Patient(string firstName, string lastName, string typeDocument, string documentNumber, int treatmentId)
    {
        FirstName = firstName;
        LastName = lastName;
        TypeDocument = typeDocument;
        DocumentNumber = documentNumber;
        TreatmentId = treatmentId;
    }
}