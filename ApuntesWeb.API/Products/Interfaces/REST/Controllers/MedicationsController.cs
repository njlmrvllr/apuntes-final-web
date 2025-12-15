using System.Net.Mime;
using ApuntesWeb.API.Products.Domain.Model.Queries;
using ApuntesWeb.API.Products.Domain.Services;
using ApuntesWeb.API.Products.Interfaces.REST.Resources;
using ApuntesWeb.API.Products.Interfaces.REST.Transform;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace ApuntesWeb.API.Products.Interfaces.REST.Controllers;

/// <summary>
/// Endpoints for managing medications.
/// </summary>
/// <remarks>Author: Salim Ramirez</remarks>
[ApiController]
[Route("api/v1/[controller]")]
[Produces(MediaTypeNames.Application.Json)]
[SwaggerTag("Endpoints for managing medications.")]
public class MedicationsController(
    IMedicationCommandService medicationCommandService,
    IMedicationQueryService medicationQueryService
    ) : ControllerBase
{
    /// <summary>
    /// Retrieves a medication by its database ID.
    /// </summary>
    /// <param name="medicationId">The ID of the medication.</param>
    /// <returns>The medication resource if found.</returns>
    /// <response code="200">The medication was found.</response>
    /// <response code="400">Invalid ID supplied.</response>
    /// <response code="404">Medication not found.</response>
    /// <response code="500">Internal server error.</response>
    [HttpGet("{medicationId:int}")]
    [SwaggerOperation(
        Summary = "Get a medication by ID",
        Description = "Retrieves a Medication resource by its database ID.",
        OperationId = "GetMedicationById"
    )]
    [SwaggerResponse(StatusCodes.Status200OK, "The medication was found", typeof(MedicationResource))]
    [SwaggerResponse(StatusCodes.Status400BadRequest, "Invalid ID")]
    [SwaggerResponse(StatusCodes.Status404NotFound, "The medication was not found")]
    [SwaggerResponse(StatusCodes.Status500InternalServerError, "Internal server error")]
    public async Task<IActionResult> GetMedicationById([FromRoute] int medicationId)
    {
        try
        {
            if (medicationId <= 0) return BadRequest();
            var getMedicationByIdQuery = new GetMedicationByIdQuery(medicationId);
            var medication = await medicationQueryService.Handle(getMedicationByIdQuery);
            if (medication is null) return NotFound();
            var medicationResource = MedicationResourceFromEntityAssembler.ToResourceFromEntity(medication);
            return Ok(medicationResource);
        }
        catch (Exception ex)
        {
            return BadRequest(new { Message = ex.Message});
        }
    }
    
    /// <summary>
    /// Creates a new medication.
    /// </summary>
    /// <param name="resource">The medication data to create.</param>
    /// <returns>The created medication resource.</returns>
    /// <response code="201">Medication created successfully.</response>
    /// <response code="400">Invalid input.</response>
    /// <response code="500">Internal server error.</response>
    [HttpPost]
    [SwaggerOperation(
        Summary = "Create a new medication",
        Description = "Creates a new Medication resource with the specified data.",
        OperationId = "CreateMedication"
    )]
    [SwaggerResponse(StatusCodes.Status201Created, "The medication was created", typeof(MedicationResource))]
    [SwaggerResponse(StatusCodes.Status400BadRequest, "Invalid input")]
    [SwaggerResponse(StatusCodes.Status500InternalServerError, "Internal server error")]
    public async Task<IActionResult> CreateMedication([FromBody] CreateMedicationResource resource)
    {
        try
        {
            var createMedicationCommand = CreateMedicationCommandFromResourceAssembler.ToCommandFromResource(resource);
            var medication = await medicationCommandService.Handle(createMedicationCommand);
            if (medication is null) return BadRequest();
            var medicationResource = MedicationResourceFromEntityAssembler.ToResourceFromEntity(medication);
            return CreatedAtAction(nameof(GetMedicationById), new { medicationId = medication.Id }, medicationResource);
        }
        catch (Exception ex)
        {
            return BadRequest(new { Message = ex.Message});
        }
    }    
}