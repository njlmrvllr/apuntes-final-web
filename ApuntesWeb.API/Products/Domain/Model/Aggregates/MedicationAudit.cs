using System.ComponentModel.DataAnnotations.Schema;
using EntityFrameworkCore.CreatedUpdatedDate.Contracts;

namespace ApuntesWeb.API.Products.Domain.Model.Aggregates;

/// <summary>
/// Partial class for Medication to implement auditing properties.
/// </summary>
/// <remarks>Author: Salim Ramirez</remarks>
public partial class Medication : IEntityWithCreatedUpdatedDate
{
    [Column("CreatedAt")] public DateTimeOffset? CreatedDate { get; set; }
    [Column("UpdatedAt")] public DateTimeOffset? UpdatedDate { get; set; }
}