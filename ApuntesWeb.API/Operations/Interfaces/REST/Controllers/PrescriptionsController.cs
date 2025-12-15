using System.Net.Mime;
using ApuntesWeb.API.Operations.Domain.Services;
using ApuntesWeb.API.Operations.Interfaces.REST.Resources;
using ApuntesWeb.API.Operations.Interfaces.REST.Transform;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace ApuntesWeb.API.Operations.Interfaces.REST.Controllers;

/// <summary>
/// Controller responsible for handling Prescription-related endpoints.
/// </summary>
/// <remarks>Author: Salim Ramirez</remarks>
[ApiController]
[Route("api/v1/medications/{medicationId:int}/prescriptions")]
[Produces(MediaTypeNames.Application.Json)]
[SwaggerTag("Endpoints for managing prescriptions.")]
public class PrescriptionsController(
    IPrescriptionCommandService prescriptionCommandService
    ) : ControllerBase
{
    /// <summary>
    /// Creates a new prescription for a specified medication.
    /// </summary>
    /// <param name="medicationId">The ID of the medication the prescription is for.</param>
    /// <param name="resource">The prescription resource payload sent in the request body.</param>
    /// <returns>A 201 Created result with the created prescription resource, or an error result.</returns>
    [HttpPost]
    [SwaggerOperation(
        Summary = "Create a new Prescription",
        Description = "Creates a new Prescription for the specified Medication ID.",
        OperationId = "CreatePrescription"
    )]
    [SwaggerResponse(StatusCodes.Status201Created, "The prescription was created", typeof(PrescriptionResource))]
    [SwaggerResponse(StatusCodes.Status400BadRequest, "Invalid input")]
    [SwaggerResponse(StatusCodes.Status500InternalServerError, "Internal server error")]
    public async Task<IActionResult> CreatePrescription(
        [FromRoute] int medicationId, [FromBody] CreatePrescriptionResource resource)
    {
        try
        {
            var createPrescriptionCommand = CreatePrescriptionCommandFromResourceAssembler
                .ToCommandFromResource(medicationId, resource);
            var prescription = await prescriptionCommandService.Handle(createPrescriptionCommand);
            if (prescription is null) return BadRequest();
            var prescriptionResource = PrescriptionResourceFromEntityAssembler.ToResourceFromEntity(prescription);
            return Created(string.Empty, prescriptionResource);
        }
        catch (Exception ex)
        {
            return BadRequest(new { Message = ex.Message});
        }
    }
}